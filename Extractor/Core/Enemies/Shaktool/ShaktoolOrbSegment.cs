namespace SuperMetroid.Core.Enemies.Shaktool;

/// <summary>The animations of the three orbs of Shaktool's attack. Their steps are <see cref="ShaktoolOrbAnimations"/>.</summary>
internal enum ShaktoolOrbSegment
{
    /// <summary>The first orb growing as it flies.</summary>
    Lead,
    /// <summary>The first orb at its full size, for good.</summary>
    LeadFull,
    /// <summary>The second orb waiting small, then setting off.</summary>
    Middle,
    /// <summary>The second orb at its full size, for good.</summary>
    MiddleFull,
    /// <summary>The last orb waiting, then setting off.</summary>
    Last,
    /// <summary>The last orb flying, as small as it started.</summary>
    LastFull,
}
