using Engine.Core;
using Engine.Tests;
using Game.Settings;

namespace Game.Tests.Looks;

/// <summary>
/// A look asks FLASHING as a condition of the display (<see cref="Data.DisplayConditions.Flashing"/>, #5497): one whose data asks
/// it is shown only while it holds, and its code is answered as the player has it.
/// </summary>
public sealed class FlashingConditionChecks
{
    /// <summary>Confirms that a look whose data asks for <c>flashing</c>, and whose step raises an error, lets play go on with FLASHING off and stops it once it is on.</summary>
    [Check]
    public void ALookWhoseDataAsksFlashingIsShownOnlyWhileItIsOn() =>
        StopsPlayOnlyWithFlashing("""return { step = function(self) error("stepped") end }""", """{ "of": "rooms", "display": { "flashing": true }, "pens": {}, "code": "looks/probe/look.luau" }""");

    /// <summary>Confirms that a look shown always, whose step raises an error where <c>shows("flashing")</c> is true, stops play only once FLASHING is on.</summary>
    [Check]
    public void ALooksCodeIsAnsweredWhetherFlashingIsOn() =>
        StopsPlayOnlyWithFlashing("""return { step = function(self) if self:shows("flashing") then error("stepped") end end }""", """{ "of": "rooms", "pens": {}, "code": "looks/probe/look.luau" }""");

    /// <summary>Plays with a look laid, FLASHING off and then on, and checks that its error stops play with it on alone.</summary>
    /// <param name="code">The look's Luau, which raises the error "stepped" where it is asked to step with FLASHING on.</param>
    /// <param name="data">The look's <c>look.json</c>.</param>
    private static void StopsPlayOnlyWithFlashing(string code, string data)
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, code, data));
        play.Set(static player => player.Flashing = false);
        play.Until(static session => session.Mode is PlayingMode);
        play.Run(5);
        Expect.True(play.Session.Mode is PlayingMode, $"with FLASHING off play goes on, under {play.Session.Mode.GetType().Name}");
        play.Set(static player => player.Flashing = true);
        Expect.True(play.FailureOf(() => play.Run(2)).Problem?.Contains("stepped", StringComparison.Ordinal) == true, "with FLASHING on the look's error stops play");
    }
}
