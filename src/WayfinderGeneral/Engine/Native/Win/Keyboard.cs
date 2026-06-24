using System.Runtime.InteropServices;

namespace WayfinderGeneral.Engine.Native.Win;

public static class Keyboard
{
  [DllImport("user32.dll")]
  private static extern short GetAsyncKeyState(int key);

  public static bool IsKeyDown(InteropKeybordKeys key)
  {
    var intKey = (int)key;

    return (GetAsyncKeyState(intKey) & 0x8000) != 0;
  }
}

public enum InteropKeybordKeys
{
  W = 0x57,
  S = 0x53,
  Up = 0x26,
  Down = 0x28,
  Left = 0x25,
  Right = 0x27,
  A = 0x41,
  D = 0x44,
  Space = 0x20,
  Esc = 0x1B
}