using WayfinderGeneral.Engine.Primitives;

namespace WayfinderGeneral;

public class Obstacle : GameObject
{
  public override char Symbol { get; init; } = '#';

  public Obstacle(int width, int height, Vector2 position)
  : base(width, height, position)
  {
    Color = ConsoleColor.Gray;
  }
}