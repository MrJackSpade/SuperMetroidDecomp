using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game;

/// <content>
/// The line's values, as Samus's data gives them.
/// </content>
public partial class SamusGrapple
{
    /// <summary>How far the line reaches out each update, as a number of pixels, fired straight across, up or down.</summary>
    public double ExtendSpeed => Values.ExtendSpeed.ToNumber();

    /// <summary>How far the line reaches out along each axis each update, fired diagonally.</summary>
    public double DiagonalExtendSpeed => Values.ExtendDiagonalSpeed.ToNumber();

    /// <summary>How much its length is counted on each update it reaches out.</summary>
    public int LengthEachUpdate => Values.LengthEachUpdate;

    /// <summary>How many equal substeps its end moves in each update, the block at the end asked after each.</summary>
    public int Substeps => Values.Substeps;

    /// <summary>The length at which a line that has met nothing is given up.</summary>
    public int Reach => Values.Reach;

    /// <summary>
    /// How many updates from its firing a line still reaching out is fired afresh when she aims another way: the
    /// update it is fired on is the first of them.
    /// </summary>
    public int RefireUpdates => Values.RefireUpdates;

    /// <summary>The damage the tip of the line does to what it touches.</summary>
    public int Damage => Values.Damage;

    /// <summary>The beams whose colours her beams' colours show while the line is out, as her colours name them.</summary>
    public string FiringBeams => Values.FiringBeams;

    /// <summary>How near the line's end a pickup must lie, across and down, for the line to take it up.</summary>
    public int PickupReach => Values.PickupReach;

    /// <summary>How many updates she is safe, and how many knocked back, once the line has touched what shocks it.</summary>
    public int ShockInvincibleUpdates => Values.ShockInvincibleUpdates;

    /// <inheritdoc cref="ShockInvincibleUpdates"/>
    public int ShockKnockbackUpdates => Values.ShockKnockbackUpdates;

    /// <summary>How many updates a pickup must have lain before the line can take it up.</summary>
    public int PickupDelay => Values.PickupDelay;

    /// <summary>The line's values, read from her data file.</summary>
    private SamusGrappleData? _values;

    /// <summary>The line's values; a line whose values have not been read throws.</summary>
    private SamusGrappleData Values => _values ?? throw new InvalidOperationException("The grapple beam's values have not been read from Samus's data.");
}
