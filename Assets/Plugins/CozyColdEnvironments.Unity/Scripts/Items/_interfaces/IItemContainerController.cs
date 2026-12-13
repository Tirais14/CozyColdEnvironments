using CCEnvs.TypeMatching;
using R3;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable enable
namespace CCEnvs.UnityX.Items
{
    public interface IItemContainerController : IReadOnlyItemContainerController
    {
        /// <summary>
        /// Used for cloning when <see cref="AutoSize"/> is true
        /// </summary>
        new IItemContainer? ContainerSample { get; set; }

        /// <summary>
        /// Automatically add container if item not fit in existing containers
        /// </summary>
        new bool AutoSize { get; set; }

        IItemContainer? IReadOnlyItemContainerController.ContainerSample => ContainerSample;

        bool IReadOnlyItemContainerController.AutoSize => AutoSize;

        int AddContainer(IItemContainer container, int? id = null);

        void AddContainers(IEnumerable<IItemContainer> containers);
        void AddContainers(IEnumerable<(IItemContainer Value, int? ID)> containers);
        void AddContainers(IEnumerable<IItemContainer> containers, out IList<int> ids);
        void AddContainers(IEnumerable<(IItemContainer Value, int? ID)> containers, out IList<int> ids);

        bool RemoveContainer(int id);

        void ClearContainers();

        void RemoveContainerCount(int count);
        void RemoveContainerCount(int count, out IList<IItemContainer> removed);

        void InstantiateContainers(int count, IItemContainer? cloneExample = default);
        void InstantiateContainers(int count, out IList<IItemContainer> results, IItemContainer? cloneExample = default);

        void SetContainerCount(int count, IItemContainer? cloneExample = default);
        void SetContainerCount(int count, out IList<IItemContainer> changed, IItemContainer? cloneExample = default);

        Observable<InventoryContainerAddEvent> ObserveContainerAdd();

        Observable<InventoryContainerRemoveEvent> ObserveContainerRemove();

        Observable<InventoryContainerReplaceEvent> ObserveContainerReplace();

        Observable<Unit> ObserveClear();
    }

    public interface IItemContainerController<TItem, TContainer> : IItemContainerController, IReadOnlyItemContainerController<TItem, TContainer>
        where TItem : IItem
        where TContainer : IItemContainer
    {
        /// <summary>
        /// Used for cloning when <see cref="AutoSize"/> is true
        /// </summary>
        new TContainer? ContainerSample { get; set; }

        TContainer? IReadOnlyItemContainerController<TItem, TContainer>.ContainerSample => ContainerSample;
        IItemContainer? IItemContainerController.ContainerSample {
            get => ContainerSample;
            set => ContainerSample = value.As<TContainer>();
        }
        IItemContainer? IReadOnlyItemContainerController.ContainerSample => ContainerSample;

        int AddContainer(TContainer itemContainer, int? id = null);

        void AddContainers(IEnumerable<TContainer> containers);
        void AddContainers(IEnumerable<(TContainer Value, int? ID)> containers);
        void AddContainers(
            IEnumerable<TContainer> containers,
            out IList<int> ids
            );
        void AddContainers(
            IEnumerable<(TContainer Value, int? ID)> containers,
            out IList<int> ids
            );

        void InstantiateContainers(int count, TContainer? cloneExample = default);
        void InstantiateContainers(int count, out IList<TContainer> results, TContainer? cloneExample = default);

        void SetContainerCount(int count, TContainer? cloneExample = default);
        void SetContainerCount(int count, out IList<TContainer> changed, TContainer? cloneExample = default);

        void RemoveContainerCount(int count, out IList<TContainer> removed);

        new Observable<InventoryContainerAddEvent<TContainer>> ObserveContainerAdd();

        new Observable<InventoryContainerRemoveEvent<TContainer>> ObserveContainerRemove();

        new Observable<InventoryContainerReplaceEvent<TContainer>> ObserveContainerReplace();

        int IItemContainerController.AddContainer(IItemContainer itemContainer, int? id)
        {
            return AddContainer(itemContainer.CastTo<TContainer>());
        }

        void IItemContainerController.AddContainers(IEnumerable<IItemContainer> containers)
        {
            CC.Guard.IsNotNull(containers, nameof(containers));
            AddContainers(containers.OfType<TContainer>());
        }
        void IItemContainerController.AddContainers(IEnumerable<(IItemContainer Value, int? ID)> containers)
        {
            CC.Guard.IsNotNull(containers, nameof(containers));

            IEnumerable<(TContainer Value, int? ID)> typedContainers = containers.Where(container => container.Value.Is<TContainer>())
                .Select(container => (container.Value.CastTo<TContainer>(), container.ID));

            AddContainers(typedContainers);
        }
        void IItemContainerController.AddContainers(IEnumerable<IItemContainer> containers, out IList<int> ids)
        {
            CC.Guard.IsNotNull(containers, nameof(containers));
            AddContainers(containers.OfType<TContainer>(), out ids);
        }
        void IItemContainerController.AddContainers(IEnumerable<(IItemContainer Value, int? ID)> containers, out IList<int> ids)
        {
            CC.Guard.IsNotNull(containers, nameof(containers));

            IEnumerable<(TContainer Value, int? ID)> typedContainers = containers.Where(container => container.Value.Is<TContainer>())
                .Select(container => (container.Value.CastTo<TContainer>(), container.ID));

            AddContainers(
                typedContainers,
                out ids
                );
        }

        void IItemContainerController.InstantiateContainers(int count, IItemContainer? cloneExample)
        {
            InstantiateContainers(count, cloneExample.As<TContainer>());
        }
        void IItemContainerController.InstantiateContainers(int count, out IList<IItemContainer> results, IItemContainer? cloneExample)
        {
            InstantiateContainers(
                count,
                out IList<TContainer> typedResults,
                cloneExample.As<TContainer>()
                );

            results = typedResults.Cast<IItemContainer>().ToArray();
        }

        void IItemContainerController.SetContainerCount(int count, IItemContainer? cloneExample)
        {
            SetContainerCount(count, cloneExample.As<TContainer>());
        }
        void IItemContainerController.SetContainerCount(int count, out IList<IItemContainer> changed, IItemContainer? cloneExample)
        {
            SetContainerCount(
                count,
                out IList<TContainer> typedChanged,
                cloneExample.As<TContainer>()
                );

            changed = typedChanged.Cast<IItemContainer>().ToArray();
        }

        void IItemContainerController.RemoveContainerCount(int count, out IList<IItemContainer> removed)
        {
            RemoveContainerCount(count, out IList<TContainer> typedRemoved);

            removed = typedRemoved.Cast<IItemContainer>().ToArray();
        }

        Observable<InventoryContainerAddEvent> IItemContainerController.ObserveContainerAdd()
        {
            return ObserveContainerAdd().Select(ev => new InventoryContainerAddEvent
            {
                ID = ev.ID,
                Container = ev.Container
            });
        }

        Observable<InventoryContainerRemoveEvent> IItemContainerController.ObserveContainerRemove()
        {
            return ObserveContainerRemove().Select(ev => new InventoryContainerRemoveEvent
            {
                ID = ev.ID,
                Container = ev.Container
            });
        }

        Observable<InventoryContainerReplaceEvent> IItemContainerController.ObserveContainerReplace()
        {
            return ObserveContainerReplace().Select(ev => new InventoryContainerReplaceEvent
            {
                ID = ev.ID,
                OldContainer = ev.OldContainer,
                NewContainer = ev.NewContainer
            });
        }
    }
}
