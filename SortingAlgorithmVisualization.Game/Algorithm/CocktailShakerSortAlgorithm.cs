using System;
using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class CocktailShakerSortAlgorithm : ISortAlgorithm
{
    public required int Length { get; init; }
    public required Func<int, int, Task<bool>> Swap { get; init; }
    public required Func<int, Task<int>> Read { get; init; }

    public async Task Run()
    {
        if (Length <= 1)
            return;

        bool swapped = true;
        int start = 0;
        int end = Length - 1;

        while (swapped)
        {
            swapped = false;

            for (int i = start; i < end; i++)
            {
                int leftValue = await Read(i);
                int rightValue = await Read(i + 1);

                if (leftValue > rightValue)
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
                int leftValue = await Read(i - 1);
                int rightValue = await Read(i);

                if (leftValue > rightValue)
                {
                    await Swap(i - 1, i);
                    swapped = true;
                }
            }

            start++;
        }
    }
}
