using WayfinderGeneral.Engine;
using WayfinderGeneral.Engine.Primitives;

namespace WayfinderGeneral;

public class Cursor : GameObject
{
  public override char Symbol { get; init; } = 'X';

  public Cursor(int startX, int startY)
  {
    Position = new Vector2(startX, startY);
    Color = ConsoleColor.Green;
    Velocity = new Vector2(12f * 4);
  }

  public void MoveLeft()
  {
    Position += Vector2.Scale(Vector2.Left.Normalized, Velocity) * Time.DeltaTime;
  }

  public void MoveRight()
  {
     Position += Vector2.Scale(Vector2.Right.Normalized, Velocity) * Time.DeltaTime;
  }

  public void MoveUp()
  {
    Position += Vector2.Scale(Vector2.Down.Normalized, Velocity) * Time.DeltaTime;
  }

  public void MoveDown()
  {
    Position += Vector2.Scale(Vector2.Up.Normalized, Velocity) * Time.DeltaTime;
  }
}