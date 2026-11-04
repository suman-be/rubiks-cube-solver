
using RubiksCube.Domain;

public readonly record struct StateInfo(string? ParentKey, Move? Move);
public readonly record struct PendingState(string Key, CubeState State, Move? PreviousMove, int Depth);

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

        IDictionary<string, int> forwardBestDepth = new Dictionary<string, int>
        {
            [startKey] = 0
        };
        
        IDictionary<string, int> backwardBestDepth = new Dictionary<string, int>
        {
            [goalKey] = 0
        };

        Queue<PendingState> forwardPendingStates = new Queue<PendingState>();
        forwardPendingStates.Enqueue(new PendingState(startKey, initialState, null, 0));

        Queue<PendingState> backwardPendingStates = new Queue<PendingState>();
        backwardPendingStates.Enqueue(new PendingState(goalKey, solvedState, null, 0));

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
            
            IDictionary<string, int> currentBestDepth = 
                                                        expandForward
                                                        ? forwardBestDepth
                                                        : backwardBestDepth;
            
            Queue<PendingState> nextPendingStates = new Queue<PendingState>();
            int currentLayerSize = currentPendingStates.Count;

            for (int i = 0; i < currentLayerSize; i++)
            {
                PendingState pendingState = currentPendingStates.Dequeue();

                foreach (Move move in Move.AllPossibleMoves())
                {
                    if (pendingState.PreviousMove.HasValue && IsRedundant(pendingState.PreviousMove.Value, move))
                        continue;
                    
                    CubeState nextState = pendingState.State.Apply(move);
                    string nextKey = nextState.CanonicalKey();
                    int nextDepth = pendingState.Depth + 1;
                    
                    if (currentBestDepth.TryGetValue(nextKey, out int existingDepth) && existingDepth <= nextDepth)
                        continue;
                    
                    currentBestDepth[nextKey] = nextDepth;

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

                    nextPendingStates.Enqueue(new PendingState(nextKey, nextState, move, nextDepth));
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
        List<Move> forwardPath = new List<Move>();
        string currentKey = meetingKey;

        while (forwardVisited[currentKey].ParentKey != null)
        {
            StateInfo info = forwardVisited[currentKey];
            forwardPath.Add(info.Move!.Value);
            currentKey = info.ParentKey!;
        }

        forwardPath.Reverse();

        List<Move> backwardPath = new List<Move>();
        currentKey = meetingKey;

        while (backwardVisited[currentKey].ParentKey != null)
        {
            StateInfo info = backwardVisited[currentKey];
            backwardPath.Add(info.Move!.Value);
            currentKey = info.ParentKey!;
        }

        List<Move> solution = new List<Move>();
        solution.AddRange(forwardPath);
        solution.AddRange(backwardPath);

        return solution;
    }
    
    private static bool IsRedundant(Move previous, Move next)
    {
        if (previous.Face == next.Face)
        {
            return true;
        }

        if (previous.Face.IsOppositePairInReverseOrder(next.Face))
        {
            return true;
        }
        
        return false;
    }

    private static IDictionary<string, StateInfo> InitializeVisited(string startKey)
    {
        return new Dictionary<string, StateInfo>
        {
            [startKey] = new StateInfo(null, null)
        };
    }
}
