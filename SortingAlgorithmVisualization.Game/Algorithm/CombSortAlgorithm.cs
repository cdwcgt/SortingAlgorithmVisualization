using System;
using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class CombSortAlgorithm : ISortAlgorithm
{
    private const double shrinkFactor = 1.3;

    public required int Length { get; init; }
    public required Func<int, int, Task<bool>> Swap { get; init; }
    public required Func<int, Task<int>> Read { get; init; }

    public async Task Run()
    {
        int gap = Length;
        bool swapped = true;

        while (gap > 1 || swapped)
        {
            gap = (int)(gap / shrinkFactor);
            if (gap < 1)
                gap = 1;

            swapped = false;

            for (int i = 0; i + gap < Length; i++)
            {
                int j = i + gap;
                int leftValue = await Read(i);
                int rightValue = await Read(j);

                if (leftValue > rightValue)
                {
                    await Swap(i, j);
                    swapped = true;
                }
            }
        }
    }
}
