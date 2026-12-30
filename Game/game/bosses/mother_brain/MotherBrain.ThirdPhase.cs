using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Mother Brain's last form and her death. Come back to life, she inches forward spitting rings and bombs; each
/// shot of the hyper beam costs her ground, and one she cannot afford throws her head back and drives her off. With
/// her health gone she backs away bursting, stumbles forward, and her body fades from under her brain, which
/// drops, greys, tips over and crumbles to dust. Then the alarm: the room shakes, the way out is blown open, and
/// the countdown begins.
/// </summary>
/// <remarks>
/// Her brain plays "bomb_phase3", "four_onion_rings_phase3", "hyper_beam_recoil", "dying_drool", "decapitated" and
/// "corpse" here. Her data gives "death_explosions", groups of four places from her body where she bursts;
/// "escape_door_dust", the places of the dust at the way out; "escape_door_fragments", the pieces thrown from it,
/// each with how far "down" from the door it starts and its "rise"; and "escape_door_change", the change to the
/// terrain that opens it, which she keeps and does not play: what she tells of her room (<see cref="ToldOfRoom"/>) lays the way out's patch at the terrain's own turn of the update she blows the door up on. As the alarm starts she tells what listens "escape" and what writes the warning out to "start"; once
/// that has done, or she is told "escape_text_done", she starts the escape's countdown.
/// </remarks>
public partial class MotherBrain : ITriggerTarget, Engine.Core.ITakes<Escape>
{
    /// <summary>The session's escape's countdown, handed as this is made.</summary>
    private Escape _escape = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Escape>.Take(Escape service) => _escape = service;

    /// <summary>The music of the escape, by name.</summary>
    [Export]
    public virtual string EscapeMusic { get; set; } = "";

    /// <summary>Where the way out is, in the room's pixels.</summary>
    [Export]
    public virtual Vector2I EscapeDoorPlace { get; set; }

    /// <summary>The step of her death she is at, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _death;

    /// <summary>How many more updates until she next bursts, or the way out does.</summary>
    private int _burstWait = 1;

    /// <summary>Takes what her values give of her death and of the way out.</summary>
    /// <exception cref="InvalidDataException">A group of the places she bursts at is not four.</exception>
    protected virtual void ReadDeathValues()
    {
        _deathExplosions.Clear();
        _deathExplosions.AddRange(Values.DeathExplosions.Select(group =>
            group.Select(place => PixelOffset.FromWhole(place.X, place.Y)).ToArray()));
        if (_deathExplosions.Any(group => group.Length != 4))
            throw new InvalidDataException("Mother Brain's data gives a group of \"death_explosions\" that is not four places.");
        _escapeDoorDust.Clear();
        _escapeDoorDust.AddRange(Values.EscapeDoorDust.Select(place => PixelPosition.FromWhole(place.X, place.Y)));
        _doorFragments.Clear();
        _doorFragments.AddRange(Values.EscapeDoorFragments.Select(piece => new DoorFragment(piece.Down, piece.Rise)));
        _escapeDoorChange = PatchSequence.From(Values.EscapeDoorChange);
    }

    /// <summary>Told a word by a trigger of the room, a rule or another thing of it.</summary>
    /// <param name="what">The word; one she does not know is an error.</param>
    public virtual void Triggered(string what)
    {
        if (what == "escape_text_done")
            _escapeTextDone = true;
        else
            throw new InvalidOperationException($"Mother Brain was told \"{what}\", which she does not know.");
    }
}
