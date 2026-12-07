# Rubik's Cube Solver

A C# library that models a 3×3 Rubik's Cube and solves it with three search algorithms, built to compare their speed and memory use. Made for a Data Structures and Algorithms course.

## Solvers

- **Iterative deepening:** depth-limited depth-first search, one level deeper each round.
- **Bidirectional search:** breadth-first search from both the scrambled and the solved cube.
- **IDA\*:** iterative deepening A* guided by a corner pattern database.

See [the solver notes](src/RubiksCube.Domain/Solver/README.md) for details and [the benchmark report](Report.md) for results.

## Project layout

- `src/RubiksCube.Domain/`: cube state, moves and solvers.
- `src/RubiksCube.Domain.Tests/`: xUnit tests.

## Getting started

Requires the .NET 10 SDK.

```sh
dotnet build Domain.sln
dotnet test Domain.sln
```

## Usage

```csharp
using RubiksCube.Domain;
using RubiksCube.Domain.Solver;

CubeState scrambled = CubeState.Solved().Apply(new[]
{
    new Move(CubeFace.Right),
    new Move(CubeFace.Up, RotationDirection.HalfTurn)
});

IList<Move>? solution = BidirectionalSearch.Solve(scrambled);
```
