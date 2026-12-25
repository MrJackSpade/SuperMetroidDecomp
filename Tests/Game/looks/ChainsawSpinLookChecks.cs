using Engine.Actors.Components;
using Engine.Content;
using Engine.Tests;
using Game.Effects;

namespace Game.Tests.Looks;

/// <summary>
/// The Chainsaw's shot spinning, a look made in play through the room's looks with each shot (#5311): it spins with no mod on,
/// is never made where a mod's look takes its place by <c>load_chainsaw_spin</c>, and is made where its function calls
/// <c>draw_base()</c>.
/// </summary>
public sealed class ChainsawSpinLookChecks
{
    /// <summary>The beams that, switched on together, fire the Chainsaw.</summary>
    private static readonly string[] Chainsaw = [Game.Data.Equipment.WaveBeam, Game.Data.Equipment.Spazer, Game.Data.Equipment.PlasmaBeam];

    /// <summary>With no mod on, the shot's picture is turned from upright by the first frame drawn of it.</summary>
    [Check]
    public void WithNoModTheShotSpins()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Expect.True(TurnOf(play) != 0, "the shot's picture is turned");
    }

    /// <summary>Where a mod's look gives <c>load_chainsaw_spin</c> and does nothing in it, the shot's picture stays upright.</summary>
    [Check]
    public void AModsLoadChainsawSpinKeepsTheGamesSpinFromBeingMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_chainsaw_spin = function(self, shot) end }"));
        Expect.Equal(0f, TurnOf(play));
    }

    /// <summary>Where that function calls <c>draw_base()</c>, the shot's picture is turned as with no mod.</summary>
    [Check]
    public void AModsLoadChainsawSpinThatCallsDrawBaseHasTheGamesSpinMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_chainsaw_spin = function(self, shot) self:draw_base() end }"));
        Expect.True(TurnOf(play) != 0, "the game's spin is made, the next one down, and the picture is turned");
    }

    /// <summary>An error thrown in that function stops play at the failure screen, which has the error's own words.</summary>
    [Check]
    public void AFailureOfAModsLoadChainsawSpinStopsPlayAtTheFailureScreen()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_chainsaw_spin = function(self, shot) error('the look broke') end }"));
        ModFailure failure = BeamShooting.FailureAsFired(play, charged: false, Chainsaw);
        Expect.True(failure.Problem?.Contains("the look broke", StringComparison.Ordinal) == true, $"the failure screen is told {failure}");
    }

    /// <summary>How far the picture of the first shot of the Chainsaw she fires is turned, once a frame is drawn after the update it was fired on.</summary>
    /// <param name="play">The game, just begun, with the check's mods on.</param>
    /// <returns>The turn in radians, 0 for upright.</returns>
    private static float TurnOf(ModPlaying play)
    {
        (_, ChainsawSpin? spin) = BeamShooting.Fire<ChainsawSpin>(play, charged: false, Chainsaw);
        Expect.True(spin is not null, "the Chainsaw's shot is fired");
        play.Session.DrawLooks();
        return spin!.GetParent().GetNode<ActorVisual>("Visual").Rotation;
    }
}
