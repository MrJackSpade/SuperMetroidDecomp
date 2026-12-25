using Engine.Tests;

namespace Game.Tests.Glitches;

/// <summary>An eye door's spit once the eye that spat it is destroyed.</summary>
public sealed class EyeDoorSpitChecks
{
    /// <summary>
    /// An eye door's spit flies on once its eye is destroyed, until it meets terrain, as the cartridge's does: its
    /// handler writes the burst to another shot's place ($86:B6B9).
    /// </summary>
    [Check]
    public void AnEyeDoorsSpitFliesOnOnceItsEyeIsDestroyed()
    {
        (int flownOn, bool burstAtOnce) = EyeDoorRuns.KillAnEyeDoorUnderItsSpit(mod: null);
        Expect.True(!burstAtOnce, "the spit goes on as its eye is destroyed");
        Expect.True(flownOn >= 10, $"the spit flies on {flownOn} updates once its eye is destroyed");
    }
}
