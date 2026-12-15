using PaintBrush.Painting;

using UnityEngine;

using Xunit;

namespace PaintBrush.Tests;

public class PaintColorTests
{
    [Theory]
    [InlineData(255, 128, 1, 255)]
    [InlineData(0, 0, 0, 1)]
    [InlineData(12, 34, 56, 78)]
    public void APaintSavedOnAPieceReadsBackTheSame(byte r, byte g, byte b, byte strength)
    {
        PaintColor paint = new(r, g, b, strength);

        Assert.Equal(paint, PaintColor.Unpack(paint.Pack()));
        Assert.Equal((r, g, b), (PaintColor.Unpack(paint.Pack()).R, PaintColor.Unpack(paint.Pack()).G, PaintColor.Unpack(paint.Pack()).B));
    }

    [Fact]
    public void NoStrengthIsNoPaintWhateverTheColour()
    {
        Assert.Equal(0, new PaintColor(200, 10, 10, 0).Pack());
        Assert.True(PaintColor.Unpack(0).IsNone);
        Assert.Equal(PaintColor.None, new PaintColor(200, 10, 10, 0));
    }

    [Theory]
    [InlineData(-5, 0)]
    [InlineData(0, 0)]
    [InlineData(1, 3)]
    [InlineData(100, 255)]
    [InlineData(150, 255)]
    public void StrengthIsAPercentage(int percent, byte strength)
    {
        Assert.Equal(strength, PaintColor.FromPercent(new Color32(200, 10, 10, 255), percent).Strength);
    }
}
