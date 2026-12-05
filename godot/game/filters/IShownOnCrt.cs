namespace Game.Filters;

/// <summary>A mode that may be shown on a television's tube of old (<see cref="CrtFilter"/>) in place of the player's filter.</summary>
public interface IShownOnCrt
{
    /// <summary>Whether it is shown on the tube now.</summary>
    bool ShownOnCrt { get; }
}
