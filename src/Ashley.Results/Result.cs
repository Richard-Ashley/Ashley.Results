namespace Ashley.Results;

/// <summary>
/// Represents the outcome of an operation that either succeeds or fails with an <see cref="Error"/>,
/// without returning a value. For operations that return a value on success, use <see cref="Result{T}"/>.
/// </summary>
public readonly struct Result : IEquatable<Result>
{
    private readonly Error? _error;

    private Result(Error? error)
    {
        _error = error;
    }

    /// <summary><c>true</c> when the operation succeeded.</summary>
    public bool IsSuccess => _error is null;

    /// <summary><c>true</c> when the operation failed.</summary>
    public bool IsFailure => _error is not null;

    /// <summary>
    /// The <see cref="Error"/> when this result is a failure.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when accessed on a successful result.</exception>
    public Error Error => _error
        ?? throw new InvalidOperationException("Cannot access Error on a successful Result.");

    // ── Factory methods ─────────────────────────────────────────────────────

    /// <summary>Creates a successful result.</summary>
    public static Result Success() => new(null);

    /// <summary>Creates a failed result with the given <paramref name="error"/>.</summary>
    public static Result Failure(Error error) =>
        new(error ?? throw new ArgumentNullException(nameof(error)));

    // ── Implicit conversion from Error ──────────────────────────────────────

    /// <summary>Allows <c>return error;</c> to produce a failed result.</summary>
    public static implicit operator Result(Error error) => Failure(error);

    // ── Equality ────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public bool Equals(Result other) =>
        EqualityComparer<Error?>.Default.Equals(_error, other._error);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Result other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _error?.GetHashCode() ?? 0;

    /// <summary>Equality operator.</summary>
    public static bool operator ==(Result left, Result right) => left.Equals(right);

    /// <summary>Inequality operator.</summary>
    public static bool operator !=(Result left, Result right) => !left.Equals(right);

    /// <inheritdoc/>
    public override string ToString() => IsSuccess ? "Success" : $"Failure({_error})";
}
