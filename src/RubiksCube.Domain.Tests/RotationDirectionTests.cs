using RubiksCube.Domain;
using Xunit;

namespace RubiksCube.Domain.Tests;

public class RotationDirectionTests
{
    [Theory]
    [InlineData(RotationDirection.Clockwise, "")]
    [InlineData(RotationDirection.CounterClockWise, "'")]
    [InlineData(RotationDirection.HalfTurn, "2")]
    public void DirectionNotationCanBeParsed(RotationDirection expected, string notation)
    {
        Assert.True(RotationDirectionExtensions.TryParseNotation(notation, out RotationDirection actual));
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("''")]
    [InlineData("3")]
    [InlineData("x")]
    public void InvalidDirectionNotationCannotBeParsed(string notation)
    {
        Assert.False(RotationDirectionExtensions.TryParseNotation(notation, out _));
    }
}
