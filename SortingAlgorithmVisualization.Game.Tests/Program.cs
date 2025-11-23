using osu.Framework;
using osu.Framework.Platform;

namespace SortingAlgorithmVisualization.Game.Tests
{
    public static class Program
    {
        public static void Main()
        {
            using (GameHost host = Host.GetSuitableDesktopHost("visual-tests"))
            using (var game = new SortingAlgorithmVisualizationTestBrowser())
                host.Run(game);
        }
    }
}
