using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Utils;
using SortingAlgorithmVisualization.Game.Algorithm;
using Color4 = osuTK.Graphics.Color4;

namespace SortingAlgorithmVisualization.Game;

[Cached]
public partial class SortingAlgorithmTriangle : CompositeDrawable
{
    private readonly Container triangleContainer;
    private readonly SpriteText swapCountText;
    private readonly SpriteText readCountText;
    private int swapCount;
    private int readCount;

    public SortingAlgorithmTriangle()
    {
        Padding = new MarginPadding(30);

        AddInternal(new FillFlowContainer
        {
            Anchor = Anchor.TopLeft,
            Origin = Anchor.TopLeft,
            AutoSizeAxes = Axes.Both,
            Direction = FillDirection.Vertical,
            Children = new Drawable[]
            {
                readCountText = new SpriteText
                {
                    Anchor = Anchor.TopLeft,
                    Origin = Anchor.TopLeft,
                    Font = FontUsage.Default.With(size: 20),
                },
                swapCountText = new SpriteText
                {
                    Anchor = Anchor.TopLeft,
                    Origin = Anchor.TopLeft,
                    Font = FontUsage.Default.With(size: 20),
                }
            }
        });
        AddInternal(triangleContainer = new Container
        {
            Anchor = Anchor.Centre,
            Origin = Anchor.Centre,
            RelativeSizeAxes = Axes.Y,
        });
    }

    protected override void LoadComplete()
    {
        setData(1000);
        updateLayout();

        Scheduler.AddDelayed(() =>
        {
            var algorithm = new BubbleSortAlgorithm
            {
                Read = Read,
                Swap = Swap,
                Length = Data.Count
            };
            Task.Run(() => algorithm.Run());
        }, 5_000);
    }

    protected override void Update()
    {
        base.Update();

        swapCountText.Text = $"Swap count: {swapCount}";
        readCountText.Text = $"Read count: {readCount}";
    }

    private void setData(int count)
    {
        triangleContainer.Clear();
        Data.Clear();
        swapCount = 0;

        int[] seeding = Enumerable.Range(1, count).OrderBy(_ => RNG.Next()).ToArray();

        foreach (var value in seeding)
        {
            var box = new ValueBox(value);
            Data.Add(box);
            triangleContainer.Add(box);
        }
    }

    private void updateLayout()
    {
        triangleContainer.Width = Data.Count;

        foreach (var value in Data.ToArray())
        {
            value.X = value.Index;
        }
    }

    public BindableList<ValueBox> Data { get; } = new BindableList<ValueBox>();

    public async Task<bool> Swap(int index1, int index2)
    {
        if (Data.Count < Math.Max(index1, index2))
        {
            return false;
        }

        (Data[index1], Data[index2]) = (Data[index2], Data[index1]);
        Scheduler.Add(() => Data[index1].FadeColour(Color4.Yellow).FadeColour(Data[index1].GetColor(), 500));
        Scheduler.Add(() => Data[index2].FadeColour(Color4.Yellow).FadeColour(Data[index2].GetColor(), 500));
        //(Data[index1].X, Data[index2].X) = (Data[index2].X, Data[index1].X);
        Scheduler.AddOnce(updateLayout);

        Interlocked.Increment(ref swapCount);

        await Task.Delay(1000 / 240);

        return true;
    }

    public async Task<int> Read(int index)
    {
        var value = Data[index];
        Scheduler.Add(() => value.FadeColour(Color4.Red).FadeColour(value.GetColor(), 500));

        Interlocked.Increment(ref readCount);

        await Task.Delay(1000 / 240);

        return value.Value;
    }
}
