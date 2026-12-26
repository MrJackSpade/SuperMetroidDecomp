using Engine.Actors;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Mods.Redux;

/// <summary>Redux's own moves, which the player asks for by the mod's rules of the controls (#5701, #5686, #5693).</summary>
public sealed class ReduxIntentChecks
{
    /// <summary>Play on a floor by CLASSIC with <paramref name="mod"/>, with the ball, bombs and a beam to charge.</summary>
    /// <param name="mod">Redux, with the options switched on of it.</param>
    private static GlitchPlay Play(ProjectMod mod)
    {
        GlitchPlay play = ReduxPlays.Play(GlitchRoom.Open("redux_intents_floor", 32, 16, (_, row) => row >= 14), PixelPosition.FromWhole(256, 176), mod);
        play.Give(Equipment.MorphBall, Equipment.Bombs, Equipment.ChargeBeam);
        play.Steps(60);
        return play;
    }

    /// <summary>Redux's quick morph, backflip and instant bomb are asked for by its own rules, under CLASSIC; with CLASSIC MOVES on, by none.</summary>
    [Check]
    public void ReduxsMovesAreItsOwnRules()
    {
        ProjectMod redux = ReduxPhysicsChecks.Profile;
        using (GlitchPlay play = Play(redux))
        {
            play.RunInputs(20, "item_cancel", "down");
            Expect.True(play.Samus.State is CrawlingState, $"item cancel and down roll her up, not into {play.Samus.State.GetType().Name}");
            Expect.True(LiesFor(play, "down") <= 1, "in the ball with down held a bomb goes off on the next update");
            play.RunInputs(60);
            Expect.True(LiesFor(play) > 10, "and not without");
        }

        using (GlitchPlay play = Play(redux))
        {
            play.RunInputs(20, "down");
            play.RunInputs(20, "angle_up", "angle_down");
            Expect.Equal(Aim.Up, play.Samus.Aim, "crouched, both diagonals aim up");
            // The boost is hers for as long as the way behind her is held too: it is looked at on its first update.
            play.StepInputs("angle_up", "angle_down", "run", "jump");
            Expect.True(play.Samus.State is DamageBoostState, $"the run and the jump carry her off backward, not into {play.Samus.State.GetType().Name}");
        }

        using (GlitchPlay play = Play(new ProjectMod("redux", "classic_moves", "physics")))
        {
            play.RunInputs(20, "item_cancel", "down");
            Expect.True(play.Samus.State is CrouchingState, $"with CLASSIC MOVES down crouches her, not {play.Samus.State.GetType().Name}");
        }
    }

    /// <summary>For how many updates a bomb laid with the shot lies before it goes off.</summary>
    /// <param name="play">The play, with her in the ball.</param>
    /// <param name="held">What is held as it is laid, and until it is gone.</param>
    private static int LiesFor(GlitchPlay play, params string[] held)
    {
        play.StepInputs([.. held, "attack"]);
        for (int wait = 0; !Lies() && !play.Room.Projectiles.Any(static shot => shot is BombBurst); wait++)
        {
            Expect.True(wait < 4, $"a bomb is laid or has gone off with {string.Join(" ", held)} held");
            play.StepInputs(held);
        }

        int updates = 0;
        for (; Lies(); updates++)
            play.StepInputs(held);
        return updates;

        bool Lies() => play.Room.Projectiles.OfType<Bomb>().Any(static bomb => !bomb.HasEnded);
    }
}
