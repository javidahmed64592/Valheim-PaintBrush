using System.Collections.Generic;
using System.IO;
using System.Linq;

using PaintBrush.Brush;
using PaintBrush.Palettes;

using UnityEngine;

using Xunit;

namespace PaintBrush.Tests;

public class PaletteTests
{
    private static readonly Color32 Red = new(200, 10, 10, 255);
    private static readonly Color32 Green = new(10, 200, 10, 255);

    public PaletteTests()
    {
        File.Delete(PaletteLibrary.FilePath);
        PaletteLibrary.Load();
    }

    [Fact]
    public void ACodeReadsBackAsTheSamePalette()
    {
        Palette palette = new("Ban:ners");
        palette.Colors[0] = Red;
        palette.Colors[3] = Green;

        string code = PaletteCode.Encode(palette);

        Assert.Equal("PB1:Banners:C80A0A,,,0AC80A", code);
        Assert.True(PaletteCode.TryDecode(" `" + code.ToLowerInvariant() + "` ", out Palette read));
        Assert.Equal("banners", read.Name);
        Assert.Equal(palette.Colors, read.Colors);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("hello")]
    [InlineData("PB1:Banners")]
    [InlineData("PB1:Banners:")]
    [InlineData("PB1:Banners:C80A0A,oops")]
    [InlineData("PB2:Banners:C80A0A")]
    public void OtherTextIsNotACode(string text)
    {
        Assert.False(PaletteCode.TryDecode(text, out _));
    }

    [Theory]
    [InlineData("#C80A0A", true)]
    [InlineData(" c80a0a ", true)]
    [InlineData("C80A0", false)]
    [InlineData("C80A0G", false)]
    [InlineData(null, false)]
    public void HexColoursAreSixDigitsWithOrWithoutTheHash(string text, bool valid)
    {
        Assert.Equal(valid, BrushState.TryParseHex(text, out Color32 color));
        Assert.Equal(valid ? Red : default, color);
    }

    [Fact]
    public void EveryStarterPaletteIsFullAndCanNotBeChanged()
    {
        Assert.All(StarterPalettes.Create(), palette =>
        {
            Assert.False(palette.Editable);
            Assert.DoesNotContain(null, palette.Colors);
        });
        Assert.False(PaletteLibrary.Place(0, Red));
        Assert.False(PaletteLibrary.Clear(0));
        Assert.False(PaletteLibrary.SetLocked(PaletteLibrary.Active, false));
    }

    [Fact]
    public void ThePlayersPalettesAreSavedAndReadBack()
    {
        Palette mine = PaletteLibrary.Add(new Palette("Mine"));
        Assert.True(PaletteLibrary.Place(2, Red));
        Assert.True(PaletteLibrary.SetLocked(mine, true));

        PaletteLibrary.Load();

        Assert.NotSame(mine, PaletteLibrary.Active);
        Assert.Equal("Mine", PaletteLibrary.Active.Name);
        Assert.True(PaletteLibrary.Active.Locked);
        Assert.Equal(Red, PaletteLibrary.Active.Colors[2]);
        Assert.Equal(1, PaletteLibrary.Active.Colors.Count(color => color.HasValue));
        Assert.Equal(1 + StarterPalettes.Create().Count(), PaletteLibrary.Palettes.Count);
    }

    [Fact]
    public void AFileThatCanNotBeReadIsKept()
    {
        File.WriteAllText(PaletteLibrary.FilePath, "{ \"Palettes\": [ oops");

        PaletteLibrary.Load();

        Assert.All(PaletteLibrary.Palettes, palette => Assert.True(palette.IsBuiltIn));
        Assert.Contains("oops", File.ReadAllText(PaletteLibrary.FilePath + ".bad"));
    }

    [Fact]
    public void AColourAlreadyInThePaletteMovesInsteadOfBeingSavedTwice()
    {
        _ = PaletteLibrary.Add(new Palette("Mine"));
        _ = PaletteLibrary.Place(0, Red);
        _ = PaletteLibrary.Place(1, Green);

        // One step off, as a colour is after going through hue, saturation and value and back.
        Assert.True(PaletteLibrary.Place(1, new Color32(201, 10, 9, 255)));

        Assert.Equal([Green, Red], PaletteLibrary.Active.Colors.Take(2).Select(color => color.Value));
    }

    [Fact]
    public void ALockedPaletteCanNotBeChangedOrDeleted()
    {
        Palette mine = PaletteLibrary.Add(new Palette("Mine"));
        _ = PaletteLibrary.SetLocked(mine, true);

        Assert.False(PaletteLibrary.Place(0, Red));
        Assert.False(PaletteLibrary.Swap(0, 1));
        PaletteLibrary.Rename(mine, "Other");
        PaletteLibrary.Delete();

        Assert.Same(mine, PaletteLibrary.Active);
        Assert.Equal("Mine", mine.Name);
    }

    [Fact]
    public void ATakenNameGetsANumberAndStaysWithinTheLimit()
    {
        string longName = new('a', PaletteLibrary.NameLimit + 5);
        List<string> names =
        [
            PaletteLibrary.Add(new Palette("Mine")).Name,
            PaletteLibrary.Add(new Palette("mine")).Name,
            PaletteLibrary.Add(new Palette(" \n")).Name,
            PaletteLibrary.Add(new Palette(longName)).Name,
            PaletteLibrary.Add(new Palette(longName)).Name,
        ];

        Assert.Equal(
            ["Mine", "mine 2", "Palette", new string('a', PaletteLibrary.NameLimit), new string('a', PaletteLibrary.NameLimit - 2) + " 2"],
            names);
    }

    [Fact]
    public void PlayersPalettesComeBeforeTheStarters()
    {
        _ = PaletteLibrary.Add(new Palette("First"));
        _ = PaletteLibrary.Add(new Palette("Second"));
        Assert.True(PaletteLibrary.Select("vivid"));
        _ = PaletteLibrary.Add(new Palette("Third"));

        Assert.Equal(["First", "Second", "Third"], PaletteLibrary.Palettes.TakeWhile(palette => !palette.IsBuiltIn).Select(palette => palette.Name));

        PaletteLibrary.Cycle(-3);
        Assert.Equal("Vivid", PaletteLibrary.Active.Name);
        Assert.False(PaletteLibrary.Select("Missing"));
    }
}
