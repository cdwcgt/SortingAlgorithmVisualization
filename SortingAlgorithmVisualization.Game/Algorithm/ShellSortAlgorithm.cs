using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class ShellSortAlgorithm : ISortAlgorithm
{
    public SortingAlgorithmTriangle Triangle { get; init; }

    public ShellSortAlgorithm(SortingAlgorithmTriangle triangle)
    {
        Triangle = triangle;
    }

    public async Task Run()
    {
        var data = Triangle.Data;
        int n = data.Count;

        for (int gap = n / 2; gap > 0; gap /= 2)
        {
            for (int i = gap; i < n; i++)
            {
                int j = i;
                while (j >= gap && data[j - gap].Value > data[j].Value)
                {
                    await Swap(j, j - gap);
                    j -= gap;
                }
            }
        }
    }

    public Task<bool> Swap(int i, int j) => Triangle.Swap(i, j);
}
