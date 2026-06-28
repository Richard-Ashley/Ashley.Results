namespace Ashley.Results;

/// <summary>
/// Represents a failure: a stable machine-readable <see cref="Code"/>, a human-readable
/// <see cref="Message"/>, and a <see cref="Type"/> category for HTTP/log/retry mapping.
/// </summary>
/// <remarks>
/// Use the static factory methods (<see cref="NotFound"/>, <see cref="Validation"/>,
/// <see cref="Conflict"/>, etc.) rather than constructing directly — they set the
/// <see cref="Type"/> appropriately.
/// </remarks>
public sealed record Error
{
    /// <summary>
    /// Sentinel value representing the absence of an error. Used internally to denote
    /// a successful result; should not be returned from operations as a "no error" signal.
    /// </summary>
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);

    /// <summary>
    /// A stable, machine-readable error code. Convention: SCREAMING_SNAKE_CASE
    /// scoped by domain, e.g. <c>MEMBER_NOT_FOUND</c>, <c>BOOKING_SLOT_TAKEN</c>.
    /// </summary>
    public string Code { get; }

    /// <summary>A human-readable description of what went wrong.</summary>
    public string Message { get; }

    /// <summary>The category of error, used for mapping to HTTP status codes and similar.</summary>
    public ErrorType Type { get; }

    /// <summary>
    /// Constructs an <see cref="Error"/>. Prefer the static factory methods unless you
    /// need a category not covered by them.
    /// </summary>
    public Error(string code, string message, ErrorType type = ErrorType.Failure)
    {
        Code = code ?? throw new ArgumentNullException(nameof(code));
        Message = message ?? throw new ArgumentNullException(nameof(message));
        Type = type;
    }

    // ── Factory methods ─────────────────────────────────────────────────────

    /// <summary>Creates a <see cref="ErrorType.Failure"/> error.</summary>
    public static Error Failure(string code, string message) =>
        new(code, message, ErrorType.Failure);

    /// <summary>Creates a <see cref="ErrorType.Validation"/> error (HTTP 400).</summary>
    public static Error Validation(string code, string message) =>
        new(code, message, ErrorType.Validation);

    /// <summary>Creates a <see cref="ErrorType.NotFound"/> error (HTTP 404).</summary>
    public static Error NotFound(string code, string message) =>
        new(code, message, ErrorType.NotFound);

    /// <summary>Creates a <see cref="ErrorType.Conflict"/> error (HTTP 409).</summary>
    public static Error Conflict(string code, string message) =>
        new(code, message, ErrorType.Conflict);

    /// <summary>Creates a <see cref="ErrorType.Unauthorized"/> error (HTTP 401).</summary>
    public static Error Unauthorized(string code, string message) =>
        new(code, message, ErrorType.Unauthorized);

    /// <summary>Creates a <see cref="ErrorType.Forbidden"/> error (HTTP 403).</summary>
    public static Error Forbidden(string code, string message) =>
        new(code, message, ErrorType.Forbidden);

    /// <summary>Creates a <see cref="ErrorType.Unavailable"/> error (HTTP 503).</summary>
    public static Error Unavailable(string code, string message) =>
        new(code, message, ErrorType.Unavailable);

    /// <inheritdoc/>
    public override string ToString() => $"[{Type}] {Code}: {Message}";
}
