using SuperMetroid.Core;
using SuperMetroid.Core.Areas.Tourian;
using SuperMetroid.Core.Fx.Artwork;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>
/// The characters of each picture the extractor's room-FX atlas holds (#1415): the extractor composes room sheets and
/// the Tourian statues' OBJ pictures from them. Pictures are found by their place in the atlas's segment order, and the
/// statues' pictures as windows of the shared statue strip (<see cref="TourianStatueTileStripDefinitions"/>).
/// </summary>
internal static partial class RoomFxBlockAnimationPictures
{
    /// <summary>The Tourian statues' pictures in the order the strip holds their windows (#2567).</summary>
    private static readonly IReadOnlyList<TourianStatueBlockPicture> StatuePictureOrder = Ensure.EveryMemberOnce<TourianStatueBlockPicture>(
    [
        TourianStatueBlockPicture.EyesBright,
        TourianStatueBlockPicture.EyesDim,
        TourianStatueBlockPicture.EyesDark,
        TourianStatueBlockPicture.Released,
    ]);

    /// <summary>The pictures each Tourian statue shows, each one window of the shared strip.</summary>
    internal static IReadOnlyList<TourianStatueBlockPicture> TourianStatuePictures { get; } = StatuePictureOrder;

    /// <summary>The windows of <paramref name="statue"/> in the shared strip.</summary>
    /// <param name="statue">Phantoon's, Ridley's, Kraid's or Draygon's statue.</param>
    /// <exception cref="InvalidDataException"><paramref name="statue"/> is not one statue.</exception>
    internal static TourianStatueTileWindow TourianStatueWindow(TourianStatue statue) =>
        TourianStatueTileStripDefinitions.Windows.TryGetValue(statue, out TourianStatueTileWindow window)
            ? window : throw new InvalidDataException($"Unknown Tourian statue {statue}.");

    /// <summary>The strip character <paramref name="picture"/> of <paramref name="statue"/> starts at.</summary>
    /// <param name="statue">The statue whose window of the strip the picture lies in.</param>
    /// <param name="picture">The look of its eyes, or its released form.</param>
    /// <returns>The character's place in the strip, from 0.</returns>
    /// <exception cref="InvalidDataException"><paramref name="statue"/> is not a statue, or the picture is undefined.</exception>
    internal static int TourianStatueFirstTile(TourianStatue statue, TourianStatueBlockPicture picture)
    {
        TourianStatueTileWindow window = TourianStatueWindow(statue);
        return picture switch
        {
            TourianStatueBlockPicture.EyesBright => window.First,
            TourianStatueBlockPicture.EyesDim => window.First + window.Tiles,
            TourianStatueBlockPicture.EyesDark => window.First + 2 * window.Tiles,
            TourianStatueBlockPicture.Released => window.Released,
            _ => throw new InvalidDataException($"Undefined {nameof(TourianStatueBlockPicture)} {picture}."),
        };
    }

    /// <summary>The bytes of characters one picture of <paramref name="statue"/> holds.</summary>
    /// <param name="statue">The statue; all its pictures are one size, which others need not share.</param>
    /// <exception cref="InvalidDataException"><paramref name="statue"/> is not one statue.</exception>
    internal static int TourianStatuePictureByteCount(TourianStatue statue) =>
        TourianStatueWindow(statue).Tiles * TourianStatueTileStripDefinitions.CharacterByteCount;

    /// <summary>The pictures of one import's room-FX atlas.</summary>
    /// <param name="atlas">The strip of characters the import read.</param>
    extension(RoomFxBlockAnimationAtlas atlas)
    {
        /// <summary>Returns the characters of one complete picture, rejecting altered picture geometry.</summary>
        /// <param name="image">The animation and which of its pictures.</param>
        /// <param name="byteCount">The bytes the caller takes the picture to hold.</param>
        /// <param name="data">The picture's characters, a view of the strip; empty when the strip does not hold it.</param>
        /// <returns>Whether the strip holds the picture.</returns>
        /// <exception cref="InvalidDataException"><paramref name="byteCount"/> is not the picture's size.</exception>
        internal bool TryResolve(AnimatedTileImage image, int byteCount, out ReadOnlyMemory<byte> data)
        {
            int offset = 0;
            foreach (RoomFxAtlasSegment segment in RoomFxBlockAnimationAtlasStrip.Segments)
            {
                if (segment is RoomFxAtlasSegment.Image held && held.Picture == image)
                {
                    if (byteCount != segment.ByteCount)
                        throw new InvalidDataException(
                            $"Room-FX picture {image} requires {segment.ByteCount} bytes, not {byteCount}.");
                    data = atlas.characters.AsMemory(offset, byteCount);
                    return true;
                }
                offset += segment.ByteCount;
            }
            data = default;
            return false;
        }

        /// <summary>Returns the characters of <paramref name="picture"/> of <paramref name="statue"/>, a window of the shared statue strip.</summary>
        /// <param name="statue">The boss's statue the characters picture.</param>
        /// <param name="picture">The look of its eyes, or its released form.</param>
        /// <exception cref="InvalidDataException"><paramref name="statue"/> is not one statue.</exception>
        internal ReadOnlyMemory<byte> TourianStatuePicture(TourianStatue statue, TourianStatueBlockPicture picture)
        {
            int offset = (RoomFxBlockAnimationAtlasFormat.StatueFirstTile + TourianStatueFirstTile(statue, picture)) *
                TourianStatueTileStripDefinitions.CharacterByteCount;
            return atlas.characters.AsMemory(offset, TourianStatuePictureByteCount(statue));
        }
    }
}
