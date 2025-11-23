using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class SelectionSortAlgorithm : ISortAlgorithm
{
    public SortingAlgorithmTriangle Triangle { get; init; }

    public SelectionSortAlgorithm(SortingAlgorithmTriangle triangle)
    {
        Triangle = triangle;
    }

    public async Task Run()
    {
        var data = Triangle.Data;
        int n = data.Count;

        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;

            for (int j = i + 1; j < n; j++)
            {
                if (data[j].Value < data[minIndex].Value)
                    minIndex = j;
            }

            if (minIndex != i)
                await Swap(i, minIndex);
        }
    }

    public Task<bool> Swap(int i, int j) => Triangle.Swap(i, j);
}
