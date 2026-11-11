
using RubiksCube.Domain;
using RubiksCube.Domain.Solver.Shared;

namespace RubiksCube.Domain.Solver;

public static class BidirectionalSearch
{
    public static IList<Move>? Solve(CubeState initialState)
    {
        CubeState solvedState = CubeState.Solved();

        string startKey = initialState.CanonicalKey();
        string goalKey = solvedState.CanonicalKey();

        if (startKey.Equals(goalKey)) return new List<Move>();

        IDictionary<string, Node> forwardVisited = new Dictionary<string, Node>();
        IDictionary<string, Node> backwardVisited = new Dictionary<string, Node>();

        IDictionary<string, int> forwardBestDepth = new Dictionary<string, int> // Key: CanonicalKey of CubeState, Value: Depth from the start state
        {
            [startKey] = 0
        };

        IDictionary<string, int> backwardBestDepth = new Dictionary<string, int> // Key: CanonicalKey of CubeState, Value: Depth from the goal state

        {
            [goalKey] = 0
        };

        Node startNode = new(initialState, null, null, 0);
        Node goalNode = new(solvedState, null, null, 0);

        forwardVisited[startKey] = startNode;
        backwardVisited[goalKey] = goalNode;

        Queue<Node> forwardPendingNodes = new Queue<Node>();
        forwardPendingNodes.Enqueue(startNode);

        Queue<Node> backwardPendingNodes = new Queue<Node>();
        backwardPendingNodes.Enqueue(goalNode);

        while (forwardPendingNodes.Count > 0 && backwardPendingNodes.Count > 0)
        {
            bool expandForward = forwardPendingNodes.Count <= backwardPendingNodes.Count;

            Queue<Node> currentPendingNodes = expandForward
                ? forwardPendingNodes
                : backwardPendingNodes;

            IDictionary<string, Node> currentVisited = expandForward
                ? forwardVisited
                : backwardVisited;

            IDictionary<string, Node> oppositeVisited = expandForward
                ? backwardVisited
                : forwardVisited;

            IDictionary<string, int> currentBestDepth = expandForward
                ? forwardBestDepth
                : backwardBestDepth;

            Queue<Node> nextPendingNodes = new Queue<Node>();

            int currentLayerSize = currentPendingNodes.Count;

            for (int i = 0; i < currentLayerSize; i++)
            {
                Node currentNode = currentPendingNodes.Dequeue();

                foreach (Move move in Move.AllPossibleMoves())
                {
                    if (currentNode.Move.HasValue && move.IsRedundant(currentNode.Move.Value))
                        continue;

                    CubeState nextState = currentNode.State.Apply(move);
                    string nextStateKey = nextState.CanonicalKey();

                    int nextDepth = currentNode.Cost + 1;

                    bool visitedWithMoreRemainingDepth = currentBestDepth.TryGetValue(nextStateKey, out int existingDepth) && existingDepth <= nextDepth;
                    if (visitedWithMoreRemainingDepth)
                        continue;

                    currentBestDepth[nextStateKey] = nextDepth;

                    Move storedMove = expandForward ? move : move.Inverse();

                    Node nextNode = new(nextState,currentNode,storedMove,nextDepth);

                    currentVisited[nextStateKey] = nextNode;

                    if (oppositeVisited.TryGetValue(nextStateKey, out Node? meetingNode))
                    {
                        return ReconstructSolution(nextNode, meetingNode, expandForward);
                    }

                    nextPendingNodes.Enqueue(nextNode);
                }
            }

            if (expandForward)
                forwardPendingNodes = nextPendingNodes;
            else
                backwardPendingNodes = nextPendingNodes;
        }

        return null;
    }

    private static IList<Move> ReconstructSolution(
        Node nextNode,
        Node meetingNode,
        bool expandForward)
    {
        IList<Move> forwardPath = Node.ReconstructPath(
            expandForward ? nextNode : meetingNode
        );

        IList<Move> backwardPath = ReconstructBackwardPath(
            expandForward ? meetingNode : nextNode
        );

        List<Move> solution = new(forwardPath);
        solution.AddRange(backwardPath);

        return solution;
    }

    private static IList<Move> ReconstructBackwardPath(Node node)
    {
        List<Move> path = new List<Move>();

        Node? currentNode = node;
        while (currentNode.Parent != null && currentNode.Move.HasValue)
        {
            path.Add(currentNode.Move.Value);
            currentNode = currentNode.Parent;
        }

        return path;
    }
}
