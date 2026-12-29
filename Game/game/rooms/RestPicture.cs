using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Game.Rooms;

/// <summary>A picture a thing shows as its room is entered (<see cref="IShownAtRest"/>).</summary>
/// <param name="Picture">The picture's name.</param>
/// <param name="At">Where its top left corner lies from the thing's place, in pixels.</param>
/// <param name="Turn">How it is turned in itself, its corner staying where it lies.</param>
/// <param name="Strength">How much of it is seen, from none to all: a shell seen through shows half.</param>
public sealed record RestPicture(string Picture, Vector2I At, PictureTurn Turn, float Strength = 1)
{
    /// <summary>
    /// What a visual of a thing shows of a timeline's step: where the visual puts the step's picture, or the one picture its
    /// pieces are laid into, from the thing's place, as the visual draws it.
    /// </summary>
    /// <param name="content">The library the step's pictures are read from.</param>
    /// <param name="visual">The visual that shows it, its offset, its turn and its place in its thing as they are.</param>
    /// <param name="step">The step shown.</param>
    /// <param name="mirrored">Whether the visual is mirrored about its own origin.</param>
    /// <param name="strength">How much of it is seen.</param>
    public static RestPicture Of(ContentLibrary content, ActorVisual visual, TimelineStep step, bool mirrored = false, float strength = 1)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(visual);
        ArgumentNullException.ThrowIfNull(step);
        PictureTurn about = PictureTurns.Then(step.Turn, visual.Turned);
        (string picture, Vector2I laidAt) = about == PictureTurn.None && step.Pieces is null ? (step.Picture, Vector2I.Zero)
            : content.Laid(step.Pieces is { } pieces
                ? [.. pieces.Select(piece => new PicturePart(piece.Picture, new Vector2I(piece.At.X, piece.At.Y), piece.Turn,
                    piece.From is { } from ? new Rect2I(from.X, from.Y, from.Width, from.Height) : null))]
                : [new PicturePart(step.Picture, Vector2I.Zero, PictureTurn.None, null)], about);
        Vector2I corner = PictureTurns.About(about, new Rect2I(visual.PictureOffset + new Vector2I(step.Offset.X, step.Offset.Y), Vector2I.Zero)).Position + laidAt;
        if (mirrored)
            corner.X = -(corner.X + content.LoadPicture(picture).GetWidth());
        return new RestPicture(picture, (Vector2I)visual.Position.Round() + corner, mirrored ? PictureTurn.FlipX : PictureTurn.None, strength);
    }
}
