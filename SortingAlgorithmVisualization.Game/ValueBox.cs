using System;
using System.Collections.Specialized;
using osu.Framework.Allocation;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Shapes;

namespace SortingAlgorithmVisualization.Game;

public partial class ValueBox : Box
{
    [Resolved]
    private SortingAlgorithmTriangle valueManager { get; set; } = null!;

    public int Value { get; init; }
    public int Index => valueManager.Data.IndexOf(this);

    public ValueBox()
    {
    }

    public ValueBox(int value)
    {
        Value = value;
    }

    [BackgroundDependencyLoader]
    private void load()
    {
        RelativeSizeAxes = Axes.Y;
        Width = 1f;

        Anchor = Anchor.BottomLeft;
        Origin = Anchor.BottomLeft;

        valueManager.Data.BindCollectionChanged((_, arg) =>
        {
            if (arg.Action == NotifyCollectionChangedAction.Replace)
                return;

            float progress = GetProgress();
            Height = progress;
            Colour = Color4Extensions.FromHSV(200, 1 - progress, 1);
        }, true);
    }

    public float GetProgress() => Math.Min((float)Value / Math.Max(valueManager.Data.Count, 1), 1);

    public ColourInfo GetColor()
    {
        float progress = GetProgress();
        return Color4Extensions.FromHSV(200, 1 - progress, 1);
    }
}
