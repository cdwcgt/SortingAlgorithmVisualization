using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class CombSortAlgorithm : ISortAlgorithm
{
    private const double shrinkFactor = 1.3;

    public SortingAlgorithmTriangle Triangle { get; init; }

    public CombSortAlgorithm(SortingAlgorithmTriangle triangle)
    {
        Triangle = triangle;
    }

    public async Task Run()
    {
        var data = Triangle.Data;
        int gap = data.Count;
        bool swapped = true;

        while (gap > 1 || swapped)
        {
            gap = (int)(gap / shrinkFactor);
            if (gap < 1)
                gap = 1;

            swapped = false;

            for (int i = 0; i + gap < data.Count; i++)
            {
                int j = i + gap;
                if (data[i].Value > data[j].Value)
                {
                    await Swap(i, j);
                    swapped = true;
                }
            }
        }
    }

    public Task<bool> Swap(int i, int j) => Triangle.Swap(i, j);
}
