namespace SuperMetroid.Core.Samus.Poses;

/// <summary>
/// What a pose falls back to when no input transition applies: another pose, or keeping the pose Samus is in.
/// </summary>
public readonly partial record struct SamusNoInputPose
{
    /// <summary>The pose fallen back to, or null where the pose is kept.</summary>
    private readonly SamusPoseId? _pose;

    /// <summary>A fallback to <paramref name="pose"/>, or keeping the current pose where it is null.</summary>
    /// <param name="pose">The pose fallen back to, or null to keep the one she is in.</param>
    private SamusNoInputPose(SamusPoseId? pose) => _pose = pose;

    /// <summary>The fallback that keeps the pose Samus is in.</summary>
    public static SamusNoInputPose KeepCurrentPose => default;

    /// <summary>The fallback to <paramref name="pose"/>.</summary>
    /// <param name="pose">The pose she takes when no input transition applies.</param>
    public static SamusNoInputPose ToPose(SamusPoseId pose) => new(pose);
}
