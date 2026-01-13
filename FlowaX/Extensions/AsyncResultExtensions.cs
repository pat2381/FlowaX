using FlowaX.Core;
using System;

namespace FlowaX.Extensions;

public static class AsyncResultExtensions
{
    // Asynchrones Binden
    public static async Task<Result<TOut>> BindAsync<TIn, TOut>(
            this Result<TIn> result, Func<TIn, Task<Result<TOut>>> func)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (func == null) throw new ArgumentNullException(nameof(func));

        return result switch
        {
            Success<TIn> s => await func(s.Value).ConfigureAwait(false),
            Failure<TIn> f => Result<TOut>.Failure(f.Error),
            _ => throw new InvalidOperationException("Ungültiger Zustand")
        };
    }

    // Asynchrones Map
    public static async Task<Result<TOut>> MapAsync<TIn, TOut>(
        this Task<Result<TIn>> task, Func<TIn, Task<TOut>> func)
    {
        if (task == null) throw new ArgumentNullException(nameof(task));
        if (func == null) throw new ArgumentNullException(nameof(func));

        var result = await task.ConfigureAwait(false);
        return result switch
        {
            Success<TIn> s => Result<TOut>.Success(await func(s.Value).ConfigureAwait(false)),
            Failure<TIn> f => Result<TOut>.Failure(f.Error),
            _ => throw new InvalidOperationException("Ungültiger Zustand")
        };
    }

    public static async Task<Result<T>> TapAsync<T>(
        this Task<Result<T>> task,
        Func<T, Task> onSuccess)
    {
        if (task == null) throw new ArgumentNullException(nameof(task));
        if (onSuccess == null) throw new ArgumentNullException(nameof(onSuccess));

        var result = await task.ConfigureAwait(false);
        if (result is Success<T> success)
        {
            await onSuccess(success.Value).ConfigureAwait(false);
        }

        return result;
    }

    public static async Task<Result<T>> EnsureAsync<T>(
        this Task<Result<T>> task,
        Func<T, Task<bool>> predicate,
        string errorMessage)
    {
        if (task == null) throw new ArgumentNullException(nameof(task));
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));
        if (errorMessage == null) throw new ArgumentNullException(nameof(errorMessage));

        var result = await task.ConfigureAwait(false);
        return result switch
        {
            Success<T> s when await predicate(s.Value).ConfigureAwait(false) => result,
            Success<T> _ => Result<T>.Failure(errorMessage),
            Failure<T> f => Result<T>.Failure(f.Error),
            _ => throw new InvalidOperationException("Ungültiger Zustand")
        };
    }
}
