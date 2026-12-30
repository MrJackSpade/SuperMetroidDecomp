namespace Game;

/// <summary>One who stands at rest on the ground, asked whether they do now by what takes them in from standing: the gunship's hatch.</summary>
public interface IStandsAtRest
{
    /// <summary>Whether they stand at rest: standing, facing a side or forward.</summary>
    bool StandsAtRest { get; }
}
