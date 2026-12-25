using Engine.Actors;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game;

/// <summary>
/// One of the four lights of a special attack: what a full charge lets loose when power bombs are selected and
/// Samus carries just one of the wave, ice, spazer and plasma beams. Each kind moves its lights its own way about
/// her: the ice ones circle her and then fly outward; the plasma ones swell out, draw in and burst away; the spazer
/// ones wheel overhead, meet and rain down; the wave ones swing to and fro through her like weights on springs.
/// While any is out she can neither fire nor charge.
/// </summary>
[ModOverridable]
public partial class SpecialAttack : Projectile
{
    /// <summary>The kinds of special attack.</summary>
    public enum Kinds
    {
        /// <summary>Lights that swing through her.</summary>
        Wave,

        /// <summary>Lights that circle her, then fly outward.</summary>
        Ice,

        /// <summary>Lights that wheel overhead and rain down.</summary>
        Spazer,

        /// <summary>A ring of lights that swells, draws in and bursts away.</summary>
        Plasma,
    }

    /// <summary>Which kind this light belongs to.</summary>
    [Export]
    public virtual Kinds Kind { get; set; }

    /// <summary>
    /// Whether an attack of this light's kind is refused while <paramref name="first"/>, the light holding the first
    /// place of her shots, lives: the ice and plasma attacks start nothing while a light of their own kind is there, as
    /// the cartridge's routines for them look at that place's step. The wave and spazer attacks take the places over.
    /// </summary>
    /// <param name="first">The light that holds that place; null where a shot of another sort holds it, or nothing.</param>
    /// <returns>True where it is refused.</returns>
    public virtual bool RefusedBy(SpecialAttack? first) => Kind is Kinds.Ice or Kinds.Plasma && first?.Kind == Kind;

    /// <summary>The sound of the attack coming to its end, by name: the ice lights flying out, the spazer lights meeting, the wave lights going.</summary>
    [Export]
    public virtual string EndSound { get; set; } = "";

    /// <summary>The sound of the wave lights swinging back through her.</summary>
    [Export]
    public virtual string PulseSound { get; set; } = "";

    /// <summary>How far the light has got, of the steps its kind goes through; a wave light stays at the first.</summary>
    protected internal enum Stage
    {
        /// <summary>An ice light circles her, a plasma one swells out, and a spazer one wheels half-way round her.</summary>
        First,

        /// <summary>An ice light flies outward, a plasma one draws in, and a spazer one wheels in toward a point overhead.</summary>
        Second,

        /// <summary>A plasma light bursts away, and a spazer one wheels out again from that point.</summary>
        Third,

        /// <summary>A spazer light falls.</summary>
        Last,
    }

    /// <summary>How long the ice lights circle and the wave lights swing.</summary>
    private const int Lifetime = 600;

    /// <summary>How long she is kept from firing each update a light is out.</summary>
    private const int HoldUpdates = 2;

    /// <summary>Where each wave light starts, from her.</summary>
    private static readonly (int X, int Y)[] WaveStarts = [(128, 128), (128, -128), (-128, -128), (-128, 128)];

    /// <summary>Which of the attack's four lights it is, from 0, which is also the place it holds among her shots.</summary>
    private int _part;

    /// <summary>The way it lies from her, clockwise from straight up in 256ths of a turn; not used by a wave light.</summary>
    private int _angle;

    /// <summary>How far that angle turns each update, less than nothing for anticlockwise.</summary>
    private int _turn;

    /// <summary>How far from her, or from the point above her, it lies, in pixels.</summary>
    private int _radius;

    /// <summary>How many updates it has been out.</summary>
    private int _age;

    /// <summary>How long an ice light holds her from firing on each update it circles.</summary>
    private int _circleHold = HoldUpdates;

    /// <summary>How far the light has got.</summary>
    private Stage _stage;

    /// <summary>The speed a wave light swings at, which it moves by itself; nothing for any other.</summary>
    private PixelVelocity _swing;

    /// <summary>The other spazer light that wheels the same way, which goes with this one; null for another kind.</summary>
    private SpecialAttack? _partner;

    /// <summary>
    /// Sets the light going as the <paramref name="part"/>th of its four, turning the way Samus faces. A spazer light
    /// is paired with the other of <paramref name="lights"/> that wheels its way. An ice light circles her as far and
    /// holds her as long as her <paramref name="values"/> give.
    /// </summary>
    /// <param name="part">Which of the four it is, from 0 to 3.</param>
    /// <param name="facingRight">Whether Samus faces right, when the ice and plasma lights turn clockwise.</param>
    /// <param name="lights">The attack's four lights, this one among them, in order.</param>
    /// <param name="values">Her values, for the ice attack's circle.</param>
    public virtual void Begin(int part, bool facingRight, IReadOnlyList<SpecialAttack> lights, SamusValues values)
    {
        ArgumentNullException.ThrowIfNull(lights);
        ArgumentNullException.ThrowIfNull(values);
        if (part is < 0 or > 3)
            throw new ArgumentOutOfRangeException(nameof(part), part, "A special attack has four lights.");
        if (lights.Count != 4)
            throw new ArgumentException("A special attack has four lights.", nameof(lights));
        (_part, _age, _stage, _swing) = (part, 0, Stage.First, PixelVelocity.Zero);
        _partner = Kind == Kinds.Spazer ? lights[part ^ 2] : null;
        switch (Kind)
        {
            case Kinds.Ice:
                (_angle, _radius, _turn) = (part * 64, values.IceSpecialAttackCircleRadius, facingRight ? 4 : -4);
                _circleHold = values.IceSpecialAttackCircleHoldUpdates;
                break;
            case Kinds.Plasma:
                (_angle, _radius, _turn) = (part * 64, 40, facingRight ? 4 : -4);
                break;
            case Kinds.Spazer:
                // Two wheel one way and two the other.
                (_angle, _radius, _turn) = (0, 40, part % 2 == 0 ? 4 : -4);
                Direction = "down";
                break;
            case Kinds.Wave:
                break;
            default:
                throw new InvalidOperationException($"There is no special attack of kind {Kind}.");
        }
    }

    /// <summary>
    /// Turned away, it becomes an ordinary shot of her beam flying the turned way, as the cartridge sets up afresh
    /// any shot of the beam's family that is turned: the shot of the one beam its attack is of, charged as the
    /// attack was, but for a spazer light of the trailing pair, and a leading one that has begun to fall, which
    /// carry the spazer uncharged. It takes nothing of her movement, and sets off from a whole pixel, the part of one a
    /// wave light swings through left behind. It holds the light's place among her shots, and the light is gone as one that
    /// has ended: its partner, spent later, empties that place whatever holds it, as on the cartridge.
    /// </summary>
    /// <param name="player">Samus, among whose shots the beam takes its place.</param>
    /// <param name="across">The way it is turned across: -1 for left, 1 for right, 0 for neither.</param>
    /// <param name="down">The way it is turned down: -1 for up, 1 for down, 0 for neither.</param>
    protected override void OnTurned(Player player, int across, int down)
    {
        ArgumentNullException.ThrowIfNull(player);
        string beam = Kind switch
        {
            Kinds.Wave => Data.Abilities.WaveShots,
            Kinds.Ice => Data.Abilities.IceShots,
            Kinds.Spazer => Data.Abilities.SpazerShots,
            Kinds.Plasma => Data.Abilities.PlasmaShots,
            _ => throw new InvalidOperationException($"There is no special attack of kind {Kind}."),
        };
        bool charged = Kind != Kinds.Spazer || (_part < 2 && _stage != Stage.Last);
        player.Weapons.Become(
            player, this, player.Weapons.Named(Data.Arsenal.Beam), charged ? [beam, Data.Abilities.ChargeShots] : [beam], charged, across, down);
        Leave(player.Room);
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (Launcher is not Player samus)
            throw new InvalidOperationException("A special attack belongs to the player who let it loose.");

        Velocity = PixelVelocity.Zero;
        // A wave light starts at whole pixels from hers: the part of a pixel she is at is not its own.
        if (_age == 0 && Kind == Kinds.Wave)
            Position = PixelPosition.FromWhole(samus.Position.X.Whole + WaveStarts[_part].X, samus.Position.Y.Whole + WaveStarts[_part].Y);
        _age++;
        // The update the ice lights stop circling still holds her as their circling does, as the cartridge's does.
        int hold = Kind == Kinds.Ice && _stage == Stage.First ? _circleHold : HoldUpdates;
        switch (Kind)
        {
            case Kinds.Ice:
                StepIce(room, samus);
                break;
            case Kinds.Plasma:
                StepPlasma(room, samus);
                break;
            case Kinds.Spazer:
                StepSpazer(room, samus);
                break;
            default:
                StepWave(room, samus);
                break;
        }

        // On each update a light lives on through, her wait before the next shot is set to the hold's, whatever it
        // stood at, and her charge is dropped. A light that goes on this update does neither, but a plasma light,
        // which does both before it is looked at.
        if (HasEnded && Kind != Kinds.Plasma)
            return;
        samus.Weapons.SetWait(hold);
        samus.Weapons.DropCharge();
    }

    /// <summary>Plays one update of an ice light: it circles her for its lifetime, then flies outward until it leaves the view.</summary>
    /// <param name="room">The room, whose view it leaves.</param>
    /// <param name="samus">Samus, whom it stays about wherever she goes.</param>
    protected virtual void StepIce(Room room, Player samus)
    {
        Place(samus, 0);
        if (_stage == Stage.First)
        {
            _angle += _turn;
            if (_age < Lifetime)
                return;

            // Their circling done, they fly outward.
            (_stage, _radius) = (Stage.Second, 40);
            Sound(room, EndSound);
            return;
        }

        if (HasLeftView(room))
        {
            Leave(room);
            return;
        }

        _angle += _turn;
        GrowRing(8);
    }

    /// <summary>Plays one update of a plasma light, turning about her: its ring swells, draws in, and bursts away out of the view.</summary>
    /// <param name="room">The room, whose view it leaves.</param>
    /// <param name="samus">Samus, whom it stays about wherever she goes.</param>
    protected virtual void StepPlasma(Room room, Player samus)
    {
        Place(samus, 0);
        _angle += _turn;
        switch (_stage)
        {
            case Stage.First:
                GrowRing(4);
                if (_radius >= 192)
                    _stage = Stage.Second;
                break;
            case Stage.Second:
                _radius -= 4;
                if (_radius < 45)
                    _stage = Stage.Third;
                break;
            default:
                if (HasLeftView(room))
                    Leave(room);
                else
                    GrowRing(4);
                break;
        }
    }

    /// <summary>
    /// Widens an ice or plasma ring. The cartridge holds a ring's reach in one byte, so a ring still on screen as
    /// its reach passes 255 falls back onto Samus and grows outward again from what lies past it.
    /// </summary>
    /// <param name="step">How many pixels wider it grows each way.</param>
    protected virtual void GrowRing(int step) => _radius = (_radius + step) % 256;

    /// <summary>
    /// Plays one update of a spazer light: it wheels half-way round her, meets the others overhead, wheels out and
    /// falls; one that comes near the view's top falls at once.
    /// </summary>
    /// <param name="room">The room, by whose view it falls and is gone.</param>
    /// <param name="samus">Samus, whom it stays about until it falls.</param>
    protected virtual void StepSpazer(Room room, Player samus)
    {
        switch (_stage)
        {
            case Stage.First:
                // They wheel half-way round her, then leap out wide above her.
                Place(samus, 0);
                _angle += _turn;
                if (Turns.Wrap(_angle) == 128)
                    (_stage, _radius, _turn, Direction) = (Stage.Second, 160, _turn / 2, "up");
                break;

            case Stage.Second:
                // They wheel in toward a point overhead and meet there.
                Place(samus, 114);
                if (Position.Y.Whole - room.Session.Camera.Top < 16)
                {
                    BeginFall();
                    break;
                }

                _angle += _turn;
                _radius -= 5;
                if (_radius > 0)
                    break;
                (_radius, _turn, _angle, _stage) = (0, -_turn, _angle + 128, Stage.Third);
                if (_part == 0)
                    Sound(room, EndSound);
                break;

            case Stage.Third:
                // They wheel out again, and fall.
                Place(samus, 114);
                if (Position.Y.Whole - room.Session.Camera.Top < 16)
                {
                    BeginFall();
                    break;
                }

                _angle += _turn;
                _radius += 5;
                if (_radius >= 96)
                    BeginFall();
                break;

            default:
                // It falls, and is gone once that has taken it far enough below the view's top.
                Position += PixelOffset.FromWhole(0, 8);
                if (Position.Y.Whole - room.Session.Camera.Top >= 248)
                    Leave(room);
                break;
        }
    }

    /// <summary>
    /// A spazer light spent before it falls takes its partner with it; and with its partner already gone it empties
    /// the partner's place among her shots all the same, whatever shot of hers has taken that place since.
    /// </summary>
    /// <param name="room">The room it was spent in, which its partner leaves too.</param>
    protected override void OnEnded(Room room)
    {
        // A wave light that is spent, and an ice light spent while it still circles, are heard going as they are
        // when their time is up.
        if (Kind == Kinds.Wave || (Kind == Kinds.Ice && _stage == Stage.First))
            Sound(room, EndSound);
        if (_partner is not { } partner || _stage == Stage.Last)
            return;
        // The partner goes there and then, on this light's own step: one that comes before it among her shots has
        // had its step on this update, and held her weapons by it; one that comes after has not, and has none.
        if (!partner.HasEnded)
            partner.Leave(room);
        else
            ((Samus)room.Player).ClearShotPlace(_part ^ 2);
    }

    /// <summary>
    /// The shot a leading light becomes as it starts to fall: the trailing pair's, an uncharged shot with its own
    /// harm and pictures. Null for a light that falls as it is.
    /// </summary>
    public virtual ShotType? FallsAs { get; set; }

    /// <summary>Has a spazer light fall from where it is, the leading pair stepping right and the trailing pair left, as the shot it falls as.</summary>
    protected virtual void BeginFall()
    {
        Position += PixelOffset.FromWhole(_part < 2 ? 16 : -16, 0);
        (_stage, Direction) = (Stage.Last, "down");
        if (FallsAs is { } echo)
            BecomeShotOf(echo);
        else
            RestartTrail();
    }

    /// <summary>
    /// Plays one update of a wave light, which swings through her and back for its lifetime. The last of the four is
    /// heard each time its swing across turns about.
    /// </summary>
    /// <param name="room">The room it is heard in and leaves.</param>
    /// <param name="samus">Samus, toward whose whole pixel it is drawn.</param>
    protected virtual void StepWave(Room room, Player samus)
    {
        if (_age >= Lifetime)
        {
            Sound(room, EndSound);
            Leave(room);
            return;
        }

        // Each is drawn toward her along each axis, and so swings through her and back.
        Pixels before = _swing.X;
        _swing = _swing.WithX(Drawn(_swing.X, samus.Position.X.Whole - Position.X.Whole));
        Position = new PixelPosition(Position.X + _swing.X, Position.Y);
        _swing = _swing.WithY(Drawn(_swing.Y, samus.Position.Y.Whole - Position.Y.Whole));
        Position = new PixelPosition(Position.X, Position.Y + _swing.Y);
        if (_part == 3 && before.IsNegative != _swing.X.IsNegative)
            Sound(room, PulseSound);
    }

    /// <summary>A speed drawn a little further toward where she is, up to its limit.</summary>
    /// <param name="speed">The speed along one axis, less than nothing for left or up.</param>
    /// <param name="toward">How far she is along it, in whole pixels: less than nothing for left or up of it.</param>
    /// <returns>The speed after the pull.</returns>
    protected virtual Pixels Drawn(Pixels speed, int toward)
    {
        Pixels limit = Pixels.FromWhole(8), gain = Pixels.FromNumber(0.25);
        if (toward < 0)
            return speed > -limit ? speed - gain : speed;
        return speed < limit ? speed + gain : speed;
    }

    /// <summary>Puts the light at its angle and distance from her, or from a point above her.</summary>
    /// <param name="samus">Samus, by the whole pixel she is at.</param>
    /// <param name="above">How many pixels above her the point is; none for her own place.</param>
    protected virtual void Place(Player samus, int above)
    {
        // Each way it lies from her is the radius times the cartridge's own sine, cut toward nothing.
        Position = PixelPosition.FromWhole(
            samus.Position.X.Whole + Compatibility.CartridgeAngles.ReachCutShort(_angle, _radius),
            samus.Position.Y.Whole + Compatibility.CartridgeAngles.ReachCutShort(_angle - Turns.PerTurn / 4, _radius) - above);
    }

    /// <summary>Whether it lies past the view: more than 32 pixels beyond either side, or above its sixteenth row or below its last.</summary>
    /// <param name="room">The room, by where the game's view of it is.</param>
    /// <returns>True once it is past it.</returns>
    protected virtual bool HasLeftView(Room room)
    {
        int x = Position.X.Whole - room.Session.Camera.Left, y = Position.Y.Whole - room.Session.Camera.Top;
        return x < -32 || x >= 288 || y < 16 || y >= 256;
    }

    /// <summary>Asks for one of the attack's sounds, on the weapons' channel.</summary>
    /// <param name="room">The room whose game it is heard in.</param>
    /// <param name="sound">The sound's name; empty for none.</param>
    protected virtual void Sound(Room room, string sound)
    {
        if (sound.Length > 0)
            room.Session.Sounds.Request(sound, channel: "weapons");
    }
}
