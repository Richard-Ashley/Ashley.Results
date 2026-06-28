using FluentAssertions;
using Xunit;

namespace Ashley.Results.Tests;

public class ResultAsyncExtensionsTests
{
    // ── MapAsync ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task MapAsync_AsyncSourceSyncMapper_TransformsValue()
    {
        var source = Task.FromResult<Result<int>>(42);

        var result = await source.MapAsync(x => x * 2);

        result.Value.Should().Be(84);
    }

    [Fact]
    public async Task MapAsync_SyncSourceAsyncMapper_TransformsValue()
    {
        Result<int> source = 42;

        var result = await source.MapAsync(async x =>
        {
            await Task.Yield();
            return x * 2;
        });

        result.Value.Should().Be(84);
    }

    [Fact]
    public async Task MapAsync_AsyncSourceAsyncMapper_TransformsValue()
    {
        var source = Task.FromResult<Result<int>>(42);

        var result = await source.MapAsync(async x =>
        {
            await Task.Yield();
            return x * 2;
        });

        result.Value.Should().Be(84);
    }

    [Fact]
    public async Task MapAsync_FailedSource_PassesErrorThrough()
    {
        var error = Error.NotFound("X", "x");
        var source = Task.FromResult<Result<int>>(error);

        var result = await source.MapAsync(x => x * 2);

        result.Error.Should().Be(error);
    }

    // ── BindAsync ────────────────────────────────────────────────────────────

    [Fact]
    public async Task BindAsync_AsyncSourceSyncBinder_ChainsResults()
    {
        var source = Task.FromResult<Result<int>>(42);

        var result = await source.BindAsync(x => Result<string>.Success(x.ToString()));

        result.Value.Should().Be("42");
    }

    [Fact]
    public async Task BindAsync_SyncSourceAsyncBinder_ChainsResults()
    {
        Result<int> source = 42;

        var result = await source.BindAsync(async x =>
        {
            await Task.Yield();
            return Result<string>.Success(x.ToString());
        });

        result.Value.Should().Be("42");
    }

    [Fact]
    public async Task BindAsync_AsyncSourceAsyncBinder_ChainsResults()
    {
        var source = Task.FromResult<Result<int>>(42);

        var result = await source.BindAsync(async x =>
        {
            await Task.Yield();
            return Result<string>.Success(x.ToString());
        });

        result.Value.Should().Be("42");
    }

    [Fact]
    public async Task BindAsync_FailedSource_DoesNotRunBinder()
    {
        var source = Task.FromResult<Result<int>>(Error.NotFound("X", "x"));
        var binderCalled = false;

        await source.BindAsync(async x =>
        {
            binderCalled = true;
            await Task.Yield();
            return Result<string>.Success("never");
        });

        binderCalled.Should().BeFalse();
    }

    // ── MatchAsync ───────────────────────────────────────────────────────────

    [Fact]
    public async Task MatchAsync_OnSuccess_RunsSuccessBranch()
    {
        var source = Task.FromResult<Result<int>>(42);

        var result = await source.MatchAsync(
            onSuccess: v => $"ok:{v}",
            onFailure: e => $"err:{e.Code}");

        result.Should().Be("ok:42");
    }

    [Fact]
    public async Task MatchAsync_OnFailure_RunsFailureBranch()
    {
        var source = Task.FromResult<Result<int>>(Error.NotFound("CODE", "x"));

        var result = await source.MatchAsync(
            onSuccess: v => $"ok:{v}",
            onFailure: e => $"err:{e.Code}");

        result.Should().Be("err:CODE");
    }

    [Fact]
    public async Task MatchAsync_AsyncBranches_BothAwait()
    {
        var source = Task.FromResult<Result<int>>(42);

        var result = await source.MatchAsync(
            onSuccess: async v => { await Task.Yield(); return v * 2; },
            onFailure: async e => { await Task.Yield(); return -1; });

        result.Should().Be(84);
    }

    // ── ThenAsync ────────────────────────────────────────────────────────────

    [Fact]
    public async Task ThenAsync_AsyncSourceSyncAction_RunsAction()
    {
        var source = Task.FromResult<Result<int>>(42);
        var seenValue = 0;

        var result = await source.ThenAsync(v => seenValue = v);

        seenValue.Should().Be(42);
        result.Value.Should().Be(42);
    }

    [Fact]
    public async Task ThenAsync_SyncSourceAsyncAction_RunsAction()
    {
        Result<int> source = 42;
        var seenValue = 0;

        var result = await source.ThenAsync(async v =>
        {
            await Task.Yield();
            seenValue = v;
        });

        seenValue.Should().Be(42);
        result.Value.Should().Be(42);
    }

    [Fact]
    public async Task ThenAsync_AsyncSourceAsyncAction_RunsAction()
    {
        var source = Task.FromResult<Result<int>>(42);
        var seenValue = 0;

        await source.ThenAsync(async v =>
        {
            await Task.Yield();
            seenValue = v;
        });

        seenValue.Should().Be(42);
    }

    [Fact]
    public async Task ThenAsync_FailedSource_DoesNotRunAction()
    {
        var source = Task.FromResult<Result<int>>(Error.NotFound("X", "x"));
        var called = false;

        await source.ThenAsync(async v =>
        {
            called = true;
            await Task.Yield();
        });

        called.Should().BeFalse();
    }

    // ── Realistic mixed sync/async chain ─────────────────────────────────────

    [Fact]
    public async Task Chain_MixedSyncAsync_AllSucceed_ProducesFinalValue()
    {
        var result = await GetMemberAsync(1)
            .MapAsync(m => m.ToUpper())                      // sync after async
            .BindAsync(name => CheckAuthorizedAsync(name))   // async after async
            .ThenAsync(name => Task.CompletedTask);          // async side effect

        result.Value.Should().Be("RICHARD");
    }

    [Fact]
    public async Task Chain_MixedSyncAsync_FailureShortCircuits()
    {
        var result = await GetMemberAsync(999) // returns NotFound
            .MapAsync(m => m.ToUpper())
            .BindAsync(name => CheckAuthorizedAsync(name));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("MEMBER_NOT_FOUND");
    }

    private static Task<Result<string>> GetMemberAsync(int id) =>
        Task.FromResult<Result<string>>(
            id == 1 ? "Richard" : Error.NotFound("MEMBER_NOT_FOUND", "Member not found"));

    private static async Task<Result<string>> CheckAuthorizedAsync(string name)
    {
        await Task.Yield();
        return name.Length > 0 ? name : Error.Forbidden("UNAUTHORIZED", "No access");
    }
}
