namespace RubiksCube.Domain;

public enum CubeFace
{
    Up,
    Down, 
    Left,
    Right,
    Front, 
    Back
}

public static class CubeFaceExtensions
{
    public static bool TryParseNotation(string? notation, out CubeFace face)
    {
        switch (notation?.ToUpperInvariant())
        {
            case "U":
                face = CubeFace.Up;
                return true;
            case "D":
                face = CubeFace.Down;
                return true;
            case "L":
                face = CubeFace.Left;
                return true;
            case "R":
                face = CubeFace.Right;
                return true;
            case "F":
                face = CubeFace.Front;
                return true;
            case "B":
                face = CubeFace.Back;
                return true;
            default:
                face = default;
                return false;
        }
    }

    public static string ToNotation(this CubeFace face) => face switch
    {
        CubeFace.Up => "U",
        CubeFace.Down => "D",
        CubeFace.Left => "L",
        CubeFace.Right => "R",
        CubeFace.Front => "F",
        CubeFace.Back => "B",
        _ => throw new ArgumentOutOfRangeException(nameof(face))
    };

    public static bool IsOppositePairInReverseOrder(this CubeFace face, CubeFace other) =>
        (face, other) 
            is (CubeFace.Down, CubeFace.Up)
            or (CubeFace.Right, CubeFace.Left)
            or (CubeFace.Back, CubeFace.Front);
}