using System.Diagnostics.CodeAnalysis;
using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// The extractor's reading of a room-object draw's identity (#2034): the extracted frame files key each family's pictures by
/// the draw, and the extractor tells which family's frame a draw is when it lists, names and checks the frames. The game draws
/// each frame through its own family and never asks.
/// </summary>
internal static partial class RoomObjectDrawIdentity
{
    /// <summary>Whether <paramref name="draw"/> is a frame of <typeparamref name="TFrame"/>, and that frame.</summary>
    /// <typeparam name="TFrame">What names a frame of the family.</typeparam>
    /// <param name="draw">Any room object's draw.</param>
    /// <param name="frame">The frame; the default when the draw is another family's.</param>
    /// <returns>Whether the draw is the family's.</returns>
    internal static bool TryFrame<TFrame>(RoomObjectDraw draw, out TFrame frame) where TFrame : struct
    {
        if (draw is RoomObjectFrameDraw<TFrame> { Frame: var found })
        {
            frame = found;
            return true;
        }
        frame = default;
        return false;
    }

    /// <summary>The frame of <paramref name="draw"/>, which must be one of <typeparamref name="TFrame"/>'s.</summary>
    /// <typeparam name="TFrame">What names a frame of the family.</typeparam>
    /// <param name="draw">The draw.</param>
    /// <param name="family">The family's name, for the rejection.</param>
    /// <exception cref="InvalidDataException"><paramref name="draw"/> is another family's.</exception>
    internal static TFrame FrameOf<TFrame>(RoomObjectDraw draw, string family) where TFrame : struct =>
        TryFrame(draw, out TFrame frame) ? frame : throw new InvalidDataException($"{draw} is not a {family} draw.");

    /// <summary>Whether <paramref name="draw"/> is one of <paramref name="family"/>'s frames, and the block shape it draws.</summary>
    /// <typeparam name="TFrame">What names a frame of the family.</typeparam>
    /// <param name="family">The family the draw must be of; another that names its frames by the same type does not match.</param>
    /// <param name="draw">Any room object's draw.</param>
    /// <param name="shape">The cells the frame writes and how each collides, or null when the draw is another family's.</param>
    /// <returns>Whether the draw is the family's.</returns>
    internal static bool TryShape<TFrame>(RoomObjectDrawFamily<TFrame> family, RoomObjectDraw draw, [MaybeNullWhen(false)] out RoomBlockShape shape)
        where TFrame : struct
    {
        Ensure.NotNull(family);
        if (draw is RoomObjectFrameDraw<TFrame> typed && typed.Family == family)
        {
            shape = family.Shape(typed.Frame);
            return true;
        }
        shape = null;
        return false;
    }
}
