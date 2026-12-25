using Engine.Configuration;
using Engine.Tests;
using Game.Settings;

namespace Game.Tests.Looks;

/// <summary>
/// A look asks SOFT FLASHES as a condition of the display (<see cref="Data.DisplayConditions.SoftFlashes"/>, #5311): one whose
/// data asks it is shown only while it holds, and its code is answered as the player has it.
/// </summary>
public sealed class SoftFlashesConditionChecks
{
    /// <summary>
    /// A look whose data asks for <c>soft_flashes</c>, and whose step raises an error, lets play go on while they are off and stops
    /// it at the failure screen once they are on.
    /// </summary>
    [Check]
    public void ALookWhoseDataAsksSoftFlashesIsShownOnlyWhileTheyAreOn()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """return { step = function(self) error("stepped") end }""",
            """{ "of": "rooms", "display": { "soft_flashes": true }, "pens": {}, "code": "looks/probe/look.luau" }"""));
        play.Until(static session => session.Mode is Engine.Core.PlayingMode);
        play.Run(5);
        Expect.True(play.Session.Mode is Engine.Core.PlayingMode, $"with SOFT FLASHES off the look is not stepped, and play goes on under {play.Session.Mode.GetType().Name}");
        Soften(play);
        Expect.True(play.FailureOf(() => play.Run(2)).Problem?.Contains("stepped", StringComparison.Ordinal) == true, "with SOFT FLASHES on the look is stepped, and its error stops play");
    }

    /// <summary>A look shown always, whose step raises an error where <c>shows("soft_flashes")</c> is true, stops play only once they are on.</summary>
    [Check]
    public void ALooksCodeIsAnsweredWhetherSoftFlashesAreOn()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """return { step = function(self) if self:shows("soft_flashes") then error("soft") end end }"""));
        play.Until(static session => session.Mode is Engine.Core.PlayingMode);
        play.Run(5);
        Expect.True(play.Session.Mode is Engine.Core.PlayingMode, $"with SOFT FLASHES off the look is told so, and play goes on under {play.Session.Mode.GetType().Name}");
        Soften(play);
        Expect.True(play.FailureOf(() => play.Run(2)).Problem?.Contains("soft", StringComparison.Ordinal) == true, "with SOFT FLASHES on the look is told so, and its error stops play");
    }

    /// <summary>Turns SOFT FLASHES on and shows the settings at once, as the options menu does.</summary>
    /// <param name="play">The game being played, whose looks hear of it from the next update.</param>
    private static void Soften(ModPlaying play)
    {
        new PlayerChoices(play.Session.Configuration).SoftFlashes = true;
        ShownSettings.Apply(play.Session);
    }
}
