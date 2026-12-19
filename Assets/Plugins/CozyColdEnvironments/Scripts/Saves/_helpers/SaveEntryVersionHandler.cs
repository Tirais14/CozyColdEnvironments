using CCEnvs.Disposables;
using CCEnvs.Pools;
using CommunityToolkit.Diagnostics;
using System;
using System.Collections.Generic;

#nullable enable
namespace CCEnvs.Saves
{
    public static class SaveEntryVersionHandler
    {
        private static readonly Dictionary<SaveEntryUpgradeVersionInfo, SaveEntryVersionUpgrader> upgraders = new();

        private static readonly List<long> versions = new();

        public static IReadOnlyDictionary<SaveEntryUpgradeVersionInfo, SaveEntryVersionUpgrader> Upgraders => upgraders;

        public static IReadOnlyList<long> Versions => versions;

        public static PooledList<long> GetVersionsFromPooled(long inlucdeVersion)
        {
            var results = new PooledList<long>(null);

            for (int i = 0; i < versions.Count; i++)
            {
                var version = versions[i];

                if (version < inlucdeVersion)
                    continue;

                results.Add(version);
            }

            return results;
        }

        public static bool UnregisterVersion(long version) => versions.Remove(version);

        public static IDisposable RegisterVersion(long version)
        {
            if (versions.Contains(version))
                return CCDisposable.Empty;

            versions.Add(version);
            return CCDisposable.Create(version, static version => UnregisterVersion(version));
        }

        public static bool UnregisterUpgrader(SaveEntryUpgradeVersionInfo info)
        {
            return upgraders.Remove(info);
        }

        public static IDisposable RegisterUpgrader(
            SaveEntryUpgradeVersionInfo info,
            SaveEntryVersionUpgrader upgrader
            )
        {
            Guard.IsNotDefault(info, nameof(info));
            Guard.IsNotNull(upgrader, nameof(upgrader));

            upgraders[info] = upgrader;
            return CCDisposable.Create(info, info => UnregisterUpgrader(info));
        }

        public static bool TryUpgrade(
            SaveEntry entry,
            long nextVersion,
            out SaveEntry upgradedEntry
            )
        {
            Guard.IsNotDefault(entry, nameof(entry));

            var entryInfo = new SaveEntryUpgradeVersionInfo(entry.Snapshot.GetType(), entry.Version, nextVersion);

            if (!upgraders.TryGetValue(entryInfo, out var upgrader))
            {
                upgradedEntry = entry;
                return false;
            }

            try
            {
                upgradedEntry = upgrader(entry, nextVersion);
                return true;
            }
            catch (System.Exception ex)
            {
                typeof(SaveEntryVersionHandler).PrintException(ex);

                upgradedEntry = entry;
                return false;
            }
        }
    }
}
