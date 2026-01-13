using FlowaX.Core;
using System;
using System.Collections.Generic;

namespace FlowaX.Extensions;

public static class ResultExtensions
{
    // Map (Synchron)
    public static Result<TOut> Map<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> func)
        => result switch
        {
            Success<TIn> s => Result<TOut>.Success(func(s.Value)),
            Failure<TIn> f => Result<TOut>.Failure(f.Error),
            _ => throw new InvalidOperationException("Ungültiger Zustand")
        };

    public static Result<TOut> Select<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> func)
        => result.Map(func);

    // Bind (Synchron)
    public static Result<TOut> Bind<TIn, TOut>(this Result<TIn> result, Func<TIn, Result<TOut>> func)
        => result switch
        {
            Success<TIn> s => func(s.Value),
            Failure<TIn> f => Result<TOut>.Failure(f.Error),
            _ => throw new InvalidOperationException("Ungültiger Zustand")
        };

    public static Result<TOut> SelectMany<TIn, TOut>(this Result<TIn> result, Func<TIn, Result<TOut>> func)
        => result.Bind(func);

    public static Result<TResult> SelectMany<TIn, TCollection, TResult>(
        this Result<TIn> result,
        Func<TIn, Result<TCollection>> collectionSelector,
        Func<TIn, TCollection, TResult> resultSelector)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (collectionSelector == null) throw new ArgumentNullException(nameof(collectionSelector));
        if (resultSelector == null) throw new ArgumentNullException(nameof(resultSelector));

        return result.Bind(
            value => collectionSelector(value).Map(
                collection => resultSelector(value, collection)));
    }

    // Match für Fluent API
    public static void Match<T>(this Result<T> result, Action<T> onSuccess, Action<string> onFailure)
    {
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
        return result switch
        {
            Success<T> s => onSuccess(s.Value),
            Failure<T> f => onFailure(f.Error),
            _ => throw new InvalidOperationException("Ungültiger Zustand")
        };
    }

    public static Result<T> Ensure<T>(
        this Result<T> result,
        Func<T, bool> predicate,
        string errorMessage)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));
        if (errorMessage == null) throw new ArgumentNullException(nameof(errorMessage));

        return result switch
        {
            Success<T> s when predicate(s.Value) => result,
            Success<T> _ => Result<T>.Failure(errorMessage),
            Failure<T> f => Result<T>.Failure(f.Error),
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

    public static Result<T> TapError<T>(this Result<T> result, Action<string, Exception?> onFailure)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (onFailure == null) throw new ArgumentNullException(nameof(onFailure));

        if (result is Failure<T> failure)
        {
            onFailure(failure.Error, failure.Exception);
        }

        return result;
    }

    public static Result<T> MapError<T>(
        this Result<T> result,
        Func<string, string> map)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (map == null) throw new ArgumentNullException(nameof(map));

        return result switch
        {
            Success<T> s => Result<T>.Success(s.Value),
            Failure<T> f => Result<T>.Failure(map(f.Error)),
            _ => throw new InvalidOperationException("Ungültiger Zustand")
        };
    }

    public static Result<TOut> MapTry<TIn, TOut>(
        this Result<TIn> result,
        Func<TIn, TOut> func)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (func == null) throw new ArgumentNullException(nameof(func));

        return result switch
        {
            Success<TIn> s => Result<TOut>.From(() => func(s.Value)),
            Failure<TIn> f => Result<TOut>.Failure(f.Error),
            _ => throw new InvalidOperationException("Ungültiger Zustand")
        };
    }

    public static Result<TOut> BindTry<TIn, TOut>(
        this Result<TIn> result,
        Func<TIn, Result<TOut>> func)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (func == null) throw new ArgumentNullException(nameof(func));

        return result switch
        {
            Success<TIn> s => Result<Result<TOut>>.From(() => func(s.Value))
                .Bind(inner => inner),
            Failure<TIn> f => Result<TOut>.Failure(f.Error),
            _ => throw new InvalidOperationException("Ungültiger Zustand")
        };
    }

    public static Result<T> Recover<T>(this Result<T> result, Func<string, T> fallback)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (fallback == null) throw new ArgumentNullException(nameof(fallback));

        return result switch
        {
            Success<T> s => Result<T>.Success(s.Value),
            Failure<T> f => Result<T>.Success(fallback(f.Error)),
            _ => throw new InvalidOperationException("Ungültiger Zustand")
        };
    }

    public static Result<IReadOnlyList<T>> Sequence<T>(this IEnumerable<Result<T>> results)
    {
        if (results == null) throw new ArgumentNullException(nameof(results));

        var values = new List<T>();
        var errors = new List<string>();

        foreach (var result in results)
        {
            switch (result)
            {
                case Success<T> success:
                    values.Add(success.Value);
                    break;
                case Failure<T> failure:
                    errors.Add(failure.Error);
                    break;
                default:
                    throw new InvalidOperationException("Ungültiger Zustand");
            }
        }

        return errors.Count == 0
            ? Result<IReadOnlyList<T>>.Success(values)
            : Result<IReadOnlyList<T>>.Failure(string.Join("; ", errors));
    }

    public static Result<T> Where<T>(this Result<T> result, Func<T, bool> predicate)
        => result.Ensure(predicate, "Bedingung nicht erfüllt.");

    public static Result<T> Where<T>(this Result<T> result, Func<T, bool> predicate, string errorMessage)
        => result.Ensure(predicate, errorMessage);

    public static bool TryGetValue<T>(this Result<T> result, out T value)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));

        if (result is Success<T> success)
        {
            value = success.Value;
            return true;
        }

        value = default;
        return false;
    }

    public static Result<T> Flatten<T>(this Result<Result<T>> result)
        => result.Bind(inner => inner);

    public static Maybe<T> ToMaybe<T>(this Result<T> result)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));

        return result is Success<T> success
            ? Maybe<T>.Some(success.Value)
            : Maybe<T>.None();
    }

    public static Result<(TLeft, TRight)> Zip<TLeft, TRight>(
        this Result<TLeft> left,
        Result<TRight> right)
    {
        if (left == null) throw new ArgumentNullException(nameof(left));
        if (right == null) throw new ArgumentNullException(nameof(right));

        if (left is Failure<TLeft> leftFailure)
        {
            return Result<(TLeft, TRight)>.Failure(leftFailure.Error);
        }

        if (right is Failure<TRight> rightFailure)
        {
            return Result<(TLeft, TRight)>.Failure(rightFailure.Error);
        }

        var leftValue = ((Success<TLeft>)left).Value;
        var rightValue = ((Success<TRight>)right).Value;
        return Result<(TLeft, TRight)>.Success((leftValue, rightValue));
    }

    public static Result<TResult> Zip<TLeft, TRight, TResult>(
        this Result<TLeft> left,
        Result<TRight> right,
        Func<TLeft, TRight, TResult> selector)
    {
        if (selector == null) throw new ArgumentNullException(nameof(selector));

        return left.Zip(right).Map(tuple => selector(tuple.Item1, tuple.Item2));
    }
}  
