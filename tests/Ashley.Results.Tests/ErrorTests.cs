using FluentAssertions;
using Xunit;

namespace Ashley.Results.Tests;

public class ErrorTests
{
    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var error = new Error("CODE", "Message", ErrorType.Validation);

        error.Code.Should().Be("CODE");
        error.Message.Should().Be("Message");
        error.Type.Should().Be(ErrorType.Validation);
    }

    [Fact]
    public void Constructor_DefaultsToFailureType()
    {
        var error = new Error("CODE", "Message");

        error.Type.Should().Be(ErrorType.Failure);
    }

    [Fact]
    public void Constructor_NullCode_Throws()
    {
        var act = () => new Error(null!, "Message");

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Constructor_NullMessage_Throws()
    {
        var act = () => new Error("CODE", null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Theory]
    [InlineData(ErrorType.Validation)]
    [InlineData(ErrorType.NotFound)]
    [InlineData(ErrorType.Conflict)]
    [InlineData(ErrorType.Unauthorized)]
    [InlineData(ErrorType.Forbidden)]
    [InlineData(ErrorType.Unavailable)]
    [InlineData(ErrorType.Failure)]
    public void FactoryMethods_SetCorrectType(ErrorType type)
    {
        var error = type switch
        {
            ErrorType.Validation   => Error.Validation("C", "M"),
            ErrorType.NotFound     => Error.NotFound("C", "M"),
            ErrorType.Conflict     => Error.Conflict("C", "M"),
            ErrorType.Unauthorized => Error.Unauthorized("C", "M"),
            ErrorType.Forbidden    => Error.Forbidden("C", "M"),
            ErrorType.Unavailable  => Error.Unavailable("C", "M"),
            _                      => Error.Failure("C", "M"),
        };

        error.Type.Should().Be(type);
        error.Code.Should().Be("C");
        error.Message.Should().Be("M");
    }

    [Fact]
    public void Equality_TwoErrorsWithSameFields_AreEqual()
    {
        var a = Error.NotFound("MEMBER_NOT_FOUND", "Member not found.");
        var b = Error.NotFound("MEMBER_NOT_FOUND", "Member not found.");

        a.Should().Be(b);
        (a == b).Should().BeTrue();
    }

    [Fact]
    public void Equality_DifferentCodes_NotEqual()
    {
        var a = Error.NotFound("A", "Message");
        var b = Error.NotFound("B", "Message");

        a.Should().NotBe(b);
    }

    [Fact]
    public void ToString_ContainsAllParts()
    {
        var error = Error.Conflict("SLOT_TAKEN", "Slot is already booked.");

        var text = error.ToString();

        text.Should().Contain("Conflict");
        text.Should().Contain("SLOT_TAKEN");
        text.Should().Contain("Slot is already booked.");
    }
}
