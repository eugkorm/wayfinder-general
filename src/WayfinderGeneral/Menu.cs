using WayfinderGeneral.Engine.Renderer;

namespace WayfinderGeneral;

public static class Menu
{

  public static int Show(string title, string[] options)
  {

    int selectedIndex = 0;
    ConsoleKey key;

    Renderer.DrawMenu(title, options, selectedIndex);

    do
    {
      key = Console.ReadKey(true).Key;

      if (key == ConsoleKey.UpArrow)
      {
        selectedIndex--;

        if (selectedIndex < 0)
        {
          selectedIndex = options.Length - 1;
        }

        Renderer.DrawMenu(title, options, selectedIndex);
      }
      else if (key == ConsoleKey.DownArrow)
      {
        selectedIndex++;

        if (selectedIndex >= options.Length)
        {
          selectedIndex = 0;
        }

        Renderer.DrawMenu(title, options, selectedIndex);
      }
      else if (key == ConsoleKey.Enter)
      {
        return selectedIndex;
      }
      else if (key == ConsoleKey.Escape)
      {
        return -1;
      }
    }
    while (true);
  }
}