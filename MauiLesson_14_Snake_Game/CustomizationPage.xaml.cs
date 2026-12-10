namespace MauiLesson_14_Snake_Game;

public partial class CustomizationPage : ContentPage
{
    private readonly List<Button> _snakeButtons = new();
    private readonly List<Button> _foodButtons = new();
    private readonly Label[] _previewCells = new Label[6];

    private static readonly Color EmptyCellBg = Color.FromArgb("#1A1A1A");
    private static readonly Color UnselectedBorder = Color.FromArgb("#333333");

    public CustomizationPage()
    {
        InitializeComponent();

        BuildPreview();
        BuildSnakePalette();
        BuildFoodPalette();
        RefreshSelection();
    }

    private void BuildPreview()
    {
        for (int i = 0; i < _previewCells.Length; i++)
        {
            var cell = new Label
            {
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
                FontAttributes = FontAttributes.Bold,
                Padding = 0,
                BackgroundColor = EmptyCellBg
            };

            _previewCells[i] = cell;
            PreviewGrid.Add(cell, i, 0);
        }
    }

    private void BuildSnakePalette()
    {
        for (int i = 0; i < GameCustomization.SnakeThemes.Count; i++)
        {
            int index = i;
            var theme = GameCustomization.SnakeThemes[i];

            var btn = new Button
            {
                BackgroundColor = theme.HeadBg,
                CornerRadius = 8,
                BorderWidth = 1,
                BorderColor = UnselectedBorder
            };

            btn.Clicked += (_, _) =>
            {
                GameCustomization.SelectedSnakeIndex = index;
                RefreshSelection();
            };

            _snakeButtons.Add(btn);
            SnakeColorsGrid.Add(btn, i % 3, i / 3);
        }
    }

    private void BuildFoodPalette()
    {
        for (int i = 0; i < GameCustomization.FoodThemes.Count; i++)
        {
            int index = i;
            var food = GameCustomization.FoodThemes[i];

            var btn = new Button
            {
                Text = "●",
                FontSize = 20,
                TextColor = food.Color,
                BackgroundColor = EmptyCellBg,
                CornerRadius = 8,
                BorderWidth = 1,
                BorderColor = UnselectedBorder
            };

            btn.Clicked += (_, _) =>
            {
                GameCustomization.SelectedFoodIndex = index;
                RefreshSelection();
            };

            _foodButtons.Add(btn);
            FoodColorsGrid.Add(btn, i % 3, i / 3);
        }
    }

    private void RefreshSelection()
    {
        int snakeIdx = GameCustomization.SelectedSnakeIndex;
        int foodIdx = GameCustomization.SelectedFoodIndex;

        for (int i = 0; i < _snakeButtons.Count; i++)
        {
            bool selected = i == snakeIdx;
            _snakeButtons[i].BorderColor = selected ? Colors.White : UnselectedBorder;
            _snakeButtons[i].BorderWidth = selected ? 3 : 1;
        }

        for (int i = 0; i < _foodButtons.Count; i++)
        {
            bool selected = i == foodIdx;
            _foodButtons[i].BorderColor = selected ? Colors.White : UnselectedBorder;
            _foodButtons[i].BorderWidth = selected ? 3 : 1;
        }

        var snake = GameCustomization.CurrentSnake;
        var food = GameCustomization.CurrentFood;

        SnakeColorTitle.Text = $"Цвет змейки: {snake.Name}";
        FoodColorTitle.Text = $"Цвет еды: {food.Name}";

        _previewCells[0].Text = "•";
        _previewCells[0].FontSize = 20;
        _previewCells[0].BackgroundColor = snake.BodyEndBg;
        _previewCells[0].TextColor = snake.BodyEndText;

        _previewCells[1].Text = "━";
        _previewCells[1].FontSize = 20;
        _previewCells[1].BackgroundColor = LerpColor(snake.BodyStartBg, snake.BodyEndBg, 0.5f);
        _previewCells[1].TextColor = LerpColor(snake.BodyStartText, snake.BodyEndText, 0.5f);

        _previewCells[2].Text = "━";
        _previewCells[2].FontSize = 20;
        _previewCells[2].BackgroundColor = snake.BodyStartBg;
        _previewCells[2].TextColor = snake.BodyStartText;

        _previewCells[3].Text = "▶";
        _previewCells[3].FontSize = 15;
        _previewCells[3].BackgroundColor = snake.HeadBg;
        _previewCells[3].TextColor = snake.HeadText;

        _previewCells[4].Text = string.Empty;
        _previewCells[4].BackgroundColor = EmptyCellBg;

        _previewCells[5].Text = "●";
        _previewCells[5].FontSize = 16;
        _previewCells[5].BackgroundColor = EmptyCellBg;
        _previewCells[5].TextColor = food.Color;
    }

    private static Color LerpColor(Color from, Color to, float t) => new(
        from.Red + (to.Red - from.Red) * t,
        from.Green + (to.Green - from.Green) * t,
        from.Blue + (to.Blue - from.Blue) * t,
        from.Alpha + (to.Alpha - from.Alpha) * t);

    private async void OnDoneClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}