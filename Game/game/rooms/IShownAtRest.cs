using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Game.Rooms;

/// <summary>
/// A thing that shows, as its room is entered and before anything in it has played, more than the first picture of its
/// definition, or other than it: one whose look is put together as it enters its room, of several visuals, of a picture its
/// data names in its own words, or of the room's tiles changed by a patch it lays. A picture of the room as it is entered, as
/// the map editor draws one, shows it so.
/// </summary>
/// <remarks>
/// What it shows is asked of one made of its room's file alone, its settings given and in no room: it reads what it needs of
/// its definition from the library it is given. Each class says it beside the code that shows it as it enters its room, from
/// the same values, so that the two say the same.
/// </remarks>
public interface IShownAtRest
{
    /// <summary>The pictures it shows as its room is entered, the first beneath the others; none for nothing.</summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    IReadOnlyList<RestPicture> ShownAtRest(ContentLibrary content);

    /// <summary>The patches of its room's tiles it lays as its room is entered, by their names, in the order it lays them.</summary>
    IReadOnlyList<string> PatchesAtRest => [];
}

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
