using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The lamps on the housings the growing shutters hang from (#4393): the housing is a still thing placed in the room
/// (<see cref="EngineLayouts.GrowingShutterHousing"/>, #5589), and its lamp glows, lighting nothing, as a gate's lamp does: an
/// emission map beside its picture, of the whole lamp where a gate's housing has it, in the cell the shutter
/// is placed on: its red disc and the amber glare on it (the
/// owner's, 2026-12-03: "those two yellow pixels are just a glare on the light, the light is supposed to be red"); the
/// housing's white rivets either side are no lamp. The game adds the map over the picture, so the
/// glare gives off its own colour, and the disc only the red of its own colour: its brown-red with its own added came
/// out orange, the red alone adds up to red.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Whether <paramref name="path"/> is a picture of a housing a growing shutter hangs from.</summary>
    /// <param name="path">A picture's path in the asset tree.</param>
    private static bool IsShutterHousingPicture(string path) =>
        path.StartsWith($"{FixtureFolder(EngineLayouts.GrowingShutterHousing)}/", StringComparison.Ordinal);

    /// <summary>Writes the emission map of each housing a growing shutter hangs from.</summary>
    /// <exception cref="InvalidDataException">No room places a growing shutter, one is placed by its setup or hangs from no housing, or a housing shows no lamp lit.</exception>
    private void WriteShutterLampGlows()
    {
        // Each picture of a housing, with how far from its left the cell its shutter hangs from begins.
        var housings = new HashSet<(string Picture, int Left)>();
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States())
        {
            foreach (RoomEnemyPlacement placement in state.EnemyPopulation.Placements.ToArray())
            {
                if (placement.DefinitionId != EnemyDefinitionId.ShutterGrowing)
                    continue;
                Position16<RoomPixels> at = placement.Placing is EnemyPlacedAt placed
                    ? placed.Position
                    : throw new InvalidDataException($"A growing shutter in {room.Name} is placed by its setup, not at a place.");
                int column = at.X / EngineLayouts.Block, row = at.Y / EngineLayouts.Block;
                ThingInBlocks housing = EngineLayouts.ThingsInBlocks.SingleOrDefault(thing => thing.Name == EngineLayouts.GrowingShutterHousing
                        && thing.IsDrawnIn(room, state) && thing.Row == row && column >= thing.Column && column < thing.Column + thing.Cells[0].Length)
                    ?? throw new InvalidDataException($"The growing shutter at {at.X}, {at.Y} in {room.Name} hangs from no housing.");
                housings.Add(($"{FixturePictureFolder(housing.Name, GraphicsFolder(state))}/{housing.Name}.png", (column - housing.Column) * EngineLayouts.Block));
            }
        }

        if (housings.Count == 0)
            throw new InvalidDataException("No room places a growing shutter, to light the lamp of its housing.");
        foreach ((string housing, int left) in housings)
        {
            RgbaPixel[] pixels = _tree.ReadPicture(housing, out Extent16<ImagePixels> size);
            var emission = new RgbaPixel[pixels.Length];
            bool lit = false;
            for (int i = 0; i < pixels.Length; i++)
            {
                (int x, int y) = (i % size.X - left, i / size.X);
                if (x is < LampLeft or > LampRight || y is < LampTop or > LampBottom || pixels[i].A == 0
                    || !IsLampColour((pixels[i].R << 16) | (pixels[i].G << 8) | pixels[i].B))
                    continue;
                emission[i] = (pixels[i].R << 16 | pixels[i].G << 8 | pixels[i].B) == LampDark
                    ? pixels[i] with { G = 0, B = 0 }
                    : pixels[i];
                lit = true;
            }

            if (!lit)
                throw new InvalidDataException($"The housing {housing} a growing shutter hangs from shows no lamp lit.");
            _tree.WriteMap(EngineAssetTree.EmissionPath(housing), size.X, size.Y, emission, PictureSource.Made("what of a shutter's housing gives off light: its lamps, from its picture"));
        }

        // The housing's lamp is its red disc and the glare on it; white is the rivets'.
        static bool IsLampColour(int colour) => colour is LampDark or 0xffb500;
    }
}
