
using RubiksCube.Domain;

public readonly record struct StateInfo(string? ParentKey, Move? Move);
public readonly record struct PendingState(string Key, CubeState State);

public static class BidirectionalSearch
{
    public static IList<Move>? Solve(CubeState initialState)
    {
        CubeState solvedState = CubeState.Solved();

        string startKey = initialState.CanonicalKey();
        string goalKey = solvedState.CanonicalKey();

        if (startKey.Equals(goalKey)) return new List<Move>();

        IDictionary<string, StateInfo> forwardVisited = InitializeVisited(startKey);
        IDictionary<string, StateInfo> backwardVisited = InitializeVisited(goalKey);

        Queue<PendingState> forwardPendingStates = new Queue<PendingState>();
        forwardPendingStates.Enqueue(new PendingState(startKey, initialState));

        Queue<PendingState> backwardPendingStates = new Queue<PendingState>();
        backwardPendingStates.Enqueue(new PendingState(goalKey, solvedState));

        while (forwardPendingStates.Count > 0 && backwardPendingStates.Count > 0)
        {
            bool expandForward = forwardPendingStates.Count <= backwardPendingStates.Count;

            Queue<PendingState> currentPendingStates = 
                                                        expandForward 
                                                        ? forwardPendingStates 
                                                        : backwardPendingStates;
            IDictionary<string, StateInfo> currentVisited = 
                                                        expandForward
                                                        ? forwardVisited
                                                        : backwardVisited;
            IDictionary<string, StateInfo> oppositeVisited = 
                                                        expandForward
                                                        ? backwardVisited
                                                        : forwardVisited;

            Queue<PendingState> nextPendingStates = new Queue<PendingState>();
            int currentLayerSize = currentPendingStates.Count;

            for (int i = 0; i < currentLayerSize; i++)
            {
                PendingState pendingState = currentPendingStates.Dequeue();

                foreach (Move move in Move.AllPossibleMoves())
                {
                    CubeState nextState = pendingState.State.Apply(move);
                    string nextKey = nextState.CanonicalKey();

                    if (!currentVisited.TryAdd(
                            nextKey,
                            new StateInfo(pendingState.Key, expandForward ? move : move.Inverse())))
                        continue;

                    // The two searches have met!
                    if (oppositeVisited.ContainsKey(nextKey))
                    {
                        return BuildSolution(
                            nextKey,
                            forwardVisited,
                            backwardVisited
                        );
                    }

                    nextPendingStates.Enqueue(new PendingState(nextKey, nextState));
                }
            }

            if (expandForward)
                forwardPendingStates = nextPendingStates;
            else
                backwardPendingStates = nextPendingStates;
        }

        return null;
    }

    private static IList<Move> BuildSolution(
        string meetingKey,
        IDictionary<string, StateInfo> forwardVisited,
        IDictionary<string, StateInfo> backwardVisited)
    {
       throw new NotImplementedException("Bidirectional search solution reconstruction is not implemented yet.");
    }

    private static IDictionary<string, StateInfo> InitializeVisited(string startKey)
    {
        return new Dictionary<string, StateInfo>
        {
            [startKey] = new StateInfo(null, null)
        };
    }
}
