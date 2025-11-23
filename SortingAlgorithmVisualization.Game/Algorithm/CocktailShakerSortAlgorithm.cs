using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class CocktailShakerSortAlgorithm : ISortAlgorithm
{
    public SortingAlgorithmTriangle Triangle { get; init; }

    public CocktailShakerSortAlgorithm(SortingAlgorithmTriangle triangle)
    {
        Triangle = triangle;
    }

    public async Task Run()
    {
        var data = Triangle.Data;
        bool swapped = true;
        int start = 0;
        int end = data.Count - 1;

        while (swapped)
        {
            swapped = false;

            for (int i = start; i < end; i++)
            {
                if (data[i].Value > data[i + 1].Value)
                {
                    await Swap(i, i + 1);
                    swapped = true;
                }
            }

            if (!swapped)
                break;

            swapped = false;
            end--;

            for (int i = end; i > start; i--)
            {
                if (data[i - 1].Value > data[i].Value)
                {
                    await Swap(i - 1, i);
                    swapped = true;
                }
            }

            start++;
        }
    }

    public Task<bool> Swap(int i, int j) => Triangle.Swap(i, j);
}
