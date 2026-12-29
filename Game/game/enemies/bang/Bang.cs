using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Mods;
using Engine.Shared;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Bang: a floating orb, a red core in a blue shell, that waits a moment, takes aim at Samus and drifts toward where she
/// was, gathering speed; once she is well off its line it stops and aims again. Nothing in the room stops it, and no shot
/// or bomb hurts it: each is spent on it, knocks it away and sets it growing, and once it has grown through its five sizes
/// it bursts. The cartridge has it and places it in no room, and neither does this game: it is here for mods to place (#5472).
/// </summary>
/// <remarks>
/// It goes through ten stages, by turns idling at a size and growing from it, the last of them the growing it bursts from.
/// Its core shows its own timelines, "core_idling_0" and "core_growing_0" to "core_idling_4" and "core_growing_4", each
/// growing's last cue being "grown". Its shell is a part of the same timelines named for the shell, and the electricity
/// about it through its last two growings one of "no_electricity" and "electricity". On the cartridge the three are linked
/// enemies: the electricity takes its turn before the core and so shows the core's stage a turn late, and the shell after.
/// <para>As it bursts it fires one charged shot of the beams Samus has on, the way she is then, in one of eight ways, with
/// all the damage the shots that made it grow brought it ($A3:BBEB). The shot is hers in every way, and holds one of her
/// shots' places; it is turned on her, and hurts her as a shot a Reflec has turned does (<c>Samus.MeetOwnShots</c>). It
/// sounds as her charged shot does for the plain beam, Wave, Ice and the two together; with the Spazer or Plasma the
/// cartridge's table for it is one entry short, so each sounds as the next combination's does and the last of them,
/// Plasma with Ice and Wave, not at all. That is kept.</para>
/// </remarks>
[ModOverridable]
public partial class Bang : Enemy
{
    /// <summary>The names of its parts beside its core, which are those of the visuals they are shown on.</summary>
    private const string Shell = "Shell", Electricity = "Electricity";

    /// <summary>The last of its stages, counted from 0: growing at its largest size, after which it bursts.</summary>
    private const int LastStage = 9;

    /// <summary>The first stage it has electricity about it as it grows.</summary>
    private const int FirstElectricStage = 7;

    /// <inheritdoc/>
    public override BangValues Values => (BangValues)base.Values;

    /// <inheritdoc/>
    protected override BangValues NewValues() => new();

    /// <summary>Whether it goes after Samus, and is knocked away by her shots. One that does not stays where it is placed.</summary>
    [Export]
    public virtual bool Chases { get; set; } = true;

    /// <summary>How many updates pass between one gain of speed and the next.</summary>
    [Export]
    public virtual int AccelerationInterval { get; set; } = 5;

    /// <summary>How many updates pass between one loss of speed and the next.</summary>
    [Export]
    public virtual int DecelerationInterval { get; set; } = 2;

    /// <summary>The speed at which it stops gathering more, as a number of pixels, of which it goes nearly half.</summary>
    [Export]
    public virtual double MaximumSpeed { get; set; } = 3.99609375;

    /// <summary>How it is moving, each stage of it a state of its own.</summary>
    private readonly StateMachine<Bang> _doing;

    /// <summary>A Bang, floating still.</summary>
    public Bang() => _doing = new StateMachine<Bang>(this, new Waiting());

    /// <summary>The updates it goes on waiting. A knock leaves the count where it stands.</summary>
    private Countdown _wait;

    /// <summary>The updates until its speed next changes, one count for gaining and for losing it.</summary>
    private Countdown _interval;

    /// <summary>The line it drifts along, in 256ths of a turn: 0 straight right and a quarter turn straight down.</summary>
    private int _angle;

    /// <summary>Its speed, in pixels an update, of which it drifts at nearly half; and what that next grows or lessens by.</summary>
    private Pixels _speed, _gain;

    /// <summary>Its stage, from 0: idling at a size where it is even, growing from that size where it is odd.</summary>
    private int _stage;

    /// <summary>The damage of every hit that has made it grow, which the shot it bursts with gives back.</summary>
    private int _dealt;

    /// <summary>How near Samus must be along one axis, in pixels, for its shot to fly straight along the other.</summary>
    private const int StraightWithin = 32;

    /// <summary>Its stage as its last turn left it, which is what its electricity goes by.</summary>
    private int _stageLastTurn;

    /// <summary>The stages its shell and its electricity show, none before they show any.</summary>
    private int _shellStage = -1, _electricityStage = -1;

    /// <summary>Whether its core has played a growing to its end, for its next turn to act on.</summary>
    private bool _grown;

    /// <summary>Whether its core is to be shown in the colours of Samus's beams on this turn, and whether it is shown in them.</summary>
    private bool _inBeamColours, _showsBeamColours;

    /// <summary>Whether it grows in a stage, or idles.</summary>
    /// <param name="stage">The stage, from 0.</param>
    /// <returns>True for a stage it grows in.</returns>
    protected virtual bool Grows(int stage) => stage % 2 != 0;

    /// <summary>The timeline of its core or of its shell in a stage.</summary>
    /// <param name="part">"core" or "shell".</param>
    /// <param name="stage">The stage, from 0.</param>
    /// <returns>The timeline's name.</returns>
    protected virtual string TimelineOf(string part, int stage) => $"{part}_{(Grows(stage) ? "growing" : "idling")}_{stage / 2}";

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _wait = Countdown.Of(Values.WaitUpdates);
        _interval = Countdown.Of(AccelerationInterval);
        Play(TimelineOf("core", _stage));
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue == "grown")
            _grown = true;
        else
            base.OnCue(cue);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (Chases)
            Move();

        // Its colours go by the stage it comes to this point in, so on the turn it has grown, and goes on to idle at the
        // next size, it still shows her beams' for that one update, as the cartridge's does.
        _inBeamColours = Grows(_stage);
        if (!_grown)
            return;
        _grown = false;
        if (_stage == LastStage)
            Burst();
        else
            Enter(_stage + 1);
    }

    /// <summary>Goes on to another stage, its core's timeline of it from its start.</summary>
    /// <param name="stage">The stage, from 0.</param>
    protected virtual void Enter(int stage)
    {
        _stage = stage;
        Play(TimelineOf("core", stage), restart: true);
    }

    /// <summary>
    /// Dies: in its death's own burst, or, with as many of Samus's shots out as may be, in the other. The cartridge finds
    /// then that it has no place for the shot it would fire, and the burst it names is that of an enemy her touch kills.
    /// </summary>
    protected virtual void Burst()
    {
        Weapons weapons = Room.Player.Weapons;
        string pool = weapons.Named(Arsenal.Beam).Pool;
        if (weapons.PlacesCounted(pool) >= weapons.PlacesIn(pool))
        {
            Die(Values.DeathWithShotsFull);
            return;
        }

        FireBack();
        Die();
    }

    /// <summary>The beams by the place each has in the cartridge's number for the beams Samus has on: 1, 2, 4 and 8.</summary>
    private static readonly string[] Beams = [Abilities.WaveShots, Abilities.IceShots, Abilities.SpazerShots, Abilities.PlasmaShots];

    /// <summary>The first number of the beams on that its table of sounds has wrong, and the last it has at all.</summary>
    private const int FirstMissounded = 4, LastSounded = 10;

    /// <summary>
    /// Fires the charged shot of the beams Samus has on from its middle, toward her as she stands: level where she is
    /// within <see cref="StraightWithin"/> pixels of its height, else straight up or down where she is within as many
    /// of its column, else along the diagonal; one neither left nor right of it, or neither above nor below, counts as
    /// right and as below.
    /// </summary>
    protected virtual void FireBack()
    {
        Player samus = Room.Player;
        WeaponStats beam = samus.Weapons.Named(Arsenal.Beam);
        int right = samus.Position.X.Whole - Position.X.Whole, below = samus.Position.Y.Whole - Position.Y.Whole;
        int across = right < 0 ? -1 : 1, down = below < 0 ? -1 : 1;
        if (Math.Abs(below) < StraightWithin)
            down = 0;
        else if (Math.Abs(right) < StraightWithin)
            across = 0;

        // Her beams as they are on, charged whether or not she has the Charge Beam on.
        bool On(string name) => name == Abilities.ChargeShots || samus.Inventory.Can(name);
        Projectile shot = samus.Weapons.LaunchFrom(
            samus, beam, On, charged: true, PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole), across, down, _dealt);
        shot.TurnOnLauncher(Room);

        int beams = 0;
        for (int place = 0; place < Beams.Length; place++)
            beams |= samus.Inventory.Can(Beams[place]) ? 1 << place : 0;
        if (beams > LastSounded)
            return;
        int sounded = beams < FirstMissounded ? beams : beams + 1;
        string sound = beam.SoundFor(name => name == Abilities.ChargeShots || (Array.IndexOf(Beams, name) is >= 0 and var place && (sounded & (1 << place)) != 0), charged: true);
        if (sound.Length > 0)
            Sound(sound);
    }

    /// <summary>Plays one update of its moving about.</summary>
    protected virtual void Move() => _doing.Step();

    /// <summary>It floats still for a moment.</summary>
    private sealed class Waiting : State<Bang>
    {
        /// <inheritdoc/>
        public override State<Bang> Step(Bang bang)
        {
            bang._wait = bang._wait.Stepped();
            if (bang._wait.IsRunning)
                return this;
            bang._wait = Countdown.Of(bang.Values.WaitUpdates);
            return new Aiming();
        }
    }

    /// <summary>It takes its line toward Samus.</summary>
    private sealed class Aiming : State<Bang>
    {
        /// <inheritdoc/>
        public override State<Bang> Step(Bang bang)
        {
            bang._angle = CartridgeDrift.AngleToward(bang.Position, bang.Target);
            (bang._speed, bang._gain) = (Pixels.Zero, Pixels.Zero);
            return new Gathering();
        }
    }

    /// <summary>It drifts along its line, gathering speed, until she is well off it.</summary>
    private sealed class Gathering : State<Bang>
    {
        /// <inheritdoc/>
        public override State<Bang> Step(Bang bang)
        {
            bang.Position += CartridgeDrift.Step(bang._angle, bang._speed);
            if (bang.Tick(bang.AccelerationInterval) && bang._speed < Pixels.FromNumber(bang.MaximumSpeed))
            {
                bang._gain += Pixels.FromNumber(bang.Values.AccelerationStep);
                bang._speed += bang._gain;
            }

            // How far she is off its line, the short way round, from where it has just moved to.
            int off = Turns.Wrap(CartridgeDrift.AngleToward(bang.Position, bang.Target) - bang._angle);
            return Math.Min(off, Turns.PerTurn - off) >= bang.Values.OffTargetTurn ? new Slowing() : this;
        }
    }

    /// <summary>It drifts on, meant to slow to a stop, after a drift or a knock.</summary>
    private sealed class Slowing : State<Bang>
    {
        /// <inheritdoc/>
        public override State<Bang> Step(Bang bang)
        {
            bang.Position += CartridgeDrift.Step(bang._angle, bang._speed);
            if (bang.Tick(bang.DecelerationInterval))
            {
                bang._gain -= Pixels.FromNumber(bang.Values.AccelerationStep);
                bang._speed -= bang._gain;
            }

            // The cartridge's fault, kept: it means to slow until its speed is gone, and asks whether there is any left
            // the wrong way round. So it drifts one update at the speed it had, and stops dead.
            return !bang._speed.IsZero || bang._gain.IsZero || bang._gain.IsNegative ? new Waiting() : this;
        }
    }

    /// <summary>Counts down the interval between changes of speed, and says when one is due.</summary>
    /// <param name="interval">How many updates the next interval lasts, once this one is over.</param>
    /// <returns>True on the update a change is due.</returns>
    protected virtual bool Tick(int interval)
    {
        _interval = _interval.Stepped();
        if (_interval.IsRunning)
            return false;
        _interval = Countdown.Of(interval);
        return true;
    }

    /// <inheritdoc/>
    /// <remarks>It stops every one: on the cartridge even a plasma beam is spent on it.</remarks>
    public override bool Stops(Hit hit, Collider part) => true;

    /// <summary>
    /// A shot or a bomb, which its data has only strike it, knocks it away and sets it on to its next stage: growing, or,
    /// where it grows already, straight to idling at the next size. In its last stage it is knocked and no more.
    /// </summary>
    /// <param name="hit">What landed on it. One its data does not have strike it, as the grapple beam, does nothing here.</param>
    /// <param name="part">The part it landed on.</param>
    protected override void OnAbsorbed(Hit hit, Collider part)
    {
        ArgumentNullException.ThrowIfNull(hit);
        if (!ReactionTo(hit, part).Touches)
            return;
        if (Chases)
        {
            _angle = CartridgeDrift.AngleOfKnock(hit.Direction);
            (_speed, _gain) = (Pixels.FromNumber(Values.KickSpeed), Pixels.FromNumber(Values.KickAcceleration));
            _doing.ChangeTo(new Slowing());
        }

        if (_stage < LastStage)
        {
            _dealt += hit.Damage;
            Enter(_stage + 1);
        }
    }

    /// <inheritdoc/>
    protected override void AfterTimeline()
    {
        ShowCoreColours();
        _electricityStage = ShowStage(Electricity, _electricityStage, _stageLastTurn, Grows(_stageLastTurn) && _stageLastTurn >= FirstElectricStage ? "electricity" : "no_electricity");
        _shellStage = ShowStage(Shell, _shellStage, _stage, TimelineOf("shell", _stage));
        _stageLastTurn = _stage;
    }

    /// <summary>Plays one update of a part, begun anew on its timeline of a stage it does not show yet.</summary>
    /// <param name="part">The part's name.</param>
    /// <param name="shown">The stage it shows, which becomes the one given.</param>
    /// <param name="stage">The stage it is to show.</param>
    /// <param name="timeline">Its timeline of that stage.</param>
    /// <returns>The stage it shows now.</returns>
    protected virtual int ShowStage(string part, int shown, int stage, string timeline)
    {
        if (shown != stage)
            PlayPart(part, timeline, restart: true);
        StepPart(part);
        return stage;
    }

    /// <summary>
    /// Shows its core in the colours of the beams Samus has on while it grows, as the cartridge draws it by her beams'
    /// palette then, and in its own otherwise.
    /// </summary>
    protected virtual void ShowCoreColours()
    {
        if (Visual is not { } core || (!_inBeamColours && !_showsBeamColours))
            return;
        ((ILendsBeamColours)Room.Player).ShowBeamColoursOn(core, _inBeamColours);
        _showsBeamColours = _inBeamColours;
    }
}
