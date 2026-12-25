using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Mods.GrappleAnywhere;

/// <summary>The project's mod that has the grapple beam hold any wall, ceiling or floor (public #60).</summary>
public sealed class GrappleAnywhereChecks
{
    /// <summary>With the mod on, a line fired straight up takes hold of a plain ceiling; under TAS SYNC the mod is set aside.</summary>
    [Check]
    public void TheLineHoldsAPlainCeiling()
    {
        foreach (bool tasSync in new[] { false, true })
        {
            using var play = new GlitchPlay(GlitchRoom.Open("grapple_anywhere", 32, 16, (_, row) => row is 4 or >= 14), PixelPosition.FromWhole(256, 203), Facing.Right,
                projectMods: [new ProjectMod("grapple_anywhere")], tasSync: tasSync);
            play.Give(Equipment.GrappleBeam);
            play.Samus.Arm(Equipment.GrappleBeam);
            play.Steps(10);
            SamusGrapple line = play.Samus.Grapple ?? throw new CheckFailedException("Samus has no grapple beam.");
            for (int update = 0; update < 4; update++)
                play.Step(GameAction.Up);
            for (int update = 0; update < 60 && !line.IsLatched; update++)
                play.Step(GameAction.Up, GameAction.Attack);
            Expect.Equal(!tasSync, line.IsLatched, $"TAS SYNC {tasSync}: the line holds the ceiling");
        }
    }
}
