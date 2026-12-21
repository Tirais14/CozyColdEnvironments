using CCEnvs.Attributes;
using CCEnvs.Diagnostics;
using CCEnvs.Disposables;
using CCEnvs.Json;
using CCEnvs.Linq;
using CCEnvs.Patterns.Commands;
using CCEnvs.Reflection;
using CCEnvs.Saves.Json;
using CCEnvs.Snapshots;
using CCEnvs.TypeMatching;
using CommunityToolkit.Diagnostics;
using Newtonsoft.Json;
using ObservableCollections;
using R3;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Threading;

#nullable enable
namespace CCEnvs.Saves
{
    public static partial class SaveSystem
    {
        public const int MAX_IO_OPERATIONS =
#if PLATFORM_WEBGL
            1;
#else
            2;
#endif

        private readonly static Dictionary<Type, SnapshotFactory> converters = new();

        private readonly static object convertersGate = new();

        private readonly static ObservableDictionary<string, SaveArchive> archives = new(1, null);

        private readonly static Dictionary<Type, TypeFactory> typeFactories = new();

        private readonly static Dictionary<Type, TypeDestructor> typeDestructors = new();

        private static JsonSerializerSettings serializerSettings = GetDefaultSerializerSettings();

        public static IReadOnlyDictionary<Type, SnapshotFactory> Converters => converters;

        public static IReadOnlyObservableDictionary<string, SaveArchive> Archives => archives;

        public static SnapshotFactory DefaultConverter { get; } =
            static (obj) =>
            {
                return new ValueSnapshot<object>(obj);
            };

        public static JsonSerializerSettings SerializerSettings {
            get => serializerSettings;
            set => serializerSettings = value ?? GetDefaultSerializerSettings();
        }

        public static IReadOnlyDictionary<Type, TypeFactory> TypeFactories => typeFactories;

        public static IReadOnlyDictionary<Type, TypeDestructor> TypeDestructors => typeDestructors;

        public static SaveObjectRestorer ObjectRestorer { get; } = new();

        public static SaveObjectCreator ObjectCreator { get; } = new();

        public static TypeDestructor DefaultTypeDestructor { get; } = (obj) =>
        {
            if (obj is IUtilizable utilizable)
                utilizable.Utilize();
            else if (obj is IDisposable disposable)
                disposable.Dispose();

#if UNITY_2017_1_OR_NEWER
            if (obj.Is<UnityEngine.GameObject>(out var go))
                UnityEngine.Object.Destroy(go);
            else if (obj.Is<UnityEngine.Component>(out var cmp))
                UnityEngine.Object.Destroy(cmp.gameObject);
#endif
        };

        internal static SemaphoreSlim IOSemaphore { get; } = new(MAX_IO_OPERATIONS);

        internal static SemaphoreSlim SerializingSemaphore { get; } = new(Math.Clamp(Environment.ProcessorCount / 2, 1, int.MaxValue));

        internal static CommandScheduler CommandScheduler { get; } = CommandScheduler.Create();

        static SaveSystem()
        {
            BindArchiveAdd();
            BindArchiveRemove();
            BindAcrhivesClear();
        }

        public static SaveArchive GetOrCreateArchive(string path)
        {
            Guard.IsNotNullOrWhiteSpace(path, nameof(path));

            SaveArchive? archive;

            lock (archives.SyncRoot)
            {
                if (!archives.TryGetValue(path, out archive))
                {
                    archive = new SaveArchive(path);

                    archives.Add(path, archive);
                }
            }

            return archive;
        }

        public static SaveArchive[] GetOrCreateArchives(params string[] paths)
        {
            Guard.IsNotNull(paths, nameof(paths));

            var archives = new SaveArchive[paths.Length];

            for (int i = 0; i < paths.Length; i++)
                archives[i] = GetOrCreateArchive(paths[i]);

            return archives;
        }

        public static bool RemoveArchive(string path)
        {
            Guard.IsNotNullOrWhiteSpace(path, nameof(path));

            if (!archives.Remove(path, out var archive))
                return false;

            archive.Dispose();
            return true;
        }

        public static void ClearArchives()
        {
            lock (archives.SyncRoot)
                archives.SelectValue().DisposeEach(bufferized: false);

            archives.Clear();
        }

        public static void RegisterType(Type type, SnapshotFactory converter)
        {
            Guard.IsNotNull(type, nameof(type));
            Guard.IsNotNull(converter, nameof(converter));

            converters[type] = converter;
        }
        public static void RegisterType<T>(SnapshotFactory<T> converter)
        {
            Guard.IsNotNull(converter, nameof(converter));

            RegisterType(typeof(T), (obj) => converter((T)obj));
        }

        public static void RegisterType<T>(T _, SnapshotFactory<T> converter)
        {
            Guard.IsNotNull(converter, nameof(converter));

            RegisterType(converter);
        }

        public static bool UnregisterType(Type type)
        {
            Guard.IsNotNull(type, nameof(type));

            return converters.Remove(type, out _);
        }

        public static bool UnregisterType<T>()
        {
            return UnregisterType(typeof(T));
        }

        public static SnapshotFactory ResolveConverter(Type type)
        {
            Guard.IsNotNull(type, nameof(type));

            if (!converters.TryGetValue(type, out var converter))
            {
                if (CCDebug.Instance.IsEnabled)
                    typeof(SaveSystem).PrintWarning($"Cannot resolve the converter for: {type}. The default converter is used");

                return DefaultConverter;
            }

            return converter;
        }

        public static SnapshotFactory ResolveConverter<T>()
        {
            return ResolveConverter(typeof(T));
        }

        public static bool TryResolveConverter(Type type, [NotNullWhen(true)] out SnapshotFactory? result)
        {
            Guard.IsNotNull(type, nameof(type));

            result = ResolveConverter(type);
            return true;
        }
        public static bool TryResolveConverter<T>([NotNullWhen(true)] out SnapshotFactory? result)
        {
            return TryResolveConverter(typeof(T), out result);
        }

        public static bool UnregisterTypeFactory(Type type) => typeFactories.Remove(type);
        public static bool UnregisterTypeFactory<T>() => UnregisterTypeFactory(typeof(T));

        public static IDisposable RegisterTypeFactory(Type type, TypeFactory factory)
        {
            Guard.IsNotNull(type, nameof(type));
            Guard.IsNotNull(factory, nameof(factory));

            typeFactories.Add(type, factory);
            return CCDisposable.Create(type, type => UnregisterTypeFactory(type));
        }
        public static IDisposable RegisterTypeFactory<T>(TypeFactory<T> factory)
        {
            Guard.IsNotNull(factory, nameof(factory));

            return RegisterTypeFactory(typeof(T), (key) => factory(key)!);
        }

        public static TypeFactory ResolveTypeFactory(Type type) => typeFactories[type];
        public static TypeFactory<T> ResolveTypeFactory<T>() => (obj) => (T)ResolveTypeFactory(typeof(T))(obj);

        public static bool TryResolveTypeFactory(Type type, [NotNullWhen(true)] out TypeFactory? result)
        {
            Guard.IsNotNull(type, nameof(type));
            return typeFactories.TryGetValue(type, out result);
        }
        public static bool TryResolveTypeFactory<T>([NotNullWhen(true)] out TypeFactory<T>? result)
        {
            if (!TryResolveConverter(typeof(T), out var tResult))
            {
                result = null;
                return false;
            }

            result = (obj) => (T)tResult(obj);
            return true;
        }

        public static bool TryFindTypeFactory(Type type, [NotNullWhen(true)] out TypeFactory? result)
        {
            Guard.IsNotNull(type, nameof(type));

            if (TryResolveTypeFactory(type, out var resolved))
            {
                result = resolved;
                return true;
            }

            foreach (var factory in typeFactories)
            {
                if (factory.Key.IsType(type))
                {
                    result = factory.Value;
                    return true;
                }
            }

            result = null;
            return false;
        }
        public static bool TryFindTypeFactory<T>([NotNullWhen(true)] out TypeFactory<T>? result)
        {
            if (!TryFindTypeFactory(typeof(T), out var tResult))
            {
                result = null;
                return false;
            }

            result = (key) => (T)tResult(key);
            return true;
        }

        public static bool UnregisterTypeDestructor(Type type) => typeFactories.Remove(type);
        public static bool UnregisterTypeDestructor<T>() => UnregisterTypeDestructor(typeof(T));

        public static IDisposable RegisterTypeDestructor(Type type, TypeDestructor destructor)
        {
            Guard.IsNotNull(type, nameof(type));
            Guard.IsNotNull(destructor, nameof(destructor));

            typeDestructors.Add(type, destructor);
            return CCDisposable.Create(type, static type => UnregisterTypeDestructor(type));
        }
        public static IDisposable RegisterTypeDestructor<T>(TypeDestructor<T> destructor)
        {
            Guard.IsNotNull(destructor, nameof(destructor));
            return RegisterTypeDestructor(typeof(T), obj => destructor((T)obj));
        }

        public static TypeDestructor ResolveTypeDestructor(Type type)
        {
            Guard.IsNotNull(type, nameof(type));

            if (!typeDestructors.TryGetValue(type, out var destructor))
                destructor = DefaultTypeDestructor;

            return destructor;
        }
        public static TypeDestructor<T> ResolveTypeDestructor<T>()
        {
            return (obj) => ResolveTypeDestructor(typeof(T))(obj!);
        }

        public static bool TryResolveTypeDestructor(Type type, [NotNullWhen(true)] out TypeDestructor? result)
        {
            Guard.IsNotNull(type, nameof(type));

            return typeDestructors.TryGetValue(type, out result);
        }
        public static bool TryResolveTypeDestructor<T>([NotNullWhen(true)] out TypeDestructor<T>? result)
        {
            if (!TryResolveTypeDestructor(typeof(T), out var tResult))
            {
                result = null;
                return false;
            }

            result = (obj) => tResult(obj!);
            return true;
        }

        public static bool TryFindTypeDestructor(Type type, [NotNullWhen(true)] out TypeDestructor? result)
        {
            Guard.IsNotNull(type, nameof(type));

            if (TryResolveTypeDestructor(type, out var resolved))
            {
                result = resolved;
                return true;
            }

            foreach (var destructor in typeDestructors)
            {
                if (destructor.Key.IsType(type))
                {
                    result = destructor.Value;
                    return true;
                }
            }

            result = null;
            return false;
        }
        public static bool TryFindTypeDestructor<T>([NotNullWhen(true)] out TypeDestructor<T>? result)
        {
            if (!TryFindTypeDestructor(typeof(T), out var tResult))
            {
                result = null;
                return false;
            }

            result = (obj) => tResult(obj!);
            return true;
        }

        private static JsonSerializerSettings GetDefaultSerializerSettings()
        {
            var serializerSettings = CC.SerializerSettings;
            serializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

            serializerSettings.AddConverters(new SaveEntriesJsonConverter());

            return serializerSettings;
        }

        private static void OnArchiveAdd(DictionaryAddEvent<string, SaveArchive> addEv)
        {
            var archivePath = addEv.Key;
            var archive = addEv.Value;

            ObjectRestorer.Archives.Add(archivePath, archive);
        }

        private static void BindArchiveAdd()
        {
            Archives.ObserveDictionaryAdd()
                .Subscribe(OnArchiveAdd);
        }

        private static void OnArchiveRemove(DictionaryRemoveEvent<string, SaveArchive> removeEv)
        {
            var archivePath = removeEv.Key;

            ObjectRestorer.Archives.Remove(archivePath);
        }

        private static void BindArchiveRemove()
        {
            Archives.ObserveDictionaryRemove()
                .Subscribe(OnArchiveRemove);
        }

        private static void OnArchivesClear(Unit _)
        {
            ObjectRestorer.Archives.Clear();
        }

        private static void BindAcrhivesClear()
        {
            Archives.ObserveClear()
                .Subscribe(OnArchivesClear);
        }

        [OnInstallExecutable]
        private static void OnInstall()
        {
            ClearArchives();

            ObjectRestorer.ClearArchives();

            lock (convertersGate)
                converters.Clear();
        }

        private readonly static Stack<object[]> registerByAttributesBuffers = new();

        [OnInstallExecutable]
        private static void RegisterTypeByAttributes(MemberInfo[] domainMembers)
        {
            (from member in domainMembers.AsParallel()
             where member.MemberType.HasFlagT(MemberTypes.TypeInfo) || member.MemberType.HasFlagT(MemberTypes.NestedType)
             select (Type)member into type
             where type.IsDefined<RegisterInSaveSystemAttribute>(inherit: false)
             select type
             )
             .ForAll(
                static type =>
                {
                    try
                    {
                        var ctor = Snapshot.GetConstructorByAttribute(type);

                        var factory = CreateSnapshotFactory(ctor);

                        RegisterType(type, factory);
                    }
                    catch (Exception ex)
                    {
                        typeof(SaveSystem).PrintException(ex);
                    }
                });
        }

        private static SnapshotFactory CreateSnapshotFactory(ConstructorInfo ctor)
        {
            return (obj) =>
            {
                if (!registerByAttributesBuffers.TryPop(out var buffer))
                    buffer = new object[0];

                try
                {
                    buffer[0] = obj;
                    return (ISnapshot)ctor.Invoke(buffer);
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    buffer[0] = null!;
                    registerByAttributesBuffers.Push(buffer);
                }
            };
        }
    }
}
