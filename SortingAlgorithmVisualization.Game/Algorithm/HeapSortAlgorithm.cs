using System;
using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class HeapSortAlgorithm : ISortAlgorithm
{
    public required int Length { get; init; }
    public required Func<int, int, Task<bool>> Swap { get; init; }
    public required Func<int, Task<int>> Read { get; init; }

    public async Task Run()
    {
        int n = Length;
        if (n <= 1)
            return;

        // 建堆
        for (int i = n / 2 - 1; i >= 0; i--)
            await Heapify(n, i);

        // 逐个取出根（最大值），放到末尾
        for (int i = n - 1; i > 0; i--)
        {
            await Swap(0, i);
            await Heapify(i, 0);
        }
    }

    private async Task Heapify(int size, int root)
    {
        int largest = root;
        int left = root * 2 + 1;
        int right = root * 2 + 2;
        int largestValue = await Read(largest);

        if (left < size)
        {
            int leftValue = await Read(left);
            if (leftValue > largestValue)
            {
                largest = left;
                largestValue = leftValue;
            }
        }

        if (right < size)
        {
            int rightValue = await Read(right);
            if (rightValue > largestValue)
            {
                largest = right;
                largestValue = rightValue;
            }
        }

        if (largest != root)
        {
            await Swap(root, largest);
            await Heapify(size, largest);
        }
    }
}
