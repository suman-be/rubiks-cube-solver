namespace RubiksCube.Domain;

internal readonly record struct PatternVec3(int X, int Y, int Z)
{
    public static PatternVec3 operator +(PatternVec3 left, PatternVec3 right) => new(left.X + right.X, left.Y + right.Y, left.Z + right.Z);
    public static PatternVec3 operator -(PatternVec3 left, PatternVec3 right) => new(left.X - right.X, left.Y - right.Y, left.Z - right.Z);
    public static PatternVec3 operator *(int scalar, PatternVec3 value) => new(scalar * value.X, scalar * value.Y, scalar * value.Z);
    public PatternVec3 Rotate(PatternVec3 axis, int quarterTurns)
    {
        int turns = ((quarterTurns % 4) + 4) % 4;
        PatternVec3 result = this;

        for (int i = 0; i < turns; i++)
        {
            PatternVec3 cross = new(
                axis.Y * result.Z - axis.Z * result.Y,
                axis.Z * result.X - axis.X * result.Z,
                axis.X * result.Y - axis.Y * result.X);

            result = cross + Dot(axis, result) * axis;
        }

        return result;
    }

    public static int Dot(PatternVec3 left, PatternVec3 right) => left.X * right.X + left.Y * right.Y + left.Z * right.Z;
}

internal readonly record struct PatternBasis(PatternVec3 Normal, PatternVec3 Right, PatternVec3 Down);
