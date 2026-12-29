using Engine.Actors;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;

namespace Game;

/// <summary>
/// One of Samus's missiles. Its settings do all it does as she fires it. What is its own is how it sets off where something
/// turns it another way, a Reflec or a gold ninja pirate: faster than one she fires, and gaining speed from there as any
/// missile does (#5647).
/// </summary>
/// <remarks>
/// The cartridge gives a missile its speed on its first update of flight, from a count it adds 256 to and takes as 256ths of
/// a pixel. A fired one's count starts at nothing, and a turned one's at 240 ($90:BE39 and $90:BE58, $90:B303). So a turned one
/// too gets its speed on the update after it was turned, with what it then takes of Samus's movement, and from a whole pixel.
/// </remarks>
[ModOverridable]
public partial class Missile : Projectile
{
    /// <summary>How much faster than a fired one a turned one sets off, along each axis it flies on, in pixels an update.</summary>
    private static readonly Pixels TurnedHeadStart = Pixels.FromNumber(240 / 256.0);

    /// <summary>Whose it is and the way it was turned, until it sets off that way on its next update; null for one not just turned.</summary>
    private (Player Player, int Across, int Down)? _turned;

    /// <summary>The name of the weapon it is a shot of.</summary>
    protected virtual string Weapon => Arsenal.Missile;

    /// <inheritdoc/>
    protected internal override void OnTurned(Player player, int across, int down)
    {
        base.OnTurned(player, across, down);
        _turned = (player, across, down);
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (_turned is not { } turned)
            return;
        (Player player, int across, int down) = turned;
        _turned = null;
        WeaponStats weapon = player.Weapons.Named(Weapon);
        Pixels along = weapon.SpeedFor(player.Inventory, diagonal: across != 0 && down != 0) + TurnedHeadStart;
        var own = new PixelVelocity(along * across, along * down);
        Velocity = weapon.InheritsSpeed ? player.ShotVelocity(weapon, own, across, down) : own;
        Position = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
    }
}
