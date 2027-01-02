namespace Game.Enemies;

/// <summary>
/// One that clings to Samus, as a Metroid fastens on to drain her, and keeps whether it died while it clung: which, with
/// nothing but a power bomb able to harm it there, is a power bomb laid in its grip. What goes by her play asks it (the
/// achievements, #5971); it tells nobody.
/// </summary>
public interface IClings
{
    /// <summary>Whether what emptied its health struck it while it clung to her.</summary>
    bool DiedClinging { get; }
}
