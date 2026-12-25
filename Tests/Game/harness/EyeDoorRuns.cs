using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Enemies;

namespace Game.Tests;

/// <summary>Eye doors made to spit and destroyed, for the checks of the game's own and of a mod's.</summary>
internal static class EyeDoorRuns
{
    /// <summary>The most updates any one step of a check may take before it is taken to have failed.</summary>
    private const int Most = 200;

    /// <summary>
    /// Has her stand before Kraid's eye door until its eye spits, then takes her out of its way and destroys the eye
    /// once the spit flies: the updates it went on moving once the eye was struck, and whether it stopped within
    /// the three updates after.
    /// </summary>
    /// <param name="mod">The mod she plays with; null for the game alone.</param>
    internal static (int FlownOn, bool BurstAtOnce) KillAnEyeDoorUnderItsSpit(ProjectMod? mod)
    {
        using GlitchPlay play = new("rooms/brinstar/kraid_eye_door.room", PixelPosition.FromWhole(400, 400), Facing.Right,
            projectMods: mod is null ? null : [mod], tasSync: false);
        Samus samus = play.Samus;
        EyeDoorEye eye = play.Room.FindChildren("*", owned: false).OfType<EyeDoorEye>().Single();
        EyeDoorSpit? spit = null;
        PixelPosition last = default;
        for (int update = 0; update < 20 * Most; update++)
        {
            play.Step();
            spit ??= play.Room.FindChildren("*", owned: false).OfType<EyeDoorSpit>().FirstOrDefault(each => !each.HasEnded);
            if (spit is null)
                continue;
            if (spit.Position != last && last != default)
                break;
            last = spit.Position;
        }

        Expect.True(spit is not null && spit.Position != last, $"the eye spits and its spit flies (mod {mod?.Id ?? "none"})");
        // Out of its way, so it meets no one: it flies on at where she stood.
        samus.Position = PixelPosition.FromWhole(64, 400);
        Engine.Collision.Collider body = eye.FindChildren("*", owned: false).OfType<Engine.Collision.Collider>().First();
        Expect.Equal(Engine.World.HitResult.Hurt, eye.TakeHit(new Hit(300, HitSide.Player, new HitKind(HitKinds.SuperMissile)), body), $"a super missile strikes the eye (mod {mod?.Id ?? "none"})");
        int moving = 0;
        bool burst = false;
        for (int update = 0; update < Most && spit!.IsInsideTree() && !spit.HasEnded; update++)
        {
            last = spit.Position;
            play.Step();
            if (spit.Position == last)
            {
                // The eye takes the strike in its own turn, and the spit stops moving on the update after it bursts.
                burst = update < 3;
                break;
            }

            moving++;
        }

        Expect.True(eye.IsDestroyed, $"the eye is destroyed (mod {mod?.Id ?? "none"})");
        return (moving, burst);
    }
}
