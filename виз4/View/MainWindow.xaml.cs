using System.Windows;
using SortingComparison.ViewModel;

namespace SortingComparison.View;
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var model = new MainViewModel();
        DataContext = model;
        Closed += (_, _) => model.Cancel();
    }
}
