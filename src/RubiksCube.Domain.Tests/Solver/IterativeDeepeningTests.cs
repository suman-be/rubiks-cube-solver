using RubiksCube.Domain;
using RubiksCube.Domain.Solver;
using Xunit;

namespace RubiksCube.Domain.Tests.Solver;

public class IterativeDeepeningTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(17, 4)]
    [InlineData(42, 6)]
    [InlineData(99, 10)]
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

        var result = IterativeDeepening.Solve(generatedState);

        Assert.NotNull(result.Solution);
        Assert.True(generatedState.Apply(result.Solution).IsSolved());
    }
}
