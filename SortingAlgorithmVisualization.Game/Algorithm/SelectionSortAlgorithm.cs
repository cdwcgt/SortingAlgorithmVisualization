using System;
using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class SelectionSortAlgorithm : ISortAlgorithm
{
    public required int Length { get; init; }
    public required Func<int, int, Task<bool>> Swap { get; init; }
    public required Func<int, Task<int>> Read { get; init; }

    public async Task Run()
    {
        int n = Length;

        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;
            int minValue = await Read(minIndex);

            for (int j = i + 1; j < n; j++)
            {
                int currentValue = await Read(j);
                if (currentValue < minValue)
                {
                    minIndex = j;
                    minValue = currentValue;
                }
            }

            if (minIndex != i)
                await Swap(i, minIndex);
        }
    }
}
