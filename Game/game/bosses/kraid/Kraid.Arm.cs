using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Its arm: its swing, where it is, and whether it hurts and stops shots.
/// </content>
public partial class Kraid
{
    /// <summary>How the swing of its arm stands: not a plain swing, a plain swing not yet at its pause, or one past it.</summary>
    protected internal enum Swing
    {
        /// <summary>Its arm plays something other than its plain swing.</summary>
        Away,

        /// <summary>Its plain swing has yet to reach its pause, and holds a lunge back.</summary>
        BeforePause,

        /// <summary>Its plain swing has reached its pause and not begun again.</summary>
        PastPause,
    }

    /// <summary>Where its arm's pieces are for each of its arm's pictures; null until its values are read.</summary>
    private ColliderPoses? _armPoses;

    /// <summary>How the swing of its arm stands.</summary>
    private Swing _swing;

    /// <summary>Whether its arm neither hurts nor stops shots, as while it grows.</summary>
    private bool _armHarmless;

    /// <summary>Where its arm is.</summary>
    public virtual PixelPosition ArmPosition => Position + PixelOffset.FromWhole(Values.ArmPlace.X + _armLag.X, Values.ArmPlace.Y + _armLag.Y);

    /// <summary>How far its arm stands from where it is now: back where it stood before its foot's stride on this update (<see cref="PlaceBeforeStride"/>).</summary>
    private Vector2I _armLag;

    /// <summary>Whether the pieces of its arm stop shots at the moment.</summary>
    protected virtual bool ArmTakesShots => !IsFinished && !_armHarmless;

    /// <summary>Whether a part is one of the pieces of its arm that shots meet.</summary>
    /// <param name="part">Any collider of its own, told by its name.</param>
    /// <returns>True for a piece of its arm.</returns>
    protected virtual bool IsArmShield(Collider part) => part.Name.ToString().StartsWith(ArmShield, StringComparison.Ordinal);

    /// <summary>The name of the pieces of its arm that shots meet, before their number.</summary>
    private const string ArmShield = "ArmShield";

    /// <summary>Its arm's poses.</summary>
    protected virtual ColliderPoses ArmPoses => _armPoses ?? throw new InvalidOperationException("Kraid's data has not been read.");

    /// <summary>Whether the cue of its arm's being acted on has slowed its swing on this step.</summary>
    private bool _armSlowedNow;
}
