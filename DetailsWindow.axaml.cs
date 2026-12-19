using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Katalog;

public partial class DetailsWindow : Window
{
    public DetailsWindow()
    {
        InitializeComponent();
    }

    public DetailsWindow(string position)
    {
        InitializeComponent();

        var fields = position.Split(';');
        if (fields.Length >= 3)
        {
            TitleText.Text = $"Tytuł: {fields[0]}";
            YearText.Text = $"Rok wydania: {fields[1]}";
            RatingText.Text = $"Ocena: {fields[2]}";
        }
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();
}
