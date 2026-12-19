using System;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Katalog;

public partial class AddWindow : Window
{
    private readonly string dataPath;

    public AddWindow()
    {
        InitializeComponent();
        dataPath = Path.Combine(Environment.CurrentDirectory, "dane", "pozycje.txt");
    }

    public AddWindow(string dataPath)
    {
        InitializeComponent();
        this.dataPath = dataPath;
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        var title = TitleBox.Text?.Trim();
        var year = YearBox.Text?.Trim();
        var rating = RatingBox.Text?.Trim();

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(year) || string.IsNullOrWhiteSpace(rating))
        {
            StatusText.Text = "Wypełnij wszystkie pola.";
            return;
        }

        try
        {
            File.AppendAllText(dataPath, $"{title};{year};{rating}{Environment.NewLine}", new UTF8Encoding(false));
            StatusText.Text = "Zapisano";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Nie udało się zapisać: {ex.Message}";
        }
    }
}
