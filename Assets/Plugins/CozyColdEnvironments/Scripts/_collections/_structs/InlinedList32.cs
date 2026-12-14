using CommunityToolkit.Diagnostics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;

#nullable enable
namespace CCEnvs.Collections
{
    [Serializable, DataContract]
    public struct InlinedList32<T> : IList<T>, IEquatable<InlinedList32<T>>
    {
        public struct Enumerator : IEnumerator<T>
        {
            private readonly InlinedList32<T> list;

            private int index;

            public T Current { get; private set; }

            readonly object IEnumerator.Current => Current!;

            public Enumerator(in InlinedList32<T> list)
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
        [DataMember(Name = "item8")]
        private T? item8;
        [DataMember(Name = "item9")]
        private T? item9;
        [DataMember(Name = "item10")]
        private T? item10;
        [DataMember(Name = "item11")]
        private T? item11;
        [DataMember(Name = "item12")]
        private T? item12;
        [DataMember(Name = "item13")]
        private T? item13;
        [DataMember(Name = "item14")]
        private T? item14;
        [DataMember(Name = "item15")]
        private T? item15;
        [DataMember(Name = "item16")]
        private T? item16;
        [DataMember(Name = "item17")]
        private T? item17;
        [DataMember(Name = "item18")]
        private T? item18;
        [DataMember(Name = "item19")]
        private T? item19;
        [DataMember(Name = "item20")]
        private T? item20;
        [DataMember(Name = "item21")]
        private T? item21;
        [DataMember(Name = "item22")]
        private T? item22;
        [DataMember(Name = "item23")]
        private T? item23;
        [DataMember(Name = "item24")]
        private T? item24;
        [DataMember(Name = "item25")]
        private T? item25;
        [DataMember(Name = "item26")]
        private T? item26;
        [DataMember(Name = "item27")]
        private T? item27;
        [DataMember(Name = "item28")]
        private T? item28;
        [DataMember(Name = "item29")]
        private T? item29;
        [DataMember(Name = "item30")]
        private T? item30;
        [DataMember(Name = "item31")]
        private T? item31;

        [DataMember(Name = "count")]
        private int count; // 0..32 — количество занятых инлайн-слотов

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
                    8 => item8!,
                    9 => item9!,
                    10 => item10!,
                    11 => item11!,
                    12 => item12!,
                    13 => item13!,
                    14 => item14!,
                    15 => item15!,
                    16 => item16!,
                    17 => item17!,
                    18 => item18!,
                    19 => item19!,
                    20 => item20!,
                    21 => item21!,
                    22 => item22!,
                    23 => item23!,
                    24 => item24!,
                    25 => item25!,
                    26 => item26!,
                    27 => item27!,
                    28 => item28!,
                    29 => item29!,
                    30 => item30!,
                    31 => item31!,
                    int i when i > 31 && list is not null => list[i - 32],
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
                    case 8:
                        item8 = value;
                        break;
                    case 9:
                        item9 = value;
                        break;
                    case 10:
                        item10 = value;
                        break;
                    case 11:
                        item11 = value;
                        break;
                    case 12:
                        item12 = value;
                        break;
                    case 13:
                        item13 = value;
                        break;
                    case 14:
                        item14 = value;
                        break;
                    case 15:
                        item15 = value;
                        break;
                    case 16:
                        item16 = value;
                        break;
                    case 17:
                        item17 = value;
                        break;
                    case 18:
                        item18 = value;
                        break;
                    case 19:
                        item19 = value;
                        break;
                    case 20:
                        item20 = value;
                        break;
                    case 21:
                        item21 = value;
                        break;
                    case 22:
                        item22 = value;
                        break;
                    case 23:
                        item23 = value;
                        break;
                    case 24:
                        item24 = value;
                        break;
                    case 25:
                        item25 = value;
                        break;
                    case 26:
                        item26 = value;
                        break;
                    case 27:
                        item27 = value;
                        break;
                    case 28:
                        item28 = value;
                        break;
                    case 29:
                        item29 = value;
                        break;
                    case 30:
                        item30 = value;
                        break;
                    case 31:
                        item31 = value;
                        break;
                    case int i when i > 31:
                        list ??= new List<T>();
                        list[i - 32] = value;
                        break;
                    default:
                        throw CC.ThrowHelper.IndexOutOfRangeException(index);
                }
            }
        }

        // Общее количество элементов: инлайн + список
        public readonly int Length => count + (list is not null ? list.Count : 0);
        // Count для IList<T>/ICollection<T> = общее количество
        public readonly int Count => Length;
        public readonly int Capacity => 32 + (list is not null ? list.Capacity : 0);
        public readonly bool IsInlined => list is null;

        readonly bool ICollection<T>.IsReadOnly => false;

        readonly int ICollection<T>.Count => Count;

        public static bool operator ==(InlinedList32<T> left, InlinedList32<T> right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(InlinedList32<T> left, InlinedList32<T> right)
        {
            return !(left == right);
        }

        public static implicit operator InlinedList32<T>(T item)
        {
            return new InlinedList32<T>()
            {
                item
            };
        }

        public InlinedList32<T> Add(T item)
        {
            if (count < 32)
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

        public InlinedList32<T> AddIfNotContains(T item, out bool result)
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
            item8 = default;
            item9 = default;
            item10 = default;
            item11 = default;
            item12 = default;
            item13 = default;
            item14 = default;
            item15 = default;
            item16 = default;
            item17 = default;
            item18 = default;
            item19 = default;
            item20 = default;
            item21 = default;
            item22 = default;
            item23 = default;
            item24 = default;
            item25 = default;
            item26 = default;
            item27 = default;
            item28 = default;
            item29 = default;
            item30 = default;
            item31 = default;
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

            // Добавляем в конец (увеличивает общее количество)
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
            if (last >= 32)
            {
                // Последний элемент в list
                list!.RemoveAt(last - 32);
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
            return obj is InlinedList32<T> list && Equals(list);
        }

        public readonly bool Equals(InlinedList32<T> other)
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
            hash.Add(item8);
            hash.Add(item9);
            hash.Add(item10);
            hash.Add(item11);
            hash.Add(item12);
            hash.Add(item13);
            hash.Add(item14);
            hash.Add(item15);
            hash.Add(item16);
            hash.Add(item17);
            hash.Add(item18);
            hash.Add(item19);
            hash.Add(item20);
            hash.Add(item21);
            hash.Add(item22);
            hash.Add(item23);
            hash.Add(item24);
            hash.Add(item25);
            hash.Add(item26);
            hash.Add(item27);
            hash.Add(item28);
            hash.Add(item29);
            hash.Add(item30);
            hash.Add(item31);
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