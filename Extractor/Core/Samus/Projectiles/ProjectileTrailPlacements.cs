using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Samus.Projectiles;

/// <summary>Finds where a projectile's trail starts: its placement list and the placement the list gives its frame.</summary>
internal static partial class ProjectileTrailPlacements
{
    /// <summary>
    /// The list a trail of <paramref name="beams"/> from selector <paramref name="group"/> reads for a shot fired in
    /// <paramref name="direction"/>, or null when the beams' group names no family (#1318).
    /// </summary>
    /// <param name="group">Whether the shot is a charged beam's or any other: the two choose from different trail families.</param>
    /// <param name="beams">The beams the shot was fired with.</param>
    /// <param name="direction">The way it was fired, not the way it moves now.</param>
    internal static ProjectileTrailPlacementList? List(ProjectileTrailFamilyGroup group, SamusBeamCombination beams, SamusProjectileDirection direction) =>
        ProjectileTrailPlacementDefinitions.Families[new(group, beams)] is { } family
            ? ProjectileTrailPlacementDefinitions.Lists[family].For(direction)
            : null;

    /// <summary>The list the Spazer special attack's trailing pair, fired in <paramref name="direction"/>, starts its trail from (#2348).</summary>
    /// <param name="direction">The firing direction the pair holds.</param>
    internal static ProjectileTrailPlacementList SpazerAttackTrailingPairList(SamusProjectileDirection direction) =>
        ProjectileTrailPlacementDefinitions.SpazerAttackTrailingPairLists.For(direction);

    /// <summary>
    /// The placement <paramref name="list"/> gives a trail from a shot showing <paramref name="frame"/>, or null for a frame
    /// the list places no trail for, which leaves none (#1625).
    /// </summary>
    /// <param name="list">The list the shot's beams and direction selected.</param>
    /// <param name="frame">The frame the shot shows as the trail is left.</param>
    internal static ProjectileTrailPlacement? Start(ProjectileTrailPlacementList list, SamusProjectileFrameId frame) =>
        ProjectileTrailPlacementDefinitions.PlacementsByList[list].TryGetValue(frame, out ProjectileTrailPlacement placement)
            ? placement
            : null;
}
