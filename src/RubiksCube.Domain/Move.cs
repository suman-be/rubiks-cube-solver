namespace RubiksCube.Domain;

public struct Move 
{
    public  CubeFace Face { get; init; }
    public  RotationDirection Direction { get; init; }

    public Move(CubeFace Face, RotationDirection Direction)
    {   
        this.Face = Face;
        this.Direction = Direction;
    }

    public Move(CubeFace Face)
        : this(Face, RotationDirection.Clockwise)
    {
    }

    public Move Inverse()
    {
        return Direction switch
        {
            RotationDirection.Clockwise => this with { Direction = RotationDirection.CounterClockWise },
            RotationDirection.CounterClockWise => this with { Direction = RotationDirection.Clockwise },
            RotationDirection.HalfTurn => this,
            _ => throw new ArgumentOutOfRangeException(nameof(Direction)),
        };
    }

    public static IList<Move> AllPossibleMoves()
    {
        IList<Move> moves = new List<Move>();

        IList<CubeFace> faces = Enum.GetValues<CubeFace>();
        foreach(CubeFace face in faces)
        {
            moves.Add(new Move(face, RotationDirection.Clockwise));
            moves.Add(new Move(face, RotationDirection.CounterClockWise));
            moves.Add(new Move(face, RotationDirection.HalfTurn));
        }

        return moves;
    }

    public bool IsRedundant(Move previous)
    {
        if (this.Face == previous.Face) return true;
        if (this.Face.IsOppositePairInReverseOrder(previous.Face)) return true;

        return false;
    }
}
