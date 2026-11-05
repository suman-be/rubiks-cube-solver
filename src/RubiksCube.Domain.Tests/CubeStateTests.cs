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

    [Fact]
    public void FrontClockwiseTurnMovesAdjacentRowsInExpectedDirection()
    {
        // Independent facelet expectation for the conventional U/D/L/R/F/B orientation:
        // U's bottom row moves to R's left column; D's top row moves to L's right column.
        var cube = CubeState.Solved().Apply(new Move(CubeFace.Front, RotationDirection.Clockwise));

        Assert.Equal(new[] { CubeColor.White, CubeColor.White, CubeColor.White },
            new[] { cube.GetSticker(CubeFace.Right, 0, 0), cube.GetSticker(CubeFace.Right, 1, 0), cube.GetSticker(CubeFace.Right, 2, 0) });
        Assert.Equal(new[] { CubeColor.Yellow, CubeColor.Yellow, CubeColor.Yellow },
            new[] { cube.GetSticker(CubeFace.Left, 0, 2), cube.GetSticker(CubeFace.Left, 1, 2), cube.GetSticker(CubeFace.Left, 2, 2) });
        Assert.Equal(new[] { CubeColor.Orange, CubeColor.Orange, CubeColor.Orange },
            new[] { cube.GetSticker(CubeFace.Up, 2, 0), cube.GetSticker(CubeFace.Up, 2, 1), cube.GetSticker(CubeFace.Up, 2, 2) });
        Assert.Equal(new[] { CubeColor.Red, CubeColor.Red, CubeColor.Red },
            new[] { cube.GetSticker(CubeFace.Down, 0, 0), cube.GetSticker(CubeFace.Down, 0, 1), cube.GetSticker(CubeFace.Down, 0, 2) });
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
