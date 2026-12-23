namespace SuperMetroid.Core.Enemies.Stoke;

/// <summary>How a Stoke's fireball leaves it and flies ($86:DB18).</summary>
internal static partial class StokeFireballDefinitions
{
    /// <summary>How far below the Stoke's middle its fireball starts, in pixels.</summary>
    internal const int MouthDrop = 2;

    /// <summary>The speed it flies at, left or right: one pixel per update.</summary>
    internal static readonly SignedEightEight Speed = SignedEightEight.FromPixels(1);
}
