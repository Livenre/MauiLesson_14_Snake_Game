namespace MauiLesson_14_Snake_Game;

public enum Direction
{
    Up,
    Down,
    Left,
    Right
}

public enum GameEndReason
{
    None,
    WallCollision,
    SelfCollision,
    Victory
}

public class SnakeGameEngine
{
    private readonly List<(int Row, int Col)> _segments = new();

    public int GridSize { get; }
    public IReadOnlyList<(int Row, int Col)> Segments => _segments;
    public (int Row, int Col) Head => _segments[0];
    public (int Row, int Col)? Food { get; private set; }
    public int Score { get; private set; }

    public Direction CurrentDirection { get; private set; }
    public Direction NextDirection { get; private set; }

    public GameEndReason EndReason { get; private set; }
    public bool IsGameOver => EndReason != GameEndReason.None;

    public SnakeGameEngine(int gridSize = 10)
    {
        GridSize = gridSize;
        Reset();
    }

    public void Reset()
    {
        _segments.Clear();

        int startRow = GridSize / 2;
        int startCol = GridSize / 2;

        _segments.Add((startRow, startCol));
        _segments.Add((startRow, startCol - 1));
        _segments.Add((startRow, startCol - 2));

        CurrentDirection = Direction.Right;
        NextDirection = Direction.Right;
        Score = 0;
        EndReason = GameEndReason.None;

        SpawnFood();
    }

    public bool TrySetDirection(Direction newDirection)
    {
        if (IsGameOver)
            return false;

        if (IsOpposite(newDirection, CurrentDirection))
            return false;

        NextDirection = newDirection;
        return true;
    }

    public bool Step()
    {
        if (IsGameOver)
            return false;

        CurrentDirection = NextDirection;

        var (headRow, headCol) = Head;
        var nextHead = CurrentDirection switch
        {
            Direction.Up => (headRow - 1, headCol),
            Direction.Down => (headRow + 1, headCol),
            Direction.Left => (headRow, headCol - 1),
            Direction.Right => (headRow, headCol + 1),
            _ => (headRow, headCol)
        };

        if (nextHead.Item1 < 0 || nextHead.Item1 >= GridSize ||
            nextHead.Item2 < 0 || nextHead.Item2 >= GridSize)
        {
            EndReason = GameEndReason.WallCollision;
            return false;
        }

        bool willEat = Food.HasValue && nextHead == Food.Value;

        int segmentsToCheck = willEat ? _segments.Count : _segments.Count - 1;
        for (int i = 0; i < segmentsToCheck; i++)
        {
            if (_segments[i] == nextHead)
            {
                EndReason = GameEndReason.SelfCollision;
                return false;
            }
        }

        _segments.Insert(0, nextHead);

        if (willEat)
        {
            Score++;
            SpawnFood();
        }
        else
        {
            _segments.RemoveAt(_segments.Count - 1);
        }

        return true;
    }

    private void SpawnFood()
    {
        var occupied = new HashSet<(int Row, int Col)>(_segments);
        var freeCells = new List<(int Row, int Col)>();

        for (int row = 0; row < GridSize; row++)
        {
            for (int col = 0; col < GridSize; col++)
            {
                if (!occupied.Contains((row, col)))
                    freeCells.Add((row, col));
            }
        }

        if (freeCells.Count == 0)
        {
            Food = null;
            EndReason = GameEndReason.Victory;
            return;
        }

        Food = freeCells[Random.Shared.Next(freeCells.Count)];
    }

    private static bool IsOpposite(Direction a, Direction b)
    {
        return (a == Direction.Up && b == Direction.Down) ||
               (a == Direction.Down && b == Direction.Up) ||
               (a == Direction.Left && b == Direction.Right) ||
               (a == Direction.Right && b == Direction.Left);
    }
}