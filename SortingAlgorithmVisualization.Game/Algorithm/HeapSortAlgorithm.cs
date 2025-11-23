using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class HeapSortAlgorithm : ISortAlgorithm
{
    public SortingAlgorithmTriangle Triangle { get; init; }

    public HeapSortAlgorithm(SortingAlgorithmTriangle triangle)
    {
        Triangle = triangle;
    }

    public async Task Run()
    {
        var data = Triangle.Data;
        int n = data.Count;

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
        var data = Triangle.Data;

        int largest = root;
        int left = root * 2 + 1;
        int right = root * 2 + 2;

        if (left < size && data[left].Value > data[largest].Value)
            largest = left;

        if (right < size && data[right].Value > data[largest].Value)
            largest = right;

        if (largest != root)
        {
            await Swap(root, largest);
            await Heapify(size, largest);
        }
    }

    public Task<bool> Swap(int i, int j) => Triangle.Swap(i, j);
}
