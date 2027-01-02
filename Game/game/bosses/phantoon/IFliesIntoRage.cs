namespace Game.Enemies;

/// <summary>
/// One that flies into a rage at a blow that provokes it, as Phantoon does at a super missile, and keeps that it has done so
/// for as long as it is in its room. What goes by a fight asks it (the achievements, #5971); it tells nobody.
/// </summary>
public interface IFliesIntoRage
{
    /// <summary>Whether it has flown into a rage since it came into its room.</summary>
    bool HasFlownIntoRage { get; }
}
