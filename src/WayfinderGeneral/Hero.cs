using WayfinderGeneral.Engine.Primitives;

namespace WayfinderGeneral;

public class Hero : GameObject
{
  public override char Symbol { get; init; } = '@';

  public Hero(Vector2 position) : base(position, ConsoleColor.Cyan)
  {
    Velocity = new Vector2(24f);
  }
}
