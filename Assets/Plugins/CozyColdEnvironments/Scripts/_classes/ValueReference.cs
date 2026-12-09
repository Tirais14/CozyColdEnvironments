#nullable enable
using System;
using System.Collections.Generic;

namespace CCEnvs
{
    public static class ValueReference
    {
        public static ValueReference<T> From<T>(T value)
        {
            return new ValueReference<T>(value);
        }
    }

    public sealed class ValueReference<T> : IEquatable<ValueReference<T>?>
    {
        public T Value { get; set; } = default!;

        public ValueReference()
        {
        }

        public ValueReference(T value)
        {
            Value = value;
        }

        public static implicit operator T(ValueReference<T> instance)
        {
            return instance.Value;
        }

        public static bool operator ==(ValueReference<T>? left, ValueReference<T>? right)
        {
            return EqualityComparer<ValueReference<T>?>.Default.Equals(left, right);
        }

        public static bool operator !=(ValueReference<T>? left, ValueReference<T>? right)
        {
            return !(left == right);
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as ValueReference<T>);
        }

        public bool Equals(ValueReference<T>? other)
        {
            return other is not null &&
                   EqualityComparer<T>.Default.Equals(Value, other.Value);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Value);
        }
    }
}
