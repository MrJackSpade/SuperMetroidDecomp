namespace Rebirth.Values.Game;

/// <summary>A shoulder button of the pause screen's bar as it is drawn pressed: the part of the bar that sinks, and the part of its lower edge that lights, each in the screen's pixels as the pause's data places the bar.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class PressedShoulderData
{
    /// <summary>The part of the bar that sinks: the button with its outline, and the row of its well above it, which comes down over where its top stood.</summary>
    public Box Button { get; set; } = new();

    /// <summary>The part of the button's lower edge that lights, within <see cref="Button"/>.</summary>
    public Box Edge { get; set; } = new();
}
