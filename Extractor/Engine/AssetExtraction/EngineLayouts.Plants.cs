using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The plants of Brinstar that seize Samus, as the rooms' levels have them: their blocks, the patches of their looks, and what is drawn of each.</summary>
internal sealed partial class EngineLayouts
{
    /// <summary>The old game's plant that a kind of air is, or null for air that is no plant.</summary>
    /// <param name="air">What a block of special air does to whoever is in it.</param>
    internal static SamusEaterObjectDefinition? PlantOf(SpecialAirReaction air) => SpecialAirReactions.InsideOf(air).Plant;

    /// <summary>The name a plant's look goes by in the names of its patches and in its data.</summary>
    /// <param name="look">One of the frames the old game draws a plant with.</param>
    internal static string PlantLook(SamusEaterDraw look) => EngineSheets.FileName(look.ToString());

    /// <summary>The data file of the block a plant of one kind is, as the layouts name it.</summary>
    /// <param name="air">The special air that is the plant's block, on the floor or the ceiling.</param>
    internal static string PlantBlockFile(SpecialAirReaction air) => $"blocks/air_{EngineSheets.FileName(air.ToString())}.json";

    /// <summary>The looks of a plant other than the one the level has it in: those it chews with, and the one it is let go with.</summary>
    /// <param name="plant">The old game's plant, of the floor or of the ceiling.</param>
    internal static IEnumerable<SamusEaterDraw> PlantLooks(SamusEaterObjectDefinition plant) =>
        plant.Chew.Select(frame => frame.Image).Append(plant.Released).Where(look => look != plant.Idle).Distinct();

    /// <summary>
    /// The name, in the plants' data and in the names of their patches, of a plant that has chewed and waits again. It looks as one
    /// that has not chewed yet, and the X-ray scope sees more of it (<see cref="PatchPlant"/>).
    /// </summary>
    internal const string PlantWaitingAgain = "waiting_again";

    /// <summary>A plant of a layout: the state of its room the layout was built for, and which of the two kinds it is.</summary>
    /// <param name="State">The state, whose set of graphics draws it.</param>
    /// <param name="Kind">The old game's plant, of the floor or of the ceiling.</param>
    internal readonly partial record struct PlacedPlant(RoomStateSettings State, SamusEaterObjectDefinition Kind);

    /// <summary>Every plant that seizes Samus of every layout built, in the order they were found.</summary>
    internal IReadOnlyList<PlacedPlant> Plants => _plants;

    /// <summary>The plants found so far (<see cref="Plants"/>).</summary>
    private readonly List<PlacedPlant> _plants = [];

    /// <summary>
    /// Gives a layout the patches of one plant: for each of its looks but the one the level has it in, what kind of block
    /// each of those the old game draws over it then is. They are named for where the plant's block is. What is seen there
    /// is the plant in that look, a thing placed in the room and shown while the patch is applied (<see cref="DrawnPlant"/>, #5542).
    /// One patch more is the plant once it has chewed and waits again (<see cref="PlantWaitingAgain"/>): the thing seen of it is the one
    /// that waits, and its blocks do what the level's do. The X-ray scope sees nothing of a plant's open air: the middle of its
    /// leaves as the level has it, and the middle of its mouth while it chews and stays shut. The old game draws the leaves as spike air
    /// from the first chew on, which the scope's table does not list ($91:D2D6), so their middle is then seen as it is shown (#5652).
    /// </summary>
    /// <param name="room">The room the plant grows in.</param>
    /// <param name="state">The state whose layout is patched.</param>
    /// <param name="x">The column of the plant's block, from the level's left.</param>
    /// <param name="y">Its row, from the level's top.</param>
    /// <param name="kind">The special air that block is; air that is no plant throws.</param>
    private void PatchPlant(RoomDefinition room, RoomStateSettings state, int x, int y, SpecialAirReaction kind)
    {
        SamusEaterObjectDefinition plant = PlantOf(kind) ?? throw new InvalidDataException($"The air {kind} is no plant.");
        _plants.Add(new PlacedPlant(state, plant));
        foreach ((string name, SamusEaterDraw look) in PlantLooks(plant).Select(shown => (PlantLook(shown), shown)).Append((PlantWaitingAgain, plant.Idle)))
        {
            Patch(room, state, $"plant_{x}_{y}_{name}", new Position16<RoomBlocks>(x, y),
                CellsOfPlant(look).Select(cell => cell with { Block = null, Mirroring = BlockMirroring.None, ShownByAThing = true, AirSeenAsNothing = true }));
        }
    }

    /// <summary>The blocks the old game draws a plant with in one of its looks, counted from the plant's block.</summary>
    /// <param name="look">The look.</param>
    private IEnumerable<PatchCell> CellsOfPlant(SamusEaterDraw look) =>
        PatchCells(AssetFamilyNames.RoomObjectSamusEaterVisualDirectoryName,
            (RoomObjectSamusEaterFrames.VisualId(look), SamusEaterObjectDraws.Family.Shape(look)));

    /// <summary>What a plant's blocks draw of it in one of its looks, from the first of them, as <see cref="DrawnInTurn(string, RoomStateSettings, IReadOnlyList{PatchCell})"/> gives it.</summary>
    /// <param name="plant">The plant, whose room's state says the set of graphics.</param>
    /// <param name="look">The look, one of its kind's.</param>
    internal (IReadOnlyList<LaidBlocks> Pictures, int Updates) DrawnPlant(PlacedPlant plant, SamusEaterDraw look)
    {
        PatchCell[] cells = [.. CellsOfPlant(look)];
        int left = cells.Min(cell => cell.Across), top = cells.Min(cell => cell.Down);
        return DrawnInTurn(PlantLook(look), plant.State, [.. cells.Select(cell => cell with { Across = cell.Across - left, Down = cell.Down - top })]);
    }

    /// <summary>
    /// What the blocks of a state of its room draw of a thing whose blocks step through pictures (<see cref="ThingInBlocks.Moves"/>),
    /// as <see cref="DrawnInTurn(string, RoomStateSettings, IReadOnlyList{PatchCell})"/> gives it.
    /// </summary>
    /// <param name="thing">The thing.</param>
    /// <param name="state">A state of its room, whose level is drawn in its own set of graphics.</param>
    /// <exception cref="InvalidDataException">One of its cells draws nothing in that state.</exception>
    internal (IReadOnlyList<LaidBlocks> Pictures, int Updates) DrawnInTurn(ThingInBlocks thing, RoomStateSettings state)
    {
        RoomLevel level = _levels.Get(state.Level);
        var cells = new List<PatchCell>();
        foreach ((int column, int row) in CellsOf(thing, level))
        {
            RoomTerrainBlock block = level.Foreground[row * level.Size.X + column];
            if (block.Appearance.Shows != RoomBlockShown.Block)
                throw new InvalidDataException($"The block at column {column}, row {row} of {thing.Room.Name} draws nothing of {thing.Name}.");
            cells.Add(new PatchCell(column - thing.Column, row - thing.Row, block.Collision, block.Appearance.Block, block.Appearance.Mirroring));
        }

        return DrawnInTurn(thing.Name, state, cells);
    }

    /// <summary>
    /// What blocks that step through pictures together draw in the set of graphics of a state of a room: one picture of them all for
    /// each of theirs, in turn, and how many updates each shows. A block among them that has one picture shows it in every one.
    /// </summary>
    /// <param name="name">What the thing they draw is called, for the error.</param>
    /// <param name="state">The state, whose effects say which of the set's animations are going.</param>
    /// <param name="cells">The blocks, none left of the first or above it.</param>
    /// <exception cref="InvalidDataException">One of them draws nothing in that set, or they do not keep time with one another.</exception>
    private (IReadOnlyList<LaidBlocks> Pictures, int Updates) DrawnInTurn(string name, RoomStateSettings state, IReadOnlyList<PatchCell> cells)
    {
        string tileset = state.GraphicsSet.ToString();
        _moving = MovedIn(state);
        var drawn = new List<(PatchCell Cell, IReadOnlyList<string> Frames)>();
        (int Count, int Updates) round = (1, 1);
        foreach (PatchCell cell in cells)
        {
            int block = cell.Block ?? throw new InvalidDataException($"The block {cell.Across} across and {cell.Down} down of {name} draws nothing of it.");
            if (EngineRoomObjects.BlockPixels(_sheets, tileset, block, mirroredAcross: false, mirroredDown: false) is not null)
            {
                drawn.Add((cell, [EngineRoomObjects.BlockFrame(block)]));
                continue;
            }

            (List<(string Frame, string Shown)> steps, int updates, _) = MovingFrames(tileset, block)
                ?? throw new InvalidDataException($"The block {cell.Across} across and {cell.Down} down of {name} draws nothing of it in {tileset}.");
            if (round != (1, 1) && round != (steps.Count, updates))
                throw new InvalidDataException($"The blocks of {name} do not keep time with one another in {tileset}.");
            round = (steps.Count, updates);
            drawn.Add((cell, [.. steps.Select(step => step.Frame)]));
        }

        var pictures = new List<LaidBlocks>();
        for (int at = 0; at < round.Count; at++)
        {
            LaidBlocks laid = LaidBlocks.Empty((cells.Max(cell => cell.Across) + 1) * Block, (cells.Max(cell => cell.Down) + 1) * Block);
            foreach ((PatchCell cell, IReadOnlyList<string> frames) in drawn)
            {
                string frame = frames[frames.Count == 1 ? 0 : at];
                if (!Lay(laid, cell.Across, cell.Down, tileset, frame, cell.Mirroring))
                    throw new InvalidDataException($"The graphics {tileset} have no picture named {frame}, which {name} is drawn with.");
            }

            pictures.Add(laid);
        }

        return (pictures, round.Updates);
    }
}
