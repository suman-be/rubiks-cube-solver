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