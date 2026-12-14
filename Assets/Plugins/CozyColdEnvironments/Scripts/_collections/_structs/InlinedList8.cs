using CCEnvs.Linq;
using CommunityToolkit.Diagnostics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using UnityEngine.UIElements;

#nullable enable
namespace CCEnvs.Collections
{
    [Serializable, DataContract]
    public struct InlinedList8<T> : IList<T>, IEquatable<InlinedList8<T>>
    {
        public struct Enumerator : IEnumerator<T>
        {
            private readonly InlinedList8<T> list;

            private int index;

            public T Current { get; private set; }

            readonly object IEnumerator.Current => Current!;

            public Enumerator(in InlinedList8<T> list)
            {
                index = -1;
                Current = default!;

                this.list = list;
            }

            public bool MoveNext()
            {
                if (++index >= list.Count)
                    return false;

                Current = list[index];
                return true;
            }

            public readonly void Dispose() { }

            public void Reset() => index = -1;

            public readonly Enumerator GetEnumerator() => this;
        }

        [DataMember(Name = "item0")]
        private T? item0;
        [DataMember(Name = "item1")]
        private T? item1;
        [DataMember(Name = "item2")]
        private T? item2;
        [DataMember(Name = "item3")]
        private T? item3;
        [DataMember(Name = "item4")]
        private T? item4;
        [DataMember(Name = "item5")]
        private T? item5;
        [DataMember(Name = "item6")]
        private T? item6;
        [DataMember(Name = "item7")]
        private T? item7;

        [DataMember(Name = "count")]
        private int count; // 0..8 — количество занятых инлайн-слотов

        [DataMember(Name = "list")]
        private List<T>? list;

        public T this[int index] {
            readonly get
            {
                if (index >= Count)
                    throw CC.ThrowHelper.IndexOutOfRangeException(index);

                return index switch
                {
                    0 => item0!,
                    1 => item1!,
                    2 => item2!,
                    3 => item3!,
                    4 => item4!,
                    5 => item5!,
                    6 => item6!,
                    7 => item7!,
                    int i when i > 7 && list is not null => list[i - 8],
                    _ => throw CC.ThrowHelper.IndexOutOfRangeException(index)
                };
            }
            set
            {
                switch (index)
                {
                    case 0:
                        item0 = value;
                        break;
                    case 1:
                        item1 = value;
                        break;
                    case 2:
                        item2 = value;
                        break;
                    case 3:
                        item3 = value;
                        break;
                    case 4:
                        item4 = value;
                        break;
                    case 5:
                        item5 = value;
                        break;
                    case 6:
                        item6 = value;
                        break;
                    case 7:
                        item7 = value;
                        break;
                    case int i when i > 7:
                        list ??= new List<T>();
                        list[i - 8] = value;
                        break;
                    default:
                        throw CC.ThrowHelper.IndexOutOfRangeException(index);
                }
            }
        }

        // Общее количество элементов: инлайн + список
        public readonly int Length => count + (list is not null ? list.Count : 0);
        // Count теперь = Length (для IList<T>), но count остаётся <= 8
        public readonly int Count => Length;
        public readonly int Capacity => 8 + (list is not null ? list.Capacity : 0);
        public readonly bool IsInlined => list is null;

        readonly bool ICollection<T>.IsReadOnly => false;

        readonly int ICollection<T>.Count => Count;

        public static bool operator ==(InlinedList8<T> left, InlinedList8<T> right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(InlinedList8<T> left, InlinedList8<T> right)
        {
            return !(left == right);
        }

        public static implicit operator InlinedList8<T>(T item)
        {
            return new InlinedList8<T>()
            {
                item
            };
        }

        public InlinedList8<T> Add(T item)
        {
            if (count < 8)
            {
                this[count++] = item;
            }
            else
            {
                list ??= new List<T>();
                list.Add(item);
            }

            return this;
        }

        public InlinedList8<T> AddIfNotContains(T item, out bool result)
        {
            if (Contains(item))
            {
                result = false;
                return this;
            }

            Add(item);
            result = true;
            return this;
        }

        public void Clear()
        {
            item0 = default;
            item1 = default;
            item2 = default;
            item3 = default;
            item4 = default;
            item5 = default;
            item6 = default;
            item7 = default;
            list?.Clear();

            count = 0;
        }

        public readonly bool Contains(T item)
        {
            return IndexOf(item) != -1;
        }

        public readonly void CopyTo(T[] array, int arrayIndex)
        {
            Guard.IsNotNull(array);
            var total = Count;

            if (arrayIndex < 0 || arrayIndex > array.Length)
                throw new ArgumentOutOfRangeException(nameof(arrayIndex));
            if (array.Length - arrayIndex < total)
                throw new ArgumentException("Not enough space in array");

            for (int i = 0; i < total; i++)
                array[arrayIndex + i] = this[i];
        }

        public readonly int IndexOf(T item)
        {
            var total = Count;

            for (int i = 0; i < total; i++)
                if (EqualityComparer<T>.Default.Equals(this[i], item))
                    return i;

            return -1;
        }

        public void Insert(int index, T item)
        {
            var total = Count;

            if (index < 0 || index > total)
                throw CC.ThrowHelper.IndexOutOfRangeException(index);

            // Вставляем в конец (это увеличит общее количество)
            Add(default!);

            // Сдвигаем элементы вправо от index
            for (int i = total; i > index; i--)
                this[i] = this[i - 1];

            this[index] = item;
        }

        public void RemoveAt(int index)
        {
            var total = Count;

            if (index >= total || index < 0)
                throw CC.ThrowHelper.IndexOutOfRangeException(index);

            // Сдвигаем элементы влево
            for (int i = index + 1; i < total; i++)
                this[i - 1] = this[i];

            // Удаляем последний элемент
            var last = total - 1;
            if (last >= 8)
            {
                // Последний элемент в list
                list!.RemoveAt(last - 8);
                if (list.Count == 0)
                    list = null;
            }
            else
            {
                // Последний элемент в инлайн-полях
                this[last] = default!;
                count--;
            }
        }

        public bool Remove(T item)
        {
            int itemIdx = IndexOf(item);

            if (itemIdx == -1)
                return false;

            RemoveAt(itemIdx);
            return true;
        }

        public readonly override bool Equals(object? obj)
        {
            return obj is InlinedList8<T> list && Equals(list);
        }

        public readonly bool Equals(InlinedList8<T> other)
        {
            var total = Count;

            if (total != other.Count)
                return false;

            for (int i = 0; i < total; i++)
                if (!EqualityComparer<T?>.Default.Equals(this[i], other[i]))
                    return false;

            return true;
        }

        public readonly override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(item0);
            hash.Add(item1);
            hash.Add(item2);
            hash.Add(item3);
            hash.Add(item4);
            hash.Add(item5);
            hash.Add(item6);
            hash.Add(item7);
            hash.Add(count);
            hash.Add(list);

            return hash.ToHashCode();
        }

        public readonly override string ToString()
        {
            return this.SequenceToString();
        }

        public readonly IEnumerator<T> GetEnumerator() => new Enumerator(this);

        void ICollection<T>.Add(T item) => Add(item);

        readonly IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}