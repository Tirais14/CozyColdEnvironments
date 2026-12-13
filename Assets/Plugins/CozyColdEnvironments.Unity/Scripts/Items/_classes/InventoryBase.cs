using CCEnvs.Collections;
using CCEnvs.Diagnostics;
using CCEnvs.FuncLanguage;
using CCEnvs.Linq;
using CCEnvs.Pools;
using CCEnvs.Threading;
using CCEnvs.TypeMatching;
using ObservableCollections;
using R3;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;

#nullable enable
namespace CCEnvs.UnityX.Items
{
    public abstract class InventoryBase<
        TItem,
        TContainer,
        TInputItemContainer,
        TInputItemContainerInfo,
        TReadOnlyItemContainer,
        TLargeReadOnlyItemContainer,
        TContainerAddEvent,
        TContainerRemoveEvent,
        TContainerReplaceEvent,
        TPutItemEvent,
        TTakeItemEvent
        >

        where TItem : class, IItem
        where TContainer : class, IItemContainer
        where TInputItemContainer : IItemContainer
        where TInputItemContainerInfo : IItemContainerInfo
        where TReadOnlyItemContainer : struct, IItemContainerInfo
        where TLargeReadOnlyItemContainer : struct, IItemContainerInfo
        where TContainerAddEvent : struct
        where TContainerRemoveEvent : struct
        where TContainerReplaceEvent : struct
        where TPutItemEvent : struct
        where TTakeItemEvent : struct
    {
        protected readonly struct InventoryContainer
            :
            IEquatable<InventoryContainer>,
            IComparable<InventoryContainer>
        {
            public TContainer Value { get; }

            public int Index { get; }

            public static bool operator ==(InventoryContainer left, InventoryContainer right)
            {
                return left.Equals(right);
            }

            public static bool operator !=(InventoryContainer left, InventoryContainer right)
            {
                return !(left == right);
            }

            public static bool operator <(InventoryContainer left, InventoryContainer right)
            {
                return left.CompareTo(right) < 0;
            }

            public static bool operator <=(InventoryContainer left, InventoryContainer right)
            {
                return left.CompareTo(right) <= 0;
            }

            public static bool operator >(InventoryContainer left, InventoryContainer right)
            {
                return left.CompareTo(right) > 0;
            }

            public static bool operator >=(InventoryContainer left, InventoryContainer right)
            {
                return left.CompareTo(right) >= 0;
            }

            public override bool Equals(object? obj)
            {
                return obj is InventoryContainer container && Equals(container);
            }

            public bool Equals(InventoryContainer other)
            {
                return EqualityComparer<TContainer>.Default.Equals(Value, other.Value) &&
                       Index == other.Index;
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(Value, Index);
            }

            public int CompareTo(InventoryContainer other)
            {
                return Index.CompareTo(other.Index);
            }
        }

        private readonly Dictionary<TContainer, CompositeDisposable> containerDisposables;

        private readonly ObservableDictionary<int, TContainer> containers;

        private readonly List<TContainer> indexedContainers = new();

        private readonly Dictionary<TItem, List<TContainer>> occupiedContainers = new();

        private readonly CancellationTokenSource disposeCancellationTokenSource = new();

        private ReactiveCommand<TPutItemEvent>? onContainerPutItem;
        private ReactiveCommand<TTakeItemEvent>? onContainerTakeItem;

        private IDisposable? containerAddBinding;
        private IDisposable? containerRemoveBinding;
        private IDisposable? containerReplaceBinding;
        private IDisposable? containersClearBinding;

        private bool autoSize;

        public TContainer this[int id] => containers[id];

        public bool IsEmpty {
            get
            {
                foreach (var containers in occupiedContainers.Values)
                    for (int i = 0; i < containers.Count; i++)
                        if (!containers[i].IsEmpty)
                            return false;

                return true;
            }
        }
        public bool IsFull {
            get
            {
                if (OccupiedContainerCount == 0 && ContainerCount >= 1)
                    return false;

                foreach (var containers in occupiedContainers.Values)
                    for (int i = 0; i < containers.Count; i++)
                        if (!containers[i].IsFull)
                            return false;

                return true;
            }
        }
        public bool AutoSize {
            get => autoSize && ContainerSample.IsNotNull();
            set => autoSize = value;
        }

        public int ContainerCount => containers.Count;
        public int EmptyContainerCount {
            get
            {
                int occupiedContainerCount = 0;

                foreach (var contaienrs in occupiedContainers.Values)
                    occupiedContainerCount += contaienrs.Count;

                return Math.Max(ContainerCount - occupiedContainerCount, 0);
            }
        }
        public int OccupiedContainerCount => ContainerCount - EmptyContainerCount;

        public IEnumerable<KeyValuePair<int, TContainer>> Containers => containers;
        public IEnumerable<TContainer> OrderedContainers => indexedContainers;

        public TContainer? ContainerSample { get; set; }

        public IEqualityComparer<TContainer?> ContainerComaprer => containerDisposables.Comparer!;

        protected CancellationToken DisposeCancellationToken => disposeCancellationTokenSource.Token;

        protected InventoryBase(
            int collectionCapacity = 4,
            IEqualityComparer<TContainer?>? containerComparer = null,
            IEnumerable<TContainer>? initialContainers = null
            )
        {
            containerComparer ??= ReferenceEqualityComparer<TContainer>.Default!;

            containers = new ObservableDictionary<int, TContainer>(collectionCapacity, null);
            containerDisposables = new Dictionary<TContainer, CompositeDisposable>(collectionCapacity, containerComparer);

            BindContainerAdd();
            BindContainerRemove();
            BindContainerReplace();
            BindContainersClear();

            if (initialContainers.IsNotNull())
                AddContainers(initialContainers);
        }

        protected InventoryBase(
            ICollection<TContainer> initialContainers,
            IEqualityComparer<TContainer?>? containerComparer = null
            )
            :
            this(
                initialContainers.Count,
                containerComparer,
                initialContainers
                )
        {
        }

        ~InventoryBase() => Dispose();

        public bool TryGetContainer(int id, [NotNullWhen(true)] out TContainer? container)
        {
            return containers.TryGetValue(id, out container);
        }

        public void ClearContainers()
        {
            foreach (var (_, cnt) in containers)
                cnt.Clear();
        }

        public TLargeReadOnlyItemContainer PutItem(TItem? item, long count = 1)
        {
            if (count <= 0 || item.IsNull())
                return CreateLargeReadOnlyItemContainer();

            if (AutoSize)
            {
                long targetItemCount = GetItemCount(item) + count;
                EnsureFreeSpace(targetItemCount, item);
            }

            static bool putItem(TItem item, ref long count, TContainer container)
            {
                count = container.PutItem(item, count.ToInt()).ItemCount;
                return count >= 1;
            }

            long restCount = count;

            using (var sameItemContainers = GetContainersWithItemPooled(item, ignoreFull: true))
                foreach (var container in sameItemContainers)
                    if (!putItem(item, ref restCount, container))
                        return CreateLargeReadOnlyItemContainer();

            using (var emptyContainers = GetEmptyContainersPooled())
                foreach (var container in emptyContainers)
                    if (!putItem(item, ref restCount, container))
                        return CreateLargeReadOnlyItemContainer();

            return CreateLargeReadOnlyItemContainer(item, restCount);
        }
        public TReadOnlyItemContainer PutItem(TInputItemContainerInfo? containerInfo)
        {
            if (containerInfo.IsNull())
                return CreateReadOnlyItemContainer();

            return ConvertLargeToNormalReadOnlyContainer(PutItem(containerInfo.Item.CastTo<TItem>(), containerInfo.ItemCount));
        }
        public TReadOnlyItemContainer PutItem(TReadOnlyItemContainer readOnlyContainer)
        {
            if (readOnlyContainer.IsEmpty)
                return CreateReadOnlyItemContainer();

            return ConvertLargeToNormalReadOnlyContainer(PutItem(readOnlyContainer.Item.CastTo<TItem>()!, readOnlyContainer.ItemCount));
        }
        [DebuggerStepThrough]
        public TLargeReadOnlyItemContainer PutItem(TLargeReadOnlyItemContainer readOnlyContainer)
        {
            return PutItem(
                GetItemFromReadOnlyContainer(readOnlyContainer),
                GetItemCountFromReadOnlytContainer(readOnlyContainer)
                );
        }

        public TReadOnlyItemContainer PutItemFrom(TInputItemContainer? container, int count)
        {
            CC.Guard.IsNotNull(container, nameof(container));

            if (count <= 0 || container.IsEmpty)
                return CreateReadOnlyItemContainer();

            ReadOnlyItemContainer containerItems = container.TakeItem(count);
            TLargeReadOnlyItemContainer notFitItems = PutItem(containerItems.Item.CastTo<TItem>(), containerItems.ItemCount);
            ReadOnlyItemContainer restItems = container.PutItem(notFitItems);

            return CreateReadOnlyItemContainer(restItems.Item.CastTo<TItem>(), restItems.ItemCount);
        }
        public TReadOnlyItemContainer PutItemFrom(TInputItemContainer? container)
        {
            if (container.IsNull())
                return CreateReadOnlyItemContainer();

            return PutItemFrom(container, container.ItemCount);
        }

        public TReadOnlyItemContainer TakeItem(TItem? item, int count)
        {
            if (item.IsNull() ||
                count <= 0 ||
                !occupiedContainers.TryGetValue(item, out List<TContainer> containers))
            {
                return CreateReadOnlyItemContainer();
            }

            int takenCount = 0;
            ReadOnlyItemContainer takenItems;

            for (int i = 0; i < containers.Count; i++)
            {
                takenItems = containers[i].TakeItem(count);
                takenCount += takenItems.ItemCount;
                count -= takenCount;

                if (count <= 0)
                    break;
            }

            return CreateReadOnlyItemContainer(item, takenCount);
        }

        public TLargeReadOnlyItemContainer TakeItem(TItem? item, long count)
        {
            if (item.IsNull() ||
                count <= 0 ||
                !occupiedContainers.TryGetValue(item, out List<TContainer> containers))
            {
                return CreateLargeReadOnlyItemContainer();
            }

            long takenCount = 0;
            ReadOnlyItemContainer takenItems;

            for (int i = 0; i < containers.Count; i++)
            {
                takenItems = containers[i].TakeItem(count.ToInt());
                takenCount += takenItems.ItemCount;
                count -= takenCount;

                if (count <= 0)
                    break;
            }

            return CreateLargeReadOnlyItemContainer(item, takenCount);
        }
        public TLargeReadOnlyItemContainer TakeItem(TItem? item)
        {
            return TakeItem(item, long.MaxValue);
        }

        public void EnsureFreeSpace(
            long targetSpace,
            TItem? forItem = null,
            TContainer? cloneSample = null
            )
        {
            if (targetSpace <= 0)
                return;

            int containerCapacity = Math.Min(
                cloneSample.IfNull(ContainerSample).IfNotNull(container => container.Capacity),
                forItem.Maybe().Map(item => item.MaxItemCount).GetValue(int.MaxValue)
                );

            if (containerCapacity <= 0)
                throw new InvalidOperationException($"Invalid container capacity. Capacity: {containerCapacity}");

            if (GetFreeSpace(forItem) >= targetSpace)
                return;

            double targetContainerCountRaw = targetSpace / (double)containerCapacity;
            int targetContainerCount;

            if (targetContainerCountRaw >= int.MaxValue)
                targetContainerCount = int.MaxValue;
            else
                targetContainerCount = (int)Math.Ceiling(targetContainerCountRaw);

            InstantiateContainers(targetContainerCount, cloneSample);
        }

        public long GetFreeSpace(TItem? item)
        {
            if (item.IsNull())
                return 0;

            long freeSpace = 0;

            foreach (var container in FilterContainersWithItem(item, ignoreFull: true))
                freeSpace += container.FreeSpace;

            foreach (var container in FilterEmptyContainers())
            {
                if (!container.IgnoreMaxItemCount)
                    freeSpace += item.MaxItemCount;
                else
                    freeSpace += int.MaxValue;
            }

            return freeSpace;
        }

        public long GetItemCount(TItem? item)
        {
            if (item.IsNull() || !occupiedContainers.TryGetValue(item, out var containers))
                return 0;

            long count = 0;

            for (int i = 0; i < containers.Count; i++)
                count += containers[i].ItemCount;

            return count;
        }

        public IEnumerable<TContainer> FilterContainersWithItem(
            TItem item,
            bool ignoreFull = true
            )
        {
            CC.Guard.IsNotNull(item, nameof(item));

            if (item.IsNull()
                ||
                !occupiedContainers.TryGetValue(item, out var containers))
            {
                yield break;
            }

            for (int i = 0; i < containers.Count; i++)
            {
                TContainer container = containers[i];

                if (!EqualityComparer<TItem?>.Default.Equals(item, (TItem)container.Item!)
                    ||
                    (ignoreFull && container.IsFull))
                {
                    continue;
                }

                yield return container;
            }
        }

        public PooledList<TContainer> GetContainersWithItemPooled(
            TItem item,
            bool ignoreFull = true
            )
        {
            if (!occupiedContainers.TryGetValue(item, out List<TContainer> containersWithItem))
                return default;

            var results = new PooledList<TContainer>(containersWithItem.Count);

            for (int i = 0; i < containersWithItem.Count; i++)
            {
                TContainer container = containersWithItem[i];

                if (ignoreFull && container.IsFull)
                    continue;

                results.Add(container);
            }

            return results;
        }

        public PooledList<TContainer> GetEmptyContainersPooled()
        {
            if (containers.IsEmpty())
                return default;

            var results = new PooledList<TContainer>(containers.Count);

            foreach (var (_, container) in containers)
                if (container.IsEmpty)
                    results.Add(container);

            return results;
        }

        public IEnumerable<TContainer> FilterEmptyContainers()
        {
            foreach (var (_, cnt) in containers)
            {
                if (!cnt.IsEmpty)
                    continue;

                yield return cnt;
            }
        }

        public TContainer GetContainer(int id) => containers[id];

        public TContainer GetContainerAt(int index) => indexedContainers[index];

        public int AddContainer(TContainer container, int? id = null)
        {
            CC.Guard.IsNotNull(container, nameof(container));

            if (ContainsContainer(container))
                throw new ArgumentException($"Container already added. Container: {container}");

            if (container.ParentInventory is not null
                &&
                !EqualityComparer<IInventory?>.Default.Equals(container.ParentInventory, (IInventory)this))
            {
                throw new ArgumentException("Container cannot have another parent inventory");
            }

            if (container.IsReadOnlyContainer)
                throw new ArgumentException($"Container cannot be readonly. Container: {container}");

            if (!id.HasValue)
                id = ResolveID();

            containers.Add(id.Value, container);

            if (CCDebug<Inventory>.IsEnabled)
            {
                this.PrintLog(DebugMessageBuilder.CreatePooled()
                    .AddMessage("Container added")
                    .AddProperty("ID", id)
                    .AddProperty(nameof(container), container)
                    .ToStringAndDispose()
                    );
            }

            return id.Value;
        }

        public void AddContainers(IEnumerable<TContainer> containers)
        {
            CC.Guard.IsNotNull(containers, nameof(containers));

            foreach (var container in containers)
            {
                if (container.IsNull() || container.IsReadOnlyContainer)
                    continue;

                if (container.ParentInventory is not null)
                    container.SetParentInventory(null);

                AddContainer(container);
            }
        }
        public void AddContainers(IEnumerable<(TContainer Value, int? ID)> containers)
        {
            CC.Guard.IsNotNull(containers, nameof(containers));

            foreach (var container in containers)
            {
                if (container.IsNull() || container.Value.IsReadOnlyContainer)
                    continue;

                if (container.Value.ParentInventory is not null)
                    container.Value.SetParentInventory(null);

                AddContainer(container.Value, container.ID);
            }
        }
        public void AddContainers(
            IEnumerable<TContainer> containers,
            out IList<int> ids
            )
        {
            if (containers.TryGetNonEnumeratedCount(out int containerCount))
                ids = new List<int>(containerCount);
            else
                ids = new List<int>();

            foreach (var container in containers)
            {
                if (container.IsNull() || container.IsReadOnlyContainer)
                    continue;

                if (container.ParentInventory is not null)
                    container.SetParentInventory(null);

                int id = AddContainer(container);
                ids.Add(id);
            }
        }

        public void AddContainers(
            IEnumerable<(TContainer Value, int? ID)> containers,
            out IList<int> ids
            )
        {
            if (containers.TryGetNonEnumeratedCount(out int containerCount))
                ids = new List<int>(containerCount);
            else
                ids = new List<int>();

            foreach (var container in containers)
            {
                if (container.IsNull() || container.Value.IsReadOnlyContainer)
                    continue;

                if (container.Value.ParentInventory is not null)
                    container.Value.SetParentInventory(null);

                int id = AddContainer(container.Value, container.ID);
                ids.Add(id);
            }
        }

        public bool RemoveContainer(int id)
        {
            return containers.Remove(id);
        }
        public bool RemoveContainer(TContainer container)
        {
            if (!container.ID.HasValue)
                return false;

            return RemoveContainer(container.ID.Value);
        }

        public bool ContainsContainer(IItemContainer? container)
        {
            if (container is not TContainer typedContainer)
                return false;

            foreach (var (_, otherContainer) in containers)
                if (ReferenceEquals(typedContainer, otherContainer))
                    return true;

            return false;
        }
        public bool ContainsContainer(int? id)
        {
            return id.HasValue &&
                   containers.ContainsKey(id.Value);
        }

        public void InstantiateContainers(
            int count,
            TContainer? cloneExmaple = null
            )
        {
            InstantiateContainersCore(count, results: null, cloneExmaple);
        }
        public void InstantiateContainers(
            int count,
            out IList<TContainer> results,
            TContainer? cloneExmaple = null
            )
        {
            results = new List<TContainer>(count);
            InstantiateContainersCore(count, results, cloneExmaple);
        }

        public void SetContainerCount(
            int count,
            TContainer? containerSample = null
            )
        {
            count = Math.Max(count, 0);
            int delta = count - ContainerCount;

            if (delta < 0)
                RemoveContainerCount(delta);
            else if (delta > 0)
                InstantiateContainers(delta, containerSample);
        }

        public void SetContainerCount(
            int count,
            out IList<TContainer> changed,
            TContainer? containerSample = null
            )
        {
            if (count >= 1)
            {
                int delta = count - ContainerCount;

                if (delta < 0)
                {
                    RemoveContainerCount(delta, out changed);
                    return;
                }
                else if (delta > 0)
                {
                    InstantiateContainers(delta, out changed, containerSample);
                    return;
                }
            }

            changed = Array.Empty<TContainer>();
        }

        public void RemoveContainerCount(int removeCount)
        {
            RemoveCountCore(removeCount, null);
        }
        public void RemoveContainerCount(int removeCount, out IList<TContainer> removed)
        {
            removed = new List<TContainer>(removeCount);
            RemoveCountCore(removeCount, removed);
        }

        public bool CanPutItem() => !IsFull;
        public bool CanPutItem(TItem? item)
        {
            return GetFreeSpace(item) >= 1;
        }
        public bool CanPutItem(TItem? item, long count)
        {
            return GetFreeSpace(item) >= count;
        }

        public bool ContainsItem()
        {
            return occupiedContainers.Count >= 1;
        }
        public bool ContainsItem(TItem? item)
        {
            if (item.IsNull())
                return false;

            return occupiedContainers.ContainsKey(item);
        }
        public bool ContainsItem(
            TItem? item,
            long count,
            ItemCountCheckType itemCountCheckType = ItemCountCheckType.Default
            )
        {
            return itemCountCheckType switch
            {
                ItemCountCheckType.BiggerOrEquals => GetItemCount(item) >= count,
                ItemCountCheckType.Equals => GetItemCount(item) == count,
                _ => throw CC.ThrowHelper.InvalidOperationException(itemCountCheckType),
            };
        }

        public bool ContainsItemSequence(
            IReadOnlyList<InventoryItemSequenceSearchNode> nodes,
            int offset = 0
            )
        {
            if (nodes.Count == 0 ||
                offset >= ContainerCount)
                return false;

            int nodeIndex = 0;
            int matchCount = 0;

            for (int i = 0; i < indexedContainers.Count; i++)
            {
                TContainer container = indexedContainers[i];

                if (i < offset)
                    continue;

                if (nodeIndex >= nodes.Count)
                    break;

                InventoryItemSequenceSearchNode node = nodes[nodeIndex++];

                if (!container.ContainsItem(node.Item, node.ItemCount, node.ItemCountCheckType))
                    continue;

                matchCount++;
            }

            bool result = matchCount == nodes.Count;
            return result;
        }

        public IEnumerable<TLargeReadOnlyItemContainer> GetCompactedContainersQuery()
        {
            foreach (var containers in occupiedContainers.Values)
            {
                IItem? item = null;
                long itemCount = 0;
                bool hasItem = false;

                for (int i = 0; i < containers.Count; i++)
                {
                    if (!hasItem)
                    {
                        item = containers[i].Item;
                        hasItem = true;
                    }

                    itemCount += containers[i].ItemCount;
                }

                if (item.IsNull() || itemCount <= 0)
                    continue;

                yield return CreateLargeReadOnlyItemContainer((TItem)item, itemCount);
            }
        }

        public IList<TLargeReadOnlyItemContainer> GetCompactedContainers()
        {
            return GetCompactedContainersQuery().ToArray();
        }

        public IEnumerable<TContainer> GetOccupiedContainersQuery()
        {
            foreach (var containers in occupiedContainers.Values)
                for (int i = 0; i < containers.Count; i++)
                    yield return containers[i];
        }

        public IList<TContainer> GetOccupiedContainers()
        {
            return GetOccupiedContainersQuery().ToArray();
        }

        public void CopyItemFrom(TInputItemContainer itemContainer)
        {
            PutItem((TItem)itemContainer.Item!, itemContainer.ItemCount);
        }

        public bool TryFindContainer(TItem item, [NotNullWhen(true)] out TContainer? result)
        {
            CC.Guard.IsNotNull(item, nameof(item));
            
            if (!occupiedContainers.TryGetValue(item, out var containers))
            {
                result = default;
                return false;
            }

            result = containers[0];
            return true;
        }

        public override string ToString()
        {
            return ToStringBuilder.CreatePooled()
                .AddProperty(nameof(ContainerCount), ContainerCount)
                .AddProperty(nameof(EmptyContainerCount), EmptyContainerCount)
                .AddPredicatedProperty(ContainerSample.IsNotNull(), nameof(ContainerSample), "Exists")
                .AddProperty(nameof(IsEmpty), IsEmpty)
                .AddProperty(nameof(IsFull), IsFull)
                .AddProperty(nameof(Containers), containers.SelectValue().SequenceToString())
                .ToStringAndDispose();
        }

        public Observable<TContainerAddEvent> ObserveContainerAdd()
        {
            return containers.ObserveDictionaryAdd(DisposeCancellationToken)
                .Select(this, static (container, @this) => @this.CreateContainerAddEvent(container.Key, container.Value));
        }

        public Observable<TContainerRemoveEvent> ObserveContainerRemove()
        {
            return containers.ObserveDictionaryRemove(DisposeCancellationToken)
                .Select(this, static (container, @this) => @this.CreateContainerRemoveEvent(container.Key, container.Value));
        }

        public Observable<TContainerReplaceEvent> ObserveContainerReplace()
        {
            return containers.ObserveDictionaryReplace(DisposeCancellationToken)
                .Select(this, static (container, @this) => @this.CreateContainerReplaceEvent(container.Key, container.OldValue, container.NewValue));
        }

        public Observable<Unit> ObserveClear() => containers.ObserveClear();

        public Observable<TPutItemEvent> ObservePutItem()
        {
            onContainerPutItem ??= new ReactiveCommand<TPutItemEvent>();
            return onContainerPutItem;
        }

        public Observable<TTakeItemEvent> ObserveTakeItem()
        {
            onContainerTakeItem ??= new ReactiveCommand<TTakeItemEvent>();
            return onContainerTakeItem;
        }

        public Observable<Unit> ObserveContent()
        {
            Observable<Unit> putItemObservable = ObservePutItem().AsUnitObservable();
            Observable<Unit> takeItemObservable = ObserveTakeItem().AsUnitObservable();
            Observable<Unit> containerAddObservable = ObserveContainerAdd().AsUnitObservable();
            Observable<Unit> containerRemoveObservable = ObserveContainerRemove().AsUnitObservable();
            Observable<Unit> containerReplaceObservable = ObserveContainerReplace().AsUnitObservable();
            Observable<Unit> containersClearObservable = ObserveClear();
            Observable<Unit> emit = Observable.ReturnUnit();

            return putItemObservable.Merge(takeItemObservable)
                .Merge(containerAddObservable)
                .Merge(containerRemoveObservable)
                .Merge(containerReplaceObservable)
                .Merge(containersClearObservable)
                .Merge(emit);
        }

        public void Clear() => containers.Clear();

        private int disposed;
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (Interlocked.Exchange(ref disposed, 1) != 0)
                return;

            if (disposing)
            {
                disposeCancellationTokenSource.CancelAndDispose();

                containerDisposables?.SelectValue()
                    .DisposeEach(bufferized: true);

                containers?.SelectValue()
                        .OfType<IDisposable>()
                        .DisposeEach(bufferized: true);

                containerAddBinding?.Dispose();
                containerRemoveBinding?.Dispose();
                containerReplaceBinding?.Dispose();
                containersClearBinding?.Dispose();
                onContainerPutItem?.Dispose();
                onContainerTakeItem?.Dispose();

                containers?.Clear();
                occupiedContainers?.Clear();
            }
        }

        protected void AddContainerDisposable(TContainer container, IDisposable disposable)
        {
            CC.Guard.IsNotNull(disposable, nameof(disposable));
            containerDisposables.GetOrCreateNew(container).Add(disposable);
        }

        protected abstract TReadOnlyItemContainer CreateReadOnlyItemContainer();
        protected abstract TReadOnlyItemContainer CreateReadOnlyItemContainer(
            TItem? item,
            int itemCount
            );

        protected abstract TLargeReadOnlyItemContainer CreateLargeReadOnlyItemContainer();
        protected abstract TLargeReadOnlyItemContainer CreateLargeReadOnlyItemContainer(
            TItem? item,
            long itemCount
            );

        protected abstract TReadOnlyItemContainer ConvertLargeToNormalReadOnlyContainer(
    TLargeReadOnlyItemContainer largeContainer
    );

        protected abstract TContainerAddEvent CreateContainerAddEvent(
            int id,
            TContainer container
            );

        protected abstract TContainerRemoveEvent CreateContainerRemoveEvent(
            int id,
            TContainer container
            );

        protected abstract TContainerReplaceEvent CreateContainerReplaceEvent(
            int id,
            TContainer oldContainer,
            TContainer newContainer
            );

        protected abstract TPutItemEvent CreatePutItemEvent(
            TItem item,
            int itemCount,
            TContainer container
            );

        protected abstract TTakeItemEvent CreateTakeItemEvent(
            TItem item,
            int itemCount,
            TContainer container
            );

        [DebuggerStepThrough]
        protected abstract TItem? GetItemFromReadOnlyContainer(TLargeReadOnlyItemContainer largeReadOnlyContainer);

        [DebuggerStepThrough]
        protected abstract long GetItemCountFromReadOnlytContainer(TLargeReadOnlyItemContainer largeReadOnlyContainer);

        protected virtual int ResolveID()
        {
            var r = new Random();

            int id;

            do
            {
                id = r.Next();
            }
            while (containers.ContainsKey(id));

            return id;
        }

        protected virtual void InstantiateContainersCore(
            int count,
            IList<TContainer>? results,
            TContainer? cloneSample = null
            )
        {
            if (count <= 0)
                return;

            if (count >= 1000000)
                throw new InvalidOperationException($"Cannot instantiate so many containers. Count: {count}");

            cloneSample = cloneSample.IfNull(ContainerSample)
                .IfNull(containers, static (containers) => containers.SelectValue().FirstOrDefault());

            if (cloneSample.IsNull())
            {
#if CC_DEBUG_ENABLED
                this.PrintWarning($"Cannot instantiate containers without {nameof(ContainerSample)}");
#endif
                return;
            }

            if (cloneSample.IsReadOnlyContainer)
                throw new ArgumentException($"Item container cannot be readonly. Container: {cloneSample}");

            bool collectResults = results is not null;

            for (int i = 0; i < count; i++)
            {
                var cloned = (TContainer)cloneSample.ShallowClone();
                cloned.Clear();

                AddContainer(cloned);

                if (collectResults)
                    results!.Add(cloned);
            }
        }

        protected virtual void RemoveCountCore(int removeCount, IList<TContainer>? removed)
        {
            if (removeCount <= 0)
                return;

            bool collectRemoved = removed is not null;

            bool removeContainer(TContainer container)
            {
                if (RemoveContainer(container))
                    removeCount--;

                if (collectRemoved)
                    removed!.Add(container);

                return removeCount >= 1;
            }

            foreach (var emptyContainer in FilterEmptyContainers())
                if (!removeContainer(emptyContainer))
                    return;

            foreach (var container in containers.SelectValue().Reverse())
                if (!removeContainer(container))
                    return;
        }

        protected virtual void OnContainerItemChanged(TItem? previousItem, TItem? currentItem, TContainer container) { }

        protected virtual void OnContainerPutItem(TPutItemEvent ev) { }

        protected virtual void OnContainerTakeItem(TTakeItemEvent ev) { }

        protected virtual void OnContainerAdd(int containerID, TContainer container) { }

        protected virtual void OnContainerRemove(int containerID, TContainer container) { }

        protected virtual void OnContainerReplace(int containerID, TContainer oldContainer, TContainer newContainer) { }

        protected virtual void OnContainersClear() { }

        private void OnContainerItemChangedInternal((TItem? Previous, TItem? Current) items, TContainer container)
        {
            var (previous, current) = items;

            if (previous.IsNotNull()
                &&
                occupiedContainers.TryGetValue(previous, out var occupiedCnts))
            {
                occupiedCnts.Remove(container);
            }

            if (current.IsNotNull())
                occupiedContainers.GetOrCreateNew(current).Add(container);

            OnContainerItemChanged(items.Previous, items.Current, container);
        }

        private void OnContainerPutItemInternal(TPutItemEvent ev)
        {
            onContainerPutItem?.Execute(ev);
            OnContainerPutItem(ev);
        }

        private void OnContainerTakeItemInternal(TTakeItemEvent ev)
        {
            onContainerTakeItem?.Execute(ev);
            OnContainerTakeItem(ev);
        }

        private void BindContainerItem(TContainer container)
        {
            IDisposable binding = container.ObserveItem()!
                .Cast<IItem, TItem>()
                .Pairwise()
                .Subscribe(container, OnContainerItemChangedInternal);

            AddContainerDisposable(container, binding);
        }

        private void BindContainerPutItem(TContainer container)
        {
            IDisposable binding = container.ObservePutItem()
                .Subscribe((@this: this, container),
                static (containerEv, args) =>
                {
                    var (@this, container) = args;

                    TPutItemEvent inventoryEv = @this.CreatePutItemEvent(
                        containerEv.Item.CastTo<TItem>(),
                        containerEv.ItemCount,
                        container
                        );

                    @this.OnContainerPutItemInternal(inventoryEv);
                });

            AddContainerDisposable(container, binding);
        }

        private void BindContainerTakeItem(TContainer container)
        {
            IDisposable binding = container.ObserveTakeItem()
                .Subscribe((@this: this, container), static (containerEv, args) =>
                {
                    var (@this, container) = args;

                    TTakeItemEvent inventoryEv = @this.CreateTakeItemEvent(
                        containerEv.Item.CastTo<TItem>(),
                        containerEv.ItemCount,
                        container
                        );

                    @this.OnContainerTakeItemInternal(inventoryEv);
                });

            AddContainerDisposable(container, binding);
        }

        private void OnContainerAddInternal(DictionaryAddEvent<int, TContainer> addEv)
        {
            TContainer? container = addEv.Value;

            indexedContainers.Add(container);
            ResolveOccupied(container);
            BindContainerItem(container);
            BindContainerPutItem(container);
            BindContainerTakeItem(container);

            int containerID = addEv.Key;

            if (!EqualityComparer<IInventory?>.Default.Equals((IInventory)this, container.ParentInventory))
            {
                container.ID = containerID;
                container.SetParentInventory((IInventory)this);
            }

            OnContainerAdd(containerID, container);
        }

        private void OnContainerRemoveInternal(DictionaryRemoveEvent<int, TContainer> removeEv)
        {
            TContainer container = removeEv.Value;

            indexedContainers.Remove(container, ReferenceEqualityComparer<TContainer>.Default);

            if (containerDisposables.TryGetValue(container, out var disposables))
                disposables.Dispose();

            if (!container.IsEmpty
                &&
                container.Item.Is<TItem>(out var item)
                &&
                occupiedContainers.TryGetValue(item, out var containers))
            {
                containers.Remove(container);
            }

            int containerID = removeEv.Key;

            OnContainerRemove(containerID, container);
        }

        private void OnContainerReplaceInternal(DictionaryReplaceEvent<int, TContainer> replaceEv)
        {
            var id = replaceEv.Key;
            var oldContainer = replaceEv.OldValue;
            var newContainer = replaceEv.NewValue;

            var removeEv = new DictionaryRemoveEvent<int, TContainer>(id, oldContainer);
            OnContainerRemoveInternal(removeEv);

            var addEv = new DictionaryAddEvent<int, TContainer>(id, newContainer);
            OnContainerAddInternal(addEv);
            OnContainerReplace(id, oldContainer, newContainer);
        }

        private void OnContainersClearInternal(Unit _)
        {
            occupiedContainers.Clear();
            containerDisposables.SelectValue().DisposeEach(bufferized: true);
            containerDisposables.Clear();
            OnContainersClear();
        }

        private void ResolveOccupied(TContainer container)
        {
            if (container.IsEmpty || container.Item.IsNot<TItem>(out var item))
                return;

            occupiedContainers.GetOrCreateNew(item).Add(container);
        }

        private void BindContainerAdd()
        {
            containerAddBinding = containers.ObserveDictionaryAdd(DisposeCancellationToken)
                .Subscribe(OnContainerAddInternal);
        }

        private void BindContainerRemove()
        {
            containerRemoveBinding = containers.ObserveDictionaryRemove(DisposeCancellationToken)
                 .Subscribe(OnContainerRemoveInternal);
        }

        private void BindContainerReplace()
        {
            containerReplaceBinding = containers.ObserveDictionaryReplace(DisposeCancellationToken)
                .Subscribe(OnContainerReplaceInternal);
        }

        private void BindContainersClear()
        {
            containersClearBinding = containers.ObserveClear(DisposeCancellationToken)
                .Subscribe(OnContainersClearInternal);
        }
    }
}
