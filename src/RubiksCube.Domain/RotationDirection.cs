namespace RubiksCube.Domain;

public enum RotationDirection
{
    Clockwise,
    CounterClockWise,
    HalfTurn
}

public static class RotationDirectionExtensions
{
    public static string ToNotation(this RotationDirection direction) => direction switch
    {
        RotationDirection.Clockwise => "",
        RotationDirection.CounterClockWise => "'",
        RotationDirection.HalfTurn => "2",
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };
}
