using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Bosses.Phantoon;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The still things the cartridge draws with the blocks of a room's level, or of a change to it, each one thing with one picture of itself.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// Writes each thing of <see cref="EngineLayouts.ThingsInBlocks"/>: its picture in every set of graphics its rooms are
    /// drawn with, or in each colouring of it that those sets show (<see cref="FixtureColourings"/>), exactly as their blocks
    /// draw it, with the part of it in front beside it where it has one, and the maps
    /// of regions the rooms' changes of colours read; and its data file, whose one look, "idle", is that picture, laid from
    /// the top left corner of the thing's first cell. One that mirrors another (<see cref="ThingInBlocks.MirrorOf"/>) has a
    /// data file of its own, which shows the other's picture, without the part the room's edge or wall cuts off
    /// (<see cref="ThingInBlocks.IsCut"/>); and one that is a link repeated down (<see cref="ThingInBlocks.Links"/>) has
    /// the link's picture, shown so many times.
    /// One that another thing hides in part (<see cref="ThingInBlocks.PartlyHidden"/>) writes no picture: what is seen of it
    /// is held to the whole one.
    /// One that moves (<see cref="ThingInBlocks.Moves"/>) is written elsewhere.
    /// Then the doorways its doors stand in, and the still things the cartridge draws with blocks its rooms' objects lay.
    /// </summary>
    /// <exception cref="InvalidDataException">
    /// Two rooms' blocks, or a thing's and its mirror's, draw one picture differently in one set of graphics, or a thing is
    /// nowhere seen whole in a set.
    /// </exception>
    private void WriteFixtures()
    {
        foreach (IGrouping<string, ThingInBlocks> placed in EngineLayouts.ThingsInBlocks.Where(thing => !thing.Moves).GroupBy(thing => thing.Name, StringComparer.Ordinal))
        {
            (string pictured, int links, int columns, int rows, bool isCut, int cutLeft) =
                placed.Select(thing => (thing.Pictured, thing.Links, thing.Cells[0].Length, thing.Cells.Count, thing.IsCut, thing.CutLeft)).Distinct().Single();
            var whole = new Dictionary<string, EngineLayouts.LaidBlocks>(StringComparer.Ordinal);
            // Those seen whole write the picture; those partly hidden, after them, are held to it.
            foreach (ThingInBlocks thing in placed.OrderBy(thing => thing.PartlyHidden))
            {
                foreach ((_, RoomStateSettings state) in EngineLayouts.States().Where(shown => thing.IsDrawnIn(shown.Room, shown.State)))
                {
                    EngineLayouts.LaidBlocks drawn = Layouts.Drawn(thing, state);
                    if (thing.IsCut)
                    {
                        RequireCutFrom(thing, state, drawn);
                        continue;
                    }

                    if (thing.PartlyHidden)
                    {
                        if (!whole.TryGetValue(GraphicsFolder(state), out EngineLayouts.LaidBlocks? seen))
                            throw new InvalidDataException($"The thing {thing.Name} is partly hidden in {thing.Room.Name}, and nothing draws the whole of it in {GraphicsFolder(state)}.");
                        RequireSeenPart(thing, drawn, seen);
                        continue;
                    }

                    whole[GraphicsFolder(state)] = drawn;
                    WriteFixturePicture(pictured, state, drawn, PictureSource.Made("a still thing laid from the blocks its room's level draws it with"));
                }
            }

            WriteFixtureFile(placed.Key, pictured, [.. Enumerable.Range(0, links).Select(link => link * rows / links * EngineLayouts.Block)],
                isCut ? [cutLeft * EngineLayouts.Block, 0, columns * EngineLayouts.Block, rows * EngineLayouts.Block] : null);
        }

        WriteDoorways();
        WriteElevatorFrame();
        WriteEscapeGate();
        WritePhantoonFightDoor();
    }

    /// <summary>
    /// Writes each doorway of <see cref="EngineLayouts.Doorways"/>: a data file for each way it is turned, and the one
    /// picture they show, facing left, in every set of graphics a room draws one with, or in each colouring of it that those
    /// sets show (<see cref="FixtureColourings"/>, #5504).
    /// </summary>
    /// <exception cref="InvalidDataException">The blocks of two ways it is turned, or of two sets of graphics that show one colouring, draw one picture differently.</exception>
    private void WriteDoorways()
    {
        foreach ((EngineLayouts.DoorwayInBlocks doorway, RoomStateSettings state) in Layouts.DoorwaysDrawn)
            WriteFixturePicture(doorway.Pictured, state, Layouts.Drawn(doorway.Name, state, doorway.Cells).Turned(PictureTurns.Undoing(doorway.Turn)),
                PictureSource.Made("the tube a door's cap sits in, laid from the blocks the rooms' levels and doors draw it with"));
        foreach (EngineLayouts.DoorwayInBlocks doorway in EngineLayouts.Doorways)
            WriteFixtureFile(doorway.Name, doorway.Pictured, [0]);
    }

    /// <summary>
    /// Holds a thing the room's edge or wall cuts off (<see cref="ThingInBlocks.IsCut"/>) to the picture it shows, as that thing's own
    /// blocks draw it in the same room: what is seen of it is the picture without the rows and columns its line says it lacks.
    /// </summary>
    /// <param name="thing">The thing cut off.</param>
    /// <param name="state">The state of its room both are drawn in.</param>
    /// <param name="drawn">What its blocks draw, turned back to lie as the picture does.</param>
    /// <exception cref="InvalidDataException">The two differ in a pixel or its region, or in size by something else than what is cut off.</exception>
    private void RequireCutFrom(ThingInBlocks thing, RoomStateSettings state, EngineLayouts.LaidBlocks drawn)
    {
        ThingInBlocks whole = EngineLayouts.ThingsInBlocks.First(other => other.Name == thing.Pictured && other.Room == thing.Room);
        EngineLayouts.LaidBlocks all = Layouts.Drawn(whole, state);
        int left = thing.CutLeft * EngineLayouts.Block;
        if (all.Width != drawn.Width + left + thing.CutRight * EngineLayouts.Block || all.Height != drawn.Height + thing.CutRows * EngineLayouts.Block
            || !Holds(all.Pixels, drawn.Pixels) || !Holds(all.Regions, drawn.Regions) || !Holds(all.Front, drawn.Front) || !Holds(all.FrontRegions, drawn.FrontRegions))
            throw new InvalidDataException($"The blocks of {thing.Name} at column {thing.Column}, row {thing.Row} of {thing.Room.Name} do not draw {whole.Name} with {thing.CutRows} rows of cells cut off its foot, {thing.CutLeft} columns off its left and {thing.CutRight} off its right.");

        // Each row seen is the whole's, from where the cut on its left ends.
        bool Holds<T>(T[] whole, T[] seen) where T : IEquatable<T> => Enumerable.Range(0, drawn.Height).All(row =>
            whole.AsSpan(row * all.Width + left, drawn.Width).SequenceEqual(seen.AsSpan(row * drawn.Width, drawn.Width)));
    }

    /// <summary>Holds what is seen of a thing that another hides in part to its whole picture, in every cell whose block draws it.</summary>
    /// <param name="thing">The thing, whose cells say where it is seen.</param>
    /// <param name="drawn">What its blocks draw of it, clear where it is hidden.</param>
    /// <param name="whole">What the blocks of one seen whole draw.</param>
    /// <exception cref="InvalidDataException">The two are not as large, or differ in a pixel that is seen or in its region.</exception>
    private static void RequireSeenPart(ThingInBlocks thing, EngineLayouts.LaidBlocks drawn, EngineLayouts.LaidBlocks whole)
    {
        if (drawn.Width != whole.Width || drawn.Height != whole.Height
            || !Seen(drawn.Pixels, whole.Pixels) || !Seen(drawn.Regions, whole.Regions) || !Seen(drawn.Front, whole.Front) || !Seen(drawn.FrontRegions, whole.FrontRegions))
            throw new InvalidDataException($"What is seen of {thing.Name} at column {thing.Column}, row {thing.Row} of {thing.Room.Name} is not its whole picture's.");

        bool Seen<T>(T[] part, T[] all) where T : IEquatable<T> => Enumerable.Range(0, part.Length).All(at =>
            thing.Cells[at / drawn.Width / EngineLayouts.Block][at % drawn.Width / EngineLayouts.Block] != '#' || part[at].Equals(all[at]));
    }

    /// <summary>Writes the data file of a still thing, whose one look, "idle", is <paramref name="picture"/>, laid from where the thing stands.</summary>
    /// <param name="folder">The folder of its pictures, which the file is named for.</param>
    /// <param name="picture">The picture's path, with what stands for the room's set of graphics in it.</param>
    private void WriteFixtureFileOf(string folder, string picture) =>
        new EngineObjectFile<RoomObjectValues>(_tree, $"{folder}.json")
            .With(v => v.PictureOffset = At(0, 0))
            .Timeline("idle", new TimelineData { Steps = [new TimelineStepData { Picture = picture, Updates = 1 }], LoopsTo = 0 })
            .Write();

    /// <summary>The folder of the pictures of the gate that shuts the first escape room's way back.</summary>
    private const string EscapeGateFolder = "objects/escape_gate";

    /// <summary>
    /// Writes the gate that shuts the first escape room's way back to Mother Brain, as the old game draws it closed
    /// (#5551). The escape's red flashes change its colours, so it has a map of regions as the room's blocks have, and is
    /// one of the places those effects' steps list (<see cref="AddRoomPlaces"/>).
    /// </summary>
    private void WriteEscapeGate()
    {
        const string directory = AssetFamilyNames.RoomObjectEscapeGateVisualDirectoryName, name = "escape_gate";
        string closed = MotherBrainEscapeGateDrawKeys.Written.Of(MotherBrainEscapeGateDraw.Closed);
        PlacedSets sets = SetsPlacing("the escape room's gate", setup => setup is MotherBrainEscapeRoomGateSetup);
        WriteFixtureFileOf(EscapeGateFolder, RoomObjects.Picture(directory, closed, EscapeGateFolder, name: name, placed: sets));
        RoomObjects.WriteRegions(directory, closed, EscapeGateFolder, name, sets);
    }

    /// <summary>
    /// Writes the door of Phantoon's room as the old game draws it for as long as the fight lasts (#5550): the doorway and
    /// the shut cap beside it, all of it behind what stands in the room, where a door's cap lies in front. The set of
    /// graphics of the ship with its power back draws nothing of it, and has no picture of it.
    /// </summary>
    private void WritePhantoonFightDoor()
    {
        const string directory = AssetFamilyNames.RoomObjectPhantoonDoorVisualDirectoryName, folder = "objects/phantoon_fight_door";
        string door = PhantoonDoorDrawKeys.Written.Of(PhantoonDoorDraw.FightDoor);
        PlacedSets sets = SetsOfRooms("Phantoon's fight door", (room, _) => room == RoomDefinitions.Phantoon);
        sets = sets with
        {
            Rooms = sets.Rooms.Where(set => !RoomObjects.DrawsNothing(set.Key, directory, door)).ToDictionary(set => set.Key, set => set.Value, StringComparer.Ordinal),
        };
        WriteFixtureFileOf(folder, RoomObjects.Picture(directory, door, folder, name: "phantoon_fight_door", placed: sets));

        // It stands where the old door is drawn, in each state of the room whose set of graphics draws it, while the fight door is.
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States()
            .Where(placed => placed.Room == RoomDefinitions.Phantoon && sets.Rooms.ContainsKey(placed.State.GraphicsSet.ToString())))
        {
            Layouts.PlaceFixture(room, state, new FixturePlaceData
            {
                Kind = "thing", Name = "phantoon_fight_door", Pictured = "phantoon_fight_door", Column = PhantoonDoorChangeDefinitions.Block.X,
                Row = PhantoonDoorChangeDefinitions.Block.Y, Columns = 1, Rows = 1, Links = 1, ShownWhileChanged = FightDoorPatch,
            });
        }
    }

    /// <summary>The folder of a still thing's pictures, one in it for each set of graphics or each colouring; its data file is named so too.</summary>
    /// <param name="name">What the thing is called.</param>
    private static string FixtureFolder(string name) => $"objects/{name}";

    /// <summary>
    /// The picture of a still thing that something else shows too, once the thing is gone: what a sheet draws for that is held to
    /// be the thing as its room's blocks draw it, pixel for pixel, and has no picture of its own.
    /// </summary>
    /// <param name="name">What the thing is called, one of <see cref="EngineLayouts.ThingsInBlocks"/> that stands in one place.</param>
    /// <param name="state">A state of its room, in whose set of graphics it is shown.</param>
    /// <param name="family">The family of the sheet, by the name of its folder.</param>
    /// <param name="sheet">The sheet's name in it.</param>
    /// <param name="frame">The frame of the sheet that draws the same.</param>
    /// <returns>The picture's path, and where its top left corner lies from the place of what shows it, as the frame lies.</returns>
    /// <exception cref="InvalidDataException">The frame does not draw what the blocks do.</exception>
    private (string Picture, Point Offset) ShownAsItStands(string name, RoomStateSettings state, string family, string sheet, string frame)
    {
        EngineLayouts.LaidBlocks stands = Layouts.Drawn(EngineLayouts.ThingsInBlocks.Single(thing => thing.Name == name), state);
        (RgbaPixel[] pixels, int width, _) = _sheets.PictureOf(family, sheet, frame);
        (int originX, int originY, _, _) = _sheets.FramePlace(family, sheet, frame);
        Dictionary<(int X, int Y), RgbaPixel> standing = Seen(stands.Pixels, stands.Width), other = Seen(pixels, width);
        int across = other.Keys.Min(at => at.X) - standing.Keys.Min(at => at.X), down = other.Keys.Min(at => at.Y) - standing.Keys.Min(at => at.Y);
        if (other.Count != standing.Count || standing.Any(dot => !other.TryGetValue((dot.Key.X + across, dot.Key.Y + down), out RgbaPixel its) || its != dot.Value))
            throw new InvalidDataException($"The frame {frame} of the sheet {sheet} does not draw {name} as its room's blocks do.");
        return ($"{FixturePictureFolder(name, GraphicsFolder(state))}/{name}.png", new Point { X = across - originX, Y = down - originY });

        // The pixels that are seen, each by its column and row.
        static Dictionary<(int X, int Y), RgbaPixel> Seen(RgbaPixel[] picture, int width) =>
            Enumerable.Range(0, picture.Length).Where(at => picture[at].A != 0).ToDictionary(at => (at % width, at / width), at => picture[at]);
    }

    /// <summary>Writes a still thing's data file: its one look, "idle", its picture laid from its place.</summary>
    /// <param name="name">What the thing is called.</param>
    /// <param name="pictured">The thing whose picture it shows: itself, or the one it mirrors.</param>
    /// <param name="tops">How far below its place each showing of its picture begins, in pixels: one, at its place, but for a chain's links.</param>
    /// <param name="from">The piece of the picture it shows, as its corner across and down and its width and height; null for all of it.</param>
    private void WriteFixtureFile(string name, string pictured, int[] tops, List<int>? from = null)
    {
        string picture = FixturePicturePath(pictured);
        new EngineObjectFile<RoomObjectValues>(_tree, $"{FixtureFolder(name)}.json")
            .With(v => v.PictureOffset = At(0, 0))
            .Timeline("idle", new TimelineData
            {
                Steps =
                [
                    tops is [0] && from is null ? new TimelineStepData { Picture = picture, Updates = 1 }
                        : new TimelineStepData { Pieces = [.. tops.Select(top => new TimelinePieceData { Picture = picture, Y = top, From = from })], Updates = 1 },
                ],
                LoopsTo = 0,
            })
            .Write();
    }

    /// <summary>What each still thing a change to a room draws looks like, by its room, the set of graphics and its name, which the room's colour effects are shown on.</summary>
    private readonly Dictionary<(RoomDefinition Room, string Set, string Name), EngineLayouts.LaidBlocks> _drawnByChanges = [];

    /// <summary>
    /// Writes the still thing that <paramref name="cells"/>, the blocks of a change to a room, draw: its picture in the
    /// state's set of graphics, exactly as they draw it, with its part in front and the maps of regions the room's changes
    /// of colours read, and its data file. Several changes that draw the same thing share it.
    /// </summary>
    /// <param name="name">What the thing is called.</param>
    /// <param name="room">The room.</param>
    /// <param name="state">The state whose layout is changed.</param>
    /// <param name="patch">The change's patch, which the thing is shown while (<see cref="EngineLayouts.PlaceFixture"/>).</param>
    /// <param name="origin">The block the change is made at, where the thing stands.</param>
    /// <param name="cells">The change's blocks, counted from where the thing stands.</param>
    /// <returns>The same blocks with what they show left to the thing, which the room places and shows while the change is applied.</returns>
    /// <exception cref="InvalidDataException">One of the blocks draws nothing, or another change draws something else under the name.</exception>
    private IReadOnlyList<EngineLayouts.PatchCell> LeftToAFixture(
        string name, RoomDefinition room, RoomStateSettings state, string patch, Position16<RoomBlocks> origin, IReadOnlyList<EngineLayouts.PatchCell> cells)
    {
        EngineLayouts.LaidBlocks drawn = Layouts.Drawn(name, state, cells);
        WriteFixturePicture(name, state, drawn, PictureSource.Made("a still thing laid from the blocks a change to its room draws it with"));
        _drawnByChanges.TryAdd((room, GraphicsFolder(state), name), drawn);
        WriteFixtureFile(name, name, [0]);
        Layouts.PlaceFixture(room, state, new FixturePlaceData
        {
            Kind = "thing", Name = name, Pictured = name, Column = origin.X, Row = origin.Y, Links = 1,
            Columns = cells.Max(cell => cell.Across) + 1, Rows = cells.Max(cell => cell.Down) + 1, ShownWhileChanged = patch,
        });
        return [.. cells.Select(cell => cell with { Block = null, Mirroring = BlockMirroring.None, ShownByAThing = true })];
    }

    /// <summary>
    /// Writes a still thing's picture in a state's set of graphics, with its part in front where it has one, and the map of
    /// regions of each, where it tells any apart; and says which colouring of it the set shows, where it has colourings
    /// (<see cref="FixtureColourings"/>). What draws the same thing again in that set, or in another of its colouring, shares them.
    /// </summary>
    /// <param name="name">What the thing is called.</param>
    /// <param name="state">The state, whose set of graphics it is drawn in.</param>
    /// <param name="drawn">What its blocks draw.</param>
    /// <param name="source">Where the picture comes from, for its tags.</param>
    /// <param name="look">The picture's name, for one of several the thing shows by turns; the thing's own when not given.</param>
    /// <returns>The picture's path.</returns>
    /// <exception cref="InvalidDataException">Something else is drawn under the name in that set, or in another of its colouring, or the set is in none of the thing's colourings.</exception>
    private string WriteFixturePicture(string name, RoomStateSettings state, EngineLayouts.LaidBlocks drawn, PictureSource source, string? look = null)
    {
        string graphics = GraphicsFolder(state), path = $"{FixturePictureFolder(name, graphics)}/{look ?? name}.png";
        if (FixtureColourings.TryGetValue(name, out ThingColourings? colourings))
        {
            SayColouring(graphics, colourings.Thing, colourings.In(graphics));
            EngineLayouts.LaidBlocks first = _colouredFixtures.GetOrAdd(path, drawn);
            if (!ShowTheSame(first, drawn))
                throw new InvalidDataException($"The blocks that draw {name} in {graphics} do not draw the picture {path}, which others that show it were drawn as.");
            if (!ReferenceEquals(first, drawn))
                return path;
        }

        WriteLaidPicture(path, drawn, source);
        return path;
    }

    /// <summary>
    /// Writes what blocks laid together draw as the picture at <paramref name="path"/>, with its part in front where it has one, and
    /// the map of regions of each, where it tells any apart. What draws the same under one name shares them.
    /// </summary>
    /// <param name="path">The picture's path in the asset tree.</param>
    /// <param name="drawn">What the blocks draw.</param>
    /// <param name="source">Where the picture comes from, for its tags.</param>
    /// <exception cref="InvalidDataException">The picture written under the name shows something else.</exception>
    private void WriteLaidPicture(string path, EngineLayouts.LaidBlocks drawn, PictureSource source)
    {
        SharedPicture(path, drawn.Pixels, drawn.Width, drawn.Height, source);
        _tree.WriteRegionMap(path, drawn.Width, drawn.Height, drawn.Regions, source);
        if (drawn.Front.Any(pixel => pixel.A != 0))
        {
            string front = EngineAssetTree.FrontPath(path);
            _tree.WriteMap(front, drawn.Width, drawn.Height, drawn.Front, source);
            _tree.WriteRegionMap(front, drawn.Width, drawn.Height, drawn.FrontRegions, source);
        }
    }
}
