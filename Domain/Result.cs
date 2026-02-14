using System;

namespace RegexWorkbench.Domain;

/// <summary>
/// Discriminated union representing the outcome of an operation.
/// Either a <see cref="Success{T,E}"/> with a value or a <see cref="Failure{T,E}"/> with an error.
/// </summary>
/// <typeparam name="T">The success value type.</typeparam>
/// <typeparam name="E">The error type.</typeparam>
public abstract record Result<T, E>
{
    private Result() { }

    /// <summary>
    /// Represents a successful result containing a value.
    /// </summary>
    public sealed record Success(T Value) : Result<T, E>;

    /// <summary>
    /// Represents a failed result containing an error.
    /// </summary>
    public sealed record Failure(E Error) : Result<T, E>;

    /// <summary>
    /// Maps the success value to a new type using the provided function.
    /// </summary>
    public Result<TNew, E> Map<TNew>(Func<T, TNew> map) => this switch
    {
        Success(var value) => new Result<TNew, E>.Success(map(value)),
        Failure(var error) => new Result<TNew, E>.Failure(error),
        _ => throw new InvalidOperationException()
    };

    /// <summary>
    /// Chains a new operation that returns a <see cref="Result{T,E}"/> onto a successful result.
    /// Short-circuits on failure (railway-oriented programming).
    /// </summary>
    public Result<TNew, E> Then<TNew>(Func<T, Result<TNew, E>> bind) => this switch
    {
        Success(var value) => bind(value),
        Failure(var error) => new Result<TNew, E>.Failure(error),
        _ => throw new InvalidOperationException()
    };

    /// <summary>
    /// Executes an action on the success value without changing the result.
    /// </summary>
    public Result<T, E> Tap(Action<T> action)
    {
        if (this is Success(var value))
            action(value);
        return this;
    }

    /// <summary>
    /// Pattern-matches the result, returning the appropriate value.
    /// </summary>
    public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<E, TResult> onFailure) => this switch
    {
        Success(var value) => onSuccess(value),
        Failure(var error) => onFailure(error),
        _ => throw new InvalidOperationException()
    };

    /// <summary>
    /// Returns the success value or the provided fallback.
    /// </summary>
    public T GetValueOrDefault(T fallback) => this switch
    {
        Success(var value) => value,
        _ => fallback
    };

    /// <summary>
    /// Returns true if the result is a success.
    /// </summary>
    public bool IsSuccess => this is Success;

    /// <summary>
    /// Returns true if the result is a failure.
    /// </summary>
    public bool IsFailure => this is Failure;
}

/// <summary>
/// Factory methods for creating <see cref="Result{T,E}"/> instances.
/// </summary>
public static class Result
{
    public static Result<T, E> Ok<T, E>(T value) => new Result<T, E>.Success(value);
    public static Result<T, E> Fail<T, E>(E error) => new Result<T, E>.Failure(error);
}
