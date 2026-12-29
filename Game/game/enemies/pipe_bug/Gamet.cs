using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Gamet: a pipe bug that comes out five at a time. When Samus stands near and above their pipe all five rise to
/// her height, spread out above and below one another, and fly off at her one after another. One of the five leads:
/// it watches for Samus and sets the others off. Any that leaves the view is back in the pipe, and the five come out
/// again only once all are back.
/// </summary>
/// <remarks>
/// A room places a swarm as its leader alone, which makes the other four as it enters (#5495): they stand in its pipe, are of
/// its group, which is named for it, and take their turns, are drawn and are met by what overlaps them straight after it.
/// Its timelines are "rising_left", "rising_right", "flying_left" and "flying_right".
/// </remarks>
[ModOverridable]
public partial class Gamet : Enemy
{
    /// <inheritdoc/>
    public override GametValues Values => (GametValues)base.Values;

    /// <inheritdoc/>
    protected override GametValues NewValues() => new();

    /// <summary>How near across Samus must be, in pixels, to bring the five out.</summary>
    [Export]
    public virtual int TriggerWidth { get; set; } = 64;

    /// <summary>How far each of the five flies each update, as a number of pixels.</summary>
    [Export]
    public virtual double Speed { get; set; } = 2;

    /// <summary>
    /// The places of the five, the leader's first and then the others in the order they are made: how far below where it
    /// stops rising each spreads out to, in pixels, above when negative and nowhere when nothing; and how many updates
    /// after it stops rising it flies off.
    /// </summary>
    private static readonly (int SpreadDown, int DepartureWait)[] Formation = [(0, 104), (-16, 96), (-32, 88), (16, 112), (32, 120)];

    /// <summary>Which of the places of <see cref="Formation"/> is its own; the first is the leader's.</summary>
    private int _place;

    /// <summary>Whether the others of its five have been made: by it, by the leader that made it, or by the one it comes back in place of.</summary>
    private bool _fiveMade;

    /// <summary>Whether it leads its five, which are the Gamets of its group (<see cref="Enemy.Group"/>).</summary>
    protected virtual bool Leads => _place == 0;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Gamet> _doing;

    /// <summary>A Gamet, in its pipe.</summary>
    public Gamet() => _doing = new StateMachine<Gamet>(this, new InPipe());

    /// <summary>Where it was placed, on whole pixels: its place in the pipe.</summary>
    private PixelPosition _pipe;

    /// <summary>The height in the room at which it stopped rising, in pixels, which its spreading out is measured from.</summary>
    private int _roseTo;

    /// <summary>The updates left before it flies off; what is left of them is kept when it goes back to the pipe early.</summary>
    private int _departsIn;

    /// <summary>Whether it is back in its pipe, ready to come out with the others.</summary>
    public virtual bool IsInPipe => _doing.Current is InPipe && !IsDead;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _pipe = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
        _departsIn = Formation[_place].DepartureWait;
        Play("rising_left");
        Visual?.SetShown(false);
        if (!_fiveMade)
            MakeOthers();
    }

    /// <summary>
    /// Makes the other four of its five, each into the room straight after the one before. Its own colliders are registered
    /// first, as they would be once it had entered: what lands on several of the five where they lie together lands on it
    /// before the others.
    /// </summary>
    protected virtual void MakeOthers()
    {
        _fiveMade = true;
        Group = Name;
        foreach (Collider collider in EntityNode.CollidersOf(this))
            Room.Collision.Register(collider);
        for (int place = 1; place < Formation.Length; place++)
        {
            var other = (Gamet)Room.Content.MakeEnemy(DataFile);
            (other._place, other._fiveMade) = (place, true);
            other.Name = $"{Name}{place + 1}";
            (other.Group, other.Speed) = (Group, Speed);
            // Its node itself is put in the pipe, as a room's file puts what it places: what comes back in its place, once it is
            // killed, is a copy of the node and starts where the node was put.
            EntityNode.Show(other, Position);
            Room.Spawn(other);
            // Drawn straight after the one before, and not after all that the room has already.
            Room.MoveChild(other, GetIndex() + place);
        }
    }

    /// <inheritdoc/>
    /// <remarks>The copy takes its place among the five, which are made already.</remarks>
    protected override void OnReplacedBy(Enemy replacement)
    {
        var next = (Gamet)replacement;
        (next._place, next._fiveMade, next.Group) = (_place, true, Group);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        _doing.Step();

        // Out of the enemies' view, it is back in the pipe, keeping its parts of a pixel and how near it had come to
        // flying off.
        if (Room.IsInView(Position.X.Whole, Position.Y.Whole))
            return;
        Visual?.SetShown(false);
        _doing.ChangeTo(new InPipe());
        Position = new PixelPosition(Pixels.FromParts(_pipe.X.Whole, Position.X.Fraction), Pixels.FromParts(_pipe.Y.Whole, Position.Y.Fraction));
    }

    /// <summary>It is in the pipe, unseen; the leader waits there for the rest to be back.</summary>
    private sealed class InPipe : State<Gamet>
    {
        /// <inheritdoc/>
        public override State<Gamet> Step(Gamet gamet)
        {
            // Only the leader moves the five on, and only once every one of them is back in the pipe: one killed
            // holds the rest back until it is there again.
            List<Gamet> five = [.. gamet.Five()];
            return gamet.Leads && five.Count == Formation.Length && five.All(member => member.IsInPipe) ? new WaitingForSamus() : this;
        }
    }

    /// <summary>The leader alone: all five are back, and it watches for Samus.</summary>
    private sealed class WaitingForSamus : State<Gamet>
    {
        /// <inheritdoc/>
        public override State<Gamet> Step(Gamet gamet)
        {
            if (gamet.PlayerWithinAcross(gamet.TriggerWidth) && gamet.Position.Y.Whole >= gamet.Target.Y.Whole)
            {
                // One killed since they were all back has nothing to come out.
                bool right = gamet.Target.X.Whole >= gamet.Position.X.Whole;
                foreach (Gamet member in gamet.Five().Where(member => !member.IsDead))
                    member.ComeOut(right);
                gamet.Tick();
            }

            return gamet._doing.Current;
        }
    }

    /// <summary>It rises out of the pipe until it is above Samus's height.</summary>
    private sealed class Rising : State<Gamet>
    {
        /// <inheritdoc/>
        public override State<Gamet> Step(Gamet gamet)
        {
            gamet.Visual?.SetShown(true);
            gamet.Position -= PixelOffset.FromWhole(0, gamet.Values.RiseSpeed);
            if (gamet.Position.Y.Whole >= gamet.Target.Y.Whole)
                return this;
            gamet._roseTo = gamet.Position.Y.Whole;
            gamet.Play(gamet.Target.X.Whole >= gamet.Position.X.Whole ? "rising_right" : "rising_left", restart: true);
            return new Spreading();
        }
    }

    /// <summary>It moves up or down to its own place among the five.</summary>
    private sealed class Spreading : State<Gamet>
    {
        /// <inheritdoc/>
        public override State<Gamet> Step(Gamet gamet)
        {
            gamet.Tick();
            int spreadDown = Formation[gamet._place].SpreadDown;
            if (spreadDown == 0)
                return new WaitingToFly();
            gamet.Position += PixelOffset.FromWhole(0, spreadDown < 0 ? -gamet.Values.RiseSpeed : gamet.Values.RiseSpeed);
            int target = gamet._roseTo + spreadDown;
            if (spreadDown < 0 ? gamet.Position.Y.Whole >= target : gamet.Position.Y.Whole < target)
                return this;
            gamet.Position = new PixelPosition(gamet.Position.X, Pixels.FromWhole(target));
            return new WaitingToFly();
        }
    }

    /// <summary>It hangs there until its time to fly off.</summary>
    private sealed class WaitingToFly : State<Gamet>
    {
        /// <inheritdoc/>
        public override State<Gamet> Step(Gamet gamet)
        {
            gamet.Tick();
            if (gamet._departsIn > 0)
                return this;
            gamet._departsIn = Formation[gamet._place].DepartureWait;
            gamet.Facing = gamet.Target.X.Whole >= gamet.Position.X.Whole ? Facing.Right : Facing.Left;
            gamet.Play(gamet.Facing == Facing.Right ? "flying_right" : "flying_left", restart: true);
            return new Flying();
        }
    }

    /// <summary>It flies straight across the way Samus was as it set off.</summary>
    private sealed class Flying : State<Gamet>
    {
        /// <inheritdoc/>
        public override State<Gamet> Step(Gamet gamet)
        {
            gamet.Position += new PixelOffset(gamet.Facing.Toward(Pixels.FromNumber(gamet.Speed)), Pixels.Zero);
            return this;
        }
    }

    /// <summary>Sets it rising out of the pipe, facing right or left.</summary>
    /// <param name="right">Whether Samus is to the right of the leader, or straight above it, so that all five face right.</param>
    protected virtual void ComeOut(bool right)
    {
        Play(right ? "rising_right" : "rising_left", restart: true);
        _doing.ChangeTo(new Rising());
    }

    /// <summary>Counts one update toward flying off.</summary>
    protected virtual void Tick()
    {
        if (_departsIn > 0)
            _departsIn--;
    }

    /// <summary>The leader's five: itself and every other Gamet of its group that is there.</summary>
    /// <returns>Those of the five that are in the room, the leader among them.</returns>
    protected virtual IEnumerable<Gamet> Five() => Room.EnemiesInGroup(Group).OfType<Gamet>();
}
