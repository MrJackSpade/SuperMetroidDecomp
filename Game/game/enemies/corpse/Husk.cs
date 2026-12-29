using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Mods;
using Engine.Shared;

namespace Game.Enemies;

/// <summary>
/// A husk the giant Metroid has drained: it lies until something disturbs it, Samus coming to rest against it, after
/// a moment, or at once whatever its kind says, and then crumbles to dust, row by row, and is gone. What the husks
/// share is here: <see cref="Corpse"/>, <see cref="DeadSidehopper"/> and <see cref="DeadTorizo"/> each say how they lie
/// and where their dust rises.
/// </summary>
[ModOverridable]
public abstract partial class Husk : Enemy
{
    /// <inheritdoc/>
    public override HuskValues Values => (HuskValues)base.Values;

    /// <summary>
    /// A drained husk that crumbles to dust gives off no light, the faint glow of every enemy included (the owner's,
    /// 2026-12-03, #4437: "the "dusted" enemies that crumble when you touch them should not emit light").
    /// </summary>
    protected override bool GlowsFaintly => false;

    /// <summary>How its rows come apart; null until something disturbs it.</summary>
    private RowCrumble? _crumble;

    /// <summary>Whether its rows have begun to go.</summary>
    protected virtual bool HasBegunToCrumble => _crumble is { HasStarted: true };

    /// <summary>Leaves it whole, as nothing has disturbed it yet.</summary>
    protected virtual void LieWhole() => _crumble = null;

    /// <summary>It lies until it is disturbed, and then crumbles away.</summary>
    protected virtual void StepHusk()
    {
        if (_crumble is null)
        {
            if (PlayerRestsAgainstIt())
                _crumble = new RowCrumble(Values.Rows, Values.DisturbedUpdates);
            return;
        }

        if (!_crumble.Step(LeaveDust))
            return;
        // Once it has started to go, nothing touches it.
        AlwaysActive = true;
        foreach (Collider part in GetChildren().OfType<Collider>())
            part.Enabled = false;
        WhileCrumbling();
        Visual?.ShowRows(_crumble.Rows);
        if (_crumble.IsOver)
            Vanish();
    }

    /// <summary>What else it does on each update its rows go; nothing, but for one that sinks.</summary>
    protected virtual void WhileCrumbling()
    {
    }

    /// <summary>Starts it crumbling at once.</summary>
    protected virtual void Crumble()
    {
        _crumble ??= new RowCrumble(Values.Rows);
        _crumble.StartNow();
    }

    /// <summary>
    /// Leaves the puff of dust of a row reaching the ground: one of the enemies' shots on the cartridge, which holds one
    /// of the room's places while it plays and is not made with none free.
    /// </summary>
    protected virtual void LeaveDust()
    {
        PixelPosition at = DustAt();
        if (Values.DustEffect.Length > 0)
            Compatibility.EnemyEffects.Leave(Room, Values.DustEffect, at);
        if (Room.EnemyPasses % 8 == 0)
            Sound(Values.DustSound);
    }

    /// <summary>Where the puff of dust of a row is left.</summary>
    /// <returns>The place, in the room.</returns>
    protected abstract PixelPosition DustAt();

    /// <summary>A place for a puff beside it: <paramref name="from"/> its middle, a little further along by chance.</summary>
    /// <param name="from">Where its dust rises from, from its middle, in pixels.</param>
    /// <returns>The place, in the room.</returns>
    protected virtual PixelPosition DustBeside(Godot.Vector2I from)
    {
        RandomDraw roll = Random.Last;
        int spread = roll.Part(1, 1) * 2 + roll.Part(3, 2) * 8;
        return Position + PixelOffset.FromWhole(from.X + spread, from.Y);
    }
}
