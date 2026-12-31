namespace Game;

/// <summary>The desktop diagnostic is shipped beside the game, whose assets it reads.</summary>
public partial class SuperMetroid
{
    /// <summary>It makes no assets: it reads those made for the game beside it.</summary>
    internal partial AssetsMaker AssetsMaker =>
        throw new InvalidOperationException("The desktop diagnostic makes no assets: it reads those made for the game beside it.");
}
