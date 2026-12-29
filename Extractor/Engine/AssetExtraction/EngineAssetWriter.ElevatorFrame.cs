using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The machine an elevator's pad comes to rest in, a pillar at either side of the pad and the base under it, which the
/// cartridge draws with six blocks of the room (#5538): one thing placed in the room, with a picture for each of the three ways
/// its zaps and lamps are lit, shown by turns.
/// </summary>
/// <remarks>
/// Its zaps and blinking lamps give off light (#4570, the owner's: "The elevator recieval platforms like the one at the top of
/// "business center" should emit light on there electric zaps and blinking surfaces"): what of it changes from picture to
/// picture, the zap leaping in each pillar's window and the lamps blinking on the base, and not the metal about them, which
/// stays as it is. Each lamp lights the room from where it is, those of the pillars to either side and those of the base below,
/// so each has a map of its own beside each picture (<see cref="ElevatorLamps"/>), which its glow in the game's scene names.
/// </remarks>
public sealed partial class EngineAssetWriter
{
    /// <summary>What the machine is called: its folder, its data file and its colourings.</summary>
    private const string ElevatorFrame = "elevator_frame";

    /// <summary>The machine's lamps, each by the column and row of the block of it that holds it and by the name of its map.</summary>
    private static readonly (int Column, int Row, string Map)[] ElevatorLamps =
    [
        (0, 0, "left_zap"), (3, 0, "right_zap"),
        (0, 1, "left_foot"), (1, 1, "left_engine"), (2, 1, "right_engine"), (3, 1, "right_foot"),
    ];

    /// <summary>
    /// Writes the machine an elevator's pad rests in: its pictures, in each colouring of it that the sets of graphics of the rooms
    /// that place one show, with their parts in front and the maps of their lamps, and its data file, whose one look, "idle", goes
    /// round the pictures for as long as the cartridge shows each.
    /// </summary>
    /// <exception cref="InvalidDataException">No room places one, one shows something that is no picture of its own, or a lamp of it is dark in one of its pictures.</exception>
    private void WriteElevatorFrame()
    {
        const string directory = AssetFamilyNames.RoomObjectElevatorPlatformVisualDirectoryName;
        (ElevatorPlatformDraw Draw, int Updates)[] cycle = [.. ElevatorPlatformObjectDefinitions.Cycle.Select(frame => frame.Draw is RoomObjectFrameDraw<ElevatorPlatformDraw> drawn
            ? (drawn.Frame, frame.Updates)
            : throw new InvalidDataException("An elevator's frame shows something that is not a picture of its own."))];
        ElevatorPlatformDraw[] draws = [.. cycle.Select(frame => frame.Draw).Distinct()];
        RoomStateSettings[] states = [.. EngineLayouts.States().Select(placed => placed.State).Where(state => Places(state, setup => setup is ElevatorPlatformSetup))];
        if (states.Length == 0)
            throw new InvalidDataException("No room places an elevator's frame.");
        foreach (RoomStateSettings state in states)
        {
            EngineLayouts.LaidBlocks[] looks = [.. draws.Select(draw => Layouts.Drawn(ElevatorFrame, state,
                [.. Layouts.PatchCells(directory, (ElevatorPlatformDrawKeys.Written.Of(draw), ElevatorPlatformDraws.Family.Shape(draw)))]))];
            for (int look = 0; look < looks.Length; look++)
            {
                string picture = WriteFixturePicture(ElevatorFrame, state, looks[look],
                    PictureSource.Made("the machine an elevator's pad rests in, laid from the blocks the cartridge draws it with"), ElevatorPlatformDrawKeys.Written.Of(draws[look]));
                foreach ((int column, int row, string map) in ElevatorLamps)
                    _tree.WriteMap(EngineAssetTree.MapPath(picture, map), looks[look].Width, looks[look].Height, LitOf(looks, look, column, row),
                        PictureSource.Made("a lamp of the machine an elevator's pad rests in, from its picture"));
            }
        }

        // The frame stands where its room places the elevator's platform.
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States())
        {
            foreach (RoomObjectPlacement placement in state.ObjectPopulation.Placements.ToArray().Where(placement => placement.Setup is ElevatorPlatformSetup))
            {
                Layouts.PlaceFixture(room, state, new FixturePlaceData
                {
                    Kind = "shown", Name = ElevatorFrame, Pictured = ElevatorFrame, Column = placement.Block.X, Row = placement.Block.Y, Columns = 1, Rows = 1, Links = 1,
                });
            }
        }

        new EngineObjectFile<RoomObjectValues>(_tree, $"{FixtureFolder(ElevatorFrame)}.json")
            .With(v => v.PictureOffset = At(0, 0))
            .Timeline("idle", new TimelineData
            {
                Steps = [.. cycle.Select(frame => new TimelineStepData
                {
                    Picture = FixturePicturePath(ElevatorFrame, ElevatorPlatformDrawKeys.Written.Of(frame.Draw)), Updates = frame.Updates,
                })],
                LoopsTo = 0,
            })
            .Write();
    }

    /// <summary>What one block of one of several looks of a thing shows lit: its pixels that are not the same in every look, but for the black ones, the dark behind a zap.</summary>
    /// <param name="looks">The looks, all as large.</param>
    /// <param name="look">The number of the one asked about.</param>
    /// <param name="column">The block's column in it.</param>
    /// <param name="row">The block's row.</param>
    /// <returns>The look's own pixels where the block is lit, clear elsewhere, as large as the whole look.</returns>
    /// <exception cref="InvalidDataException">Nothing of the block is lit.</exception>
    private static RgbaPixel[] LitOf(EngineLayouts.LaidBlocks[] looks, int look, int column, int row)
    {
        RgbaPixel[] pixels = looks[look].Pixels;
        int width = looks[look].Width;
        var lit = new RgbaPixel[pixels.Length];
        for (int at = 0; at < pixels.Length; at++)
        {
            if (at % width / EngineLayouts.Block != column || at / width / EngineLayouts.Block != row)
                continue;
            RgbaPixel pixel = pixels[at];
            if (pixel.A != 0 && (pixel.R | pixel.G | pixel.B) != 0 && looks.Any(other => other.Pixels[at] != pixel))
                lit[at] = pixel;
        }

        return lit.Any(pixel => pixel.A != 0) ? lit : throw new InvalidDataException($"The block {column} across and {row} down of an elevator's frame has no lamp lit in its look {look}.");
    }
}
