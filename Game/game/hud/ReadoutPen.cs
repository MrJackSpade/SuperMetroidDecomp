using Engine.Ui;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Game.Data;
using Godot;

namespace Game;

/// <summary>Draws a readout on the HUD: what it draws is placed from <paramref name="Corner"/> in its own pixels, each <paramref name="Scale"/> of the HUD's, every colour one the console could show.</summary>
/// <param name="On">The HUD's drawing, which everything is added to.</param>
/// <param name="Corner">Where on the HUD its own top left pixel is.</param>
/// <param name="Scale">How many of the HUD's pixels each of its own is across, and so how wide its edges are.</param>
internal readonly record struct ReadoutPen(HudDrawing On, Vector2I Corner, int Scale)
{
    /// <summary>Fills a rectangle, an edge about it.</summary>
    /// <param name="x">How far right of the corner it begins, in the readout's pixels.</param>
    /// <param name="y">How far below the corner it begins.</param>
    /// <param name="width">How wide it is, its edge not counted.</param>
    /// <param name="height">How tall it is, its edge not counted.</param>
    /// <param name="colour">What it is filled with, taken to the nearest the console could show.</param>
    public void Fill(int x, int y, int width, int height, Color colour) => On.Fill(At(x, y, width, height), WeaponReadoutRules.Snap(colour), Scale);

    /// <summary>Fills a rectangle that lies within one filled before it, if it is of any size.</summary>
    /// <param name="x">How far right of the corner it begins, in the readout's pixels.</param>
    /// <param name="y">How far below the corner it begins.</param>
    /// <param name="width">How wide it is; with none or less nothing is drawn.</param>
    /// <param name="height">How tall it is.</param>
    /// <param name="colour">What it is filled with, taken to the nearest the console could show.</param>
    public void FillWithin(int x, int y, int width, int height, Color colour)
    {
        if (width > 0)
            On.Fill(At(x, y, width, height), WeaponReadoutRules.Snap(colour));
    }

    /// <summary>The sides alone of a square <paramref name="side"/> pixels across, an edge about it and dark within.</summary>
    /// <param name="x">How far right of the corner it begins, in the readout's pixels.</param>
    /// <param name="y">How far below the corner it begins.</param>
    /// <param name="side">How wide and tall it is, its sides counted and the edge about it not.</param>
    /// <param name="colour">What its sides are drawn in; within them is the edge's colour.</param>
    public void Hollow(int x, int y, int side, Color colour)
    {
        On.Fill(At(x, y, side, side), On.Edge, Scale);
        FillWithin(x, y, side, 1, colour);
        FillWithin(x, y + side - 1, side, 1, colour);
        FillWithin(x, y + 1, 1, side - 2, colour);
        FillWithin(x + side - 1, y + 1, 1, side - 2, colour);
    }

    /// <summary>Where on the HUD a rectangle given in the readout's own pixels lies.</summary>
    /// <param name="x">How far right of the corner it begins.</param>
    /// <param name="y">How far below the corner it begins.</param>
    /// <param name="width">How wide it is, before it is scaled.</param>
    /// <param name="height">How tall it is, before it is scaled.</param>
    private Rect2I At(int x, int y, int width, int height) => new(Corner + new Vector2I(x, y) * Scale, new Vector2I(width, height) * Scale);

    /// <summary>Draws a picture of <paramref name="look"/>'s that has its own edge, by its path, what lies within the edge from that corner, in a tint, with its glow map.</summary>
    /// <param name="look">Where the picture and its glow map are loaded from.</param>
    /// <param name="path">Where the picture lies in the assets tree.</param>
    /// <param name="x">How far right of the corner what lies within its edge begins, in the readout's pixels.</param>
    /// <param name="y">How far below the corner that begins.</param>
    /// <param name="tint">What it is coloured by, white for as it is, taken to the nearest the console could show.</param>
    public void Picture(ReadoutLook look, string path, int x, int y, Color tint) =>
        On.EdgedPicture(look.Picture(path), Corner + new Vector2I(x, y) * Scale, WeaponReadoutRules.Snap(tint), Scale, look.GlowOf(path, Scale));

    /// <summary>Writes a figure of <paramref name="look"/>'s with its dark edge and its glow map, its corner there, in a tint.</summary>
    /// <param name="look">Whose figures it is one of.</param>
    /// <param name="figure">The number it shows, 0 to 9.</param>
    /// <param name="x">How far right of the corner it begins, in the readout's pixels.</param>
    /// <param name="y">How far below the corner it begins.</param>
    /// <param name="tint">What it is coloured by, white for as it is, taken to the nearest the console could show.</param>
    public void Figure(ReadoutLook look, int figure, int x, int y, Color tint) =>
        Words(Written(figure), look.Figures, look.FiguresDark, look.FigureGlow(figure, Scale), x, y, tint);

    /// <summary>Writes a figure of <paramref name="look"/>'s turning into another, <paramref name="share"/> of the way (<see cref="HudDrawing.TurningWords"/>), each with its glow map, its corner there, in a tint.</summary>
    /// <param name="look">Whose figures they are.</param>
    /// <param name="going">The number going, 0 to 9.</param>
    /// <param name="coming">The number coming.</param>
    /// <param name="share">How far it has turned, from 0 to 1.</param>
    /// <param name="x">How far right of the corner it begins, in the readout's pixels.</param>
    /// <param name="y">How far below the corner it begins.</param>
    /// <param name="tint">What it is coloured by, taken to the nearest the console could show.</param>
    public void Turning(ReadoutLook look, int going, int coming, double share, int x, int y, Color tint) =>
        On.TurningWords(
            Written(going), Written(coming), share, look.Figures, Corner + new Vector2I(x, y) * Scale, WeaponReadoutRules.Snap(tint), Scale, look.FiguresDark,
            look.FigureGlow(going, Scale), look.FigureGlow(coming, Scale));

    /// <summary>Writes words, their first letter's cell from that corner, in a tint, with their dark edge and their glow map.</summary>
    /// <param name="words">What is written.</param>
    /// <param name="lettering">The lettering it is written in.</param>
    /// <param name="dark">The lettering of its dark edge.</param>
    /// <param name="glow">Its glow map, made for the size it is written at; null for none.</param>
    /// <param name="x">How far right of the corner it begins, in the readout's pixels.</param>
    /// <param name="y">How far below the corner it begins.</param>
    /// <param name="tint">What it is coloured by, taken to the nearest the console could show.</param>
    public void Words(string words, LetterFont lettering, LetterFont dark, Texture2D? glow, int x, int y, Color tint) =>
        On.Words(words, lettering, Corner + new Vector2I(x, y) * Scale, WeaponReadoutRules.Snap(tint), Scale, dark, glow);

    /// <summary>A figure as it is written.</summary>
    /// <param name="figure">The number it shows, 0 to 9.</param>
    private static string Written(int figure) => figure.ToString(System.Globalization.CultureInfo.InvariantCulture);
}
