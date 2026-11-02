using RubiksCube.Domain;

public static class IterativeDeepening
{
   public static IList<Move>? Solve(CubeState initialState)
   {
      for (int depth = 0; ; depth++)
      {
         List<Move>? solution = DFS(initialState, depth, null);

         if (solution != null)
         {
            solution.Reverse();   // moves were collected last-to-first from recusrion
            return solution;
         }
      }
   }

   private static List<Move>? DFS(CubeState state, int depth, Move? previousMove)
   {
      if (state.IsSolved()) return new List<Move>();

      if (depth == 0) return null;

      foreach (Move move in Move.AllPossibleMoves())
      {
         if (previousMove != null && IsRedundant(previousMove.Value, move)) continue;
           
         CubeState nextState = state.Apply(move);
         List<Move>? result = DFS(nextState, depth - 1, move);

         if (result != null)
         {
            result.Add(move);   
            return result;
         }
      }

      return null;
   }
   private static bool IsRedundant(Move previous, Move next)
   {
      if (previous.Face == next.Face) return true;
      if (previous.Face.IsOppositePairInReverseOrder(next.Face)) return true;
      return false;
   }


}