namespace RubiksCube.Domain;

public enum RotationDirection
{
    Clockwise,
    CounterClockWise,
    HalfTurn
}

public static class RotationDirectionExtensions
{
    public static bool TryParseNotation(string? notation, out RotationDirection direction)
    {
        switch (notation)
        {
            case "":
                direction = RotationDirection.Clockwise;
                return true;
            case "'":
                direction = RotationDirection.CounterClockWise;
                return true;
            case "2":
                direction = RotationDirection.HalfTurn;
                return true;
            default:
                direction = default;
                return false;
        }
    }

    public static string ToNotation(this RotationDirection direction) => direction switch
    {
        RotationDirection.Clockwise => "",
        RotationDirection.CounterClockWise => "'",
        RotationDirection.HalfTurn => "2",
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };
}
