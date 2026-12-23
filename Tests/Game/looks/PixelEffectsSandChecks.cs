using Engine.Configuration;
using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Tests.Glitches;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The project's mod Pixel Effects' sand (<c>Mods/pixel_effects</c>, <c>looks/sand</c>, #5256's falling sand made a look, #5311):
/// in which rooms it is shown, what its pens draw there with which values, the grains it throws; with the mod off, the game's
/// sand as before.
/// </summary>
public sealed class PixelEffectsSandChecks
{
    /// <summary>A room of falling sand the pull request treats, and the way in that shows its falls.</summary>
    private const string SandRoom = "rooms/maridia/east_sand_hall.room";

    /// <summary>The door of <see cref="SandRoom"/> Samus comes in by, on the side of the Oasis.</summary>
    private const string SandEntry = "ToOasis";

    /// <summary>The look of the sand, by the name it is made under.</summary>
    private const string Sand = "looks_sand_look_json";

    /// <summary>A tile's size, in the room's pixels.</summary>
    private const int Tile = 16;

    /// <summary>
    /// The look of the sand is in a room of falling sand and shown, its falls and its silt at the depth of the tiles in front, each
    /// with a copy of what is beneath; it is hidden with the 3D effects off, and is not made in a room with no sand.
    /// </summary>
    [Check]
    public void TheSandIsALookOfItsRoomsShownWithThe3DEffectsOnAndOfNoOtherRoom()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(SandRoom, SandEntry);
        play.Run(2);
        play.Session.DrawLooks();
        Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
        Node2D look = (Node2D)(room.FindChild(Sand, recursive: true, owned: false) ?? throw new CheckFailedException("the sand is a look of the room"));
        Expect.True(look.Visible, "it is shown");
        foreach (string name in new[] { "falls", "silt" })
        {
            LookPen pen = look.GetNode<LookPen>(name);
            Expect.Equal(RoomDepth.TilesInFront, pen.ZIndex);
            Expect.True(look.GetNodeOrNull<BackBufferCopy>(name + "Beneath") is { ZIndex: RoomDepth.TilesInFront }, $"the picture beneath {name} is copied for it");
        }

        play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { Effects3D = false });
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
        Expect.False(look.Visible, "with the 3D effects off it is not shown");

        Room other = play.Enter("rooms/brinstar/skree_boost.room", "ToRedTower");
        play.Session.DrawLooks();
        Expect.True(other.FindChild(Sand, recursive: true, owned: false) is null, "it is no look of a room without the pull request's sand");
    }

    /// <summary>
    /// The falls drawn are exactly the falling tiles the display shows, worked out afresh from the terrain: each from the picture
    /// it shows, with its pace, how much sand lies either side and which of its sides are open. The shader is also given each
    /// body whose head is in the sand, Samus first.
    /// </summary>
    [Check]
    public void EachTileOfFallingSandOnTheDisplayIsDrawnFromThePictureItShowsNowWithHowItFallsAndWhatLiesAboutIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(SandRoom, SandEntry);
        play.Run(2);
        play.Session.DrawLooks();
        Terrain terrain = room.Terrain;
        int columns = terrain.WidthInPixels / Tile, rows = terrain.HeightInPixels / Tile;
        double? Falls(int column, int row)
        {
            column = Math.Clamp(column, 0, columns - 1);
            row = Math.Clamp(row, 0, rows - 1);
            return terrain.BlockTypeAtPixel(column * Tile, row * Tile) is { Contact: Rebirth.Shared.BlockContact.PullsDown, HoldsUp: false, StopsVerticalSpeed: false } type
                ? Math.Clamp(type.ContactSpeed.ToNumber() / 2, 0.1, 1) : null;
        }

        // The pull request's falls: each tile of falling sand showing a picture, column by column, that the display shows; its
        // pace half its pull, from a tenth to a whole pixel an update; how many tiles of falling sand lie beside it, up to eight;
        // and whether it pours over an edge, lands, and lies at the fall's left or right side, the room's edge going on as at it.
        PixelRect view = play.Session.Shown.RectOf(play.Session.Camera);
        var wanted = new List<string>();
        for (int column = 0; column < columns; column++)
        {
            for (int row = 0; row < rows; row++)
            {
                if (Falls(column, row) is not { } pace || terrain.PictureDrawnAt(column * Tile, row * Tile) is not { Length: > 0 } picture)
                    continue;
                int x = column * Tile, y = row * Tile;
                if (x + Tile <= view.Left || x >= view.Right || y + Tile <= view.Top || y >= view.Bottom)
                    continue;
                int left = 0, right = 0;
                while (left < 8 && Falls(column - left - 1, row) is not null)
                    left++;
                while (right < 8 && Falls(column + right + 1, row) is not null)
                    right++;
                static int Open(double? kind) => kind is null ? 1 : 0;
                wanted.Add($"{picture} {new Rect2(x, y, Tile, Tile)} {new Vector4((float)pace, left, right, 0)} "
                    + $"{new Vector4(Open(Falls(column, row - 1)), Open(Falls(column, row + 1)), Open(Falls(column - 1, row)), Open(Falls(column + 1, row)))}");
            }
        }

        Expect.True(wanted.Count > 0, "the display shows falling sand");
        LookPen pen = PenOf(room, "falls");
        var drawn = (System.Collections.IEnumerable)typeof(LookPen).GetField("_drawn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(pen)!;
        var got = new List<string>();
        foreach (object each in drawn)
        {
            var picture = (Texture2D)each.GetType().GetProperty("Picture")!.GetValue(each)!;
            var to = (Rect2)each.GetType().GetProperty("To")!.GetValue(each)!;
            var from = (Rect2)each.GetType().GetProperty("From")!.GetValue(each)!;
            Expect.Equal(new Rect2(0, 0, Tile, Tile), from);
            var carried = ((IReadOnlyList<(StringName Name, Variant Value)>)each.GetType().GetProperty("Carried")!.GetValue(each)!).ToDictionary(value => value.Name.ToString(), value => value.Value);
            string path = terrain.PictureDrawnAt((int)to.Position.X, (int)to.Position.Y);
            Expect.True(picture == play.Session.Content.LoadTexture(path), $"the tile at {to.Position} is drawn from {path}, the picture it shows now");
            got.Add($"{path} {to} {(Vector4)carried["fall"]} {(Vector4)carried["sides"]}");
        }

        Expect.Equal(string.Join("\n", wanted), string.Join("\n", got));
        // Samus and each living enemy whose head is in falling sand, Samus first, as the pull request gathers them: the sand
        // breaks over each.
        bool HeadIn(PixelRect body)
        {
            float x = (body.Left + body.Right) / 2f;
            int column = (int)Math.Floor(x / Tile), row = (int)Math.Floor(body.Top / (float)Tile);
            return column >= 0 && row >= 0 && column < columns && row < rows && Falls(column, row) is not null;
        }

        var bodies = new List<Vector4>();
        if (HeadIn(room.Player.BodyRect))
            bodies.Add(new Vector4(room.Player.BodyRect.Left, room.Player.BodyRect.Top, room.Player.BodyRect.Right, room.Player.BodyRect.Bottom));
        foreach (Engine.Actors.Enemy enemy in room.Enemies)
        {
            if (bodies.Count < 8 && enemy.OwnRect is { Width: > 0, Height: > 0 } own && HeadIn(own))
                bodies.Add(new Vector4(own.Left, own.Top, own.Right, own.Bottom));
        }

        var shader = (ShaderMaterial)pen.Material;
        Expect.Equal((float)bodies.Count, (float)shader.GetShaderParameter("body_count"));
        for (int at = 0; at < bodies.Count; at++)
            Expect.Equal(bodies[at], (Vector4)shader.GetShaderParameter("body" + at));
    }

    /// <summary>
    /// The silt is given one to sixteen stretches of whole tiles, each with falling sand above it and none below, ordered down the
    /// room and then across; and after two seconds of play grains are flying, each lasting 12 to 30 updates in two colours.
    /// </summary>
    [Check]
    public void TheSiltCloudsEachStretchWhereFallingSandLandsAndGrainsSplashUpThere()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(SandRoom, SandEntry);
        play.Run(2);
        play.Session.DrawLooks();
        Terrain terrain = room.Terrain;
        bool Falls(int x, int y) => terrain.BlockTypeAtPixel(x, y) is { Contact: Rebirth.Shared.BlockContact.PullsDown, HoldsUp: false, StopsVerticalSpeed: false };

        // Each stretch lies along the top of a tile that falling sand lands on, a whole number of tiles across, those above it all
        // falling sand and those it lies on none; the stretches go down the room, then across, as many as the pull request takes.
        var shader = (ShaderMaterial)PenOf(room, "silt").Material;
        int spans = (int)(float)shader.GetShaderParameter("span_count");
        Expect.True(spans is > 0 and <= 16, $"{spans} stretches where the sand lands");
        Vector4? before = null;
        for (int at = 0; at < spans; at++)
        {
            var span = (Vector4)shader.GetShaderParameter("span" + at);
            Expect.True(span.X % Tile == 0 && span.Y % Tile == 0 && span.Z % Tile == 0 && span.Y > span.X, $"a stretch of whole tiles: {span}");
            for (float x = span.X; x < span.Y; x += Tile)
                Expect.True(Falls((int)x, (int)span.Z - 1) && !Falls((int)x, (int)span.Z), $"falling sand lands at {x}, {span.Z}");
            Expect.True(span.W is >= 0.1f and <= 1, $"it falls at {span.W}");
            Expect.True(before is not { } last || last.Z < span.Z || (last.Z == span.Z && last.Y < span.X), "the stretches go down the room, then across");
            before = span;
        }

        // Grains splash up where it lands: a pixel each, falling back by 320 pixels a second each second, lasting a fifth to two
        // fifths of a second, in the sand's lighter colour for the first half of it and its middle one after.
        for (int update = 0; update < 120; update++)
            play.Run(1);
        play.Session.DrawLooks();
        if (room.FindChild("Bits_grain", recursive: true, owned: false) is not LookBits bits)
            throw new CheckFailedException("grains are thrown where the sand lands");
        var list = (System.Collections.IEnumerable)typeof(LookBits).GetField("_bits", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(bits)!;
        int seen = 0;
        foreach (object bit in list)
        {
            int life = (int)bit.GetType().GetField("Life")!.GetValue(bit)!;
            var colours = (Color[])bit.GetType().GetField("Colours")!.GetValue(bit)!;
            Expect.True(life is >= 12 and <= 30, $"a grain lasts {life} updates");
            Expect.Equal(life + 1, colours.Length);
            int lighter = colours.Count(colour => colour == colours[0]);
            Expect.True(colours[^1] != colours[0] && lighter >= life / 2 && lighter <= life / 2 + 1, $"{lighter} of its {life} updates in its lighter colour");
            seen++;
        }

        Expect.True(seen > 0, "grains are flying");
    }

    /// <summary>A room of quicksand the pull request treats, whose still sand the picture behind the room shows under its tiles' checked sand, and its way in.</summary>
    private const string QuicksandRoom = "rooms/maridia/botwoon_quicksand.room";

    /// <summary>The door of <see cref="QuicksandRoom"/> Samus comes in by.</summary>
    private const string QuicksandEntry = "ToBelowBotwoonEnergyTankLeft";

    /// <summary>
    /// The pass that lays the still sand is handed where each tile's picture and its part in front lie on the terrain's pages, the
    /// pages themselves, and the picture behind the room with where it is laid. Over 60 frames the two maps are made again only
    /// when a tile shows another picture.
    /// </summary>
    [Check]
    public void TheStillSandsPassesAreHandedTheRoomsTilesAndThePictureBehindItAsTheGameDrawsThem()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(QuicksandRoom, QuicksandEntry);
        play.Run(2);
        play.Session.DrawLooks();
        Terrain terrain = room.Terrain;
        LookTiles tiles = room.Looks!.GetChildren().OfType<LookTiles>().SingleOrDefault() ?? throw new CheckFailedException("the room's looks hold its tiles as they are drawn");

        // Each tile: where on the pages the picture it was last drawn with lies, and its part in front, as the terrain draws it.
        (IEnumerable<(Texture2D Picture, int Size)> pages, int cell, int inset) = terrain.Atlas;
        (Texture2D Picture, int Size)[] laid = [.. pages];
        int columns = terrain.Columns, rows = terrain.Rows;
        string Expected(bool front)
        {
            var places = new System.Text.StringBuilder();
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    string picture = terrain.PictureDrawnAt(column * Tile, row * Tile);
                    string? part = front && picture.Length > 0 ? play.Session.Content.FrontOf(picture) : picture;
                    if (part is not { Length: > 0 })
                    {
                        places.Append("- ");
                        continue;
                    }

                    places.Append(part).Append(' ');
                }

                places.Append('\n');
            }

            return places.ToString();
        }

        string Shown(byte[] map, bool front)
        {
            var places = new System.Text.StringBuilder();
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    int at = (row * columns + column) * 4;
                    if (map[at + 3] == 0)
                    {
                        places.Append("- ");
                        continue;
                    }

                    // The picture whose cell it names: the one the terrain packed there.
                    string picture = terrain.PictureDrawnAt(column * Tile, row * Tile);
                    string part = front ? play.Session.Content.FrontOf(picture)! : picture;
                    Expect.Equal((terrain.AtlasPlaceAt(row, column, front)!.Value.Page + 1, terrain.AtlasPlaceAt(row, column, front)!.Value.Cell), (map[at + 2], new Vector2I(map[at], map[at + 1])));
                    places.Append(part).Append(' ');
                }

                places.Append('\n');
            }

            return places.ToString();
        }

        Expect.Equal(Expected(front: false), Shown(tiles.Map, front: false));
        Expect.Equal(Expected(front: true), Shown(tiles.FrontMap, front: true));
        Expect.True(tiles.FrontMap.Where((_, at) => at % 4 == 3).Any(alpha => alpha == 255), "the quicksand's tiles have parts in front, which the map holds");

        // The pass that lays the still sand is handed the two maps, the pages, their cells, and the picture behind the room that
        // scrolls with it, its part in front and where one laying of it lies.
        ShaderMaterial shader = CellsOf(room, "bed");
        Expect.Equal(new Vector2(columns, rows), shader.GetShaderParameter(LookTiles.MapUniform).As<Texture2D>().GetSize());
        Expect.Equal(new Vector2(columns, rows), shader.GetShaderParameter(LookTiles.FrontMapUniform).As<Texture2D>().GetSize());
        for (int page = 0; page < laid.Length; page++)
        {
            Expect.True(ReferenceEquals(laid[page].Picture, shader.GetShaderParameter(LookTiles.PageUniform + page).As<Texture2D>()), $"page {page} is the terrain's own");
            Expect.Equal((float)laid[page].Size, shader.GetShaderParameter(LookTiles.PagesUniform).As<Vector4>()[page]);
        }

        Expect.Equal(new Vector2(cell, inset), shader.GetShaderParameter(LookTiles.CellUniform).As<Vector2>());
        Backdrop behind = room.GetChildren().OfType<Backdrop>().First(layer => !layer.DarkensRoom && layer.ScrollShare == Vector2.One && layer.Picture.Length > 0);
        (Texture2D? picture, Texture2D? inFront, Vector2 laidAt) = behind.Shown;
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture!;
        Expect.True(ReferenceEquals(own, shader.GetShaderParameter(LookTiles.BackdropUniform).As<Texture2D>()), "the picture behind the room is the backdrop's own");
        Expect.Equal(new Vector4(laidAt.X, laidAt.Y, own.GetWidth(), own.GetHeight()), shader.GetShaderParameter(LookTiles.BackdropLaidUniform).As<Vector4>());
        Expect.Equal(new Vector3(1, inFront is null ? 0 : 1, behind.Repeats ? 1 : 0), shader.GetShaderParameter(LookTiles.BackdropShowsUniform).As<Vector3>());

        // Frame after frame it is written again only where what the room's tiles show has changed.
        for (int frame = 0; frame < 60; frame++)
        {
            byte[] map = tiles.Map, front = tiles.FrontMap;
            play.Run(1);
            play.Session.DrawLooks();
            bool same = map.AsSpan().SequenceEqual(tiles.Map) && front.AsSpan().SequenceEqual(tiles.FrontMap);
            Expect.Equal((same, same), (ReferenceEquals(map, tiles.Map), ReferenceEquals(front, tiles.FrontMap)));
        }
    }

    /// <summary>
    /// The places given to the bed cover each tile of still sand, and the open tile over each top, once and with its kind, as
    /// worked out afresh from the terrain; the colours are read from the first tile with sand on all its sides; and the four passes
    /// that lay it are worked out on the first frame and not on the next.
    /// </summary>
    [Check]
    public void TheStillSandIsLaidOnItsPlacesOnceAndItsColoursReadFromATileWithSandAllAboutIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(QuicksandRoom, QuicksandEntry);
        play.Run(1);
        play.Session.DrawLooks();
        Terrain terrain = room.Terrain;
        int columns = terrain.Columns, rows = terrain.Rows;
        Engine.World.BlockType? KindAt(int column, int row) =>
            terrain.BlockTypeAtPixel(column * Tile, row * Tile) is { Contact: Rebirth.Shared.BlockContact.PullsDown } type ? type : null;
        bool Still(int column, int row) => column < 0 || row < 0 || column >= columns || row >= rows
            || KindAt(column, row) is { } kind && (kind.HoldsUp || kind.StopsVerticalSpeed);

        // The pull request's places: each tile of still sand, by how it pulls, and the open tile over each of its tops a body
        // could pass through, by whether a body could pass through the tile over that.
        var wanted = new Dictionary<(int Column, int Row), Vector2>();
        Vector2? reference = null;
        for (int column = 0; column < columns; column++)
        {
            for (int row = 0; row < rows; row++)
            {
                if (!Still(column, row) || column < 0 || KindAt(column, row) is not { } kind)
                    continue;
                wanted[(column, row)] = new Vector2(kind.HoldsUp ? 2 : 1, kind.HoldsUp ? 0 : Math.Max((float)kind.ContactSpeed.ToNumber(), 0.01f));
                if (reference is null && Still(column - 1, row) && Still(column + 1, row) && Still(column, row - 1) && Still(column, row + 1))
                    reference = new Vector2(column * Tile, row * Tile);
            }
        }

        foreach ((int column, int row) in wanted.Keys.ToArray())
        {
            if (wanted[(column, row)].X <= 2 && row > 0 && !Still(column, row - 1) && terrain.IsPassable(column, row - 1))
                wanted[(column, row - 1)] = new Vector2(terrain.IsPassable(column, row - 2) ? 3 : 4, 0);
        }

        Expect.True(reference is not null, "the room has still sand with still sand all about it");
        ShaderMaterial bed = CellsOf(room, "bed");
        int count = (int)bed.GetShaderParameter("place_count").As<float>();
        var got = new Dictionary<(int Column, int Row), Vector2>();
        for (int at = 0; at < count; at++)
        {
            var place = bed.GetShaderParameter("place" + at).As<Vector4>();
            var kind = bed.GetShaderParameter("place_kind" + at).As<Vector2>();
            Expect.True(place.X % Tile == 0 && place.Y % Tile == 0 && place.Z % Tile == 0 && place.W % Tile == 0 && place.Z > place.X && place.W > place.Y, $"a place of whole tiles: {place}");
            for (int column = (int)place.X / Tile; column < (int)place.Z / Tile; column++)
            {
                for (int row = (int)place.Y / Tile; row < (int)place.W / Tile; row++)
                    Expect.True(got.TryAdd((column, row), kind), $"the tile at {column}, {row} lies in one place");
            }
        }

        static string Written(Dictionary<(int Column, int Row), Vector2> places) =>
            string.Join("\n", places.OrderBy(place => place.Key.Column).ThenBy(place => place.Key.Row).Select(place => $"{place.Key.Column},{place.Key.Row} {place.Value.X} {place.Value.Y:0.###}"));
        Expect.Equal(Written(wanted), Written(got));
        Expect.Equal(reference!.Value, CellsOf(room, "candidates").GetShaderParameter("reference").As<Vector2>());

        // It is laid once: its passes worked out afresh on the frame the look was laid, and kept from then.
        foreach (string pass in new[] { "palette", "bed", "source", "lift" })
            Expect.Equal(1f, CellsOf(room, pass).GetShaderParameter("fresh").As<float>());
        play.Run(1);
        play.Session.DrawLooks();
        foreach (string pass in new[] { "palette", "bed", "source", "lift" })
            Expect.Equal(0f, CellsOf(room, pass).GetShaderParameter("fresh").As<float>());
    }

    /// <summary>
    /// The sand's pens and the copies they read lie in their order at three depths, the two veils reading a copy made before the
    /// tiles in front; and each pen of the bed is given her body, first among those about the sand.
    /// </summary>
    [Check]
    public void TheStillSandsPensDrawAtTheirDepthsAndItsVeilsReadTheRoomWithoutItsTilesInFront()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(QuicksandRoom, QuicksandEntry);
        play.Run(2);
        play.Session.DrawLooks();
        Node2D look = (Node2D)(room.FindChild(Sand, recursive: true, owned: false) ?? throw new CheckFailedException("the sand is a look of the room"));
        // In the order they are drawn at each depth, each copy of the picture beneath before what reads it: the bed behind the room's
        // things; the room copied without its tiles in front just behind them, for the two veils, which read that copy over them, and
        // so are handed the room without them; then the falls, the bed in front, which reads what the falls read, and the silt, each
        // with a copy of its own.
        string Drawn(int depth) => string.Join(" ", look.GetChildren().OfType<CanvasItem>().Where(item => item.ZIndex == depth).Select(item => item.Name.ToString()));
        Expect.Equal("bed_behindBeneath bed_behind", Drawn(RoomDepth.Tiles));
        Expect.Equal("behind_tiles_in_frontBeneath", Drawn(RoomDepth.TilesInFront - 1));
        Expect.Equal("bed_veil fall_veil fallsBeneath falls bed_front siltBeneath silt", Drawn(RoomDepth.TilesInFront));
        Expect.Equal("behind_tiles_in_front behind_tiles_in_front", $"{look.GetNode<LookPen>("bed_veil").ReadsBeneathAt} {look.GetNode<LookPen>("fall_veil").ReadsBeneathAt}");
        Expect.Equal(1f, ((ShaderMaterial)look.GetNode<LookPen>("bed_veil").Material).GetShaderParameter("veil").As<float>());
        Expect.Equal(1f, ((ShaderMaterial)look.GetNode<LookPen>("bed_front").Material).GetShaderParameter("front").As<float>());
        Expect.Equal(0f, ((ShaderMaterial)look.GetNode<LookPen>("bed_front").Material).GetShaderParameter("veil").As<float>());

        // Each pen of the bed is given Samus, and Samus and the enemies about the sand, and covers the display's part of the sand.
        PixelRect body = room.Player.BodyRect;
        foreach (string name in new[] { "bed_behind", "bed_veil", "bed_front" })
        {
            var shader = (ShaderMaterial)look.GetNode<LookPen>(name).Material;
            Expect.Equal(new Vector4(body.Left, body.Top, body.Right, body.Bottom), shader.GetShaderParameter("samus").As<Vector4>());
            Expect.Equal(new Vector4(body.Left, body.Top, body.Right, body.Bottom), shader.GetShaderParameter("body0").As<Vector4>());
            Expect.True(shader.GetShaderParameter("body_count").As<float>() >= 1, "Samus is about the sand");
        }
    }

    /// <summary>
    /// The pass that raises the sand's top is given Samus's body and that of each enemy within 32 pixels of the view; with REDUCED
    /// MOTION on it is told to hold still and is given none.
    /// </summary>
    [Check]
    public void TheTopIsPressedBySamusAndTheEnemiesAboutTheViewAndLiesLevelWithReducedMotion()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(QuicksandRoom, QuicksandEntry);
        play.Run(2);
        play.Session.DrawLooks();
        ShaderMaterial lift = CellsOf(room, "lift");
        PixelRect view = play.Session.Shown.RectOf(play.Session.Camera);
        PixelRect body = room.Player.BodyRect;
        var wanted = new List<Vector4> { new(body.Left, body.Top, body.Right, body.Bottom) };
        foreach (Engine.Actors.Enemy enemy in room.Enemies)
        {
            Vector2 at = enemy.Position.ToDisplay();
            if (at.X >= view.Left - 32 && at.X <= view.Right + 32 && at.Y >= view.Top - 32 && at.Y <= view.Bottom + 32 && enemy.OwnRect is { Width: > 0, Height: > 0 } own)
                wanted.Add(new Vector4(own.Left, own.Top, own.Right, own.Bottom));
        }

        Expect.Equal((float)wanted.Count, lift.GetShaderParameter("press_count").As<float>());
        for (int at = 0; at < wanted.Count; at++)
            Expect.Equal(wanted[at], lift.GetShaderParameter("press" + at).As<Vector4>());
        Expect.Equal(0f, lift.GetShaderParameter("steady").As<float>());

        play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { ReducedMotion = true });
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Run(1);
        Expect.Equal(1f, lift.GetShaderParameter("steady").As<float>());
        Expect.Equal(0f, lift.GetShaderParameter("press_count").As<float>());
    }

    /// <summary>With no mod, neither the room of falling sand nor the one of quicksand has a look of the sand, or any bit, pen, pass or map made for one.</summary>
    [Check]
    public void WithTheModOffTheGamesSandIsAsBeforeAndNothingIsMadeForIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        foreach ((string scene, string entry) in new[] { (SandRoom, SandEntry), (QuicksandRoom, QuicksandEntry) })
        {
            Room room = play.Enter(scene, entry);
            play.Run(30);
            play.Session.DrawLooks();
            Expect.True(room.FindChild(Sand, recursive: true, owned: false) is null, "no look of the mod's");
            Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<LookBits>().Count());
            Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<LookPen>().Count());
            Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<LookPass>().Count());
            Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<LookTiles>().Count());
            Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<BackBufferCopy>().Count(copy => copy.ZIndex == RoomDepth.TilesInFront - 1));
        }
    }

    /// <summary>The shader the pass of the look of the sand named <paramref name="name"/> has drawn a picture with, as it was last given what a drawing is.</summary>
    /// <param name="room">A room of sand entered with the mod on; the check fails where the look is not in it.</param>
    /// <param name="name">The pass's name in the look, such as <c>bed</c> or <c>lift</c>.</param>
    private static ShaderMaterial CellsOf(Room room, string name)
    {
        Node pass = (room.FindChild(Sand, recursive: true, owned: false) ?? throw new CheckFailedException("the sand is a look of the room")).GetNode(name);
        return pass.FindChildren("Cells", "ColorRect", recursive: true, owned: false).Select(cells => (ShaderMaterial)((ColorRect)cells).Material)
            .FirstOrDefault(shader => shader.GetShaderParameter("steps").VariantType != Variant.Type.Nil) ?? throw new CheckFailedException($"the pass {name} has been drawn");
    }

    /// <summary>The pen of the look of the sand named <paramref name="name"/>.</summary>
    /// <param name="room">A room of sand entered with the mod on; the check fails where the look is not in it.</param>
    /// <param name="name">The pen's name in the look, such as <c>falls</c> or <c>silt</c>.</param>
    private static LookPen PenOf(Room room, string name) =>
        (room.FindChild(Sand, recursive: true, owned: false) ?? throw new CheckFailedException("the sand is a look of the room")).GetNode<LookPen>(name);
}
