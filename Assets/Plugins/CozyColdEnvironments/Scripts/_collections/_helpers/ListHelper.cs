using CCEnvs.Collections.Unsafe;
using CCEnvs.FuncLanguage;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

#nullable enable

namespace CCEnvs.Collections
{
    public static class ListHelper
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<T> ToReadOnlySpan<T>(this List<T> source)
        {
            CC.Guard.IsNotNull(source, nameof(source));

            return new ReadOnlySpan<T>(source.GetInternalArrayUnsafe(), 0, source.Count);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Span<T> ToSpan<T>(this List<T> source)
        {
            CC.Guard.IsNotNull(source, nameof(source));

            return new Span<T>(source.GetInternalArrayUnsafe(), 0, source.Count);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlyMemory<T> ToReadOnlyMemory<T>(this List<T> source)
        {
            CC.Guard.IsNotNull(source, nameof(source));

            return new ReadOnlyMemory<T>(source.GetInternalArrayUnsafe(), 0, source.Count);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Memory<T> ToMemory<T>(this List<T> source)
        {
            CC.Guard.IsNotNull(source, nameof(source));

            return new Memory<T>(source.GetInternalArrayUnsafe(), 0, source.Count);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Maybe<T> GetMaybeValue<T>(this IList<T> source, int index)
        {
            CC.Guard.IsNotNullSource(source);

            if (source.Count >= index || index < 0)
                return Maybe<T>.None;

            return source[index];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Maybe<T> GetMaybeValueReadOnly<T>(this IReadOnlyList<T> source, int index)
        {
            CC.Guard.IsNotNullSource(source);

            if (source.Count >= index || index < 0)
                return Maybe<T>.None;

            return source[index];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryRemoveAt<T>(
            this IList<T> source,
            int index,
            [NotNullWhen(true)] out T? removed
            )
        {
            CC.Guard.IsNotNullSource(source);

            if (index >= source.Count
                ||
                source.IsReadOnly)
            {
                removed = default;
                return false;
            }

            removed = source[index]!;
            source.RemoveAt(index);

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool RemoveLast<T>(this IList<T> source)
        {
            CC.Guard.IsNotNullSource(source);

            if (source.IsReadOnly || source.IsEmpty())
                return false;

            source.RemoveAt(source.Count - 1);
            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool RemoveLast<T>(
            this IList<T> source,
            [NotNullWhen(true)] out T? removed
            )
        {
            CC.Guard.IsNotNullSource(source);

            if (source.IsReadOnly || source.IsEmpty())
            {
                removed = default;
                return false;
            }

            removed = source[^1]!;
            source.RemoveAt(source.Count - 1);

            return true;
        }

        public static List<T> TryIncreaseCapacity<T>(this List<T> source, int newCapacity)
        {
            if (source.Capacity < newCapacity)
                source.Capacity = newCapacity;

            return source;
        }

        public static IList<T> Shuffle<T>(this IList<T> source)
        {
            CC.Guard.IsNotNullSource(source);

            if (source.IsEmpty())
                return source;

#if !UNITY_2017_1_OR_NEWER
            var r = new System.Random();
#endif

            for (int i = 0; i < source.Count; i++)
            {
                int j =
#if UNITY_2017_1_OR_NEWER
                    UnityEngine.Random.Range(0, i + 1);

#else
                    r.Next(0, i + 1);
#endif

                (source[i], source[j]) = (source[j], source[i]);
            }

            return source;
        }

        public static IList<T> Shuffle<T>(this IList<T> source, int seed)
        {
            CC.Guard.IsNotNullSource(source);

            if (source.IsEmpty())
                return source;

#if !UNITY_2017_1_OR_NEWER
            var r = new System.Random(seed);
#else
            var sourceState = UnityEngine.Random.state;
            UnityEngine.Random.InitState(seed);
#endif

            for (int i = 0; i < source.Count; i++)
            {
                int j =
#if UNITY_2017_1_OR_NEWER

                    UnityEngine.Random.Range(0, i + 1);

#else
                    r.Next(0, i + 1);
#endif

                (source[i], source[j]) = (source[j], source[i]);
            }

#if UNITY_2017_1_OR_NEWER
            UnityEngine.Random.state = sourceState;
#endif

            return source;
        }

        public static bool Remove<T>(this IList<T> list, T element, IEqualityComparer<T> comparer)
        {
            CC.Guard.IsNotNull(list, nameof(list));
            CC.Guard.IsNotNull(comparer, nameof(comparer));

            if (list.IsReadOnly)
                throw CC.ThrowHelper.ReadOnlyCollection(list);

            int removeIndex = -1;

            for (int i = 0; i < list.Count; i++)
            {
                if (!comparer.Equals(list[i], element))
                    continue;

                removeIndex = i;
                break;
            }

            if (removeIndex >= 0)
            {
                list.RemoveAt(removeIndex);
                return true;
            }

            return false;
        }

        public static void Reverse<T>(this IList<T> list)
        {
            CC.Guard.IsNotNull(list, nameof(list), true, false);

            if (list.IsReadOnly)
                throw new ArgumentException(nameof(list));

            int left = 0;
            int right = list.Count - 1;

            while (left < right)
            {
                (list[right], list[left]) = (list[left], list[right]);
                left++;
                right--;
            }
        }

        public static T ExtractLast<T>(this IList<T> list)
        {
            CC.Guard.IsNotNull(list, nameof(list), true, false);

            if (list.IsReadOnly)
                throw new ArgumentException(nameof(list));

            var item = list[^1];
            list.RemoveAt(list.Count - 1);
            return item;
        }

        public static T ExtractFirst<T>(this IList<T> list)
        {
            CC.Guard.IsNotNull(list, nameof(list), true, false);

            if (list.IsReadOnly)
                throw new ArgumentException(nameof(list));

            var item = list[0];
            list.RemoveAt(0);
            return item;
        }
    }
}