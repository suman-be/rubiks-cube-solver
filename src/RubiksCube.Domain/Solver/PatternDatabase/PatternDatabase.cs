namespace RubiksCube.Domain.Solver.PatternDatabase;

public static class PatternDatabase
{
    private const int MaxDatabaseDepth = 20;
    private static readonly Lazy<Dictionary<string, int>> Database = new(BuildDatabase);

    private static readonly PatternVec3[] SelectedCorners =
    [
        new(1, 1, 1),
        new(1, 1, -1),
        new(-1, 1, -1),
        new(1, -1, 1)
    ];

    private static readonly Dictionary<string, int> CornerIdByPiece = BuildCornerIdentityMap();

    public static int GetHeuristic(CubeState state)
    {
        string key = EncodeState(state);
        return Database.Value.TryGetValue(key, out int distance)
            ? distance
            : 0;
    }

    private static Dictionary<string, int> BuildDatabase()
    {
        CubeState solved = CubeState.Solved();
        string solvedKey = EncodeState(solved);
        Dictionary<string, int> distances = new()
        {
            [solvedKey] = 0
        };

        Queue<CubeState> queue = new();
        queue.Enqueue(solved);

        while (queue.Count > 0)
        {
            CubeState current = queue.Dequeue();
            string currentKey = EncodeState(current);
            int depth = distances[currentKey];

            if (depth >= MaxDatabaseDepth)
                continue;

            foreach (Move move in Move.AllPossibleMoves())
            {
                CubeState next = current.Apply(move);
                string nextKey = EncodeState(next);

                if (distances.ContainsKey(nextKey))
                    continue;

                distances[nextKey] = depth + 1;
                queue.Enqueue(next);
            }
        }

        return distances;
    }

    private static string EncodeState(CubeState state)
    {
        int[] values = new int[SelectedCorners.Length];

        for (int i = 0; i < SelectedCorners.Length; i++)
        {
            string pattern = CornerPieceKey(state, SelectedCorners[i]);
            values[i] = CornerIdByPiece[pattern];
        }

        return string.Concat(values.Select(value => (char)('0' + value)));
    }

    private static string CornerPieceKey(CubeState state, PatternVec3 position)
    {
        List<CubeColor> colors = new();

        foreach (CubeFace face in Enum.GetValues<CubeFace>())
        {
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    if (FaceletVector(face, row, col) == position)
                        colors.Add(state.GetSticker(face, row, col));
                }
            }
        }

        return string.Concat(colors
            .OrderBy(color => (int)color)
            .Select(color => (char)('0' + (int)color)));
    }

    private static Dictionary<string, int> BuildCornerIdentityMap()
    {
        Dictionary<string, int> map = new();
        CubeState solved = CubeState.Solved();

        foreach (PatternVec3 corner in AllCornerPositions())
        {
            string pattern = CornerPieceKey(solved, corner);
            if (!map.ContainsKey(pattern))
                map[pattern] = map.Count;
        }

        return map;
    }

    private static IEnumerable<PatternVec3> AllCornerPositions()
    {
        yield return new PatternVec3(1, 1, 1);
        yield return new PatternVec3(1, 1, -1);
        yield return new PatternVec3(-1, 1, -1);
        yield return new PatternVec3(-1, 1, 1);
        yield return new PatternVec3(1, -1, 1);
        yield return new PatternVec3(1, -1, -1);
        yield return new PatternVec3(-1, -1, -1);
        yield return new PatternVec3(-1, -1, 1);
    }

    private static PatternVec3 FaceletVector(CubeFace face, int row, int col)
    {
        PatternBasis basis = face switch
        {
            CubeFace.Up => new PatternBasis(new PatternVec3(0, 1, 0), new PatternVec3(1, 0, 0), new PatternVec3(0, 0, 1)),
            CubeFace.Down => new PatternBasis(new PatternVec3(0, -1, 0), new PatternVec3(1, 0, 0), new PatternVec3(0, 0, -1)),
            CubeFace.Left => new PatternBasis(new PatternVec3(-1, 0, 0), new PatternVec3(0, 0, 1), new PatternVec3(0, -1, 0)),
            CubeFace.Right => new PatternBasis(new PatternVec3(1, 0, 0), new PatternVec3(0, 0, -1), new PatternVec3(0, -1, 0)),
            CubeFace.Front => new PatternBasis(new PatternVec3(0, 0, 1), new PatternVec3(1, 0, 0), new PatternVec3(0, -1, 0)),
            CubeFace.Back => new PatternBasis(new PatternVec3(0, 0, -1), new PatternVec3(-1, 0, 0), new PatternVec3(0, -1, 0)),
            _ => throw new ArgumentOutOfRangeException(nameof(face))
        };

        return basis.Normal + (col - 1) * basis.Right + (row - 1) * basis.Down;
    }
}
