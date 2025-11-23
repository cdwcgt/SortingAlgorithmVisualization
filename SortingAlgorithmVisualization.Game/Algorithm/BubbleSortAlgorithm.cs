using System.Threading.Tasks;

namespace SortingAlgorithmVisualization.Game.Algorithm;

public class BubbleSortAlgorithm : ISortAlgorithm
{
    public SortingAlgorithmTriangle Triangle { get; init; }

    public BubbleSortAlgorithm(SortingAlgorithmTriangle triangle)
    {
        this.Triangle = triangle;
    }

    public async Task Run()
    {
        var data = Triangle.Data;
        int n = data.Count;

        // 冒泡排序
        for (int i = 0; i < n - 1; i++)
        {
            // 提前结束优化（不是必须）
            bool swapped = false;

            for (int j = 0; j < n - 1 - i; j++)
            {
                // 每次只能通过 Data 查看当前值
                if (data[j].Value > data[j + 1].Value)
                {
                    bool ok = await Swap(j, j + 1);
                    if (ok) swapped = true;
                }
            }

            if (!swapped)
                break;
        }
    }

    public async Task<bool> Swap(int index1, int index2)
    {
        return await Triangle.Swap(index1, index2);
    }
}
