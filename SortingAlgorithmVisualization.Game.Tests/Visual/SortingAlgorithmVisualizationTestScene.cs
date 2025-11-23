using osu.Framework.Testing;

namespace SortingAlgorithmVisualization.Game.Tests.Visual
{
    public abstract partial class SortingAlgorithmVisualizationTestScene : TestScene
    {
        protected override ITestSceneTestRunner CreateRunner() => new SortingAlgorithmVisualizationTestSceneTestRunner();

        private partial class SortingAlgorithmVisualizationTestSceneTestRunner : SortingAlgorithmVisualizationGameBase, ITestSceneTestRunner
        {
            private TestSceneTestRunner.TestRunner runner;

            protected override void LoadAsyncComplete()
            {
                base.LoadAsyncComplete();
                Add(runner = new TestSceneTestRunner.TestRunner());
            }

            public void RunTestBlocking(TestScene test) => runner.RunTestBlocking(test);
        }
    }
}
