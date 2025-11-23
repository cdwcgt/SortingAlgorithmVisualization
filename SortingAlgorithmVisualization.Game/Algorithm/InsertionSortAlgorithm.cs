using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class InsertionSortAlgorithm : ISortAlgorithm
{
    public SortingAlgorithmTriangle Triangle { get; init; }

    public InsertionSortAlgorithm(SortingAlgorithmTriangle triangle)
    {
        Triangle = triangle;
    }

    public async Task Run()
    {
        var data = Triangle.Data;
        int n = data.Count;

        for (int i = 1; i < n; i++)
        {
            int j = i;

            // 向左移动到正确位置，通过不断 Swap(j, j-1)
            while (j > 0 && data[j - 1].Value > data[j].Value)
            {
                await Swap(j, j - 1);
                j--;
            }
        }
    }

    public Task<bool> Swap(int i, int j) => Triangle.Swap(i, j);
}
