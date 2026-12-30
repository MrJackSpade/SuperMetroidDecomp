namespace Game.Objects;

/// <summary>Something Samus can be inside of, out of sight: her gunship, through whose hull her visor's light does not show.</summary>
public interface ICarriesHerInside
{
    /// <summary>Whether she is inside it now.</summary>
    bool HasHerAboard { get; }
}
