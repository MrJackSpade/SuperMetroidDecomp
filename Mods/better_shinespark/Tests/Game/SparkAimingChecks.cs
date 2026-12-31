using Engine.Actors;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using static Game.Tests.Mods.BetterShinespark.SparkPlays;

namespace Game.Tests.Mods.BetterShinespark;

/// <summary>
/// The option Hold to Aim of the project's mod <c>better_shinespark</c>: a shinespark waits while the jump is held, is aimed by the directions, and
/// is launched by letting the jump go.
/// </summary>
public sealed class SparkAimingChecks
{
    /// <summary>Held far past the windup's time with nothing aimed, she waits, glowing; let go, she goes straight up on the next update.</summary>
    [Check]
    public void SheWaitsWhileTheJumpIsHeld()
    {
        using GlitchPlay play = WoundUp(Aiming);
        PixelPosition at = play.Samus.Position;
        play.Run(200, GameAction.Jump);
        Expect.True(Waits(play), $"held, she waits, and is {Doing(play)}");
        Expect.Equal(at, play.Samus.Position, "where she wound up");
        Expect.False(play.Samus.Colours.Suit == play.Samus.Colours.SuitOf(play.Samus.SuitWorn), "and goes on glowing");
        play.Step();
        Expect.Equal("ShinesparkState shinespark_vertical", Doing(play));
    }

    /// <summary>A shine stored on the ground and spent by a jump with up or a way ahead held already, which with no mod launches her on the windup's first update, waits too.</summary>
    [Check]
    public void AShineSpentWithADirectionHeldWaitsToo()
    {
        foreach (GameAction[] held in new GameAction[][] { [GameAction.Jump], [GameAction.Jump, GameAction.Up], [GameAction.Jump, Actions.AngleUp] })
        {
            foreach (bool on in new[] { true, false })
            {
                using GlitchPlay play = InHall(PixelPosition.FromWhole(512, 459), on ? [Aiming] : []);
                play.Run(5);
                play.Samus.StoreShine();
                play.Run(2, held[1..]);
                play.Until(_ => play.Samus.State is ShinesparkState, held);
                play.Run(60, held);
                Expect.Equal(on, Waits(play), $"{string.Join("+", held)}, the option {on}: she is {Doing(play)}");
            }
        }
    }

    /// <summary>
    /// A shine spent in the jump she comes to off a grapple let go waits as any does, a direction and the jump held from the
    /// update its stance is taken up: launched at once with the option off, she is never left to the cartridge's windup with it on.
    /// </summary>
    [Check]
    public void AShineSpentOutOfALetGoGrappleWaitsToo()
    {
        foreach (GameAction way in new[] { GameAction.Up, Actions.AngleUp })
        {
            foreach (bool on in new[] { true, false })
            {
                using GlitchPlay play = InHall(Aloft, on ? [Aiming] : []);
                play.Samus.ChangeState(GrappleReleasedState.Of(play.Samus, "grappling_right_down", null, play.Samus.Facing));
                play.Samus.Rise(Pixels.FromWhole(2));
                play.Samus.StoreShine();
                play.Until(_ => play.Samus.State is JumpingState, GameAction.Jump);
                bool launched = false;
                for (int update = 0; update < 20; update++)
                {
                    play.Step(GameAction.Jump, way);
                    launched |= Flies(play);
                }

                Expect.Equal((on, !on), (Waits(play), launched), $"{way}, the option {on}: she is {Doing(play)}");
            }
        }
    }

    /// <summary>With the option off the windup runs out with the jump held, and the first direction launches her at once, the one behind her never.</summary>
    [Check]
    public void WithoutTheOptionTheWindupIsTheCartridges()
    {
        using (GlitchPlay play = WoundUp())
        {
            play.Run(play.Samus.Values.ShinesparkWindupUpdates - 1, GameAction.Jump);
            Expect.Equal("ShinesparkState shinespark_vertical", Doing(play));
        }

        using (GlitchPlay play = WoundUp())
        {
            play.Step(GameAction.Jump, GameAction.Left);
            play.Step(GameAction.Jump, GameAction.Down);
            Expect.Equal("ShinesparkState shinespark_windup", Doing(play), "the way behind her launches nothing, and down does nothing");
            play.Step(GameAction.Jump, GameAction.Right);
            Expect.Equal("ShinesparkState shinespark_horizontal", Doing(play));
        }
    }

    /// <summary>Each way held is where she is aimed, shown and launched, turning her for a way behind her.</summary>
    [Check]
    public void EveryWayHeldIsTheWaySheLaunches()
    {
        (GameAction[] Held, Facing Facing, string Look, int Across, int Down)[] cases =
        [
            ([GameAction.Up], Facing.Right, "shinespark_vertical", 0, -1),
            ([GameAction.Right], Facing.Right, "shinespark_horizontal", 1, 0),
            ([GameAction.Left], Facing.Left, "shinespark_horizontal", -1, 0),
            ([GameAction.Up, GameAction.Right], Facing.Right, "shinespark_diagonal", 1, -1),
            ([GameAction.Up, GameAction.Left], Facing.Left, "shinespark_diagonal", -1, -1),
            ([Actions.AngleUp], Facing.Right, "shinespark_diagonal", 1, -1),
        ];
        foreach ((GameAction[] held, Facing facing, string look, int across, int down) in cases)
        {
            using GlitchPlay play = WoundUp(Aiming);
            string named = string.Join("+", held);
            play.Run(60, [GameAction.Jump, .. held]);
            Expect.Equal((facing, $"ShinesparkState {(across == 0 ? "shinespark_windup" : look)}"), (play.Samus.Facing, Doing(play)), $"{named}: aimed, she waits still");
            PixelPosition from = play.Samus.Position;
            play.Run(6);
            Expect.Equal($"ShinesparkState {look}", Doing(play), $"{named}: let go, she is launched");
            Expect.Equal((across, down), (Math.Sign(play.Samus.Position.X.Whole - from.X.Whole), Math.Sign(play.Samus.Position.Y.Whole - from.Y.Whole)), named);
        }
    }

    /// <summary>The aim may change for as long as she waits, and is kept with the direction let go before the jump.</summary>
    [Check]
    public void TheLastWayAimedIsKept()
    {
        using GlitchPlay play = WoundUp(Aiming);
        play.Run(10, GameAction.Jump, GameAction.Up);
        play.Run(10, GameAction.Jump, GameAction.Left);
        play.Run(10, GameAction.Jump);
        play.Step();
        Expect.Equal(("ShinesparkState shinespark_horizontal", Facing.Left), (Doing(play), play.Samus.Facing));
    }

    /// <summary>A jump only tapped leaves the windup its own time, whatever a mod's data has it last, and she goes straight up as it runs out.</summary>
    [Check]
    public void ATappedJumpLeavesTheWindupItsTime()
    {
        foreach (int updates in new[] { 30, 58 })
        {
            using GlitchPlay play = InHall(Aloft, Aiming);
            int own = play.Samus.Values.ShinesparkWindupUpdates;
            play.Samus.Values.ShinesparkWindupUpdates = updates;
            try
            {
                play.Samus.ChangeState(ShinesparkState.Of(play.Samus, lifted: false));
                play.Run(updates - 1);
                Expect.True(Waits(play), $"{updates}: its time is not out");
                play.Step();
                Expect.Equal("ShinesparkState shinespark_vertical", Doing(play), $"{updates}");
            }
            finally
            {
                play.Samus.Values.ShinesparkWindupUpdates = own;
            }
        }
    }

    /// <summary>What a hit left her of being unable to be hurt is hers again as the wait ends, no shorter for it.</summary>
    [Check]
    public void AWaitKeepsWhatAHitLeftHerOfSafety()
    {
        using GlitchPlay play = WoundUp(Aiming);
        play.Run(2, GameAction.Jump);
        play.Samus.BeInvincibleFor(60);
        play.Run(80, GameAction.Jump);
        Expect.True(Waits(play) && play.Samus.IsInvincible, "she waits, unhurt");
        play.Run(2, GameAction.Jump, GameAction.Down);
        play.Run(40);
        Expect.True(play.Samus.IsInvincible, "called off, she has the most of it left");
        play.Run(30);
        Expect.False(play.Samus.IsInvincible, "and then it ends");
    }

    /// <summary>Down by itself calls the spark off: she falls, from rest, with no boost, no shine left and no glow. Rolled past from one way to another, or with the angle-up action held, it calls nothing off.</summary>
    [Check]
    public void DownByItselfCallsTheSparkOff()
    {
        foreach (GameAction[] after in new GameAction[][] { [], [GameAction.Jump], [GameAction.Jump, GameAction.Left], [GameAction.Right], [GameAction.Right, Actions.Run] })
        {
            using GlitchPlay play = WoundUp(Aiming);
            string named = $"then {string.Join("+", after)}";
            play.Run(40, GameAction.Jump);
            PixelPosition at = play.Samus.Position;
            play.Step(GameAction.Jump, GameAction.Down);
            play.Step(GameAction.Jump, GameAction.Down);
            Expect.True(play.Samus.State is FallingState, $"{named}: she falls, and is {Doing(play)}");
            for (int update = 0; update < 20; update++)
            {
                play.Step(after);
                Expect.False(Waits(play) || play.Samus.State is ShinesparkState, $"{named}: no spark begins again");
                Expect.Equal((false, false, false), (play.Samus.IsBoosting, play.Samus.ReadsAsHoldingShine, play.Samus.BodyShines), $"{named}: at {update} her boost, shine and glow");
            }

            Expect.True(play.Samus.Position.Y > at.Y, $"{named}: she goes down");
            int most = after.Contains(GameAction.Left) || after.Contains(GameAction.Right) ? 32 : 0;
            Expect.True(Math.Abs(play.Samus.Position.X.Whole - at.X.Whole) <= most, $"{named}: across at most {most} as she falls, {at.X.Whole} to {play.Samus.Position.X.Whole}");
        }

        using (GlitchPlay play = WoundUp(Aiming))
        {
            play.Run(10, GameAction.Jump, GameAction.Left);
            play.Run(2, GameAction.Jump, GameAction.Left, GameAction.Down);
            play.Run(2, GameAction.Jump, GameAction.Down);
            play.Run(10, GameAction.Jump, GameAction.Right);
            Expect.True(Waits(play), "rolled past, down calls nothing off");
        }

        using (GlitchPlay play = WoundUp(Aiming))
        {
            play.Run(20, GameAction.Jump, Actions.AngleUp);
            play.Run(5, GameAction.Jump, Actions.AngleUp, GameAction.Down);
            Expect.True(Waits(play), "nor does it with the angle held");
        }
    }

    /// <summary>Aimed diagonally, one direction let go a few updates before the jump leaves her aimed so; let go for longer, the one held aims her.</summary>
    [Check]
    public void ADiagonalAimOutlastsADirectionLetGoWithTheJump()
    {
        const int kept = 6;
        foreach ((GameAction held, string look) in new[] { (GameAction.Left, "shinespark_horizontal"), (GameAction.Up, "shinespark_vertical") })
        {
            Expect.Equal("ShinesparkState shinespark_diagonal", Launched(let: 0, held, kept - 1), $"{held} held on");
            Expect.Equal($"ShinesparkState {look}", Launched(let: 0, held, kept), $"{held} held for longer");
            // Both let go for a while, one of them tapped is a fresh aim.
            Expect.Equal($"ShinesparkState {look}", Launched(let: 20, held, 2), $"{held} tapped");
        }

        static string Launched(int let, GameAction then, int updates)
        {
            using GlitchPlay play = WoundUp(Aiming);
            play.Run(10, GameAction.Jump, GameAction.Up, GameAction.Left);
            play.Run(let, GameAction.Jump);
            play.Run(updates, GameAction.Jump, then);
            play.Step();
            return Doing(play);
        }
    }

    /// <summary>Nothing hurts her as she waits, and she fires nothing; launched, she can be hurt again.</summary>
    [Check]
    public void SheIsOutOfHarmAsSheWaits()
    {
        using GlitchPlay play = WoundUp(Aiming);
        for (int update = 0; update < 60; update++)
        {
            play.Step(update % 8 < 4 ? [GameAction.Jump, GameAction.Attack] : [GameAction.Jump]);
            Expect.True(play.Samus.IsInvincible, $"at {update} she cannot be hurt");
            Expect.False(play.Room.GetChildren().OfType<Projectile>().Any(), "and fires nothing");
        }

        play.Run(4);
        Expect.True(Flies(play), "launched");
        Expect.False(play.Samus.IsInvincible, "she is as any shinespark has her");
    }

    /// <summary>Under TAS SYNC the option is set aside.</summary>
    [Check]
    public void TasSyncKeepsTheCartridgesWindup()
    {
        using GlitchPlay play = WoundUpUnderTasSync(Aiming);
        play.Run(play.Samus.Values.ShinesparkWindupUpdates - 1, GameAction.Jump);
        Expect.Equal("ShinesparkState shinespark_vertical", Doing(play));
    }
}
