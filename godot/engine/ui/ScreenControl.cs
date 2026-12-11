using Engine.Input;
using Godot;

namespace Engine.Ui;

/// <summary>
/// A control on the screen (#4627, #4814): a place over play that the fingers on a touch screen hold, and the pointer
/// presses for the update it is pressed in, as buttons are held and pressed, each holding the actions it stands for. What
/// is shown over play lays them out (<see cref="GameHud"/>), and play is played with what they hold
/// (<see cref="GameHud.WithControlsHeld"/>). It shows what holds it as it likes; it reads no device.
/// </summary>
public abstract partial class ScreenControl : Control
{
    /// <summary>A control the pointer and the fingers reach through, Godot's own handling of them left aside.</summary>
    protected ScreenControl() => MouseFilter = MouseFilterEnum.Ignore;

    /// <summary>
    /// The actions held by fingers standing at <paramref name="fingers"/>, in this control's own coordinates: any number
    /// of them, any or none on it. It is asked once an update, with no fingers too.
    /// </summary>
    public abstract IReadOnlySet<GameAction> HeldBy(IReadOnlyList<Vector2> fingers);
}

/// <summary>A control that holds its actions while anything is on it, anywhere in its rectangle.</summary>
public partial class AreaControl : ScreenControl
{
    /// <summary>The actions it holds.</summary>
    public IReadOnlySet<GameAction> Holds { get; init; } = new HashSet<GameAction>();

    /// <inheritdoc/>
    public override IReadOnlySet<GameAction> HeldBy(IReadOnlyList<Vector2> fingers)
    {
        ArgumentNullException.ThrowIfNull(fingers);
        var area = new Rect2(Vector2.Zero, Size);
        return fingers.Any(area.HasPoint) ? Holds : new HashSet<GameAction>();
    }
}
