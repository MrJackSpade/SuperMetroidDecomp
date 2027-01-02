namespace Game.Enemies;

/// <summary>
/// One that grows before it fights, as Kraid rises from the floor, and says when it has. What goes by a fight asks it (the
/// achievements, #5971); it tells nobody.
/// </summary>
public interface IGrowsToFight
{
    /// <summary>Whether it stands at its full height and fights.</summary>
    bool HasGrown { get; }
}
