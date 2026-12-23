using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// A still thing that the cartridge draws with the blocks of a room's level, and that is one thing with a picture of its
/// own here, placed in the room as any thing is (<see cref="EngineLayouts.ThingsInBlocks"/>).
/// </summary>
/// <param name="Name">What it is called: its data file, its folder of pictures and its picture are named so. One thing standing in several rooms has a line for each, under one name.</param>
/// <param name="Room">The room whose level draws it, in every state of the room but where <paramref name="OnlyIn"/> says otherwise.</param>
/// <param name="Column">The column of the first cell of the rectangle it lies in, from the room's left; the thing is placed at that cell's top left corner.</param>
/// <param name="Row">The row of that cell, from the room's top.</param>
/// <param name="Cells">The rectangle, a row of letters each: <c>#</c> for a cell whose block draws the thing and nothing else, or the thing on a backdrop of its own (<paramref name="Wall"/>), <c>+</c> for one where the block draws another thing that stands in front of it, <c>.</c> for one that is none of it.</param>
/// <param name="MirrorOf">
/// The thing whose picture this one shows turned over (<paramref name="Turn"/>), by its name: its blocks draw that picture so,
/// pixel for pixel, and no second picture is written. It has a name and a data file of its own, and the game's scene for it turns
/// the picture about the place it stands at, so it is placed at the corner of its rectangle where the picture's own top left
/// corner then lies: the top right one for a picture turned left for right. One that shows only a piece of the other's picture
/// (<paramref name="CutRows"/>, <paramref name="CutLeft"/>, <paramref name="CutRight"/>) may show it unturned, and stands at the corner of
/// its own rectangle. Null for one with a picture of its own.
/// </param>
/// <param name="Wall">
/// The room's wall behind it, where the cartridge draws it on squares of a backdrop of its own; null where its blocks draw
/// nothing but the thing. Its cells, which are open, then show that wall, and its picture is what its blocks draw but the backdrop.
/// </param>
/// <param name="Links">
/// How many times over its blocks draw one picture, one under another, as a chain's links are: its picture is one link, and
/// its look shows the link so many times. One for a thing that is its picture once.
/// </param>
/// <param name="Turn">How the picture of <paramref name="MirrorOf"/> is turned to be what its blocks draw: left for right, unless a line says otherwise.</param>
/// <param name="CutRows">
/// How many rows of cells at the foot of the picture of <paramref name="MirrorOf"/>, as that picture lies unturned, the room's edge
/// cuts off this one: its data file shows the picture without them. Nought for a thing that lies whole in its room.
/// </param>
/// <param name="CutLeft">
/// How many columns of cells at the left of the picture of <paramref name="MirrorOf"/>, as that picture lies unturned, this one lacks,
/// where the room's wall or its edge cuts it off: its data file shows the picture without them. Nought for a thing with its left side.
/// </param>
/// <param name="CutRight">How many columns of cells it lacks so at the picture's right. Nought for a thing with its right side.</param>
/// <param name="OnlyIn">
/// The one set of graphics the room is drawn in while its level's blocks are this thing, where they are something else's in the
/// room's other states: a station with no power, which is the station's own once it has some. Each set the room is drawn in has a
/// layout of its own, so the others keep their cells. Null for a thing that is there in every state.
/// </param>
/// <param name="LightPasses">
/// Whether light passes it, as glass: its cells show a clear picture of their own, which its rooms name where they say what light
/// passes. False for one that stops light where its cells are solid.
/// </param>
/// <param name="FloorFrom">
/// For a thing whose foot is drawn in the blocks of the floor it stands on, its last row of cells: how many columns to the right of
/// each of those cells, or to the left where it is less than nought, the level draws that floor with nothing standing on it. The
/// cells then show that floor, and the thing's picture is what its blocks draw besides it. Null for a thing whose cells hold no floor.
/// </param>
/// <param name="AllInFront">
/// Whether all of it is drawn in front of what stands in the room and its scene has it stand there, at that depth. Its picture then
/// has no part in front beside it, and can be shown elsewhere by something that lies at another depth: a tube that falls.
/// </param>
/// <param name="Moves">
/// Whether its blocks step through pictures: what it looks like is then several pictures shown in turn, which are written, with its data
/// file, by what else is written of the same thing (<c>EngineAssetWriter.WriteSamusEaters</c>). False for a still thing.
/// </param>
/// <param name="AirSeenAsNothing">
/// Whether the X-ray scope sees nothing of it in each cell the level has as open air, as the cartridge's scope sees none of any air
/// ($91:D2FC). False for a thing whose air is seen as nothing only where its block's picture is shown on something solid in the room too, as
/// the air the room itself draws is.
/// </param>
internal sealed partial record ThingInBlocks(string Name, RoomDefinition Room, int Column, int Row, IReadOnlyList<string> Cells, string? MirrorOf = null, WallBehind? Wall = null, int Links = 1,
    PictureTurn Turn = PictureTurn.FlipX, int CutRows = 0, int CutLeft = 0, int CutRight = 0, RoomGraphicsSet? OnlyIn = null, bool LightPasses = false,
    int? FloorFrom = null, bool AllInFront = false, bool Moves = false, bool AirSeenAsNothing = false)
{
    /// <summary>Whether the level of <paramref name="state"/>, a state of <paramref name="room"/>, draws it.</summary>
    /// <param name="room">The room, which may be another than its own.</param>
    /// <param name="state">The state, whose set of graphics counts where the thing is there in one alone.</param>
    internal bool IsDrawnIn(RoomDefinition room, RoomStateSettings state) => Room == room && (OnlyIn is not { } set || state.GraphicsSet == set);

    /// <summary>The thing whose picture it shows, by name: its own, or the one it mirrors.</summary>
    internal string Pictured => MirrorOf ?? Name;

    /// <summary>Whether it shows a piece of the picture of <see cref="MirrorOf"/> and not all of it.</summary>
    internal bool IsCut => CutRows > 0 || CutLeft > 0 || CutRight > 0;

    /// <summary>
    /// Whether another thing hides part of it: its blocks then draw what is seen of it and no more, and are held to the picture
    /// that a line of the same name with no cell hidden draws.
    /// </summary>
    internal bool PartlyHidden => Cells.Any(row => row.Contains('+'));
}
