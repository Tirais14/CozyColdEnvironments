using CCEnvs.Attributes;
using CCEnvs.Reflection.Caching;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;

#nullable enable
namespace CCEnvs
{
    public static class NullValidation
    {
        private static Func<object, bool>? overrided;

        public static Func<object, bool>? Overrided {
            get => overrided;
        }

        public static bool HasOverride => overrided is not null;

        public static void SetOverride(Func<object, bool>? overrideFunc)
        {
            overrided = overrideFunc;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNull<T>([NotNullWhen(false)] this T? source, bool strict = false, bool cached = true)
        {
            if (source is null)
                return true;
            else if (strict)
                return false;

            if (cached)
            {
                if (TypeCache<T>.IsValueType)
                    return false;
            }
            else if (typeof(T).IsValueType)
                return false;

            if (overrided is null)
            {
                if (CC.IsMainThread(Thread.CurrentThread))
                    return source.Equals(null);

                return false;
            }

            return overrided.Invoke(source);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNull<T>(
            [NotNullWhen(false)] this T? source,
            [NotNullWhen(false)] out T? result,
            bool strict = false,
            bool cached = true
            )
        {
            result = source;
            return result.IsNull(strict, cached);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNotNull<T>([NotNullWhen(true)] this T? source, bool strict = false, bool cached = true)
        {
            return !source.IsNull(strict, cached);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNotNull<T>(
            [NotNullWhen(true)] this T? source,
            [NotNullWhen(true)] out T? result,
            bool cached = true,
            bool strict = false
            )
        {
            result = source;

            return result.IsNotNull(strict, cached);
        }

        [OnInstallExecutable]
        private static void OnInstall()
        {
            overrided = null;
        }
    }
}
