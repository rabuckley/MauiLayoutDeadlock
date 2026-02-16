namespace MauiLayoutDeadlock;

public partial class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new Shell
        {
            Items =
            {
                new ShellContent
                {
                    Title = "Home",
                    ContentTemplate = new DataTemplate(typeof(MainPage)),
                },
            },
        });
    }
}
