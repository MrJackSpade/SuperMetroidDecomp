using Engine.Actors;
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

    /// <summary>What it is doing.</summary>
    protected internal enum Doing
    {
        /// <summary>It hangs until Samus comes within reach to either side.</summary>
        Hanging,

        /// <summary>It winds up until its timeline says it is ready.</summary>
        WindingUp,

        /// <summary>It dives until the ground is under it.</summary>
        Diving,

        /// <summary>It sinks into the ground, and is then gone.</summary>
        Burrowing,
    }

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

    /// <summary>What it is doing.</summary>
    private Doing _doing;

    /// <summary>How far down it dives each update, in pixels, settled as it winds up.</summary>
    private int _diveStep;

    /// <summary>The updates it goes on burrowing for.</summary>
    private Countdown _burrowing;

    /// <summary>Whether its timeline has said, since it began to wind up, that it is ready to dive.</summary>
    private bool _ready;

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
        if (cue == "ready")
            _ready = true;
        else
            base.OnCue(cue);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        switch (_doing)
        {
            case Doing.Hanging:
                if ((Target.X.Whole - Position.X.Whole) is var across && Math.Abs(across) >= Values.Reach)
                    return;
                // How fast it will dive is settled as it starts to wind up, from how far below it Samus is then. The
                // cartridge counts that distance within 65536 and never asks which is lower, so a Samus above it reads
                // as far below, and its first step of the dive would pass the room's bottom.
                _diveStep = Values.DistancePerSpeed > 0 ? ((Target.Y.Whole - Position.Y.Whole) & 0xFFFF) / Values.DistancePerSpeed + Values.DiveSpeed : Values.DiveSpeed;
                _ready = false;
                Play("windup");
                _doing = Doing.WindingUp;
                return;

            case Doing.WindingUp:
                if (!_ready)
                    return;
                Play("dive");
                Sound(Values.DiveSound);
                AlwaysActive = true;
                _doing = Doing.Diving;
                return;

            case Doing.Diving:
                Dive();
                return;

            case Doing.Burrowing:
                _burrowing = _burrowing.Stepped();
                if (_burrowing.IsOver)
                {
                    Vanish();
                    return;
                }

                if (_burrowing.Remaining == Values.DebrisAt)
                    ThrowDebris();
                Position += PixelOffset.FromWhole(0, 1);
                return;

            default:
                throw new InvalidOperationException($"Undefined diver stage {_doing}.");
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
            _burrowing = Countdown.Of(Values.BurrowUpdates);
            _doing = Doing.Burrowing;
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
