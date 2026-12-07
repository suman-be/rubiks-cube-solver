using RubiksCube.Domain;
using RubiksCube.Domain.Solver;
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

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void SolvesShortScrambles(int scrambleLength)
    {
        var random = new Random(123 + scrambleLength);
        var moves = Move.AllPossibleMoves();
        var scramble = new Move[scrambleLength];

        for (int i = 0; i < scrambleLength; i++)
            scramble[i] = moves[random.Next(moves.Count)];

        var scrambledCube = CubeState.Solved().Apply(scramble);
        var solution = IDAStar.Solve(scrambledCube);

        Assert.NotNull(solution);
        Assert.True(scrambledCube.Apply(solution).IsSolved());
    }

    public static IEnumerable<object[]> AllFaceQuarterTurns()
    {
        foreach (var face in Enum.GetValues<CubeFace>())
        foreach (var direction in new[] { RotationDirection.Clockwise, RotationDirection.CounterClockWise })
            yield return [face, direction];
    }
}
