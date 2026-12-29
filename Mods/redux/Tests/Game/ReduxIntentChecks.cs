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

    /// <summary>
    /// Under REDUX, whose X-RAY has item cancel's button, that and down pressed together roll her up, with the scope hers or
    /// not, and with AIM held too. Down first crouches her, as in Redux, and the button is then the scope's, as it is without down.
    /// </summary>
    [Check]
    public void UnderReduxTheXrayButtonAndDownRollHerUp()
    {
        foreach (bool scope in new[] { false, true })
        {
            foreach (int first in new[] { 0, 1, 12 })
            {
                using GlitchPlay play = Play(ReduxPhysicsChecks.Profile);
                new PlayerChoices(play.Session.Configuration).ControlStyle = "redux";
                if (scope)
                    play.Give(Equipment.XrayScope);
                play.RunInputs(first, "down");
                play.RunInputs(20, "down", "xray");
                string state = play.Samus.State.GetType().Name;
                Expect.True(first == 0 ? play.Samus.State is CrawlingState : scope ? play.Samus.State is XrayState : play.Samus.State is CrouchingState, $"down {first} updates before, the scope hers {scope}: {state}");
            }
        }

        using GlitchPlay aims = Play(ReduxPhysicsChecks.Profile);
        new PlayerChoices(aims.Session.Configuration).ControlStyle = "redux";
        aims.RunInputs(12, "jump");
        aims.RunInputs(2, "jump", "aim");
        aims.RunInputs(20, "aim", "down", "xray");
        Expect.True(aims.Samus.State is CrawlingState, $"in the air with AIM held she rolls up, not {aims.Samus.State.GetType().Name}");

        // Standing with an angle kept, down only steps it, as $B8:A000 has no roll there; running aiming diagonally down she rolls up.
        using GlitchPlay stands = Play(ReduxPhysicsChecks.Profile);
        new PlayerChoices(stands.Session.Configuration).ControlStyle = "redux";
        stands.RunInputs(10, "aim");
        stands.RunInputs(20, "aim", "down", "xray");
        Expect.True(stands.Samus.State is StandingState && stands.Samus.Aim == Aim.DiagonalDown, $"standing with AIM held she aims diagonally down, not {stands.Samus.State.GetType().Name}, {stands.Samus.Aim}");

        using GlitchPlay runs = Play(ReduxPhysicsChecks.Profile);
        new PlayerChoices(runs.Session.Configuration).ControlStyle = "redux";
        runs.RunInputs(10, "aim");
        runs.RunInputs(10, "aim", "right", "down");
        Expect.True(runs.Samus.State is RunningState && runs.Samus.Aim == Aim.DiagonalDown, $"she runs aiming diagonally down, not {runs.Samus.State.GetType().Name}, {runs.Samus.Aim}");
        runs.RunInputs(10, "aim", "right", "down", "xray");
        Expect.True(runs.Samus.State is CrawlingState, $"running aiming so with AIM held she rolls up, not {runs.Samus.State.GetType().Name}");

        using GlitchPlay looks = Play(ReduxPhysicsChecks.Profile);
        new PlayerChoices(looks.Session.Configuration).ControlStyle = "redux";
        looks.Give(Equipment.XrayScope);
        looks.RunInputs(4, "xray");
        looks.RunInputs(20, "xray", "down");
        Expect.True(looks.Samus.State is XrayState, $"an open scope is aimed down and stays open, not {looks.Samus.State.GetType().Name}");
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
