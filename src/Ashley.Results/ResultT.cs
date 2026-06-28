namespace Ashley.Results;

/// <summary>
/// Represents the outcome of an operation that either succeeds with a value of type <typeparamref name="T"/>
/// or fails with an <see cref="Error"/>. Acts as a typed alternative to exception-based control flow
/// for expected failure cases.
/// </summary>
/// <typeparam name="T">The type of the success value.</typeparam>
public readonly struct Result<T> : IEquatable<Result<T>>
{
    private readonly T? _value;
    private readonly Error? _error;

    private Result(T value)
    {
        _value = value;
        _error = null;
    }

    private Result(Error error)
    {
        _value = default;
        _error = error;
    }

    /// <summary><c>true</c> when the operation succeeded and a value is available.</summary>
    public bool IsSuccess => _error is null;

    /// <summary><c>true</c> when the operation failed and an <see cref="Error"/> is available.</summary>
    public bool IsFailure => _error is not null;

    /// <summary>The success value.</summary>
    /// <exception cref="InvalidOperationException">Thrown when accessed on a failed result.</exception>
    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException(
            $"Cannot access Value on a failed Result. Error: {_error}");

    /// <summary>The error.</summary>
    /// <exception cref="InvalidOperationException">Thrown when accessed on a successful result.</exception>
    public Error Error => _error
        ?? throw new InvalidOperationException("Cannot access Error on a successful Result.");

    // ── Factory methods ─────────────────────────────────────────────────────

    /// <summary>Creates a successful result wrapping <paramref name="value"/>.</summary>
    public static Result<T> Success(T value) => new(value);

    /// <summary>Creates a failed result with the given <paramref name="error"/>.</summary>
    public static Result<T> Failure(Error error) =>
        new(error ?? throw new ArgumentNullException(nameof(error)));

    // ── Implicit conversions ────────────────────────────────────────────────

    /// <summary>Allows <c>return value;</c> to produce a successful result.</summary>
    public static implicit operator Result<T>(T value) => Success(value);

    /// <summary>Allows <c>return error;</c> to produce a failed result.</summary>
    public static implicit operator Result<T>(Error error) => Failure(error);

    /// <summary>
    /// Allows converting a typed result to an untyped <see cref="Result"/>,
    /// discarding the value but preserving success/failure state.
    /// </summary>
    public static implicit operator Result(Result<T> result) =>
        result.IsSuccess ? Result.Success() : Result.Failure(result._error!);

    // ── Equality ────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public bool Equals(Result<T> other)
    {
        if (IsSuccess != other.IsSuccess) return false;
        return IsSuccess
            ? EqualityComparer<T?>.Default.Equals(_value, other._value)
            : EqualityComparer<Error?>.Default.Equals(_error, other._error);
    }

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Result<T> other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => IsSuccess
        ? EqualityComparer<T?>.Default.GetHashCode(_value!)
        : _error!.GetHashCode();

    /// <summary>Equality operator.</summary>
    public static bool operator ==(Result<T> left, Result<T> right) => left.Equals(right);

    /// <summary>Inequality operator.</summary>
    public static bool operator !=(Result<T> left, Result<T> right) => !left.Equals(right);

    /// <inheritdoc/>
    public override string ToString() => IsSuccess ? $"Success({_value})" : $"Failure({_error})";
}
