namespace MauiLesson_14_Snake_Game;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnStartClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new GamePage());
    }

    private async void OnCustomizeClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new CustomizationPage());
    }
}