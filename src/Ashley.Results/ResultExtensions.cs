namespace Ashley.Results;

/// <summary>
/// Fluent operators for <see cref="Result{T}"/> — chain transformations and side effects
/// without manually checking <see cref="Result{T}.IsSuccess"/> between each step.
/// </summary>
public static class ResultExtensions
{
    // ── Map ──────────────────────────────────────────────────────────────────

    /// <summary>
    /// If <paramref name="result"/> succeeded, transforms its value using <paramref name="mapper"/>.
    /// If it failed, the error is passed through unchanged.
    /// </summary>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; name = GetMember(id).Map(m => m.FullName);
    /// </code>
    /// </example>
    public static Result<TOut> Map<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> mapper)
    {
        if (mapper is null) throw new ArgumentNullException(nameof(mapper));
        return result.IsSuccess ? mapper(result.Value) : Result<TOut>.Failure(result.Error);
    }

    // ── Bind ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// If <paramref name="result"/> succeeded, runs <paramref name="binder"/> which itself returns
    /// a <see cref="Result{T}"/>. If either step fails, the chain short-circuits.
    /// </summary>
    /// <example>
    /// <code>
    /// Result&lt;Member&gt; r = GetMember(id).Bind(m => CheckAuthorized(m));
    /// </code>
    /// </example>
    public static Result<TOut> Bind<TIn, TOut>(this Result<TIn> result, Func<TIn, Result<TOut>> binder)
    {
        if (binder is null) throw new ArgumentNullException(nameof(binder));
        return result.IsSuccess ? binder(result.Value) : Result<TOut>.Failure(result.Error);
    }

    /// <summary>Overload of <see cref="Bind{TIn, TOut}"/> for binders that return a non-generic <see cref="Result"/>.</summary>
    public static Result Bind<TIn>(this Result<TIn> result, Func<TIn, Result> binder)
    {
        if (binder is null) throw new ArgumentNullException(nameof(binder));
        return result.IsSuccess ? binder(result.Value) : Result.Failure(result.Error);
    }

    // ── Match ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Converges both branches into a single value of type <typeparamref name="TOut"/>.
    /// Use this at the end of a chain to produce an HTTP response, a view model, etc.
    /// </summary>
    /// <example>
    /// <code>
    /// IActionResult response = result.Match(
    ///     onSuccess: booking => Ok(booking),
    ///     onFailure: error   => Problem(error.Message));
    /// </code>
    /// </example>
    public static TOut Match<TIn, TOut>(
        this Result<TIn> result,
        Func<TIn, TOut> onSuccess,
        Func<Error, TOut> onFailure)
    {
        if (onSuccess is null) throw new ArgumentNullException(nameof(onSuccess));
        if (onFailure is null) throw new ArgumentNullException(nameof(onFailure));
        return result.IsSuccess ? onSuccess(result.Value) : onFailure(result.Error);
    }

    // ── Then (side effect, sync) ─────────────────────────────────────────────

    /// <summary>
    /// If <paramref name="result"/> succeeded, runs <paramref name="action"/> on the value
    /// purely for its side effect, then returns the original result unchanged.
    /// </summary>
    /// <example>
    /// <code>
    /// return CreateBooking(...).Then(b => _logger.LogInformation("Created {Id}", b.Id));
    /// </code>
    /// </example>
    public static Result<T> Then<T>(this Result<T> result, Action<T> action)
    {
        if (action is null) throw new ArgumentNullException(nameof(action));
        if (result.IsSuccess) action(result.Value);
        return result;
    }

    /// <summary>
    /// If <paramref name="result"/> failed, runs <paramref name="action"/> on the error
    /// purely for its side effect, then returns the original result unchanged.
    /// </summary>
    public static Result<T> ThenError<T>(this Result<T> result, Action<Error> action)
    {
        if (action is null) throw new ArgumentNullException(nameof(action));
        if (result.IsFailure) action(result.Error);
        return result;
    }
}
