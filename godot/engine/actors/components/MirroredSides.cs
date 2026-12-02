namespace Engine.Actors.Components;

/// <summary>
/// The sides of the screen a picture is shown again beyond, turned over against its own edge (<see cref="ActorVisual.MirroredBeyond"/>):
/// a picture [ABC] mirrored beyond both is shown [CBA][ABC][CBA], so it reaches on into the wide screen with no seam.
/// </summary>
[Flags]
public enum MirroredSides
{
    /// <summary>Shown once, ending at its edges.</summary>
    None = 0,

    /// <summary>Shown again to the left of itself, turned over.</summary>
    Left = 1,

    /// <summary>Shown again to the right of itself, turned over.</summary>
    Right = 2,
}
