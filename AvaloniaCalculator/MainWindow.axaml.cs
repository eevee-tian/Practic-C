using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AvaloniaCalculator;

public partial class MainWindow : Window
{
    MainWindow: private Calculator _calc = new Calculator();
    public MainWindow()
    {
        InitializeComponent();
    }
    private void OnCalculateClick(object? sender, RoutedEventArgs e)
    {
        
    }
}