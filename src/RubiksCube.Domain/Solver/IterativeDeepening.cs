using RubiksCube.Domain;
using RubiksCube.Domain.Solver.Shared;

public static class IterativeDeepening
{
   public static IList<Move>? Solve(CubeState initialState)
   {
      for (int depth = 0; ; depth++)
      {
         IDictionary<string, int> visited = new Dictionary<string, int>(); // Key: CanonicalKey of CubeState, Value: Remaining depth allowed for that state

         Node initialNode = new Node(initialState, null, null, 0);

         Node? solution = DFS(initialNode, depth, null, visited);

         if (solution != null)
            return Node.ReconstructPath(solution);
      }
   }

   private static Node? DFS(Node node, int depth, Move? previousMove, IDictionary<string, int> visited)
   {
      if (node.State.IsSolved()) 
         return node;

      if (depth == 0) 
         return null;

      string key = node.State.CanonicalKey();
      bool visitedWithMoreRemainingDepth = visited.TryGetValue(key, out int previousDepth) && previousDepth <= depth;
      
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

         Node? result = DFS(nextNode, depth - 1, move, visited);

         if (result != null) 
            return result;
      }
      return null;
   }
}
