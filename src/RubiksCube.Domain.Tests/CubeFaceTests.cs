using RubiksCube.Domain;
using Xunit;

namespace RubiksCube.Domain.Tests;

public class CubeFaceTests
{
    [Theory]
    [InlineData(CubeFace.Up, "U")]
    [InlineData(CubeFace.Down, "D")]
    [InlineData(CubeFace.Left, "L")]
    [InlineData(CubeFace.Right, "R")]
    [InlineData(CubeFace.Front, "F")]
    [InlineData(CubeFace.Back, "B")]
    public void FaceHasExpectedNotation(CubeFace face, string notation)
    {
        Assert.Equal(notation, face.ToNotation());
    }

    [Theory]
    [InlineData(CubeFace.Up, "U")]
    [InlineData(CubeFace.Down, "D")]
    [InlineData(CubeFace.Left, "L")]
    [InlineData(CubeFace.Right, "R")]
    [InlineData(CubeFace.Front, "F")]
    [InlineData(CubeFace.Back, "B")]
    [InlineData(CubeFace.Up, "u")]
    public void FaceNotationCanBeParsed(CubeFace expected, string notation)
    {
        Assert.True(CubeFaceExtensions.TryParseNotation(notation, out CubeFace actual));
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("")]
    [InlineData("X")]
    [InlineData("UU")]
    public void InvalidFaceNotationCannotBeParsed(string notation)
    {
        Assert.False(CubeFaceExtensions.TryParseNotation(notation, out _));
    }

    [Theory]
    [InlineData(CubeFace.Down, CubeFace.Up)]
    [InlineData(CubeFace.Right, CubeFace.Left)]
    [InlineData(CubeFace.Back, CubeFace.Front)]
    public void OppositePairInReverseOrderIsRecognized(CubeFace face, CubeFace other)
    {
        Assert.True(face.IsOppositePairInReverseOrder(other));
    }

    [Theory]
    [InlineData(CubeFace.Up, CubeFace.Down)]
    [InlineData(CubeFace.Left, CubeFace.Right)]
    [InlineData(CubeFace.Front, CubeFace.Back)]
    [InlineData(CubeFace.Up, CubeFace.Left)]
    public void OtherFaceOrdersAreNotRecognizedAsReversedOppositePairs(CubeFace face, CubeFace other)
    {
        Assert.False(face.IsOppositePairInReverseOrder(other));
    }
}
