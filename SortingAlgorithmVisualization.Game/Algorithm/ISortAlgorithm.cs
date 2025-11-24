using System;
using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public interface ISortAlgorithm
{
    int Length { get; init; }
    Task Run();
    Func<int, int, Task<bool>> Swap { get; init; }
    Func<int, Task<int>> Read { get; init; }
}
