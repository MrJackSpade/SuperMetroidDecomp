using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// What the giant Metroid tells her, and her room's lights, which it puts out and brings back.
/// </content>
public partial class MotherBrain
{
    // ---- What the giant Metroid tells her ----

    /// <summary>The Metroid has flown into her face: she stumbles back a step.</summary>
    internal virtual void StumbleFromBaby() => WalkBackward(Position.X.Whole - Values.StumbleBack, "really_fast");

    /// <summary>The Metroid has latched on and begun to drain her.</summary>
    internal virtual void BeDrainedByBaby()
    {
        LateStage = Late.Drained;
        _drain.ChangeTo(new TakenAback());
        _beamSounding = true;
        if (Values.RainbowBeamSound.Length > 0)
            Room.Sounds.Request(Values.RainbowBeamSound, channel: "beam", from: this);
    }

    /// <summary>The Metroid, hurt, has let go of Samus: she backs off for her last volley at it.</summary>
    internal virtual void PrepareForLastBabyAttack()
    {
        LateStage = Late.Reviving;
        _revival.ChangeTo(new PrepareForFinalBabyAttack());
    }

    /// <summary>The Metroid is coming at her: she fires her last volley at it.</summary>
    internal virtual void FireLastBabyAttack()
    {
        LateStage = Late.Reviving;
        _revival.ChangeTo(new ExecuteFinalBabyAttack());
    }

    /// <summary>The Metroid is dead and Samus has its gift: her last form's fight begins.</summary>
    internal virtual void BeginThirdPhase()
    {
        LateStage = Late.ThirdPhase;
        _third.ChangeTo(new RecoverMakeSomeDistance());
        _babyCalled = false;
        _baby = null;
    }

    /// <summary>Puts her room's lights out, by telling what changes her room (<see cref="ToldOfRoom"/>): the room's own pictures in the colours her data gives for it.</summary>
    internal virtual void PutLightsOut() => this.Tell(ToldOfRoom, "lights_out");

    /// <summary>How many steps her room's lights come back by.</summary>
    internal virtual int LightsBackSteps => _lightsBack.Count;

    /// <summary>Shows one step of her room's lights coming back, by telling what changes her room (<see cref="ToldOfRoom"/>); the last stays.</summary>
    /// <param name="step">The step, counted from none and less than <see cref="LightsBackSteps"/>.</param>
    internal virtual void ShowLightsBack(int step) => this.Tell(ToldOfRoom, _lightsBackWords[step]);
}
