using System.Globalization;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The pictures the layouts' tiles show: each block of a set of graphics has one picture, however the levels mirror it, and
/// the tile that shows it says how it is turned (#5554), as it does where the set draws a picture it shares with others turned (#5553).
/// </summary>
internal sealed partial class EngineLayouts
{
    /// <summary>
    /// A block's picture as a tile shows it: which picture, and how it is turned. A tile whose picture looks the same
    /// turned is written with its turn all the same: the game tells a room's rock by how many solid and how many open tiles
    /// show each picture as it is turned (its <c>RockByPictures</c>), and counted together with the unturned ones some
    /// pictures would be told otherwise.
    /// </summary>
    /// <param name="Name">The picture's name, one for every way it is turned.</param>
    /// <param name="Turn">How the tile turns it in itself.</param>
    internal readonly partial record struct TilePicture(string Name, PictureTurn Turn)
    {
        /// <summary>
        /// The name the game has for the picture so turned, for what says no turn beside a picture: the picture's own for
        /// none, and otherwise one that says both. It is the game's to spell (<c>PictureNames.Turned</c>), which this cannot
        /// ask, and spells as it does; <c>TileTurnChecks</c> holds the two together.
        /// </summary>
        internal string Shown => Turn == PictureTurn.None ? Name : $"laid/{Name[..^".png".Length]}~{((int)Turn).ToString(CultureInfo.InvariantCulture)}.png";

        /// <summary>Has <paramref name="tile"/> show it.</summary>
        /// <param name="tile">The tile, whose picture and turn are written over.</param>
        internal void ShowOn(TileData tile) => (tile.Picture, tile.Turn) = (Name, Written(Turn));

        /// <summary>What <paramref name="tile"/> shows; null for one that shows nothing or steps through several.</summary>
        /// <param name="tile">The tile as it is written.</param>
        internal static TilePicture? Of(TileData tile) => tile.Picture is { } name ? new TilePicture(name, (PictureTurn)(tile.Turn ?? 0)) : null;

        /// <summary>Each picture <paramref name="tile"/> steps through; none for one that shows one or nothing.</summary>
        /// <param name="tile">The tile as it is written.</param>
        internal static IEnumerable<TilePicture> EachOf(TileData tile) => (tile.Pictures ?? []).Select(name => new TilePicture(name, (PictureTurn)(tile.Turn ?? 0)));

        /// <summary>A turn as a tile writes it: its number, or null, which is not written, for none.</summary>
        /// <param name="turn">The turn.</param>
        internal static int? Written(PictureTurn turn) => turn == PictureTurn.None ? null : (int)turn;
    }

    /// <summary>The turn that is a level's mirroring of a block.</summary>
    /// <param name="mirroring">Which ways the level turns it over.</param>
    private static PictureTurn TurnOf(BlockMirroring mirroring) =>
        (mirroring.HasFlag(BlockMirroring.Horizontal) ? PictureTurn.FlipX : PictureTurn.None)
        | (mirroring.HasFlag(BlockMirroring.Vertical) ? PictureTurn.FlipY : PictureTurn.None);
}
