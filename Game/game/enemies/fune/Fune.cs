using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Fune or a Namihe: a stone face in a wall that spits a fireball straight out across the room. A Fune spits on a
/// steady beat; a Namihe spits whenever Samus is level with it.
/// </summary>
/// <remarks>
/// Its timelines are "idle_left", "idle_right", "active_left" and "active_right". The cue "fire" of the active ones
/// lets the fireball go and "done" ends the spit. Its shot is "fireball".
/// </remarks>
[ModOverridable]
public partial class Fune : Enemy
{
    /// <inheritdoc/>
    public override FuneValues Values => (FuneValues)base.Values;

    /// <inheritdoc/>
    protected override FuneValues NewValues() => new();

    /// <summary>How many updates pass between its spits. None, and it waits for Samus to come level instead.</summary>
    [Export]
    public virtual int CooldownUpdates { get; set; }

    /// <summary>How near Samus's height must be to its own, in pixels, for one that waits for her to spit.</summary>
    [Export]
    public virtual int LevelDistance { get; set; }

    /// <summary>How fast its fireball flies, as a number of pixels an update.</summary>
    [Export]
    public virtual double LaunchSpeed { get; set; } = 2;

    /// <summary>For one that spits on a beat: the updates left before its next spit, which count only while it is not spitting.</summary>
    private Countdown _cooldown;

    /// <summary>Whether a spit is under way: from its start until its timeline's cue "done".</summary>
    private bool _spitting;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _cooldown = Countdown.Of(Math.Max(1, CooldownUpdates));
        Play(Named("idle"));
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue == "fire")
        {
            Fire("fireball", Position + PixelOffset.FromWhole(0, Values.MouthDrop), new PixelVelocity(Facing.Toward(Pixels.FromNumber(LaunchSpeed)), Pixels.Zero));
        }
        else if (cue == "done")
        {
            _spitting = false;
            Play(Named("idle"), restart: true);
        }
        else
            base.OnCue(cue);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (_spitting)
            return;
        if (CooldownUpdates > 0)
        {
            _cooldown = _cooldown.Stepped();
            if (_cooldown.IsRunning)
                return;
            _cooldown = Countdown.Of(Math.Max(1, CooldownUpdates));
        }
        else if (!PlayerWithinDown(LevelDistance))
        {
            return;
        }

        _spitting = true;
        Play(Named("active"), restart: true);
    }

    /// <summary>The name of one of its timelines for the way it faces.</summary>
    /// <param name="timeline">The timeline's name, without the way it faces.</param>
    /// <returns>The name with the way it faces.</returns>
    protected virtual string Named(string timeline) => Facing.Sided(timeline);
}
