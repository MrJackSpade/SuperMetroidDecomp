using Engine.Actors;
using Engine.Actors.Components;
using Engine.Mods;
using Engine.Shared;
using Engine.World;

namespace Game;

/// <summary>
/// One of the two echoes of Samus thrown off as a shinespark ends. While she is held where she crashed they circle
/// her, out and round and back in, doing no harm; then they are let go, and fly straight out from her, hurting what
/// they pass through, until they have left the screen. One still on the screen when it has flown 256 pixels out is
/// back on her and flies out again, as the cartridge places it by its distance counted within 256. It has no picture
/// of its own: it repeats the whole picture her body last showed, in her colours, and only on the clock's odd updates.
/// </summary>
[ModOverridable]
public partial class ShinesparkEcho : Projectile
{
    /// <summary>What a flying echo's distance from her is counted within.</summary>
    private const int ReachCountedWithin = 256;

    /// <summary>The way it lies from her, clockwise from straight up in 256ths of a turn.</summary>
    private int _angle;

    /// <summary>How far it lies from her, in pixels; flying, how far it has flown in all.</summary>
    private int _radius;

    /// <summary>Whether it has been let go and flies out, and not circles her.</summary>
    private bool _flying;

    /// <summary>What draws it, repeating her body's picture; null before it is launched.</summary>
    private ActorVisual? _picture;

    /// <summary>What the first echo leaves its height to on each update it flies; none for the second.</summary>
    private CrashOrbitTravel? _leavesHeightTo;

    /// <summary>Puts the echo at an angle and distance from her, while it circles.</summary>
    /// <param name="samus">Samus, held where she crashed.</param>
    /// <param name="angle">The way it lies from her, clockwise from straight up in 256ths of a turn.</param>
    /// <param name="radius">How far from her it lies, in pixels.</param>
    public virtual void Circle(Player samus, int angle, int radius)
    {
        ArgumentNullException.ThrowIfNull(samus);
        (_angle, _radius, _flying) = (angle, radius, false);
        Place(samus);
    }

    /// <summary>Lets the echo go, straight out from her at an angle; the first leaves its height to <paramref name="leavesHeightTo"/> as it flies.</summary>
    /// <param name="angle">The way it flies, clockwise from straight up in 256ths of a turn.</param>
    /// <param name="leavesHeightTo">What the next crash's echoes count their circling on from; null for the second echo.</param>
    public virtual void Fly(int angle, CrashOrbitTravel? leavesHeightTo) =>
        (_angle, _radius, _flying, _leavesHeightTo) = (angle, 0, true, leavesHeightTo);

    /// <inheritdoc/>
    protected override bool DeliversHitNow => _flying && base.DeliversHitNow;

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        _picture = new ActorVisual { Name = "Picture" };
        AddChild(_picture);
        _picture.Bind(room.Content);
    }

    /// <summary>
    /// Turned away, it becomes an ordinary shot of her beam flying the turned way, as the cartridge sets up afresh
    /// any shot of the beam's family that is turned: the shot of the beams an echo carries, the wave and the plasma,
    /// uncharged, whatever she has on. It takes nothing of her movement, and sets off from the whole pixel the echo is
    /// at. It holds the echo's place among her shots, and the echo is gone.
    /// </summary>
    /// <param name="player">Samus, among whose shots the beam takes its place.</param>
    /// <param name="across">The way it is turned across: -1 for left, 1 for right, 0 for neither.</param>
    /// <param name="down">The way it is turned down: -1 for up, 1 for down, 0 for neither.</param>
    protected internal override void OnTurned(Player player, int across, int down)
    {
        ArgumentNullException.ThrowIfNull(player);
        player.Weapons.Become(
            player, this, player.Weapons.Named(Data.Arsenal.Beam), [Data.Abilities.WaveShots, Data.Abilities.PlasmaShots], charged: false, across, down);
        Leave(player.Room);
    }

    /// <summary>Tells those that follow her of each enemy it struck (<see cref="ISamusFollower.EchoStruck"/>).</summary>
    /// <param name="room">The room it is in.</param>
    /// <param name="target">What the hit landed on.</param>
    /// <param name="result">What the target made of it.</param>
    protected override void OnMetTarget(Room room, IHittable target, HitResult result)
    {
        base.OnMetTarget(room, target, result);
        if (Launcher is not Samus samus || target is not Engine.Actors.Enemy enemy || result == HitResult.Ignored)
            return;
        foreach (ISamusFollower follower in samus.Followers)
            follower.EchoStruck(enemy, result);
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        Velocity = PixelVelocity.Zero;

        // It is shown as she was last shown, on the clock's odd updates.
        if (_picture is { } picture && Launcher is Samus shown && shown.GetNodeOrNull<SamusVisual>("Visual") is { } visual)
            visual.ShowEchoOn(shown, picture, shows: room.Clock.Updates % 2 != 0);
        if (!_flying || Launcher is not Player samus)
            return;

        // It is always placed from where she is now: it is an echo of her, not a shot with a course of its own.
        _radius += 8;
        Place(samus);
        int x = Position.X.Whole - room.Camera.Left, y = Position.Y.Whole - room.Camera.Top;
        bool onScreen = x >= 0 && x < 256 && y >= 0 && y < 256;
        if (onScreen)
            _leavesHeightTo?.LeaveHeight(Position.Y.Whole);
        else
            _leavesHeightTo?.Clear();
        if (!onScreen)
            Leave(room);
    }

    /// <summary>Takes the echo away, for a shinespark that ends some other way.</summary>
    /// <param name="room">The room it leaves; one that has ended already is let be.</param>
    public virtual void Dismiss(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        if (!HasEnded)
            Leave(room);
    }

    /// <summary>Puts it at its angle and distance from where she is now.</summary>
    /// <param name="samus">Samus, by the whole pixel she is at.</param>
    protected virtual void Place(Player samus)
    {
        // Flying, it is placed by how far it has flown counted within 256.
        // Each way it lies from her is the reach times the cartridge's own sine, cut toward nothing.
        int reach = _flying ? _radius % ReachCountedWithin : _radius;
        Position = PixelPosition.FromWhole(
            samus.Position.X.Whole + Compatibility.CartridgeAngles.ReachCutShort(_angle, reach),
            samus.Position.Y.Whole + Compatibility.CartridgeAngles.ReachCutShort(_angle - Turns.PerTurn / 4, reach));
    }
}
