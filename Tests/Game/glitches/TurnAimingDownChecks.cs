using Engine.Actors;
using Engine.Configuration;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// TURN AIMING DOWN (#5401): walked off a ledge with down and the way ahead held, then down alone as a thumb rolls across
/// the pad, then down and the way behind, Samus turns in the air with it on, and falls on the way she faces, as the
/// cartridge's does, with it off or under TAS SYNC.
/// </summary>
public sealed class TurnAimingDownChecks
{
    /// <summary>Falling off either end of a ledge, down with the way behind turns her and moves her that way with the setting on, and neither with it off nor with it on under TAS SYNC.</summary>
    [Check]
    public void DownHeldWithTheWayBehindTurnsHerInAFallUnlessOffOrUnderTasSync()
    {
        // A ledge that ends on both sides, high over a floor.
        GlitchRoom room = GlitchRoom.Open("turn_aiming_down", 90, 70, (column, row) => row >= 60 || (row is >= 20 and < 24 && column is >= 30 and < 60));
        foreach (bool left in new[] { false, true })
        foreach ((bool on, bool tasSync) in new[] { (true, false), (false, false), (true, true) })
        {
            (GameAction ahead, GameAction behind) = left ? (GameAction.Left, GameAction.Right) : (GameAction.Right, GameAction.Left);
            Facing facing = left ? Facing.Left : Facing.Right;
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(left ? 500 : 940, 299), facing);
            new PlayerChoices(play.Session.Configuration).TurnAimingDown = on;
            new PlayerChoices(play.Session.Configuration).TasSync = tasSync;
            Samus samus = play.Samus;
            for (int update = 0; samus.State is not FallingState; update++)
            {
                if (update == 200)
                    throw new CheckFailedException($"She did not walk off the ledge; she is in {samus.State.GetType().Name}.");
                play.Step(update < 5 ? [ahead] : [GameAction.Down, ahead]);
            }

            for (int update = 0; update < 10; update++)
                play.Step(GameAction.Down, ahead);
            play.Step(GameAction.Down);
            Pixels from = samus.Position.X;
            for (int update = 0; update < 30; update++)
                play.Step(GameAction.Down, behind);

            string which = $"facing {facing}, the setting {(on ? "on" : "off")}, TAS SYNC {(tasSync ? "on" : "off")}";
            Expect.True(samus.State is FallingState, $"she is still falling, {which}");
            bool turns = on && !tasSync;
            Expect.Equal(turns ? facing.Opposite() : facing, samus.Facing);
            Expect.True((samus.Position.X < from) == (turns != left), $"she moves the way she then faces, {which}: from {from} to {samus.Position.X}");
        }
    }
}
