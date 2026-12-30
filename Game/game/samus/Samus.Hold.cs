using Engine.Configuration;
using System.Collections.ObjectModel;
using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <content>The name of how she holds her weapon, and what is kept for it of a run and a fall.</content>
public partial class Samus
{
    /// <summary>Whether she runs with her arm held out: the attack was held in a run aiming level, and the run has aimed level since.</summary>
    private bool _runsArmOut;

    /// <summary>Whether a plain fall has reached that speed, and has been a plain fall since.</summary>
    private bool _fallsFast;

    /// <summary>
    /// The name of how she holds her weapon, for her looks and the heights her shots leave from: her aim's, or,
    /// aiming level, how her arm is held where that has pictures of its own. In a jump steering the way she faces it
    /// is "moving"; in a jump or a fall with the attack held, or once it has been held in a run, "arm_out"; in a
    /// plain fall that has reached its fast-fall speed, "fast". Seized, it is the grab's own.
    /// </summary>
    internal virtual string HoldName => State is GrabbedState grabbed
        ? grabbed.Hold
        : Aim != Aim.Forward
            ? Aim.Word()
            // Held, it is that of what she was doing as she was taken hold of.
            : (State is HeldState held ? held.Was : State) switch
            {
                JumpingState { Arm: AirArm.Forward } => "moving",
                JumpingState { Arm: AirArm.Out } or FallingState { Arm: AirArm.Out } => "arm_out",
                FallingState when _fallsFast => "fast",
                RunningState when _runsArmOut => "arm_out",
                _ => Aim.Word(),
            };

    /// <summary>
    /// Keeps whether she runs with her arm held out, as the cartridge's running poses do: the attack held with her
    /// aim level takes the pose up, and it is kept, whether or not the attack is still held, until the run ends or
    /// aims another way.
    /// </summary>
    protected virtual void KeepRunningArm()
    {
        _runsArmOut = State is RunningState && Aim == Aim.Forward && (_runsArmOut || IsShotHeld(Input));

        // A plain fall, her arm at rest and her aim level, takes up its fast-fall pictures once it falls fast enough
        // and keeps them while it stays a plain fall, as the cartridge's fall does once its animation has got there.
        _fallsFast = State is FallingState { Arm: AirArm.AtRest } && Aim == Aim.Forward && (_fallsFast || MovesUpOrDownAtLeast(Values.FastFallLookSpeed));
    }
}
