using FlowaX.Core;
using System;

namespace FlowaX.Extensions;

public static class MaybeExtensions
{
    public static Maybe<TOut> Map<TIn, TOut>(this Maybe<TIn> maybe, Func<TIn, TOut> func)
    {
        if (maybe == null) throw new ArgumentNullException(nameof(maybe));
        if (func == null) throw new ArgumentNullException(nameof(func));

        return maybe.HasValue
            ? Maybe<TOut>.Some(func(maybe.Value))
            : Maybe<TOut>.None();
    }

    public static Maybe<TOut> Bind<TIn, TOut>(this Maybe<TIn> maybe, Func<TIn, Maybe<TOut>> func)
    {
        if (maybe == null) throw new ArgumentNullException(nameof(maybe));
        if (func == null) throw new ArgumentNullException(nameof(func));

        return maybe.HasValue
            ? func(maybe.Value)
            : Maybe<TOut>.None();
    }

    public static TResult Match<T, TResult>(
        this Maybe<T> maybe,
        Func<T, TResult> onSome,
        Func<TResult> onNone)
    {
        if (maybe == null) throw new ArgumentNullException(nameof(maybe));
        if (onSome == null) throw new ArgumentNullException(nameof(onSome));
        if (onNone == null) throw new ArgumentNullException(nameof(onNone));

        return maybe.HasValue ? onSome(maybe.Value) : onNone();
    }

    public static T GetValueOrDefault<T>(this Maybe<T> maybe, T fallback = default)
    {
        if (maybe == null) throw new ArgumentNullException(nameof(maybe));

        return maybe.HasValue ? maybe.Value : fallback;
    }

    public static Result<T> ToResult<T>(this Maybe<T> maybe, string errorMessage)
    {
        if (maybe == null) throw new ArgumentNullException(nameof(maybe));
        if (errorMessage == null) throw new ArgumentNullException(nameof(errorMessage));

        return maybe.HasValue
            ? Result<T>.Success(maybe.Value)
            : Result<T>.Failure(errorMessage);
    }
}
