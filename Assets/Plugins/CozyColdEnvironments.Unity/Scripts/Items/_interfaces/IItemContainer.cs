#nullable enable
using CCEnvs.Pools;
using CCEnvs.TypeMatching;
using Unity.Scripting.LifecycleManagement.CodeGen;

namespace CCEnvs.UnityX.Items
{
    public interface IItemContainer
        :
        IItemAccessor,
        IItemContainerInfo,
        IIDProvider<int?>,
        IShallowCloneable<IItemContainer>
    {
        bool IsReadOnlyContainer { get; }
        bool IgnoreMaxItemCount { get; set; }

        int Capacity { get; set; }

        new int? ID { get; set; }

        int? IIDProvider<int?>.ID => ID;

        IInventory? ParentInventory { get; }

        void SetParentInventory(IInventory? inventory);
    }

    public interface IItemContainer<TItem>
        :
        IItemContainer,
        IItemAccessor<TItem>,
        IItemContainerInfo<TItem>

        where TItem : IItem
    {
    }

    public static class IItemContainerExtensions
    {
        public static ReadOnlyItemContainer ToReadOnly(this IItemContainer container)
        {
            CC.Guard.IsNotNull(container, nameof(container));
            return new ReadOnlyItemContainer(container.Item, container.ItemCount);
        }

        public static ReadOnlyItemContainer<TItem> ToReadOnly<TItem>(this IItemContainer<TItem> container)
            where TItem : IItem
        {
            CC.Guard.IsNotNull(container, nameof(container));
            return new ReadOnlyItemContainer<TItem>(container.Item, container.ItemCount);
        }

        public static ReadOnlyItemContainer TakeItemIncludeParentInventory(this IItemContainer container, out IItemContainer? nextContainer, int count = 1, bool strict = true)
        {
            CC.Guard.IsNotNull(container, nameof(container));
            nextContainer = null;

            if (container.IsEmpty || container.Item.IsNull(out var item))
                return ReadOnlyItemContainer.Empty;

            var takenItems = container.TakeItem(count, false);

            static ReadOnlyItemContainer takeFromInventory(IInventory inventory, IItem item, int count, out IItemContainer? nextContainer, bool strict)
            {
                nextContainer = null;
                using var containers = new PooledList<IItemContainer>(null);
                int totalCount = 0;

                foreach (var container in inventory)
                {
                    if (!container.ContainsItem(item))
                        continue;

                    totalCount += container.ItemCount;
                    containers.Add(container);

                    if (totalCount > count)
                        break;
                }

                if (strict && totalCount < count)
                    return ReadOnlyItemContainer.Empty;

                var takenItems = ReadOnlyItemContainer.Empty;

                if (containers.Count == 0)
                    return takenItems;

                for (int i = 0; i < containers.Count; i++)
                {
                    var container = containers[i];
                    nextContainer = container;

                    if (count <= 0)
                        break;

                    var containerTakenItems = container.TakeItem(count);
                    count -= containerTakenItems.ItemCount;

                    takenItems = new ReadOnlyItemContainer(item, takenItems.ItemCount + containerTakenItems.ItemCount);
                }

                if (nextContainer.IsNull() || nextContainer.IsEmpty)
                    nextContainer = null;

                return takenItems;
            }

            bool isFailed = false;

            if (takenItems.ItemCount < count)
            {
                if (container.ParentInventory.IsNotNull())
                {
                    int restItemCount = count - takenItems.ItemCount;

                    if (strict && container.ParentInventory.GetItemCount(item) < restItemCount)
                        isFailed = true;
                    else
                    {
                        var inventoryTakenItems = takeFromInventory(container.ParentInventory, item, restItemCount, out nextContainer, strict);
                        takenItems = new ReadOnlyItemContainer(item, takenItems.ItemCount + inventoryTakenItems.ItemCount);
                    }
                }
                else if (strict)
                    isFailed = true;
            }
            else
                nextContainer = container;

            if (isFailed)
            {
                container.PutItem(takenItems);
                takenItems = ReadOnlyItemContainer.Empty;
                nextContainer = null;
            }

            return takenItems;
        }

        public static ReadOnlyItemContainer<TItem> TakeItemIncludeParentInventory<TContainer, TItem>(this TContainer container, out TContainer? nextContainer, int count = 1, bool strict = true)
            where TItem : IItem
            where TContainer : IItemContainer<TItem>
        {
            CC.Guard.IsNotNull(container, nameof(container));
            nextContainer = default;

            if (container.IsEmpty || container.Item.IsNull(out var item))
                return ReadOnlyItemContainer<TItem>.Empty;

            var takenItems = container.TakeItem(count, false);

            static ReadOnlyItemContainer<TItem> takeFromInventory(IInventory<TItem, TContainer> inventory, TItem item, int count, out TContainer? nextContainer, bool strict)
            {
                nextContainer = default;
                using var containers = new PooledList<TContainer>(null);
                int totalCount = 0;

                foreach (var container in inventory.GetOccupiedContainers())
                {
                    if (!container.ContainsItem(item))
                        continue;

                    totalCount += container.ItemCount;
                    containers.Add(container);

                    if (totalCount > count)
                        break;
                }

                if (strict && totalCount < count)
                    return ReadOnlyItemContainer<TItem>.Empty;

                var takenItems = ReadOnlyItemContainer<TItem>.Empty;

                if (containers.Count == 0)
                    return takenItems;

                for (int i = 0; i < containers.Count; i++)
                {
                    var container = containers[i];
                    nextContainer = container;

                    if (count <= 0)
                        break;

                    var containerTakenItems = container.TakeItem(count);
                    count -= containerTakenItems.ItemCount;

                    takenItems = new ReadOnlyItemContainer<TItem>(item, takenItems.ItemCount + containerTakenItems.ItemCount);
                }

                if (nextContainer.IsNull() || nextContainer.IsEmpty)
                    nextContainer = default;

                return takenItems;
            }

            bool isFailed = false;

            if (takenItems.ItemCount < count)
            {
                if (container.ParentInventory.Is<IInventory<TItem, TContainer>>(out var parentInventory))
                {
                    int restItemCount = count - takenItems.ItemCount;

                    if (strict && parentInventory.GetItemCount(item) < restItemCount)
                        isFailed = true;
                    else
                    {
                        var inventoryTakenItems = takeFromInventory(parentInventory, item, restItemCount, out nextContainer, strict);
                        takenItems = new ReadOnlyItemContainer<TItem>(item, takenItems.ItemCount + inventoryTakenItems.ItemCount);
                    }
                }
                else if (strict)
                    isFailed = true;
            }
            else
                nextContainer = container;

            if (isFailed)
            {
                container.PutItem(takenItems);
                takenItems = ReadOnlyItemContainer<TItem>.Empty;
                nextContainer = default;
            }

            return takenItems;
        }
    }

    //public static class IItemContainerExtensions
    //{
    //    public static ReadOnlyItemContainer<IItem> TakeItemOrFromParentInventory()
    //}
}
