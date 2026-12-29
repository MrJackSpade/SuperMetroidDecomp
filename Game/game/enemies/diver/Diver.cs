using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A diver: it hangs still until Samus comes within reach to either side, winds up, and dives straight down, drifting
/// toward her, until it meets the ground. There it burrows in, throws up a burst of debris, and is gone. The Skree and
/// the Metaree are both this scene with their own data files.
/// </summary>
/// <remarks>
/// Its timelines are "idle", "windup", whose cue "ready" releases the dive, and "dive". Its shot "debris" is the
/// debris it throws up, and "debris" in its data lists where each piece starts and how fast.
/// </remarks>
[ModOverridable]
public partial class Diver : Enemy
{
    /// <inheritdoc/>
    public override DiverValues Values => (DiverValues)base.Values;

    /// <inheritdoc/>
    protected override DiverValues NewValues() => new();

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Diver> _doing;

    /// <summary>A diver, hanging.</summary>
    public Diver() => _doing = new StateMachine<Diver>(this, new Hanging());

    /// <summary>The kinds of a killing hit that throw the debris up: her shots and her bombs.</summary>
    private static readonly HitKind[] ThrowsDebris =
        [new(HitKinds.Beam), new(HitKinds.Missile), new(HitKinds.SuperMissile), new(HitKinds.Bomb)];

    /// <summary>
    /// The pieces of debris thrown to one side: how far right of its middle each starts, in pixels, and how fast it flies
    /// right and up. Each is thrown to the other side too.
    /// </summary>
    private readonly List<(int Side, Pixels Across, Pixels Up)> _debris = [];

    /// <summary>Whether the hit that killed it was one of her shots or bombs.</summary>
    private bool _killedByShotOrBomb;

    /// <summary>How far down it dives each update, in pixels, settled as it winds up.</summary>
    private int _diveStep;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _debris.Clear();
        foreach (DiverDebrisData piece in Values.Debris ?? [])
            _debris.Add((piece.Side, piece.Across, piece.Up));
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom() => Play("idle");

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue != "ready")
            base.OnCue(cue);
        else if (_doing.Current is WindingUp windingUp)
            windingUp.BeReady();
    }

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>It hangs until Samus comes within reach to either side.</summary>
    private sealed class Hanging : State<Diver>
    {
        /// <inheritdoc/>
        public override State<Diver> Step(Diver diver)
        {
            if (Math.Abs(diver.Target.X.Whole - diver.Position.X.Whole) >= diver.Values.Reach)
                return this;

            // How fast it will dive is settled as it starts to wind up, from how far below it Samus is then. The
            // cartridge counts that distance within 65536 and never asks which is lower, so a Samus above it reads
            // as far below, and its first step of the dive would pass the room's bottom.
            diver._diveStep = diver.Values.DistancePerSpeed > 0
                ? ((diver.Target.Y.Whole - diver.Position.Y.Whole) & 0xFFFF) / diver.Values.DistancePerSpeed + diver.Values.DiveSpeed
                : diver.Values.DiveSpeed;
            diver.Play("windup");
            return new WindingUp();
        }
    }

    /// <summary>It winds up until its timeline says it is ready.</summary>
    private sealed class WindingUp : State<Diver>
    {
        /// <summary>Whether its timeline has said, since it began to wind up, that it is ready to dive.</summary>
        private bool _ready;

        /// <summary>Takes its timeline's cue "ready".</summary>
        public void BeReady() => _ready = true;

        /// <inheritdoc/>
        public override State<Diver> Step(Diver diver)
        {
            if (!_ready)
                return this;
            diver.Play("dive");
            diver.Sound(diver.Values.DiveSound);
            diver.AlwaysActive = true;
            return new Diving();
        }
    }

    /// <summary>It dives until the ground is under it.</summary>
    private sealed class Diving : State<Diver>
    {
        /// <inheritdoc/>
        public override State<Diver> Step(Diver diver)
        {
            diver.Dive();
            return diver._doing.Current;
        }
    }

    /// <summary>It sinks into the ground, and is then gone.</summary>
    /// <param name="left">The updates it goes on burrowing for.</param>
    private sealed class Burrowing(Countdown left) : State<Diver>
    {
        /// <summary>The updates it goes on burrowing for.</summary>
        private Countdown _left = left;

        /// <inheritdoc/>
        public override State<Diver> Step(Diver diver)
        {
            _left = _left.Stepped();
            if (_left.IsOver)
            {
                diver.Vanish();
                return this;
            }

            if (_left.Remaining == diver.Values.DebrisAt)
                diver.ThrowDebris();
            diver.Position += PixelOffset.FromWhole(0, 1);
            return this;
        }
    }

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        _killedByShotOrBomb = hit.CarriesAny(ThrowsDebris);
        return true;
    }

    /// <inheritdoc/>
    protected override void OnDied()
    {
        // As on the cartridge, only a deadly shot or bomb throws the debris up; a blow of her body, the grapple and a
        // power bomb's blast kill it without.
        if (_killedByShotOrBomb)
            ThrowDebris();
    }

    /// <summary>Dives one update: straight down by whole pixels, a little toward Samus, until the ground is under it.</summary>
    protected virtual void Dive()
    {
        Collider body = Body ?? throw new InvalidOperationException($"The diver \"{Name}\" has no body collider.");

        // Like the cartridge's, it looks only at the row its bottom edge would end in, and a slope there is no ground
        // to it: it dives through slopes, and through anything that would stand between here and that row.
        PixelRect moved = body.RoomRect.MovedBy(0, _diveStep);
        var bottomEdge = new PixelRect(moved.Left, moved.Top + moved.Height - 1, moved.Width, 1);

        // Only the room itself is ground to it: its terrain, and what stands as terrain. Another enemy, frozen or not, is none.
        if (!Room.Mover.IsFree(bottomEdge, this, MoveOptions.Plain with { Slopes = SlopeTreatment.Ignore, StoppedBySolids = false }))
        {
            _doing.ChangeTo(new Burrowing(Countdown.Of(Values.BurrowUpdates)));
            Sound(Values.BurrowSound);
            return;
        }

        // Leftward with Samus in its own pixel, as the cartridge's drifts.
        int toward = Position.X.Whole < Target.X.Whole ? Values.Drift : -Values.Drift;
        Position += PixelOffset.FromWhole(toward, _diveStep);
    }

    /// <summary>
    /// Throws up the debris from its whole pixels: each listed piece, then each one's mirror image on the other side.
    /// With too few places free in the room the first thrown are the ones made.
    /// </summary>
    protected virtual void ThrowDebris()
    {
        foreach ((int side, Pixels across, Pixels up) in _debris)
            Fire("debris", PixelPosition.FromWhole(Position.X.Whole + side, Position.Y.Whole), new PixelVelocity(across, -up));
        foreach ((int side, Pixels across, Pixels up) in _debris)
            Fire("debris", PixelPosition.FromWhole(Position.X.Whole - side, Position.Y.Whole), new PixelVelocity(-across, -up));
    }
}
