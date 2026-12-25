using Engine.Actors;
using Engine.Collision;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Skultera: a fish that swims across the room, bobbing up and down in a wave, and turns round, taking a moment
/// over it, whenever anything is in its way.
/// </summary>
/// <remarks>
/// Its timelines are "swimming_left", "swimming_right", "turning_left" and "turning_right"; a turning timeline's cue
/// "turned" sets it swimming again.
/// </remarks>
[ModOverridable]
public partial class Skultera : Enemy
{
    /// <summary>How far it swims across each update, as a number of pixels.</summary>
    [Export]
    public virtual double Speed { get; set; } = 1;

    /// <summary>How far above and below its line it bobs, in pixels.</summary>
    [Export]
    public virtual int Radius { get; set; } = 16;

    /// <summary>How many angle steps, of 256 to a full bob, it advances each update.</summary>
    [Export]
    public virtual int AngleStep { get; set; } = 2;

    /// <summary>Where in its bob it is, in 256ths of a full one.</summary>
    private int _angle;

    /// <summary>How far below its line the wave put it on its last update of swimming, in pixels, which the next move down is measured from.</summary>
    private int _lastBob;

    /// <summary>Whether it is turning round, and does not swim.</summary>
    private bool _turning;

    /// <summary>Whether its turning timeline has given the cue "turned" since the turn began.</summary>
    private bool _turned;

    /// <summary>The way it swam first, in which its bob steps on and not back.</summary>
    private Facing _startFacing;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _startFacing = Facing;
        _lastBob = Bob();
        Swim(restart: false);
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue == "turned")
            _turned = true;
        else
            base.OnCue(cue);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (_turning)
        {
            if (!_turned)
                return;
            _turning = false;
            Swim();
            return;
        }

        if (GoAcross(Facing.Toward(Pixels.FromNumber(Speed))))
        {
            BeginTurn();
            return;
        }

        int bob = Bob();
        if (GoDown(Pixels.FromWhole(bob - _lastBob)))
            BeginTurn();
        else
            // Its wave steps on while it swims the way it set off, and back while it swims the other way.
            _angle = Turns.Wrap(_angle + (Facing == _startFacing ? AngleStep : -AngleStep));
        _lastBob = bob;
    }

    /// <summary>How far below its line the wave puts it now, in whole pixels: the cartridge's short product a half turn on.</summary>
    /// <returns>How far down, less than nothing for up.</returns>
    protected virtual int Bob() => CartridgeAngles.CircleSine(_angle + Turns.PerTurn / 2, Radius).Whole;

    /// <summary>
    /// Sets it swimming the way it faces, standing in front of Samus swimming left and far behind her swimming right.
    /// It keeps that standing through a turn, until it swims again.
    /// </summary>
    /// <param name="restart">Whether its timeline begins again even where it is the one showing; it does when not given.</param>
    protected virtual void Swim(bool restart = true)
    {
        Standing = Facing == Facing.Left ? Standing.InFront : Standing.FarBehind;
        Play(Facing == Facing.Left ? "swimming_left" : "swimming_right", restart);
    }

    /// <summary>Starts it turning to swim the other way.</summary>
    protected virtual void BeginTurn()
    {
        _turning = true;
        _turned = false;
        Facing = Facing.Opposite();
        Play(Facing == Facing.Left ? "turning_left" : "turning_right", restart: true);
    }

    /// <summary>Moves it across by <paramref name="distance"/>, sloped ground no part of the move; returns whether a wall stopped it.</summary>
    /// <param name="distance">How far, in pixels; less than nothing for leftward.</param>
    /// <returns>True where a wall stopped it.</returns>
    protected virtual bool GoAcross(Pixels distance) => MoveAcrossBy(distance).Blocked;

    /// <summary>Moves it down by <paramref name="distance"/>, upward when less than nothing; returns whether something stopped it.</summary>
    /// <param name="distance">How far, in pixels; less than nothing for upward.</param>
    /// <returns>True where something stopped it.</returns>
    protected virtual bool GoDown(Pixels distance) => MoveDownBy(distance).Blocked;
}
