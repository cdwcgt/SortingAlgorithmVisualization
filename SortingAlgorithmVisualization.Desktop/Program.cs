using osu.Framework.Platform;
using osu.Framework;
using SortingAlgorithmVisualization.Game;

namespace SortingAlgorithmVisualization.Desktop
{
    public static class Program
    {
        public static void Main()
        {
            using (GameHost host = Host.GetSuitableDesktopHost(@"SortingAlgorithmVisualization"))
            using (osu.Framework.Game game = new SortingAlgorithmVisualizationGame())
                host.Run(game);
        }
    }
}
