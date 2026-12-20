using CCEnvs.Collections;
using CCEnvs.Disposables;
using CCEnvs.Threading;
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

        private readonly Dictionary<string, object> objects = new();

        public SaveObjectCreator()
        {

        }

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
        }

        private void OnGroupObjectAdd(DictionaryAddEvent<string, object> ev)
        {

        }

        private void OnGroupAdd(DictionaryAddEvent<string, SaveGroup> ev)
        {
            var bindings = groupBindings.GetOrCreateNew(ev.Value.Name);

            ev.Value.ObservableObjects.ObserveDictionaryAdd(disposeTokenSource.Token)
                .Subscribe(OnGroupObjectAdd)
                .AddTo()
        }

        private void OnCatalogAdd(DictionaryAddEvent<string, SaveCatalog> ev)
        {
            var bindings = catalogBindings.GetOrCreateNew(ev.Value.Path);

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
            SaveSystem.Archives.ObserveAdd(disposeTokenSource.Token)
                .Subscribe()
        }

        private void BindCatalogAdd()
        {
            
        }
    }
}
