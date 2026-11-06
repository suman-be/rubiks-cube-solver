using RubiksCube.Domain;
using RubiksCube.Domain.Solver;
using Xunit;

namespace RubiksCube.Domain.Tests.Solver;

public class BidirectionalSearchTests
{
    [Theory]
    [InlineData(0, 2)]
    [InlineData(17, 4)]
    [InlineData(99, 6)]
    public void SolvesStatesProducedByRandomTurns(int seed, int turnCount)
    {
        var random = new Random(seed);
        var moves = Move.AllPossibleMoves();
        var generatedState = CubeState.Solved();

        for (var i = 0; i < turnCount; i++)
        {
            int randomIndex = random.Next(moves.Count);
            generatedState = generatedState.Apply(moves[randomIndex]);
        }

        var solution = BidirectionalSearch.Solve(generatedState);

        Assert.NotNull(solution);
        Assert.True(generatedState.Apply(solution).IsSolved());
    }

    [Fact]
    public void SolvesSolvedCube()
    {
        var solved = CubeState.Solved();
        var solution = BidirectionalSearch.Solve(solved);

        Assert.NotNull(solution);
        Assert.Empty(solution);
    }

    [Theory]
    [MemberData(nameof(AllFaceQuarterTurns))]
    public void SolvesSingleQuarterTurn(CubeFace face, RotationDirection direction)
    {
        var cube = CubeState.Solved().Apply(new Move(face, direction));
        var solution = BidirectionalSearch.Solve(cube);

        Assert.NotNull(solution);
        Assert.True(cube.Apply(solution).IsSolved());
    }

    public static IEnumerable<object[]> AllFaceQuarterTurns()
    {
        foreach (var face in Enum.GetValues<CubeFace>())
        foreach (var direction in new[] { RotationDirection.Clockwise, RotationDirection.CounterClockWise })
            yield return [face, direction];
    }
}
