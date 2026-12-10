using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AvaloniaCalculator;

public partial class MainWindow : Window
{
    private Calculator _calc = new Calculator();
    public MainWindow()
    {
        InitializeComponent();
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
        } catch (Exception ex) {
            ResultText.Text = $"Ошибка: {ex.Message}";
        }
        
    }
}