using RubiksCube.Domain;
using Xunit;

namespace RubiksCube.Domain.Tests.Solver;

public class IDAStarTests
{
    [Theory]
    [MemberData(nameof(AllFaceQuarterTurns))]
    public void SolvesSingleQuarterTurn(CubeFace face, RotationDirection direction)
    {
        var cube = CubeState.Solved().Apply(new Move(face, direction));
        var solution = IDAStar.Solve(cube);

        Assert.NotNull(solution);
        Assert.True(cube.Apply(solution).IsSolved());
    }

    [Fact]
    public void SolvesMultiMoveScramble()
    {
        Move[] scramble =
        [
            new Move(CubeFace.Front, RotationDirection.Clockwise),
            new Move(CubeFace.Up, RotationDirection.CounterClockWise),
            new Move(CubeFace.Right, RotationDirection.Clockwise)
        ];
        var scrambledCube = CubeState.Solved().Apply(scramble);

        var solution = IDAStar.Solve(scrambledCube);

        Assert.NotNull(solution);
        Assert.Equal(scramble.Length, solution.Count);
        Assert.True(scrambledCube.Apply(solution).IsSolved());
    }

    public static IEnumerable<object[]> AllFaceQuarterTurns()
    {
        foreach (var face in Enum.GetValues<CubeFace>())
        foreach (var direction in new[] { RotationDirection.Clockwise, RotationDirection.CounterClockWise })
            yield return [face, direction];
    }
}
