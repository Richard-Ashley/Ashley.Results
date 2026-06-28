namespace Ashley.Results;

/// <summary>
/// Async variants of the fluent operators. Each operator has overloads so a chain
/// can mix sync and async steps without manual <c>Task.FromResult</c> bridging.
/// </summary>
public static class ResultAsyncExtensions
{
    // ── MapAsync ─────────────────────────────────────────────────────────────

    /// <summary>Async source, sync mapper.</summary>
    public static async Task<Result<TOut>> MapAsync<TIn, TOut>(
        this Task<Result<TIn>> resultTask,
        Func<TIn, TOut> mapper)
    {
        if (mapper is null) throw new ArgumentNullException(nameof(mapper));
        var result = await resultTask.ConfigureAwait(false);
        return result.Map(mapper);
    }

    /// <summary>Sync source, async mapper.</summary>
    public static async Task<Result<TOut>> MapAsync<TIn, TOut>(
        this Result<TIn> result,
        Func<TIn, Task<TOut>> mapper)
    {
        if (mapper is null) throw new ArgumentNullException(nameof(mapper));
        return result.IsSuccess
            ? await mapper(result.Value).ConfigureAwait(false)
            : Result<TOut>.Failure(result.Error);
    }

    /// <summary>Async source, async mapper.</summary>
    public static async Task<Result<TOut>> MapAsync<TIn, TOut>(
        this Task<Result<TIn>> resultTask,
        Func<TIn, Task<TOut>> mapper)
    {
        if (mapper is null) throw new ArgumentNullException(nameof(mapper));
        var result = await resultTask.ConfigureAwait(false);
        return result.IsSuccess
            ? await mapper(result.Value).ConfigureAwait(false)
            : Result<TOut>.Failure(result.Error);
    }

    // ── BindAsync ────────────────────────────────────────────────────────────

    /// <summary>Async source, sync binder.</summary>
    public static async Task<Result<TOut>> BindAsync<TIn, TOut>(
        this Task<Result<TIn>> resultTask,
        Func<TIn, Result<TOut>> binder)
    {
        if (binder is null) throw new ArgumentNullException(nameof(binder));
        var result = await resultTask.ConfigureAwait(false);
        return result.Bind(binder);
    }

    /// <summary>Sync source, async binder.</summary>
    public static async Task<Result<TOut>> BindAsync<TIn, TOut>(
        this Result<TIn> result,
        Func<TIn, Task<Result<TOut>>> binder)
    {
        if (binder is null) throw new ArgumentNullException(nameof(binder));
        return result.IsSuccess
            ? await binder(result.Value).ConfigureAwait(false)
            : Result<TOut>.Failure(result.Error);
    }

    /// <summary>Async source, async binder.</summary>
    public static async Task<Result<TOut>> BindAsync<TIn, TOut>(
        this Task<Result<TIn>> resultTask,
        Func<TIn, Task<Result<TOut>>> binder)
    {
        if (binder is null) throw new ArgumentNullException(nameof(binder));
        var result = await resultTask.ConfigureAwait(false);
        return result.IsSuccess
            ? await binder(result.Value).ConfigureAwait(false)
            : Result<TOut>.Failure(result.Error);
    }

    // ── MatchAsync ───────────────────────────────────────────────────────────

    /// <summary>Async source, sync match.</summary>
    public static async Task<TOut> MatchAsync<TIn, TOut>(
        this Task<Result<TIn>> resultTask,
        Func<TIn, TOut> onSuccess,
        Func<Error, TOut> onFailure)
    {
        if (onSuccess is null) throw new ArgumentNullException(nameof(onSuccess));
        if (onFailure is null) throw new ArgumentNullException(nameof(onFailure));
        var result = await resultTask.ConfigureAwait(false);
        return result.Match(onSuccess, onFailure);
    }

    /// <summary>Async source, async match.</summary>
    public static async Task<TOut> MatchAsync<TIn, TOut>(
        this Task<Result<TIn>> resultTask,
        Func<TIn, Task<TOut>> onSuccess,
        Func<Error, Task<TOut>> onFailure)
    {
        if (onSuccess is null) throw new ArgumentNullException(nameof(onSuccess));
        if (onFailure is null) throw new ArgumentNullException(nameof(onFailure));
        var result = await resultTask.ConfigureAwait(false);
        return result.IsSuccess
            ? await onSuccess(result.Value).ConfigureAwait(false)
            : await onFailure(result.Error).ConfigureAwait(false);
    }

    // ── ThenAsync ────────────────────────────────────────────────────────────

    /// <summary>Async source, sync side effect.</summary>
    public static async Task<Result<T>> ThenAsync<T>(
        this Task<Result<T>> resultTask,
        Action<T> action)
    {
        if (action is null) throw new ArgumentNullException(nameof(action));
        var result = await resultTask.ConfigureAwait(false);
        return result.Then(action);
    }

    /// <summary>Sync source, async side effect.</summary>
    public static async Task<Result<T>> ThenAsync<T>(
        this Result<T> result,
        Func<T, Task> action)
    {
        if (action is null) throw new ArgumentNullException(nameof(action));
        if (result.IsSuccess) await action(result.Value).ConfigureAwait(false);
        return result;
    }

    /// <summary>Async source, async side effect.</summary>
    public static async Task<Result<T>> ThenAsync<T>(
        this Task<Result<T>> resultTask,
        Func<T, Task> action)
    {
        if (action is null) throw new ArgumentNullException(nameof(action));
        var result = await resultTask.ConfigureAwait(false);
        if (result.IsSuccess) await action(result.Value).ConfigureAwait(false);
        return result;
    }
}
