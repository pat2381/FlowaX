using System;
using FlowaX.Core;

namespace FlowaX.Extensions;

public static class ResultExtensions
{
    // Map (Synchron)
    public static Result<TOut> Map<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> func)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (func == null) throw new ArgumentNullException(nameof(func));

        return result switch
        {
            Success<TIn> s => Result<TOut>.Success(func(s.Value)),
            Failure<TIn> f => Result<TOut>.Failure(f.Error),
            _ => throw new InvalidOperationException("Ungültiger Zustand")
        };
    }

    // Bind (Synchron)
    public static Result<TOut> Bind<TIn, TOut>(this Result<TIn> result, Func<TIn, Result<TOut>> func)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (func == null) throw new ArgumentNullException(nameof(func));

        return result switch
        {
            Success<TIn> s => func(s.Value),
            Failure<TIn> f => Result<TOut>.Failure(f.Error),
            _ => throw new InvalidOperationException("Ungültiger Zustand")
        };
    }

    // Match für Fluent API
    public static void Match<T>(this Result<T> result, Action<T> onSuccess, Action<string> onFailure)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (onSuccess == null) throw new ArgumentNullException(nameof(onSuccess));
        if (onFailure == null) throw new ArgumentNullException(nameof(onFailure));

        switch (result)
        {
            case Success<T> s:
                onSuccess(s.Value);
                break;
            case Failure<T> f:
                onFailure(f.Error);
                break;
        }
    }

    public static TResult Match<T, TResult>(
        this Result<T> result,
        Func<T, TResult> onSuccess,
        Func<string, TResult> onFailure)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (onSuccess == null) throw new ArgumentNullException(nameof(onSuccess));
        if (onFailure == null) throw new ArgumentNullException(nameof(onFailure));

        return result switch
        {
            Success<T> s => onSuccess(s.Value),
            Failure<T> f => onFailure(f.Error),
            _ => throw new InvalidOperationException("Ungültiger Zustand")
        };
    }

    public static Result<T> Tap<T>(this Result<T> result, Action<T> onSuccess)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (onSuccess == null) throw new ArgumentNullException(nameof(onSuccess));

        if (result is Success<T> success)
        {
            onSuccess(success.Value);
        }

        return result;
    }

    public static Result<T> TapError<T>(this Result<T> result, Action<string> onFailure)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (onFailure == null) throw new ArgumentNullException(nameof(onFailure));

        if (result is Failure<T> failure)
        {
            onFailure(failure.Error);
        }

        return result;
    }

    public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> predicate, string error)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));
        if (error == null) throw new ArgumentNullException(nameof(error));

        return result switch
        {
            Success<T> s when predicate(s.Value) => result,
            Success<T> _ => Result<T>.Failure(error),
            Failure<T> f => Result<T>.Failure(f.Error),
            _ => throw new InvalidOperationException("Ungültiger Zustand")
        };
    }
}  
