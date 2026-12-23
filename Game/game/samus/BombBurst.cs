using Engine.Actors;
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
/// <para>The beam's explosion is shown in the colours of the beams she has on, but for the wave beam's: a shot of those
/// passes through walls and has no explosion here, so it is shown as without it.</para>
/// </remarks>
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

    /// <summary>One sent on strikes no shot of the enemies', as no bomb on the cartridge does ($A0:99B0).</summary>
    protected override bool MeetsShots => !_sent && base.MeetsShots;

    /// <summary>
    /// Sent on, it is gone, and one that flies takes its place from where it was, before anything else meets it.
    /// </summary>
    /// <param name="player">Samus, whose bomb it is of.</param>
    /// <param name="across">1 where it is sent right, 0 where it is sent down.</param>
    /// <param name="down">1 where it is sent down, 0 where it is sent right.</param>
    /// <exception cref="InvalidOperationException">It is sent another way, or by a player who is not Samus, or what it would show has no timeline.</exception>
    protected override void OnTurned(Player player, int across, int down)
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
        PixelVelocity speed = samus.ShotVelocity(missile, new PixelVelocity(SentSpeed * across, SentSpeed * down), across, down);
        var sent = new BombBurst { Name = "Projectile", _sent = true };
        sent.Launch(
            Hit with { Direction = speed.OverOneUpdate }, PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole), speed, settings, samus);
        Room room = Room;
        room.Spawn(sent);
        samus.ShotPlaces.HandOverLeft(this, sent);
        Leave(room);
    }
}
