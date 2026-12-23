using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The pause map's controls as VARIA's (#3032): it moves smoothly, gathering and losing speed, and the cartridge's A
/// switches it to the map of another area explored.
/// </summary>
public sealed class PauseMapChecks
{
    /// <summary>The most updates any one step of the check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    /// <summary>
    /// Held right, the map moves by nothing on its first update and gathers a pixel of speed every second update to
    /// two; let go, it loses one every second update to a stop; held left to the edge, it stops there and sounds once.
    /// </summary>
    [Check]
    public void TheMapGathersAndLosesSpeedAndStopsAtItsEdge()
    {
        GlitchRoom room = GlitchRoom.Open("pause_map_scroll", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        PauseData pause = play.Session.Content.Data<PauseData>("pause/pause.json");
        PauseMapData data = pause.Map;
        Area area = Area.Read(play.Session.Content, "areas/crateria.json");
        var progress = new Progress();
        progress.Record(area.RevealedBy);
        ScrollingMap map = ScrollingMap.Of(data, area, progress, play.Session.Content, play.Session.Text, Vector2I.Zero, Vector2I.Zero, ScrollingMap.MiddleOf(data, area, progress));
        Expect.True(map.CanScroll("right") && map.CanScroll("left"), "the revealed map of Crateria can be moved either way from its middle");

        var right = new GameInput([GameAction.MenuRight], []);
        Expect.Equal("0 1 1 2 2 2", string.Join(" ", Moves(map, right, 6)));
        Expect.Equal("2 1 1 0", string.Join(" ", Moves(map, GameInput.None, 4)));

        var left = new GameInput([GameAction.MenuLeft], []);
        int sounds = 0;
        for (int update = 0; update < Most && (map.CanScroll("left") || sounds == 0); update++)
            sounds += map.StepScroll(left) ? 1 : 0;
        Expect.Equal(1, sounds);
        Expect.False(map.CanScroll("left"), "the map has come to its left edge");
        int stopped = map.Scroll.X;
        Expect.False(map.StepScroll(left), "held on at the edge, it does not sound again");
        Expect.Equal(stopped, map.Scroll.X);
        map.Free();
    }

    /// <summary>The map widened for a wide display, what is shown on it under its markers and over them stays where it stood on the screen (#5141).</summary>
    [Check]
    public void AWiderMapLeavesItsSignsWhereTheyWere()
    {
        GlitchRoom room = GlitchRoom.Open("pause_map_wide", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        PauseData pause = play.Session.Content.Data<PauseData>("pause/pause.json");
        Area area = Area.Read(play.Session.Content, "areas/crateria.json");
        ScrollingMap map = ScrollingMap.Of(pause.Map, area, new Progress(), play.Session.Content, play.Session.Text, Vector2I.Zero, Vector2I.Zero, Vector2I.Zero);
        TestRunner.Stage.AddChild(map);
        foreach (bool overMarkers in new[] { false, true })
        {
            var sign = new Node2D { Position = new Vector2(100, 80) };
            map.ShowSign(sign, overMarkers);
            map.Widen(0);
            Vector2 before = sign.GlobalPosition;
            map.Widen(14);
            Expect.Equal(before, sign.GlobalPosition, $"over the markers {overMarkers}");
        }

        TestRunner.Stage.RemoveChild(map);
        map.Free();
    }

    /// <summary>
    /// Told to fill its opening, widened and deepened, a map with room there lies whole in it and cannot be moved, wherever
    /// it was first laid about; one with more than there is room for shows the end nearer to the place given, and moves from there alone.
    /// </summary>
    [Check]
    public void AMapThatFillsItsOpeningIsCutOffOnlyWhereItHasNoRoom()
    {
        GlitchRoom room = GlitchRoom.Open("pause_map_fills", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        ScrollingMapData data = play.Session.Content.Data<PauseData>("pause/pause.json").Map;
        Area area = Area.Read(play.Session.Content, "areas/crateria.json");
        const int beside = 5, below = 3;
        Vector2I first = new(10, 3), fits = first + new Vector2I(33, 17), more = first + new Vector2I(52, 21);

        foreach (Vector2I here in new[] { first, fits })
        {
            Expect.True(Laid(fits, here, fills: false).Ways.Length > 0, "as the standard screen has it some of it lies past a side");
            Expect.Equal("", Laid(fits, here, fills: true).Ways, $"with room for it nothing lies past a side, laid about {here}");
        }

        Expect.Equal("right down", Laid(more, first + new Vector2I(8, 4), fills: true).Ways, "one too large is whole from the near end");
        Expect.Equal("left up", Laid(more, more - new Vector2I(8, 4), fills: true).Ways, "and from the far one");
        Vector2I middle = Laid(more, (first + more) / 2, fills: true).Here;
        Rect2I opening = new(data.Opening.X - beside * data.Cell, data.Opening.Y, data.Opening.Width + 2 * beside * data.Cell, data.Opening.Height + below * data.Cell);
        Expect.True(opening.HasPoint(middle), $"the place itself always shows, and lies at {middle}");

        (string Ways, Vector2I Here) Laid(Vector2I last, Vector2I here, bool fills)
        {
            var progress = new Progress();
            progress.MarkExplored(area.Name, first.X, first.Y);
            progress.MarkExplored(area.Name, last.X, last.Y);
            ScrollingMap map = ScrollingMap.Of(data, area, progress, play.Session.Content, play.Session.Text, Vector2I.Zero, Vector2I.Zero, here * data.Cell);
            map.Widen(beside, below);
            if (fills)
                map.Fill(here * data.Cell);
            var laid = (string.Join(' ', ScrollingMap.Ways.Select(way => way.Name).Where(map.CanScroll)), map.OnScreen(here * data.Cell));
            map.Free();
            return laid;
        }
    }

    /// <summary>
    /// Every area's map, the pause screen's and the save stations' alike, is drawn from one set of small pictures (#5556): each
    /// file names the same sheets and lists every picture on them, where it lies and how it is turned, as sheets of one name
    /// are taken for one.
    /// </summary>
    [Check]
    public void EveryAreasMapIsDrawnFromOneSetOfSmallPictures()
    {
        GlitchRoom room = GlitchRoom.Open("pause_map_cells", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        static string Listed(AreaData map) => string.Join(" ", map.Tiles.OrderBy(tile => tile.Key, StringComparer.Ordinal).Select(tile => $"{tile.Key}:{tile.Value.Column},{tile.Value.Row},{tile.Value.Turn}"));
        AreaData first = play.Session.Content.Data<AreaData>($"areas/{Areas.All[0]}.json");
        foreach (string look in new[] { "areas", "menus/save_map/areas" })
        {
            foreach (string area in Areas.All)
            {
                AreaData map = play.Session.Content.Data<AreaData>($"{look}/{area}.json");
                Expect.Equal((first.Sheet, first.UnexploredSheet, first.HereSheet, first.FillSheet), (map.Sheet, map.UnexploredSheet, map.HereSheet, map.FillSheet));
                Expect.Equal(Listed(first), Listed(map), $"{look}/{area}.json lists every small picture");
            }
        }
    }

    /// <summary>
    /// The sheets of the maps' small pictures hold each drawing once (#5556): no two places of a map's sheets show, on every
    /// one of them, the same turned the same way, and every place is some name's.
    /// </summary>
    [Check]
    public void AMapsSheetsHoldEachDrawingOnce()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        foreach (string file in Areas.All.Select(area => $"hud/areas/{area}.json").Prepend($"areas/{Areas.All[0]}.json"))
        {
            AreaData map = content.Data<AreaData>(file);
            Image[] sheets = [.. new[] { map.Sheet, map.UnexploredSheet, map.HereSheet, map.FillSheet }.OfType<string>().Select(sheet => content.LoadTexture(sheet).GetImage())];
            int size = map.TileSize;
            var places = new HashSet<Vector2I>(map.Tiles.Values.Select(place => new Vector2I(place.Column, place.Row)));
            Expect.Equal(sheets[0].GetWidth() / size * (sheets[0].GetHeight() / size), places.Count, $"{file} names every place of its sheets");

            string Shown(Vector2I place, PictureTurn turn) => string.Join(" ", sheets.Select(sheet =>
            {
                Image one = sheet.GetRegion(new Rect2I(place * size, new Vector2I(size, size)));
                PictureTurns.Turn(one, turn);
                return Convert.ToHexString(one.GetData());
            }));
            var held = new HashSet<string>(StringComparer.Ordinal);
            foreach (Vector2I place in places)
            {
                Expect.False(held.Contains(Shown(place, PictureTurn.None)), $"the drawing at column {place.X}, row {place.Y} of {file}'s sheets is another turned");
                for (int turn = 0; turn <= (int)PictureTurns.Every; turn++)
                    held.Add(Shown(place, (PictureTurn)turn));
            }
        }
    }

    /// <summary>
    /// Paused in Crateria with a place of Brinstar explored, A held switches the map to Brinstar's, with no sign of
    /// where Samus is on it; with TAS SYNC on it does not.
    /// </summary>
    [Check]
    public void TheCartridgesASwitchesTheMapToAnotherAreaExploredButNotUnderTasSync()
    {
        (IReadOnlyList<AreaCell> drawn, AreaCell explored, bool here) = ShownAfterA(tasSync: false);
        Expect.Equal(explored, drawn.Single());
        Expect.False(here, "the sign of where Samus is does not show on Brinstar's map");

        (drawn, explored, here) = ShownAfterA(tasSync: true);
        Expect.False(drawn.Contains(explored), "under TAS SYNC the map stays Crateria's");
        Expect.True(here, "under TAS SYNC the sign of where Samus is still shows");
    }

    /// <summary>
    /// The cells the pause map draws after A is held on it until it switches (or a while, if it does not) and let go,
    /// with a cell of Brinstar explored; that cell; and whether the sign of where Samus is shows.
    /// </summary>
    /// <param name="tasSync">Whether TAS SYNC is on.</param>
    private static (IReadOnlyList<AreaCell> Drawn, AreaCell Explored, bool Here) ShownAfterA(bool tasSync)
    {
        GlitchRoom room = GlitchRoom.Open("pause_map_switch", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        play.Session.Configuration.Update<PlaySettings>(group => group with { TasSync = tasSync });
        Area brinstar = Area.Read(play.Session.Content, "areas/brinstar.json");
        AreaCell explored = brinstar.Cells.First(cell => !cell.Secret);
        play.Session.Progress.MarkExplored(brinstar.Name, explored.Place.X, explored.Place.Y);
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
        var pause = (PauseScreen)play.Session.Mode;
        var here = (Node2D)pause.FindChild("Here", true, false);

        // Like the map's markers it is seen only within the frame's opening (#5059).
        Expect.True(here.GetParent().GetParent() is Control { ClipContents: true, Name: var opening } && opening == "MarkersOpening", "the sign of where Samus is lies within the map's opening");
        for (int update = 0; update < 120 && here.Visible; update++)
            play.Step(GameAction.Confirm);
        for (int update = 0; update < 60; update++)
            play.Step();
        var cells = (MapView)pause.FindChild("Cells", true, false);
        return (cells.CellsDrawn(), explored, here.Visible);
    }

    /// <summary>How far the map moves across on each of <paramref name="updates"/> updates with <paramref name="input"/>.</summary>
    /// <param name="map">The map scrolled.</param>
    /// <param name="input">What is held on every one of the updates.</param>
    /// <param name="updates">How many it is stepped for.</param>
    /// <returns>Each update's move in pixels, whichever way it went.</returns>
    private static List<int> Moves(ScrollingMap map, GameInput input, int updates)
    {
        var moves = new List<int>();
        for (int update = 0; update < updates; update++)
        {
            int before = map.Scroll.X;
            map.StepScroll(input);
            moves.Add(Math.Abs(map.Scroll.X - before));
        }

        return moves;
    }

    /// <summary>Plays updates with <paramref name="held"/> held until <paramref name="done"/>.</summary>
    /// <param name="play">The play stepped, one update at least.</param>
    /// <param name="done">What is waited for, asked after each update.</param>
    /// <param name="held">The actions held on every one of them.</param>
    /// <param name="what">What a failure says was not seen.</param>
    private static void StepUntil(GlitchPlay play, Func<bool> done, GameAction[] held, string what)
    {
        for (int update = 1; update <= Most; update++)
        {
            play.Step(held);
            if (done())
                return;
        }

        throw new CheckFailedException($"Not seen within {Most} updates: {what}.");
    }
}
