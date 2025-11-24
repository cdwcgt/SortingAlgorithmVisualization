using System;
using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class ShellSortAlgorithm : ISortAlgorithm
{
    public required int Length { get; init; }
    public required Func<int, int, Task<bool>> Swap { get; init; }
    public required Func<int, Task<int>> Read { get; init; }

    public async Task Run()
    {
        int n = Length;

        for (int gap = n / 2; gap > 0; gap /= 2)
        {
            for (int i = gap; i < n; i++)
            {
                int j = i;
                while (j >= gap)
                {
                    int leftValue = await Read(j - gap);
                    int rightValue = await Read(j);

                    if (leftValue <= rightValue)
                        break;

                    await Swap(j, j - gap);
                    j -= gap;
                }
            }
        }
    }
}
