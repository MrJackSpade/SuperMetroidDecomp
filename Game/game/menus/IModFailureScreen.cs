using Engine.Content;

namespace Game.Menus;

/// <summary>A screen play stops on at a failure of a mod, in whichever look.</summary>
public interface IModFailureScreen
{
    /// <summary>What went wrong, in which mod.</summary>
    ModFailure Failure { get; }
}
