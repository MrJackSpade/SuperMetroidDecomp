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
            play.StepInputs("down");
            Expect.True(play.Samus.Decides(Decisions.InstantBomb), "in the ball with down held a bomb is an instant one");
            play.StepInputs();
            Expect.False(play.Samus.Decides(Decisions.InstantBomb), "and not without");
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
}
