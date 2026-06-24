using WayfinderGeneral.Engine.Primitives;

namespace WayfinderGeneral;

public static class Astar
{
  public static List<Vector2> FindPath(int[,] grid, Vector2 start, Vector2 goal)
  {
    var openSet = new List<Vector2> { start };
    var cameFrom = new Dictionary<Vector2, Vector2>();

    var gScore = new Dictionary<Vector2, float>
    {
      [start] = 0
    };

    var fScore = new Dictionary<Vector2, float>
    {
      [start] = ManhattanDistance(start, goal)
    };

    var goalPosition = Vector2ToAStarPosition(goal);

    while (openSet.Count > 0)
    {
      var current = openSet.OrderBy(n => fScore.GetValueOrDefault(n, float.MaxValue)).First();

      var curPosition = Vector2ToAStarPosition(current);

      if (curPosition == goalPosition)
      {
        return ReconstructPath(cameFrom, current);
      }

      openSet.Remove(current);

      foreach (var neighbor in GetNeighbors(grid, current))
      {
        var tentativeGScore = gScore[current] + 1;

        if (tentativeGScore < gScore.GetValueOrDefault(neighbor, int.MaxValue))
        {
          cameFrom[neighbor] = current;
          gScore[neighbor] = tentativeGScore;
          fScore[neighbor] = tentativeGScore + ManhattanDistance(neighbor, goal);

          if (!openSet.Contains(neighbor))
          {
            openSet.Add(neighbor);
          }
        }
      }
    }

    return [];
  }

  public static List<Vector2> ReconstructPath(Dictionary<Vector2, Vector2> cameFrom, Vector2 current)
  {
    var path = new List<Vector2> { current };

    while (cameFrom.ContainsKey(current))
    {
      current = cameFrom[current];
      path.Add(current);
    }

    path.Reverse();
    return path;
  }

  public static IEnumerable<Vector2> GetNeighbors(int[,] grid, Vector2 node)
  {
    var directions = new Vector2[]
    {
            new (0, -1),
            new (0, 1),
            new (-1, 0),
            new (1, 0)
        };

    foreach (var dir in directions)
    {
      var x = (int)(node.X + dir.X);
      var y = (int)(node.Y + dir.Y);

      if (x >= 0 && x < grid.GetLength(1) &&
          y >= 0 && y < grid.GetLength(0) &&
          grid[y, x] == 0)
      {
        yield return new Vector2(x, y);
      }
    }
  }

  public static float ManhattanDistance(Vector2 a, Vector2 b)
  {
    return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
  }

  private readonly record struct AStarPosition(int X, int Y);

  private static AStarPosition Vector2ToAStarPosition(Vector2 vec)
  {
    return new AStarPosition ((int)vec.X,(int)vec.Y);
  }
}