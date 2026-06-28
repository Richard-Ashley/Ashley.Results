using FluentAssertions;
using Xunit;

namespace Ashley.Results.Tests;

public class EdgeCaseTests
{
    // ── Exceptions inside operators propagate (don't get swallowed) ─────────

    [Fact]
    public void Map_MapperThrows_ExceptionPropagates()
    {
        Result<int> source = 42;

        var act = () => source.Map<int, string>(_ => throw new InvalidOperationException("boom"));

        act.Should().Throw<InvalidOperationException>().WithMessage("boom");
    }

    [Fact]
    public void Bind_BinderThrows_ExceptionPropagates()
    {
        Result<int> source = 42;

        var act = () => source.Bind<int, string>(_ => throw new InvalidOperationException("boom"));

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Then_ActionThrows_ExceptionPropagates()
    {
        Result<int> source = 42;

        var act = () => source.Then(_ => throw new InvalidOperationException("boom"));

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public async Task BindAsync_BinderThrows_ExceptionPropagates()
    {
        var source = Task.FromResult<Result<int>>(42);

        var act = async () => await source.BindAsync(
            new Func<int, Result<string>>(_ => throw new InvalidOperationException("boom")));

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    // ── Null values inside successful results ────────────────────────────────

    [Fact]
    public void Map_ProducingNullReference_StaysSuccessful()
    {
        Result<string> source = "input";

        var result = source.Map<string, string?>(_ => null);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeNull();
    }

    // ── Chained side effects preserve original value ────────────────────────

    [Fact]
    public void ThenChain_ValueUnchangedThroughout()
    {
        Result<int> source = 42;
        var visited = new List<string>();

        var result = source
            .Then(v => visited.Add($"first:{v}"))
            .Then(v => visited.Add($"second:{v}"))
            .Map(v => v + 1)
            .Then(v => visited.Add($"third:{v}"));

        result.Value.Should().Be(43);
        visited.Should().Equal("first:42", "second:42", "third:43");
    }

    [Fact]
    public void ThenAndThenError_OnlyMatchingBranchRuns()
    {
        Result<int> success = 42;
        Result<int> failure = Error.NotFound("X", "x");
        var thenRan = false;
        var thenErrorRan = false;

        success.Then(_ => thenRan = true).ThenError(_ => thenErrorRan = true);
        thenRan.Should().BeTrue();
        thenErrorRan.Should().BeFalse();

        thenRan = false;
        thenErrorRan = false;

        failure.Then(_ => thenRan = true).ThenError(_ => thenErrorRan = true);
        thenRan.Should().BeFalse();
        thenErrorRan.Should().BeTrue();
    }

    // ── Bind through non-generic Result preserves failure ───────────────────

    [Fact]
    public void Bind_ToNonGeneric_FailurePreservesOriginalError()
    {
        var error = Error.Validation("BAD_INPUT", "invalid");
        Result<int> source = error;

        Result result = source.Bind(_ => Result.Success());

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(error);
    }

    // ── Implicit conversion through chained operators ───────────────────────

    [Fact]
    public void RealisticChain_ReturnsViaImplicitConversion()
    {
        var result = ProcessOrder(42);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("ORDER_42_PROCESSED");
    }

    [Fact]
    public void RealisticChain_ValidationFails_ReturnsViaImplicitConversion()
    {
        var result = ProcessOrder(-1);

        result.IsFailure.Should().BeTrue();
        result.Error.Type.Should().Be(ErrorType.Validation);
    }

    private static Result<string> ProcessOrder(int id)
    {
        if (id <= 0)
            return Error.Validation("ORDER_INVALID_ID", "Order ID must be positive.");

        return Result<int>.Success(id)
            .Map(i => $"order_{i}")
            .Map(s => s.ToUpper())
            .Map(s => $"{s}_PROCESSED");
    }

    // ── ToString stability ───────────────────────────────────────────────────

    [Fact]
    public void ToString_OnSuccess_IncludesValue()
    {
        Result<int> result = 42;

        result.ToString().Should().Contain("42");
    }

    [Fact]
    public void ToString_OnFailure_IncludesError()
    {
        Result<int> result = Error.NotFound("X", "x");

        result.ToString().Should().Contain("X");
    }
}