using System;
using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class BubbleSortAlgorithm : ISortAlgorithm
{
    public required int Length { get; init; }
    public required Func<int, int, Task<bool>> Swap { get; init; }
    public required Func<int, Task<int>> Read { get; init; }

    public async Task Run()
    {
        int n = Length;

        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false;

            for (int j = 0; j < n - 1 - i; j++)
            {
                int a = await Read(j);
                int b = await Read(j + 1);

                if (a > b)
                {
                    bool ok = await Swap(j, j + 1);
                    if (ok) swapped = true;
                }
            }

            if (!swapped)
                break;
        }
    }
}
