using osu.Framework.iOS;
using SortingAlgorithmVisualization.Game;

namespace SortingAlgorithmVisualization.iOS
{
    /// <inheritdoc />
    public class AppDelegate : GameApplicationDelegate
    {
        /// <inheritdoc />
        protected override osu.Framework.Game CreateGame() => new SortingAlgorithmVisualizationGame();
    }
}
