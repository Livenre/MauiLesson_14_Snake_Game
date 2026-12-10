using Microsoft.Extensions.DependencyInjection;

namespace MauiLesson_14_Snake_Game;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell())
        {
            Title = "Змейка",
            Width = 450,
            Height = 780,
            MinimumWidth = 420,
            MinimumHeight = 740
        };

        return window;
    }
}