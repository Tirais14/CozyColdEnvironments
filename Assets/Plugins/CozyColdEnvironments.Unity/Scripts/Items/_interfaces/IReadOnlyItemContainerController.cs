using CCEnvs.Linq;
using CCEnvs.TypeMatching;
using R3;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

#nullable enable
namespace CCEnvs.UnityX.Items
{
    public interface IReadOnlyItemContainerController
    {
        IItemContainer this[int id] { get; }

        IEnumerable<KeyValuePair<int, IItemContainer>> Containers { get; }

        IEnumerable<IItemContainer> OrderedContainers { get; }

        /// <summary>
        /// Used for cloning when <see cref="AutoSize"/> is true
        /// </summary>
        IItemContainer? ContainerSample { get; }

        /// <summary>
        /// Automatically add container if item not fit in existing containers
        /// </summary>
        bool AutoSize { get; }

        int ContainerCount { get; }
        int EmptyContainerCount { get; }
        int OccupiedContainerCount { get; }

        IList<LargeReadOnlyItemContainer> GetCompactedContainers();

        IList<IItemContainer> GetOccupiedContainers();

        IItemContainer GetContainer(int id);

        IItemContainer GetContainerAt(int index);

        bool TryGetContainer(int id, [NotNullWhen(true)] out IItemContainer? container);

        bool TryFindContainer(IItem item, [NotNullWhen(true)] out IItemContainer? result);

        bool ContainsContainer(IItemContainer container);
        bool ContainsContainer(int? id);

        /// <summary>
        /// Observing any container changes
        /// </summary>
        /// <returns></returns>
        Observable<Unit> ObserveContent();
    }

    public interface IReadOnlyItemContainerController<TItem, TContainer> : IReadOnlyItemContainerController
        where TItem : IItem
        where TContainer : IItemContainer
    {
        new TContainer this[int id] { get; }

        new IEnumerable<KeyValuePair<int, TContainer>> Containers { get; }

        new IEnumerable<TContainer> OrderedContainers { get; }

        new TContainer? ContainerSample { get;}

        IItemContainer IReadOnlyItemContainerController.this[int id] => this[id];

        IItemContainer? IReadOnlyItemContainerController.ContainerSample {
            get => ContainerSample;
            set => ContainerSample.As<TContainer>();
        }

        IEnumerable<KeyValuePair<int, IItemContainer>> IReadOnlyItemContainerController.Containers {
            get => Containers.Select(x => KeyValuePair.Create(x.Key, (IItemContainer)x.Value));
        }

        IEnumerable<IItemContainer> IReadOnlyItemContainerController.OrderedContainers => OrderedContainers.Select(x => (IItemContainer)x);

        new IList<LargeReadOnlyItemContainer<TItem>> GetCompactedContainers();

        new IList<TContainer> GetOccupiedContainers();

        new TContainer GetContainer(int id);

        new TContainer GetContainerAt(int index);

        bool TryGetContainer(int id, [NotNullWhen(true)] out TContainer? container);

        bool TryFindContainer(TItem item, [NotNullWhen(true)] out TContainer? result);

        IList<LargeReadOnlyItemContainer> IReadOnlyItemContainerController.GetCompactedContainers()
        {
            return GetCompactedContainers().Select(container => container.AsUntyped()).ToArray();
        }

        IList<IItemContainer> IReadOnlyItemContainerController.GetOccupiedContainers()
        {
            return GetOccupiedContainers().Cast<IItemContainer>().ToArray();
        }

        IItemContainer IReadOnlyItemContainerController.GetContainer(int id) => GetContainer(id);

        IItemContainer IReadOnlyItemContainerController.GetContainerAt(int index) => GetContainerAt(index);

        bool IReadOnlyItemContainerController.TryGetContainer(int id, [NotNullWhen(true)] out IItemContainer? container)
        {
            if (!TryGetContainer(id, out TContainer? typedContainer))
            {
                container = null;
                return false;
            }

            container = typedContainer;
            return true;
        }

        bool IReadOnlyItemContainerController.TryFindContainer(IItem item, [NotNullWhen(true)] out IItemContainer? result)
        {
            CC.Guard.IsNotNull(item, nameof(item));

            if (item.IsNot<TItem>(out var typedItem)
                || !TryFindContainer(typedItem, out var container))
            {
                result = null;
                return false;
            }

            result = container;
            return true;
        }
    }

    public static class IReadOnlyItemContainerControllerExtensions
    {
        public static IEnumerator<IItemContainer> GetEnumerator(this IReadOnlyItemContainerController controller)
        {
            CC.Guard.IsNotNullSource(controller);
            return controller.Containers.SelectValue().GetEnumerator();
        }

        public static IEnumerator<TItemContainer> GetEnumerator<TItem, TItemContainer>(
            this IReadOnlyItemContainerController<TItem, TItemContainer> controller
            )

            where TItem : IItem
            where TItemContainer : IItemContainer<TItem>
        {
            CC.Guard.IsNotNullSource(controller);
            return controller.Containers.SelectValue().GetEnumerator();
        }
    }
}
