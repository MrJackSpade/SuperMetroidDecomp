namespace Game;

/// <summary>The Windows diagnostic is shipped beside the game, whose assets it reads.</summary>
public partial class SuperMetroid
{
    /// <summary>It makes no assets: it reads those made for the game beside it.</summary>
    internal partial AssetsMaker AssetsMaker =>
        throw new InvalidOperationException("The Windows diagnostic makes no assets: it reads those made for the game beside it.");
}
