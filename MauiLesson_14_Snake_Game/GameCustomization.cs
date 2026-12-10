namespace MauiLesson_14_Snake_Game;

public record SnakeTheme(
    string Name,
    Color HeadBg,
    Color HeadText,
    Color BodyStartBg,
    Color BodyEndBg,
    Color BodyStartText,
    Color BodyEndText,
    Color ButtonActiveBg);

public record FoodTheme(string Name, Color Color);

public static class GameCustomization
{
    private const string SnakeThemeKey = "SnakeThemeIndex";
    private const string FoodThemeKey = "FoodThemeIndex";

    public static readonly IReadOnlyList<SnakeTheme> SnakeThemes =
    [
        new("Зелёный",
            Color.FromArgb("#4CAF50"), Colors.White,
            Color.FromArgb("#3D9942"), Color.FromArgb("#164A3B"),
            Colors.White, Color.FromArgb("#6EA88F"),
            Color.FromArgb("#3D5A40")),

        new("Синий",
            Color.FromArgb("#29B6F6"), Colors.White,
            Color.FromArgb("#0288D1"), Color.FromArgb("#123C59"),
            Colors.White, Color.FromArgb("#7AB8D9"),
            Color.FromArgb("#1F4B66")),

        new("Фиолетовый",
            Color.FromArgb("#AB47BC"), Colors.White,
            Color.FromArgb("#8E24AA"), Color.FromArgb("#3D1A54"),
            Colors.White, Color.FromArgb("#B388CE"),
            Color.FromArgb("#4A2B5C")),

        new("Оранжевый",
            Color.FromArgb("#FFA726"), Colors.White,
            Color.FromArgb("#EF6C00"), Color.FromArgb("#5C2A0D"),
            Colors.White, Color.FromArgb("#D49C72"),
            Color.FromArgb("#5C3B1E")),

        new("Красный",
            Color.FromArgb("#EF5350"), Colors.White,
            Color.FromArgb("#C62828"), Color.FromArgb("#541515"),
            Colors.White, Color.FromArgb("#C97A7A"),
            Color.FromArgb("#592525")),

        new("Белый",
            Color.FromArgb("#E0E0E0"), Color.FromArgb("#121212"),
            Color.FromArgb("#9E9E9E"), Color.FromArgb("#383838"),
            Color.FromArgb("#121212"), Color.FromArgb("#A0A0A0"),
            Color.FromArgb("#4A4A4A"))
    ];

    public static readonly IReadOnlyList<FoodTheme> FoodThemes =
    [
        new("Жёлтый",    Color.FromArgb("#FFD54F")),
        new("Красный",   Color.FromArgb("#FF5252")),
        new("Голубой",   Color.FromArgb("#40C4FF")),
        new("Розовый",   Color.FromArgb("#FF80AB")),
        new("Салатовый", Color.FromArgb("#B2FF59")),
        new("Белый",     Color.FromArgb("#FFFFFF"))
    ];

    public static int SelectedSnakeIndex
    {
        get => Math.Clamp(Preferences.Default.Get(SnakeThemeKey, 0), 0, SnakeThemes.Count - 1);
        set => Preferences.Default.Set(SnakeThemeKey, Math.Clamp(value, 0, SnakeThemes.Count - 1));
    }

    public static int SelectedFoodIndex
    {
        get => Math.Clamp(Preferences.Default.Get(FoodThemeKey, 0), 0, FoodThemes.Count - 1);
        set => Preferences.Default.Set(FoodThemeKey, Math.Clamp(value, 0, FoodThemes.Count - 1));
    }

    public static SnakeTheme CurrentSnake => SnakeThemes[SelectedSnakeIndex];
    public static FoodTheme CurrentFood => FoodThemes[SelectedFoodIndex];
}