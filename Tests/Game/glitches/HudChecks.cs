using Engine.Actors;
using Engine.Configuration;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Game.Data;
using Game.Settings;
using Godot;
using Rebirth.Shared;

namespace Game.Tests.Glitches;

/// <summary>
/// The HUD's counts: VARIA's max ammo display (#3031) widens a two-digit count to three from a hundred. Off the strip
/// its pictures are copies of their own; its figures and words are text on it and off it (#5395), off it over a dark edge.
/// </summary>
public sealed class HudChecks
{
    /// <summary>A count written in two figures, and in three at most, takes two up to 99 and three from 100 on, even past 999; one written in three always takes three.</summary>
    [Check]
    public void MaxAmmoCountsWidenToThreeDigitsFromAHundred()
    {
        Expect.Equal(2, Hud.DigitsShown(0, 2, 3));
        Expect.Equal(2, Hud.DigitsShown(99, 2, 3));
        Expect.Equal(3, Hud.DigitsShown(100, 2, 3));
        Expect.Equal(3, Hud.DigitsShown(230, 3, 3));
        Expect.Equal(3, Hud.DigitsShown(1000, 2, 3));
    }

    /// <summary>Every picture of the strip's that the HUD draws has its copy for where there is no strip.</summary>
    [Check]
    public void EveryPictureOfTheStripsHasItsCopyOffIt()
    {
        Engine.Content.ContentLibrary content = Engine.Content.ContentLibrary.ForProject();
        HudStylesData styles = Hud.StylesOf(content);
        Expect.True(styles.Pictures.Count > 0, "there are copies");
        foreach ((string strip, string copy) in styles.Pictures)
            Expect.Equal(content.LoadTexture(strip).GetSize() + new Vector2(2, 2), content.LoadTexture(copy).GetSize(), $"{copy} is {strip} with an edge");
    }

    /// <summary>Each of her energy's figures is drawn where the picture of it the look of a mod's style is handed has it, within that one's edge.</summary>
    [Check]
    public void TheStripsFiguresLieWhereTheirPicturesHaveThem()
    {
        Engine.Content.ContentLibrary content = Engine.Content.ContentLibrary.ForProject();
        HudValues values = content.Data<HudValues>("hud/hud.json");
        ReadoutLook look = ReadoutLook.Read(content);
        foreach ((LetterFont font, List<string> pictures) in new[] { (LetterFont.Read(content, StripWords.Figures), values.Digits), (look.Figures, look.Data.Figures) })
        {
            for (int numeral = 0; numeral < 10; numeral++)
            {
                char figure = (char)('0' + numeral);
                Rect2I drawn = InkOf(content.LoadTexture(pictures[numeral]).GetImage().GetRegion(new Rect2I(Vector2I.One, font.Cell)));
                Expect.Equal(font.Cell.X, font.Advance(figure), $"{font.File} {figure}");
                Expect.Equal<Rect2I?>(drawn, font.InkOf(figure), $"{font.File} {figure}");
            }
        }

        // What of a picture is drawn whole: its dark edge is part clear.
        static Rect2I InkOf(Image picture)
        {
            (int left, int top, int right, int bottom) = (int.MaxValue, int.MaxValue, 0, 0);
            for (int y = 0; y < picture.GetHeight(); y++)
            {
                for (int x = 0; x < picture.GetWidth(); x++)
                {
                    if (picture.GetPixel(x, y).A >= 1)
                        (left, top, right, bottom) = (Math.Min(left, x), Math.Min(top, y), Math.Max(right, x + 1), Math.Max(bottom, y + 1));
                }
            }

            return new Rect2I(left, top, right - left, bottom - top);
        }
    }

    /// <summary>
    /// What is written off the strip and in the weapon readout has its dark edge, a lettering that takes as much of a line and
    /// reaches a pixel past it all round; and its glow maps are one for each figure or one for the word, a figure's reaching two pixels past that.
    /// </summary>
    [Check]
    public void WhatIsWrittenOffTheStripHasItsDarkEdgeAndItsGlow()
    {
        Engine.Content.ContentLibrary content = Engine.Content.ContentLibrary.ForProject();
        HudStylesData styles = Hud.StylesOf(content);
        ReadoutLook look = ReadoutLook.Read(content);
        string[] letterings = [StripWords.Figures, StripWords.MostFigures, StripWords.MostFiguresSelected, StripWords.EnergyLetters, StripWords.AutoFullLetters, StripWords.AutoEmptyLetters];
        foreach ((LetterFont font, LetterFont dark, string characters) in letterings
            .Select(file => (LetterFont.Read(content, file), LetterFont.Read(content, styles.Darks[file]), file.Contains("figures", StringComparison.Ordinal) ? "0123456789" : "ENERGYAUTOÉÍ "))
            .Append((look.Figures, look.FiguresDark, "0123456789")).Append((look.Auto, look.AutoDark, "ENERGYAUTOÉÍ ")))
        {
            Expect.Equal(font.Cell.Y + 2, dark.Cell.Y, dark.File);
            foreach (char character in characters)
            {
                Expect.Equal(font.Advance(character), dark.Advance(character), $"{dark.File} {character}");
                // From the corner of its own cell, which lies a pixel out from the letter's, the edge begins where the letter does in its.
                Expect.Equal(font.InkOf(character) is { } ink ? new Rect2I(ink.Position, ink.Size + new Vector2I(2, 2)) : (Rect2I?)null, dark.InkOf(character), $"{dark.File} {character}");
            }
        }

        foreach (string file in letterings[..3])
        {
            Expect.Equal(10, styles.Glows[file].Count, file);
            foreach (string glow in styles.Glows[file])
                Expect.Equal(new Vector2(14, 14), content.LoadTexture(glow).GetSize(), glow);
        }

        Expect.Equal(1, styles.Glows[StripWords.EnergyLetters].Count);
    }

    /// <summary>CLASSIC writes her energy, what she carries, the most she can carry and AUTO as they are, each at its place; one there is none of is not shown; and the other styles have none of them.</summary>
    [Check]
    public void TheStripWritesItsFiguresAndWordsWhereTheyLie()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("strip_floor", 32, 16, (_, row) => row >= 14), PixelPosition.FromWhole(256, 176), Facing.Right, tasSync: false);
        play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = HudStyles.Classic });
        Inventory inventory = play.Samus.Inventory;
        inventory.SetCapacity(Inventory.Energy, 399);
        inventory.Restore(Inventory.Energy, 107);
        inventory.Spend(Inventory.Energy, inventory.Amount(Inventory.Energy) - 107);
        inventory.SetCapacity(Amounts.Missiles, 230);
        inventory.Restore(Amounts.Missiles, 17);
        inventory.SetCapacity(Amounts.SuperMissiles, 100);
        inventory.Restore(Amounts.SuperMissiles, 100);
        play.Steps(2);
        Vector2 left = new(-play.Session.Shown.Margin.X, 0);
        string energyWord = play.Session.Text.Get("hud_energy"), auto = play.Session.Text.Get("hud_auto");
        Same([
            ("Count_missiles", "017", StripWords.Figures, new Vector2(80, 24)), ("Count_super_missiles", "100", StripWords.Figures, new Vector2(104, 24)),
            ("Energy", "07", StripWords.Figures, new Vector2(48, 24) + left), ("EnergyWord", energyWord, StripWords.EnergyLetters, new Vector2(8, 24) + left),
            ("Most_missiles", "230", StripWords.MostFigures, new Vector2(80, 8)), ("Most_super_missiles", "100", StripWords.MostFigures, new Vector2(104, 8)),
        ]);

        // Selected, the most she can carry is lit; and reserves that refill by themselves say so, empty and then not.
        play.Samus.Select(Amounts.Missiles);
        inventory.SetCapacity(Amounts.SuperMissiles, 0);
        inventory.SetCapacity(Amounts.ReserveEnergy, 100);
        inventory.Grant(Equipment.ReserveTank);
        foreach (string lettering in new[] { StripWords.AutoEmptyLetters, StripWords.AutoFullLetters })
        {
            play.Steps(2);
            Same([
                ("Auto", auto, lettering, new Vector2(65, 16) + left), ("Count_missiles", "017", StripWords.Figures, new Vector2(80, 24)),
                ("Energy", "07", StripWords.Figures, new Vector2(48, 24) + left), ("EnergyWord", energyWord, StripWords.EnergyLetters, new Vector2(8, 24) + left),
                ("Most_missiles", "230", StripWords.MostFiguresSelected, new Vector2(80, 8)),
            ]);
            inventory.Restore(Amounts.ReserveEnergy, 40);
        }

        play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = HudStyles.Floating });
        play.Steps(1);
        Expect.True(HudOf(play).FindChild("StripWords", recursive: true, owned: false) is null, "FLOATING has none of the strip's words");

        void Same((string Part, string Words, string Lettering, Vector2 At)[] expected)
        {
            Node words = HudOf(play).FindChild("StripWords", recursive: true, owned: false) ?? throw new CheckFailedException("The strip has no words.");
            string[] shown = [.. words.GetChildren().OfType<PixelText>().Where(text => text.Visible)
                .Select(text => $"{text.Name} {text.Text} {text.Font!.File} {text.Position}").Order(StringComparer.Ordinal)];
            Expect.Equal(string.Join("\n", expected.Select(each => $"{each.Part} {each.Words} {each.Lettering} {each.At}").Order(StringComparer.Ordinal)), string.Join("\n", shown));
        }
    }

    /// <summary>In every language ENERGY and AUTO are in the strip's letters, and fit before her energy's figures and within the reserves' sign; and AUTO is in the weapon readout's.</summary>
    [Check]
    public void EveryLanguagesWordsFitTheStrip()
    {
        Engine.Content.ContentLibrary content = Engine.Content.ContentLibrary.ForProject();
        LetterFont energy = LetterFont.Read(content, StripWords.EnergyLetters), full = LetterFont.Read(content, StripWords.AutoFullLetters), empty = LetterFont.Read(content, StripWords.AutoEmptyLetters);
        LetterFont readout = ReadoutLook.Read(content).Auto;
        foreach (string language in new[] { "english", "japanese", "french", "italian", "spanish", "brazilian_portuguese" })
        {
            GameText text = GameText.Read(content, $"{ProjectDefinition.Loaded.LanguagesFolder}/{language}.json");
            string word = text.Get("hud_energy"), auto = text.Get("hud_auto");
            Expect.True(word.All(energy.Has) && energy.WidthOf(word) <= 40, $"{language} \"{word}\"");
            Expect.True(auto.All(full.Has) && auto.All(empty.Has) && auto.All(readout.Has) && full.WidthOf(auto) <= 15, $"{language} \"{auto}\"");
        }
    }

    private static Hud HudOf(GlitchPlay play) => (Hud)(((PlayingMode)play.Session.Mode).Hud ?? throw new CheckFailedException("Play shows no HUD."));
}
