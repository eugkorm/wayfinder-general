using System.Diagnostics;
using WayfinderGeneral.Engine;
using WayfinderGeneral.Engine.Native.Win;
using WayfinderGeneral.Engine.Primitives;
using WayfinderGeneral.Engine.Renderer;

namespace WayfinderGeneral;

public class Game
{
  private const int fieldWidth = 80;
  private const int fieldHeight = 20;

  private const int middleX = (fieldWidth / 2) - 1;
  private const int middleY = (fieldHeight / 2) - 1;

  private const int minGridBlockSize = 4;
  private const int maxObstacleSize = 8;
  private const int minObstacleSize = 3;

  private readonly Random _random = new();

  private int[,] _grid = default!;
  private readonly List<Obstacle> _obstacles = [];
  private Hero _hero = default!;
  private Cursor _cursor = default!;
  private Queue<PathMarker> _pathMarkers = [];

  private bool _isRunning = false;
  private bool _spaceWasUp = false;
  private bool _heroIsMoving = false;


  public void Start()
  {
    _grid = new int[fieldHeight, fieldWidth];

    GenerateObstacles();
    SetHero();

    _cursor = new Cursor(middleX, middleY);

    _isRunning = true;

    while (_isRunning)
    {
      HandleInput();

      MoveHero();

      Renderer.DrawUI(fieldWidth, fieldHeight, GetGameObjects);
      Thread.Sleep(Time.UpdateRate);
    }
  }

  private void GenerateObstacles()
  {
    var grid = new GridBlock
    {
      Height = fieldHeight,
      Width = fieldWidth
    };

    GenerateObstaclesInGrid(grid, minGridBlockSize, 4, 0);
  }

  private void GenerateObstaclesInGrid(GridBlock gridBlock,
                                       int minSize,
                                       int maxDepth,
                                       int curDepth)
  {
    if (curDepth >= maxDepth)
    {
      GenerateObstacle(gridBlock);
      return;
    }

    var canSplitVertical = gridBlock.Width >= minSize * 2;
    var canSplitHorizontal = gridBlock.Height >= minSize * 2;

    if (!canSplitVertical && !canSplitHorizontal)
    {
      GenerateObstacle(gridBlock);
      return;
    }

    bool splitVertical;
    if (canSplitVertical && canSplitHorizontal)
    {
      splitVertical = gridBlock.Width > gridBlock.Height
                  || (gridBlock.Height <= gridBlock.Width && _random.Next() < 0.5);
    }
    else
    {
      splitVertical = canSplitVertical;
    }

    if (splitVertical)
    {
      SplitVerticaly(gridBlock, minSize, maxDepth, curDepth);
      return;
    }

    SplitHorizontaly(gridBlock, minSize, maxDepth, curDepth);
  }

  private void SplitVerticaly(GridBlock gridBlock,
                              int minSize,
                              int maxDepth,
                              int curDepth)
  {
    var splitX = _random.Next(gridBlock.X + minSize,
                              gridBlock.X + gridBlock.Width - minSize);

    var leftBlock = new GridBlock
    {
      X = gridBlock.X,
      Y = gridBlock.Y,
      Width = splitX - gridBlock.X,
      Height = gridBlock.Height
    };

    var rightBlock = new GridBlock
    {
      X = splitX,
      Y = gridBlock.Y,
      Width = gridBlock.X + gridBlock.Width - splitX,
      Height = gridBlock.Height
    };

    GenerateObstaclesInGrid(leftBlock, minSize, maxDepth, curDepth + 1);
    GenerateObstaclesInGrid(rightBlock, minSize, maxDepth, curDepth + 1);
  }

  private void SplitHorizontaly(GridBlock gridBlock,
                                             int minSize,
                                             int maxDepth,
                                             int curDepth)
  {
    var splitY = _random.Next(gridBlock.Y + minSize,
                              gridBlock.Y + gridBlock.Height - minSize + 1);


    var topBlock = new GridBlock
    {
      X = gridBlock.X,
      Y = gridBlock.Y,
      Width = gridBlock.Width,
      Height = splitY - gridBlock.Y
    };

    var bottomBlock = new GridBlock
    {
      X = gridBlock.X,
      Y = splitY,
      Width = gridBlock.Width,
      Height = gridBlock.Y + gridBlock.Height - splitY
    };

    GenerateObstaclesInGrid(topBlock, minSize, maxDepth, curDepth + 1);
    GenerateObstaclesInGrid(bottomBlock, minSize, maxDepth, curDepth + 1);
  }

  private void GenerateObstacle(GridBlock gridBlock, int padding = 1)
  {
    var maxSize = new List<int> { maxObstacleSize, gridBlock.Width - padding * 2, gridBlock.Height - padding * 2 }.Min();

    if (maxSize < minObstacleSize)
    {
      return;
    }

    var width = _random.Next(minObstacleSize, maxSize);
    var height = _random.Next(minObstacleSize, maxSize);

    var x = _random.Next(gridBlock.X + padding, gridBlock.X + gridBlock.Width - padding - width);
    var y = _random.Next(gridBlock.Y + padding, gridBlock.Y + gridBlock.Height - padding - height);

    _obstacles.Add(new Obstacle(width, height, new Vector2(x, y)));

    for (var gridY = y; gridY < y + height; gridY++)
    {
      for (var gridX = x; gridX < x + width; gridX++)
      {
        _grid[gridY, gridX] = 1;
      }
    }
  }

  private void HandleInput()
  {
    if (Keyboard.IsKeyDown(InteropKeybordKeys.Up) || Keyboard.IsKeyDown(InteropKeybordKeys.W))
    {
      TryMoveCursor(MoveDirection.Up);
    }

    if (Keyboard.IsKeyDown(InteropKeybordKeys.Down) || Keyboard.IsKeyDown(InteropKeybordKeys.S))
    {
      TryMoveCursor(MoveDirection.Down);
    }

    if (Keyboard.IsKeyDown(InteropKeybordKeys.Left) || Keyboard.IsKeyDown(InteropKeybordKeys.A))
    {
      TryMoveCursor(MoveDirection.Left);
    }

    if (Keyboard.IsKeyDown(InteropKeybordKeys.Right) || Keyboard.IsKeyDown(InteropKeybordKeys.D))
    {
      TryMoveCursor(MoveDirection.Right);
    }

    var isSpaceDown = Keyboard.IsKeyDown(InteropKeybordKeys.Space);

    if (!_spaceWasUp && isSpaceDown && !_heroIsMoving)
    {

      if (_pathMarkers.Count > 0 && ObjectsCollides(_pathMarkers.Last(), _cursor))
      {
        _heroIsMoving = true;
      }
      else
      {
        BuildPath();
      }
    }

    _spaceWasUp = isSpaceDown;

    if (Keyboard.IsKeyDown(InteropKeybordKeys.Esc))
    {
      _isRunning = false;
    }
  }

  private void SetHero()
  {
    var bestDistance = int.MaxValue;

    (int X, int Y) best = (middleX, 0);

    for (int y = 0; y < fieldHeight; y++)
    {
      for (int x = 0; x < fieldWidth; x++)
      {
        if (_grid[y, x] == 1)
        {
          continue;
        }

        var distance = Math.Abs(x - middleX);

        if (distance < bestDistance)
        {
          bestDistance = distance;
          best = (x, y);
          
        }
      }
    }

    _hero = new Hero(new(best.X, best.Y));
  }

  private void TryMoveCursor(MoveDirection direction)
  {
    switch (direction)
    {
      case MoveDirection.Left:
        {
          _cursor.MoveLeft();
          if (ObjectOutOfBounds(_cursor))
          {
            _cursor.MoveRight();
          }
          break;
        }
      case MoveDirection.Right:
        {
          _cursor.MoveRight();
          if (ObjectOutOfBounds(_cursor))
          {
            _cursor.MoveLeft();
          }
          break;
        }
      case MoveDirection.Up:
        {
          _cursor.MoveUp();
          if (ObjectOutOfBounds(_cursor))
          {
            _cursor.MoveDown();
          }
          break;
        }
      case MoveDirection.Down:
        {
          _cursor.MoveDown();
          if (ObjectOutOfBounds(_cursor))
          {
            _cursor.MoveUp();
          }
          break;
        }
    }
  }
  private static bool ObjectOutOfBounds(GameObject obj)
  {
    return obj.Position.X < 0
        || obj.Position.Y < 0
        || obj.Position.X + obj.Width > fieldWidth
        || obj.Position.Y + obj.Height > fieldHeight;
  }

  private void BuildPath()
  {
    if (ObjectsCollides(_hero, _cursor) || _obstacles.Any(x => ObjectsCollides(x, _cursor)))
    {
      return;
    }

    var pathVectors = Astar.FindPath(_grid, _hero.Position, _cursor.Position);

    _pathMarkers = new Queue<PathMarker>(pathVectors[1..].Select(x => new PathMarker(x)));
  }

  private IEnumerable<GameObject> GetGameObjects => [.. _obstacles, _cursor, _hero, .. _pathMarkers];

  private static bool ObjectsCollides(GameObject obj1, GameObject obj2)
  {
    return Math.Floor(obj1.Position.X) <= Math.Floor(obj2.Position.X + obj2.Width - 1)
        && Math.Floor(obj1.Position.X + obj1.Width - 1) >= Math.Floor(obj2.Position.X)
        && Math.Floor(obj1.Position.Y) <= Math.Floor(obj2.Position.Y + obj2.Height - 1)
        && Math.Floor(obj1.Position.Y + obj1.Height - 1) >= Math.Floor(obj2.Position.Y);
  }

  private void MoveHero()
  {
    if (!_heroIsMoving)
    {
      return;
    }

    if (_pathMarkers.Count == 0)
    {
      _heroIsMoving = false;
      return;
    }

    var target = _pathMarkers.Peek();
    var toTarget = target.Position - _hero.Position;
    var distance = toTarget.Magnitude;

    var step = _hero.Velocity.Magnitude * Time.DeltaTime;

    if (distance <= step)
    {
      _hero.Position = target.Position;
      _pathMarkers.Dequeue();
      return;
    }

    _hero.Position += toTarget.Normalized * step;
  }

  private class GridBlock()
  {
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
  }

  private enum MoveDirection
  {
    Left,
    Right,
    Up,
    Down
  }
}
