namespace SortingComparison.Model;

public static class Execution
{
    // Сообщаем WPF о завершении выделенного потока через его UI-контекст.
    public static Task<SortResult> OnThread(Func<SortResult> work, SynchronizationContext ui)
    {
        var done = new TaskCompletionSource<SortResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                var result = work();
                ui.Post(_ => done.TrySetResult(result), null);
            }
            catch (OperationCanceledException ex)
            {
                ui.Post(_ => done.TrySetCanceled(ex.CancellationToken), null);
            }
            catch (Exception ex)
            {
                ui.Post(_ => done.TrySetException(ex), null);
            }
        }) { IsBackground = true, Name = "Сортировка" };
        thread.Start();
        return done.Task;
    }
}
