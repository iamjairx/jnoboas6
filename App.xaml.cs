using jnoboas6.Views;

namespace jnoboas6;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var navPage = new NavigationPage(new vEstudiante())
        {
            BarBackgroundColor = Color.FromArgb("#2196F3"),
            BarTextColor = Colors.White
        };

        var window = new Window(navPage);
        window.Title = "jnoboas6";
        window.Width = 800;
        window.Height = 600;
        return window;
    }
}
