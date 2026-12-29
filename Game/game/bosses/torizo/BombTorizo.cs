using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Bomb Torizo, which sits holding the Bombs until its hand crumbles. A shot only strikes it, and a bomb is nothing to
/// it, while it sits, flashes or is in a part of its timeline shots do not break into.
/// </summary>
[ModOverridable]
public partial class BombTorizo : Torizo
{
    /// <summary>The colouring it shows between the white of its hurt flash.</summary>
    private const string NormalColouring = "normal";

    /// <summary>
    /// A shot it does not take only strikes it, as the cartridge marks it without an impact: a plasma beam flies on.
    /// A bomb then is nothing to it.
    /// </summary>
    /// <param name="hit">The hit.</param>
    /// <param name="bomb">Whether it is a bomb's.</param>
    /// <param name="shot">Whether it is a shot's.</param>
    /// <returns>What the hit comes to; null for one it takes as any enemy does.</returns>
    protected override HitResult? TakesAnotherWay(Hit hit, bool bomb, bool shot)
    {
        if (shot && (IsSitting || IsFlashing || IsLocked))
            return HitResult.Touched;
        if (bomb && (IsFlashing || IsSitting || IsLocked))
            return HitResult.Ignored;
        return null;
    }

    /// <summary>It jumps back from a Samus close in front of it.</summary>
    /// <param name="distance">How far across she is from it, in pixels.</param>
    /// <returns>True where it does.</returns>
    protected override bool JumpsBack(int distance) => distance < Values.CloseInFront && FacesSamus();

    /// <summary>Between the white of its hurt flash it shows its normal colouring.</summary>
    /// <returns>The change of colours.</returns>
    protected override ColourChange ColouringBetweenFlashes() => Colouring(NormalColouring);
}
