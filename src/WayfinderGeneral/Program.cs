namespace WayfinderGeneral;

public static class Program
{
  private const string Title = "Wayfinder General";

  public static int Main()
  {
    var options = new string[]
    {
     "Start Game",
     "Exit"
    };

    do
    {
      var menuIndex = Menu.Show(Title, options);

      switch (menuIndex)
      {
        case 1:
          Environment.Exit(0);
          break;

        default:
          {
            var game = new Game();

            game.Start();

            break;
          }
      }

    } while (true);

  }
}
