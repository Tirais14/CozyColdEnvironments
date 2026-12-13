#nullable enable
using CCEnvs.TypeMatching;
using System.Collections.Generic;

namespace CCEnvs.UnityX.Items
{
    public interface IReadOnlyInventory : IReadOnlyItemContainerController
    {
        bool ContainsItem();
        bool ContainsItem(IItem? item);
        bool ContainsItem(
            IItem? item,
            long count,
            ItemCountCheckType itemCountCheckType = ItemCountCheckType.Default
            );

        bool ContainsItemSequence(
            IReadOnlyList<InventoryItemSequenceSearchNode> items,
            int offset = 0
            );

        bool CanPutItem();
        bool CanPutItem(IItem? item);
        bool CanPutItem(IItem? item, long count);

        void EnsureFreeSpace(
            long targetSpace,
            IItem? item = default,
            IItemContainer? cloneExample = default
            );

        long GetItemCount(IItem? item);

        long GetFreeSpace(IItem? item);
    }

    public interface IReadOnlyInventory<TItem, TContainer> : IReadOnlyInventory, IReadOnlyItemContainerController<TItem, TContainer>
        where TItem : IItem
        where TContainer : IItemContainer
    {
        bool ContainsItem(TItem? item);
        bool ContainsItem(
            TItem? item,
            long count,
            ItemCountCheckType itemCountCheckType = ItemCountCheckType.Default
            );

        bool CanPutItem(TItem? item);
        bool CanPutItem(TItem? item, long count);

        void EnsureFreeSpace(
            long targetSpace,
            TItem? item = default,
            TContainer? cloneExample = default
            );

        long GetItemCount(TItem? item);

        long GetFreeSpace(TItem? item);

        bool IReadOnlyInventory.ContainsItem(IItem? item)
        {
            return item.Is<TItem>(out var typedItem) && ContainsItem(typedItem);
        }
        bool IReadOnlyInventory.ContainsItem(IItem? item, long count, ItemCountCheckType itemCountCheckType)
        {
            return item.Is<TItem>(out var typedItem) && ContainsItem(typedItem, count, itemCountCheckType);
        }

        bool IReadOnlyInventory.CanPutItem(IItem? item)
        {
            return item.Is<TItem>(out var typedItem) && CanPutItem(typedItem);
        }
        bool IReadOnlyInventory.CanPutItem(IItem? item, long count)
        {
            return item.Is<TItem>(out var typedItem) && ContainsItem(typedItem, count);
        }

        void IReadOnlyInventory.EnsureFreeSpace(
            long targetSpace,
            IItem? item,
            IItemContainer? cloneExample
            )
        {
            EnsureFreeSpace(
                targetSpace,
                item.As<TItem>(),
                cloneExample.As<TContainer>()
                );
        }

        long IReadOnlyInventory.GetItemCount(IItem? item)
        {
            return GetItemCount(item.As<TItem>());
        }

        long IReadOnlyInventory.GetFreeSpace(IItem? item)
        {
            return GetFreeSpace(item.As<TItem>());
        }
    }
}
