namespace Ashley.Results;

/// <summary>
/// Categorizes an <see cref="Error"/> so callers can map results to HTTP status codes,
/// log levels, or retry policies without inspecting the error code string.
/// </summary>
public enum ErrorType
{
    /// <summary>Generic failure with no more specific category. Maps to HTTP 500.</summary>
    Failure = 0,

    /// <summary>Input was invalid or violated business rules. Maps to HTTP 400.</summary>
    Validation = 1,

    /// <summary>The requested resource was not found. Maps to HTTP 404.</summary>
    NotFound = 2,

    /// <summary>The action conflicts with existing state. Maps to HTTP 409.</summary>
    Conflict = 3,

    /// <summary>The caller is not authenticated. Maps to HTTP 401.</summary>
    Unauthorized = 4,

    /// <summary>The caller is authenticated but not permitted. Maps to HTTP 403.</summary>
    Forbidden = 5,

    /// <summary>The operation is currently unavailable. Maps to HTTP 503.</summary>
    Unavailable = 6,
}
