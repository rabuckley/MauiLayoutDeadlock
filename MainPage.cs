namespace MauiLayoutDeadlock;

public class MainPage : ContentPage
{
    public MainPage()
    {
        BindingContext = new { Count = 5 };

        var label = new Label
        {
            FontSize = 12,
            Margin = new Thickness(0, 0, 0, 4),
        };
        label.SetBinding(Label.TextProperty, "Count");

        Content = new Grid
        {
            RowDefinitions = { new RowDefinition { Height = GridLength.Auto } },
            Children =
            {
                new VerticalStackLayout
                {
                    Padding = new Thickness(0, 8, 0, 0),
                    Children = { label },
                },
            },
        };
    }
}
