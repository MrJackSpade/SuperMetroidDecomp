using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Stoke: a miniature Crocomire that walks back and forth, turning at walls and where the floor ends, and now and
/// then, by chance, stops to spit a fireball the way it faces. The cartridge has it and places it in no room, and
/// neither does this game: it is here for mods to place (#5472).
/// </summary>
/// <remarks>
/// Its timelines are "walking_left" and "walking_right", which start with the cue "walk:left" or "walk:right" that sets
/// it walking that way, and "attacking_left" and "attacking_right", whose cue "fire:left" or "fire:right" spits and
/// whose walk after it has the walk's cue again. Its shot is "fireball".
/// </remarks>
[ModOverridable]
public partial class Stoke : Enemy
{
    /// <inheritdoc/>
    public override StokeValues Values => (StokeValues)base.Values;

    /// <inheritdoc/>
    protected override StokeValues NewValues() => new();

    /// <summary>
    /// How it feels for the floor: a whole solid block under any of it holds it up, and sloped ground is none, as the
    /// cartridge asks after its solid kinds of block alone.
    /// </summary>
    private static readonly MoveOptions FeelsFloor = Compatibility.CartridgeMoves.Enemy with { Slopes = SlopeTreatment.Ignore };

    /// <summary>How far it walks each update, as a number of pixels.</summary>
    [Export]
    public virtual double Speed { get; set; } = 0.5;

    /// <summary>Whether it walks on its turns: from the start, but for its attacks, until their timeline sets it walking again.</summary>
    private bool _walking;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _walking = true;
        Play(Facing == Facing.Left ? "walking_left" : "walking_right");
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        switch (cue)
        {
            case "walk:left" or "walk:right":
                _walking = true;
                Facing = cue == "walk:left" ? Facing.Left : Facing.Right;
                break;
            case "fire:left" or "fire:right":
                // It starts from exactly where the Stoke stands, with the part of a pixel its walk has left it.
                Facing way = cue == "fire:left" ? Facing.Left : Facing.Right;
                Fire("fireball", Position + PixelOffset.FromWhole(0, Values.MouthDrop),
                    new PixelVelocity(way.Toward(Shot("fireball").Speed), Pixels.Zero), keepsPartPixel: true);
                break;
            default:
                base.OnCue(cue);
                break;
        }
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (!_walking)
            return;

        // A step off the end of the floor is not taken back: it turns where the step has left it, and never falls.
        bool left = Facing == Facing.Left;
        if (MoveAcrossBy(Facing.Toward(Pixels.FromNumber(Speed))).Blocked || !IsOverFloor)
            Play(left ? "walking_right" : "walking_left", restart: true);

        // One number is drawn every update of its walk, and with how long it has lived settles whether it attacks.
        if (((Random.Draw().Part(0, 8) + Updates) & 255) >= Values.AttackChances)
            return;

        // The cartridge's fault, kept: on the update it turns round it attacks the way it was going, and the attack takes
        // the place of the turn. So it spits at the wall, or out over the edge, and then walks on that way before it turns.
        // Past an edge that leaves it with no floor on either side of its next step, where it turns on every update, a
        // step one way and a step back, until an attack begun toward the floor walks it back over it.
        _walking = false;
        Play(left ? "attacking_left" : "attacking_right", restart: true);
    }

    /// <summary>Whether a solid block lies under any of it, within its reach for the floor.</summary>
    protected virtual bool IsOverFloor => Room.Mover.TryDown(MovingBody(), Pixels.FromWhole(Values.FloorReach), FeelsFloor, out _).Blocked;
}
