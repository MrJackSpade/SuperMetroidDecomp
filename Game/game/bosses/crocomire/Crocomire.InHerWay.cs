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
/// How it stands in Samus's way: its solid body, her grapple's hold of it, and her being thrown back from its near edge.
/// </content>
public partial class Crocomire
{
    /// <summary>Its solid body as its data sizes it, before the bridge gives way.</summary>
    private PixelRect _solidWhole;

    /// <summary>
    /// Whether it stands in Samus's way: solid to her, and something her grapple's line takes hold of. It does from
    /// its room's setup until she has come back to the wall its skeleton waits behind; never as a corpse.
    /// </summary>
    protected virtual bool StandsInHerWay => _dying.Current is Fighting or InAcid or FlowingDownRiver or WaitingBehindWall;

    /// <summary>Whether the grapple beam can take hold of it now: while it stands in her way, alive.</summary>
    public virtual bool CanBeLatched => StandsInHerWay && !IsDead;

    /// <summary>Where the grapple beam holds it: at its middle.</summary>
    public virtual PixelPosition LatchPoint => Position;

    /// <summary>Her grapple's line taking hold of it makes it flash, as a hit that hurt it does, and no more.</summary>
    /// <param name="at">Where the line took hold, which makes no difference to it.</param>
    public virtual void Latched(PixelPosition at) => FlashFor(Values.LatchedFlashUpdates);

    /// <summary>Called as the grapple beam lets go of it.</summary>
    public virtual void Unlatched()
    {
    }

    /// <summary>
    /// Puts its solid body as the fight has it: its whole size while it fights, as high as the acid leaves of it once
    /// the bridge has given way, and nothing once it no longer stands in her way.
    /// </summary>
    protected virtual void ShapeSolid()
    {
        Collider solid = Solid ?? throw new InvalidOperationException($"Crocomire \"{Name}\" has no solid collider.");
        solid.Enabled = StandsInHerWay;
        solid.Rect = _dying.Current is Fighting
            ? _solidWhole
            : new PixelRect(_solidWhole.Left, -Values.SinkingHalfHeight, _solidWhole.Width, Values.SinkingHalfHeight * 2);
    }

    /// <summary>
    /// Keeps Samus from ever getting past it: at its near edge she is hurt and thrown back, whether or not a hit a
    /// moment ago has made her safe, as the cartridge hurts her here without asking.
    /// </summary>
    protected virtual void BlockSamus()
    {
        Player samus = Room.Player;
        int halfWidth = (Body?.Size.X ?? 0) / 2;
        int edge = Position.X.Whole - halfWidth - samus.BodyRect.Width / 2;
        if (edge >= samus.Position.X.Whole)
            return;
        ((ITakesHitsRegardless)samus).TakeHitRegardless(new Hit(Values.ContactDamage, HitSide.Enemies, HitKind.Contact) { Direction = PixelOffset.FromWhole(-1, 0), Source = this });
        samus.BeMovedTo(new PixelPosition(samus.Position.X.WithWhole(edge), samus.Position.Y));
        ShiftPlayer(PixelOffset.FromWhole(Values.BlockPush.X, Values.BlockPush.Y));
    }
}
