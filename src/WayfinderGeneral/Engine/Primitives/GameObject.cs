namespace WayfinderGeneral.Engine.Primitives;

public abstract class GameObject()
{
  public Vector2 Position { get; set; } = Vector2.Zero;
  public Vector2 Velocity { get; set; } = Vector2.Zero;

  public ConsoleColor Color { get; set; } = ConsoleColor.White;

  public int Width { get; set; } = 1;
  public int Height { get; set; } = 1;

  public abstract char Symbol { get; init; }

  public GameObject(Vector2 position) : this()
  {
    Position = position;
  }

    public GameObject(Vector2 position, ConsoleColor color) : this()
  {
    Position = position;
    Color = color;
  }

  public GameObject(int width, int height, Vector2 position) : this()
  {
    Width = width;
    Height = height;
    Position = position;
  }

  public float VelocityX
  {
    get => Velocity.X;
    set
    {
      Velocity.X = value;
    }
  }

  public float VelocityY
  {
    get => Velocity.Y;
    set
    {
      Velocity.Y = value;
    }
  }
}