using RubiksCube.Domain;
using Xunit;

namespace RubiksCube.Domain.Tests;

public class CubeStateTests
{
    [Fact]
    public void SolvedCubeHasNineStickersOfExpectedColorOnEachFace()
    {
        var cube = CubeState.Solved();

        Assert.True(cube.IsSolved());
        Assert.Equal(54, cube.CanonicalKey().Length);

        foreach (var face in Enum.GetValues<CubeFace>())
        {
            var stickers = cube.GetFace(face);

            Assert.Equal(9, stickers.Count);
            Assert.All(stickers, sticker => Assert.Equal(ExpectedColor(face), sticker));
        }
    }

    [Theory]
    [MemberData(nameof(AllFaceDirections))]
    public void FourQuarterTurnsRestoreCube(CubeFace face, RotationDirection direction)
    {
        var cube = CubeState.Solved();
        var move = new Move(face, direction);

        for (var i = 0; i < 4; i++)
            cube = cube.Apply(move);

        Assert.Equal(CubeState.Solved(), cube);
    }

    [Theory]
    [MemberData(nameof(AllFaceQuarterTurns))]
    public void MoveAndItsInverseRestoreCube(CubeFace face, RotationDirection direction)
    {
        var cube = CubeState.Solved();
        var move = new Move(face, direction);

        Assert.Equal(cube, cube.Apply(move).Apply(move.Inverse()));
    }

    [Theory]
    [MemberData(nameof(AllFaceQuarterTurns))]
    public void MoveAndItsInverseRestoreScrambledCube(CubeFace face, RotationDirection direction)
    {
        var scrambledCube = CubeState.Solved().Apply(new[]
        {
            new Move(CubeFace.Front, RotationDirection.Clockwise),
            new Move(CubeFace.Up, RotationDirection.CounterClockWise),
            new Move(CubeFace.Right, RotationDirection.HalfTurn)
        });
        var move = new Move(face, direction);

        Assert.Equal(scrambledCube, scrambledCube.Apply(move).Apply(move.Inverse()));
    }

    [Theory]
    [MemberData(nameof(AllFaceQuarterTurns))]
    public void FourQuarterTurnsRestoreScrambledCube(CubeFace face, RotationDirection direction)
    {
        var scrambledCube = CubeState.Solved().Apply(new[]
        {
            new Move(CubeFace.Left, RotationDirection.Clockwise),
            new Move(CubeFace.Back, RotationDirection.CounterClockWise)
        });
        var move = new Move(face, direction);
        var result = scrambledCube;

        for (var i = 0; i < 4; i++)
            result = result.Apply(move);

        Assert.Equal(scrambledCube, result);
    }

    [Theory]
    [MemberData(nameof(AllFaceDirections))]
    public void MovePreservesStickerColorCounts(CubeFace face, RotationDirection direction)
    {
        var cube = CubeState.Solved().Apply(new Move(face, direction));
        var colors = Enum.GetValues<CubeFace>()
            .SelectMany(cube.GetFace)
            .GroupBy(color => color)
            .ToDictionary(group => group.Key, group => group.Count());

        Assert.Equal(6, colors.Count);
        Assert.All(colors.Values, count => Assert.Equal(9, count));
    }

    [Theory]
    [MemberData(nameof(AllFaceDirections))]
    public void ApplyingMoveDoesNotChangeOriginalCube(CubeFace face, RotationDirection direction)
    {
        var original = CubeState.Solved();
        var originalKey = original.CanonicalKey();

        original.Apply(new Move(face, direction));

        Assert.Equal(originalKey, original.CanonicalKey());
        Assert.True(original.IsSolved());
    }

    [Theory]
    [MemberData(nameof(AllFaces))]
    public void ApplyingHalfTurnTwiceRestoresCube(CubeFace face)
    {
        var cube = CubeState.Solved().Apply(new[]
        {
            new Move(CubeFace.Front, RotationDirection.Clockwise),
            new Move(CubeFace.Down, RotationDirection.CounterClockWise)
        });
        var halfTurn = new Move(face, RotationDirection.HalfTurn);

        Assert.Equal(cube, cube.Apply(halfTurn).Apply(halfTurn));
    }

    [Fact]
    public void ApplyingMoveSequenceMatchesApplyingMovesOneAtATime()
    {
        var moves = new[]
        {
            new Move(CubeFace.Up, RotationDirection.Clockwise),
            new Move(CubeFace.Right, RotationDirection.HalfTurn),
            new Move(CubeFace.Back, RotationDirection.CounterClockWise)
        };

        var oneAtATime = CubeState.Solved();
        foreach (var move in moves)
            oneAtATime = oneAtATime.Apply(move);

        Assert.Equal(oneAtATime, CubeState.Solved().Apply(moves));
    }

    [Theory]
    [MemberData(nameof(ClockwiseTurnExpectedKeys))]
    public void ClockwiseTurnMatchesExpectedFaceletLayout(CubeFace face, string expectedKey)
    {
        // Fixed reference layouts use the project's face order and color enum values.
        // They check the turned face and the orientation of every adjacent strip.
        var cube = CubeState.Solved().Apply(new Move(face, RotationDirection.Clockwise));

        Assert.Equal(expectedKey, cube.CanonicalKey());
    }

    public static IEnumerable<object[]> ClockwiseTurnExpectedKeys()
    {
        yield return [CubeFace.Up, "000000000111111111555333333444222222222555555333444444"];
        yield return [CubeFace.Down, "000000000111111111333333444222222555555555333444444222"];
        yield return [CubeFace.Left, "400400400511511511333333333222222222055055055441441441"];
        yield return [CubeFace.Right, "005005005114114114333333333222222222551551551044044044"];
        yield return [CubeFace.Front, "000000333222111111331331331022022022555555555444444444"];
        yield return [CubeFace.Back, "222000000111111333033033033221221221555555555444444444"];
    }

    [Fact]
    public void EqualCubeStatesHaveSameCanonicalKeyAndHashCode()
    {
        var first = CubeState.Solved();
        var second = CubeState.Solved();

        Assert.Equal(first, second);
        Assert.Equal(first.CanonicalKey(), second.CanonicalKey());
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    public static IEnumerable<object[]> AllFaceDirections()
    {
        foreach (var face in Enum.GetValues<CubeFace>())
        foreach (var direction in Enum.GetValues<RotationDirection>())
            yield return [face, direction];
    }

    public static IEnumerable<object[]> AllFaces() =>
        Enum.GetValues<CubeFace>().Select(face => new object[] { face });

    public static IEnumerable<object[]> AllFaceQuarterTurns()
    {
        foreach (var face in Enum.GetValues<CubeFace>())
        foreach (var direction in new[] { RotationDirection.Clockwise, RotationDirection.CounterClockWise })
            yield return [face, direction];
    }

    private static CubeColor ExpectedColor(CubeFace face) => face switch
    {
        CubeFace.Up => CubeColor.White,
        CubeFace.Down => CubeColor.Yellow,
        CubeFace.Left => CubeColor.Orange,
        CubeFace.Right => CubeColor.Red,
        CubeFace.Front => CubeColor.Green,
        CubeFace.Back => CubeColor.Blue,
        _ => throw new ArgumentOutOfRangeException(nameof(face))
    };
}
