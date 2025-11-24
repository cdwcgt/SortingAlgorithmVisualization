using System;
using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class InsertionSortAlgorithm : ISortAlgorithm
{
    public required int Length { get; init; }
    public required Func<int, int, Task<bool>> Swap { get; init; }
    public required Func<int, Task<int>> Read { get; init; }

    public async Task Run()
    {
        int n = Length;

        for (int i = 1; i < n; i++)
        {
            int j = i;
            while (j > 0)
            {
                int leftValue = await Read(j - 1);
                int rightValue = await Read(j);

                if (leftValue <= rightValue)
                    break;

                await Swap(j, j - 1);
                j--;
            }
        }
    }
}
