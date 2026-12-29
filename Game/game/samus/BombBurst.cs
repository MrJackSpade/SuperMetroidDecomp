using Engine.Actors;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;

namespace Game;

/// <summary>
/// The burst one of Samus's bombs leaves. Its settings do all it does where it burst. What is its own is what becomes of it
/// where a Reflec sends it on (#5472): a burst flying to the right as the explosion of her beam, or down as the explosion of
/// her missile. That one flies as a missile does and strikes the room as one, for as long as the explosion plays, and hits
/// as the bomb did. It holds the bomb's place, and leaves nothing.
/// </summary>
/// <remarks>
/// The cartridge sets up a turned bomb as a turned missile ($90:BE2F), and reads its animation from a table a bomb has only
/// one entry in: the entries right and down lie in the next tables, those of the two explosions ($93:867B and $93:867F).
/// As a turned missile it gets its speed on the update after it was turned, with what it then takes of her movement
/// ($90:B2F6, #5651).
/// <para>The beam's explosion is shown in the colours of the beams she has on, but for the wave beam's: a shot of those
/// passes through walls and has no explosion here, so it is shown as without it.</para>
/// </remarks>
[ModOverridable]
public partial class BombBurst : Projectile
{
    /// <summary>
    /// The speed it sets off at, before what it takes of her movement: the cartridge starts a turned missile's count at 240,
    /// adds the 256 that says it has set off, and takes the sum as its speed, in 256ths of a pixel ($90:BE39, $90:B303).
    /// </summary>
    private static readonly Pixels SentSpeed = Pixels.FromNumber((240 + 256) / 256.0);

    /// <summary>
    /// The width and height of a beam's explosion and of a missile's, in pixels. The cartridge's beam's explosion is its
    /// middle point alone; this is the least a projectile that meets anything may be.
    /// </summary>
    private const int BeamExplosionSize = 2, MissileExplosionSize = 16;

    /// <summary>Whether it is one that was sent on, and flies.</summary>
    private bool _sent;

    /// <summary>Whose it is and the way it was sent on, until it sets off that way on its next update; null for one not just sent on.</summary>
    private (Samus Samus, int Across, int Down)? _toSetOff;

    /// <summary>
    /// It strikes no shot of the enemies', sent on or not: the cartridge tries their shots against none of her bombs,
    /// lying or bursting ($A0:99B0), and one sent on is a bomb to it still.
    /// </summary>
    protected override bool MeetsShots => false;

    /// <summary>
    /// Whether it reaches into <paramref name="area"/> where it burst, as the cartridge's test for the one enemy shot that
    /// looks for her bombs' bursts has it (Mother Brain's bomb, $86:C1B8). One sent on reaches nothing so: that test
    /// passes by a bomb whose count is not nought, and one sent on counts its speed there.
    /// </summary>
    /// <param name="area">What asks, in room pixels.</param>
    /// <returns>True where it does.</returns>
    public virtual bool Reaches(PixelRect area) => !_sent && !HasEnded && Area.Overlaps(area);

    /// <summary>
    /// Sent on, it is gone, and one that flies takes its place from where it was, before anything else meets it.
    /// </summary>
    /// <param name="player">Samus, whose bomb it is of.</param>
    /// <param name="across">1 where it is sent right, 0 where it is sent down.</param>
    /// <param name="down">1 where it is sent down, 0 where it is sent right.</param>
    /// <exception cref="InvalidOperationException">It is sent another way, or by a player who is not Samus, or what it would show has no timeline.</exception>
    protected internal override void OnTurned(Player player, int across, int down)
    {
        if (player is not Samus samus)
            throw new InvalidOperationException("The burst of a bomb that is no bomb of Samus's was sent on.");
        if ((across, down) is not ((1, 0) or (0, 1)))
            throw new InvalidOperationException($"The burst of a bomb was sent on {across} across and {down} down, and it goes only right or down.");

        bool asBeams = across != 0;
        WeaponStats missile = samus.Weapons.Named(Arsenal.Missile);
        ProjectileSettings shown = asBeams
            ? samus.Weapons.Named(Arsenal.Beam).ShotsFor(name => name != Abilities.WaveShots && samus.Inventory.Can(name), charged: false)[0].Projectile
            : missile.Projectile;
        if (shown.EndingEffect.Length == 0)
            throw new InvalidOperationException($"The burst of a bomb was sent on as the explosion of a {(asBeams ? "beam" : "missile")} that has none.");

        int size = asBeams ? BeamExplosionSize : MissileExplosionSize;
        ProjectileSettings settings = missile.Projectile with
        {
            Width = size,
            Height = size,
            Standing = shown.EndingEffectStanding,
            Timeline = shown.EndingEffect,
            Trail = "",
            TerrainSound = "",
            EndingEffect = "",
            EndingRumble = null,
        };
        PixelVelocity speed = OwnSpeed(across, down);
        BombBurst sent = this is IModded ? (BombBurst)ModClass.For(typeof(BombBurst)).Make() : new BombBurst();
        (sent.Name, sent.CodeFile, sent._sent, sent._toSetOff) = ("Projectile", CodeFile, true, (samus, across, down));
        sent.Launch(
            Hit with { Direction = speed.OverOneUpdate }, PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole), speed, settings, samus);
        Room room = Room;
        room.Spawn(sent);
        samus.ShotPlaces.HandOverLeft(this, sent);
        Leave(room);
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (_toSetOff is not { } sent)
            return;
        (Samus samus, int across, int down) = sent;
        _toSetOff = null;
        Velocity = samus.ShotVelocity(samus.Weapons.Named(Arsenal.Missile), OwnSpeed(across, down), across, down);
    }

    /// <summary>The speed one sent on has of itself, before what it takes of her movement.</summary>
    /// <param name="across">1 where it is sent right, 0 where it is sent down.</param>
    /// <param name="down">1 where it is sent down, 0 where it is sent right.</param>
    /// <returns>The speed.</returns>
    protected virtual PixelVelocity OwnSpeed(int across, int down) => new(SentSpeed * across, SentSpeed * down);
}
