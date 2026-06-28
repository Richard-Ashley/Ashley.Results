using FluentAssertions;
using Xunit;

namespace Ashley.Results.Tests;

public class ResultTests
{
    [Fact]
    public void Success_IsSuccessTrue_IsFailureFalse()
    {
        var result = Result.Success();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
    }

    [Fact]
    public void Failure_IsFailureTrue_IsSuccessFalse()
    {
        var error = Error.NotFound("X", "x");
        var result = Result.Failure(error);

        result.IsFailure.Should().BeTrue();
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(error);
    }

    [Fact]
    public void Failure_NullError_Throws()
    {
        var act = () => Result.Failure(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AccessingErrorOnSuccess_Throws()
    {
        var result = Result.Success();

        var act = () => _ = result.Error;

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ImplicitConversionFromError_ProducesFailure()
    {
        Result result = Error.Validation("BAD_INPUT", "Bad input");

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("BAD_INPUT");
    }

    [Fact]
    public void TwoSuccesses_AreEqual()
    {
        Result.Success().Should().Be(Result.Success());
    }

    [Fact]
    public void TwoFailuresWithSameError_AreEqual()
    {
        var error = Error.NotFound("X", "x");
        Result.Failure(error).Should().Be(Result.Failure(error));
    }

    [Fact]
    public void SuccessAndFailure_NotEqual()
    {
        Result.Success().Should().NotBe(Result.Failure(Error.Failure("X", "x")));
    }
}
