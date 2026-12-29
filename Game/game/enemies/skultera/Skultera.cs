using Engine.Actors;
using Engine.Actors.Components;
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

    /// <summary>What it is doing: swimming, or turning round, each a state of its own.</summary>
    private readonly StateMachine<Skultera> _doing;

    /// <summary>Makes it, swimming.</summary>
    public Skultera()
    {
        _doing = new StateMachine<Skultera>(this, new Swimming());
    }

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
    protected override void Behave() => _doing.Step();

    /// <summary>It swims the way it faces, bobbing, and turns from what stops it.</summary>
    private sealed class Swimming : State<Skultera>
    {
        /// <inheritdoc/>
        public override State<Skultera> Step(Skultera skultera)
        {
            if (skultera.GoAcross(skultera.Facing.Toward(Pixels.FromNumber(skultera.Speed))))
            {
                skultera.BeginTurn();
                return skultera._doing.Current;
            }

            int bob = skultera.Bob();
            if (skultera.GoDown(Pixels.FromWhole(bob - skultera._lastBob)))
                skultera.BeginTurn();
            else
                // Its wave steps on while it swims the way it set off, and back while it swims the other way.
                skultera._angle = Turns.Wrap(skultera._angle + (skultera.Facing == skultera._startFacing ? skultera.AngleStep : -skultera.AngleStep));
            skultera._lastBob = bob;
            return skultera._doing.Current;
        }
    }

    /// <summary>It turns round, and does not swim until its turning timeline says it has turned.</summary>
    private sealed class Turning : State<Skultera>
    {
        /// <inheritdoc/>
        public override State<Skultera> Step(Skultera skultera)
        {
            if (!skultera._turned)
                return this;
            skultera._doing.ChangeTo(new Swimming());
            skultera.Swim();
            return skultera._doing.Current;
        }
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
        _doing.ChangeTo(new Turning());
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
