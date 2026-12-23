using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The tiles several sets of graphics draw alike, each one picture in <c>tiles/shared</c>, whichever sets show it (#5553).
/// </summary>
internal sealed partial class EngineLayouts
{
    /// <summary>The folder of the pictures several sets of graphics share. A picture that is one set's own lies in the folder of that set.</summary>
    private const string SharedTilesFolder = "tiles/shared/";

    /// <summary>Both of Brinstar's sets of graphics.</summary>
    private static readonly string[] Brinstar = ["green_blue_brinstar", "red_brinstar_kraid"];

    /// <summary>Brinstar's sets and Tourian's, whose elevators are built alike.</summary>
    private static readonly string[] BrinstarAndTourian = ["green_blue_brinstar", "red_brinstar_kraid", "tourian"];

    /// <summary>Norfair's sets, of its hot rooms and of the others.</summary>
    private static readonly string[] Norfair = ["heated_norfair", "unheated_norfair"];

    /// <summary>The Wrecked Ship's sets, without its power and with it.</summary>
    private static readonly string[] WreckedShip = ["wrecked_ship_power_off", "wrecked_ship_power_on"];

    /// <summary>The sets whose pink spikes move.</summary>
    private static readonly string[] HeatedNorfairAndPoweredShip = ["heated_norfair", "wrecked_ship_power_on"];

    /// <summary>Maridia's sets.</summary>
    private static readonly string[] Maridia = ["sandless_maridia", "sandy_maridia"];

    /// <summary>The two sets the old Tourian under Crateria is drawn in.</summary>
    private static readonly string[] OldCrateria = ["lower_crateria", "old_tourian"];

    /// <summary>
    /// The pictures several sets of graphics draw alike, pixel for pixel, with the same part in front and the same maps beside
    /// it: each one's name, for what it shows, the name of the picture in a set, its block's number and, of one that moves, its
    /// step, and the sets that draw it so. A number says nothing by itself: the same one is another drawing in other sets, and
    /// one drawing has other numbers. The writers hold every picture given one name to one drawing (<see cref="HoldToShared"/>).
    /// What a set draws as one of them turned around is listed apart (<see cref="TilesDrawnTurned"/>).
    /// <para>
    /// What a set draws like another and is not here keeps its own picture for a reason. A picture whose maps differ
    /// between two sets is two. The pictures of the blocks that react are named by their colourings, the blocks'
    /// rules being one file for every set (<see cref="BlocksDrawn"/>), and are not listed here. And
    /// two of the hot rooms' are kept apart from the drawing they are like, since the game tells rock by which pictures a room
    /// shows more on solid tiles than on open ones (its <c>RockByPictures</c>): the block 1023, black that is solid and not rock in
    /// the Double Chamber, where the block 129 is black rock, and the block 128, black that is open in the Three Musketeers'
    /// room, where the block 68 is black rock.
    /// </para>
    /// </summary>
    private static readonly (string Name, string Drawn, string[] Sets)[] TilesDrawnAlike =
    [
        // Black, all of it behind the room's things, and black, all of it in front of them.
        ("black_behind", "31", ["blue_ceres_ridley", "white_ceres_ridley"]),
        ("black_behind", "128", ["crocomire", "lower_crateria", "unheated_norfair"]),
        ("black_behind", "68",
            ["green_blue_brinstar", "heated_norfair", "kraid", "lower_crateria", "mother_brain", "red_brinstar_kraid", "sandless_maridia",
             "tourian", "unheated_norfair", "upper_crateria", "wrecked_ship_power_off", "wrecked_ship_power_on"]),
        ("black_in_front", "129",
            ["draygon", "green_blue_brinstar", "heated_norfair", "lower_crateria", "red_brinstar_kraid", "statues_hall", "tourian",
             "upper_crateria"]),
        ("black_in_front", "1023", ["green_blue_brinstar", "lower_crateria", "old_tourian", "red_brinstar_kraid", "unheated_norfair"]),
        ("black_in_front", "269", Norfair),
        ("black_in_front", "325", ["kraid"]),

        // The Chozo sitting in the Bowling Alley, which power bombs break block by block.
        ("bowling_alley_chozo_top_middle", "69", WreckedShip),
        ("bowling_alley_chozo_top_right", "70", WreckedShip),
        ("bowling_alley_chozo_bottom_left", "71", WreckedShip),
        ("bowling_alley_chozo_bottom_middle", "72", WreckedShip),
        ("bowling_alley_chozo_bottom_right", "73", WreckedShip),
        ("bowling_alley_chozo_middle_left", "100", WreckedShip),
        ("bowling_alley_chozo_middle", "101", WreckedShip),
        ("bowling_alley_chozo_middle_right", "102", WreckedShip),

        // Spikes, by the step of their round; those at rest show the first.
        ("spikes_blue_upright_0", "86_vertical_spikes_idle_0", Brinstar),
        ("spikes_blue_upright_1", "86_vertical_spikes_idle_1", Brinstar),
        ("spikes_blue_upright_2", "86_vertical_spikes_idle_2", Brinstar),
        ("spikes_pink_upright_0", "86_vertical_spikes_idle_0", HeatedNorfairAndPoweredShip),
        ("spikes_pink_upright_0", "86", ["wrecked_ship_power_off"]),
        ("spikes_pink_upright_1", "86_vertical_spikes_idle_1", HeatedNorfairAndPoweredShip),
        ("spikes_pink_upright_2", "86_vertical_spikes_idle_2", HeatedNorfairAndPoweredShip),
        ("spikes_pink_lying_0", "156_horizontal_spikes_idle_0", HeatedNorfairAndPoweredShip),
        ("spikes_pink_lying_0", "156", ["wrecked_ship_power_off"]),
        ("spikes_pink_lying_1", "156_horizontal_spikes_idle_1", HeatedNorfairAndPoweredShip),
        ("spikes_pink_lying_2", "156_horizontal_spikes_idle_2", HeatedNorfairAndPoweredShip),

        // The stands items' orbs lie on.
        ("pedestal_blue", "93", Brinstar),
        ("pedestal_pink", "93", ["heated_norfair", "wrecked_ship_power_off", "wrecked_ship_power_on"]),
        ("pedestal_green", "93", OldCrateria),

        // The passage through a door in a floor or a ceiling.
        ("door_passage_pink", "98",
            ["green_blue_brinstar", "heated_norfair", "lower_crateria", "old_tourian", "red_brinstar_kraid", "sandless_maridia", "sandy_maridia",
             "tourian", "unheated_norfair", "upper_crateria", "wrecked_ship_power_off", "wrecked_ship_power_on"]),
        ("door_passage_pink_shaded", "99",
            ["crocomire", "green_blue_brinstar", "heated_norfair", "lower_crateria", "old_tourian", "red_brinstar_kraid", "sandless_maridia",
             "sandy_maridia", "tourian", "unheated_norfair", "upper_crateria", "wrecked_ship_power_off", "wrecked_ship_power_on"]),

        // Metal.
        ("grilled_panel_blue", "95", Brinstar),
        ("grey_pole", "328", Norfair),

        // The shaft an elevator rides in.
        ("elevator_shaft_dark", "103", BrinstarAndTourian),
        ("elevator_shaft_grey", "104", BrinstarAndTourian),
        ("elevator_shaft_edge", "105", BrinstarAndTourian),
        ("elevator_shaft_blue_light", "107",
            ["green_blue_brinstar", "heated_norfair", "red_brinstar_kraid", "sandless_maridia", "tourian", "unheated_norfair"]),
        ("elevator_shaft_end_dark", "108", BrinstarAndTourian),
        ("elevator_shaft_end_grey", "109", BrinstarAndTourian),
        ("elevator_shaft_end_edge", "110", BrinstarAndTourian),

        // Girders, pipes and bricks.
        ("girder_blue_left_end", "111", Brinstar),
        ("girder_blue", "112", Brinstar),
        ("girder_blue_right_end", "113", Brinstar),
        ("twin_pipes_blue_left_end", "122", Brinstar),
        ("twin_pipes_blue", "123", Brinstar),
        ("twin_pipes_blue_right_end", "124", Brinstar),
        ("bricks_blue_left_end", "125", Brinstar),
        ("bricks_blue", "126", Brinstar),
        ("bricks_blue_right_end", "127", Brinstar),
        ("pipe_blue_lying_riveted", "157", Brinstar),
        ("pipe_blue_lying", "158", Brinstar),
        ("pipe_blue_upright_riveted", "189", Brinstar),
        ("pipe_blue_upright", "190", Brinstar),
        ("ribbed_pipe_blue", "187", Brinstar),
        ("lattice_dome_blue_left", "498", ["green_blue_brinstar"]),
        ("lattice_dome_blue_left", "497", ["red_brinstar_kraid"]),
        ("lattice_dome_blue_right", "499", ["green_blue_brinstar"]),
        ("lattice_dome_blue_right", "498", ["red_brinstar_kraid"]),

        // Rough rock.
        ("rough_rock_pink", "173", ["heated_norfair", "wrecked_ship_power_off", "wrecked_ship_power_on"]),
        ("rough_rock_blue", "173", ["red_brinstar_kraid", "tourian"]),

        // The dark blue of Norfair's caves, and where it gives way to black.
        ("norfair_gloom", "270", Norfair),
        ("norfair_gloom_along_top_and_left", "274", Norfair),
        ("norfair_gloom_along_top", "275", Norfair),
        ("norfair_gloom_along_left", "276", Norfair),
        ("norfair_gloom_in_top_left_corner", "278", Norfair),
        ("norfair_gloom_along_top_and_bottom", "280", Norfair),
        ("norfair_gloom_stepping_down_left", "282", Norfair),
        ("norfair_gloom_deep_top_and_left", "304", ["heated_norfair"]),
        ("norfair_gloom_deep_top_and_left", "314", Norfair),
        ("norfair_gloom_in_bottom_right", "306", Norfair),
        ("norfair_gloom_deep_top", "310", Norfair),
        ("norfair_gloom_open_at_right", "311", Norfair),
        ("norfair_gloom_open_at_top", "312", Norfair),
        ("norfair_gloom_along_top_and_half_left", "315", Norfair),
        ("norfair_gloom_in_bottom_corners", "316", Norfair),

        // What Draygon's room and Tourian are both built of.
        ("green_dome", "316", ["draygon"]),
        ("green_dome", "296", ["tourian"]),
        ("green_glow_edge", "361", ["draygon"]),
        ("green_glow_edge", "397", ["draygon"]),
        ("green_glow_edge", "323", ["tourian"]),
        ("green_glow_edge", "353", ["tourian"]),

        // Maridia's sand.
        ("sand_1", "474", Maridia),
        ("sand_2", "528", Maridia),
        ("sand_3", "531", Maridia),
        ("sand_4", "570", Maridia),
        ("sand_5", "571", Maridia),

        // What Crateria's old Tourian is built of.
        ("dark_girder", "862", OldCrateria),
        ("dark_pipe_joint", "893", OldCrateria),
        ("dark_pipe", "894", OldCrateria),
    ];

    /// <summary>A quarter turn clockwise.</summary>
    private const PictureTurn QuarterClockwise = PictureTurn.SwapAxes | PictureTurn.FlipX;

    /// <summary>A quarter turn anticlockwise.</summary>
    private const PictureTurn QuarterAnticlockwise = PictureTurn.SwapAxes | PictureTurn.FlipY;

    /// <summary>
    /// What a set of graphics draws as a picture of <see cref="TilesDrawnAlike"/> turned around, pixel for pixel, with the same
    /// part in front and the same maps beside it turned the same way: the shared picture's name, the name of the picture in the
    /// set, how the shared one is turned to be it, and the sets that draw it so. The tile that shows it names the shared picture
    /// and its turn, as one the level mirrors does (#5554).
    /// </summary>
    private static readonly (string Name, string Drawn, PictureTurn Turn, string[] Sets)[] TilesDrawnTurned =
    [
        ("norfair_gloom_in_bottom_corners", "283", QuarterAnticlockwise, ["heated_norfair"]),
        ("norfair_gloom_deep_top", "309", QuarterAnticlockwise, ["heated_norfair"]),
        ("norfair_gloom_along_top_and_bottom", "313", QuarterAnticlockwise, ["heated_norfair"]),
        ("green_glow_edge", "265", QuarterAnticlockwise, ["draygon"]),
        ("green_glow_edge", "364", QuarterAnticlockwise, ["draygon"]),
        ("green_glow_edge", "289", QuarterClockwise, ["tourian"]),
        ("green_glow_edge", "354", QuarterClockwise, ["tourian"]),
    ];

    /// <summary>
    /// Each picture of <see cref="TilesDrawnAlike"/> and <see cref="TilesDrawnTurned"/>, by a set of graphics that draws it and the
    /// name of the picture in that set, with how it is turned to be what the set draws.
    /// </summary>
    private static readonly Dictionary<(string Set, string Drawn), TilePicture> SharedTiles = TilesDrawnAlike
        .Select(tile => (tile.Name, tile.Drawn, Turn: PictureTurn.None, tile.Sets)).Concat(TilesDrawnTurned)
        .SelectMany(tile => tile.Sets.Select(set => (Drawn: (set, tile.Drawn), Shown: new TilePicture($"{SharedTilesFolder}{tile.Name}.png", tile.Turn))))
        .ToDictionary(tile => tile.Drawn, tile => tile.Shown);

    /// <summary>
    /// The set of graphics and the picture of its sheet each shared picture, or block's in one colouring, was written from, by its
    /// path, with how the picture is turned to be what that set draws.
    /// </summary>
    private readonly Dictionary<string, (string Tileset, string Frame, PictureTurn Turn)> _sharedTilesFrom = new(StringComparer.Ordinal);

    /// <summary>The pictures of the sets' sheets held to the shared picture they are given as.</summary>
    private readonly HashSet<(string Tileset, string Frame)> _heldToShared = [];

    /// <summary>
    /// A picture of a set of graphics as the assets have it: in the set's own folder, or the one it shares with other sets
    /// (<see cref="TilesDrawnAlike"/>), turned where the set draws it so (<see cref="TilesDrawnTurned"/>), or, of a block that
    /// reacts, that of the set's colouring of it (<see cref="BlocksDrawn"/>).
    /// </summary>
    /// <param name="tileset">The set of graphics, by the old game's name for it.</param>
    /// <param name="drawn">The picture's name in the set: its block's number and, of one that moves, its step.</param>
    /// <returns>The picture, whether or not it is written, and how it is turned to be what the set draws.</returns>
    private static TilePicture DrawnAs(string tileset, string drawn)
    {
        string set = EngineSheets.FileName(tileset);
        if (BlockPictureIn(set, drawn) is { } ofBlock)
            return new TilePicture(ofBlock.Path, PictureTurn.None);
        return SharedTiles.TryGetValue((set, drawn), out TilePicture shared) ? shared : new TilePicture($"tiles/{set}/{drawn}.png", PictureTurn.None);
    }

    /// <summary>
    /// What a set of graphics draws, turned back to be the picture it is given as (<see cref="DrawnAs"/>): the same where that
    /// is not turned.
    /// </summary>
    /// <typeparam name="TPixel">What is kept for each pixel.</typeparam>
    /// <param name="pixels">The pixels of a tile as the set draws it, row by row, which are left as they are; null for none.</param>
    /// <param name="turn">How the picture is turned to be what the set draws.</param>
    private static TPixel[]? TurnedBack<TPixel>(TPixel[]? pixels, PictureTurn turn)
    {
        if (pixels is null || turn == PictureTurn.None)
            return pixels;
        var back = new TPixel[pixels.Length];
        PictureTurns.Turn<TPixel>(pixels, Block, Block, PictureTurns.Undoing(turn), back);
        return back;
    }

    /// <summary>
    /// Holds a set's picture to the shared one, or the block's in one colouring, it is given as: it must draw the same, turned as it is said to be, its part in front
    /// and its maps of regions with it, as the picture written. One that is the set's own is held to nothing.
    /// </summary>
    /// <param name="drawn">The picture (<see cref="DrawnAs"/>).</param>
    /// <param name="tileset">The set of graphics, by the old game's name for it.</param>
    /// <param name="frame">The picture's name on the set's sheet.</param>
    /// <exception cref="InvalidDataException">The set draws something else than the set the picture was written from.</exception>
    private void HoldToShared(TilePicture drawn, string tileset, string frame)
    {
        string path = drawn.Name;
        bool shared = path.StartsWith(SharedTilesFolder, StringComparison.Ordinal) || path.StartsWith(BlockTilesFolder, StringComparison.Ordinal);
        if (!shared || !_heldToShared.Add((tileset, frame)))
            return;
        if (!_sharedTilesFrom.TryGetValue(path, out (string Tileset, string Frame, PictureTurn Turn) first))
        {
            _sharedTilesFrom[path] = (tileset, frame, drawn.Turn);
            return;
        }

        // What each of the two draws, turned back to be the picture both are given.
        RgbaPixel[]? Whole((string Tileset, string Frame, PictureTurn Turn) one) => TurnedBack(NamedBlockPixels(one.Tileset, one.Frame), one.Turn);
        RgbaPixel[]? Front((string Tileset, string Frame, PictureTurn Turn) one) =>
            TurnedBack(EngineRoomObjects.NamedBlockFrontPixels(_sheets, one.Tileset, one.Frame, false, false), one.Turn);
        int[]? Regions((string Tileset, string Frame, PictureTurn Turn) one) =>
            TurnedBack(EngineRoomObjects.NamedBlockRegions(_sheets, one.Tileset, one.Frame, false, false), one.Turn);
        int[]? FrontRegions((string Tileset, string Frame, PictureTurn Turn) one) =>
            TurnedBack(EngineRoomObjects.NamedBlockFrontRegions(_sheets, one.Tileset, one.Frame, false, false), one.Turn);

        (string Tileset, string Frame, PictureTurn Turn) own = (tileset, frame, drawn.Turn);
        if (!SamePixels(Whole(first), Whole(own)) || !SamePixels(Front(first), Front(own))
            || !EngineBackdropNames.SameRegions(Regions(first), Regions(own)) || !EngineBackdropNames.SameRegions(FrontRegions(first), FrontRegions(own)))
        {
            throw new InvalidDataException($"The graphics {tileset} do not draw {frame} as {first.Tileset} draw {first.Frame}, and both are given the picture {path}.");
        }
    }

    /// <summary>Whether two pictures show the same: what colour a clear pixel has is not seen.</summary>
    /// <param name="one">The one's pixels, or null for no picture.</param>
    /// <param name="other">The other's.</param>
    private static bool SamePixels(RgbaPixel[]? one, RgbaPixel[]? other) => one is null || other is null
        ? one is null && other is null
        : one.Length == other.Length && one.Zip(other).All(pixel => pixel.First == pixel.Second || (pixel.First.A == 0 && pixel.Second.A == 0));
}
