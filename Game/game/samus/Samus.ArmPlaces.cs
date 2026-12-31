using Engine.Configuration;
using System.Collections.ObjectModel;
using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <content>Where her shots, her grapple beam and the flares at the end of her arm cannon leave her, by how she stands, faces and aims.</content>
public partial class Samus
{
    /// <summary>Where the grapple beam starts from her place, in pixels: by stance, facing and aim, as shots do.</summary>
    private AimedPlaces _grappleOrigins = AimedPlaces.None;

    /// <summary>Where the flare at the end of her arm cannon lies from her place: by stance, facing and aim, and while she turns by the aim the turn holds.</summary>
    private AimedPlaces _flarePlaces = AimedPlaces.None;

    /// <summary>Where that flare lies from her place while she turns, by how the turn holds her arm: "up", "neutral" or "down".</summary>
    private readonly Dictionary<string, Vector2I> _flareTurningPlaces = new(StringComparer.Ordinal);

    /// <summary>Where the grapple's flare lies from her place, and so where its line is laid from: by stance, facing and aim.</summary>
    private AimedPlaces _grappleFlarePlaces = AimedPlaces.None;

    /// <summary>How many pixels higher than her places say her arm is held, by her look, or by her look and her hold with "_" between.</summary>
    private readonly Dictionary<string, int> _shotHeights = new(StringComparer.Ordinal);

    /// <summary>
    /// The names in her shot heights of the heights she fires from while settling from a landing, while a jump
    /// gathers, and while she crouches down and stands up.
    /// </summary>
    private const string LandingHeights = "landing", JumpStartHeights = "jump_start",
        CrouchChangeHeights = "changing_to_crouch", StandChangeHeights = "changing_to_stand";

    /// <summary>
    /// Where a shot starts: from her middle, raised by how high the pose she is in holds her arm, at the place her
    /// arm points for the way she faces and aims.
    /// </summary>
    public override PixelPosition MuzzlePoint
    {
        get
        {
            // A shot leaves her arm from a whole pixel: the fraction of a pixel her own place has is not the shot's.
            // What she lays as a ball is laid at the whole pixel she is at, as the cartridge's bomb and Power Bomb
            // take her place's whole words.
            // A shot handed out of a moonwalk's turn leaves from the muzzle of the way it is handed.
            PixelPosition at = Origin(Muzzles, way: HandedWay);
            return PixelPosition.FromWhole(at.X.Whole, at.Y.Whole);
        }
    }

    /// <summary>Where her grapple beam starts: as a shot does, at the places her data gives the line.</summary>
    public virtual PixelPosition GrapplePoint => Origin(_grappleOrigins);

    /// <summary>
    /// Where the grapple's line leaves a standing body from its place, for the way she faces and aims, with nothing
    /// taken off for how high her pose holds her: what a line that holds her in place puts her by.
    /// </summary>
    public virtual PixelOffset StandingGrappleOrigin =>
        _grappleOrigins.At("standing", Facing, Aim) is { } offset
            ? PixelOffset.FromWhole(offset.X, offset.Y)
            : throw new InvalidOperationException($"Samus's data gives the grapple no place to leave a standing body aiming {Aim.Word()}.");

    /// <summary>
    /// The place of <paramref name="origins"/> for how she stands, faces and aims, raised by how high her pose holds her
    /// arm. Her running places hold while she runs, and while she moonwalks aiming diagonally up. Given a
    /// <paramref name="way"/>, the place is that of its facing and aim in place of hers.
    /// </summary>
    /// <param name="origins">The places, by stance, facing and aim; where none is given for hers, the engine's own muzzle is taken.</param>
    /// <param name="moonwalkRuns">Whether a moonwalk aiming diagonally up takes the running places.</param>
    /// <param name="way">The facing and aim to take in place of hers; null for hers.</param>
    /// <returns>The place in the room, as she stands now; her own place in the morph ball.</returns>
    protected virtual PixelPosition Origin(AimedPlaces origins, bool moonwalkRuns = true,
        (Facing Facing, Aim Aim)? way = null)
    {
        // In the morph ball there is no arm to fire from: what she lays, she lays where she is.
        if (Form == Crawling)
            return Position;
        (Facing faces, Aim aims) = way ?? (Facing, Aim);
        string stance = State is RunningState || (moonwalkRuns && State is MoonwalkingState && Aim == Aim.DiagonalUp) ? "running" : "standing";
        return origins.At(stance, faces, aims) is { } offset ? Raised(offset, way?.Aim) : MuzzleAtBodysEdge;
    }

    /// <summary>
    /// Whether her pose holds her arm cannon out, so that what shows at its end shows: standing, running, crouching,
    /// in a plain jump or a fall, moonwalking and turning; not in the ball, a spin or a wall jump, nor while she is
    /// thrown, held, facing forward or doing anything else that keeps her from firing.
    /// </summary>
    public virtual bool HoldsArmOut =>
        Form != Crawling && State is StandingState or RunningState or CrouchingState or JumpingState or FallingState or MoonwalkingState or TurningState or AirTurningState;

    /// <summary>
    /// Where the flare at the end of her arm cannon lies: at the place her data gives it for how she stands, faces
    /// and aims, raised as a shot's start is. Its running places hold only while she runs; while she turns it lies at
    /// the place of the aim the turn holds, the same whichever way she turns.
    /// </summary>
    public virtual PixelPosition FlarePoint
    {
        get
        {
            if (State is not (TurningState or AirTurningState))
                return Origin(_flarePlaces, moonwalkRuns: false);
            string held = Aim switch { Aim.Up or Aim.DiagonalUp => "up", Aim.Forward => "neutral", _ => "down" };
            return _flareTurningPlaces.TryGetValue(held, out Vector2I turning)
                ? Raised(turning)
                : throw new InvalidOperationException($"Samus's data gives the flare no place while she turns aiming {held}.");
        }
    }

    /// <summary>
    /// Where the flare of her grapple beam lies, and its line is laid from. Swinging, it is the point her body hangs
    /// from. Held in place by the line, it is the place her data gives the flare for a standing body, as it stands.
    /// Otherwise, as the line reaches out, it is that place for how she stands, faces and aims, raised as a shot's
    /// start is; the running places hold only while she runs.
    /// </summary>
    public virtual PixelPosition GrappleFlarePoint => State switch
    {
        GrapplingState { RopeStart: { } hangsFrom } => hangsFrom,
        GrappleLockedState => _grappleFlarePlaces.At("standing", Facing, Aim) is { } standing
                ? Position + PixelOffset.FromWhole(standing.X, standing.Y)
                : throw new InvalidOperationException($"Samus's data gives the grapple's flare no place on a standing body aiming {Aim.Word()}."),
        _ => Origin(_grappleFlarePlaces, moonwalkRuns: false),
    };

    /// <summary>
    /// A place her data gives from her own, raised by how high her pose holds her arm; for a shot handed to her turn,
    /// by the height of the <paramref name="handedAim"/> it was handed with, as the cartridge's turn took its pose from it.
    /// </summary>
    /// <param name="offset">How far right and down of her place it is before it is raised, in pixels.</param>
    /// <param name="handedAim">The aim of the shot handed to her turn; null for how she holds her weapon now.</param>
    /// <returns>The place in the room.</returns>
    protected virtual PixelPosition Raised(Vector2I offset, Aim? handedAim = null)
    {
        // Settling from a landing, gathering a jump, crouching down and standing up hold her arm at heights of their
        // own, as the cartridge's poses do; the turn a moonwalk makes with the jump has its own look, and its heights
        // with it. Coming out of the ball is a change she cannot fire through, and has none. On the update after a knockback
        // set her down on her feet she holds the cartridge's landing pose its knockback ends in ($91:E9BD), and fires from it.
        string look = State switch
        {
            StandingState { IsSettling: true } => LandingHeights,
            StandingState when MovedAs is KnockedBackState => LandingHeights,
            JumpingState jump when ReferenceEquals(jump, _gatheringJump) => JumpStartHeights,
            ChangingPostureState { CanAttack: true, Then: CrouchingState } => CrouchChangeHeights,
            ChangingPostureState { CanAttack: true, Then: StandingState } => StandChangeHeights,
            _ => SamusLooks.Of(this),
        };
        string hold = handedAim is { } handed ? handed.Word() : HoldName;
        int height = _shotHeights.TryGetValue($"{look}_{hold}", out int aimed) ? aimed : _shotHeights.GetValueOrDefault(look, 0);
        return Position + PixelOffset.FromWhole(offset.X, offset.Y - height);
    }
}
