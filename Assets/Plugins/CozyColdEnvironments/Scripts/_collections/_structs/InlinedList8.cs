using CommunityToolkit.Diagnostics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;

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
                if (++index >= list.length)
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

        [DataMember(Name = "length")]
        private int length;

        public T this[int index] {
            readonly get
            {
                if (index >= Length)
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
                    default:
                        throw CC.ThrowHelper.IndexOutOfRangeException(index);
                }
            }
        }

        public readonly int Length => length;
        public readonly int Capacity => 8;
        public readonly int FreeSpace => Capacity - length;

        readonly bool ICollection<T>.IsReadOnly => false;

        readonly int ICollection<T>.Count => length;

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

        public void Add(T item)
        {
            ThrowOnCapacityZero();
            this[length++] = item;
        }

        public bool AddIfNotContainer(T item)
        {
            if (Contains(item))
                return false;

            Add(item);
            return true;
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

            length = 0;
        }

        public readonly bool Contains(T item)
        {
            return IndexOf(item) != -1;
        }

        public readonly void CopyTo(T[] array, int arrayIndex)
        {
            Guard.IsNotNull(array);

            if (arrayIndex < 0 || arrayIndex > array.Length)
                throw new ArgumentOutOfRangeException(nameof(arrayIndex));
            if (array.Length - arrayIndex < length)
                throw new ArgumentException("Not enough space in array");

            for (int i = 0; i < length; i++)
                array[arrayIndex + i] = this[i];
        }

        public readonly int IndexOf(T item)
        {
            for (int i = 0; i < length; i++)
                if (EqualityComparer<T>.Default.Equals(this[i], item))
                    return i;

            return -1;
        }

        public void Insert(int index, T item)
        {
            ThrowOnCapacityZero();

            if (index < 0 || index > length)
                throw CC.ThrowHelper.IndexOutOfRangeException(index);

            for (int i = length - 1; i >= index; i--)
                this[i + 1] = this[i];

            length++;
            this[index] = item;
        }

        public void RemoveAt(int index)
        {
            if (index >= length || index <= -1)
                throw CC.ThrowHelper.IndexOutOfRangeException(index);

            if (index != length - 1)
            {
                for (int i = index + 1; i < length; i++)
                    this[i - 1] = this[i];

                this[--length] = default!;
            }
            else
            {
                this[index] = default!;
                length--;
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
            if (length != other.length)
                return false;

            for (int i = 0; i < length; i++)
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
            hash.Add(length);
            return hash.ToHashCode();
        }

        public readonly override string ToString()
        {
            return this.SequenceToString();
        }

        public readonly IEnumerator<T> GetEnumerator() => new Enumerator(this);
        readonly IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private readonly void ThrowOnCapacityZero()
        {
            if (FreeSpace == 0)
                throw new InvalidOperationException("Collection is full");
        }
    }
}
