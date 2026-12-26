namespace Game;

/// <summary>How the spring ball's roll on the ground is counted where it counts as a run (<see cref="Engine.Actors.PlayerDecisions.RollingBuildsDash"/>).</summary>
public static class BallRoll
{
    /// <summary>How long each picture of a spring ball's roll on the ground is held, out of liquid ($90:F6DA).</summary>
    private const int RollPictureUpdates = 3;

    /// <summary>How long each picture of the roll is held under water without the gravity suit ($90:F6DA).</summary>
    private const int SubmergedRollPictureUpdates = 7;

    /// <summary>How many pictures a ball's roll on the ground has before it starts again (the cartridge's $91:B378, eight and then its end).</summary>
    public const int Pictures = 8;

    /// <summary>
    /// How long a picture of the spring ball's roll on the ground is held at <paramref name="runWhole"/> whole pixels of
    /// the run's speed: three updates less that speed, or seven under water without the gravity suit, at least one.
    /// </summary>
    /// <param name="runWhole">The whole pixels an update of her dash.</param>
    /// <param name="submerged">Whether she is wholly under water without the gravity suit.</param>
    /// <returns>How many updates it is held.</returns>
    public static int PictureLength(int runWhole, bool submerged) =>
        Math.Max(1, (submerged ? SubmergedRollPictureUpdates : RollPictureUpdates) - runWhole);
}
