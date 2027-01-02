namespace Game.Enemies;

/// <summary>
/// One that the current of a live wire can kill, as Draygon's is through Samus's grapple beam on a broken turret, and that
/// keeps whether that is what killed it. What goes by a fight asks it (the achievements, #5971); it tells nobody.
/// </summary>
public interface IDiesOfCurrent
{
    /// <summary>Whether the current emptied its health.</summary>
    bool DiedOfCurrent { get; }
}
