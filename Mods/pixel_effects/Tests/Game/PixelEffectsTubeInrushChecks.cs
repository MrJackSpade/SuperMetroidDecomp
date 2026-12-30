using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;

namespace Game.Tests.Mods.PixelEffects;

/// <summary>
/// Checks of Pixel Effects' option of the water rushing into Maridia's glass tube: the tube holds Samus as long as it does with no
/// mod, and she is carried by its water meanwhile and goes on by herself from there.
/// </summary>
public sealed class PixelEffectsTubeInrushChecks
{
    /// <summary>How long the tube cracks before it bursts, and how long after that its water is in, in updates.</summary>
    private const int Cracking = 50, Shattered = 96;

    /// <summary>Pixel Effects with its option of the water rushing in on.</summary>
    private static readonly ProjectMod Inrush = new("pixel_effects", "tube_inrush");

    /// <summary>With no mod, with Pixel Effects' option off, and with it on under TAS SYNC, the tube holds her where she is until its water is in.</summary>
    [Check]
    public void TheTubeHoldsHerStillUntilItsWaterIsIn()
    {
        foreach ((string name, bool tasSync, ProjectMod[] mods) in new (string, bool, ProjectMod[])[]
            { ("no_mod", false, []), ("option_off", false, [new ProjectMod("pixel_effects")]), ("tas_sync", true, [Inrush]) })
        {
            using GlitchPlay play = Cracked(name, tasSync, 160, mods);
            PixelPosition held = play.Samus.Position;
            for (int update = 1; update < Cracking + Shattered; update++)
            {
                play.Step();
                Expect.True(play.Samus.State is HeldState, $"{name}: held {update} updates on");
                Expect.Equal(held, play.Samus.Position);
                Expect.False(play.Room.Liquid!.IsMet, $"{name}: the water is held back");
            }

            play.Step();
            Expect.False(play.Samus.State is HeldState, $"{name}: let go");
            Expect.True(play.Room.Liquid!.IsMet, $"{name}: the water is in");
        }
    }

    /// <summary>
    /// With the option on, the tube goes on holding her as it bursts, and she drops at once and is swept along in its hold, until
    /// it lets her go as its water is in, as on the cartridge. She sinks on from there no slower than she was.
    /// </summary>
    [Check]
    public void TheWaterRushingInSweepsHerAlongWhileTheTubeHoldsHer()
    {
        foreach (int x in new[] { 107, 131 })
        {
            using GlitchPlay play = Cracked($"inrush_{x}", false, x, Inrush);
            PixelPosition held = play.Samus.Position;
            for (int update = 0; update < Cracking - 1; update++)
                play.Step();
            Expect.Equal(held, play.Samus.Position);
            int updates = 0, caught = 0;
            PixelPosition before = held, last = held;
            for (play.Step(); play.Samus.State is HeldState; play.Step(updates % 8 < 4 ? [GameAction.Attack] : []))
            {
                Expect.True(++updates <= Shattered, $"from {x}: she is let go");
                Expect.Equal(0, play.Room.Projectiles.Count());
                if (caught == 0 && play.Samus.Position != held)
                    caught = updates;
                Expect.True(updates != 8 || play.Samus.Position.Y > held.Y, $"from {x}: she drops as the tube bursts");
                (before, last) = (last, play.Samus.Position);
            }

            Expect.True(caught is 1 or 2, $"from {x}: she is caught as the tube bursts, not {caught} updates on");
            Expect.Equal(Shattered, updates);
            Expect.True(Math.Abs(last.X.Whole - held.X.Whole) >= 16, $"from {x}: swept to {last.X.Whole}");
            Expect.True(play.Room.Liquid!.IsMet, $"from {x}: she is let go in the water");

            Pixels sank = last.Y - before.Y, slowest = sank - Pixels.FromNumber(0.08);
            Expect.True(sank > Pixels.FromNumber(0.5), $"from {x}: she sinks at {sank} as she is let go");
            for (int update = 0; update < 24; update++)
            {
                (before, last) = (last, play.Samus.Position);
                if (update >= 16 && last.Y - before.Y < slowest)
                {
                    // Only the coral by the tube's end stops her, as from 107: she has landed on the next update.
                    play.Step();
                    Expect.True(play.Samus.IsOnGround, $"from {x}: {update} updates after, she slows at {last}, {play.Samus.State.GetType().Name}, with nothing under her");
                    break;
                }

                Expect.True(last.Y - before.Y >= slowest, $"from {x}: {update} updates after, she sinks at {last.Y - before.Y}, not {sank}");
                play.Step();
            }
        }
    }

    /// <summary>
    /// Falling as the tube takes hold of her, she is carried as any other, and goes over into her own fall as it lets her go: she
    /// neither stops nor falls faster than she did.
    /// </summary>
    [Check]
    public void OneTheTubeTookHoldOfFallingFallsOnAsItLetsHerGo()
    {
        using var play = new GlitchPlay(TubeRoom, PixelPosition.FromWhole(128, 0), Facing.Right, projectMods: [Inrush], tasSync: false);
        BlastTheTube(play, 131);
        Samus samus = play.Samus;
        samus.Position = samus.Position with { Y = samus.Position.Y - Pixels.FromWhole(16) };
        samus.ChangeState(new FallingState());
        samus.BeGivenSpeed(samus.Velocity.WithY(Pixels.FromWhole(2)));
        play.Step(Actions.ItemCancel);
        Expect.True(samus.State is HeldState { Was: FallingState }, $"the tube holds her falling (she is in {samus.State.GetType().Name})");
        PixelPosition before = samus.Position, last = before;
        for (play.Step(); samus.State is HeldState; play.Step())
            (before, last) = (last, samus.Position);

        Pixels least = last.Y - before.Y - Pixels.FromNumber(0.08);
        for (int update = 0; update < 12; update++)
        {
            (before, last) = (last, samus.Position);
            Pixels fell = last.Y - before.Y;
            Expect.True(fell >= least && fell < Pixels.FromNumber(2.75), $"{update} updates after she is let go she falls {fell}, at least {least}");
            play.Step();
        }
    }

    /// <summary>What the player presses as the tube lets her go she does at once: the water that still takes her down is not in its way.</summary>
    [Check]
    public void LetGoSheDoesWhatIsPressed()
    {
        foreach ((string name, GameAction action) in new[] { ("ahead", GameAction.Right), ("back", GameAction.Left), ("jump", GameAction.Jump), ("down", GameAction.Down) })
        {
            using GlitchPlay play = Cracked($"inrush_then_{name}", false, 112, Inrush);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.MorphBall);
            for (play.Step(); samus.State is HeldState; play.Step())
            {
            }

            PixelPosition from = samus.Position, last = from;
            for (int update = 0; update < 40; update++)
            {
                play.Step(action != GameAction.Down || update % 8 < 4 ? [action] : []);
                Pixels across = samus.Position.X - last.X, down = samus.Position.Y - last.Y;
                // A shorter pose is taken with her feet where they were, which has her middle nine pixels lower.
                Expect.True(across.Abs() < Pixels.FromWhole(4) && down.Abs() < Pixels.FromWhole(12), $"{name}: {update} updates on she goes {across}, {down}");
                last = samus.Position;
            }

            if (action == GameAction.Right)
                Expect.True(samus.Position.X - from.X > Pixels.FromWhole(16), $"{name}: from {from} to {samus.Position}");
            if (action == GameAction.Left)
                Expect.True(samus.Facing == Facing.Left, $"{name}: she turns");
            if (action == GameAction.Down)
                Expect.True(samus.State is CrawlingState, $"{name}: she is a ball (she is in {samus.State.GetType().Name})");
            Expect.True(samus.Position.Y > from.Y, $"{name}: she sinks on");
        }
    }

    /// <summary>At either end of the tube, where the way out is near, the water leaves her in the room, and the tube is broken for good.</summary>
    [Check]
    public void TheWaterRushingInNeverHasHerOutOfTheRoom()
    {
        foreach (int x in new[] { 64, 188 })
        {
            using GlitchPlay play = Cracked($"inrush_end_{x}", false, x, Inrush);
            Room room = play.Room;
            for (int update = 0; update < Cracking + Shattered + 4; update++)
                play.Step();
            Expect.True(ReferenceEquals(room, play.Room), $"from {x}: she is still in the room");
            Expect.True(play.Room.Session.Progress.Has(StoryEvents.MaridiaTubeBroken), $"from {x}: the tube is broken for good");
        }
    }

    /// <summary>In the way in at the tube's end, outside its glass, no water catches her.</summary>
    [Check]
    public void OutsideTheTubeNoWaterCatchesHer()
    {
        using GlitchPlay play = Cracked("inrush_outside", false, 40, Inrush);
        PixelPosition held = play.Samus.Position;
        for (int update = 1; update < Cracking + Shattered; update++)
            play.Step();
        Expect.Equal(held, play.Samus.Position);
    }

    /// <summary>In a ball, a bomb's throw begun or not, she is carried, and rolls once she is let go and has landed.</summary>
    [Check]
    public void TheWaterRushingInCarriesABallWhichThenRolls()
    {
        foreach (bool thrown in new[] { false, true })
        {
            using GlitchPlay play = Cracked($"inrush_ball_{thrown}", false, 144, true, thrown ? new BombJumpingState(0) : null, Inrush);
            PixelPosition held = play.Samus.Position;
            for (int update = 1; update < Cracking + Shattered; update++)
                play.Step();
            Expect.True((play.Samus.Position.X - held.X).Abs() >= Pixels.FromWhole(16), $"the water carries her from {held} to {play.Samus.Position}");
            for (int update = 0; update < 120; update++)
                play.Step();
            Expect.True(play.Samus.State is CrawlingState, $"she is a ball (she is in {play.Samus.State.GetType().Name})");
            PixelPosition from = play.Samus.Position;
            for (int update = 0; update < 20; update++)
                play.Step(GameAction.Left);
            Expect.True(play.Samus.Position.X < from.X, "left moves her");
        }
    }

    /// <summary>Hit just before the tube takes hold of her, in a ball or standing, she is carried as any other: the hold has stopped the throw.</summary>
    [Check]
    public void TheWaterRushingInCarriesOneAHitWasThrowingAsTheTubeTookHold()
    {
        foreach (bool inABall in new[] { true, false })
        {
            string name = inABall ? "in a ball" : "standing";
            using var play = new GlitchPlay(TubeRoom, PixelPosition.FromWhole(128, 0), Facing.Right, projectMods: [Inrush], tasSync: false);
            BlastTheTube(play, 144, inABall);
            Samus samus = play.Samus;
            samus.KnockBack(Facing.Right);
            play.Step();
            play.Step();
            Expect.True(samus.Thrown is not null, $"{name}: she is thrown");
            play.Step(Actions.ItemCancel);
            Expect.True(samus.State is HeldState && samus.Thrown is not null, $"{name}: the tube holds her as she is thrown");
            PixelPosition held = samus.Position;
            for (int update = 1; update < Cracking + Shattered; update++)
                play.Step();
            Expect.True(samus.State is HeldState, $"{name}: she is still held");
            Expect.True((samus.Position.X - held.X).Abs() >= Pixels.FromWhole(16), $"{name}: carried from {held} to {samus.Position}");
        }
    }

    /// <summary>A crystal flash the tube took hold of is left where it is by the water, and comes to its end.</summary>
    [Check]
    public void ACrystalFlashTheTubeHoldsIsNotCarried()
    {
        var flash = new CrystalFlashState();
        using GlitchPlay play = Cracked("inrush_flash", false, 188, true, flash, Inrush);
        PixelPosition held = play.Samus.Position;
        for (int update = 1; update < Cracking + Shattered; update++)
            play.Step();
        Expect.Equal(held, play.Samus.Position);
        play.Step();
        Expect.True(ReferenceEquals(flash, play.Samus.State), $"the flash goes on (she is in {play.Samus.State.GetType().Name})");
        for (int update = 0; update < 1200; update++)
            play.Step();
        Expect.True(play.Samus.State is StandingState, $"the flash is over and she stands (she is in {play.Samus.State.GetType().Name})");
    }

    /// <summary>
    /// A crystal flash that begins while the tube cracks, as her power bomb's blast ends, takes her out of the tube's hold: the water
    /// does not carry her, and she ends where she does with no mod.
    /// </summary>
    [Check]
    public void ACrystalFlashBegunAsTheTubeBreaksGoesAsWithNoMod()
    {
        // The update of the blast the tube starts cracking on: it bursts 50 on, and the blast ends on update 154.
        foreach (int cracks in new[] { 110, 130 })
        {
            (PixelPosition At, bool Flashed) plain = Flash($"flash_{cracks}_no_mod", cracks), modded = Flash($"flash_{cracks}_inrush", cracks, Inrush);
            Expect.True(plain.Flashed && modded.Flashed, $"cracked on {cracks}, the flash begins");
            Expect.Equal(plain.At, modded.At, $"cracked on {cracks}");
        }
    }

    /// <summary>
    /// Has Samus, weak and in a ball near the tube's right end, start the tube cracking within her power bomb's blast and ask for a
    /// crystal flash as the blast ends. Gives where she is once all is over, and whether the flash began.
    /// </summary>
    private static (PixelPosition At, bool Flashed) Flash(string name, int cracks, params ProjectMod[] mods)
    {
        using var play = new GlitchPlay(TubeRoom, PixelPosition.FromWhole(128, 0), Facing.Right, projectMods: mods, tasSync: false);
        ReadyInTheTube(play, 188, inABall: true);
        Samus samus = play.Samus;
        foreach (string kind in new[] { Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs })
        {
            samus.Inventory.SetCapacity(kind, 20);
            samus.Inventory.Fill(kind);
        }

        samus.Inventory.Lose(Amounts.Energy, samus.Inventory.Amount(Amounts.Energy) - 40);
        play.LayPowerBomb();
        bool flashed = false;
        for (int update = 0; update < 1000; update++)
        {
            play.Step(update == cracks ? [Actions.ItemCancel]
                : update > 151 && !flashed ? [Actions.AngleUp, Actions.AngleDown, GameAction.Down, GameAction.Attack] : []);
            if (update == cracks)
                Expect.True(samus.State is HeldState, $"{name}: the tube cracks");
            flashed |= samus.State is CrystalFlashState;
        }

        return (samus.Position, flashed);
    }

    /// <summary>As <see cref="Cracked(string, bool, int, bool, PlayerState, ProjectMod[])"/>, with her standing.</summary>
    private static GlitchPlay Cracked(string name, bool tasSync, int x, params ProjectMod[] mods) => Cracked(name, tasSync, x, false, null, mods);

    /// <summary>
    /// The Glass Tunnel with its enemies gone and a power bomb gone off against the tube, Samus at <paramref name="x"/>; then a
    /// press of item cancel, which moves her not, as she is in <paramref name="doing"/> where that is given, cracks the tube and has it take hold of her.
    /// </summary>
    private static GlitchPlay Cracked(string name, bool tasSync, int x, bool inABall, PlayerState? doing, params ProjectMod[] mods)
    {
        var play = new GlitchPlay(TubeRoom, PixelPosition.FromWhole(128, 0), Facing.Right, projectMods: mods, tasSync: tasSync);
        BlastTheTube(play, x, inABall);
        Samus samus = play.Samus;
        if (doing is not null)
            samus.ChangeState(doing);
        play.Step(Actions.ItemCancel);
        Expect.True(samus.State is HeldState, $"{name}: the press that cracks the tube holds her (she is in {samus.State.GetType().Name})");
        return play;
    }

    /// <summary>The room of the tube.</summary>
    private const string TubeRoom = "rooms/maridia/glass_tunnel.room";

    /// <summary>
    /// Stands Samus in the tube, with no enemy in the room, and has a Power Bomb she laid there go off: the tube cracks at the
    /// next thing she does.
    /// </summary>
    /// <param name="play">The game, begun in <see cref="TubeRoom"/>, which is started again there.</param>
    /// <param name="x">Where she stands, across the room.</param>
    /// <param name="inABall">Whether she is in a ball.</param>
    private static void BlastTheTube(GlitchPlay play, int x = 128, bool inABall = false)
    {
        ReadyInTheTube(play, x, inABall);
        Samus samus = play.Samus;
        PowerBomb bomb = play.LayPowerBomb();
        for (int update = 0; update < 400 && play.Room.Projectiles.Contains(bomb); update++)
            play.Step();
        Expect.False(play.Room.Projectiles.Contains(bomb), "the blast is over");
    }

    /// <summary>Stands Samus in the tube, or has her lie there in a ball, with Power Bombs and no enemy in the room.</summary>
    /// <param name="play">The game, begun in <see cref="TubeRoom"/>, which is started again there.</param>
    /// <param name="x">Where she is, across the room.</param>
    /// <param name="inABall">Whether she is in a ball.</param>
    private static void ReadyInTheTube(GlitchPlay play, int x, bool inABall)
    {
        play.Restart(PixelPosition.FromWhole(x, play.RestingY(x, 22)), Facing.Right);
        foreach (Enemy enemy in play.Room.Enemies.ToList())
            play.Room.Remove(enemy);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.MorphBall);
        samus.Inventory.SetCapacity(Amounts.PowerBombs, 5);
        samus.Inventory.Fill(Amounts.PowerBombs);
        play.Step();
        if (inABall)
        {
            samus.ChangeState(new CrawlingState());
            play.Step();
        }
    }
}
