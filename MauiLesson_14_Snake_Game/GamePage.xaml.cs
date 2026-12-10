namespace MauiLesson_14_Snake_Game;

public partial class GamePage : ContentPage
{
    private const int GridSize = 10;
    private static readonly TimeSpan TickInterval = TimeSpan.FromSeconds(1);

    private readonly SnakeGameEngine _engine = new(GridSize);
    private readonly Label[,] _cells = new Label[GridSize, GridSize];
    private readonly IDispatcherTimer _timer;

    private TimeSpan _elapsedTime = TimeSpan.Zero;
    private bool _isWaitingForStart = true;
    private bool _isPaused;

#if WINDOWS
    private Microsoft.UI.Xaml.UIElement? _nativeRoot;
#endif

    private static readonly Color EmptyCellBg = Color.FromArgb("#1A1A1A");
    private static readonly Color CrashBg = Color.FromArgb("#D32F2F");
    private static readonly Color ButtonDefaultBg = Color.FromArgb("#2A2A2A");
    private static readonly Color StatusDefaultColor = Color.FromArgb("#E0E0E0");
    private static readonly Color StatusErrorColor = Color.FromArgb("#EF5350");
    private static readonly Color StatusVictoryColor = Color.FromArgb("#66BB6A");

    public GamePage()
    {
        InitializeComponent();

        BuildGrid();

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TickInterval;
        _timer.Tick += OnGameTick;

        ResetToWaitingState();
    }

    private void BuildGrid()
    {
        GameGrid.RowDefinitions.Clear();
        GameGrid.ColumnDefinitions.Clear();
        GameGrid.Children.Clear();

        for (int i = 0; i < GridSize; i++)
        {
            GameGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
            GameGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        }

        for (int row = 0; row < GridSize; row++)
        {
            for (int col = 0; col < GridSize; col++)
            {
                var cell = new Label
                {
                    Text = string.Empty,
                    FontSize = 15,
                    FontAttributes = FontAttributes.Bold,
                    Padding = 0,
                    HorizontalTextAlignment = TextAlignment.Center,
                    VerticalTextAlignment = TextAlignment.Center,
                    BackgroundColor = EmptyCellBg
                };

                _cells[row, col] = cell;
                GameGrid.Add(cell, col, row);
            }
        }
    }

    private void ResetToWaitingState()
    {
        _timer.Stop();
        _engine.Reset();
        _isWaitingForStart = true;
        _isPaused = false;
        _elapsedTime = TimeSpan.Zero;

        UpdateHud();
        UpdatePauseButton();

        StatusLabel.Text = "Выберите направление, чтобы начать";
        StatusLabel.TextColor = StatusDefaultColor;
        StatusLabel.Opacity = 1;

        Render();
    }

    private void UpdateHud()
    {
        TimerLabel.Text = _elapsedTime.ToString(@"mm\:ss");
        ScoreLabel.Text = $"Счёт: {_engine.Score}";
        ScoreLabel.TextColor = GameCustomization.CurrentFood.Color;
    }

    private void UpdatePauseButton()
    {
        bool canPause = !_isWaitingForStart && !_engine.IsGameOver;
        PauseButton.IsEnabled = canPause;
        PauseButton.Opacity = canPause ? 1.0 : 0.4;
        PauseButton.Text = _isPaused ? "▶" : "||";
        PauseButton.BackgroundColor = _isPaused
            ? GameCustomization.CurrentSnake.ButtonActiveBg
            : ButtonDefaultBg;
    }

    private void TogglePause()
    {
        if (_isWaitingForStart || _engine.IsGameOver)
            return;

        if (_isPaused)
        {
            _isPaused = false;
            StatusLabel.Opacity = 0;
            _timer.Start();
        }
        else
        {
            _isPaused = true;
            _timer.Stop();
            StatusLabel.Text = "Пауза";
            StatusLabel.TextColor = StatusDefaultColor;
            StatusLabel.Opacity = 1;
        }

        UpdatePauseButton();
        HighlightSelectedDirectionButton();
    }

    private void OnPauseClicked(object? sender, EventArgs e)
    {
        TogglePause();
    }

    private void OnRestartClicked(object? sender, EventArgs e)
    {
        ResetToWaitingState();
    }

    private async void OnCustomizeClicked(object? sender, EventArgs e)
    {
        if (_timer.IsRunning)
            TogglePause();

        await Navigation.PushAsync(new CustomizationPage());
    }

    private async void OnMenuClicked(object? sender, EventArgs e)
    {
        _timer.Stop();
        await Navigation.PopAsync();
    }

    private void OnUpClicked(object? sender, EventArgs e) => HandleDirectionInput(Direction.Up);
    private void OnDownClicked(object? sender, EventArgs e) => HandleDirectionInput(Direction.Down);
    private void OnLeftClicked(object? sender, EventArgs e) => HandleDirectionInput(Direction.Left);
    private void OnRightClicked(object? sender, EventArgs e) => HandleDirectionInput(Direction.Right);

    private void HandleDirectionInput(Direction direction)
    {
        if (_engine.IsGameOver || _isPaused)
            return;

        if (_isWaitingForStart)
        {
            if (!_engine.TrySetDirection(direction))
                return;

            _isWaitingForStart = false;
            StatusLabel.Opacity = 0;

            _timer.Start();
            UpdatePauseButton();
            Render();
            return;
        }

        if (_timer.IsRunning && _engine.TrySetDirection(direction))
        {
            Render();
        }
    }

    private void OnGameTick(object? sender, EventArgs e)
    {
        _elapsedTime += _timer.Interval;

        _engine.Step();
        UpdateHud();
        Render();

        if (_engine.IsGameOver)
        {
            _timer.Stop();
            _isPaused = false;
            UpdatePauseButton();

            switch (_engine.EndReason)
            {
                case GameEndReason.WallCollision:
                    StatusLabel.Text = "Проигрыш: выход за границы";
                    StatusLabel.TextColor = StatusErrorColor;
                    break;

                case GameEndReason.SelfCollision:
                    StatusLabel.Text = "Проигрыш: столкновение с хвостом";
                    StatusLabel.TextColor = StatusErrorColor;
                    break;

                case GameEndReason.Victory:
                    StatusLabel.Text = "Победа! Поле заполнено";
                    StatusLabel.TextColor = StatusVictoryColor;
                    break;
            }

            StatusLabel.Opacity = 1;
        }
    }

    private void Render()
    {
        var snake = GameCustomization.CurrentSnake;
        var food = GameCustomization.CurrentFood;

        for (int row = 0; row < GridSize; row++)
        {
            for (int col = 0; col < GridSize; col++)
            {
                var cell = _cells[row, col];
                cell.Text = string.Empty;
                cell.BackgroundColor = EmptyCellBg;
            }
        }

        if (_engine.Food is var (foodRow, foodCol))
        {
            var foodCell = _cells[foodRow, foodCol];
            foodCell.Text = "●";
            foodCell.FontSize = 16;
            foodCell.TextColor = food.Color;
            foodCell.BackgroundColor = EmptyCellBg;
        }

        bool crashed = _engine.EndReason is GameEndReason.WallCollision or GameEndReason.SelfCollision;
        int bodyCount = _engine.Segments.Count - 1;

        for (int i = 0; i < _engine.Segments.Count; i++)
        {
            var (row, col) = _engine.Segments[i];
            var cell = _cells[row, col];

            if (i == 0)
            {
                cell.Text = crashed ? "✕" : GetHeadSymbol(_engine.NextDirection);
                cell.FontSize = 15;
                cell.BackgroundColor = crashed ? CrashBg : snake.HeadBg;
                cell.TextColor = crashed ? Colors.White : snake.HeadText;
            }
            else
            {
                float t = bodyCount > 1 ? (float)(i - 1) / (bodyCount - 1) : 0f;

                cell.Text = GetBodySymbol(_engine.Segments, i);
                cell.FontSize = 20;
                cell.BackgroundColor = LerpColor(snake.BodyStartBg, snake.BodyEndBg, t);
                cell.TextColor = LerpColor(snake.BodyStartText, snake.BodyEndText, t);
            }
        }

        HighlightSelectedDirectionButton();
    }

    private void HighlightSelectedDirectionButton()
    {
        UpButton.BackgroundColor = ButtonDefaultBg;
        DownButton.BackgroundColor = ButtonDefaultBg;
        LeftButton.BackgroundColor = ButtonDefaultBg;
        RightButton.BackgroundColor = ButtonDefaultBg;

        if (_isWaitingForStart || _isPaused || _engine.IsGameOver || !_timer.IsRunning)
            return;

        Button active = _engine.NextDirection switch
        {
            Direction.Up => UpButton,
            Direction.Down => DownButton,
            Direction.Left => LeftButton,
            Direction.Right => RightButton,
            _ => RightButton
        };

        active.BackgroundColor = GameCustomization.CurrentSnake.ButtonActiveBg;
    }

    private static string GetBodySymbol(IReadOnlyList<(int Row, int Col)> segments, int index)
    {
        if (index == segments.Count - 1)
            return "•";

        var curr = segments[index];
        var prev = segments[index - 1];
        var next = segments[index + 1];

        Direction d1 = GetRelativeDirection(curr, prev);
        Direction d2 = GetRelativeDirection(curr, next);

        bool hasUp = d1 == Direction.Up || d2 == Direction.Up;
        bool hasDown = d1 == Direction.Down || d2 == Direction.Down;
        bool hasLeft = d1 == Direction.Left || d2 == Direction.Left;
        bool hasRight = d1 == Direction.Right || d2 == Direction.Right;

        if (hasLeft && hasRight) return "━";
        if (hasUp && hasDown) return "┃";
        if (hasDown && hasRight) return "┏";
        if (hasDown && hasLeft) return "┓";
        if (hasUp && hasRight) return "┗";
        if (hasUp && hasLeft) return "┛";

        return "■";
    }

    private static Direction GetRelativeDirection((int Row, int Col) from, (int Row, int Col) to)
    {
        if (to.Row < from.Row) return Direction.Up;
        if (to.Row > from.Row) return Direction.Down;
        if (to.Col < from.Col) return Direction.Left;
        return Direction.Right;
    }

    private static string GetHeadSymbol(Direction direction) => direction switch
    {
        Direction.Up => "▲",
        Direction.Down => "▼",
        Direction.Left => "◀",
        Direction.Right => "▶",
        _ => "▶"
    };

    private static Color LerpColor(Color from, Color to, float t) => new(
        from.Red + (to.Red - from.Red) * t,
        from.Green + (to.Green - from.Green) * t,
        from.Blue + (to.Blue - from.Blue) * t,
        from.Alpha + (to.Alpha - from.Alpha) * t);

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdateHud();
        UpdatePauseButton();
        Render();
#if WINDOWS
        AttachKeyboard();
#endif
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _timer.Stop();
#if WINDOWS
        DetachKeyboard();
#endif
    }

#if WINDOWS
    private void AttachKeyboard()
    {
        if (_nativeRoot is not null)
            return;

        var mauiWindow = Window ?? Application.Current?.Windows.FirstOrDefault();
        if (mauiWindow?.Handler?.PlatformView is Microsoft.UI.Xaml.Window nativeWindow &&
            nativeWindow.Content is Microsoft.UI.Xaml.UIElement root)
        {
            _nativeRoot = root;
            _nativeRoot.PreviewKeyDown += OnWindowsPreviewKeyDown;
        }
    }

    private void DetachKeyboard()
    {
        if (_nativeRoot is not null)
        {
            _nativeRoot.PreviewKeyDown -= OnWindowsPreviewKeyDown;
            _nativeRoot = null;
        }
    }

    private void OnWindowsPreviewKeyDown(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
    {
        if (e.Key is Windows.System.VirtualKey.Space
                  or Windows.System.VirtualKey.P
                  or Windows.System.VirtualKey.Escape)
        {
            e.Handled = true;
            TogglePause();
            return;
        }

        Direction? direction = e.Key switch
        {
            Windows.System.VirtualKey.W or Windows.System.VirtualKey.Up    => Direction.Up,
            Windows.System.VirtualKey.S or Windows.System.VirtualKey.Down  => Direction.Down,
            Windows.System.VirtualKey.A or Windows.System.VirtualKey.Left  => Direction.Left,
            Windows.System.VirtualKey.D or Windows.System.VirtualKey.Right => Direction.Right,
            _ => null
        };

        if (direction is not null)
        {
            e.Handled = true;
            HandleDirectionInput(direction.Value);
        }
    }
#endif
}