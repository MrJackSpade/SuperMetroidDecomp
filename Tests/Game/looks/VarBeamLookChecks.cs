using Engine.Actors.Components;
using Engine.Content;
using Engine.Tests;
using Game.Effects;

namespace Game.Tests.Looks;

/// <summary>
/// The VAR Beam's look of its shots, made in play through the room's looks with each shot (#5311): it shows with no mod on,
/// is never made where a mod's look takes its place by <c>load_var_beam</c>, and is made where its function calls
/// <c>draw_base()</c>.
/// </summary>
public sealed class VarBeamLookChecks
{
    /// <summary>The two beams she has on at once for her shots to be the VAR Beam's.</summary>
    private static readonly string[] Var = [Game.Data.Equipment.Spazer, Game.Data.Equipment.PlasmaBeam];

    /// <summary>With no mod the shot's picture is recoloured in the VAR Beam's colours.</summary>
    [Check]
    public void WithNoModTheShotIsDrawnInTheVarBeamsColours()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Expect.True(InVarColours(play), "the shot's picture shows the VAR Beam's colours");
    }

    /// <summary>With a mod's empty <c>load_var_beam</c> the shot's picture keeps its own colours.</summary>
    [Check]
    public void AModsLoadVarBeamKeepsTheGamesLookFromBeingMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_var_beam = function(self, shot) end }"));
        Expect.False(InVarColours(play), "the shot's picture shows its own colours, no look of the VAR Beam's made");
    }

    /// <summary>With a <c>load_var_beam</c> that calls <c>draw_base()</c> the shot's picture is recoloured as with no mod.</summary>
    [Check]
    public void AModsLoadVarBeamThatCallsDrawBaseHasTheGamesLookMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_var_beam = function(self, shot) self:draw_base() end }"));
        Expect.True(InVarColours(play), "the game's look is made, the next one down, and the shot shows its colours");
    }

    /// <summary>An error raised by a mod's <c>load_var_beam</c> stops play as the shot is fired, the failure screen showing its message.</summary>
    [Check]
    public void AFailureOfAModsLoadVarBeamStopsPlayAtTheFailureScreen()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_var_beam = function(self, shot) error('the look broke') end }"));
        ModFailure failure = BeamShooting.FailureAsFired(play, charged: false, Var);
        Expect.True(failure.Problem?.Contains("the look broke", StringComparison.Ordinal) == true, $"the failure screen is told {failure}");
    }

    /// <summary>Whether the first shot of the VAR Beam she fires shows the VAR Beam's colours, once a frame is drawn with it.</summary>
    /// <param name="play">A game just begun; the check fails where no such shot comes.</param>
    private static bool InVarColours(ModPlaying play)
    {
        (_, VarBeamLook? look) = BeamShooting.Fire<VarBeamLook>(play, charged: false, Var);
        Expect.True(look is not null, "the VAR Beam's shot is fired");
        play.Session.DrawLooks();
        return look!.GetParent().GetNode<ActorVisual>("Visual").ShowsColours("var_beam");
    }
}
