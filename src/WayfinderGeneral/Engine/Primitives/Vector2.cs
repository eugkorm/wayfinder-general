namespace WayfinderGeneral.Engine.Primitives;

public class Vector2 (float x, float y)
{
  public float X { get; set; } = x;
  public float Y { get; set; } = y;

  public float Magnitude => (float)Math.Sqrt(X * X + Y * Y);
  public Vector2 Normalized => Magnitude == 0 
    ? Zero
    : this / Magnitude;

  public static Vector2 Up => new(0, 1);
  public static Vector2 Down => new(0, -1);
  public static Vector2 Left => new(-1, 0);
  public static Vector2 Right => new(1, 0);
  public static Vector2 One => new(1, 1);
  public static Vector2 Zero => new(0, 0);

  public Vector2 (float val) : this(val, val)
  {
  }

  public static float Dot (Vector2 vec1, Vector2 vec2)
  {
    return vec1.X * vec2.X + vec1.Y  * vec2.Y;
  }

  public static Vector2 Scale(Vector2 vec1, Vector2 vec2)
  {
    return new Vector2(vec1.X * vec2.X, vec1.Y * vec2.Y);
  }

  public static Vector2 operator +(Vector2 vec1, Vector2 vec2)
  {
    return new Vector2(vec1.X + vec2.X, vec1.Y + vec2.Y);
  }

    public static Vector2 operator -(Vector2 vec1, Vector2 vec2)
  {
    return new Vector2(vec1.X - vec2.X, vec1.Y - vec2.Y);
  }

  public static Vector2 operator *(Vector2 vec, float val)  {
    return new Vector2(vec.X * val, vec.Y * val);
  }

  public static Vector2 operator /(Vector2 vec, float val)  {
    return new Vector2(vec.X / val, vec.Y / val);
  }

  public static bool operator ==(Vector2 vec1, Vector2 vec2)
  {
    return vec1.Equals(vec2);
  }

  public static bool operator !=(Vector2 vec1, Vector2 vec2)
  {
    return !vec1.Equals(vec2);
  }

  public override bool Equals(object? obj)
  {
    return obj is Vector2 compare && Equals(compare);
  }

  public bool Equals(Vector2 compare)
  {
    var diff = this - compare;
    return diff.Magnitude < 1e-5;
  }
}