namespace RubiksCube.Domain;

/// <summary>Maps facelets to integer 3D position/normal vectors and rotates a layer.</summary>
internal static class CubeGeometry
{
    private readonly record struct V(int X, int Y, int Z)
    {
        public static V operator +(V a, V b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static V operator *(int n, V a) => new(n * a.X, n * a.Y, n * a.Z);
        public V Rotate(V axis, int quarterTurns)
        {
            var result = this;
            for (var i = 0; i < ((quarterTurns % 4) + 4) % 4; i++)
            {
                var cross = new V(axis.Y * result.Z - axis.Z * result.Y,
                    axis.Z * result.X - axis.X * result.Z,
                    axis.X * result.Y - axis.Y * result.X);
                result = cross + Dot(axis, result) * axis;
            }
            return result;
        }
    }
    private readonly record struct Basis(V Normal, V Right, V Down);
    private static readonly Basis[] Bases =
    [
        new(new(0,1,0), new(1,0,0), new(0,0,1)), new(new(0,-1,0), new(1,0,0), new(0,0,-1)),
        new(new(-1,0,0), new(0,0,1), new(0,-1,0)), new(new(1,0,0), new(0,0,-1), new(0,-1,0)),
        new(new(0,0,1), new(1,0,0), new(0,-1,0)), new(new(0,0,-1), new(-1,0,0), new(0,-1,0))
    ];

    public static CubeState Apply(CubeState state, Move move)
    {
        var turns = move.Direction switch { RotationDirection.Clockwise => 3, RotationDirection.CounterClockWise => 1, RotationDirection.HalfTurn => 2, _ => throw new ArgumentOutOfRangeException(nameof(move)) };
        var axis = Bases[(int)move.Face].Normal;
        var old = state.CopyStickers();
        var result = (CubeColor[])old.Clone();
        for (var face = 0; face < 6; face++) for (var row = 0; row < 3; row++) for (var col = 0; col < 3; col++)
        {
            var basis = Bases[face];
            var pos = basis.Normal + (col - 1) * basis.Right + (row - 1) * basis.Down;
            if (Dot(pos, axis) != 1) continue;
            var destinationPos = pos.Rotate(axis, turns);
            var destinationNormal = basis.Normal.Rotate(axis, turns);
            var destFace = Array.FindIndex(Bases, b => b.Normal == destinationNormal);
            var destBasis = Bases[destFace];
            var delta = destinationPos + -1 * destBasis.Normal;
            var destCol = Dot(delta, destBasis.Right) + 1;
            var destRow = Dot(delta, destBasis.Down) + 1;
            result[destFace * 9 + destRow * 3 + destCol] = old[face * 9 + row * 3 + col];
        }
        return CubeState.FromOwned(result);
    }
    private static int Dot(V a, V b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
}
