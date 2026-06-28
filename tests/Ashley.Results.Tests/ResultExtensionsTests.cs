using FluentAssertions;
using Xunit;

namespace Ashley.Results.Tests;

public class ResultExtensionsTests
{
    // ── Map ──────────────────────────────────────────────────────────────────

    [Fact]
    public void Map_OnSuccess_TransformsValue()
    {
        Result<int> source = 42;

        var result = source.Map(x => x.ToString());

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("42");
    }

    [Fact]
    public void Map_OnFailure_PassesErrorThrough()
    {
        var error = Error.NotFound("X", "x");
        Result<int> source = error;

        var result = source.Map(x => x.ToString());

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(error);
    }

    [Fact]
    public void Map_NullMapper_Throws()
    {
        Result<int> source = 42;

        var act = () => source.Map<int, string>(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    // ── Bind ─────────────────────────────────────────────────────────────────

    [Fact]
    public void Bind_OnSuccess_RunsBinder()
    {
        Result<int> source = 42;

        var result = source.Bind(x => Result<string>.Success(x.ToString()));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("42");
    }

    [Fact]
    public void Bind_OnSuccess_BinderFails_PropagatesBinderError()
    {
        Result<int> source = 42;
        var binderError = Error.Validation("BAD", "bad");

        var result = source.Bind(x => Result<string>.Failure(binderError));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(binderError);
    }

    [Fact]
    public void Bind_OnFailure_DoesNotRunBinder()
    {
        var sourceError = Error.NotFound("X", "x");
        Result<int> source = sourceError;
        var binderCalled = false;

        var result = source.Bind(x =>
        {
            binderCalled = true;
            return Result<string>.Success("never");
        });

        binderCalled.Should().BeFalse();
        result.Error.Should().Be(sourceError);
    }

    [Fact]
    public void Bind_NonGeneric_OnSuccess_RunsBinder()
    {
        Result<int> source = 42;

        var result = source.Bind(x => Result.Success());

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void Bind_NonGeneric_OnFailure_PassesErrorThrough()
    {
        var error = Error.Conflict("X", "x");
        Result<int> source = error;

        var result = source.Bind(x => Result.Success());

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(error);
    }

    // ── Match ────────────────────────────────────────────────────────────────

    [Fact]
    public void Match_OnSuccess_RunsSuccessFunction()
    {
        Result<int> source = 42;

        var result = source.Match(
            onSuccess: v => $"ok:{v}",
            onFailure: e => $"err:{e.Code}");

        result.Should().Be("ok:42");
    }

    [Fact]
    public void Match_OnFailure_RunsFailureFunction()
    {
        Result<int> source = Error.NotFound("MEMBER_NOT_FOUND", "x");

        var result = source.Match(
            onSuccess: v => $"ok:{v}",
            onFailure: e => $"err:{e.Code}");

        result.Should().Be("err:MEMBER_NOT_FOUND");
    }

    [Fact]
    public void Match_NullSuccessFunction_Throws()
    {
        Result<int> source = 42;

        var act = () => source.Match<int, string>(null!, e => "");

        act.Should().Throw<ArgumentNullException>();
    }

    // ── Then ─────────────────────────────────────────────────────────────────

    [Fact]
    public void Then_OnSuccess_RunsAction_AndReturnsSameResult()
    {
        Result<int> source = 42;
        var calledWith = 0;

        var result = source.Then(v => calledWith = v);

        calledWith.Should().Be(42);
        result.Should().Be(source);
    }

    [Fact]
    public void Then_OnFailure_DoesNotRunAction()
    {
        var error = Error.NotFound("X", "x");
        Result<int> source = error;
        var called = false;

        var result = source.Then(v => called = true);

        called.Should().BeFalse();
        result.Error.Should().Be(error);
    }

    [Fact]
    public void ThenError_OnFailure_RunsAction()
    {
        Result<int> source = Error.NotFound("X", "x");
        var called = false;

        var result = source.ThenError(e => called = true);

        called.Should().BeTrue();
        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void ThenError_OnSuccess_DoesNotRunAction()
    {
        Result<int> source = 42;
        var called = false;

        source.ThenError(e => called = true);

        called.Should().BeFalse();
    }

    // ── Chaining ─────────────────────────────────────────────────────────────

    [Fact]
    public void Chain_AllSucceed_ProducesFinalValue()
    {
        Result<int> start = 10;

        var result = start
            .Map(x => x * 2)
            .Bind(x => Result<int>.Success(x + 1))
            .Map(x => $"value:{x}");

        result.Value.Should().Be("value:21");
    }

    [Fact]
    public void Chain_FailureShortCircuits_RestSkipped()
    {
        Result<int> start = 10;
        var middleError = Error.Validation("HALT", "halt");
        var laterCalled = false;

        var result = start
            .Map(x => x * 2)
            .Bind(x => Result<int>.Failure(middleError))
            .Map(x =>
            {
                laterCalled = true;
                return x.ToString();
            });

        laterCalled.Should().BeFalse();
        result.Error.Should().Be(middleError);
    }
}
