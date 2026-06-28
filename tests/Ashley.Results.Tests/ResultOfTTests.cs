using FluentAssertions;
using Xunit;

namespace Ashley.Results.Tests;

public class ResultOfTTests
{
    [Fact]
    public void Success_StoresValue()
    {
        var result = Result<int>.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
    }

    [Fact]
    public void Success_NullableReference_Allowed()
    {
        var result = Result<string?>.Success(null);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeNull();
    }

    [Fact]
    public void Failure_StoresError()
    {
        var error = Error.NotFound("X", "x");
        var result = Result<int>.Failure(error);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(error);
    }

    [Fact]
    public void Failure_NullError_Throws()
    {
        var act = () => Result<int>.Failure(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AccessingValueOnFailure_Throws()
    {
        var result = Result<int>.Failure(Error.Failure("X", "x"));

        var act = () => _ = result.Value;

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void AccessingErrorOnSuccess_Throws()
    {
        var result = Result<int>.Success(42);

        var act = () => _ = result.Error;

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ImplicitConversionFromValue_ProducesSuccess()
    {
        Result<int> result = 42;

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
    }

    [Fact]
    public void ImplicitConversionFromError_ProducesFailure()
    {
        Result<int> result = Error.NotFound("MEMBER_NOT_FOUND", "x");

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("MEMBER_NOT_FOUND");
    }

    [Fact]
    public void ImplicitConversionToNonGeneric_PreservesState()
    {
        Result<int> typed = 42;
        Result untyped = typed;

        untyped.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void ImplicitConversionToNonGeneric_PreservesFailure()
    {
        var error = Error.Conflict("X", "x");
        Result<int> typed = error;
        Result untyped = typed;

        untyped.IsFailure.Should().BeTrue();
        untyped.Error.Should().Be(error);
    }

    [Fact]
    public void TwoSuccessesWithSameValue_AreEqual()
    {
        Result<int>.Success(42).Should().Be(Result<int>.Success(42));
    }

    [Fact]
    public void TwoSuccessesWithDifferentValues_NotEqual()
    {
        Result<int>.Success(42).Should().NotBe(Result<int>.Success(43));
    }

    [Fact]
    public void TwoFailuresWithSameError_AreEqual()
    {
        var error = Error.NotFound("X", "x");
        Result<int>.Failure(error).Should().Be(Result<int>.Failure(error));
    }

    [Fact]
    public void SuccessAndFailure_NotEqual()
    {
        Result<int> success = 42;
        Result<int> failure = Error.Failure("X", "x");

        success.Should().NotBe(failure);
    }
}
