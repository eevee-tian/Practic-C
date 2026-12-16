using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AvaloniaCalculator;

public partial class MainWindow : Window
{
    private Calculator _calc = new Calculator();
    private HistoryStorage _storage = new HistoryStorage();
    public MainWindow()
    {
        InitializeComponent();
        foreach (string item in _storage.LoadHistory())
        {
            HistoryList.Items.Add(item);
        }
    }
    private void OnCalculateClick(object? sender, RoutedEventArgs e)
    {
        string input = Inputbox.Text;
            if (string.IsNullOrWhiteSpace(input)) return;
        try {
            double answer = _calc.Calculate(input);
            string result = $"{input} = {answer}";
            ResultText.Text = result;
            HistoryList.Items.Add(result);
            _storage.SaveRecord(result);
        } 
        catch (Exception ex) {
            ResultText.Text = $"Ошибка: {ex.Message}";
        }
        
    }
}