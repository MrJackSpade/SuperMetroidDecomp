using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The husk of a creature the giant Metroid has drained. It is solid, and lies as it fell until something disturbs
/// it: Samus coming to rest against it, after a moment, or at once a shot, a bomb or her touch. Then it crumbles to
/// dust, row by row, and is gone.
/// </summary>
/// <remarks>Its data file names the timeline it lies in, "look", and how many "rows" of it there are to crumble.</remarks>
[ModOverridable]
public partial class Corpse : Husk
{
    /// <inheritdoc/>
    public override CorpseValues Values => (CorpseValues)base.Values;

    /// <inheritdoc/>
    protected override CorpseValues NewValues() => new();

    /// <summary>Where its dust rises from, from its middle, in pixels.</summary>
    [Export]
    public virtual Vector2I DustFrom { get; set; } = new(-14, 16);

    /// <summary>
    /// A hit starts it crumbling and lands as on any enemy that nothing harms: the shot goes on as from such an enemy,
    /// a shot that pierces enemies through it and any other ended, as the cartridge's ordinary shot reaction has it.
    /// </summary>
    /// <param name="hit">The hit, whatever it is of.</param>
    /// <param name="part">The part of it that was struck, not used.</param>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        Crumble();
        return HitResult.Hurt;
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part) => Crumble();

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        LieWhole();
        Play(Values.LiesIn);
    }

    /// <inheritdoc/>
    protected override void Behave() => StepHusk();

    /// <inheritdoc/>
    protected override PixelPosition DustAt() => DustBeside(DustFrom);
}
