# Solver

Search algorithms that find a sequence of moves to solve a `CubeState`.

## Algorithms

| File | Class | Approach | Returns |
|------|-------|----------|---------|
| `IterativeDeepening.cs` | `IterativeDeepening` | Depth-limited DFS, raising the depth limit one move at a time up to `maximumDepth`. | `Result` (solution, states examined, depth, elapsed time) |
| `BidirectionalSeach.cs` | `BidirectionalSearch` | Breadth-first search from both the scrambled and the solved state, always expanding the smaller frontier until they meet. | Move list, or `null` |
| `IDAStar.cs` | `IDAStar` | Iterative deepening A* with a pattern database heuristic and a cost threshold of at most 20. | Move list, or `null` |

## Subfolders

- `PatternDatabase/`: heuristic for `IDAStar`. On first use, a breadth-first search from the solved state records the distance for every arrangement of the pieces in four selected corner positions. Corner orientation is ignored.
- `Shared/`: types used by the solvers.
  - `Node`: search tree node (state, parent, move, cost). `ReconstructPath` returns the moves from the root to a node.
  - `Result`: solution and search statistics.
