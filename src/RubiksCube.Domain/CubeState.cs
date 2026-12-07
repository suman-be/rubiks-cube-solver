namespace RubiksCube.Domain;

/// <summary>Immutable 54-sticker state. Facelet order is face enum order, then row-major.</summary>
public sealed class CubeState : IEquatable<CubeState>
{
    private readonly CubeColor[] _stickers;
    private static readonly int _nrOfSides = 6;
    private static readonly int _nrOfCellOnOneSide = 9;
    private CubeState(CubeColor[] stickers)
    {
        _stickers = stickers;
    }

    public static CubeState Solved()
    {
        int totalCells = _nrOfSides * _nrOfCellOnOneSide;
        CubeColor[] stickers = new CubeColor[totalCells];
        CubeFace[] faces = Enum.GetValues<CubeFace>(); 
        foreach (CubeFace face in faces)
        {
            int faceIndex = Convert.ToInt16(face);
            int startingIndexInArray = faceIndex * _nrOfCellOnOneSide;
            Array.Fill(stickers, ColorFor(face), startingIndexInArray, _nrOfCellOnOneSide);
        }
            
        return new CubeState(stickers);
    }

   public CubeColor GetSticker(CubeFace face, int row, int column)
    {
        ValidateFace(face);
        ArgumentOutOfRangeException.ThrowIfNegative(row);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row, 3);
        ArgumentOutOfRangeException.ThrowIfNegative(column);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(column, 3);

        int faceIndex = Convert.ToInt16(face);
        int index = faceIndex * _nrOfCellOnOneSide + row * 3 + column;
        return _stickers[index];
    }   

    public IReadOnlyList<CubeColor> GetFace(CubeFace face)
    {
        ValidateFace(face);

        int faceIndex = Convert.ToInt16(face);
        int start = faceIndex * _nrOfCellOnOneSide;
        CubeColor[] stickers = _stickers.Skip(start).Take(9).ToArray();
        return Array.AsReadOnly(stickers);
    }
        

    public CubeState Apply(Move move) {
        return CubeGeometry.Apply(this, move);
    }
    public CubeState Apply(IEnumerable<Move> moves)
    {
        ArgumentNullException.ThrowIfNull(moves);
        CubeState state = this;
        foreach (Move move in moves) {
            state = state.Apply(move);
        }
        return state;
    }
    public string CanonicalKey() => string.Concat(_stickers.Select(c => (char)('0' + (int)c)));
    public bool IsSolved()
    {
        int totalCells = _nrOfCellOnOneSide * _nrOfSides;
        for (int i = 0; i < totalCells; i++)
        {
            CubeFace face = (CubeFace)(i / _nrOfCellOnOneSide);
            if (_stickers[i] != ColorFor(face))
            {
                 return false;
            }
        }
        return true;
    } 
    public bool Equals(CubeState? other) => other is not null && _stickers.AsSpan().SequenceEqual(other._stickers);
    public override bool Equals(object? obj) => obj is CubeState other && Equals(other);
    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var sticker in _stickers) hash.Add(sticker);
        return hash.ToHashCode();
    }

    internal CubeColor[] CopyStickers() => (CubeColor[])_stickers.Clone();
    internal static CubeState FromOwned(CubeColor[] stickers) => new(stickers);
    internal static CubeColor ColorFor(CubeFace face) 
    {
        return face switch
        {
            CubeFace.Up => CubeColor.White, 
            CubeFace.Down => CubeColor.Yellow,
            CubeFace.Left => CubeColor.Orange, 
            CubeFace.Right => CubeColor.Red,
            CubeFace.Front => CubeColor.Green, 
            CubeFace.Back => CubeColor.Blue,
            _ => throw new ArgumentOutOfRangeException(nameof(face))
        };
        
    }

    private static void ValidateFace(CubeFace face)
    {
        if (!Enum.IsDefined(face))
            throw new ArgumentOutOfRangeException(nameof(face), face, "The face value is not valid.");
    }
}
