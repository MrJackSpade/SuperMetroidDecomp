using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The charge flare's compositions, independent of cadence, placement and projectile physics.</summary>
public sealed partial class ChargeFlareSprites
{
    /// <summary>The OAM parts keyed by the distinct flare compositions.</summary>
    internal readonly ProjectileSprites sprites;
    /// <summary>Keeps the compiled compositions separate from the flare's cadence and placement.</summary>
    /// <param name="sprites">The flare's and its sparks' compositions.</param>
    internal ChargeFlareSprites(ProjectileSprites sprites) => this.sprites = sprites;

    /// <summary>Flare composition <paramref name="composition"/> as a whole frame over the standard OBJ page.</summary>
    /// <param name="composition">The composition; one that is no flare's throws.</param>
    public SpriteFrame Frame(ProjectileSpriteId composition) => sprites.Frame(composition);
}
