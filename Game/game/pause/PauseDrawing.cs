using Engine.Configuration;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <summary>
/// Draws the pause screen's pictures and words, for the screen and each of its pages: a picture with its corner at a
/// place, a picture the data places, and the words written over one.
/// </summary>
internal static class PauseDrawing
{
    /// <summary>A place the data gives, as Godot has places.</summary>
    /// <param name="placed">The place, or anything the data gives one: where a corner goes, in the screen's pixels.</param>
    /// <returns>The place.</returns>
    internal static Vector2 At(PlaceData placed) => new(placed.X, placed.Y);

    /// <summary>Puts <paramref name="texture"/> in <paramref name="parent"/> with its corner at <paramref name="at"/>.</summary>
    /// <param name="parent">What it is drawn in, over what is there already.</param>
    /// <param name="texture">The picture, drawn at its own size without smoothing.</param>
    /// <param name="at">Its corner, in the pixels of <paramref name="parent"/>.</param>
    internal static void Place(Node2D parent, Texture2D texture, Vector2 at) => parent.AddChild(new Sprite2D
    {
        Texture = texture, Centered = false, Position = at, TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
    });

    /// <summary>Shows <paramref name="picture"/> at a place the data gives; an empty picture shows nothing.</summary>
    /// <param name="session">The game played, whose library has the picture.</param>
    /// <param name="placed">Where its corner goes, in the pixels of <paramref name="parent"/>.</param>
    /// <param name="picture">The picture's path in the assets; empty for none.</param>
    /// <param name="parent">What it is drawn in.</param>
    internal static void Show(GameSession session, PlaceData placed, string picture, Node2D parent)
    {
        if (picture.Length == 0)
            return;
        Place(parent, session.Content.LoadTexture(picture), At(placed));
    }

    /// <summary>Shows a picture the data places; an empty picture shows nothing.</summary>
    /// <param name="session">The game played, whose library has the picture and whose words are written.</param>
    /// <param name="placed">The picture, its corner, and any words written over it, which show even without a picture.</param>
    /// <param name="parent">What it is drawn in.</param>
    /// <param name="figures">The figures of the game so far, which the words may write; null for none.</param>
    internal static void Show(GameSession session, PlacedPictureData placed, Node2D parent, IReadOnlyDictionary<string, string>? figures)
    {
        Show(session, placed, placed.Picture, parent);
        ShowWords(session, parent, At(placed), placed.Words, figures);
    }

    /// <summary>
    /// Writes <paramref name="words"/> in <paramref name="parent"/>, each placed from <paramref name="at"/> (#4829), the figures
    /// they name written in them.
    /// </summary>
    /// <param name="session">The game played, whose words and letters they are written in.</param>
    /// <param name="parent">What they are drawn in.</param>
    /// <param name="at">The corner of the picture they are written over, in the pixels of <paramref name="parent"/>.</param>
    /// <param name="words">The words, each with its place from there; none adds nothing.</param>
    /// <param name="figures">The figures of the game so far, which the words may write; null for none.</param>
    internal static void ShowWords(GameSession session, Node2D parent, Vector2 at, List<PlacedWordsData> words, IReadOnlyDictionary<string, string>? figures)
    {
        if (words.Count == 0)
            return;
        var written = new Node2D { Name = "Words", Position = at };
        PlacedWords.Lay(written, words, session.Content, session.Text, figures);
        parent.AddChild(written);
    }
}
