using Engine.Mods;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// The fire it spits: a volley's aims, and each ball's first step and aim.
/// </content>
public partial class Crocomire
{
    /// <summary>How far down each ball of fire of a volley is aimed over <see cref="_volleyReach"/>, in pixels, in the order they are spat.</summary>
    private readonly List<int> _volley = [];

    /// <summary>How far left its fire is aimed at, in pixels, over which each ball falls or rises by its gradient: its values', from when they are read.</summary>
    private int _volleyReach;

    /// <summary>Where its fire leaves it, from its middle.</summary>
    private PixelOffset _spitFrom;

    /// <summary>How far across each ball of its fire moves on its first update, in whole pixels, before it takes its aim.</summary>
    private int _spitFirstStep;

    /// <summary>The fire spat in the last update, with the speed each is aimed at from its second update on.</summary>
    private readonly List<(CrocomireFire Fire, PixelVelocity Aimed)> _justSpat = [];

    /// <summary>How many balls of the volley under way it has spat.</summary>
    private int _shotsSpat;

    /// <summary>Spits one ball of fire, aimed on a slant.</summary>
    /// <param name="gradient">How far down it is aimed over the volley's reach to the left, in pixels; up, where less than nothing.</param>
    protected virtual void Spit(int gradient)
    {
        // As the cartridge counts an angle: none right, a quarter turn up, which is a quarter turn short of a heading
        // from straight down.
        int bearing = CartridgeAngles.AimAngle(-_volleyReach, gradient);
        // The old fire first moves straight across once, and takes its aimed speed only from its next update.
        CrocomireFire fire = Fire("fire", Position + _spitFrom, new PixelVelocity(Pixels.FromWhole(_spitFirstStep), Pixels.Zero)) as CrocomireFire
            ?? throw new InvalidOperationException("Crocomire's shot \"fire\" is not a ball of its fire.");
        _justSpat.Add((fire, CartridgeAngles.AlongHeadingFromDown(CartridgeAngles.In256ths(Shot("fire").Speed), bearing + Turns.PerTurn / 4)));
        Sound(Values.SpitSound);
    }

    /// <summary>Gives the fire spat in the last update the speed it is aimed at.</summary>
    protected virtual void AimJustSpat()
    {
        foreach ((CrocomireFire fire, PixelVelocity aimed) in _justSpat)
        {
            if (!fire.HasEnded)
                fire.Aim(aimed);
        }

        _justSpat.Clear();
    }
}
