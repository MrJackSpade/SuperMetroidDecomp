namespace SuperMetroid.Core.Enemies.Artwork;

/// <summary>One extracted enemy frame and the name its artwork document gives it: a frame's picture, or the half of one a boss's body shows.</summary>
/// <param name="Frame">The identity the game's animations show it by.</param>
/// <param name="Name">Lower-case words joined by underscores, such as <c>draygon_arms_facing_left_forward</c>.</param>
internal readonly partial record struct EnemyFrameName(EnemyFrameId Frame, string Name);
