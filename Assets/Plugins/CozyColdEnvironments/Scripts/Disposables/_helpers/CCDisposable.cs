using CCEnvs.Reflection;
using CCEnvs.TypeMatching;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

#nullable enable
namespace CCEnvs.Disposables
{
    public static class CCDisposable
    {
        public static IDisposable Empty { get; } = Create(Do.Nothing);

        public static IDisposable AddTo<TKey>(
            this IDisposable disposable,
            IDictionary<TKey, IDisposable> dictionary,
            TKey key
            )
        {
            dictionary.Add(key, disposable);
            return disposable;
        }
        public static IDisposable AddTo<TKey, TValue>(
            this IDisposable disposable,
            IDictionary<TKey, TValue> dictionary,
            TKey key
            )
            where TValue : ICollection<IDisposable>
        {
            dictionary[key].Add(disposable);
            return disposable;
        }

        public static IDisposable Create(Action action)
        {
            return new AnonymousDisposable(action);
        }
        public static IDisposable Create<TState>(TState state, Action<TState> action)
        {
            return new AnonymousDisposable<TState>(action, state);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DisposableLight<TState> Light<TState>(
            TState state,
            Action<TState> disposeAction
            )
        {
            return new DisposableLight<TState>(state, disposeAction);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DisposableLight Light(Action disposeAction)
        {
            return new DisposableLight(disposeAction);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void ThrowIfDisposed<T>(bool disposed)
        {
            if (disposed)
                throw new ObjectDisposedException(TypeofCache<T>.Type.Name);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void ThrowIfDisposed<T>(this T _, bool disposed)
        {
            if (disposed)
                throw new ObjectDisposedException(TypeofCache<T>.Type.Name);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void ThrowIfDisposed<T>(int disposed)
        {
            if (disposed >= 1)
                throw new ObjectDisposedException(TypeofCache<T>.Type.Name);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void ThrowIfDisposed<T>(this T _, int disposed)
        {
            if (disposed >= 1)
                throw new ObjectDisposedException(TypeofCache<T>.Type.Name);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsDisposed(int disposed)
        {
            if (disposed <= 0)
                return false;

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsDisposed(bool disposed)
        {
            return disposed;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Dispose(ref IDisposable? disposable)
        {
            if (disposable.IsNull())
                return;

            disposable.Dispose();
            disposable = null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Dispose<T>(ref T? disposable)
            where T : IDisposable
        {
            if (disposable.IsNull())
                return;

            disposable.Dispose();
            disposable = default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Dispose<T>(ref DisposableLight<T> disposable)
        {
            disposable.Dispose();
            disposable = default;
        }

        public static bool TryDispose(object instance)
        {
            if (instance.IsNot<IDisposable>(out var disposable))
                return false;

            disposable.Dispose();
            return true;
        }

        public static bool SetDisposed(ref bool disposed)
        {
            if (disposed)
                return false;

            disposed = true;
            return true;
        }

        public static bool SetDisposed(ref int disposed)
        {
            if (disposed >= 1)
                return false;

            disposed = 1;
            return true;
        }
    }
}
