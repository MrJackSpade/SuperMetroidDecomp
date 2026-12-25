using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.World;

namespace Game.Tests.Mods.Redux;

/// <summary>
/// Super Metroid Redux's Ceres Ridley cutscene change (#4806) as an option of the project's mod <c>redux</c>, CERES
/// GETAWAY: Ridley flying off from Ceres passes Samus by, as Redux branches past the throw ($A6:AAD7, <c>BRA</c> for
/// the cartridge's <c>BNE</c>).
/// </summary>
public sealed class ReduxCeresGetawayChecks
{
    /// <summary>The most updates the getaway's flight may take before the check is taken to have failed.</summary>
    private const int Most = 200;

    /// <summary>
    /// Without the option, Ridley throws Samus aside as he flies off, as the cartridge's does on the flight's 104th
    /// update ($A6:AAD9, <c>JSL $90:E119</c>); with it she is never thrown.
    /// </summary>
    [Check]
    public void RidleyThrowsSamusAsideOnlyWithoutTheOption()
    {
        Expect.True(EverThrown(new ProjectMod("redux")), "without the option Ridley throws her aside as he flies off");
        Expect.False(EverThrown(new ProjectMod("redux", "ceres_getaway")), "with the option he passes her by");
    }

    /// <summary>Whether Samus is thrown aside through Ridley's getaway, with <paramref name="mod"/> laid.</summary>
    private static bool EverThrown(ProjectMod mod)
    {
        using var play = new GlitchPlay("rooms/ceres/ceres_ridley.room", PixelPosition.FromWhole(60, 171), Facing.Right,
            projectMods: [mod], tasSync: false);
        play.Step();
        (play.Room.FindChild("Getaway", true, false) as RoomSequence
            ?? throw new CheckFailedException("The room has no getaway.")).Start();
        for (int update = 0; update < Most; update++)
        {
            play.Step();
            if (play.Samus.State is ShovedState)
                return true;
        }

        return false;
    }
}
