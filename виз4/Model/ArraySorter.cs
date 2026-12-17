using System.Diagnostics;

namespace SortingComparison.Model;

public enum Algorithm { Bubble, Quick, Insertion, Heap }
public sealed record SortResult(int[] Values, long Comparisons, double Milliseconds);

// Один экземпляр соответствует серии запусков на одном исходном массиве.
public sealed class ArraySorter(int[] original, bool shared)
{
    private readonly object counterLock = new();
    private readonly object arrayLock = new();
    private readonly int[] common = (int[])original.Clone();
    private long total;

    public long TotalComparisons { get { lock (counterLock) return total; } }

    public SortResult Run(Algorithm algorithm, CancellationToken token, IProgress<int>? progress = null)
    {
        if (shared)
        {
            lock (arrayLock) return Measure(algorithm, common, token, progress);
        }
        return Measure(algorithm, (int[])original.Clone(), token, progress);
    }

    private SortResult Measure(Algorithm algorithm, int[] values, CancellationToken token,
                               IProgress<int>? progress)
    {
        var sort = new SortOperation(values, token, progress);
        var timer = Stopwatch.StartNew();
        sort.Execute(algorithm);
        timer.Stop();
        token.ThrowIfCancellationRequested();
        lock (counterLock) total += sort.Comparisons;
        return new SortResult((int[])values.Clone(), sort.Comparisons, timer.Elapsed.TotalMilliseconds);
    }
}
