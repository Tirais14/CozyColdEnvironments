#nullable enable
using CCEnvs.Linq;
using CCEnvs.TypeMatching;
using R3;
using System.Linq;

namespace CCEnvs.UnityX.Items
{
    public interface IInventory
        :
        IShallowCloneable<IInventory>,
        IReadOnlyInventory,
        IItemContainerController
    {
        ReadOnlyItemContainer TakeItem(IItem? item, int count);
        LargeReadOnlyItemContainer TakeItem(IItem? item, long count);
        LargeReadOnlyItemContainer TakeItem(IItem? item);

        LargeReadOnlyItemContainer PutItem(IItem? item, long count = 1);
        ReadOnlyItemContainer PutItem(IItemContainerInfo containerInfo);
        ReadOnlyItemContainer PutItem(ReadOnlyItemContainer readOnlyContainer);
        LargeReadOnlyItemContainer PutItem(LargeReadOnlyItemContainer readOnlyContainer);

        ReadOnlyItemContainer PutItemFrom(IItemContainer container);
        ReadOnlyItemContainer PutItemFrom(IItemContainer container, int count);

        Observable<InventoryPutItemEvent> ObservePutItem();

        Observable<InventoryTakeItemEvent> ObserveTakeItem();
    }
    public interface IInventory<TItem, TContainer>
        :
        IInventory,
        IReadOnlyInventory<TItem, TContainer>,
        IItemContainerController<TItem, TContainer>

        where TItem : IItem
        where TContainer : IItemContainer<TItem>
    {
        ReadOnlyItemContainer<TItem> TakeItem(TItem? item, int count);
        LargeReadOnlyItemContainer<TItem> TakeItem(TItem? item, long count);
        LargeReadOnlyItemContainer<TItem> TakeItem(TItem? item);

        LargeReadOnlyItemContainer<TItem> PutItem(TItem? item, long count = 1);
        ReadOnlyItemContainer<TItem> PutItem(IItemContainerInfo<TItem> containerInfo);
        ReadOnlyItemContainer<TItem> PutItem(ReadOnlyItemContainer<TItem> readOnlyContainer);
        LargeReadOnlyItemContainer<TItem> PutItem(LargeReadOnlyItemContainer<TItem> readOnlyContainer);

        ReadOnlyItemContainer<TItem> PutItemFrom(IItemContainer<TItem> container);

        new Observable<InventoryPutItemEvent<TItem, TContainer>> ObservePutItem();

        new Observable<InventoryTakeItemEvent<TItem, TContainer>> ObserveTakeItem();

        LargeReadOnlyItemContainer IInventory.PutItem(IItem? item, long itemCount)
        {
            return PutItem(item.As<TItem>(), itemCount);
        }
        ReadOnlyItemContainer IInventory.PutItem(IItemContainerInfo containerInfo)
        {
            if (containerInfo.IsNot<IItemContainer<TItem>>(out var typedContainerInfo))
                return ReadOnlyItemContainer.Empty;

            return PutItem(typedContainerInfo);
        }
        ReadOnlyItemContainer IInventory.PutItem(ReadOnlyItemContainer readOnlyContainer)
        {
            return PutItem(readOnlyContainer.Convert<TItem>());
        }
        LargeReadOnlyItemContainer IInventory.PutItem(LargeReadOnlyItemContainer readOnlyContainer)
        {
            return PutItem(readOnlyContainer.Convert<TItem>());
        }

        ReadOnlyItemContainer IInventory.PutItemFrom(IItemContainer container)
        {
            if (container.IsNot<IItemContainer<TItem>>(out var typedContainer))
                return ReadOnlyItemContainer.Empty;

            return PutItemFrom(typedContainer);
        }

        ReadOnlyItemContainer IInventory.PutItemFrom(IItemContainer container, int count)
        {
            if (container.IsNot<IItemContainer<TItem>>(out var typedContainer))
                return ReadOnlyItemContainer.Empty;

            return PutItemFrom(typedContainer, count);
        }

        LargeReadOnlyItemContainer IInventory.TakeItem(IItem? item)
        {
            return TakeItem(item.As<TItem>());
        }
        LargeReadOnlyItemContainer IInventory.TakeItem(IItem? item, long count)
        {
            return TakeItem(item.As<TItem>(), count);
        }
        ReadOnlyItemContainer IInventory.TakeItem(IItem? item, int count)
        {
            return TakeItem(item.As<TItem>(), count);
        }

        Observable<InventoryPutItemEvent> IInventory.ObservePutItem()
        {
            return ObservePutItem().Select(ev => ev.AsUntyped());
        }

        Observable<InventoryTakeItemEvent> IInventory.ObserveTakeItem()
        {
            return ObserveTakeItem().Select(ev => ev.AsUntyped());
        }
    }
}
