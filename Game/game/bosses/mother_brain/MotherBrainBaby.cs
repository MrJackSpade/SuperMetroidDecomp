using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The giant Metroid that comes to Samus's aid against Mother Brain. It swoops in as her last beam fires, latches
/// onto her head and drains her until she stands lifeless; then it flies to Samus and gives her energy back. When
/// Mother Brain wakes and fires on them it shields Samus until it can take no more, lets go, and charges; her last
/// volley kills it. As it falls Samus takes in what it leaves her, the hyper beam.
/// </summary>
/// <remarks>
/// It plays the timelines "idle_pulse", "draining_mother_brain" and "taking_fatal_blow". Mother Brain makes it and
/// tells it whose fight it has come to.
/// </remarks>
[ModOverridable]
public partial class MotherBrainBaby : Enemy
{
    /// <inheritdoc/>
    public override MotherBrainBabyValues Values => (MotherBrainBabyValues)base.Values;

    /// <inheritdoc/>
    protected override MotherBrainBabyValues NewValues() => new();

    /// <summary>A plasma beam stops on it, as the cartridge's does: it is one of the few a beam does not pass through.</summary>
    /// <param name="hit">The shot's hit; one that is a beam is stopped.</param>
    /// <param name="part">The part of it the shot met, which makes no difference.</param>
    public override bool Stops(Hit hit, Collider part) => hit.Carries(new HitKind(Game.Data.HitKinds.Beam));

    /// <summary>The music that plays once it is dead, by name.</summary>
    [Export]
    public virtual string SamusThemeMusic { get; set; } = "";

    /// <summary>Where it comes in, in the room's pixels.</summary>
    [Export]
    public virtual Vector2I ArrivalPlace { get; set; }

    /// <summary>Where it bursts as it dies, from its own place, taken in turn (<see cref="MotherBrainBabyValues.DeathScatter"/>); none until its data is read.</summary>
    private readonly List<PixelOffset> _deathScatter = [];

    /// <summary>Where it sits on Mother Brain's head, from the head's place (<see cref="MotherBrainBabyValues.OnHerHead"/>).</summary>
    private PixelOffset _onHerHead;

    /// <summary>Where it sits on Samus, from her place (<see cref="MotherBrainBabyValues.OnSamus"/>).</summary>
    private PixelOffset _onSamus;

    /// <summary>The Mother Brain whose fight it has come to; null until it is told.</summary>
    private MotherBrain? _mother;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrainBaby> _phase;

    /// <summary>Whether the step of its stage asked for the next to be played on this update too.</summary>
    private bool _again;

    /// <summary>Where Mother Brain's head was as this update began.</summary>
    private PixelPosition _motherHead;

    /// <summary>How many more updates it goes on with what it is doing, where that has a length.</summary>
    private int _timer;

    /// <summary>How much more of Mother Brain's rings it can take before it lets go of Samus, and later before it dies.</summary>
    private int _energyLeft;

    /// <summary>The number in <see cref="MotherBrainBabyValues.Route"/> of the place it is making for on its way to Samus.</summary>
    private int _leg;

    /// <summary>How fast it swoops as it comes in, along its heading.</summary>
    private Pixels _speed;

    /// <summary>The way it swoops as it comes in, in 256ths of a 256th of a turn from straight down toward the right.</summary>
    private int _heading;

    /// <summary>How many more updates a ring that struck it shakes it.</summary>
    private int _ringShake;

    /// <summary>How many rings have struck it since it last cried out.</summary>
    private int _pendingCries;

    /// <summary>Where it was as the last ring killed it, which it shakes about.</summary>
    private PixelPosition _struckAt;

    /// <summary>The step of its fade to black that comes next.</summary>
    private int _fadeStep;

    /// <summary>How many more updates until that step.</summary>
    private int _fadeWait;
    /// <summary>What sets off the blasts of its death, one every few updates at each place about it in turn.</summary>
    /// <remarks>Until its values are read it is one with no places, which sets nothing off; the one its values give takes its place.</remarks>
    private Emitter<PixelOffset> _blasts = new(1, []);

    /// <summary>How many steps of the room's lights' coming back have been shown.</summary>
    private int _lightsShown;

    /// <summary>Makes it, in the first of its stages.</summary>
    public MotherBrainBaby()
    {
        _phase = new StateMachine<MotherBrainBaby>(this, new DashOntoScreen());
        _samusGlow = new StateMachine<MotherBrainBaby>(this, new None());
    }

    /// <summary>Whether it can take no more of Mother Brain's rings.</summary>
    public virtual bool IsSpent => _energyLeft == 0;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _arrived = Engine.Ui.ColourChange.From(Values.Colours.Arrived);
        _fade.Clear();
        _fade.AddRange(Values.Colours.Fade.Select(Engine.Ui.ColourChange.From));
        _deathScatter.Clear();
        _deathScatter.AddRange(Values.DeathScatter.Select(at => PixelOffset.FromWhole(at.X, at.Y)));
        _blasts = new Emitter<PixelOffset>(Values.DeathBlastEvery, _deathScatter);
        _onHerHead = PixelOffset.FromWhole(Values.OnHerHead.X, Values.OnHerHead.Y);
        _onSamus = PixelOffset.FromWhole(Values.OnSamus.X, Values.OnSamus.Y);
    }

    /// <summary>Says whose fight it has come to.</summary>
    /// <param name="mother">The Mother Brain it drains, told as she makes it.</param>
    public virtual void ComeFor(MotherBrain mother) => _mother = mother;

    /// <summary>Whether it is in the way of something filling <paramref name="area"/>.</summary>
    /// <param name="area">What the thing takes up of the room, in pixels.</param>
    /// <returns>True where the two overlap.</returns>
    public virtual bool Covers(PixelRect area)
    {
        // As the cartridge measures the two: every pixel nearer its place than its reach, across and down each by itself,
        // and the area as half its size each way from its middle with the middle's own pixel, a half of an odd size being
        // its whole pixels.
        var reach = new PixelRect(Position.X.Whole - Values.Reach + 1, Position.Y.Whole - Values.Reach + 1, Values.Reach * 2 - 1, Values.Reach * 2 - 1);
        var measured = new PixelRect(area.Left, area.Top, area.Width / 2 * 2 + 1, area.Height / 2 * 2 + 1);
        return reach.Overlaps(measured);
    }

    /// <summary>Takes one of Mother Brain's rings.</summary>
    /// <param name="damage">What the ring would take from Samus, taken from what it can still bear.</param>
    public virtual void TakeRing(int damage)
    {
        if (_energyLeft == 0)
            return;
        _pendingCries++;
        _ringShake = Values.RingShakeUpdates;
        FlashFor(Values.RingFlashUpdates);
        _energyLeft = Math.Max(0, _energyLeft - damage);
    }

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part) => HitResult.Absorbed;

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        // It does Samus no harm.
    }

    /// <summary>
    /// Puts it at the whole pixels of <paramref name="at"/>, keeping the parts of a pixel it had, as the cartridge places
    /// it where it holds on: on her head, on Samus, and where it was struck. The parts it kept tell once it flies again.
    /// </summary>
    /// <param name="at">The place in the room.</param>
    protected virtual void PlaceAt(PixelPosition at) => Position = new PixelPosition(Position.X.WithWhole(at.X.Whole), Position.Y.WithWhole(at.Y.Whole));

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        // It takes the first free enemy place, which is given only its whole pixels: the part of a pixel down that the
        // last pipe of her fall left there is its own as it arrives, and decides the update it reaches her brain on.
        Position = new PixelPosition(
            Pixels.FromWhole(ArrivalPlace.X), Pixels.FromParts(ArrivalPlace.Y, _mother?.PartOfAPixelLeftInFirstPlace ?? 0));
        Velocity = PixelVelocity.Zero;
        _energyLeft = Values.ShieldingHealth;
        _timer = Values.ArrivalWaitUpdates;
        _phase.ChangeTo(new DashOntoScreen());
        (_fadeStep, _fadeWait) = (0, 1);
        _blasts.Begin();
        (_fadeShown, _coloursChanged) = (null, true);
        Play("idle_pulse");
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        ShowOwnColours();
        MotherBrain mother = _mother is { } known && IsInstanceValid(known)
            ? known
            : throw new InvalidOperationException("The giant Metroid of Mother Brain's fight has not been told whose fight it is.");
        Player samus = Room.Player;
        PixelPosition head = mother.HeadPosition;

        if (_pendingCries != 0 && _phase.Current is HealSamus or ShieldSamus)
        {
            _pendingCries = 0;
            Sound(Values.CrySound);
        }

        // Once it touches her it closes the last of the way and settles on her.
        if (_phase.Current is LatchOntoSamus && Touches(samus) && CloseOn(samus.Position + _onSamus, Values.GentleKick))
        {
            Velocity = PixelVelocity.Zero;
            _phase.ChangeTo(new HealSamus());
        }

        while (StepPhase(mother, samus, head))
        {
        }

        if (IsDead)
            return;
        Position += Velocity.OverOneUpdate;
        if (_ringShake > 0)
            _ringShake--;
    }

    /// <summary>Plays one step of what it is doing. Returns whether the next step is to be played at once.</summary>
    /// <param name="mother">The Mother Brain it has come for, told what it does to her.</param>
    /// <param name="samus">The player it heals and shields.</param>
    /// <param name="head">Where Mother Brain's head is as this update begins.</param>
    /// <returns>True where the next step is played on this update too.</returns>
    protected virtual bool StepPhase(MotherBrain mother, Player samus, PixelPosition head)
    {
        _motherHead = head;
        _phase.Step();
        return _again;
    }

    /// <summary>
    /// Puts a drained Samus in a pose; one who had got up is drained again, the cartridge setting only her pose: what
    /// she was doing goes on moving her beneath it.
    /// </summary>
    /// <param name="samus">Samus, drained already or up again, who is left drained.</param>
    /// <param name="pose">The pose of a drained Samus they are put in.</param>
    protected virtual void PutSamus(Player samus, DrainedState.Pose pose)
    {
        ((IDrained)samus).BeDrainedIn(pose);
    }

    /// <summary>Whether it touches Samus. One who has just been hurt it cannot touch.</summary>
    /// <param name="samus">Samus, whose body's rectangle is measured from her middle against its reach.</param>
    /// <returns>True while it touches her.</returns>
    protected virtual bool Touches(Player samus)
    {
        if (samus.IsInvincible)
            return false;
        // The cartridge measures from the whole pixel it is on to the whole pixel she is on: her body, which lies
        // evenly about her place, against its reach each way from its middle.
        int reach = Values.Reach;
        return samus.BodyRect.Overlaps(new PixelRect(Position.X.Whole - reach, Position.Y.Whole - reach, reach * 2, reach * 2));
    }

    /// <summary>
    /// Leaves an effect, if it is named: its dust and its blasts, each one of the enemies' shots on the cartridge, which
    /// holds one of the room's places while it plays and is not made with none free. It is gone on an update of its own
    /// that finds it outside the view, as the cartridge's dust and blasts are.
    /// </summary>
    /// <param name="effect">The data file of the effect's timeline; empty for nothing to be left.</param>
    /// <param name="at">Where in the room it is left.</param>
    protected virtual void Leave(string effect, PixelPosition at)
    {
        if (effect.Length > 0)
            Compatibility.EnemyEffects.Leave(Room, effect, at);
    }
}
