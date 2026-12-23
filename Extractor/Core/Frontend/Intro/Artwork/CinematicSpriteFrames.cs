namespace SuperMetroid.Core.Frontend.Intro.Artwork;

/// <summary>The names of the cinematic families' frames on their screens' sprite sheets (#1392).</summary>
internal static partial class CinematicSpriteFrames
{
    /// <summary>The sheet's frame for <paramref name="family"/>'s composition of <paramref name="pose"/>.</summary>
    /// <param name="family">The actors the frame belongs to, whose written name comes first.</param>
    /// <param name="pose">The picture, whose written name follows after a full stop.</param>
    internal static string FrameName(CinematicSpriteFamily family, CinematicSpritePose pose) =>
        $"{CinematicSpriteFamilyKeys.Written.Of(family)}.{CinematicSpritePoseKeys.Written.Of(pose)}";
}
