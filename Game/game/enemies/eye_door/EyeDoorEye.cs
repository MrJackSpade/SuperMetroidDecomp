using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The eye that guards an eye door. It stays shut until Samus comes near, then opens and watches her, spitting at
/// her three times before it blinks; right in front of it, it keeps its lid down. Only missiles hurt it, and only
/// while its lid is up: three, or one super missile, destroy it. Its door's cap is held shut for as long as it lives.
/// </summary>
/// <remarks>
/// <code>
/// "wake_reach": { "x": 6, "y": 4 }, "in_front_reach": { "x": 1, "y": 4 }, "pulse_reach": { "x": 6, "y": 16 },
/// "spit_from": { "left": { "x": -8, "y": 16 }, "right": { "x": 24, "y": 16 } }, "sweat_from": { "x": -8, "y": 16 },
/// "sweat_launch": { "left": { "x": -0.25, "y": 2 }, "right": { "x": 0.25, "y": 2 } },
/// "smoke": { "x": 0, "y": -8, "across": { "from": 0, "digits": 4 }, "down": { "from": 8, "digits": 5 } },
/// "puff_at": { "x": 8, "y": 8 }
/// </code>
/// It stands on the top-left corner of the upper of its two blocks, and everything is measured from there. The
/// reaches are in blocks, across and down, counted between Samus's block and its own. Smoke is left at "smoke" plus,
/// across and down, so many binary digits of the number last drawn, starting so many digits up.
/// Its timelines are "closed", "opening", "watching", whose cue "shoot" spits, "blinking", "flinching", whose cues
/// "smoke" and "sweat" leave those, and "destroyed_left" and "destroyed_right"; each ends with the cue "done". The cues
/// "open" and "shut" say whether its lid is up, which is when a shot can land on it. "part_still", "part_pulse_left"
/// and "part_pulse_right" are for its visual "Growth", the rest of the growth around its door. A timeline named for a
/// side is played by an eye that faces that way: the way its door opens from. Its pictures are drawn as it faces left,
/// and are shown mirrored for one that faces right: both its visuals stand on the middle of its door, which they are
/// mirrored about. Its shots are "spit" and "sweat".
/// </remarks>
[ModOverridable]
public partial class EyeDoorEye : Enemy, Rooms.IShownAtRest
{
    /// <inheritdoc/>
    public override EyeDoorEyeValues Values => (EyeDoorEyeValues)base.Values;

    /// <inheritdoc/>
    protected override EyeDoorEyeValues NewValues() => new();

    /// <summary>The fact recorded once it is destroyed; it is placed only while that is not recorded.</summary>
    [Export]
    public virtual string DestroyedFact { get; set; } = "";

    /// <summary>Whether it has been destroyed.</summary>
    public virtual bool IsDestroyed => IsDead || _doing?.Current is Destroyed;

    /// <summary>
    /// What it is doing, each stage of it a state of its own that plays its timeline as it is entered and decides what
    /// comes next each time that has played out; null until it is in its room.
    /// </summary>
    private StateMachine<EyeDoorEye>? _doing;

    /// <summary>The shot that has reached it and that it has yet to take, in its own turn; a later one takes the place of an earlier.</summary>
    private Hit? _strike;

    /// <summary>Whether shots can count against it at all: from when it first wakes to Samus until it is destroyed.</summary>
    private bool _takesShots;

    /// <summary>Whether its lid is up, as its timelines' cues "open" and "shut" last said; a shot counts only while it is.</summary>
    private bool _lidUp;

    /// <summary>How many hits it has taken, a super missile counting as all it needs.</summary>
    private int _hits;

    /// <summary>The growth around its door, a part of it that moves by itself: the name of its visual.</summary>
    private const string Growth = "Growth";

    /// <summary>
    /// How near Samus must be, in blocks across and down, for it to wake and go on watching, for it to keep its lid
    /// down, and for the growth around its door to pulse.
    /// </summary>
    private Vector2I _wakeReach, _inFrontReach, _pulseReach;
    /// <summary>Where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place.</summary>
    private PixelOffset _spitFromLeft, _spitFromRight, _sweatFrom, _puffAt;

    /// <summary>The speed its sweat is thrown with, as it faces left and as it faces right.</summary>
    private PixelVelocity _sweatLeft, _sweatRight;
    /// <summary>Where about it the smoke of its end is scattered.</summary>
    private Scatter _smoke;

    /// <summary>The way it faces, as its timelines that differ by it name it.</summary>
    protected virtual string Side => Facing.Word();

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        static Vector2I Blocks(Point at) => new(at.X, at.Y);
        static PixelOffset Offset(Point at) => PixelOffset.FromWhole(at.X, at.Y);
        static PixelVelocity Speed(FinePoint at) => new(at.X, at.Y);
        _wakeReach = Blocks(Values.WakeReach);
        _inFrontReach = Blocks(Values.InFrontReach);
        _pulseReach = Blocks(Values.PulseReach);
        _spitFromLeft = Offset(Values.SpitFrom.Left);
        _spitFromRight = Offset(Values.SpitFrom.Right);
        _sweatFrom = Offset(Values.SweatFrom);
        _sweatLeft = Speed(Values.SweatLaunch.Left);
        _sweatRight = Speed(Values.SweatLaunch.Right);
        _smoke = Scatter.From(Values.Smoke);
        _puffAt = Offset(Values.PuffAt);
    }

    /// <summary>It is a fitting of its room, as the cartridge's is: its turn comes with the room's objects.</summary>
    public override bool ActsWithObjects => true;

    /// <summary>
    /// It is its door's blocks, as the cartridge's eye is: a shot that reaches it strikes them, felt as terrain is,
    /// whatever the eye makes of it.
    /// </summary>
    public override bool IsOfTheRoom => true;

    /// <summary>
    /// A shot that reaches it is kept until its own turn, where it is taken before its pictures count on; of several
    /// only the last is kept. What the shot makes of the meeting is settled here: a missile has struck, anything else
    /// has stopped on it.
    /// </summary>
    /// <param name="hit">The shot's hit, whose kinds tell a missile and a super missile from the rest.</param>
    /// <param name="part">The collider it met; the eye answers alike on any.</param>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        // Destroyed, it is no longer there to be shot: its door's blocks are a blue cap's from that moment, and a
        // shot goes on to the cap while its last pictures are drawn over it.
        if (_doing?.Current is Destroyed)
            return HitResult.Ignored;

        // With its lid down it is as solid as the wall: a shot stops on it and that is all.
        if (!_takesShots || !_lidUp)
            return HitResult.Absorbed;
        _strike = hit;
        return hit.Carries(new HitKind(HitKinds.SuperMissile)) || hit.Carries(new HitKind(HitKinds.Missile)) ? HitResult.Hurt : HitResult.Absorbed;
    }

    /// <summary>
    /// Takes the shot it has yet to take, while it takes shots: a missile counts a hit and a super missile every hit
    /// it needs, and any other shot only makes the dud's sound.
    /// </summary>
    protected virtual void TakeStrike()
    {
        if (!_takesShots || _strike is not { } hit)
            return;
        _strike = null;
        bool super = hit.Carries(new HitKind(HitKinds.SuperMissile));
        if (!super && !hit.Carries(new HitKind(HitKinds.Missile)))
        {
            Sound(Values.DudSound);
            return;
        }

        Sound(Values.HitSound);
        LeaveSmoke();
        LeaveSmoke();
        LeaveSmoke();
        LeaveSmoke();
        _hits = super ? Values.HitsToDestroy : _hits + 1;
        if (_hits < Values.HitsToDestroy)
        {
            _doing!.ChangeTo(new Flinching());
            return;
        }

        _takesShots = false;
        LeavePuff();
        LeavePuff();
        LeaveSmoke();
        LeaveSmoke();
        LeaveSmoke();
        LeaveSmoke();
        // Its flashes, to the doorway cleared and to a shut blue cap, are drawn over its cap, blue from now on: a cap
        // opened meanwhile shows only once they are done, as on the cartridge.
        _doing!.ChangeTo(new Destroyed());
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        // It is part of the door; touching it does nothing. Nor does the growth round it, whose old blocks are spikes
        // with no reaction, which hurt neither her touch nor her grapple swing.
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        (_takesShots, _lidUp, _hits, _strike) = (false, false, 0, null);
        foreach (ActorVisual visual in EntityNode.ChildrenOf<ActorVisual>(this))
            visual.Mirror(Facing == Facing.Right);
        _doing = new StateMachine<EyeDoorEye>(this, new Closed());
        // The growth looks for Samus on its first update.
        StopPart(Growth);
    }

    /// <summary>What it shows as its room is entered, before anything in it has played: its closed eye, in the growth about its door, facing out of the door as it starts.</summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>The pictures, the first beneath the others.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        bool mirrored = StartsFacing == Facing.Right;
        return [Rooms.RestPicture.Of(content, GetNode<ActorVisual>(Growth), Timelines.Get("part_still").Steps[0], mirrored),
            Rooms.RestPicture.Of(content, GetNode<ActorVisual>("Visual"), Timelines.Get("closed").Steps[0], mirrored)];
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        switch (cue)
        {
            case "open":
                _lidUp = true;
                break;
            case "shut":
                _lidUp = false;
                break;
            case "shoot":
                Fire("spit", Position + (Facing == Facing.Left ? _spitFromLeft : _spitFromRight), PixelVelocity.Zero);
                Sound(Values.SpitSound);
                break;
            case "smoke":
                LeaveSmoke();
                LeaveSmoke();
                break;
            case "sweat":
                Fire("sweat", Position + _sweatFrom, Facing == Facing.Left ? _sweatLeft : _sweatRight);
                break;
            case "done":
                OnTimelineDone();
                break;
            default:
                throw new InvalidOperationException($"The eye of an eye door's timeline \"{Playing}\" gives the cue \"{cue}\", which it does not know.");
        }
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        // A shot is taken before its pictures count on. One that hits it starts what it then does, whose first picture
        // counts this turn as its first, as the cartridge shows it on the update the shot is taken; what it was doing
        // counts on no further.
        TakeStrike();
        StepGrowth();
    }

    /// <summary>Decides what it does next, each time what it was doing has played out.</summary>
    protected virtual void OnTimelineDone() => _doing!.Step();

    /// <summary>It watches Samus, unless she is right in front of it, when it keeps its lid down.</summary>
    protected virtual void Watch() => _doing!.ChangeTo(IsSamusWithin(_inFrontReach) ? new Blinking() : new Watching());

    /// <summary>It is shut, and looks for Samus each time its timeline has played out.</summary>
    private sealed class Closed : State<EyeDoorEye>
    {
        /// <inheritdoc/>
        public override void Enter(EyeDoorEye eye) => eye.Play("closed", restart: true);

        /// <inheritdoc/>
        public override State<EyeDoorEye> Step(EyeDoorEye eye)
        {
            if (!eye.IsSamusWithin(eye._wakeReach))
                return new Closed();
            eye._takesShots = true;
            return new Opening();
        }
    }

    /// <summary>Samus has come near, and it opens.</summary>
    private sealed class Opening : State<EyeDoorEye>
    {
        /// <inheritdoc/>
        public override void Enter(EyeDoorEye eye) => eye.Play("opening", restart: true);

        /// <inheritdoc/>
        public override State<EyeDoorEye> Step(EyeDoorEye eye)
        {
            eye.Watch();
            return eye._doing!.Current;
        }
    }

    /// <summary>It is open and watches Samus, spitting at her.</summary>
    private sealed class Watching : State<EyeDoorEye>
    {
        /// <inheritdoc/>
        public override void Enter(EyeDoorEye eye) => eye.Play("watching", restart: true);

        /// <inheritdoc/>
        public override State<EyeDoorEye> Step(EyeDoorEye eye)
        {
            if (!eye.IsSamusWithin(eye._wakeReach))
                return new Closed();
            eye.Watch();
            return eye._doing!.Current;
        }
    }

    /// <summary>Its lid is down, because Samus is right in front of it.</summary>
    private sealed class Blinking : State<EyeDoorEye>
    {
        /// <inheritdoc/>
        public override void Enter(EyeDoorEye eye) => eye.Play("blinking", restart: true);

        /// <inheritdoc/>
        public override State<EyeDoorEye> Step(EyeDoorEye eye)
        {
            eye.Watch();
            return eye._doing!.Current;
        }
    }

    /// <summary>A missile has hurt it without destroying it, and it smokes and sweats.</summary>
    private sealed class Flinching : State<EyeDoorEye>
    {
        /// <inheritdoc/>
        public override void Enter(EyeDoorEye eye) => eye.Play("flinching", restart: true);

        /// <inheritdoc/>
        public override State<EyeDoorEye> Step(EyeDoorEye eye)
        {
            eye.Watch();
            return eye._doing!.Current;
        }
    }

    /// <summary>It has taken its last hit; its end is drawn over its door, and then it is gone.</summary>
    private sealed class Destroyed : State<EyeDoorEye>
    {
        /// <inheritdoc/>
        public override void Enter(EyeDoorEye eye) => eye.Play($"destroyed_{eye.Side}", restart: true);

        /// <inheritdoc/>
        public override State<EyeDoorEye> Step(EyeDoorEye eye)
        {
            // It was part of the door, not something killed: it is simply gone, and its door is a blue cap.
            if (eye.DestroyedFact.Length > 0)
                eye.Room.Progress.Record(eye.DestroyedFact);
            eye.Vanish();
            return this;
        }
    }

    /// <summary>
    /// Leaves a puff of smoke somewhere about it: where the number last drawn puts it. Another number is then drawn,
    /// if the smoke was made.
    /// </summary>
    protected virtual void LeaveSmoke()
    {
        RandomDraw roll = Random.Last;
        if (Leave(Values.SmokeEffect, Position + _smoke.Place(roll)))
            Random.Draw();
    }

    /// <summary>Leaves the puff of its destruction on its middle. A number is drawn for it too, if it was made, as for any smoke of its.</summary>
    protected virtual void LeavePuff()
    {
        if (Leave(Values.PuffEffect, Position + _puffAt))
            Random.Draw();
    }

    /// <summary>
    /// Leaves smoke of its: behind everything that stands in the room, where the cartridge draws the eye door's smoke.
    /// The smoke holds one of the room's places for what its enemies launch, as the cartridge's is one of its enemies'
    /// shots, and with none free it is not made. Returns whether it was.
    /// </summary>
    /// <param name="effect">The data file of the timeline the smoke plays; empty for none, which is not made.</param>
    /// <param name="at">Where in the room it is left.</param>
    /// <returns>True where the room had a place for it.</returns>
    protected virtual bool Leave(string effect, PixelPosition at) =>
        effect.Length > 0 && Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, effect), at, holdsPlace: true, standing: Standing.Hindmost));

    /// <summary>Whether Samus is within so many blocks of it, across and down.</summary>
    /// <param name="blocks">The most blocks there may be between her block and its own, across (X) and down (Y), either way.</param>
    /// <returns>True while she is that near.</returns>
    protected virtual bool IsSamusWithin(Vector2I blocks)
    {
        PixelPosition samus = Room.Player.Position;
        return Math.Abs((samus.X.Whole >> 4) - (Position.X.Whole >> 4)) <= blocks.X
            && Math.Abs((samus.Y.Whole >> 4) - (Position.Y.Whole >> 4)) <= blocks.Y;
    }

    /// <summary>
    /// The growth around its door pulses while Samus is anywhere near, a beat at a time. It goes the moment the eye
    /// is destroyed. Each beat, and its first, is chosen on the update after the last ended, and shows from then.
    /// </summary>
    protected virtual void StepGrowth()
    {
        if (PartIsOver(Growth))
            PlayPart(Growth, IsSamusWithin(_pulseReach) ? $"part_pulse_{Side}" : "part_still", restart: true);
        GetNode<ActorVisual>(Growth).SetShown(_doing?.Current is not Destroyed);
        StepPart(Growth);
    }
}
