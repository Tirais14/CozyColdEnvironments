using CCEnvs.Collections;
using CCEnvs.Disposables;
using CCEnvs.Threading;
using CCEnvs.TypeMatching;
using ObservableCollections;
using R3;
using System;
using System.Collections.Generic;
using System.Threading;

#nullable enable
namespace CCEnvs.Saves
{
    public sealed class SaveObjectCreator : IDisposable
    {
        private readonly CancellationTokenSource disposeTokenSource = new();

        private readonly CCCompositeDisposable bindings = new();

        private readonly Dictionary<string, CCCompositeDisposable> archiveBindings = new();
        private readonly Dictionary<string, CCCompositeDisposable> catalogBindings = new();
        private readonly Dictionary<string, CCCompositeDisposable> groupBindings = new();

        private readonly Dictionary<(string GroupPath, string Key), object> objects = new();

        private readonly ReactiveCommand<(string Key, object Instance)> onObjectCreatedCommand = new();

        public SaveObjectCreator()
        {
            BindArchiveAdd();
            BindArchiveRemove();
            BindArchiveReplace();
            BindArchivesClear();
        }

        public Observable<(string Key, object Instance)> ObserveObjectCreated() => onObjectCreatedCommand;
        public Observable<(string Key, T Instance)> ObserveObjectCreated<T>() => onObjectCreatedCommand.Where(x => x.Instance.Is<T>()).Select(x => (x.Key, (T)x.Instance));

        private int disposed;
        public void Dispose()
        {
            if (Interlocked.Exchange(ref disposed, 1) != 0)
                return;

            disposeTokenSource.CancelAndDispose();
            bindings.Dispose();
            archiveBindings.Values.DisposeEach();
            catalogBindings.Values.DisposeEach();
            groupBindings.Values.DisposeEach();
            onObjectCreatedCommand.Dispose();
        }

        private void DestroyObject(object obj)
        {
            if (!SaveSystem.TryFindTypeDestructor(obj.GetType(), out var destructor))
                destructor = SaveSystem.DefaultTypeDestructor;

            destructor(obj);
        }

        private void OnSaveDataEntryAdd(DictionaryAddEvent<string, SaveEntry> ev, SaveGroup group)
        {
            if (group.ObservableObjects.ContainsKey(ev.Key)
                || !SaveSystem.TryFindTypeFactory(ev.Value.Snapshot.TargetType, out var factory)
                )
                return;

            var obj = factory(ev.Key);
            group.RegisterObject(obj, ev.Key);
            objects.Add((group.GetFullPath(), ev.Key), obj);
            onObjectCreatedCommand.Execute((ev.Key, obj));
        }

        private void OnSaveDataEntryRemove(DictionaryRemoveEvent<string, SaveEntry> ev, SaveGroup group)
        {
            group.UnregisterObject(ev.Key);

            if (objects.Remove((group.GetFullPath(), ev.Key), out var obj))
                DestroyObject(obj);
        }

        private void OnSaveDataEntryReplace(DictionaryReplaceEvent<string, SaveEntry> ev, SaveGroup group)
        {
            var removeEv = new DictionaryRemoveEvent<string, SaveEntry>(ev.Key, ev.OldValue);
            OnSaveDataEntryRemove(removeEv, group);

            var addEv = new DictionaryAddEvent<string, SaveEntry>(ev.Key, ev.NewValue);
            OnSaveDataEntryAdd(addEv, group);
        }

        private void OnGroupAdd(DictionaryAddEvent<string, SaveGroup> ev)
        {
            var bindings = groupBindings.GetOrCreateNew(ev.Value.GetFullPath());

            ev.Value.SaveData.SaveEntries.ObserveDictionaryAdd(disposeTokenSource.Token)
                .Subscribe(ev.Value, OnSaveDataEntryAdd)
                .AddTo(bindings);

            ev.Value.SaveData.SaveEntries.ObserveDictionaryRemove(disposeTokenSource.Token)
                .Subscribe(ev.Value, OnSaveDataEntryRemove)
                .AddTo(bindings);

            ev.Value.SaveData.SaveEntries.ObserveDictionaryReplace(disposeTokenSource.Token)
                .Subscribe(ev.Value, OnSaveDataEntryReplace)
                .AddTo(bindings);
        }

        private void OnCatalogAdd(DictionaryAddEvent<string, SaveCatalog> ev)
        {
            var bindings = catalogBindings.GetOrCreateNew(ev.Value.GetFullPath());

            ev.Value.Groups.ObserveDictionaryAdd(disposeTokenSource.Token)
                .Subscribe(OnGroupAdd)
                .AddTo(bindings);
        }

        private void OnArchiveAdd(DictionaryAddEvent<string, SaveArchive> ev)
        {
            var bindings = archiveBindings.GetOrCreateNew(ev.Value.Path);

            ev.Value.Catalogs.ObserveDictionaryAdd(disposeTokenSource.Token)
                .Subscribe(OnCatalogAdd)
                .AddTo(bindings);
        }

        private void BindArchiveAdd()
        {
            SaveSystem.Archives.ObserveDictionaryAdd(disposeTokenSource.Token)
                .Subscribe(OnArchiveAdd)
                .AddTo(bindings);
        }

        private void OnGroupRemove(DictionaryRemoveEvent<string, SaveGroup> ev)
        {
            if (groupBindings.Remove(ev.Value.GetFullPath(), out var bindings))
                bindings.Dispose();
        }

        private void OnCatalogRemove(DictionaryRemoveEvent<string, SaveCatalog> ev)
        {
            if (catalogBindings.Remove(ev.Value.GetFullPath(), out var bindings))
                bindings.Dispose();
        }

        private void OnArchiveRemove(DictionaryRemoveEvent<string, SaveArchive> ev)
        {
            if (archiveBindings.Remove(ev.Value.Path, out var bindings))
                bindings.Dispose();
        }

        private void BindArchiveRemove()
        {
            SaveSystem.Archives.ObserveDictionaryRemove(disposeTokenSource.Token)
                .Subscribe(OnArchiveRemove)
                .AddTo(bindings);
        }

        private void OnArchveReplace(DictionaryReplaceEvent<string, SaveArchive> ev)
        {
            var removeEv = new DictionaryRemoveEvent<string, SaveArchive>(ev.Key, ev.OldValue);
            OnArchiveRemove(removeEv);

            var addEv = new DictionaryAddEvent<string, SaveArchive>(ev.Key, ev.NewValue);
            OnArchiveAdd(addEv);
        }

        private void BindArchiveReplace()
        {
            SaveSystem.Archives.ObserveDictionaryReplace(disposeTokenSource.Token)
                .Subscribe(OnArchveReplace)
                .AddTo(bindings);
        }

        private void OnArchivesClear(Unit unit)
        {
            archiveBindings.Values.DisposeEach();
            catalogBindings.Values.DisposeEach();
            groupBindings.Values.DisposeEach();

            foreach (var obj in objects)
                DestroyObject(obj.Value);
        }

        private void BindArchivesClear()
        {
            SaveSystem.Archives.ObserveClear(disposeTokenSource.Token)
                .Subscribe(OnArchivesClear)
                .AddTo(bindings);
        }
    }
}
