using System.Globalization;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The pictures the rules of the blocks that react name, each one picture for each colouring it is drawn in, however many
/// sets of graphics draw it so (#5540). A block's rules are one file for every set, and name the picture by the colouring the
/// room's set says it shows (<see cref="EngineAssetWriter.ColouringOf"/>); a layout, which is drawn with one set, names the
/// very picture.
/// </summary>
internal sealed partial class EngineLayouts
{
    /// <summary>The folder of the pictures the blocks' rules name, within it a folder for each colouring.</summary>
    private const string BlockTilesFolder = "tiles/blocks/";

    /// <summary>The block the grapple beam holds to, which is coloured otherwise in one set (<see cref="ColouringIn"/>).</summary>
    private const string GrappleBlock = "grapple_block";

    /// <summary>
    /// Each thing the blocks' rules show: its name, as the sets' colourings are said by; its pictures, each by its name in a
    /// set (its block's number, or the name of a stone laid from several) and its own; and the sets of graphics a room shows it
    /// in. A number says nothing by itself, and is the thing's in the sets listed alone: in others it is a tile of the set's own.
    /// </summary>
    private static readonly (string Thing, (string Drawn, string Name)[] Pictures, string[] Sets)[] BlocksDrawn =
    [
        ("shot_block", [("82", "shot_block")],
            ["green_blue_brinstar", "heated_norfair", "lower_crateria", "red_brinstar_kraid", "sandy_maridia", "tourian", "unheated_norfair",
             "upper_crateria", "wrecked_ship_power_off", "wrecked_ship_power_on"]),
        ("shot_block_2x1", [("shot_block_2x1", "shot_block_2x1")],
            ["heated_norfair", "lower_crateria", "red_brinstar_kraid", "sandless_maridia", "sandy_maridia", "unheated_norfair", "upper_crateria",
             "wrecked_ship_power_off", "wrecked_ship_power_on"]),
        ("shot_block_1x2", [("shot_block_1x2", "shot_block_1x2")],
            ["heated_norfair", "red_brinstar_kraid", "sandy_maridia", "unheated_norfair", "upper_crateria"]),
        ("shot_block_2x2", [("shot_block_2x2", "shot_block_2x2")],
            ["green_blue_brinstar", "heated_norfair", "lower_crateria", "red_brinstar_kraid", "sandy_maridia", "upper_crateria",
             "wrecked_ship_power_off", "wrecked_ship_power_on"]),

        // What every kind of block looks like as it breaks up, from the first step to the last, and the other way as it grows back.
        ("breaking_block", [("83", "breaking_block_1"), ("84", "breaking_block_2"), ("85", "breaking_block_3")],
            ["crocomire", "green_blue_brinstar", "heated_norfair", "lower_crateria", "map_statues", "old_tourian", "red_brinstar_kraid",
             "sandless_maridia", "sandy_maridia", "tourian", "unheated_norfair", "upper_crateria", "wrecked_ship_power_off", "wrecked_ship_power_on"]),
        ("power_bomb_block", [("87", "power_bomb_block")],
            ["green_blue_brinstar", "heated_norfair", "lower_crateria", "red_brinstar_kraid", "sandy_maridia", "unheated_norfair",
             "wrecked_ship_power_off", "wrecked_ship_power_on"]),
        ("super_missile_block", [("159", "super_missile_block")], ["green_blue_brinstar", "red_brinstar_kraid", "upper_crateria"]),
        ("bomb_block", [("88", "bomb_block")],
            ["green_blue_brinstar", "heated_norfair", "lower_crateria", "old_tourian", "red_brinstar_kraid", "sandless_maridia", "sandy_maridia",
             "unheated_norfair", "upper_crateria", "wrecked_ship_power_off", "wrecked_ship_power_on"]),
        (GrappleBlock, [("155", GrappleBlock)],
            ["crocomire", "green_blue_brinstar", "heated_norfair", "lower_crateria", "red_brinstar_kraid", "sandless_maridia", "sandy_maridia",
             "unheated_norfair", "upper_crateria", "wrecked_ship_power_off", "wrecked_ship_power_on"]),
        ("breakable_grapple_block", [("183", "breakable_grapple_block")],
            ["sandless_maridia", "sandy_maridia", "upper_crateria", "wrecked_ship_power_off", "wrecked_ship_power_on"]),
        ("speed_block", [("182", "speed_block")],
            ["green_blue_brinstar", "heated_norfair", "lower_crateria", "sandless_maridia", "sandy_maridia", "tourian", "unheated_norfair",
             "wrecked_ship_power_off", "wrecked_ship_power_on"]),
        ("crumble_block", [("188", "crumble_block")],
            ["green_blue_brinstar", "heated_norfair", "lower_crateria", "red_brinstar_kraid", "sandless_maridia", "sandy_maridia",
             "unheated_norfair", "upper_crateria", "wrecked_ship_power_off", "wrecked_ship_power_on"]),
    ];

    /// <summary>
    /// The colouring of the blocks in each set of graphics that colours them as another does, named for whose colours they
    /// are. A set that is not here has colours of its own, which are named as it is. The writers hold every set given one
    /// colouring to one drawing (<see cref="HoldToShared"/>, <see cref="WriteWhole"/>).
    /// </summary>
    private static readonly Dictionary<string, string> ColouredAlike = new(StringComparer.Ordinal)
    {
        ["green_blue_brinstar"] = "brinstar",
        ["red_brinstar_kraid"] = "brinstar",
        ["crocomire"] = "brinstar",
        ["map_statues"] = "brinstar",
        ["tourian"] = "brinstar",
        ["heated_norfair"] = "heated_norfair_and_wrecked_ship",
        ["wrecked_ship_power_off"] = "heated_norfair_and_wrecked_ship",
        ["wrecked_ship_power_on"] = "heated_norfair_and_wrecked_ship",
        ["lower_crateria"] = "lower_crateria",
        ["old_tourian"] = "lower_crateria",
    };

    /// <summary>Each picture of <see cref="BlocksDrawn"/>, by its name in a set: whose it is, its own name and the sets that draw it.</summary>
    private static readonly Dictionary<string, (string Thing, string Name, string[] Sets)> BlockPictures = BlocksDrawn
        .SelectMany(block => block.Pictures.Select(picture => (picture.Drawn, Of: (block.Thing, picture.Name, block.Sets))))
        .ToDictionary(picture => picture.Drawn, picture => picture.Of, StringComparer.Ordinal);

    /// <summary>Told which colouring of a thing a set of graphics shows: the set, the thing and the colouring (<see cref="EngineAssetWriter.SayColouring"/>).</summary>
    private readonly Action<string, string, string> _sayColouring;

    /// <summary>The set of graphics each picture of a stone of several tiles was laid from, by the picture's path.</summary>
    private readonly Dictionary<string, string> _stonesFrom = new(StringComparer.Ordinal);

    /// <summary>The stones of several tiles written for a set of graphics, or held to what another set of its colouring wrote.</summary>
    private readonly HashSet<(string Tileset, string Name)> _stonesHeld = [];

    /// <summary>The colouring a set of graphics shows a block in.</summary>
    /// <param name="thing">The block, by its name in <see cref="BlocksDrawn"/>.</param>
    /// <param name="set">The set, by the name of its folder.</param>
    private static string ColouringIn(string thing, string set) =>
        // Crocomire's set draws the grapple block as Brinstar's do and tells no regions of it apart, where theirs do: its maps make it another.
        thing == GrappleBlock && set == "crocomire" ? set : ColouredAlike.GetValueOrDefault(set, set);

    /// <summary>
    /// The picture of a block that reacts that <paramref name="drawn"/> is in a set of graphics: whose it is, the colouring the
    /// set shows and the picture's path. Null for what is a tile of the set's own.
    /// </summary>
    /// <param name="set">The set, by the name of its folder.</param>
    /// <param name="drawn">The picture's name in the set.</param>
    private static (string Thing, string Colouring, string Path)? BlockPictureIn(string set, string drawn)
    {
        if (!BlockPictures.TryGetValue(drawn, out (string Thing, string Name, string[] Sets) picture) || !picture.Sets.Contains(set, StringComparer.Ordinal))
            return null;
        string colouring = ColouringIn(picture.Thing, set);
        return (picture.Thing, colouring, $"{BlockTilesFolder}{colouring}/{picture.Name}.png");
    }

    /// <summary>The picture of one block of the sets of graphics as a block's rules name it, which the room puts its set's colouring in.</summary>
    /// <param name="block">The block's number, the same in every set that has the block.</param>
    /// <exception cref="InvalidDataException">It is the picture of none of <see cref="BlocksDrawn"/>.</exception>
    private static string RulesPicture(int block) => RulesPicture(NameInSet(block));

    /// <summary>A picture as a block's rules name it, which the room puts its set's colouring in.</summary>
    /// <param name="drawn">The picture's name in the sets of graphics.</param>
    /// <exception cref="InvalidDataException">It is the picture of none of <see cref="BlocksDrawn"/>.</exception>
    private static string RulesPicture(string drawn) => BlockPictures.TryGetValue(drawn, out (string Thing, string Name, string[] Sets) picture)
        ? $"{BlockTilesFolder}{EngineAssetWriter.ColouringOf(picture.Thing)}/{picture.Name}.png"
        : throw new InvalidDataException($"The rules of a block show the picture {drawn} of the sets of graphics, which is listed as no block's.");

    /// <summary>The name in its set of graphics of the picture of one block.</summary>
    /// <param name="block">The block's number in the set.</param>
    private static string NameInSet(int block) => block.ToString(CultureInfo.InvariantCulture);

    /// <summary>Says which colouring a set of graphics shows of the block that <paramref name="drawn"/> is a picture of; nothing for a tile that is no such block's.</summary>
    /// <param name="tileset">The set, by the old game's name for it.</param>
    /// <param name="drawn">The picture's name in the set.</param>
    private void SayColouringOf(string tileset, string drawn)
    {
        string set = EngineRoomObjects.GraphicsName(tileset);
        if (BlockPictureIn(set, drawn) is { } picture)
            _sayColouring(set, picture.Thing, picture.Colouring);
    }

    /// <summary>
    /// Has the picture of <paramref name="block"/> in the graphics <paramref name="tileset"/> written, and the set's colouring of
    /// it said, for a block's rules that name it (<see cref="RulesPicture(int)"/>).
    /// </summary>
    /// <param name="tileset">The set of graphics, by the old game's name for it.</param>
    /// <param name="block">The block's number in the set.</param>
    /// <param name="shownBy">What shows it, for the error.</param>
    /// <exception cref="InvalidDataException">The graphics draw nothing for it, or are not listed as showing it (<see cref="BlocksDrawn"/>).</exception>
    private void WriteShownByRules(string tileset, int block, string shownBy)
    {
        if (BlockPictureIn(EngineRoomObjects.GraphicsName(tileset), NameInSet(block)) is null)
            throw new InvalidDataException($"The graphics {tileset} are not listed as showing the block {block}, which {shownBy} shows.");
        if (Picture(tileset, block, BlockMirroring.None) is null)
            throw new InvalidDataException($"The graphics {tileset} draw nothing for the block {block}, which {shownBy} shows.");
    }

    /// <summary>
    /// Writes the one picture of a block that is a single stone over several tiles, as a set of graphics draws it, with its
    /// part in front and its maps, for the first set of each colouring a layout drawn with has the block, holds every other
    /// set of that colouring to it, and says the set's colouring.
    /// </summary>
    /// <param name="tileset">The set of graphics, by the old game's name for it.</param>
    /// <param name="whole">The picture as the block's rules give it.</param>
    /// <param name="name">The picture's name in the sets of graphics.</param>
    /// <param name="parts">The blocks it is laid from, by their number in the set: one for each of its tiles, row by row.</param>
    /// <exception cref="InvalidDataException">The graphics are not listed as showing the stone, draw nothing for one of the blocks, or draw it otherwise than another set of the same colouring.</exception>
    private void WriteWhole(string tileset, BlockWholePictureData whole, string name, IReadOnlyList<int> parts)
    {
        if (!_stonesHeld.Add((tileset, name)))
            return;
        string path = BlockPictureIn(EngineRoomObjects.GraphicsName(tileset), name)?.Path
            ?? throw new InvalidDataException($"The graphics {tileset} are not listed as showing the block {name}, which a layout drawn with them has.");
        SayColouringOf(tileset, name);
        foreach (int part in parts)
        {
            if (EngineRoomObjects.BlockPixels(_sheets, tileset, part, mirroredAcross: false, mirroredDown: false) is null)
                throw new InvalidDataException($"The graphics {tileset} draw nothing for the block {part}, which the picture {path} is laid from.");
        }

        BlocksLaidOut Stone(string drawnIn) => Lay(drawnIn, whole.Across, whole.Down, cell => (parts[cell], BlockMirroring.None));
        BlocksLaidOut stone = Stone(tileset);
        if (!_stonesFrom.TryGetValue(path, out string? first))
        {
            _stonesFrom[path] = tileset;
            WriteLaid(path, stone, $"the block of {whole.Across} by {whole.Down} tiles of {tileset}");
            return;
        }

        BlocksLaidOut written = Stone(first);
        if (!SamePixels(written.Behind, stone.Behind) || !SamePixels(written.Front, stone.Front)
            || !EngineBackdropNames.SameRegions(written.Regions, stone.Regions) || !EngineBackdropNames.SameRegions(written.FrontRegions, stone.FrontRegions))
        {
            throw new InvalidDataException($"The graphics {tileset} do not draw the block {name} as {first} draw it, and both are given the picture {path}.");
        }
    }
}
