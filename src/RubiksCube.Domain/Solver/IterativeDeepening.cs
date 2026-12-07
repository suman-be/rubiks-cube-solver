using RubiksCube.Domain;
using RubiksCube.Domain.Solver.Shared;
using System.Diagnostics;

namespace RubiksCube.Domain.Solver;

public static class IterativeDeepening
{
   public static Result Solve(CubeState initialState, int maximumDepth = int.MaxValue)
   {
      ArgumentNullException.ThrowIfNull(initialState);
      ArgumentOutOfRangeException.ThrowIfNegative(maximumDepth);

      Stopwatch stopwatch = Stopwatch.StartNew();
      int statesExamined = 0;
      for (int depth = 0; depth <= maximumDepth; depth++)
      {
         IDictionary<string, int> visited = new Dictionary<string, int>(); // Key: CanonicalKey of CubeState, Value: Remaining depth allowed for that state
         Node root = new Node(initialState, null, null, 0);
         Node? solution = DFS(root, depth, null, visited, ref statesExamined);
         if (solution != null)
         {
            IList<Move> path = Node.ReconstructPath(solution);
            stopwatch.Stop();
            return new Result(path, statesExamined, depth, stopwatch.Elapsed);
         }
      }

      stopwatch.Stop();
      return new Result(null, statesExamined, maximumDepth, stopwatch.Elapsed);
   }

   private static Node? DFS(Node node, int depth, Move? previousMove, IDictionary<string, int> visited, ref int statesExamined)
   {

      statesExamined++;
      if (node.State.IsSolved()) 
         return node;

      if (depth == 0) 
         return null;

      string key = node.State.CanonicalKey();
      bool visitedWithMoreRemainingDepth = visited.TryGetValue(key, out int previousDepth) && previousDepth >= depth;
      
      if (visitedWithMoreRemainingDepth) 
         return null;

      visited[key] = depth;
   
      foreach (Move move in Move.AllPossibleMoves())
      {
         bool isMoveRedundant = previousMove != null && move.IsRedundant(previousMove.Value);
         if (isMoveRedundant) 
            continue;

         CubeState nextState = node.State.Apply(move);

         Node nextNode = new Node(nextState, node, move, node.Cost + 1);

         Node? result = DFS(nextNode, depth - 1, move, visited, ref statesExamined);

         if (result != null) 
            return result;
      }
      return null;
   }
}
