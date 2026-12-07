using RubiksCube.Domain;
using RubiksCube.Domain.Solver.PatternDatabase;
using RubiksCube.Domain.Solver.Shared;

namespace RubiksCube.Domain.Solver;

public static class IDAStar
{
    private const int MaxDepth = 20;

    public static IList<Move>? Solve(CubeState initialState)
    {
        Node root = new(initialState, null, null, 0);
        int threshold = Heuristic(initialState);

        while (threshold <= MaxDepth)
        {
            IDictionary<string, int> visited = new Dictionary<string, int>(); // Key: CanonicalKey of CubeState, Value: Cost to reach that state

            (Node? solution, int nextThreshold) = Search(root, threshold, null, visited);

            if (solution != null)
                return Node.ReconstructPath(solution);

            if (nextThreshold == int.MaxValue) // No solution found within the maximum depth
                return null; 

            threshold = nextThreshold;
        }

        return null;
    }

    private static (Node? Solution, int NextThreshold) Search(Node node, int threshold, Move? previousMove, IDictionary<string, int> visited)
    {
        int estimatedCost = node.Cost + Heuristic(node.State);

        if (estimatedCost > threshold)
            return (null, estimatedCost);

        if (node.State.IsSolved())
            return (node, int.MaxValue);

        string key = node.State.CanonicalKey();

        bool alreadyReachedCheaper = visited.TryGetValue(key, out int previousCost) && previousCost <= node.Cost;
        if (alreadyReachedCheaper)
            return (null, int.MaxValue);

        visited[key] = node.Cost;
        
        int minimumExceeded = int.MaxValue;

        foreach (Move move in Move.AllPossibleMoves())
        {
            bool isMoveRedundant = previousMove != null && move.IsRedundant(previousMove.Value);
            if (isMoveRedundant)
                    continue;

            Node child = new(node.State.Apply(move), node, move, node.Cost + 1);
            (Node? solution, int exceeded) = Search(child, threshold, move, visited);

            if (solution != null)
                return (solution, int.MaxValue);

            minimumExceeded = Math.Min(minimumExceeded, exceeded);
        }

        return (null, minimumExceeded);
    }

    private static int Heuristic(CubeState state)
    {
        return PatternDatabase.GetHeuristic(state);
    }
}
