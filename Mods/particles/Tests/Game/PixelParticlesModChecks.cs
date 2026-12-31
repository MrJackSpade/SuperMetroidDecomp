using Engine.World.Effects;
using Engine.Actors;
using Engine.Input;
using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Engine.Tests.World;
using Engine.World;
using Godot;

namespace Game.Tests.Mods.Particles;

/// <summary>
/// The project's mod Pixel Particles (<c>Mods/particles</c>, #5303 made a mod of looks, #5311): its bits are a look of every
/// room and its embers a look of the rooms whose heat burns, and each kind of bit is thrown when what it answers happens, and
/// not before. What a kind of bit is thrown by is seen by its bits being made, under the look, as its first is thrown.
/// </summary>
public sealed class PixelParticlesModChecks
{
    /// <summary>The look of its bits, and of its embers, by the names the looks are made under.</summary>
    private const string PixelBits = "looks/pixel_bits/look.json", HeatEmbers = "looks/heat_embers/look.json";

    /// <summary>A stand-in room sixteen tiles across: open air, and solid ground from the top of its sixth row down.</summary>
    private static readonly string[] Rows = ["................", "................", "................", "................", "................", "################"];

    /// <summary>
    /// The landing site has the look of the bits and not of the embers; the Cathedral has both, with no ember as she comes in and
    /// some risen by 150 updates.
    /// </summary>
    [Check]
    public void ItsBitsAreALookOfEveryRoomAndItsEmbersOfTheRoomsWhoseHeatBurns()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("particles"));
        Room landing = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        Expect.True(ShownLook.FoundIn(landing, PixelBits) is not null, "its bits are a look of the Landing Site");
        Expect.True(ShownLook.FoundIn(landing, HeatEmbers) is null, "its embers are no look of the Landing Site, which does not burn");

        Room cathedral = play.Enter("rooms/norfair/cathedral.room", "ToCathedralEntrance");
        Node embers = ShownLook.In(cathedral, HeatEmbers).Node;
        Expect.True(ShownLook.FoundIn(cathedral, PixelBits) is not null, "its bits are a look of the Cathedral");
        Expect.True(embers.GetNodeOrNull("Bits_ember") is null, "no ember has risen as she comes in");
        play.Run(150);
        Expect.True(embers.GetNodeOrNull("Bits_ember") is LookBits, "embers rise through the Cathedral's air");
        Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
    }

    /// <summary>
    /// As she runs along the floor under water the mod's bubbles are thrown at the depth just behind her, and none of the game's
    /// own bursts are made in the room.
    /// </summary>
    [Check]
    public void BubblesRiseFromHerFeetInTheGamesPlaceWhereSheStepsUnderWater()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("particles"));
        Room room = play.Enter("rooms/brinstar/skree_boost.room", "ToRedTower");
        Node bits = ShownLook.In(room, PixelBits).Node;
        int before = room.GetChildren().OfType<CpuParticles2D>().Count();
        for (int update = 0; update < 240; update++)
        {
            play.Session.Step(new GameInput([GameAction.Right], update == 0 ? [GameAction.Right] : []));
            Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play does not stop at a failure of the look");
        }

        LookBits bubbles = bits.GetNodeOrNull<LookBits>("Bits_bubble") ?? throw new CheckFailedException("its bubbles rise where she steps");
        Expect.Equal(before, room.GetChildren().OfType<CpuParticles2D>().Count());

        // Thrown just behind her, as the game's own bubbles are.
        Expect.Equal(RoomDepth.JustBehindPlayer, LookDepths.Of(LookDepths.JustBehindPlayer));
        Expect.Equal(RoomDepth.JustBehindPlayer, bubbles.ZIndex);
    }

    /// <summary>A fall of at least a pixel and a half an update throws dust once she lands, and none on any update before.</summary>
    [Check]
    public void DustIsKickedUpWhereSheLandsFromAFallAndNotWhileSheFalls()
    {
        // A fall of five tiles and a half to the floor.
        using var world = WithTheMod(Pictured(new StandInWorld("................", "................", "................", "................", "................",
            "................", "................", "................", "################")).StartAt(40, 40));
        double fastest = 0;
        for (int updates = 0; fastest == 0 || !world.Player.IsOnGround; updates++)
        {
            Expect.True(updates < 120, "she lands");
            Expect.False(Thrown(world, "dust"), "no dust while she falls");
            world.Step(1);
            fastest = Math.Max(fastest, world.Player.Velocity.Y.ToNumber());
            world.Room.Looks!.AfterUpdate(played: true);
        }

        // The look kicks up dust from a fall of a pixel and a half an update or faster.
        Expect.True(fastest >= 1.5, $"she fell at {fastest} pixels an update at most");
        Expect.True(Thrown(world, "dust"), "dust where she lands");
    }

    /// <summary>A crumble block she stands on throws chips once it breaks, and none while it stands.</summary>
    [Check]
    public void ChipsFlyWhereABlockBreaksAndNotBefore()
    {
        using var world = WithTheMod(Pictured(new StandInWorld("................", "................", "................", "................", "................",
            "##C#############", "################")).StartAt(40, 80));
        var tile = new PixelRect(32, 80, 16, 16);
        for (int updates = 0; world.Room.Terrain.BlocksIn(tile).Count > 0; updates++)
        {
            Expect.True(updates < 60, "the block breaks under her");
            Expect.False(Thrown(world, "chip"), "no chips while the block stands");
            world.Step(1);
            world.Room.Looks!.AfterUpdate(played: true);
        }

        Expect.True(Thrown(world, "chip"), "chips where the block broke");
    }

    /// <summary>An enemy whose death is the big one throws sparks, embers and pieces of shell as it dies, and none in ten updates alive.</summary>
    [Check]
    public void SparksShellAndEmbersBurstWhereAnEnemyDiesAndNotWhileItLives()
    {
        // It dies in the big death its definition gives.
        var standIn = new StandInWorld(Rows).StartAt(40, 80);
        standIn.Assets.With(Engine.Tests.Actors.StandInEnemy.ValuesFile, new Engine.Values.EnemyValues { Death = new Engine.Values.EnemyEffectData { Effect = "effects/enemy_death_big.json" } }.Serialize())
            .With("effects/enemy_death_big.json", """{ "steps": [ { "picture": "", "updates": 10 } ] }""");
        using var world = WithTheMod(standIn, () => { });
        var enemy = world.Place(new Engine.Tests.Actors.StandInEnemy { Name = "Enemy" }, 160, 40);
        world.Setup();
        for (int update = 0; update < 10; update++)
        {
            world.Step(1);
            world.Room.Looks!.AfterUpdate(played: true);
        }

        Expect.False(Thrown(world, "spark", "ember", "shell"), "nothing bursts while it lives");
        enemy.Die();
        world.Room.Looks!.AfterUpdate(played: true);
        Expect.True(Thrown(world, "spark"), "sparks where it died");
        Expect.True(Thrown(world, "ember"), "embers where it died");
        Expect.True(Thrown(world, "shell"), "pieces of its shell where it died");
    }

    /// <summary>An enemy whose definition names no death, as a boss's does not, throws no spark, ember or shell as it dies.</summary>
    [Check]
    public void NothingBurstsWhereAnEnemyDiesInADeathOfNoneOfTheEnemiesKinds()
    {
        // Its definition gives it no death of its own, as a boss whose end is its own.
        using var world = WithTheMod(Pictured(new StandInWorld(Rows)).StartAt(40, 80), () => { });
        var enemy = world.Place(new Engine.Tests.Actors.StandInEnemy { Name = "Enemy" }, 160, 40);
        world.Setup();
        enemy.Die();
        world.Room.Looks!.AfterUpdate(played: true);
        Expect.False(Thrown(world, "spark", "ember", "shell"), "nothing bursts where it died");
    }

    /// <summary>Put into a wall jump with her back to a wall, she throws dust and chips, and neither while she stands by it.</summary>
    [Check]
    public void DustPuffsOffTheWallSheJumpsFrom()
    {
        // A wall the height of the room at its left, and her back to it.
        using var world = WithTheMod(Pictured(new StandInWorld("#...............", "#...............", "#...............", "#...............", "#...............",
            "################")).StartAt(24, 80));
        for (int update = 0; update < 10; update++)
        {
            world.Step(1);
            world.Room.Looks!.AfterUpdate(played: true);
        }

        Expect.False(Thrown(world, "dust", "chip"), "nothing is kicked up as she stands by it");
        Expect.Equal(Engine.Shared.Facing.Right, world.Player.Facing);
        world.Player.ChangeState(new Engine.Actors.WallJumpingState());
        world.Room.Looks!.AfterUpdate(played: true);
        Expect.True(Thrown(world, "dust"), "dust off the wall she jumps from");
        Expect.True(Thrown(world, "chip"), "flecks off the wall she jumps from");
    }

    /// <summary>
    /// Walking off a ledge into lava throws lava as her feet go in and smoke within six updates more, and nothing while she is
    /// on the ledge.
    /// </summary>
    [Check]
    public void LavaHeavesWhereSheGoesInAndSmokeRisesOffHerAsItBurnsHer()
    {
        // A ledge above the lava's surface, and a pit beneath it to the right.
        var world = new StandInWorld("................", "................", "................", "................", "................",
            "######..........", "................", "################").StartAt(40, 80);
        using (world)
        {
            world.Assets.With("liquids/lava.json", """{ "name": "lava", "damage_hundredths": 1 }""");
            WithTheMod(world, () => world.Place(new Liquid { Name = "Lava", TypeFile = "liquids/lava.json", LowSurface = 100, HighSurface = 100 }, 0, 0));
            world.Setup();
            for (int updates = 0; !world.Player.FeetAreInLiquid; updates++)
            {
                Expect.True(updates < 120, "she walks off the ledge into the lava");
                Expect.False(Thrown(world, "lava", "smoke", "ember_rising"), "nothing heaves or smokes on the ledge");
                world.Step(1, GameAction.Right);
                world.Room.Looks!.AfterUpdate(played: true);
            }

            Expect.True(Thrown(world, "lava"), "lava heaves where her feet go in");
            for (int update = 0; update < 6; update++)
            {
                world.Step(1);
                world.Room.Looks!.AfterUpdate(played: true);
            }

            Expect.True(Thrown(world, "smoke"), "smoke rises off her as the lava burns her");
        }
    }

    /// <summary>An enemy frozen for ten updates throws glints as it freezes and shards of ice only once it thaws.</summary>
    [Check]
    public void GlintsShowAsAnEnemyFreezesAndShardsBreakOffAsItThaws()
    {
        using var world = WithTheMod(Pictured(new StandInWorld(Rows)).StartAt(40, 80), () => { });
        var enemy = world.Place(new Engine.Tests.Actors.StandInEnemy { Name = "Enemy" }, 160, 40);
        world.Setup();
        world.Room.Looks!.AfterUpdate(played: true);
        Expect.False(Thrown(world, "ice_glint", "ice_shard"), "nothing glints while it is not frozen");
        enemy.BeginStatus(Engine.Actors.Enemy.Frozen, 10);
        world.Room.Looks!.AfterUpdate(played: true);
        Expect.True(Thrown(world, "ice_glint"), "glints as it freezes");
        Expect.False(Thrown(world, "ice_shard"), "no shards while it is frozen");
        for (int updates = 0; enemy.IsFrozen; updates++)
        {
            Expect.True(updates < 30, "it thaws");
            Expect.False(Thrown(world, "ice_shard"), "no shards before it thaws");
            world.Step(1);
            world.Room.Looks!.AfterUpdate(played: true);
        }

        Expect.True(Thrown(world, "ice_shard"), "shards as it thaws");
    }

    /// <summary>A drop of missiles left where she stands throws sparkles on the update she takes it, and none before.</summary>
    [Check]
    public void SparklesBurstWhereSheTakesADrop()
    {
        using var world = WithTheMod(Pictured(new StandInWorld(Rows)).StartAt(40, 80));
        world.Assets.With("pickups/missile.json", """{ "name": "missile", "adds_to": "missiles", "quantity": 2, "lasts_updates": 50 }""");
        world.Player.Inventory.SetCapacity("missiles", 10);
        world.Room.Spawn(Engine.Actors.Pickups.Of(Engine.Actors.PickupType.Read(world.Assets.Library, "pickups/missile.json"), PixelPosition.FromWhole(42, 70)));
        world.Room.Looks!.AfterUpdate(played: true);
        Expect.False(Thrown(world, "sparkle"), "nothing sparkles while it lies");
        world.Step(1);
        world.Room.Looks!.AfterUpdate(played: true);
        Expect.True(Thrown(world, "sparkle"), "sparkles where she took it");
    }

    /// <summary>
    /// An item that lay for 150 updates in red, green and yellow, and showed blue only as she came to take it, throws its sparkles
    /// in the first three colours and none in blue.
    /// </summary>
    [Check]
    public void AnItemSheTakesSparklesInTheColoursItShowedMostAsItLayAndNotInThoseOfThePictureItLastShowed()
    {
        // It shows a picture of red, green and yellow, the most used first, as she stands, and then one of blue as she goes to
        // take it, for fewer updates.
        Color red = Color.Color8(204, 26, 26), green = Color.Color8(26, 179, 26), yellow = Color.Color8(204, 204, 26), blue = Color.Color8(26, 51, 230);
        Image first = Image.CreateEmpty(16, 16, false, Image.Format.Rgba8);
        first.Fill(red);
        first.FillRect(new Rect2I(0, 0, 16, 5), green);
        first.FillRect(new Rect2I(0, 5, 16, 3), yellow);
        Image second = Image.CreateEmpty(16, 16, false, Image.Format.Rgba8);
        second.Fill(blue);
        const int Standing = 150;
        // The pictures are given before the library is made from them.
        StandInWorld standIn = Pictured(new StandInWorld(Rows));
        standIn.Assets.WithBytes("items/first.png", first.SavePngToBuffer()).WithBytes("items/second.png", second.SavePngToBuffer());
        var world = standIn.StartAt(40, 80);
        using (world)
        {
            world.Assets.With("items/tank_lying.json", $$"""{ "steps": [ { "picture": "items/first.png", "updates": {{Standing}} }, { "picture": "items/second.png", "updates": 600 } ] }""")
                .With("items/tank.json", """{ "name": "missile tank", "expands": "missiles", "expands_by": 5, "timeline": "items/tank_lying.json" }""");
            Engine.World.Objects.Item? item = null;
            WithTheMod(world, () => item = world.Place(new Engine.World.Objects.Item { Name = "Tank", TypeFile = "items/tank.json", RememberedAs = "tank in open room" }, 100, 72));
            world.Setup();
            var visual = item!.GetNode<Engine.Actors.Components.ActorVisual>("Visual");
            string last = "";
            for (int update = 0; !Thrown(world, "sparkle"); update++)
            {
                Expect.True(update < Standing + 120, "she takes the item, and it leaves the room");
                if (world.Room.Objects.Contains(item) && !world.Session.Progress.Has(item.RememberedAs))
                    last = visual.Picture;
                if (update < Standing)
                    world.Step(1);
                else
                    world.Step(1, GameAction.Right);
                world.Room.Looks!.AfterUpdate(played: true);
            }

            Expect.Equal("items/second.png", last);

            // Each sparkle is thrown in a colour lit, and has cooled a step toward the colour itself: of the colours either
            // picture showed, lit, the one it is nearest is the one it was thrown in.
            Color[] candidates = [red, green, yellow, blue];
            Color Lit(Color colour) => new(colour.R + (1 - colour.R) * 0.35f, colour.G + (1 - colour.G) * 0.35f, colour.B + (1 - colour.B) * 0.35f);
            float Apart(Color a, Color b) => MathF.Abs(a.R - b.R) + MathF.Abs(a.G - b.G) + MathF.Abs(a.B - b.B);
            var thrownIn = new HashSet<string>();
            foreach (var bit in ((LookBits)world.Room.FindChild("Bits_sparkle", recursive: true, owned: false)).Shown())
                thrownIn.Add(candidates.OrderBy(candidate => Apart(Lit(candidate), bit.Colour)).First().ToHtml(false));
            Expect.Equal(string.Join(" ", new[] { red, green, yellow }.Select(colour => colour.ToHtml(false)).Order()), string.Join(" ", thrownIn.Order()));
        }
    }

    /// <summary>In a room with a rock ceiling no chip is thrown in 30 updates of stillness, and some are in the 30 after it is shaken.</summary>
    [Check]
    public void GritFallsFromTheRockOverheadWhileTheRoomShakesAndNotWhileItIsStill()
    {
        using var world = WithTheMod(Pictured(new StandInWorld("################", "................", "................", "................", "................",
            "################")).StartAt(40, 80));
        for (int update = 0; update < 30; update++)
        {
            world.Step(1);
            world.Room.Looks!.AfterUpdate(played: true);
        }

        Expect.False(Thrown(world, "chip"), "no grit while the room is still");
        world.Room.Shake(2, 60, ShakeWay.Down, ShakeReach.Tiles);
        for (int update = 0; update < 30; update++)
        {
            world.Step(1);
            world.Room.Looks!.AfterUpdate(played: true);
        }

        Expect.True(Thrown(world, "chip"), "grit falls while it shakes");
    }

    /// <summary>She throws no dust in 30 updates of standing, and some within 90 of running.</summary>
    [Check]
    public void DustTrailsBehindHerFeetAsSheRunsAndNotAsSheStands()
    {
        using var world = WithTheMod(Pictured(new StandInWorld(Rows)).StartAt(40, 80));
        for (int update = 0; update < 30; update++)
        {
            world.Step(1);
            world.Room.Looks!.AfterUpdate(played: true);
        }

        Expect.False(Thrown(world, "dust"), "no dust as she stands");
        for (int update = 0; update < 90; update++)
        {
            world.Step(1, GameAction.Right);
            world.Room.Looks!.AfterUpdate(played: true);
        }

        Expect.True(world.Player.State is Engine.Actors.RunningState, "she runs");
        Expect.True(Thrown(world, "dust"), "dust behind her feet as she runs");
    }

    /// <summary>
    /// As a power bomb kills the enemies of the flyway, the mod's dust falls once one is crumbling and not before, and the game's
    /// crumbling never has particles of its own.
    /// </summary>
    [Check]
    public void DustFallsFromAnEnemyAPowerBombKillsWhileItCrumblesInPlaceOfTheGamesOwnDust()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("particles"));
        Room room = play.Enter("rooms/crateria/flyway.room", "ToParlor");
        Game.Assists.TesterAssists.GrantEquipment(play.Session);
        play.Run(2);
        Game.PowerBomb bomb = play.LayPowerBomb();
        var made = new HashSet<Game.Effects.DustCrumble>();
        bool fell = false;
        for (int update = 0; update < 400 && room.Projectiles.Contains(bomb); update++)
        {
            Expect.True(made.Count > 0 || Shown(room, "crumble_dust").Count == 0, "no dust falls before anything crumbles");
            play.Session.Step(GameInput.None);
            play.Session.DrawLooks();
            Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
            made.UnionWith(room.GetChildren().OfType<Game.Effects.DustCrumble>());
            fell |= Shown(room, "crumble_dust").Count > 0;
            foreach (Game.Effects.DustCrumble crumbling in room.GetChildren().OfType<Game.Effects.DustCrumble>())
                Expect.Equal(0, crumbling.FindChildren("*", "CPUParticles2D", recursive: true, owned: false).Count);
        }

        Expect.True(made.Count > 0, "the game's own crumbling is made under the look");
        Expect.True(fell, "dust falls from what crumbles");
    }

    /// <summary>Where each bit of the kinds <paramref name="kinds"/> shows now in <paramref name="room"/>, its top left whole pixel.</summary>
    /// <param name="room">The room whose look throws them.</param>
    /// <param name="kinds">The bits' names in the look; one never thrown adds nothing.</param>
    private static List<Vector2> Shown(Room room, params string[] kinds) =>
        [.. kinds.SelectMany(kind => room.FindChild("Bits_" + kind, recursive: true, owned: false) is LookBits bits ? bits.Shown().Select(bit => bit.At) : [])];

    /// <summary>Whether a bit of any of the kinds <paramref name="kinds"/> has been thrown in the world's room.</summary>
    /// <param name="world">A stand-in world with the mod laid over it.</param>
    /// <param name="kinds">The bits' names in the look; any one of them thrown at any time since the room began is enough.</param>
    private static bool Thrown(StandInWorld world, params string[] kinds) =>
        kinds.Any(kind => world.Room.FindChild("Bits_" + kind, recursive: true, owned: false) is LookBits);

    /// <summary>
    /// Gives the solid rock and the crumble blocks of <paramref name="world"/>'s room a picture, a brown tile with a darker
    /// row along its foot, and leaves the mod to be laid and the room to be set up (<see cref="WithTheMod"/>).
    /// </summary>
    /// <param name="world">A stand-in world not yet set up, whose rock and crumble blocks are given a picture here; it is answered again.</param>
    private static StandInWorld Pictured(StandInWorld world)
    {
        Godot.Image rock = Godot.Image.CreateEmpty(16, 16, false, Godot.Image.Format.Rgba8);
        rock.Fill(new Godot.Color(0.6f, 0.5f, 0.4f));
        for (int x = 0; x < 16; x++)
            rock.SetPixel(x, 15, new Godot.Color(0.2f, 0.15f, 0.1f));
        string room = System.IO.File.ReadAllText(System.IO.Path.Combine(world.Assets.Folder, "room.json"));
        string pictured = room.Replace("\"#\": { \"kind\": \"solid\" }", "\"#\": { \"kind\": \"solid\", \"picture\": \"tiles/rock.png\" }")
            .Replace("\"C\": { \"kind\": \"block\", \"block\": \"blocks/crumble.json\" }", "\"C\": { \"kind\": \"block\", \"block\": \"blocks/crumble.json\", \"picture\": \"tiles/rock.png\" }");
        Expect.True(pictured != room, "the stand-in room's rock is given its picture");
        // The room written again, the library is made afresh, and reads the picture's name.
        world.Assets.With("room.json", pictured).WithBytes("tiles/rock.png", rock.SavePngToBuffer());
        return world;
    }

    /// <summary>
    /// Switches the 3D effects on in a stand-in world, lays the mod Pixel Particles over its assets, as the session lays the
    /// mods installed, and has its shaders read, and answers the world.
    /// </summary>
    /// <param name="world">A stand-in world not yet set up, with the assets a check needs already given.</param>
    /// <param name="placing">
    /// Places what the check wants in the room, which the check then sets up itself; null to have the room set up here as it is.
    /// </param>
    private static StandInWorld WithTheMod(StandInWorld world, Action? placing = null)
    {
        world.Definition.MakesPlayer = static () => new StandInOfTheGame { Name = "Player" };
        world.Definition.Display["effects_3d"] = true;
        world.Session.Content.LayOver([RepositoryFolder.Of("Mods", "particles", "Release")]);
        LookShaders.Check(world.Session.Content, world.Session.Definition.AllLookPieces);
        if (placing is null)
            world.Setup();
        else
            placing();
        return world;
    }
}
