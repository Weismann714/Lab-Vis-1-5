using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SortingComparison.Model;

namespace SortingComparison.ViewModel;

public partial class SortRow : ObservableObject
{
    public Algorithm Algorithm { get; }
    public string Name { get; }
    public IAsyncRelayCommand StartCommand { get; }
    [ObservableProperty] private int progress;
    [ObservableProperty] private string result = "Готов к запуску";

    public SortRow(Algorithm algorithm, string name, Func<SortRow, Task> run, Func<bool> enabled)
    {
        Algorithm = algorithm;
        Name = name;
        StartCommand = new AsyncRelayCommand(() => run(this), enabled);
    }
}
