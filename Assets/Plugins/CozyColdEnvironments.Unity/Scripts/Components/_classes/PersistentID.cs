using CCEnvs.Attributes;
using CCEnvs.Diagnostics;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable enable
namespace CCEnvs.UnityX.Components
{
    [InitializeOnLoad]
    [DisallowMultipleComponent]
    public sealed class PersistentID : CCBehaviour
    {
#if UNITY_EDITOR
        private static int usedExpirationKey;

        private static bool isUsedExpired => usedExpirationKey != UnityEditorDomain.PlayModeEntranceCount;
#endif

        private static readonly HashSet<int> used = new();

        [SerializeField]
        private int value;

        public int Value {
            get
            {
                if (!didAwake && CCDebug<PersistentID>.IsEnabled)
                {
                    this.PrintWarning("Early getting id");
                }

                return value;
            }
            set
            {
                Unregister(this.value);

                if (value != 0)
                    Register(value);

                this.value = value;
            }
        }

        public bool HasValue => Value != 0;

        static PersistentID()
        {
            SceneManager.activeSceneChanged += (_, _) => RefillUsed();
        }

        protected override void Awake()
        {
            base.Awake();

            if (!HasValue)
                Value = GetNextID();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            Unregister(Value);
        }

        public static bool TryFind(int id, [NotNullWhen(true)] out PersistentID? result, Scene scene = default)
        {
            foreach (var persistentID in GameObjectQuery.World.OnScene(scene).IncludeInactive().Components<PersistentID>())
            {
                if (persistentID.Value == id)
                {
                    result = persistentID;
                    return true;
                }
            }

            result = null;
            return false;
        }

        public static int GetNextID()
        {
            int id;
            do
            {
                id = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
            }
            while (id == 0 || used.Contains(id));

            return id;
        }

        public static bool Unregister(int id) => used.Remove(id);

        public static void Register(int id)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                if (isUsedExpired)
                    foreach (var persistentID in GameObjectQuery.World.Components<PersistentID>())
                        if (persistentID.value != 0)
                            used.Add(persistentID.value);

                usedExpirationKey = UnityEditorDomain.PlayModeEntranceCount;
            }
#endif

            ValidateID(id);
            used.Add(id);
        }

        private static void ValidateID(int id)
        {
            if (used.Contains(id))
            {
                throw new InvalidOperationException(DebugMessageBuilder.CreatePooled()
                    .AddMessage("Id already used")
                    .AddProperty("ID", id)
                    .ToStringAndDispose()
                    );
            }
        }

        [OnInstallExecutable]
        private static void OnInstall()
        {
            used.Clear();
        }

        private static void RefillUsed()
        {
            used.Clear();
            if (isUsedExpired)
                foreach (var persistentID in GameObjectQuery.World.Components<PersistentID>())
                    if (persistentID.value != 0)
                        used.Add(persistentID.value);
        }
    }
}
