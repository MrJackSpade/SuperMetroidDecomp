using Engine.Actors;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game;

/// <summary>
/// One of the four lights of a special attack: what a full charge lets loose when power bombs are selected and
/// Samus carries just one of the wave, ice, spazer and plasma beams. Each kind is a class of its own, which moves its
/// lights its own way about her (<see cref="WaveSpecialAttack"/>, <see cref="IceSpecialAttack"/>,
/// <see cref="SpazerSpecialAttack"/>, <see cref="PlasmaSpecialAttack"/>); what all four share is here. While any is out
/// she can neither fire nor charge.
/// </summary>
[ModOverridable]
public abstract partial class SpecialAttack : Projectile
{
    /// <summary>
    /// Whether an attack of this light's kind is refused while <paramref name="first"/>, the light holding the first
    /// place of her shots, lives: the ice and plasma attacks start nothing while a light of their own kind is there, as
    /// the cartridge's routines for them look at that place's step. The wave and spazer attacks take the places over.
    /// </summary>
    /// <param name="first">The light that holds that place; null where a shot of another sort holds it, or nothing.</param>
    /// <returns>True where it is refused.</returns>
    public virtual bool RefusedBy(SpecialAttack? first) => false;

    /// <summary>The sound of the attack coming to its end, by name: the ice lights flying out, the spazer lights meeting, the wave lights going.</summary>
    [Export]
    public virtual string EndSound { get; set; } = "";

    /// <summary>How long the ice lights circle and the wave lights swing.</summary>
    protected const int Lifetime = 600;

    /// <summary>How long she is kept from firing each update a light is out.</summary>
    protected const int HoldUpdates = 2;

    /// <summary>Which of the attack's four lights it is, from 0, which is also the place it holds among her shots.</summary>
    protected virtual int Part { get; private set; }

    /// <summary>The way it lies from her, clockwise from straight up in 256ths of a turn; not used by a wave light.</summary>
    protected virtual int Angle { get; set; }

    /// <summary>How far that angle turns each update, less than nothing for anticlockwise.</summary>
    protected virtual int Turn { get; set; }

    /// <summary>How far from her, or from the point above her, it lies, in pixels.</summary>
    protected virtual int Radius { get; set; }

    /// <summary>How many updates it has been out.</summary>
    protected virtual int OutFor { get; private set; }

    /// <summary>The ability of the one beam its attack is of, whose shot it becomes when it is turned away.</summary>
    protected abstract string BeamShots { get; }

    /// <summary>Whether the shot it becomes when turned away is a charged one, as the attack was.</summary>
    protected virtual bool TurnsCharged => true;

    /// <summary>How long it holds her from firing on this update, asked before its step.</summary>
    protected virtual int HoldNow => HoldUpdates;

    /// <summary>Whether a light that goes on this update still holds her weapons and drops her charge.</summary>
    protected virtual bool HoldsAsItGoes => false;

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
        (Part, OutFor) = (part, 0);
        BeginOwn(facingRight, lights, values);
    }

    /// <summary>Sets the light going as its kind does, its part known.</summary>
    /// <param name="facingRight">Whether Samus faces right.</param>
    /// <param name="lights">The attack's four lights, this one among them, in order.</param>
    /// <param name="values">Her values.</param>
    protected abstract void BeginOwn(bool facingRight, IReadOnlyList<SpecialAttack> lights, SamusValues values);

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
    protected internal override void OnTurned(Player player, int across, int down)
    {
        ArgumentNullException.ThrowIfNull(player);
        bool charged = TurnsCharged;
        player.Weapons.Become(
            player, this, player.Weapons.Named(Data.Arsenal.Beam), charged ? [BeamShots, Data.Abilities.ChargeShots] : [BeamShots], charged, across, down);
        Leave(player.Room);
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (Launcher is not Player samus)
            throw new InvalidOperationException("A special attack belongs to the player who let it loose.");

        Velocity = PixelVelocity.Zero;
        BeforeFirstStep(samus);
        OutFor++;
        // The update the ice lights stop circling still holds her as their circling does, as the cartridge's does.
        int hold = HoldNow;
        StepLight(room, samus);

        // On each update a light lives on through, her wait before the next shot is set to the hold's, whatever it
        // stood at, and her charge is dropped. A light that goes on this update does neither, but a plasma light,
        // which does both before it is looked at.
        if (HasEnded && !HoldsAsItGoes)
            return;
        samus.Weapons.SetWait(hold);
        samus.Weapons.DropCharge();
    }

    /// <summary>What it does before its first step is counted; nothing but for a wave light, which takes its place.</summary>
    /// <param name="samus">Samus.</param>
    protected virtual void BeforeFirstStep(Player samus)
    {
    }

    /// <summary>Plays one update of the light, as its kind moves.</summary>
    /// <param name="room">The room, whose view it leaves.</param>
    /// <param name="samus">Samus, whom it stays about.</param>
    protected abstract void StepLight(Room room, Player samus);

    /// <summary>
    /// Widens an ice or plasma ring. The cartridge holds a ring's reach in one byte, so a ring still on screen as
    /// its reach passes 255 falls back onto Samus and grows outward again from what lies past it.
    /// </summary>
    /// <param name="step">How many pixels wider it grows each way.</param>
    protected virtual void GrowRing(int step) => Radius = (Radius + step) % 256;

    /// <summary>
    /// The shot a leading light becomes as it starts to fall: the trailing pair's, an uncharged shot with its own
    /// harm and pictures. Null for a light that falls as it is.
    /// </summary>
    public virtual ShotType? FallsAs { get; private set; }

    /// <summary>Says which shot it falls as once the attack lets it go.</summary>
    /// <param name="shot">The shot; null for none.</param>
    public virtual void FallAs(ShotType? shot) => FallsAs = shot;

    /// <summary>Puts the light at its angle and distance from her, or from a point above her.</summary>
    /// <param name="samus">Samus, by the whole pixel she is at.</param>
    /// <param name="above">How many pixels above her the point is; none for her own place.</param>
    protected virtual void Place(Player samus, int above)
    {
        // Each way it lies from her is the radius times the cartridge's own sine, cut toward nothing.
        Position = PixelPosition.FromWhole(
            samus.Position.X.Whole + Compatibility.CartridgeAngles.ReachCutShort(Angle, Radius),
            samus.Position.Y.Whole + Compatibility.CartridgeAngles.ReachCutShort(Angle - Turns.PerTurn / 4, Radius) - above);
    }

    /// <summary>Whether it lies past the view: more than 32 pixels beyond either side, or above its sixteenth row or below its last.</summary>
    /// <param name="room">The room, by where the game's view of it is.</param>
    /// <returns>True once it is past it.</returns>
    protected virtual bool HasLeftView(Room room)
    {
        int x = Position.X.Whole - room.Camera.Left, y = Position.Y.Whole - room.Camera.Top;
        return x < -32 || x >= 288 || y < 16 || y >= 256;
    }

    /// <summary>Asks for one of the attack's sounds, on the weapons' channel.</summary>
    /// <param name="room">The room whose game it is heard in.</param>
    /// <param name="sound">The sound's name; empty for none.</param>
    protected virtual void Sound(Room room, string sound)
    {
        if (sound.Length > 0)
            room.Sounds.Request(sound, channel: "weapons");
    }
}
