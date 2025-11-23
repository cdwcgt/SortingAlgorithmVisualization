using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public interface ISortAlgorithm
{
    SortingAlgorithmTriangle Triangle { init; }
    Task Run();
    Task<bool> Swap(int index1, int index2);
}
