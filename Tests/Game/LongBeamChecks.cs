using System.Globalization;
using Engine.Actors;
using Engine.Collision;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Menus;

namespace Game.Tests;

/// <summary>
/// The Long Beam and the way to it, which are the game's own: taken from the statue's hand, how far her shots go without it
/// and with it, its row of the menu, what the ending tells of it, and that none of it is there with TAS SYNC.
/// </summary>
public sealed class LongBeamChecks
{
    private const string Shafts = "rooms/crateria/unknown_beam.room", Wide = "rooms/crateria/landing_site.room";

    private static Playing Begin()
    {
        var play = new Playing(static () => new PlayingMode(Shafts, new RoomEntry("", PixelVelocity.Zero, Facing.Right) { At = PixelPosition.FromWhole(215, 107) }));
        play.Steps(30);
        play.Session.Shown.Resize(new Godot.Vector2I(480, 270));
        return play;
    }

    [Check]
    public void TheStatueGivesIt()
    {
        using Playing play = Begin();
        Expect.False(play.Samus.Inventory.Owns(Equipment.LongBeam), "she has it before");
        // A hop, and a shot as the arm is level with the orb.
        for (int hop = 0; hop < 6; hop++)
        {
            for (int update = 0; update < 50; update++)
                play.Step(update < 5 ? [GameAction.Jump] : update == 5 + hop * 2 ? [GameAction.Attack] : []);
        }

        play.Steps(60);
        Expect.False(play.Samus.Inventory.Owns(Equipment.LongBeam), "she has it before she touches it");
        for (int update = 0; update < 120 && !play.Samus.Inventory.Owns(Equipment.LongBeam); update++)
            play.Step(update < 6 ? [GameAction.Jump, GameAction.Right] : [GameAction.Right]);
        Expect.True(play.Samus.Inventory.IsOn(Equipment.LongBeam), "it is taken, and on");
        Expect.True(play.Session.Progress.Has("unknown_beam_chozo_long_beam"), "it is remembered");
        play.Until(static session => session.Mode is not PlayingMode, 60);
        play.Steps(400);
        play.Step(GameAction.Jump);
        play.Until(static session => session.Mode is PlayingMode, 120);
        play.Steps(30);
        play.Put(Shafts, 215, 107);
        Expect.False(play.Room.GetChildren().Any(static child => child.Name.ToString() is "LongBeam" or "ItemShell"), "it is there again");
    }

    [Check]
    public void HerShotsGoAsFarAsTheCartridgesWithoutItAndPastTheDisplayWithIt()
    {
        using Playing play = Begin();
        string[] beams = [Equipment.WaveBeam, Equipment.IceBeam, Equipment.PlasmaBeam, Equipment.Spazer];
        var wrong = new List<string>();
        foreach (string? beam in (string?[])[null, .. beams])
        {
            if (beam is not null)
                play.Samus.Inventory.Grant(beam);
            foreach (string held in new[] { "none", "on", "off" })
            {
                if (held != "none" && !play.Samus.Inventory.Owns(Equipment.LongBeam))
                    continue;
                Measure(play, beam, held, wrong);
            }

            if (beam is null)
            {
                play.Samus.Inventory.Grant(Equipment.LongBeam);
                Measure(play, beam, "on", wrong);
                Measure(play, beam, "off", wrong);
            }
            else
            {
                play.Samus.Inventory.Switch(beam, false);
            }
        }

        Expect.Equal("", string.Join("; ", wrong), "shots that went another way");
    }

    [Check]
    public void ItsRowIsTheFirstOfTheMenuAndSwitchesIt()
    {
        using Playing play = Begin();
        play.Samus.Inventory.Grant(Equipment.ChargeBeam);
        play.Samus.Inventory.Grant(Equipment.PlasmaBeam);
        play.Samus.Inventory.Grant(Equipment.LongBeam);
        play.Step(GameAction.Pause);
        play.Until(static session => session.Mode is PauseScreen, 120);
        play.Steps(120);
        for (int update = 0; update < 16; update++)
            play.Step(Actions.MenuPageRight);
        play.Steps(120);
        // From the first of the column down and back up, switching what the selector is on each time.
        var switched = new List<string>();
        foreach (GameAction? move in new GameAction?[] { null, GameAction.MenuDown, GameAction.MenuDown, GameAction.MenuDown, GameAction.MenuUp, GameAction.MenuUp, GameAction.MenuUp })
        {
            if (move is { } way)
                play.Step(way);
            play.Steps(10);
            string[] all = [Equipment.LongBeam, Equipment.ChargeBeam, Equipment.PlasmaBeam];
            var before = all.Where(play.Samus.Inventory.IsOn).ToHashSet();
            play.Step(GameAction.Confirm);
            play.Steps(10);
            switched.Add(string.Join("+", all.Where(name => play.Samus.Inventory.IsOn(name) != before.Contains(name))));
        }

        Expect.Equal("long_beam charge_beam plasma_beam plasma_beam charge_beam long_beam long_beam", string.Join(' ', switched), "what each place switches");
    }

    [Check]
    public void MissilesFlashAndBurstAtTheCartridgesRangeWithoutItAndGoPastTheDisplayWithIt()
    {
        using Playing play = Begin();
        Inventory held = play.Samus.Inventory;
        var wrong = new List<string>();
        foreach (string amount in new[] { Amounts.Missiles, Amounts.SuperMissiles })
        {
            held.SetCapacity(amount, 50);
            held.Fill(amount);
        }

        foreach (bool on in new[] { false, true })
        {
            if (on)
                held.Grant(Equipment.LongBeam);
            foreach (string name in new[] { Arsenal.Missile, Arsenal.SuperMissile })
            {
                foreach (GameAction? aim in new GameAction?[] { null, GameAction.Up })
                {
                    play.Put(Wide, 1180, 300);
                    // Fired from the ground, where the camera stands still.
                    play.Until(session => session.Player.IsOnGround, 600);
                    play.Steps(60);
                    if (aim is { } up)
                    {
                        for (int update = 0; update < 8; update++)
                            play.Step(up);
                    }

                    play.Samus.Weapons.Fire(play.Samus, play.Samus.Weapons.Named(name), charged: false);
                    Projectile shot = play.Samus.Weapons.LiveOf(name).Last();
                    bool burst = false;
                    shot.LeftOnEnding += _ => burst = true;
                    string flashes = "";
                    int past = 0, limit = 0, step = 0;
                    for (int update = 0; update < 200 && !shot.HasEnded; update++)
                    {
                        int Past(Engine.Shared.PixelRect view) => aim is null ? shot.Position.X.Whole - view.Right : view.Top - shot.Position.Y.Whole;
                        int before = aim is null ? shot.Position.X.Whole : -shot.Position.Y.Whole;
                        // The shot is judged by the view as it stood when its turn came.
                        (Engine.Shared.PixelRect camera, Engine.Shared.PixelRect shown) = (play.Session.Camera.View, play.Session.PlayView);
                        play.Step(aim is { } still ? [still] : []);
                        step = (aim is null ? shot.Position.X.Whole : -shot.Position.Y.Whole) - before;
                        past = Past(camera);
                        limit = past - Past(on ? shown : camera) + 64;
                        if (!shot.HasEnded)
                            flashes += shot.GetNode<Engine.Actors.Components.ActorVisual>("Visual").Modulate.R > 1 ? "*" : ".";
                    }

                    if (burst == on || past < limit - 1 || past - step > limit || flashes.Contains('*') == on)
                        wrong.Add($"{name} {aim?.Name} {on}");
                }
            }
        }

        Expect.Equal("", string.Join("; ", wrong), "missiles that went another way");
    }

    [Check]
    public void TheEndingTellsTheLongBeamOnlyPastEverythingElse()
    {
        using Playing play = Begin();
        int Told() => Cinematics.Ending.Of(play.Session).ItemsFound;
        Inventory held = play.Samus.Inventory;
        held.Grant(Equipment.LongBeam);
        Expect.Equal(0, Told(), "with the Long Beam alone");
        Assists.TesterAssists.GrantEquipment(play.Session);
        held.SetCapacity(Amounts.Energy, 1499);
        held.SetCapacity(Amounts.ReserveEnergy, 400);
        held.SetCapacity(Amounts.Missiles, 230);
        held.SetCapacity(Amounts.SuperMissiles, 50);
        held.SetCapacity(Amounts.PowerBombs, 45);
        Expect.Equal(99, Told(), "with the Long Beam and all but one of the hundred");
        held.SetCapacity(Amounts.PowerBombs, 50);
        Expect.Equal(101, Told(), "with everything and the Long Beam");
        held.Switch(Equipment.LongBeam, false);
        Expect.Equal(101, Told(), "with everything and the Long Beam switched off");
        using Playing without = Begin();
        Assists.TesterAssists.GrantEquipment(without.Session);
        without.Samus.Inventory.SetCapacity(Amounts.Energy, 1499);
        without.Samus.Inventory.SetCapacity(Amounts.ReserveEnergy, 400);
        without.Samus.Inventory.SetCapacity(Amounts.Missiles, 230);
        without.Samus.Inventory.SetCapacity(Amounts.SuperMissiles, 50);
        without.Samus.Inventory.SetCapacity(Amounts.PowerBombs, 50);
        Expect.Equal(100, Cinematics.Ending.Of(without.Session).ItemsFound, "with everything but the Long Beam");
    }

    [Check]
    public void AWorldLaidOutAnewHasNoneOfIt()
    {
        using Playing play = Begin();
        WorldIndex world = play.Session.WorldIndex;
        Expect.Equal(100, world.ItemTypes.Count, "the places items lie that a layout deals");
        Expect.False(world.Rooms.Any(static room => room.Contains("unknown_beam")), "a layout is told of the rooms");
        // Laid as authored by one that knows nothing of them, as a randomizer's is.
        play.Session.UseLayout(world.Laid(world.Exits.ToDictionary(static exit => exit.Ref, static exit => exit.LeadsTo), world.ItemTypes,
            world.Rooms.ToDictionary(static room => room, world.PlaceOf), new Dictionary<string, Godot.Vector2I>()));
        play.Put("rooms/crateria/climb.room", 304, 70);
        Expect.True(play.Room.Terrain.IsSolidIn(new Engine.Shared.PixelRect(276, 84, 8, 8), SlopeTreatment.Wall), "the Climb's wall is whole");
    }

    [Check]
    public void TheClimbIsTheCartridgesWithTasSync()
    {
        using Playing play = Begin();
        var brick = new Engine.Shared.PixelRect(276, 84, 8, 8);
        bool Solid() => play.Room.Terrain.IsSolidIn(brick, SlopeTreatment.Wall);
        play.Put("rooms/crateria/climb.room", 304, 70);
        Expect.False(Solid(), "a brick is missing from the Climb's left wall");
        play.Session.Configuration.Update<Game.Settings.PlaySettings>(static group => group with { TasSync = true });
        play.Put("rooms/crateria/climb.room", 304, 70);
        Expect.True(Solid(), "the wall is whole with TAS SYNC");
    }

    private static void Measure(Playing play, string? beam, string held, List<string> wrong)
    {
        if (held != "none")
            play.Samus.Inventory.Switch(Equipment.LongBeam, held == "on");
        else if (play.Samus.Inventory.Owns(Equipment.LongBeam))
            return;
        play.Put(Wide, 1180, 300);
        play.Step(GameAction.Attack);
        int past = int.MinValue, shown = 0, speed = 0, last = 0;
        for (int update = 0; update < 300; update++)
        {
            Projectile? shot = play.Samus.Weapons.LiveOf("beam").FirstOrDefault(static one => Godot.GodotObject.IsInstanceValid(one) && !one.HasEnded);
            if (shot is null && update > 3)
                break;
            if (shot is not null)
            {
                int right = play.Session.Camera.View.Right;
                (past, shown, speed, last) = (shot.Position.X.Whole - right, play.Session.PlayView.Right - right, shot.Position.X.Whole - last, shot.Position.X.Whole);
            }

            play.Step();
        }

        int limit = held == "on" ? shown + 64 : 64;
        if (past >= limit || past + speed + 1 < limit || shown < 32)
            wrong.Add($"{beam ?? "power"} {held}: {past} of {limit}");
    }

    private sealed class Playing : IDisposable
    {
        private readonly GameLoop _loop = new() { Name = "LongBeamLoop" };
        private readonly string _folder = Path.Combine(Path.GetTempPath(), "long-beam-" + Guid.NewGuid().ToString("N"));
        private readonly ModdedGame _game;
        private HashSet<GameAction> _held = [];

        public Playing(Func<GameMode> first)
        {
            _game = ModdedGame.Of(first);
            Options options = Options.Load(Path.Combine(_folder, "options.json"), _game.StandardBindings);
            options.AddMissingControls(_game.StandardControls);
            var mods = new InstalledMods(Path.Combine(_folder, InstalledMods.Folder), ProjectDefinition.Loaded.IsLookOrSound);
            _loop.Start(_game, new NothingPressed(), ContentLibrary.ForProject(), mods, new SaveFile(Path.Combine(_folder, "saves"), _game.SaveSlots), options);
            TestRunner.Stage.AddChild(_loop);
            _loop.SetPhysicsProcess(false);
        }

        public GameSession Session => _loop.Session;

        public Samus Samus => (Samus)Session.Player;

        public Room Room => ((PlayingMode)Session.Mode).Room;

        public int Updates { get; private set; }

        public void Step(params GameAction[] held)
        {
            var now = new HashSet<GameAction>(held);
            Session.Step(new GameInput(now, now.Where(action => !_held.Contains(action))));
            _held = now;
            Updates++;
            if (Session.Mode is ModFailureMode)
                throw new CheckFailedException("Play stopped at a failure of the mod.");
        }

        public void Steps(int count)
        {
            for (int update = 0; update < count; update++)
                Step();
        }

        public void Until(Func<GameSession, bool> holds, int within)
        {
            for (int update = 0; update < within; update++)
            {
                if (holds(Session))
                    return;
                Step();
            }

            throw new CheckFailedException($"It was not so in {within} updates; {Session.Mode.GetType().Name} is in control.");
        }

        public void Put(string room, int x, int y, Facing facing = Facing.Right)
        {
            Samus.ChangeState(new StandingState());
            ((PlayingMode)Session.Mode).ChangeRoom(room, new RoomEntry("", PixelVelocity.Zero, facing) { At = PixelPosition.FromWhole(x, y) });
            Samus.Inventory.Grant(Equipment.MorphBall);
            _held = [];
            Steps(10);
        }

        public void Dispose()
        {
            TestRunner.Stage.RemoveChild(_loop);
            _loop.Free();
            _game.Dispose();
            Directory.Delete(_folder, recursive: true);
        }
    }
}
