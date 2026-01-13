using System;

namespace FlowaX.Core;

public sealed class Maybe<T>
{
    public T Value { get; }
    public bool HasValue { get; }

    private Maybe(T value, bool hasValue)
    {
        Value = value;
        HasValue = hasValue;
    }

    public static Maybe<T> Some(T value) => new(value, true);
    public static Maybe<T> None() => new(default, false);
    public static Maybe<T> From(T value) => value is null ? None() : Some(value);

    public T GetValueOrDefault(T defaultValue = default) => HasValue ? Value : defaultValue;

    public bool TryGetValue(out T value)
    {
        if (HasValue)
        {
            value = Value;
            return true;
        }

        value = default;
        return false;
    }

    public Maybe<TOut> Map<TOut>(Func<T, TOut> func)
    {
        if (func == null) throw new ArgumentNullException(nameof(func));

        return HasValue ? Maybe<TOut>.From(func(Value)) : Maybe<TOut>.None();
    }

    public Maybe<TOut> Bind<TOut>(Func<T, Maybe<TOut>> func)
    {
        if (func == null) throw new ArgumentNullException(nameof(func));

        return HasValue ? func(Value) : Maybe<TOut>.None();
    }

    public TResult Match<TResult>(Func<T, TResult> onSome, Func<TResult> onNone)
    {
        if (onSome == null) throw new ArgumentNullException(nameof(onSome));
        if (onNone == null) throw new ArgumentNullException(nameof(onNone));

        return HasValue ? onSome(Value) : onNone();
    }
}
