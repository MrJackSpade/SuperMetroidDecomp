namespace SuperMetroid.Core.Enemies.Reflec;

/// <summary>The animations of a Reflec, one for each way it may be placed facing. Their steps are <see cref="ReflecAnimations"/>.</summary>
internal enum ReflecSegment
{
    /// <summary>It faces left.</summary>
    FacingLeft,
    /// <summary>It faces up and left.</summary>
    FacingUpLeft,
    /// <summary>It faces up.</summary>
    FacingUp,
    /// <summary>It faces up and right.</summary>
    FacingUpRight,
    /// <summary>It faces right.</summary>
    FacingRight,
    /// <summary>It faces down and right.</summary>
    FacingDownRight,
    /// <summary>It faces down.</summary>
    FacingDown,
    /// <summary>It faces down and left.</summary>
    FacingDownLeft,
}
