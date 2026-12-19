using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Katalog;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        LoadPositions();
    }

    private void LoadPositions()
    {
        PositionList.Items.Clear();
        foreach (var line in ReadLines())
        {
            var fields = line.Split(';');
            if (fields.Length >= 3)
                PositionList.Items.Add($"{fields[0]} ({fields[1]}), ocena: {fields[2]}");
        }
    }

    private string[] ReadLines()
        => File.Exists(DataPath()) ? File.ReadAllLines(DataPath()) : Array.Empty<string>();

    private static string DataPath()
        => Path.Combine(Environment.CurrentDirectory, "dane", "pozycje.txt");

    private async void OnDetailsClick(object? sender, RoutedEventArgs e)
    {
        if (PositionList.SelectedIndex < 0)
            return;

        var lines = ReadLines();
        if (PositionList.SelectedIndex >= lines.Length)
            return;

        await new DetailsWindow(lines[PositionList.SelectedIndex]).ShowDialog(this);
    }

    private async void OnAddClick(object? sender, RoutedEventArgs e)
    {
        await new AddWindow(DataPath()).ShowDialog(this);
        LoadPositions();
    }

    private void OnCountClick(object? sender, RoutedEventArgs e)
    {
        var lines = File.ReadAllLines(DataPath());
        CountText.Text = $"Pozycji w pliku: {lines.Length}";
    }
}
