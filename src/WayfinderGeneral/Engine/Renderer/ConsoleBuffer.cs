public class ConsoleBuffer
{
  public  Cell[,] Cells {get; }

  public int Width { get; }
  public int Height { get; }

  public ConsoleBuffer(int width, int height)
  {
    Width = width;
    Height = height;
    Cells = new Cell[height, width];

    Clear();
  }

  public void Clear()
  {
    for (var y = 0; y < Height; y++)
    {
      for (var x = 0; x < Width; x++)
      {
        Cells[y, x] = new Cell(' ', ConsoleColor.Gray, ConsoleColor.Black);
      }
    }
  }

  public void Set(int x, 
                  int y, 
                  char character, 
                  ConsoleColor foreground, 
                  ConsoleColor background = ConsoleColor.Black)
  {
    if (x < 0 || y < 0 || x >= Width || y >= Height)
    {
      return;
    }

    Cells[y, x] = new Cell(character, foreground, background);
  }

  public void Write(int x, 
                    int y, 
                    string text, 
                    ConsoleColor foreground, 
                    ConsoleColor background = ConsoleColor.Black)
  {
    for (var i = 0; i < text.Length; i++)
    {
      Set(x + i, y, text[i], foreground, background);
    }
  }

  public readonly record struct Cell(char Character, ConsoleColor Foreground, ConsoleColor Background);
}