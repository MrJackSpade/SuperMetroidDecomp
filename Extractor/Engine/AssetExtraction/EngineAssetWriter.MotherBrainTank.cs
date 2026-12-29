using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The tank of Mother Brain's room as it is seen (#5543): one picture for each look the breaking of its glass gives it, which the
/// cartridge drew into the room's blocks, four across and four down. The room places a still thing for each look, shown while the
/// change to its layout that is that look is applied and the next is not. What is left once the glass is gone falls in three parts
/// with the pipes of the tank, so it is three things: a side, the same side turned left for right, and the foot.
/// <para>The glass gives off light from its surface (#4615, the owner's: "I want mother brains first stage glass shell to emit light
/// on its surface"): the blues of the glass and the white glints where they touch it, and not the wires and the stand within it.
/// Each cell of the tank whose glass glows is a map of its own beside the look's picture, for each threw a light of its own when
/// the tank was the room's tiles, and one light thrown from the whole would be a small part of theirs together.</para>
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>What the tank is called while any of its glass is left, and what is left of it after.</summary>
    private const string MotherBrainTank = "mother_brain_tank", MotherBrainTankRim = "mother_brain_tank_rim";

    /// <summary>Where the pictures of the tank come from, for their tags.</summary>
    private static PictureSource TankSource { get; } =
        PictureSource.Made("a look of Mother Brain's tank, laid from the blocks of her room's level and of the changes that break it");

    /// <summary>What the tank calls the look that <paramref name="draw"/> gives it, which its picture is named too.</summary>
    /// <param name="draw">What the glass draws: how much of it is broken.</param>
    private static string TankLook(MotherBrainGlassDraw draw) => EngineSheets.FileName(draw.ToString());

    /// <summary>The path of a picture of the tank in one set of graphics, or, with what stands for the set, in the set of the room that shows it.</summary>
    /// <param name="thing">Which of the two things it is of.</param>
    /// <param name="graphics">The set's name as the game's files write it, or <see cref="EngineRoomObjects.GraphicsPlaceholder"/>.</param>
    /// <param name="picture">What the picture is called.</param>
    private static string TankPicture(string thing, string graphics, string picture) => $"{FixtureFolder(thing)}/{graphics}/{picture}.png";

    /// <summary>
    /// Writes the picture of the look that <paramref name="draw"/> gives the tank, in the set of graphics of a state of its room, with
    /// what of its glass gives off light; or, once the glass is gone, the pictures of the parts that are left.
    /// </summary>
    /// <param name="state">The state.</param>
    /// <param name="draw">What the glass draws; one that leaves nothing of the tank has no picture.</param>
    /// <param name="block">The block the glass stands at.</param>
    /// <param name="changes">The blocks the changes so far have laid over the level's, counted from <paramref name="block"/>.</param>
    /// <exception cref="InvalidDataException">The look shows no glass to light, or what is left of the tank is not a side, its mirror and a foot.</exception>
    private void WriteMotherBrainTankLook(RoomStateSettings state, MotherBrainGlassDraw draw, Position16<RoomBlocks> block, IReadOnlyList<EngineLayouts.PatchCell> changes)
    {
        if (draw == MotherBrainGlassStageDefinitions.ClearedImage)
            return;
        EngineLayouts.LaidBlocks drawn = Layouts.DrawnTank(state, block, changes);
        if (draw == MotherBrainGlassStageDefinitions.ShatteredImage)
        {
            WriteTankRim(GraphicsFolder(state), drawn);
            return;
        }

        string path = TankPicture(MotherBrainTank, GraphicsFolder(state), TankLook(draw));
        WriteLaidPicture(path, drawn, TankSource);
        WriteTankGlows(path, drawn);
    }

    /// <summary>
    /// Places the tank in a state of Mother Brain's room: a look for each stage of its glass but the last, each shown while its
    /// stage's patch is applied and hidden while the next one's is, the first in the data file's first look; and once the glass
    /// is gone what is left, its two sides and its foot, shown while that patch is. A state that begins with the glass gone, broken
    /// or drawn gone already, has no tank. What is left is hidden as the pipes that fall clear its cells (<see cref="EngineLayouts.HideFixturesUnder"/>).
    /// </summary>
    /// <param name="room">Her room.</param>
    /// <param name="state">The state.</param>
    /// <param name="block">The block the glass stands at, the last of the tank's first row.</param>
    /// <param name="stages">The glass's pictures in the order it breaks, the last being the glass gone.</param>
    /// <param name="goneAlready">The pictures of the glass drawn gone already, into a room just entered.</param>
    private void PlaceMotherBrainTank(
        RoomDefinition room, RoomStateSettings state, Position16<RoomBlocks> block, IReadOnlyList<MotherBrainGlassDraw> stages, IReadOnlyList<MotherBrainGlassDraw> goneAlready)
    {
        const int across = 4;
        string gone = GlassPatch(stages[^1]);
        for (int stage = 0; stage < stages.Count - 1; stage++)
        {
            Layouts.PlaceFixture(room, state, new FixturePlaceData
            {
                Kind = "shown", Name = MotherBrainTank, Pictured = MotherBrainTank, Column = block.X - (across - 1), Row = block.Y, Columns = across, Rows = across,
                Links = 1, Look = stage == 0 ? "" : TankLook(stages[stage]), ShownWhileChanged = GlassPatch(stages[stage]),
                HiddenWhileChanged = [GlassPatch(stages[stage + 1])], GoneWhileChanged = [gone, .. goneAlready.Select(GlassPatch)],
            });
        }

        foreach ((string look, int column, int row, int size) in new[] { ("left", 2, 0, 1), ("right", 1, 0, 1), ("foot", 2, 2, 2) })
        {
            Layouts.PlaceFixture(room, state, new FixturePlaceData
            {
                Kind = "shown", Name = MotherBrainTankRim, Pictured = MotherBrainTankRim, Column = block.X - column, Row = block.Y + row, Columns = size, Rows = 2,
                Links = 1, Look = look, ShownWhileChanged = gone,
            });
        }
    }

    /// <summary>Writes the two pictures of what is left of the tank once its glass is gone, held to being all of it.</summary>
    /// <param name="graphics">The set of graphics it is drawn in.</param>
    /// <param name="drawn">All that is left, where it lies among the tank's cells: in the two columns in the middle.</param>
    /// <exception cref="InvalidDataException">Something of it lies in another column, or its right side is not its left turned left for right.</exception>
    private void WriteTankRim(string graphics, EngineLayouts.LaidBlocks drawn)
    {
        const int block = EngineLayouts.Block;
        EngineLayouts.LaidBlocks side = drawn.Part(block, 0, block, 2 * block);
        if (!ShowTheSame(side, drawn.Part(2 * block, 0, block, 2 * block).Turned(PictureTurn.FlipX)))
            throw new InvalidDataException($"The two sides of what is left of Mother Brain's tank in {graphics} are not one picture and its mirror.");
        foreach (int outer in new[] { 0, 3 * block })
        {
            if (drawn.Part(outer, 0, block, drawn.Height).Pixels.Any(pixel => pixel.A != 0))
                throw new InvalidDataException($"What is left of Mother Brain's tank in {graphics} reaches past its middle two columns.");
        }

        WriteLaidPicture(TankPicture(MotherBrainTankRim, graphics, "side"), side, TankSource);
        WriteLaidPicture(TankPicture(MotherBrainTankRim, graphics, "foot"), drawn.Part(block, 2 * block, 2 * block, 2 * block), TankSource);
    }

    /// <summary>
    /// Writes, beside the picture of a look of the tank, the map of what glows of each of its cells whose glass does, as large as the
    /// picture and clear in every other cell: "emission_1_1" for the first cell, its column and then its row. The scene has a glow
    /// for each cell, which is dark in a look that has no map for it.
    /// </summary>
    /// <param name="path">The picture's path.</param>
    /// <param name="drawn">What it shows.</param>
    /// <exception cref="InvalidDataException">No cell of it shows any glass.</exception>
    private void WriteTankGlows(string path, EngineLayouts.LaidBlocks drawn)
    {
        const int block = EngineLayouts.Block;
        bool any = false;
        for (int row = 0; row < drawn.Height / block; row++)
        {
            for (int column = 0; column < drawn.Width / block; column++)
            {
                (int left, int top) = (column * block, row * block);
                var glow = new RgbaPixel[drawn.Pixels.Length];
                bool glows = false;
                for (int y = top; y < top + block; y++)
                {
                    for (int x = left; x < left + block; x++)
                    {
                        // A glint is the glass's where it touches glass in its own cell.
                        bool glass = IsGlass(At(x, y))
                            || (IsGlint(At(x, y)) && ((x > left && IsGlass(At(x - 1, y))) || (x < left + block - 1 && IsGlass(At(x + 1, y)))
                                || (y > top && IsGlass(At(x, y - 1))) || (y < top + block - 1 && IsGlass(At(x, y + 1)))));
                        if (!glass)
                            continue;
                        glow[y * drawn.Width + x] = At(x, y);
                        glows = true;
                    }
                }

                if (!glows)
                    continue;
                any = true;
                _tree.WriteMap(EngineAssetTree.MapPath(path, $"emission_{column + 1}_{row + 1}"), drawn.Width, drawn.Height, glow,
                    PictureSource.Made("what of one cell of the glass of Mother Brain's tank gives off light, from its picture"));
            }
        }

        if (!any)
            throw new InvalidDataException($"The picture {path} of Mother Brain's tank shows no glass to light.");

        RgbaPixel At(int x, int y) => drawn.Pixels[y * drawn.Width + x];

        // The glass is blue, the wires and stand grey; its glints are white where they touch it.
        static bool IsGlass(RgbaPixel pixel) => pixel.A != 0 && pixel.B > pixel.R + 0x20;
        static bool IsGlint(RgbaPixel pixel) => pixel.A != 0 && (pixel.R & pixel.G & pixel.B) == 0xff;
    }

    /// <summary>Writes the data files of the tank and of what is left of it: a look for each picture, laid from where the thing stands.</summary>
    /// <param name="looks">The looks of the tank while any of its glass is left.</param>
    private void WriteMotherBrainTankFiles(IEnumerable<MotherBrainGlassDraw> looks)
    {
        EngineObjectFile<RoomObjectValues> tank = File(MotherBrainTank);
        foreach (string look in looks.Select(TankLook))
            tank.Timeline(look, Still(new TimelineStepData { Picture = TankPicture(MotherBrainTank, EngineRoomObjects.GraphicsPlaceholder, look), Updates = 1 }));
        tank.Write();

        string side = TankPicture(MotherBrainTankRim, EngineRoomObjects.GraphicsPlaceholder, "side");
        File(MotherBrainTankRim)
            .Timeline("left", Still(new TimelineStepData { Picture = side, Updates = 1 }))
            .Timeline("right", Still(new TimelineStepData { Pieces = [new TimelinePieceData { Picture = side, Turn = (int)PictureTurn.FlipX }], Updates = 1 }))
            .Timeline("foot", Still(new TimelineStepData { Picture = TankPicture(MotherBrainTankRim, EngineRoomObjects.GraphicsPlaceholder, "foot"), Updates = 1 }))
            .Write();

        EngineObjectFile<RoomObjectValues> File(string thing) =>
            new EngineObjectFile<RoomObjectValues>(_tree, $"{FixtureFolder(thing)}.json").With(v => v.PictureOffset = At(0, 0));
        static TimelineData Still(TimelineStepData step) => new() { Steps = [step], LoopsTo = 0 };
    }
}
