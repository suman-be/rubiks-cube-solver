namespace RubiksCube.Domain;

/// <summary>
/// A small value identifying one sticker location with three fields
/// Rows and columns are viewed directly from outside the face.
/// </summary>
/// <param name="Face"></param> 
/// <param name="row"></param>
/// <param name="column"></param>
public record CubeCell(CubeFace Face, int row, int column);