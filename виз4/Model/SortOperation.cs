namespace SortingComparison.Model;

internal sealed class SortOperation(int[] values, CancellationToken token, IProgress<int>? progress)
{
    public long Comparisons { get; private set; }
    private int lastPercent = -1;

    private int Compare(int left, int right)
    {
        if ((++Comparisons & 1023) == 0) token.ThrowIfCancellationRequested();
        return left.CompareTo(right);
    }

    private void Step(int done, int count)
    {
        token.ThrowIfCancellationRequested();
        int percent = 100 * done / Math.Max(1, count);
        if (percent == lastPercent) return;
        lastPercent = percent;
        progress?.Report(percent);
    }

    private void Swap(int i, int j) => (values[i], values[j]) = (values[j], values[i]);

    public void Execute(Algorithm algorithm)
    {
        token.ThrowIfCancellationRequested();
        switch (algorithm)
        {
            case Algorithm.Bubble: Bubble(); break;
            case Algorithm.Quick: Quick(); break;
            case Algorithm.Insertion: Insertion(); break;
            case Algorithm.Heap: Heap(); break;
            default: throw new ArgumentOutOfRangeException(nameof(algorithm));
        }
        Step(1, 1);
    }

    private void Bubble()
    {
        for (int end = values.Length - 1; end > 0; end--)
        {
            bool changed = false;
            for (int i = 0; i < end; i++)
            {
                if (Compare(values[i], values[i + 1]) <= 0) continue;
                Swap(i, i + 1);
                changed = true;
            }
            Step(values.Length - end, values.Length - 1);
            if (!changed) break;
        }
    }

    private void Insertion()
    {
        for (int i = 1; i < values.Length; i++)
        {
            int key = values[i], j = i - 1;
            while (j >= 0 && Compare(values[j], key) > 0)
            {
                values[j + 1] = values[j];
                j--;
            }
            values[j + 1] = key;
            Step(i, values.Length - 1);
        }
    }

    private void Quick()
    {
        var pending = new Stack<(int Left, int Right)>();
        pending.Push((0, values.Length - 1));
        int settled = 0;
        while (pending.TryPop(out var range))
        {
            var (left, right) = range;
            if (left > right) continue;
            int i = left, j = right, pivot = values[left + (right - left) / 2];
            while (i <= j)
            {
                while (Compare(values[i], pivot) < 0) i++;
                while (Compare(values[j], pivot) > 0) j--;
                if (i <= j) Swap(i++, j--);
            }
            if (left <= j) pending.Push((left, j));
            if (i <= right) pending.Push((i, right));
            settled += i - j - 1;
            Step(settled, values.Length);
        }
    }

    private void Heap()
    {
        for (int i = values.Length / 2 - 1; i >= 0; i--)
            SiftDown(i, values.Length);
        for (int end = values.Length - 1; end > 0; end--)
        {
            Swap(0, end);
            SiftDown(0, end);
            Step(values.Length - end, values.Length - 1);
        }
    }

    private void SiftDown(int root, int length)
    {
        while (2 * root + 1 < length)
        {
            int child = 2 * root + 1;
            if (child + 1 < length && Compare(values[child], values[child + 1]) < 0) child++;
            if (Compare(values[root], values[child]) >= 0) break;
            Swap(root, child);
            root = child;
        }
    }
}
