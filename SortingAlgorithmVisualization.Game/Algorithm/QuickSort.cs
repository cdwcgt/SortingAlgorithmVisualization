using System;
using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class QuickSortAlgorithm : ISortAlgorithm
{
    public required int Length { get; init; }
    public required Func<int, int, Task<bool>> Swap { get; init; }
    public required Func<int, Task<int>> Read { get; init; }

    public async Task Run()
    {
        if (Length <= 1)
            return;

        await QuickSort(0, Length - 1);
    }

    private async Task QuickSort(int left, int right)
    {
        if (left >= right)
            return;

        int pivotIndex = await Partition(left, right);

        await QuickSort(left, pivotIndex - 1);
        await QuickSort(pivotIndex + 1, right);
    }

    private async Task<int> Partition(int left, int right)
    {
        int pivotValue = await Read(right);  // 使用右边作为 pivot
        int i = left;

        for (int j = left; j < right; j++)
        {
            int currentValue = await Read(j);
            if (currentValue <= pivotValue)
            {
                await Swap(i, j);
                i++;
            }
        }

        await Swap(i, right);
        return i;
    }
}
