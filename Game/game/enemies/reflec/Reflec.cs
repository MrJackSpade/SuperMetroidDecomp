using Engine.Actors;
using Engine.Collision;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Reflec: a mirror that hangs where it is placed, facing one of eight ways, and turns Samus's shots another way. A beam,
/// a missile or a super missile goes on as a mirror along its face sends it, launched anew from where it met the Reflec. One
/// that flies along its face is spent on it as a dud. The burst of a bomb is a dud on it too, or is sent flying to the right
/// or straight down. Nothing harms it, and it does not harm her. The cartridge has it and places it in no room, and neither
/// does this game: it is here for mods to place (#5472).
/// </summary>
/// <remarks>
/// Its timelines are "facing_left", "facing_up_left" and so on round the eight ways, each its one picture. "glow" is the
/// steps its colours go through, over and over, which every Reflec of a room shows alike.
/// <para>Three things of the cartridge's are its faults. It works out whether a shot has come at its face or its back
/// ($A3:DDAE to $A3:DF19) and never looks at the answer, so it turns a shot that comes from either side: that is kept. Its
/// glow's colours are ten steps, of which it counts eight, so the glow jumps back to its start: that is kept too. And before
/// it shows a dud it asks whether its health is gone, but looks for its health in the wrong place ($A3:DC83), where it finds
/// whatever the room's first three enemies keep there: in some rooms, and from some ways, the shot is then gone with no dud
/// shown. That goes by the cartridge's memory, not by anything of the Reflec's, and is not here: it shows the dud it means to.</para>
/// <para>A shot it has turned hurts Samus too, as on the cartridge (#5472): it is turned on her
/// (<see cref="TurnsShotsOnTheirOwner"/>), and she takes it as <c>Samus.MeetOwnShots</c> says.</para>
/// <para>The burst of a bomb goes by the same table, as a shot flying up, which is what the cartridge has a bomb's way as.
/// Facing left or right it is a dud. Facing up and left or down and right the burst is sent to the right, and facing up or
/// down it is sent down (<see cref="BombBurst"/>), and it never hurts her. Facing up and right or down and left the cartridge
/// sends it to the left, and reads the animation it then shows from its working memory ($7E:012C), which holds nothing of the
/// Reflec's or the bomb's: what becomes of it is not settled by anything of the game's, so here it is a dud.</para>
/// </remarks>
[ModOverridable]
public partial class Reflec : Enemy, ITurnsShots
{
    /// <summary>The name its glow's colours are shown under.</summary>
    private const string GlowColours = "reflec_glow";

    /// <summary>What it turns.</summary>
    private static readonly HitKind[] Shots = [new(HitKinds.Beam), new(HitKinds.Missile), new(HitKinds.SuperMissile)];

    /// <summary>The ways it may face.</summary>
    public enum Ways
    {
        /// <summary>To the left: it sends a shot back across.</summary>
        Left,

        /// <summary>Up and to the left: it sends a shot flying right up, and one flying down to the left.</summary>
        UpLeft,

        /// <summary>Upward: it sends a shot back up or down.</summary>
        Up,

        /// <summary>Up and to the right: it sends a shot flying left up, and one flying down to the right.</summary>
        UpRight,

        /// <summary>To the right, which turns shots as facing left does.</summary>
        Right,

        /// <summary>Down and to the right, which turns shots as facing up and to the left does.</summary>
        DownRight,

        /// <summary>Downward, which turns shots as facing upward does.</summary>
        Down,

        /// <summary>Down and to the left, which turns shots as facing up and to the right does.</summary>
        DownLeft,
    }

    /// <inheritdoc/>
    public override ReflecValues Values => (ReflecValues)base.Values;

    /// <inheritdoc/>
    protected override ReflecValues NewValues() => new();

    /// <summary>The way it faces, for good.</summary>
    [Export]
    public virtual Ways Faces { get; set; }

    /// <summary>The steps of its glow; none until it is in a room.</summary>
    private ColourSteps? _glow;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Play(Faces switch
        {
            Ways.Left => "facing_left",
            Ways.UpLeft => "facing_up_left",
            Ways.Up => "facing_up",
            Ways.UpRight => "facing_up_right",
            Ways.Right => "facing_right",
            Ways.DownRight => "facing_down_right",
            Ways.Down => "facing_down",
            Ways.DownLeft => "facing_down_left",
            _ => throw new InvalidOperationException($"The Reflec \"{Name}\" faces {Faces}, which is no way."),
        });
        _glow = new ColourSteps(Values.Glow ?? throw new InvalidOperationException($"The Reflec \"{Name}\" has no data for its glow."), GlowColours);
        if (Visual is { } visual)
            _glow.ShowOn(visual);
        Glow();
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
    }

    /// <inheritdoc/>
    protected override void AfterTimeline() => Glow();

    /// <summary>
    /// Shows the step its glow has come to by the count that starts over with each passage between rooms, so that one that has
    /// been out of view, and has taken no turns there, glows as the others do.
    /// </summary>
    protected virtual void Glow() => _glow?.GoTo(Room.Session.Clock.ShortUpdates);

    /// <summary>Its touch does nothing to Samus, nor hers to it.</summary>
    /// <param name="part">Its collider that meets her, which makes no difference.</param>
    protected override void Touch(Collider part)
    {
    }

    /// <summary>
    /// Turns a shot that a mirror along its face sends another way, or the burst of a bomb that it sends right or down, and
    /// shows a dud for any other. After either no hit lands on it for some updates, and a shot that comes then passes it by.
    /// </summary>
    /// <param name="hit">What landed on it. One that is no shot and no bomb, as the grapple beam, is answered as its data says.</param>
    /// <param name="part">The part it landed on.</param>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        ArgumentNullException.ThrowIfNull(hit);
        bool isShot = hit.CarriesAny(Shots);
        if (IsDead || IsSafeFromHits || !(isShot || hit.Carries(new HitKind(HitKinds.Bomb))))
            return base.TakeHit(hit, part);
        HitResult result;
        (int Across, int Down) turned = TurnedWay(hit);
        if (turned != WayOf(hit) && (isShot || turned is (1, 0) or (0, 1)))
        {
            Sound(Values.TurnSound);
            result = HitResult.TurnedBack;
        }
        else
        {
            result = base.TakeHit(hit, part);
        }

        BeUnhittableFor(Values.UnhittableUpdates);
        return result;
    }

    /// <summary>A shot it turns is turned on Samus, whose shot it is, as on the cartridge ($A3:DC66).</summary>
    public virtual bool TurnsShotsOnTheirOwner => true;

    /// <summary>
    /// The way a mirror along its face sends a shot on, whichever side of the face it came from: the cartridge's table of what
    /// becomes of each way a shot flies ($A3:DCAE). One that flies along the face goes on as it was.
    /// </summary>
    /// <param name="hit">The hit of the shot.</param>
    /// <returns>1 for right or down, -1 for left or up, and 0 for neither.</returns>
    public virtual (int Across, int Down) TurnedWay(Hit hit)
    {
        ArgumentNullException.ThrowIfNull(hit);
        (int across, int down) = WayOf(hit);
        return Faces switch
        {
            Ways.Left or Ways.Right => (-across, down),
            Ways.Up or Ways.Down => (across, -down),
            Ways.UpLeft or Ways.DownRight => (-down, -across),
            _ => (down, across),
        };
    }

    /// <summary>
    /// The way a shot flies, by which ways across and down it was going. The lights of a special attack, a shinespark's echoes and
    /// the burst of a bomb were launched no way at all: the cartridge has them all fly up, but for the spazer attack's, which it
    /// has fly down.
    /// </summary>
    /// <param name="hit">The hit of the shot.</param>
    /// <returns>1 for right and -1 for left, and 1 for down and -1 for up; 0 for a way it does not fly.</returns>
    protected virtual (int Across, int Down) WayOf(Hit hit)
    {
        int across = Sign(hit.Direction.X), down = Sign(hit.Direction.Y);
        return (across, down) != (0, 0) ? (across, down) : (0, hit.Carries(new HitKind(HitKinds.Spazer)) ? 1 : -1);
    }

    /// <summary>1 for more than nothing, -1 for less, and 0 for nothing.</summary>
    /// <param name="distance">How far the shot goes along one axis.</param>
    /// <returns>1, -1 or 0.</returns>
    protected virtual int Sign(Pixels distance) => distance.IsZero ? 0 : distance.IsNegative ? -1 : 1;
}
