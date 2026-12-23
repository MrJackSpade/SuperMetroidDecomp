using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Samus.Projectiles;
using static SuperMetroid.Core.Samus.Artwork.ProjectileSheetDefinitions;

namespace SuperMetroid.Core.Samus.Artwork;

/// <summary>Which sheet and frames each projectile beam combination draws from.</summary>
public static partial class ProjectileSheetFrames
{
    /// <summary>The gameplay sheet of a draw pictured with <paramref name="beams"/> (#1586).</summary>
    /// <param name="beams">The beams whose colours the shots are drawn in.</param>
    /// <exception cref="ArgumentOutOfRangeException">The combination has no sheet.</exception>
    public static SpriteSheetId For(SamusBeamCombination beams) =>
        Sheets[beams];

    /// <summary>The frame of a timed projectile or bomb composition.</summary>
    /// <param name="composition">The projectile's picture, whose name ends the frame's.</param>
    public static string ProjectileFrame(ProjectileSpriteId composition) => "Projectile." + composition.Name;

    /// <summary>The frame of a charge-flare composition.</summary>
    /// <param name="composition">The flare's picture at the cannon's muzzle, whose name ends the frame's.</param>
    public static string FlareFrame(ProjectileSpriteId composition) => "Flare." + composition.Name;

    /// <summary>The frame of a trail pose.</summary>
    /// <param name="pose">The sparkle or smoke picture a shot leaves behind it, whose written key ends the frame's name.</param>
    public static string TrailFrame(ProjectileTrailFrame pose) => "Trail." + ProjectileTrailFrameKeys.Written.Of(pose);

    /// <summary>The frame of a composition of the burst a hit shows at an enemy it hurts (#1713).</summary>
    /// <param name="composition">The burst's picture, whose name ends the frame's.</param>
    public static string HitBurstFrame(ProjectileSpriteId composition) => "Hit." + composition.Name;
}
