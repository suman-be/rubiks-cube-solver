namespace RubiksCube.Domain.Solver.Shared;

public sealed record Result(IList<Move>? Solution, int StatesExamined, int MaximumDepthReached, TimeSpan Elapsed);
