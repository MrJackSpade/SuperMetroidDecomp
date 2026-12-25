using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Waver: it flies across the room rising and falling in a wave, turns round at walls, and rolls over once in every
/// half wave. A floor or ceiling in its way turns the wave back on itself.
/// </summary>
/// <remarks>Its timelines are "steady_left", "steady_right", "spin_left" and "spin_right".</remarks>
[ModOverridable]
public partial class Waver : Enemy
{
    /// <inheritdoc/>
    public override WaverValues Values => (WaverValues)base.Values;

    /// <inheritdoc/>
    protected override WaverValues NewValues() => new();

    /// <summary>Where in its wave it is, in 256ths of a whole one.</summary>
    private int _angle;

    /// <inheritdoc/>
    protected override void OnEnterRoom() => Play(Steady);

    /// <inheritdoc/>
    protected override void Behave()
    {
        // A roll that has played through gives way to level flight at the end of this update, whatever the flight does.
        bool rolled = Playing.StartsWith("spin", StringComparison.Ordinal) && AnimationIsOver;
        if (MoveAcrossBy(Facing.Toward(Pixels.FromNumber(Values.Speed))).Blocked)
        {
            Facing = Facing.Opposite();
            Play(Steady);
        }
        else
        {
            // The wave is in whole pixels a step, as the original's is: the whole pixels of the cartridge's short
            // product a half turn on.
            int down = CartridgeAngles.CircleSine(_angle + Turns.PerTurn / 2, Values.WaveHeight).Whole;
            bool met = MoveDownBy(Pixels.FromWhole(down)).Blocked;
            _angle = Turns.Wrap(met ? _angle + Turns.PerTurn / 2 : _angle + Values.WaveStep);
        }

        if (_angle % (Turns.PerTurn / 2) == Values.SpinsAt)
            Play(Facing == Facing.Left ? "spin_left" : "spin_right");
        if (rolled)
            Play(Steady);
    }

    /// <summary>The timeline of level flight the way it faces.</summary>
    protected virtual string Steady => Facing == Facing.Left ? "steady_left" : "steady_right";
}
