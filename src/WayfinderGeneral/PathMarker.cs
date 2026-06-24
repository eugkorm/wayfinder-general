using WayfinderGeneral.Engine.Primitives;

namespace WayfinderGeneral;

public class PathMarker : GameObject
{
  public override char Symbol { get; init; } = '*';

  public PathMarker(Vector2 position)
  {
    Position = position;
    Color = ConsoleColor.DarkYellow;
  }
}