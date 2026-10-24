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
}
