using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class QuickSortAlgorithm : ISortAlgorithm
{
    public SortingAlgorithmTriangle Triangle { get; init; }

    public QuickSortAlgorithm(SortingAlgorithmTriangle triangle)
    {
        Triangle = triangle;
    }

    public async Task Run()
    {
        var data = Triangle.Data;
        await QuickSort(0, data.Count - 1);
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
        var data = Triangle.Data;
        int pivotValue = data[right].Value;  // 使用右边作为 pivot
        int i = left;

        for (int j = left; j < right; j++)
        {
            if (data[j].Value <= pivotValue)
            {
                await Swap(i, j);
                i++;
            }
        }

        await Swap(i, right);
        return i;
    }

    public Task<bool> Swap(int i, int j) => Triangle.Swap(i, j);
}
