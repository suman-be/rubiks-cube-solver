using RubiksCube.Domain;

namespace RubiksCube.Domain.Solver.Shared;

public record Node(CubeState State, Node? Parent, Move? Move, int Cost)
{
    public static IList<Move> ReconstructPath(Node node)
    {
        List<Move> path = new List<Move>();

        Node? currentNode = node;
        while (currentNode.Parent != null && currentNode.Move.HasValue)
        {
            path.Add(currentNode.Move.Value);
            currentNode = currentNode.Parent;
        }

        path.Reverse();
        return path;
    }
}