namespace RubiksCube.Domain;

public class Move
{
    public readonly CubeFace Face { get; init; }
    public readonly RotationDirection Direction { get; init; }

    public Move(CubeFace Face, RotationDirection Direction)
    {   
        this.Face = Face;
        this.Direction = Direction;
    }

    public Move(CubeFace Face)
        : this(face, RotationDirection.Clockwise)
    {
    }

    public Move Inverse()
    {
        return Direction switch
        {
             TurnDirection.Clockwise => this with { Direction = TurnDirection.CounterClockwise },
            TurnDirection.CounterClockwise => this with { Direction = TurnDirection.Clockwise },
            TurnDirection.Half => this,
        };
    }
}