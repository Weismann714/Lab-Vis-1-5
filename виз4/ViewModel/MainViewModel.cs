using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SortingComparison.Model;

namespace SortingComparison.ViewModel;

public partial class MainViewModel : ObservableObject
{
    private readonly SynchronizationContext ui;
    private readonly Stopwatch timer = new();
    private int[] original = [];
    private ArraySorter? sorter;
    private CancellationTokenSource? cancellation;
    private SemaphoreSlim? slots;
    private int active;
    private bool generating;
    public SortRow[] Rows { get; }
    public int[] Limits { get; } = [1, 2, 3, 4];
    public string[] Modes { get; } = ["Thread", "Task / async"];
    [ObservableProperty] private string arraySize = "5000";
    [ObservableProperty] private int workers = 4;
    [ObservableProperty] private string mode = "Thread";
    [ObservableProperty] private bool shared;
    [ObservableProperty] private string preview = "Сгенерируйте массив для сравнения.";
    [ObservableProperty] private string summary = "";
    public bool CanConfigure => active == 0 && !generating;

    public MainViewModel()
    {
        ui = SynchronizationContext.Current ?? new System.Windows.Threading.DispatcherSynchronizationContext();
        Rows = [Row(Algorithm.Bubble, "Пузырьковая"), Row(Algorithm.Quick, "Быстрая"),
                Row(Algorithm.Insertion, "Вставками"), Row(Algorithm.Heap, "Пирамидальная")];
    }

    private SortRow Row(Algorithm algorithm, string name) =>
        new(algorithm, name, RunAsync, () => original.Length > 0 && !generating && cancellation?.IsCancellationRequested != true);

    [RelayCommand(CanExecute = nameof(CanConfigure))]
    private async Task GenerateAsync()
    {
        generating = true;
        RefreshCommands();
        if (!int.TryParse(ArraySize, out int n) || n < 1 || n > 100000)
        {
            Preview = "Введите целое число от 1 до 100 000.";
            original = [];
        }
        else
        {
            original = await Task.Run(() => Enumerable.Range(0, n).Select(_ => Random.Shared.Next(1000)).ToArray());
            Preview = $"Исходный массив ({n} эл.)  ·  {Sample(original, 20)}";
        }
        ResetRows();
        Summary = "";
        generating = false;
        RefreshCommands();
    }

    private static string Sample(int[] data, int count) =>
        string.Join(", ", data.Take(count)) + (data.Length > count ? " …" : "");

    private void ResetRows()
    {
        foreach (var row in Rows) { row.Progress = 0; row.Result = "Готов к запуску"; }
    }

    private bool CanRunAll() => CanConfigure && original.Length > 0;

    [RelayCommand(CanExecute = nameof(CanRunAll))]
    private Task RunAllAsync() => Task.WhenAll(Rows.Select(row => row.StartCommand.ExecuteAsync(null)));

    private bool CanCancel() => active > 0 && cancellation?.IsCancellationRequested == false;

    [RelayCommand(CanExecute = nameof(CanCancel))]
    public void Cancel()
    {
        cancellation?.Cancel();
        RefreshCommands();
    }

    private async Task RunAsync(SortRow row)
    {
        if (active == 0)
        {
            cancellation = new CancellationTokenSource();
            slots = new SemaphoreSlim(Workers);
            sorter = new ArraySorter(original, Shared);
            ResetRows();
            timer.Restart();
        }
        active++;
        row.Progress = 0;
        row.Result = "В очереди";
        RefreshCommands();
        var token = cancellation!.Token;
        var gate = slots!;
        bool acquired = false;
        try
        {
            await gate.WaitAsync(token);
            acquired = true;
            row.Result = "Сортируется…";
            IProgress<int> progress = new Progress<int>(p => row.Progress = p);
            SortResult Work() => sorter!.Run(row.Algorithm, token, progress);
            var result = Mode == "Thread"
                ? await Execution.OnThread(Work, ui)
                : await Task.Run(Work, token);
            row.Progress = 100;
            row.Result = $"{result.Milliseconds:F2} мс  ·  {result.Comparisons:N0} сравн.\n{Sample(result.Values, 8)}";
        }
        catch (OperationCanceledException) { row.Result = "Отменено"; }
        catch (Exception ex) { row.Result = "Ошибка: " + ex.Message; }
        finally
        {
            if (acquired) gate.Release();
            active--;
            if (active == 0)
            {
                timer.Stop();
                slots!.Dispose();
                cancellation.Dispose();
                cancellation = null;
            }
            Summary = $"Сравнений в серии: {sorter!.TotalComparisons:N0}     Время серии: {timer.Elapsed.TotalMilliseconds:F2} мс";
            RefreshCommands();
        }
    }

    private void RefreshCommands()
    {
        OnPropertyChanged(nameof(CanConfigure));
        GenerateCommand.NotifyCanExecuteChanged();
        RunAllCommand.NotifyCanExecuteChanged();
        CancelCommand.NotifyCanExecuteChanged();
        foreach (var row in Rows) row.StartCommand.NotifyCanExecuteChanged();
    }
}
