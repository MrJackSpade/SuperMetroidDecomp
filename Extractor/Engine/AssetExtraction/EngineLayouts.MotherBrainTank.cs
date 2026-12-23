using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The cells of Mother Brain's tank, whose pictures are those of a thing placed in her room for each look of the tank (#5543).</summary>
internal sealed partial class EngineLayouts
{
    /// <summary>How many cells the tank is across and down, and how many of them lie left of the block its glass is placed at, the last of its first row.</summary>
    private const int TankCells = 4, TankLeft = TankCells - 1;

    /// <summary>
    /// The cells of the level of <paramref name="state"/> that draw Mother Brain's tank, by their number, row by row; none in a room
    /// without it. They are open and show no picture at all, where another thing's cells show the clear one: the breaking glass
    /// makes some of them solid, showing the clear picture, and a solid cell laid over an open one that shows the same is taken for a
    /// wall nobody sees, which light passes (<c>Terrain.ApplyPatch</c>). The tank's stop light.
    /// </summary>
    /// <param name="state">The state, whose room objects are searched for the glass.</param>
    /// <param name="level">Its level.</param>
    private static HashSet<int> CellsOfTank(RoomStateSettings state, RoomLevel level)
    {
        var cells = new HashSet<int>();
        foreach (RoomObjectPlacement placement in state.ObjectPopulation.Placements.Span)
        {
            if (placement.Setup is not MotherBrainGlassSetup)
                continue;
            for (int down = 0; down < TankCells; down++)
            {
                for (int across = 0; across < TankCells; across++)
                    cells.Add((placement.Block.Y + down) * level.Size.X + placement.Block.X - TankLeft + across);
            }
        }

        return cells;
    }

    /// <summary>What Mother Brain's tank looks like once changes are laid over it: the level's blocks, with those of the changes in place of theirs.</summary>
    /// <param name="state">The state of her room whose level it is, drawn in its set of graphics.</param>
    /// <param name="block">The block the glass is placed at.</param>
    /// <param name="changes">The changes' blocks, counted from <paramref name="block"/>; of two at one place the later counts. One that draws nothing leaves its cell clear.</param>
    /// <exception cref="InvalidDataException">A change reaches outside the tank.</exception>
    internal LaidBlocks DrawnTank(RoomStateSettings state, Position16<RoomBlocks> block, IReadOnlyList<PatchCell> changes)
    {
        var shown = new Dictionary<(int Across, int Down), PatchCell>();
        for (int down = 0; down < TankCells; down++)
        {
            for (int across = -TankLeft; across <= 0; across++)
                shown[(across, down)] = AsLevel(state, block, across, down);
        }

        foreach (PatchCell change in changes)
        {
            if (!shown.ContainsKey((change.Across, change.Down)))
                throw new InvalidDataException($"The breaking glass of Mother Brain's tank changes the block {change.Across} across and {change.Down} down from its own, which is none of the tank's.");
            shown[(change.Across, change.Down)] = change;
        }

        LaidBlocks laid = LaidBlocks.Empty(TankCells * Block, TankCells * Block);
        foreach (((int across, int down), PatchCell cell) in shown)
        {
            if (cell.Block is int drawn)
                Lay(laid, across + TankLeft, down, state.GraphicsSet.ToString(), drawn, cell.Mirroring);
        }

        return laid;
    }
}
