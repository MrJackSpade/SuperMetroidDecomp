using Engine.Input;

namespace Game.Data;

/// <summary>
/// The buttons of the cartridge's controller that an action of play can be on, by the names the options keep them
/// under. The directions and Start are not among them: the cartridge keeps those as they are.
/// </summary>
[NotForMods("The player's options name the cartridge's buttons by these; data and code go by the actions.")]
public static class Controls
{
    /// <summary>The A button.</summary>
    public const string A = "a";

    /// <summary>The B button.</summary>
    public const string B = "b";

    /// <summary>The X button.</summary>
    public const string X = "x";

    /// <summary>The Y button.</summary>
    public const string Y = "y";

    /// <summary>The Select button.</summary>
    public const string Select = "select";

    /// <summary>The left shoulder button.</summary>
    public const string L = "l";

    /// <summary>The right shoulder button.</summary>
    public const string R = "r";

    /// <summary>Every one of them.</summary>
    public static IReadOnlyList<string> All { get; } = [A, B, X, Y, Select, L, R];
}
