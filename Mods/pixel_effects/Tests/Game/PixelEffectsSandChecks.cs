using Engine.Configuration;
using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Godot;

namespace Game.Tests.Mods.PixelEffects;

/// <summary>
/// The project's mod Pixel Effects' sand (<c>Mods/pixel_effects</c>, <c>looks/sand</c>, #5256's falling sand made a look, #5311):
/// in which rooms it is shown, what its pens draw there with which values, the grains it throws.
/// </summary>
public sealed class PixelEffectsSandChecks
{
    /// <summary>A room of falling sand the pull request treats, and the way in that shows its falls.</summary>
    private const string SandRoom = "rooms/maridia/east_sand_hall.room";

    /// <summary>The door of <see cref="SandRoom"/> Samus comes in by, on the side of the Oasis.</summary>
    private const string SandEntry = "ToOasis";

    /// <summary>The look of the sand, by the name it is made under.</summary>
    private const string Sand = "looks/sand/look.json";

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
        Node2D look = (Node2D)ShownLook.In(room, Sand).Node;
        Expect.True(look.Visible, "it is shown");
        foreach (string name in new[] { "falls", "silt" })
        {
            LookPen pen = look.GetNode<LookPen>(name);
            Expect.Equal(RoomDepth.TilesInFront, pen.ZIndex);
            Expect.True(look.GetNodeOrNull<BackBufferCopy>(name + "Beneath") is { ZIndex: RoomDepth.TilesInFront }, $"the picture beneath {name} is copied for it");
        }

        new PlayerChoices(play.Session.Configuration).Effects3D = false;
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
        Expect.False(look.Visible, "with the 3D effects off it is not shown");

        Room other = play.Enter("rooms/brinstar/skree_boost.room", "ToRedTower");
        play.Session.DrawLooks();
        Expect.True(ShownLook.FoundIn(other, Sand) is null, "it is no look of a room without the pull request's sand");
    }

    /// <summary>
    /// The grains that pass in front of what is in falling sand and fly off it are told to hold still with REDUCED MOTION on, and with
    /// SOFT FLASHES on; the band over a head only with REDUCED MOTION.
    /// </summary>
    [Check]
    public void TheGrainsAboutWhatIsInFallingSandHoldStillWithReducedMotionAndWithSoftFlashes()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(SandRoom, SandEntry);
        string Told(bool reduced, bool soft)
        {
            new PlayerChoices(play.Session.Configuration).ReducedMotion = reduced;
            new PlayerChoices(play.Session.Configuration).SoftFlashes = soft;
            play.Run(1);
            play.Session.DrawLooks();
            float Steady(string pen) => ((ShaderMaterial)PenOf(room, pen).Material).GetShaderParameter("steady").As<float>();
            return $"{Steady("in_falls")} {Steady("falls")}";
        }

        Expect.Equal("0 0", Told(reduced: false, soft: false));
        Expect.Equal("1 1", Told(reduced: true, soft: false));
        Expect.Equal("1 0", Told(reduced: false, soft: true));
        Expect.Equal("0 0", Told(reduced: false, soft: false));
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
            terrain.BlockTypeAtPixel(column * Tile, row * Tile) is { Contact: Engine.Shared.BlockContact.PullsDown } type ? type : null;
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
        using Image places = CellsOf(room, "bed").GetShaderParameter("places").As<Texture2D>().GetImage();
        Expect.Equal(new Vector2I(columns, rows), places.GetSize());
        var got = new Dictionary<(int Column, int Row), (int Kind, int Sinks)>();
        for (int column = 0; column < columns; column++)
        {
            for (int row = 0; row < rows; row++)
            {
                Color place = places.GetPixel(column, row);
                if (place.R8 != 0 || place.G8 != 0)
                    got[(column, row)] = (place.R8, place.G8);
            }
        }

        // Each is held in the picture as its kind and half its pixels an update, out of 255.
        static string Written(Dictionary<(int Column, int Row), (int Kind, int Sinks)> places) =>
            string.Join("\n", places.OrderBy(place => place.Key.Column).ThenBy(place => place.Key.Row).Select(place => $"{place.Key.Column},{place.Key.Row} {place.Value.Kind} {place.Value.Sinks}"));
        Expect.Equal(Written(wanted.ToDictionary(place => place.Key, place => ((int)place.Value.X, (int)Math.Round(Math.Min(place.Value.Y / 2, 1) * 255)))), Written(got));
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
        Node2D look = (Node2D)ShownLook.In(room, Sand).Node;
        // In the order they are drawn at each depth, each copy of the picture beneath before what reads it: the bed behind the room's
        // things; the room copied without its tiles in front just behind them, for the two veils, which read that copy over them, and
        // so are handed the room without them; then the falls, what is in the falls again, the bed in front, which covers its feet, and
        // the silt; the falls and the silt each with a copy of its own.
        string Drawn(int depth) => string.Join(" ", look.GetChildren().OfType<CanvasItem>().Where(item => item.ZIndex == depth).Select(item => item.Name.ToString()));
        Expect.Equal("bed_behindBeneath bed_behind", Drawn(RoomDepth.Tiles));
        Expect.Equal("behind_tiles_in_frontBeneath", Drawn(RoomDepth.TilesInFront - 1));
        Expect.Equal("bed_veil fall_veil fallsBeneath falls in_falls bed_front siltBeneath silt", Drawn(RoomDepth.TilesInFront));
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

        new PlayerChoices(play.Session.Configuration).ReducedMotion = true;
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Run(1);
        Expect.Equal(1f, lift.GetShaderParameter("steady").As<float>());
        Expect.Equal(0f, lift.GetShaderParameter("press_count").As<float>());
    }

    /// <summary>The shader the pass of the look of the sand named <paramref name="name"/> has drawn a picture with, as it was last given what a drawing is.</summary>
    /// <param name="room">A room of sand entered with the mod on; the check fails where the look is not in it.</param>
    /// <param name="name">The pass's name in the look, such as <c>bed</c> or <c>lift</c>.</param>
    private static ShaderMaterial CellsOf(Room room, string name)
    {
        Node pass = ShownLook.In(room, Sand).Pass(name);
        return pass.FindChildren("Cells", "ColorRect", recursive: true, owned: false).Select(cells => (ShaderMaterial)((ColorRect)cells).Material)
            .FirstOrDefault(shader => shader.GetShaderParameter("steps").VariantType != Variant.Type.Nil) ?? throw new CheckFailedException($"the pass {name} has been drawn");
    }

    /// <summary>The pen of the look of the sand named <paramref name="name"/>.</summary>
    /// <param name="room">A room of sand entered with the mod on; the check fails where the look is not in it.</param>
    /// <param name="name">The pen's name in the look, such as <c>falls</c> or <c>silt</c>.</param>
    private static LookPen PenOf(Room room, string name) =>
        ShownLook.In(room, Sand).Pen(name);
}
