using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Rinka: a ring of fire that swells out of its source, hangs a moment, and then flies straight at where Samus was,
/// until it has left the view. Its source makes another.
/// </summary>
/// <remarks>
/// It plays "life", whose cue "hide" keeps it unseen and harmless while it forms and "fire" brings it out to take aim.
/// </remarks>
[ModOverridable]
public partial class Rinka : Enemy, IReachedByBlast, Rooms.IShownAtRest
{
    /// <inheritdoc/>
    public override RinkaValues Values => (RinkaValues)base.Values;

    /// <inheritdoc/>
    protected override RinkaValues NewValues() => new();

    /// <summary>A quarter of a turn, in 256ths of a turn.</summary>
    private const int QuarterTurn = 64;

    /// <summary>The source that made it, as those in Mother Brain's room are made; none for one placed in its room.</summary>
    public virtual RinkaSpawner? Source { get; private set; }

    /// <summary>Says which spawner it came from.</summary>
    /// <param name="source">The spawner.</param>
    public virtual void ComeFrom(RinkaSpawner source) => Source = source;

    /// <summary>
    /// Whether it is one of Mother Brain's, which a source made: killed, it leaves only a puff, and forms again in its
    /// place in a little while rather than going (<see cref="DiesAtOnce"/>).
    /// </summary>
    protected virtual bool Quiet => Source is not null;

    /// <summary>What is left of its wait to form again, killed.</summary>
    private int _respawnIn;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Rinka> _doing;

    /// <summary>A Rinka, forming.</summary>
    public Rinka() => _doing = new StateMachine<Rinka>(this, new Forming());

    /// <summary>The updates left before it takes aim and flies.</summary>
    private int _aim;

    /// <summary>Whether it is unseen, and takes no shot and no touch.</summary>
    private bool _hidden = true;

    /// <inheritdoc/>
    public override bool IsHitBy(HitSide side) => !_hidden && base.IsHitBy(side);

    /// <summary>
    /// Whether its life's cue "hide" has hidden it, until it fires: the cartridge's hidden Rinka, which a power bomb's
    /// blast passes over, where one only forming, taking no shot and no touch, is reached.
    /// </summary>
    private bool _inHiding;

    /// <summary>Forming it takes no shot and no touch, and a power bomb's blast reaches it all the same, but not once its life has hidden it.</summary>
    public virtual bool IsReachedByBlast => !IsDead && !_inHiding;

    /// <inheritdoc/>
    /// <remarks>
    /// As on the cartridge, whose Rinka dies by a death of its own that leaves the room's count of kills alone: killing
    /// Rinkas opens no door that opens on kills.
    /// </remarks>
    protected override bool CountsAmongKilled => false;

    /// <summary>
    /// Ends it, as Mother Brain's end of her first form ends her Rinkas: on its next turn of its own, frozen or not,
    /// it dies as a killed one does, leaving its death's effect and its drop, as the cartridge's special Rinka runs
    /// its death on its next main step once she has asked for it.
    /// </summary>
    public virtual void End() => _ending = true;

    /// <summary>Whether it has been ended (<see cref="End"/>), to die on its next turn of its own.</summary>
    private bool _ending;

    /// <summary>
    /// Dies now if it has been ended, and says whether it did: in the death its data gives when no hit decides it, as
    /// the cartridge's ending gives it the small death explosion whatever killed it last.
    /// </summary>
    /// <returns>True where it died.</returns>
    protected virtual bool DiesForEnding()
    {
        if (!_ending)
            return false;
        DieUnstruck();
        return true;
    }

    /// <summary>
    /// Leaves its puff where it is, unless it is hidden. The puff is one of the enemies' shots on the cartridge: it
    /// holds one of the room's places while it plays, and is not made with none free.
    /// </summary>
    protected virtual void LeavePuff()
    {
        if (!_hidden && Values.PuffEffect.Length > 0)
            Compatibility.EnemyEffects.Leave(Room, Values.PuffEffect, Position);
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _home = Position;

        // One of Mother Brain's takes its turns however far from the view it is from the first, as the cartridge sets
        // them up, so that one formed outside its window goes at once; an ordinary one only once it flies.
        if (Quiet)
            AlwaysActive = true;
        BeginForming();
    }

    /// <summary>What it shows once it has formed: the first picture of its life.</summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>The picture.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        return [Rooms.RestPicture.Of(content, GetNode<ActorVisual>("Visual"), Timelines.Get("life").Steps.First(step => step.Picture.Length > 0))];
    }

    /// <summary>Starts its life over where it stands: hidden, forming.</summary>
    protected virtual void BeginForming()
    {
        _doing.ChangeTo(new Forming());
        Hide(true);
        _inHiding = false;
        Play("life", restart: true);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// One of Mother Brain's does not die: as the cartridge's, it hides where it is with its puff and gives up the place
    /// its source holds, and its hurt holds it still as any enemy's does; then it waits <see cref="RinkaValues.RespawnUpdates"/>
    /// and forms again, its health whole, at the place its source takes then: its own again unless another has taken it
    /// meanwhile or the view has left it, as the cartridge's reserves a spawn point anew. Killed frozen, it stays frozen until the freeze runs out,
    /// which its wait waits on, but hidden it is no longer something Samus can stand on, as the cartridge's hidden
    /// Rinka meets her no more (#4705).
    /// </remarks>
    protected override bool DiesAtOnce(Hit hit)
    {
        if (!Quiet)
            return true;
        LeavePuff();
        Hide(true);
        DropFrozenSolid();
        _inHiding = true;
        _respawnIn = Values.RespawnUpdates;
        _doing.ChangeTo(new Respawning());
        Source!.GiveUpPlace();
        return false;
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        if (!_hidden)
            base.Touch(part);
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        switch (cue)
        {
            case "hide":
                Hide(true);
                _inHiding = true;
                break;
            case "fire":
                Hide(false);
                _inHiding = false;
                _aim = Values.AimUpdates;
                _doing.ChangeTo(new Aiming());
                break;
            default:
                throw new InvalidOperationException($"A Rinka's timeline gives it the cue \"{cue}\", which it does not know.");
        }
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (!DiesForEnding())
            _doing.Step();
    }

    /// <summary>It forms, unseen, until its life's cue "fire".</summary>
    private sealed class Forming : State<Rinka>
    {
        /// <inheritdoc/>
        public override State<Rinka> Step(Rinka rinka)
        {
            if (!rinka.IsInFlightWindow())
                rinka.LeaveFlight();
            return rinka._doing.Current;
        }
    }

    /// <summary>It is out, and hangs where it formed before it takes aim.</summary>
    private sealed class Aiming : State<Rinka>
    {
        /// <inheritdoc/>
        public override State<Rinka> Step(Rinka rinka)
        {
            if (--rinka._aim > 0)
                return this;

            // As the cartridge aims: between whole pixels, the angle counting up from right, and the speed in
            // 256ths of a pixel split along it with what is finer dropped. Such an angle is a quarter turn short of a
            // heading from straight down.
            int aim = CartridgeAngles.AimAngle(
                rinka.Room.Player.Position.X.Whole - rinka.Position.X.Whole, rinka.Room.Player.Position.Y.Whole - rinka.Position.Y.Whole);
            rinka.Velocity = CartridgeAngles.AlongHeadingFromDown(
                CartridgeAngles.In256ths(Pixels.FromNumber(rinka.Values.Speed)), aim + QuarterTurn);

            // Flying, it takes its turns however far from the view it is, as it goes on doing through its returns
            // home until it is made afresh.
            rinka.AlwaysActive = true;
            return new Flying();
        }
    }

    /// <summary>It flies straight on until it is out of its window.</summary>
    private sealed class Flying : State<Rinka>
    {
        /// <inheritdoc/>
        public override State<Rinka> Step(Rinka rinka)
        {
            rinka.Position += rinka.Velocity.OverOneUpdate;
            if (!rinka.IsInFlightWindow())
                rinka.LeaveFlight();
            return rinka._doing.Current;
        }
    }

    /// <summary>One of Mother Brain's, killed: it waits, hidden, to form again.</summary>
    private sealed class Respawning : State<Rinka>
    {
        /// <inheritdoc/>
        public override State<Rinka> Step(Rinka rinka)
        {
            if (--rinka._respawnIn > 0)
                return this;
            rinka.Health.Restore(rinka.Health.Maximum);
            Vector2I spot = rinka.Source!.PlaceAnew();
            rinka.Position = new PixelPosition(rinka.Position.X.WithWhole(spot.X), rinka.Position.Y.WithWhole(spot.Y));
            rinka.BeginForming();
            return rinka._doing.Current;
        }
    }

    /// <summary>Where it forms: where it was placed in the room.</summary>
    private PixelPosition _home;

    /// <summary>
    /// Out of the window it flies or forms in, it forms again, as the cartridge recycles it: an ordinary one where it
    /// was placed, one of Mother Brain's where its source places it anew by the view then. It goes there by the whole
    /// pixels, keeping the fractions it flew to.
    /// </summary>
    protected virtual void LeaveFlight()
    {
        Vector2I spot = Source is { } source ? source.PlaceAnew() : new Vector2I(_home.X.Whole, _home.Y.Whole);
        Position = new PixelPosition(Position.X.WithWhole(spot.X), Position.Y.WithWhole(spot.Y));
        Velocity = PixelVelocity.Zero;
        BeginForming();
    }

    /// <inheritdoc/>
    /// <remarks>One frozen outside the window it flies in thaws at once, to fly on and be gone.</remarks>
    protected override void WhileFrozen()
    {
        if (!IsInFlightWindow())
            EndFreeze();
        DiesForEnding();
    }

    /// <summary>
    /// Whether it is inside the window it flies in: the screen widened by its margin on every side, the far edges
    /// outside, and nothing above or left of the room. The screen is the part of the room play goes by: the cartridge's,
    /// and the display too without TAS SYNC (#4564).
    /// </summary>
    /// <returns>True while it is inside.</returns>
    protected virtual bool IsInFlightWindow()
    {
        PixelRect screen = Room.PlayView;
        int x = Position.X.Whole, y = Position.Y.Whole;
        return x >= 0 && y >= 0 &&
            x >= screen.Left - Values.ViewMargin && x < screen.Right + Values.ViewMargin &&
            y >= screen.Top - Values.ViewMargin && y < screen.Bottom + Values.ViewMargin;
    }

    /// <summary>Takes it out of sight and out of reach of shots and touch, or brings it back.</summary>
    /// <param name="hidden">True to hide it, false to bring it out.</param>
    protected virtual void Hide(bool hidden)
    {
        _hidden = hidden;
        Visual?.SetShown(!hidden);
    }
}
