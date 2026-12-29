using Engine.Actors;

namespace Game;

/// <summary>One a claw may take hold of and carry.</summary>
public interface ICanBeSeized
{
    /// <summary>Takes hold of them with <paramref name="grip"/>.</summary>
    /// <param name="grip">The grip, which counts their struggles and says when they have broken free.</param>
    void Seize(Grip grip);

    /// <summary>Lets go of them, if it is <paramref name="grip"/> that holds them.</summary>
    /// <param name="grip">The grip they were seized with; with any other holding them, or none, nothing changes.</param>
    void LetGoOf(Grip grip);

    /// <summary>Lets them go standing, or thrown back where they are let go so.</summary>
    void BeReleased();

    /// <summary>Holds the view to following them by the cap of one placed by what holds them.</summary>
    void CapViewAsHeld();
}
