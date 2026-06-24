using WayfinderGeneral.Engine.Primitives;

namespace WayfinderGeneral.Engine.Renderer;

public static class Renderer
{
  public static void DrawMenu(string title,
                            string[] options,
                            int selectedIndex,
                            ConsoleColor themeColor = ConsoleColor.DarkGreen)
  {
    var width = Math.Max(title.Length + 8, options.Max(x => x.Length) + 8);
    var height = options.Length + 6;

    var buffer = new ConsoleBuffer(width, height);
    var left = Math.Max(0, (Console.WindowWidth - width) / 2);
    var top = Math.Max(0, (Console.WindowHeight - height) / 2);

    SetPerimeter(buffer);

    buffer.Write(2, 1, title, themeColor);

    buffer.Write(1, 2, new string('-', width - 3), ConsoleColor.DarkGray);

    for (var i = 0; i < options.Length; i++)
    {
      var text = options[i].PadRight(width - 6);

      if (i == selectedIndex)
      {
        buffer.Write(2, 3 + i, $"> {text}", ConsoleColor.Black, themeColor);
      }
      else
      {
        buffer.Write(2, 3 + i, $"  {text}", ConsoleColor.Gray);
      }
    }

    RenderBuffer(buffer, left, top);
  }

  public static void DrawUI(int fieldWidth,
                            int fieldHeight,
                            IEnumerable<GameObject> gameObjects)
  {

    var boardWidth = fieldWidth + 2;
    var boardHeight = fieldHeight + 2;

    var buffer = new ConsoleBuffer(boardWidth, boardHeight);

    var left = Math.Max(0, (Console.WindowWidth - boardWidth) / 2);
    var top = Math.Max(0, (Console.WindowHeight - boardHeight) / 2);

    SetPerimeter(buffer);

    foreach (var obj in gameObjects)
    {
      SetGameObject((1,1), obj, buffer);
    }

    RenderBuffer(buffer, left, top);
  }

  private static void SetPerimeter(ConsoleBuffer buffer)
  {
    var color = ConsoleColor.DarkGray;
    var horizontalBorderTxt = $"+{new string('-', buffer.Width - 2)}+";

    buffer.Write(0, 0, horizontalBorderTxt, color);
    buffer.Write(0, buffer.Height - 1, horizontalBorderTxt, color);

    for (var y = 1; y < buffer.Height - 1; y++)
    {
      buffer.Write(0, y, $"|{new string(' ', buffer.Width - 2)}|", color);
    }
  }

  private static void SetGameObject((int Left, int Top) offset, GameObject gameObject, ConsoleBuffer buffer)
  {
    var x = (int)Math.Floor(gameObject.Position.X) + offset.Left;
    var y = (int)Math.Floor(gameObject.Position.Y) + offset.Top;

    buffer.Write(x, y, new string(gameObject.Symbol, gameObject.Width), gameObject.Color);

    if (gameObject.Height > 1)
    {
      buffer.Write(x, y + gameObject.Height - 1, new string(gameObject.Symbol, gameObject.Width), gameObject.Color);
    }

    for(var i = 1; i < gameObject.Height - 1; i++)
    {
      var line = gameObject.Width == 1
        ? new string(gameObject.Symbol, 1)
        : $"{gameObject.Symbol}{new string(' ', gameObject.Width - 2)}{gameObject.Symbol}";

      buffer.Write(x, y + i, line, gameObject.Color);
    }
  }

  private static void RenderBuffer(ConsoleBuffer buffer, int left = 0, int top = 0)
  {
    Console.CursorVisible = false;

    for (var y = 0; y < buffer.Height; y++)
    {
      Console.SetCursorPosition(left, top + y);

      var currentForeground = buffer.Cells[y, 0].Foreground;
      var currentBackground = buffer.Cells[y, 0].Background;

      Console.ForegroundColor = currentForeground;
      Console.BackgroundColor = currentBackground;

      for (var x = 0; x < buffer.Width; x++)
      {
        var cell = buffer.Cells[y, x];

        if (cell.Foreground != currentForeground)
        {
          currentForeground = cell.Foreground;
          Console.ForegroundColor = currentForeground;
        }

        if (cell.Background != currentBackground)
        {
          currentBackground = cell.Background;
          Console.BackgroundColor = currentBackground;
        }

        Console.Write(cell.Character);
      }
    }

    Console.ResetColor();
  }
}