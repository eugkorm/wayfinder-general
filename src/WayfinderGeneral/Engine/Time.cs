namespace WayfinderGeneral.Engine;

public static class Time
{
  public const int UpdateRate = 16;

  public static float DeltaTime => UpdateRate / 1000f;
}