using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Menus;
using Game.Tests.Glitches;
using Engine.Scripting;
using Game.Loading;
using Game.WaysToPlay;

namespace Game.Tests;

/// <summary>
/// The project's example mod (<c>Mods/example</c>) played as it is published, each thing a mod can do with it: things that
/// are data alone (#4975, #4977), rooms (#4976), answers to decisions and moments (#4978, #5386) and code of every kind (#4979).
/// </summary>
public sealed partial class ExampleModChecks
{
    /// <summary>A room, an enemy and an item of a mod's that are data alone are in the world: the doors lead there and back, the enemy is the one it is made from but for what it says, and the item grants what its equipment says.</summary>
    [Check]
    public void ARoomAnEnemyAndAnItemAreDataAlone()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/landing_site.room", "AtGunship", [], static _ => { }), new ProjectMod("example", "new_things"));
        GameSession session = play.Session;
        Expect.Equal(new ExitRef("rooms/crateria/example_hall.room", "ToLandingSiteFromHall"), session.WorldIndex.Exit(new ExitRef("rooms/crateria/landing_site.room", "ToCrateriaTube")).LeadsTo);
        Expect.Equal(new ExitRef("rooms/crateria/crateria_tube.room", "ToLandingSite"), session.WorldIndex.Exit(new ExitRef("rooms/crateria/example_hall.room", "ToCrateriaTubeFromHall")).LeadsTo);
        play.Until(static session => session.RoomInPlay is not null);
        Room hall = play.Enter("rooms/crateria/example_hall.room", "ToLandingSiteFromHall");
        Enemy enemy = hall.Enemies.Single();
        Expect.Equal("enemies/example_multiviola.json 200", $"{enemy.DataFile} {enemy.Health.Current}");
        Expect.False(session.Player.Inventory.Can(Data.Abilities.HighJump));
        session.Player.Position = PixelPosition.FromWhole(200, 140);
        play.Until(static session => session.Player.Inventory.Can(Data.Abilities.HighJump));
        Expect.True(session.Player.Inventory.Can(Data.Abilities.ScrewAttack));
        play.Until(static session => session.Mode is MessageBoxMode);
        Expect.True(session.Progress.Has("example_hall_boots"), "its place remembers it was taken");
    }

    /// <summary>
    /// The Example's look of the Landing Site (#5311): its shader is made as the mods are laid, before any room shows it, and
    /// the room's pen draws with that very shader, at the depth of what is laid over the room, its look stepping and drawing
    /// through play and frames.
    /// </summary>
    [Check]
    public void ALooksShaderIsMadeAsTheModsAreLaidAndItsRoomDrawsWithIt()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/landing_site.room", "AtGunship", [], static _ => { }), new ProjectMod("example"));
        IReadOnlyList<Engine.Looks.LookShader> looks = Engine.Looks.LookShaders.In(play.Session.Mods.Layers(playHeld: false), play.Session.Definition.AllLookPieces);
        Expect.Equal(1, looks.Count(look => look.From.EndsWith("looks/landing_mist/mist.gdshader", StringComparison.Ordinal)));
        foreach (Engine.Looks.LookShader look in looks)
            Expect.True(KeptShaders.Holds(look.Text), $"{look.From} is made as the mods are laid, before a room shows it");

        play.Until(static session => session.RoomInPlay is not null);
        Room landing = play.Session.RoomInPlay!;
        Engine.Looks.LookPen pen = landing.FindChildren("mist", "", recursive: true, owned: false).OfType<Engine.Looks.LookPen>().Single();
        Expect.Equal(RoomDepth.Overlay, pen.ZIndex);
        Expect.True(ReferenceEquals(KeptShaders.Of(looks.Single(look => look.From.EndsWith("mist.gdshader", StringComparison.Ordinal)).Text), ((Godot.ShaderMaterial)pen.Material).Shader),
            "the pen draws with the shader made as the mods were laid");
        for (int frame = 0; frame < 30; frame++)
        {
            play.Run(2);
            play.Session.DrawLooks();
        }

        Expect.True(play.Session.Mode is not IModFailureScreen, $"play goes on with the look, under {play.Session.Mode.GetType().Name}");
    }

    /// <summary>
    /// A game a way to play begins at a place the save map marks remembers being saved there, as one saved there in play does;
    /// and one begun in a room of a mod's own, saved nowhere else, is taken up from there, not as the game saved by itself as
    /// Ceres was left.
    /// </summary>
    [Check]
    public void AGameBegunByAWayToPlayIsTakenUpWhereItBegan()
    {
        using (var gunship = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/landing_site.room", "AtGunship", [], static _ => { }), new ProjectMod("example", "code")))
        {
            gunship.Until(static session => session.RoomInPlay is not null);
            Expect.True(gunship.Session.Saves.Read(gunship.Session.Slot).Facts.Contains(SaveData.SavedAtFact("AtGunship")), "it remembers being saved in the gunship");
        }

        using var arena = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/example_arena.room", "InExampleArena", [], static _ => { }), new ProjectMod("example", "code"));
        arena.Until(static session => session.RoomInPlay is not null);
        SaveData saved = arena.Session.Saves.Read(arena.Session.Slot);
        Expect.Equal("rooms/crateria/example_arena.room InExampleArena", $"{saved.Room} {saved.EntryPoint}");
        Expect.False(GameLoad.SavedLeavingCeres(arena.Session), "it is no game saved as Ceres was left");
        saved.EntryPoint = Data.Gunship.LandingEntryPoint;
        arena.Session.Saves.Write(arena.Session.Slot, saved);
        Expect.True(GameLoad.SavedLeavingCeres(arena.Session), "one saved where she lands from Ceres is");
    }

    /// <summary>Data answers a decision outright and under a condition, and a rule of data follows an enemy's death, with no code.</summary>
    [Check]
    public void DecisionsAndWhatFollowsAMomentAreDataAlone()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/landing_site.room", "AtGunship", [], static _ => { }), new ProjectMod("example", "rules"));
        play.Until(static session => session.RoomInPlay is not null);
        Room room = play.Session.RoomInPlay!;
        Player player = play.Session.Player;
        Expect.True(player.Decides(PlayerDecisions.RollingBuildsDash));
        Expect.False(player.Decides(PlayerDecisions.LandingHoldsStill));
        player.Inventory.Grant(Data.Equipment.GravitySuit);
        Expect.True(player.Decides(PlayerDecisions.LandingHoldsStill));
        Enemy enemy = room.Content.MakeEnemy("enemies/orange_zoomer.json");
        enemy.Position = player.Position;
        room.Spawn(enemy);
        enemy.Die();
        Expect.True(play.Session.Progress.Has("example_killed_a_zoomer"));
    }

    /// <summary>
    /// The way to play that is code begins its game with what it was chosen; the boss, its flames, the thing in the room,
    /// the state it puts Samus in, the sequence its end starts, the moment and the decision are all code, and each does as
    /// its code says.
    /// </summary>
    [Check]
    public void AWayToPlayABossAndAllItsRoomAreCode()
    {
        using var play = new ModPlaying(static () => new ScriptedMode("modes/example_practice.json", [], static () => new TitleMode()), new ProjectMod("example", "code"));
        GameSession session = play.Session;
        Expect.True(session.Mode is ScriptedMode, $"{session.Mode.GetType().Name} is in control");
        play.Press(GameAction.MenuRight);
        play.Press(GameAction.Confirm);
        play.Until(static session => session.Mode is PlayingMode);
        Room arena = session.RoomInPlay!;
        Expect.Equal("rooms/crateria/example_arena.room 15 morph", $"{arena.Scene} {session.Player.Inventory.Amount(Data.Amounts.Missiles)} {(session.Player.Inventory.Can(Data.Abilities.Morph) ? "morph" : "")}");
        Expect.True(session.Saves.Has(session.Slot), "the game is saved as it begins");
        Expect.False(session.Saves.Read(session.Slot).Facts.Any(static fact => fact.Contains("example", StringComparison.OrdinalIgnoreCase)), "the saved game holds nothing of the mod");

        // The enemy on foot has a check of its own.
        arena.Enemies.Single(enemy => enemy.Name == "ExampleHopper").Die();
        play.Run(1);
        var boss = (ScriptedEnemy)arena.Enemies.Single();
        PixelPosition stood = boss.Position;
        Expect.False(session.Player.Decides(PlayerDecisions.FallKeepsSpeedOffFloor), "the code answers no while the boss lives");
        play.Until(_ => arena.Projectiles.OfType<Projectile>().Where(static shot => shot is IModded).Any());
        Expect.True(boss.Position != stood, "it flies as its code says");
        Projectile flame = arena.Projectiles.OfType<Projectile>().Where(static shot => shot is IModded).First();
        Pixels down = flame.Velocity.Y;
        play.Run(4);
        Expect.True(flame.HasEnded || flame.Velocity.Y - down == Pixels.FromNumber(0.25), $"its flames fall faster each update: {down} and then {flame.Velocity.Y}");

        // The lift's touch puts her in the state that is code, which ends of itself.
        RoomObject lift = arena.Objects.OfType<ScriptedObject>().Single();
        session.Player.BeInvincibleFor(1000);
        session.Player.Position = lift.Position;
        play.Until(static session => session.Player.State is ScriptedState);
        PixelPosition from = session.Player.Position;
        play.Until(static session => session.Player.State is not ScriptedState);
        Expect.True(session.Player.Position.Y < from.Y, "it lifted her");

        boss.Die();
        Expect.True(session.Progress.Has("example_boss_defeated"), "the moment's code recorded its end");
        Expect.True(session.Player.Decides(PlayerDecisions.FallKeepsSpeedOffFloor), "the code answers yes once it is gone");
        RoomSequence ending = arena.GetChildren().OfType<ScriptedSequence>().Single();
        Expect.True(ending.IsRunning && arena.ShakeStrength > 0, "its end started the sequence, which shakes the room");
        play.Run(1);
        (string _, Godot.AudioStream? tune, bool music, _, _, _) = session.Sounds.TakeMade().Single(made => made.Channel == "look_music:looks/arena_sparks/look.json");
        Expect.True(music && tune is Godot.AudioStreamWav { Stereo: true } && tune.GetLength() == 2.5, $"the look plays the mod's tune, out of its notes, for its two and a half seconds: {tune?.GetLength()}");
        play.Run(1);
        Expect.True(session.Sounds.MusicGain < 1, "the room's music goes down under it");
        play.Until(_ => !ending.IsRunning);
        Expect.Equal(60, ending.Elapsed - 1);
    }

    /// <summary>
    /// The functions of a mod's <c>code/events.luau</c> are called with nothing naming the file (#5386): the example's records
    /// that Samus came into the area its room marks out with a trigger of no target, and that she took the room's item.
    /// </summary>
    [Check]
    public void AModsOwnFunctionsAnswerAnAreaEnteredAndAnItemTaken()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/example_vault.room", "InExampleVault", [], static _ => { }), new ProjectMod("example", "code"));
        play.Until(static session => session.Mode is PlayingMode);
        GameSession session = play.Session;
        Expect.False(session.Progress.Has("example_threshold_crossed"), "she stands outside the area");
        session.Player.Position = PixelPosition.FromWhole(136, 186);
        play.Until(static session => session.Progress.Has("example_threshold_crossed"));
        Expect.False(session.Progress.Has("example_vault_emptied"), "the item lies there still");
        session.Player.Position = PixelPosition.FromWhole(200, 186);
        play.Until(static session => session.Progress.Has("example_vault_emptied"));
        Expect.True(session.Progress.Has("example_vault_missiles"), "its place remembers it was taken");
    }

    /// <summary>
    /// A mod is told of the player's coming into a trigger that names no target once, however long they stay, and again once
    /// they have left and come back (#5386): the same of a trigger that fires once and of one that fires on every update it is
    /// touched. Neither fails for having nothing to tell.
    /// </summary>
    [Check]
    public void ATriggerWithNoTargetIsToldOfOnceEachTimeItIsEntered()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn(ProbeRoom, "InProbe", [], static _ => { }), static mods => InstallEvents(mods, "counts", """
            local Events = {}
            local times = {}
            function Events.on_trigger_entered(room, name)
                times[name] = (times[name] or 0) + 1
                room:record_fact(name .. "_" .. times[name])
            end
            return Events
            """, withRoom: true));
        play.Until(static session => session.Mode is PlayingMode);
        Player player = play.Session.Player;
        for (int time = 1; time <= 2; time++)
        {
            ExpectTold(time - 1);
            player.Position = PixelPosition.FromWhole(136, 186);
            play.Until(session => session.Progress.Has($"Once_{time}") && session.Progress.Has($"WhileTouched_{time}"));
            play.Run(30);
            ExpectTold(time);
            player.Position = PixelPosition.FromWhole(60, 186);
            play.Run(2);
        }

        ExpectTold(2);

        // That each trigger has been told of no more than so many times.
        void ExpectTold(int times)
        {
            foreach (string trigger in new[] { "Once", "WhileTouched" })
                Expect.False(play.Session.Progress.Has($"{trigger}_{times + 1}"), $"{trigger} is told of {times} times and no more");
        }
    }

    /// <summary>
    /// Where two mods give the function of one moment, each one's is called, and neither takes the other's place (#5386):
    /// also where a rule of each has opened its mod's code with another file before the moment's own file is asked for.
    /// </summary>
    [Check]
    public void EveryModsFunctionForAMomentIsCalled()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn(ProbeRoom, "InProbe", [], static _ => { }), static mods =>
        {
            InstallEvents(mods, "one", Records("one_was_told"), withRoom: true, withRule: true);
            InstallEvents(mods, "two", Records("two_was_told"), withRoom: false, withRule: true);
        });
        play.Until(static session => session.Mode is PlayingMode);
        play.Session.Player.Position = PixelPosition.FromWhole(136, 186);
        play.Until(static session => session.Progress.Has("one_was_told") && session.Progress.Has("two_was_told"));

        // Code that records a fact as a trigger is entered.
        static string Records(string fact) => $"local Events = {{}}\nfunction Events.on_trigger_entered(room, name)\n  room:record_fact(\"{fact}\")\nend\nreturn Events";
    }

    /// <summary>
    /// A mod's code is given what is in the room, each in the list of its kind (#4798): the enemies, the shots of both sides,
    /// the room's objects and the drops, and none that has been taken out of the room and is gone only as the update ends.
    /// </summary>
    [Check]
    public void AModsCodeGoesThroughWhatIsInTheRoom()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn(ProbeRoom, "InProbe", [], static _ => { }), static mods => InstallEvents(mods, "lists", """
            local Events = {}
            function Events.step(room)
                local when = if room:has_fact("taken_out") then "after" elseif room:has_fact("put_in") then "with" else "before"
                local lists = { room:enemies(), room:shots(), room:objects(), room:pickups() }
                local counts = {}
                for at, list in lists do
                    counts[at] = #list
                    for _, thing in list do
                        local x, y = thing:position()
                        room:record_fact(`{when}_{at}_at_{x}_{y}`)
                    end
                end
                room:record_fact(`{when}_{table.concat(counts, "_")}`)
            end
            return Events
            """, withRoom: true));
        Room room = play.UntilInPlay();
        Engine.Core.Progress progress = play.Session.Progress;
        play.Run(1);
        Expect.True(progress.Has("before_0_0_1_0"), "the room has its item alone");

        PixelPosition above = play.AboveSamus(60);
        Enemy enemy = play.PlaceEnemy("enemies/orange_zoomer.json", PixelPosition.FromWhole(200, 100));
        Projectile theirs = play.PlaceShot("effects/ceres_debris_light.json", PixelPosition.FromWhole(160, 100));
        Projectile hers = play.LayPowerBomb(PixelPosition.FromWhole(120, 100));
        Pickup drop = play.PlacePickup("pickups/missile.json", above);
        progress.Record("put_in");
        play.Run(1);
        Expect.True(progress.Has("with_1_2_1_1"), "each is in the list of its kind");
        Expect.True(progress.Has($"with_4_at_{above.X.Whole}_{above.Y.Whole}"), "the drop says where it lies");

        foreach (IRoomEntity gone in new IRoomEntity[] { enemy, theirs, hers, drop })
            room.Remove(gone);
        progress.Record("taken_out");
        play.Run(1);
        Expect.True(progress.Has("after_0_0_1_0"), "none that is leaving the room is in a list");
    }

    /// <summary>A drop a mod's code moves onto Samus is taken there on the same update, and not where it lay (#4798).</summary>
    [Check]
    public void ADropAModsCodeMovesIsTakenWhereItNowIs()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn(ProbeRoom, "InProbe", [], static _ => { }), static mods => InstallEvents(mods, "moves", """
            local Events = {}
            function Events.step(room)
                if not room:has_fact("moves_them") then
                    return
                end
                local x, y = room:player():position()
                for _, pickup in room:pickups() do
                    pickup:set_position(x, y)
                end
            end
            return Events
            """, withRoom: true));
        Room room = play.UntilInPlay();
        Inventory inventory = play.Session.Player.Inventory;
        inventory.SetCapacity(Data.Amounts.Missiles, 10);
        play.PlacePickup("pickups/missile.json", play.AboveSamus(60));
        play.Run(3);
        int held = inventory.Amount(Data.Amounts.Missiles);
        Expect.Equal(1, room.Pickups.Count);

        play.Session.Progress.Record("moves_them");
        play.Run(1);
        Expect.True(inventory.Amount(Data.Amounts.Missiles) > held, "she has what it gives");
        Expect.Equal(0, room.Pickups.Count);
    }

    /// <summary>A mod's <c>step</c> is called once on each update the room is played, and not while the game is paused (#4798).</summary>
    [Check]
    public void AModsStepIsCalledOnceAnUpdatePlayed()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn(ProbeRoom, "InProbe", [], static _ => { }), static mods => InstallEvents(mods, "steps", """
            local Events = {}
            local times = 0
            function Events.step(room)
                times += 1
                room:record_fact(`stepped_{times}`)
            end
            return Events
            """, withRoom: true));
        play.UntilInPlay();
        int before = Stepped();
        for (int update = 1; update <= 5; update++)
        {
            play.Run(1);
            Expect.Equal(before + update, Stepped());
        }

        play.Pause();
        int paused = Stepped();
        play.Run(30);
        Expect.True(play.Session.Mode is PauseScreen, "the game is paused still");
        Expect.Equal(paused, Stepped());

        // How many times the code has been stepped so far.
        int Stepped()
        {
            int times = 0;
            while (play.Session.Progress.Has($"stepped_{times + 1}"))
                times++;
            return times;
        }
    }

    /// <summary>A mod's code is told how long Samus has charged, which is what her weapons count (#4798).</summary>
    [Check]
    public void AModsCodeIsToldHowLongSamusHasCharged()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn(ProbeRoom, "InProbe", [], static _ => { }), static mods => InstallEvents(mods, "charge", """
            local Events = {}
            function Events.step(room)
                room:record_fact(`charged_{room:player():charged_for()}`)
            end
            return Events
            """, withRoom: true));
        play.UntilInPlay();
        play.Give(Data.Equipment.ChargeBeam);
        play.Run(1);
        Expect.Equal(0, play.Samus.Weapons.ChargedFor);
        Expect.True(play.Session.Progress.Has("charged_0"), "she charges nothing");
        play.Until(_ => play.Samus.Weapons.ChargedFor >= 20, GameAction.Attack);
        int charged = play.Samus.Weapons.ChargedFor;
        Expect.True(play.Session.Progress.Has($"charged_{charged}"), $"the code is told of {charged} updates");
        Expect.False(play.Session.Progress.Has($"charged_{charged + 1}"), "and of no more");
    }

    /// <summary>The room <see cref="InstallEvents"/> gives a mod.</summary>
    private const string ProbeRoom = "rooms/crateria/events_probe.room";

    /// <summary>Installs in <paramref name="mods"/> a mod whose <c>code/events.luau</c> is <paramref name="code"/>.</summary>
    /// <param name="mods">The store the mod is added to.</param>
    /// <param name="id">The mod's id, which is its name too.</param>
    /// <param name="code">The Luau of its functions.</param>
    /// <param name="withRoom">Whether it holds <see cref="ProbeRoom"/> as well: one screen with two triggers of one region, neither with a target, one of them firing while touched, and an item beyond them.</param>
    /// <param name="withRule">Whether it holds a rule that runs another file of its code as a room is entered, which opens its code before the moments' file is asked for.</param>
    private static void InstallEvents(InstalledMods mods, string id, string code, bool withRoom, bool withRule = false) => mods.Install(folder =>
    {
        File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), $"{{ \"id\": \"{id}\", \"name\": \"{id}\" }}");
        File.WriteAllText(InstalledMods.PlaceIn(folder, "code/events.luau"), code);
        if (withRule)
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, "rules.json"), $"{{ \"{id}_enters\": {{ \"on\": \"room_entered\", \"runs\": \"code/{id}_enters.luau\" }} }}");
            File.WriteAllText(InstalledMods.PlaceIn(folder, $"code/{id}_enters.luau"), "local Enters = {}\nfunction Enters.on_room_entered(room)\nend\nreturn Enters");
        }

        if (!withRoom)
            return;
        File.WriteAllText(InstalledMods.PlaceIn(folder, ProbeRoom), """
            {
              "area": "crateria",
              "map_cell": [48, 1],
              "map_cells": [[0, 0]],
              "versions": {
                "otherwise": { "layout_file": "rooms/crateria/bomb_torizo_in_lower_crateria.json", "music": "lower_crateria", "music_set": "lower_crateria", "screens": [2] }
              },
              "player_in_view": [96, 160],
              "view_above_while_rising": 160,
              "things": {
                "Terrain": { "kind": "terrain", "layout_file": "rooms/crateria/bomb_torizo_in_lower_crateria.json" },
                "FromProbe": {
                  "kind": "door", "at": [0, 96], "travel": "left", "samus_step": 0.78125,
                  "leads_to_room": "rooms/crateria/landing_site.room", "leads_to_exit": "ToCrateriaTube", "arrival_offset": [40, 40]
                },
                "InProbe": { "kind": "entry_point", "at": [56, 186], "places_view": true, "view_at": [0, 0] },
                "Once": { "kind": "trigger", "at": [128, 160], "size": [16, 48] },
                "WhileTouched": { "kind": "trigger", "at": [128, 160], "size": [16, 48], "while_touched": true },
                "Missiles": { "definition": "items/missile_tank.json", "at": [200, 200], "remembered_as": "events_probe_missiles" }
              }
            }
            """);
    });

    /// <summary>
    /// An enemy on foot that is code: its touch hurts only as it leaps, and heals it; it takes the shape of its leap and
    /// its own again as it lands on ground; and the ball it spits, which its code moves, bounces and flickers (#5071).
    /// </summary>
    [Check]
    public void AnEnemyOnFootStrikesOnlyAsItLeapsAndItsBallBounces()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/example_arena.room", "InExampleArena", [], static _ => { }), new ProjectMod("example", "code"));
        play.Until(static session => session.RoomInPlay is not null);
        GameSession session = play.Session;
        Room arena = session.RoomInPlay!;
        arena.Enemies.Single(enemy => enemy.Name == "ExampleBoss").Die();
        play.Run(1);
        var hopper = (ScriptedEnemy)arena.Enemies.Single(enemy => enemy.Name == "ExampleHopper");
        Engine.Collision.Collider body = hopper.GetChildren().OfType<Engine.Collision.Collider>().Single(part => part.Name == "Body");
        Player player = session.Player;
        int Energy() => player.Inventory.Amount(Data.Amounts.Energy);

        // At rest on the ground it touches her and does nothing.
        play.Until(_ => hopper.Playing == "idle" && hopper.Updates > 20);
        int energy = Energy();
        player.Position = hopper.Position;
        play.Run(10);
        Expect.Equal($"{energy} 16", $"{Energy()} {body.Size.X}");

        // Out of the ball's way and safe from it, so that nothing but the room meets it.
        player.Position = PixelPosition.FromWhole(40, 100);
        player.BeInvincibleFor(1000);
        Projectile? ball = null;
        play.Until(_ => (ball = arena.Projectiles.OfType<Projectile>().Where(static shot => shot is IModded).FirstOrDefault()) is not null);
        play.Until(_ => ball!.Velocity.Y > Pixels.Zero);
        play.Until(_ => ball!.HasEnded || ball.Velocity.Y.IsNegative);
        Expect.False(ball!.HasEnded, "it bounces");
        play.Until(_ => ball.HasEnded || !ball.Visible);
        Expect.False(ball.HasEnded, "it flickers before it is gone");

        hopper.Health.Take(30);
        int left = hopper.Health.Current;
        play.Until(_ => hopper.Playing == "bouncing");
        Expect.Equal(12, body.Size.X);
        player.BeInvincibleFor(0);
        player.Position = hopper.Position;
        play.Until(_ => Energy() < energy);
        Expect.Equal($"{energy - 8} {left + 20}", $"{Energy()} {hopper.Health.Current}");
        play.Until(_ => hopper.Playing == "idle");
        Expect.Equal(16, body.Size.X);
    }

    /// <summary>
    /// None of the cartridge's limits hold a mod's enemy (#5072): struck, it is thrown from where the blow came from, blinks,
    /// and launches more than the room has places for, taking none of them; and its own sounds are heard together, each on
    /// a channel of its own, and fall silent as the game is paused.
    /// </summary>
    [Check]
    public void AnEnemyThatIsCodeIsHeldByNoneOfTheCartridgesLimits()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/example_arena.room", "InExampleArena", [], static _ => { }), new ProjectMod("example", "code"));
        play.Until(static session => session.RoomInPlay is not null);
        GameSession session = play.Session;
        Room arena = session.RoomInPlay!;
        arena.Enemies.Single(enemy => enemy.Name == "ExampleBoss").Die();
        var hopper = (ScriptedEnemy)arena.Enemies.Single(enemy => enemy.Name == "ExampleHopper");
        Engine.Collision.Collider body = hopper.GetChildren().OfType<Engine.Collision.Collider>().Single(part => part.Name == "Body");
        play.Until(_ => hopper.Updates > 20 && arena.PlaceHolders.Count == 0);
        session.Player.BeInvincibleFor(1000);
        session.Player.Position = PixelPosition.FromWhole(40, 100);

        foreach (int side in new[] { -1, 1 })
        {
            Pixels stood = hopper.Position.X;
            session.Sounds.TakeAccepted();
            hopper.TakeHit(new Hit(1, HitSide.Player, HitKind.Contact) { At = hopper.Position + PixelOffset.FromWhole(side * 8, 0) }, body);
            Expect.Equal("20 0", $"{arena.Projectiles.OfType<Projectile>().Where(static shot => shot is IModded).Count(shot => shot.Age == 0)} {arena.PlaceHolders.Count}");
            Expect.Equal("example_spit example_spit", string.Join(" ", session.Sounds.TakeAccepted().Select(sound => $"{sound.Sound} {sound.Channel}")));
            bool hid = false;
            for (int update = 0; update < 10; update++)
            {
                play.Run(1);
                hid |= !hopper.Visible;
            }

            Expect.True(hid, "it blinks");
            Expect.Equal(-side, Math.Sign((hopper.Position.X - stood).ToNumber()));
            play.Run(80);
            Expect.True(hopper.Visible, "it is seen once it has blinked");
        }

        play.Until(_ => session.Sounds.TakeAccepted().Any(sound => sound.Channel == "example_hop"));
        session.Sounds.StopAll();
        Expect.Equal("example_hop example_spit", string.Join(" ", session.Sounds.TakeSilenced().Order(StringComparer.Ordinal)));
        Expect.Equal(0, session.Sounds.TakeSilenced().Count);
    }

    /// <summary>
    /// The mod the overview of making mods makes step by step (the wiki's How mods are made, its files kept in
    /// <c>Tests/TestFixtures/overview-mod</c>) is the enemy it says (#5074): it walks at Samus, hops, and hurts her only as it hops.
    /// </summary>
    [Check]
    public void TheModTheOverviewMakesIsWhatItSays()
    {
        string mod = Engine.Tests.RepositoryFolder.Of("Tests", "TestFixtures", "overview-mod");
        string[] files = ["mod.json", "enemies/hopper.json", "rooms/crateria/landing_site.room", "code/hopper.luau"];
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/landing_site.room", "AtGunship", [], static _ => { }), mods => mods.Install(folder =>
        {
            foreach (string path in files)
                File.WriteAllText(InstalledMods.PlaceIn(folder, path), File.ReadAllText(Path.Combine(mod, path)));
        }));
        play.Until(static session => session.RoomInPlay is not null);
        Room room = play.Session.RoomInPlay!;
        Player player = play.Session.Player;
        var hopper = (ScriptedEnemy)room.Enemies.Single(enemy => enemy.Name == "Hopper");
        int energy = player.Inventory.Amount(Data.Amounts.Energy);
        // She walks to it from beside her ship, as the view goes with her and it wakes as it is seen.
        player.Position = PixelPosition.FromWhole(1030, 1180);
        for (int update = 0; update < 600 && hopper.Updates == 0; update++)
            play.Session.Step(new GameInput([GameAction.Left], []));
        Pixels stood = hopper.Position.X;
        play.Until(_ => hopper.Position.X > stood + Pixels.FromWhole(8));
        play.Until(_ => hopper.Playing == "idle" && hopper.Updates > 2);
        player.Position = hopper.Position;
        play.Run(2);
        Expect.Equal(energy, player.Inventory.Amount(Data.Amounts.Energy));
        play.Until(_ => hopper.Playing == "bouncing");
        player.Position = hopper.Position;
        play.Until(_ => player.Inventory.Amount(Data.Amounts.Energy) < energy);
        Expect.Equal(energy - 10, player.Inventory.Amount(Data.Amounts.Energy));
    }

    /// <summary>A page of a mod's own has the rows its code gives, and does what its code says of the one chosen; BACK leads to the mods.</summary>
    [Check]
    public void APageOfAModsOwnIsCode()
    {
        using var play = new ModPlaying(static () => new ScriptedPage("pages/example_hints.json", "example"), new ProjectMod("example", "code"));
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.Confirm);
        // What the page says stands beside the row it is said of.
        string said = string.Join(" ", Everything(play.Session.Mode).OfType<ModernPage>().Single().Shown!.Rows.Select(static row => row.About).OfType<string>());
        Expect.True(said.StartsWith("THEY FALL", StringComparison.OrdinalIgnoreCase), said);
        play.Press(GameAction.Cancel);
        // The page goes away before the one it was come to from is back.
        play.Run(30);
        Expect.True(play.Session.Mode is ModsMode, $"{play.Session.Mode.GetType().Name} follows");
    }

    /// <summary>A way to play left while its job goes on stops the job's code, which would go on for good.</summary>
    [Check]
    public void AJobStillGoingIsStoppedAsItsScreenIsLeft()
    {
        const System.Reflection.BindingFlags inside = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        using var play = new ModPlaying(static () => new ScriptedMode("modes/endless.json", [], static () => new HandsOver(static () => new TitleMode())), mods => mods.Install(folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"m\", \"name\": \"M\" }");
            File.WriteAllText(InstalledMods.PlaceIn(folder, "modes/endless.json"), "{ \"name\": \"Endless\", \"description\": \"\", \"code\": \"code/endless.luau\" }");
            File.WriteAllText(InstalledMods.PlaceIn(folder, "code/endless.luau"), """
                local Page = {}
                function Page.forever(worker)
                    while true do end
                end
                function Page.enter(self)
                    self:add_row("GO")
                end
                function Page.on_chosen(self, row)
                    self.job = self:run_job(Page.forever)
                end
                return Page
                """);
        }));
        play.Run(1);
        GameMode left = play.Session.Mode;
        play.Press(GameAction.Confirm);
        ModeJob job = ((List<ModeJob>)typeof(ScriptedMode).GetField("_jobs", inside)!.GetValue(left)!).Single();
        var running = (System.Threading.Tasks.Task)typeof(ModeJob).GetField("_running", inside)!.GetValue(job)!;
        Expect.True(!running.IsCompleted, "the job goes on");
        play.Press(GameAction.Cancel);
        play.Run(30);
        Expect.True(play.Session.Mode != left, "the screen is left");
        Expect.True(((IAsyncResult)running).AsyncWaitHandle.WaitOne(10000), "the job is stopped");
    }

    /// <summary>
    /// A mod whose values for Samus cannot be read stops play on the screen of its failure as the room
    /// Samus plays in is set up, and the room is left behind with Samus taken out of it, never having entered (#5181).
    /// </summary>
    [Check]
    public void SamusWhoseModdedValuesCannotBeReadIsTakenOutOfTheRoomSheNeverEntered()
    {
        using var play = new ModPlaying(static () => new HandsOver(static () => new PlayingMode("rooms/crateria/landing_site.room", "AtGunship")), mods => mods.Install(folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"older\", \"name\": \"Older\" }");
            File.WriteAllText(InstalledMods.PlaceIn(folder, "samus/samus.json"), "{ \"rules\": [] }");
        }));
        play.FailureOf(() => play.Run(1));
        Player samus = play.Session.Player;
        Expect.True(samus.GetParent() is not Room, $"Samus is in {samus.GetParent()?.Name}");
        play.Run(2);
    }

    private const System.Reflection.BindingFlags Inside = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

    /// <summary>Whether <paramref name="node"/> is shown still: a page drawn again leaves the one before until the frame ends, and what is shown is what nothing above is freed of.</summary>
    private static bool Live(Godot.Node node)
    {
        for (Godot.Node? at = node; at is not null; at = at.GetParent())
        {
            if (at.IsQueuedForDeletion())
                return false;
        }

        return true;
    }

    /// <summary>A tap at <paramref name="at"/> on the screen.</summary>
    private static Pointer TapAt(Godot.Vector2 at) =>
        new(new Godot.Vector2I(Godot.Mathf.FloorToInt(at.X), Godot.Mathf.FloorToInt(at.Y)), Moved: true, Pressed: true, Back: false, Wheel: 0, Tapped: true);

    /// <summary>The corner's buttons on the page <paramref name="play"/> shows.</summary>
    private static CornerButtons CornerOf(ModPlaying play) => Everything(play.Session.Mode).OfType<CornerButtons>().Single(Live);

    /// <summary>The words of the corner's buttons on the page <paramref name="play"/> shows, the first rightmost.</summary>
    private static string[] CornerWords(ModPlaying play) =>
        [.. ((List<(Godot.Rect2 Area, string[] Marks, string Words, Godot.Color? Colour)>)typeof(ModernCorner).GetField("_buttons", Inside)!
            .GetValue(Everything(CornerOf(play)).OfType<ModernCorner>().Single(Live))!).Select(button => button.Words)];

    /// <summary>The picture <paramref name="play"/> shows over the whole screen.</summary>
    private static Godot.TextureRect PreviewOf(ModPlaying play) => Everything(play.Session.Mode).OfType<Godot.TextureRect>().Single(shown => shown.Name == "Preview" && Live(shown));

    /// <summary>A preview larger than the screen is shown on it at its own size, by its middle and never scaled down, over the corner's buttons, and one the player has taken away stops play on the screen that names it.</summary>
    [Check]
    public void APreviewIsShownWhateverItsSizeAndOneThatIsGoneIsNamed()
    {
        string picture = "";
        using var play = new ModPlaying(static () => new ModernModsMode("m"), mods => picture = Path.Combine(mods.Install(folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"m\", \"name\": \"M\", \"previews\": [\"a.png\"] }");
            File.WriteAllBytes(InstalledMods.PlaceIn(folder, "a.png"), Godot.Image.CreateEmpty(300, 240, false, Godot.Image.Format.Rgba8).SavePngToBuffer());
        }).Folder, "a.png"));
        play.Run(60);
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.Confirm);
        Godot.TextureRect shown = PreviewOf(play);
        Expect.Equal(new Godot.Vector2(300, 240), shown.Texture.GetSize());
        Expect.Equal(Godot.TextureRect.StretchModeEnum.KeepCentered, shown.StretchMode);
        Expect.True(shown.ClipContents, "what of it lies outside its place is not drawn");
        Godot.Rect2 display = Engine.Ui.ScreenLayer.WholeDisplayAround(shown);
        Expect.True(shown.Size > Godot.Vector2.Zero && display.Encloses(shown.GetRect()), $"{shown.GetRect()} lies on the display, {display}");
        var corner = (List<(string Control, Godot.Rect2 Area)>)typeof(CornerButtons).GetField("_areas", Inside)!.GetValue(CornerOf(play))!;
        Expect.True(corner.Count > 0 && corner.All(button => !button.Area.Intersects(shown.GetRect())), "the picture leaves the corner's buttons clear");
        play.Press(GameAction.Cancel);
        File.Delete(picture);
        play.FailureOf(() => play.Press(GameAction.Confirm));
        Expect.True(FailureTold(play).Contains("a.png", StringComparison.Ordinal), "it names the file");
    }

    /// <summary>
    /// L and R turn a mod's pictures on its page, the corner saying which of how many it is; its pictures
    /// over the whole screen begin from the one turned to, and the page shows the one shown there last.
    /// </summary>
    [Check]
    public void LAndRTurnAModsPicturesOnItsPageAndOverTheScreen()
    {
        using var play = new ModPlaying(static () => new ModernModsMode("m"), mods => mods.Install(folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"m\", \"name\": \"M\", \"previews\": [\"a.png\", \"b.png\"] }");
            File.WriteAllBytes(InstalledMods.PlaceIn(folder, "a.png"), Godot.Image.CreateEmpty(300, 240, false, Godot.Image.Format.Rgba8).SavePngToBuffer());
            File.WriteAllBytes(InstalledMods.PlaceIn(folder, "b.png"), Godot.Image.CreateEmpty(200, 300, false, Godot.Image.Format.Rgba8).SavePngToBuffer());
        }));
        string Count() => CornerWords(play).Single(words => words.Contains(" of ", StringComparison.Ordinal));
        play.Run(60);
        Expect.Equal("1 of 2", Count());
        play.Press(Game.Data.Actions.MenuPageRight);
        Expect.Equal("2 of 2", Count());
        play.Press(Game.Data.Actions.MenuPageRight);
        Expect.Equal("1 of 2", Count());
        play.Press(Game.Data.Actions.MenuPageLeft);
        Expect.Equal("2 of 2", Count());
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.Confirm);
        Godot.Vector2 Shown() => PreviewOf(play).Texture.GetSize();
        Expect.Equal(new Godot.Vector2(200, 300), Shown());
        Expect.Equal("2 of 2", Count());
        play.Press(Game.Data.Actions.MenuPageLeft);
        Expect.Equal(new Godot.Vector2(300, 240), Shown());
        Expect.Equal("1 of 2", Count());
        play.Press(GameAction.Cancel);
        Expect.Equal("1 of 2", Count());
    }

    /// <summary>Among the mods, back goes a step at a time as in the settings: from a mod's page to its row, to the tabs, and from them to the title.</summary>
    [Check]
    public void BackFromAListedModGoesToTheTabsAndFromThemToTheTitle()
    {
        using var play = new ModPlaying(static () => new ModernModsMode(), new ProjectMod("example"));
        ModernSheet Shown() => Everything(play.Session.Mode).OfType<ModernPage>().Single().Shown ?? throw new CheckFailedException("The mods show no page.");
        play.Run(60);
        Expect.True(Shown().OnTabs, "the menu opens on its tabs");
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.Confirm);
        play.Run(30);
        Expect.Equal(0, Shown().Tabs.Count, "the mod's own page has no tabs");
        play.Press(GameAction.Cancel);
        play.Run(30);
        Expect.True(Shown() is { OnTabs: false, Tabs.Count: > 0 }, "back from it is its row in the list");
        play.Press(GameAction.Cancel);
        play.Run(60);
        Expect.True(play.Session.Mode is ModsMode && Shown().OnTabs, "back from the row is the tabs");
        play.Press(GameAction.Cancel);
        play.Until(static session => session.Mode is TitleMode);
    }

    /// <summary>
    /// While a repository is typed on ADD, a tap on the row keeps the typing, as it brings back a touch screen's keyboard;
    /// a controller's cancel or a tap off the row puts it away and gives the page back; a key's cancel is a letter typed.
    /// </summary>
    [Check]
    public void TypingIsPutAwayByAControllersCancelOrATapOffItsRow()
    {
        using var play = new ModPlaying(static () => new ModernModsMode(), static _ => { });
        Godot.LineEdit? Typing() => Everything(play.Session.Mode).OfType<Godot.LineEdit>().SingleOrDefault(entry => !entry.IsQueuedForDeletion());
        void Ask()
        {
            play.Press(GameAction.MenuDown);
            play.Press(GameAction.Confirm);
            play.Run(30);
            Expect.True(Typing() is not null, "ADD asks for a repository");
        }

        void Tap(Godot.Vector2 at)
        {
            play.Session.Step(new GameInput([], [], pointer: TapAt(at)));
            play.Run(1);
        }

        // REPOSITORIES is the last of the tabs, and down goes from them to its first row, over ADD.
        play.Run(60);
        play.Press(GameAction.MenuRight);
        play.Press(GameAction.MenuRight);
        play.Press(GameAction.MenuDown);
        Ask();
        Godot.LineEdit entry = Typing()!;
        Tap(entry.GetGlobalTransformWithCanvas() * (entry.Size / 2));
        Expect.True(Typing() is not null, "a tap on the row keeps the typing");
        ModernPage page = Everything(play.Session.Mode).OfType<ModernPage>().Single(Live);
        Expect.Equal(1, page.RowAt(TapAt(entry.GetGlobalTransformWithCanvas() * (entry.Size / 2))) ?? -1);
        play.Session.Step(new GameInput([GameAction.Cancel], [GameAction.Cancel], ["key:C"]));
        play.Run(1);
        Expect.True(Typing() is not null, "a key's cancel is a letter typed");
        play.Session.Step(new GameInput([GameAction.Cancel], [GameAction.Cancel], ["face:0"]));
        play.Run(1);
        Expect.True(Typing() is null, "a controller's cancel puts it away");
        Expect.True(play.Session.Mode is ModsMode, $"{play.Session.Mode.GetType().Name} follows");
        play.Press(GameAction.MenuUp);
        Ask();
        Tap(new Godot.Vector2(2, 2));
        Expect.True(Typing() is null, "a tap off the row puts it away");
        play.Press(GameAction.MenuUp);
        Ask();
        play.Session.Step(new GameInput([], [], pointer: new Pointer(new Godot.Vector2I(2, 2), Moved: false, Pressed: false, Back: true, Wheel: 0)));
        play.Run(1);
        Expect.True(Typing() is null, "and so does the pointer's back");
    }

    /// <summary>
    /// Words entered with Enter, or put away with Escape, are taken in the next update given to the typing, which takes the
    /// whole of it: the key is not also a press of the menu's in that update, as Enter is the menus' start.
    /// </summary>
    [Check]
    public void TheKeyThatEndsTypingIsNotAlsoTheMenus()
    {
        var entry = new Godot.LineEdit();
        try
        {
            var ended = new List<string>();
            var typing = new Typing(entry, words => ended.Add($"entered {words}"), () => ended.Add("cancelled"));
            entry.EmitSignal(Godot.LineEdit.SignalName.TextSubmitted, "FOG");
            Expect.Equal(0, ended.Count, "nothing is done as Enter is heard");
            typing.Step(new GameInput([GameAction.Pause], [GameAction.Pause], ["key:Enter"]));
            Expect.Equal("entered FOG", string.Join(", ", ended), "the update the menu gives the typing takes the words");
            typing.Step(new GameInput([GameAction.Cancel], [GameAction.Cancel], ["face:1"]));
            Expect.Equal("entered FOG, cancelled", string.Join(", ", ended), "after, the update is the typing's as before");
        }
        finally
        {
            entry.Free();
        }
    }

    /// <summary>
    /// The options' Filter search is put away as the MODS page's typing is: a tap on its box keeps it, a key's cancel is a
    /// letter, and a controller's cancel, a tap off the box or the pointer's back puts it away.
    /// </summary>
    [Check]
    public void TheFilterSearchIsPutAwayByAControllersCancelOrATapOffIt()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        Godot.LineEdit? Typing() => Everything(play.Session.Mode).OfType<Godot.LineEdit>().SingleOrDefault(Live);
        void Ask()
        {
            typeof(OptionsMenuMode).GetMethod("AskSearch", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(play.Session.Mode, ["", (Action<string>)(static _ => { })]);
            play.Run(1);
            Expect.True(Typing() is not null, "the search is asked for");
        }

        void Step(GameInput input)
        {
            play.Session.Step(input);
            play.Run(1);
        }

        play.Run(120);
        Ask();
        Godot.LineEdit entry = Typing()!;
        Step(new GameInput([], [], pointer: TapAt(entry.GetGlobalTransformWithCanvas() * (entry.Size / 2))));
        Expect.True(Typing() is not null, "a tap on the box keeps the typing");
        Expect.True(Everything(play.Session.Mode).OfType<ModernPage>().Single(Live).RowAt(TapAt(entry.GetGlobalTransformWithCanvas() * (entry.Size / 2))) is not null, "the box lies on its row");
        Step(new GameInput([GameAction.Cancel], [GameAction.Cancel], ["key:C"]));
        Expect.True(Typing() is not null, "a key's cancel is a letter typed");
        Step(new GameInput([GameAction.Cancel], [GameAction.Cancel], ["face:0"]));
        Expect.True(Typing() is null, "a controller's cancel puts it away");
        Expect.True(play.Session.Mode is OptionsMenuMode, $"{play.Session.Mode.GetType().Name} follows");
        Ask();
        Step(new GameInput([], [], pointer: TapAt(new Godot.Vector2(2, 2))));
        Expect.True(Typing() is null, "a tap off the box puts it away");
        Ask();
        Step(new GameInput([], [], pointer: new Pointer(new Godot.Vector2I(2, 2), Moved: false, Pressed: false, Back: true, Wheel: 0)));
        Expect.True(Typing() is null, "and so does the pointer's back");
    }

    /// <summary>Two mods that need each other, both off, are switched on together from either's page, and nothing is set aside.</summary>
    [Check]
    public void TwoModsThatNeedEachOtherAreSwitchedOnTogether()
    {
        InstalledMods? kept = null;
        using var play = new ModPlaying(static () => new ModernModsMode("a"), mods =>
        {
            foreach ((string id, string other) in new[] { ("a", "b"), ("b", "a") })
            {
                mods.Install(folder => File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile),
                    $"{{ \"id\": \"{id}\", \"name\": \"{id}\", \"requires\": [\"{other}\"] }}"));
                mods.Switch(id, on: false);
            }

            kept = mods;
        });
        play.Run(60);
        play.Press(GameAction.Confirm);
        InstalledMods mods = kept ?? throw new InvalidOperationException("No mods were installed.");
        Expect.True(mods.Find("a").On && mods.Find("b").On, $"a is {mods.Find("a").On}, b {mods.Find("b").On}");
        play.Run(2);
        Expect.Equal("", string.Join("\n", mods.AllSetAside), "nothing is set aside");
    }

    /// <summary>A controller's confirm, on whatever button its labels put it, opens the row chosen on MODS, and is not taken as the corner's BACK where that button is the cartridge's B.</summary>
    [Check]
    public void AControllersConfirmIsNotTakenAsTheCornersBack()
    {
        using var play = new ModPlaying(static () => new ModernModsMode(), static _ => { });
        play.Run(60);
        play.Session.Step(new GameInput([GameAction.Confirm], [GameAction.Confirm], ["face:0", Engine.Input.InputMapping.PrintedConfirm]));
        play.Run(60);
        Expect.True(play.Session.Mode is ModsMode, $"{play.Session.Mode.GetType().Name} follows");
        // With no mod installed, what the page of those installed offers is to browse.
        Expect.Equal("Browse", $"{typeof(ModsMode).GetField("_page", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(play.Session.Mode)}", "the page open");
    }

    /// <summary>
    /// Going back while a download is under way stops it and goes back, the corner showing BACK while it can; while files are
    /// written, which cannot be stopped, the corner shows no BACK and going back waits.
    /// </summary>
    [Check]
    public void GoingBackStopsADownloadAndWaitsForFilesWritten()
    {
        using var play = new ModPlaying(static () => new ModernModsMode("m"), mods => mods.Install(folder =>
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"m\", \"name\": \"M\" }")));
        string Page() => $"{typeof(ModsMode).GetField("_page", Inside)!.GetValue(play.Session.Mode)}";
        bool ShowsBack() => CornerWords(play).Contains("Back");
        play.Run(60);
        Expect.Equal("InstalledMod", Page());

        System.Threading.CancellationToken stopped = default;
        Func<System.Threading.CancellationToken, System.Threading.Tasks.Task<Action>> download = stop =>
        {
            stopped = stop;
            return System.Threading.Tasks.Task.Delay(System.Threading.Timeout.Infinite, stop).ContinueWith<Action>(static _ => static () => { }, System.Threading.CancellationToken.None);
        };
        typeof(ModsMode).GetMethod("BeginStoppable", Inside)!.Invoke(play.Session.Mode, [download]);
        Expect.True(ShowsBack(), "BACK is shown while the download goes on");
        play.Press(GameAction.Cancel);
        Expect.True(stopped.IsCancellationRequested, "going back stops the download");
        Expect.Equal("Installed", Page());

        var writing = new System.Threading.Tasks.TaskCompletionSource<Action>();
        typeof(ModsMode).GetMethod("Begin", Inside)!.Invoke(play.Session.Mode, [writing.Task, null]);
        Expect.False(ShowsBack(), "no BACK is shown while files are written");
        play.Press(GameAction.Cancel);
        play.Run(60);
        Expect.True(play.Session.Mode is ModsMode, $"{play.Session.Mode.GetType().Name} follows while files are written");
        Expect.Equal("Installed", Page());
        writing.SetResult(static () => { });
        play.Run(1);
        Expect.True(ShowsBack(), "BACK is shown once they are");
    }

    /// <summary>A notice too long for the corner beside its buttons is cut short to fit, not left unshown.</summary>
    [Check]
    public void ANoticeTooLongForTheCornerIsCutShort()
    {
        using var play = new ModPlaying(static () => new ModernModsMode(), static _ => { });
        play.Run(60);
        CornerButtons corner = CornerOf(play);
        CornerButtons.Button[] buttons = [new(GameAction.Cancel.Name, "menu_back")];
        string Noticed(string words)
        {
            corner.Show(buttons, new CornerButtons.Notice(words, Godot.Colors.White));
            return (((string Words, Godot.Color Colour, Godot.Vector2 At)?)typeof(ModernCorner).GetField("_notice", Inside)!
                .GetValue(Everything(corner).OfType<ModernCorner>().Single(Live)))!.Value.Words;
        }

        string cut = Noticed(new string('W', 400));
        Expect.True(cut.Length is > 3 and < 100 && cut.EndsWith('…'), $"the notice is cut short to {cut.Length} letters");
        Expect.Equal("Done", Noticed("Done"));
    }

    /// <summary>The corner is not laid again while nothing changes, and is as a controller comes or goes, as that may change its marks.</summary>
    [Check]
    public void TheCornerIsLaidAgainAsAControllerComesOrGoes()
    {
        using var play = new ModPlaying(static () => new ModernModsMode(), static _ => { });
        play.Run(60);
        CornerButtons corner = Everything(play.Session.Mode).OfType<CornerButtons>().Single(node => !node.IsQueuedForDeletion());
        CornerButtons.Button[] buttons = [new(GameAction.Cancel.Name, "menu_back")];
        corner.Show(buttons);
        Godot.Node laid = corner.GetChild(0);
        corner.Show(buttons);
        Expect.True(corner.GetChild(0) == laid, "shown again unchanged, it is not laid again");
        Godot.Input.Singleton.EmitSignal(Godot.Input.SignalName.JoyConnectionChanged, 0, false);
        corner.Show(buttons);
        Expect.True(corner.GetChild(0) != laid, "a controller that came or went has it laid again");
    }

    /// <summary>A mod switched off whose manifest cannot be read can still be switched on from its page, to be told of as it is laid.</summary>
    [Check]
    public void AModThatCannotBeReadCanBeSwitchedOn()
    {
        InstalledMods? kept = null;
        using var play = new ModPlaying(static () => new ModernModsMode("bare"), mods =>
        {
            mods.Install(folder => File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile),
                "{ \"id\": \"bare\", \"name\": \"bare\" }"));
            mods.Switch("bare", on: false);
            File.WriteAllText(Path.Combine(mods.Find("bare").Folder, InstalledMods.ManifestFile), "{");
            mods.ReadAgain();
            kept = mods;
        });
        InstalledMods mods = kept ?? throw new InvalidOperationException("No mods were installed.");
        Expect.True(mods.Find("bare").Unread is not null, "its manifest cannot be read");
        play.Run(60);
        // Laid, it stops play with what is wrong with it, as any mod that cannot be laid does.
        Expect.Equal("bare", play.FailureOf(() => play.Press(GameAction.Confirm)).Mod);
        Expect.True(mods.Find("bare").On, "it is switched on");
    }

    /// <summary>Over the whole screen, a tap on the corner's L shows a mod's picture before, and a tap anywhere else the next.</summary>
    [Check]
    public void ATapOnTheCornersLShowsThePictureBefore()
    {
        using var play = new ModPlaying(static () => new ModernModsMode("m"), mods => mods.Install(folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"m\", \"name\": \"M\", \"previews\": [\"a.png\", \"b.png\", \"c.png\"] }");
            File.WriteAllBytes(InstalledMods.PlaceIn(folder, "a.png"), Godot.Image.CreateEmpty(300, 240, false, Godot.Image.Format.Rgba8).SavePngToBuffer());
            File.WriteAllBytes(InstalledMods.PlaceIn(folder, "b.png"), Godot.Image.CreateEmpty(200, 300, false, Godot.Image.Format.Rgba8).SavePngToBuffer());
            File.WriteAllBytes(InstalledMods.PlaceIn(folder, "c.png"), Godot.Image.CreateEmpty(100, 100, false, Godot.Image.Format.Rgba8).SavePngToBuffer());
        }));
        void Tap(Godot.Vector2 at)
        {
            play.Session.Step(new GameInput([], [], pointer: TapAt(at)));
            play.Run(1);
        }

        Godot.Vector2 Shown() => PreviewOf(play).Texture.GetSize();
        play.Run(60);
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.Confirm);
        Expect.Equal(new Godot.Vector2(300, 240), Shown());
        CornerButtons corner = CornerOf(play);
        Godot.Rect2 left = ((List<(string Control, Godot.Rect2 Area)>)typeof(CornerButtons).GetField("_marks", Inside)!.GetValue(corner)!).Single(mark => mark.Control == Game.Data.Controls.L).Area;
        Tap(corner.GetGlobalTransformWithCanvas() * left.GetCenter());
        Expect.Equal(new Godot.Vector2(100, 100), Shown());
        Tap(new Godot.Vector2(20, 20));
        Expect.Equal(new Godot.Vector2(300, 240), Shown());
    }

    /// <summary>An error in code stops play on the screen of a mod's failure, which names the mod, the file and the line; and so does code the player stops as it goes on without end.</summary>
    [Check]
    public void AFailureOfCodeStopsPlayAndNamesItsLine()
    {
        foreach ((string code, int line, string says) in new[]
        {
            ("local M = {}\nfunction M.step(self)\n  self:begin_gam()\nend\nreturn M", 3, "begin_gam"),
            ("local M = {}\nfunction M.step(self)\n  self:write(1, 2, 3, 4)\nend\nreturn M", 3, "Text is wanted"),
            ("local M = {}\nfunction M.step(self)\n  self.grant(3)\nend\nreturn M", 3, "Thing is wanted"),
        })
        {
            using var play = new ModPlaying(static () => new ScriptedMode("modes/wrong.json", [], static () => new TitleMode()), mods => mods.Install(folder =>
            {
                File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"wrong\", \"name\": \"Wrong\" }");
                File.WriteAllText(InstalledMods.PlaceIn(folder, "modes/wrong.json"), "{ \"name\": \"Wrong\", \"code\": \"code/wrong.luau\" }");
                File.WriteAllText(InstalledMods.PlaceIn(folder, "code/wrong.luau"), code);
            }));
            play.FailureOf(() => play.Run(1));
            string told = FailureTold(play);
            Expect.True(told.Contains($"code/wrong.luau, line {line}", StringComparison.Ordinal), told);
            Expect.True(told.Contains(says, StringComparison.Ordinal), told);
        }

        using var hung = new LuauMod("hung", static (code, milliseconds) =>
        {
            if (milliseconds is not null)
                code.Stop();
        }, static file => throw new FileNotFoundException($"No file {file} is given."));
        int module = hung.Load("code/hung.luau", "local M = {}\nfunction M.go()\n  while true do end\nend\nfunction M.fine() return 1 end\nreturn M");
        ModCodeException? stopped = null;
        try
        {
            hung.Call(hung.Find(module, "go")!.Value, [], []);
        }
        catch (ModCodeException exception)
        {
            stopped = exception;
        }

        Expect.Equal("code/hung.luau:3: stopped by the player", stopped?.Problem ?? "nothing");
        Expect.Equal(1, hung.Call(hung.Find(module, "fine")!.Value, [], new ModValue[1]), "what is called next runs");
    }

    /// <summary>A mode that hands control on at its first update, as a menu hands it to the next.</summary>
    /// <param name="next">Makes the mode handed on to, on that update and not before.</param>
    private sealed partial class HandsOver(Func<GameMode> next) : GameMode
    {
        /// <summary>One with nothing to hand on to, which throws at its first update: for Godot, which makes its classes with nothing given.</summary>
        public HandsOver() : this(() => throw new InvalidOperationException("No next mode.")) { }

        /// <summary>Makes the next mode and hands control to it.</summary>
        /// <param name="input">Not looked at.</param>
        public override GameMode Step(GameInput input) => next();
    }

    /// <summary>Every node under one, at any depth, each before what is under it.</summary>
    /// <param name="node">The node looked under, which is not itself among them.</param>
    /// <summary>What the page of a mod's failure, in the menus' modern look, says of the mod and of what is wrong with it.</summary>
    private static string FailureTold(ModPlaying play) => Everything(play.Session.Mode).OfType<ModernPage>().Single().Shown!.Words ?? "";

    private static IEnumerable<Godot.Node> Everything(Godot.Node node) => node.GetChildren().SelectMany(child => Everything(child).Prepend(child));

    /// <summary>
    /// A mod whose rooms cannot be read, or do not fit the world, is told of as the world is read at the game's start, by its
    /// file and the line, and the game goes on to its title from there: a value of the wrong form, a door that leads to a
    /// room or a door there is none of, a door taken away that another leads to, a thing defined by no file, and an item
    /// remembered as another is.
    /// </summary>
    [Check]
    public void ARoomOfAModsThatDoesNotFitIsToldOfAsTheGameStarts()
    {
        const string landing = "rooms/crateria/landing_site.room", tube = "rooms/crateria/crateria_tube.room";
        foreach ((string file, string room, string says) in new[]
        {
            (landing, "{ \"map_cell\": \"here\" }", "is not a list"),
            (landing, "{ \"things\": { \"DoorToCrateriaTube\": { \"leads_to_room\": \"rooms/crateria/no_such.room\" } } }", "rooms/crateria/no_such.room, which does not exist"),
            (landing, "{ \"things\": { \"DoorToCrateriaTube\": { \"leads_to_exit\": \"NoSuch\" } } }", "which has no such exit"),
            (landing, "{ \"things\": { \"DoorToCrateriaTube\": { \"leads_to_exit\": \"\" } } }", "but names no exit there"),
            (tube, "{ \"things\": { \"DoorToLandingSite\": null } }", "which has no such exit"),
            (landing, "{ \"things\": { \"New\": { \"definition\": \"enemies/no_such.json\", \"at\": [0, 0] } } }", "enemies/no_such.json\", a file that does not exist"),
            (landing, "{ \"things\": { \"New\": { \"definition\": \"items/bombs.json\", \"at\": [0, 0], \"remembered_as\": \"alpha_power_bomb_chozo_power_bomb_tank\" } } }", "as another item is"),
        })
        {
            using var play = new ModPlaying(static () => new TitleMode(TitleMode.Beginning.AtRest), mods => mods.Install(folder =>
            {
                File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"wrong\", \"name\": \"Wrong\" }");
                File.WriteAllText(InstalledMods.PlaceIn(folder, file), room);
            }));
            GameSession session = play.Session;
            ModFailure? failure = null;
            try
            {
                _ = session.WorldIndex;
            }
            catch (ContentException wrong)
            {
                failure = ModFailure.Of(wrong, session.Mods, session.Content);
            }

            Expect.Equal($"wrong {file} 1", $"{failure?.Mod} {failure?.File} {failure?.Line}");
            Expect.True(failure!.Problem!.Contains(says, StringComparison.Ordinal), failure.Problem);
            play.FailureOf(session.ReadWorld);
            play.Press(GameAction.Confirm);
            Expect.True(session.Mode is TitleMode, $"{says}: {session.Mode.GetType().Name} is in control");
        }
    }

    /// <summary>Progress a download tells after its page has closed is let go, not shown on the bar freed with the page.</summary>
    [Check]
    public void ProgressToldAfterThePageClosesIsLetGo()
    {
        var bar = new Godot.ProgressBar { MaxValue = 1, Step = 0 };
        ModsMode.Measure(bar, 0.25);
        Expect.Equal(0.25, bar.Value, "the bar shows the progress told while it is there");
        bar.Free();
        ModsMode.Measure(bar, 0.5);
    }
}
