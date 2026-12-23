using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What the rooms' own pictures need of the sheets: a frame's pixels as shades show them, and spawned pictures in several shades.</summary>
internal sealed partial class EngineSheets
{
    /// <summary>
    /// The pixels of one frame of a sheet, row by row, with its width and height, as the shades named show it: each
    /// laid over the one before. With none named, as the sheet has it.
    /// </summary>
    /// <param name="family">The family of sheets, by the name of its folder.</param>
    /// <param name="sheet">The sheet's name in it.</param>
    /// <param name="frame">The frame's name on it.</param>
    /// <param name="shades">The shades' names, the first laid down first.</param>
    /// <exception cref="InvalidDataException">The sheet has no such frame or shade, or the frame shows nothing.</exception>
    internal (RgbaPixel[] Pixels, int Width, int Height) FrameShown(string family, string sheet, string frame, params string[] shades)
    {
        ConvertedSheetDocument document = Document(family, sheet);
        if (!document.Frames.TryGetValue(frame, out ConvertedSheetFrameDocument? placed) || !placed.Picture.ShowsAnything)
            throw new InvalidDataException($"The sheet {sheet} has no picture for the frame {frame}.");
        return (shades.Length == 0 ? placed.Picture.Pixels() : placed.Picture.Pixels(ShadesOf(sheet, document, shades)), placed.Size.X, placed.Size.Y);
    }

    /// <summary>Whether a sheet has a frame of the name given.</summary>
    /// <param name="family">The family of sheets, by the name of its folder.</param>
    /// <param name="sheet">The sheet's name in it; one it does not have throws.</param>
    /// <param name="frame">The name looked for, whether or not the frame shows anything.</param>
    internal bool HasFrame(string family, string sheet, string frame) => Document(family, sheet).Frames.ContainsKey(frame);

    /// <summary>
    /// Cuts named pictures of what an enemy spawns, as <see cref="CutSpawned"/> does, as the shades named show them, each
    /// laid over the one before.
    /// </summary>
    /// <param name="tree">The tree the pictures are written into.</param>
    /// <param name="folder">The folder they are written under.</param>
    /// <param name="spawner">The enemy, as the assets name what it spawns.</param>
    /// <param name="frames">The pictures' names; one named twice is cut once.</param>
    /// <param name="shades">The shades' names, the first laid down first; every sheet a picture is on must have them.</param>
    internal EngineSheetPictures CutSpawnedShades(EngineAssetTree tree, string folder, string spawner, IEnumerable<string> frames, params string[] shades)
    {
        var placed = new List<(string Name, string Sheet)>();
        foreach (string frame in frames.Distinct(StringComparer.Ordinal))
            placed.Add((frame, SheetHolding(spawner, frame)));
        return CutFrames(tree, EnemyFamily, folder, placed, shades);
    }

    /// <summary>
    /// Cuts pictures of what an enemy spawns as the shades named show them (<see cref="CutSpawnedShades"/>), on a canvas with
    /// room for others of the enemy's, which are not cut: cut with room for the same others, each cut lies alike.
    /// </summary>
    /// <param name="tree">The tree the pictures are written into.</param>
    /// <param name="folder">The folder they are written under.</param>
    /// <param name="spawner">The enemy, as the assets name what it spawns.</param>
    /// <param name="frames">The pictures' names, each once.</param>
    /// <param name="roomFor">The names of those the canvas has room for.</param>
    /// <param name="shades">The shades' names, the first laid down first; every sheet a picture is on must have them.</param>
    internal EngineSheetPictures CutSpawnedShadesWithRoom(
        EngineAssetTree tree, string folder, string spawner, IReadOnlyList<string> frames, IReadOnlyList<string> roomFor, params string[] shades) =>
        CutFrames(tree, EnemyFamily, folder, [.. frames.Select(frame => (frame, SheetHolding(spawner, frame)))], shades,
            roomFor: [.. roomFor.Select(frame => (frame, SheetHolding(spawner, frame)))]);
}
