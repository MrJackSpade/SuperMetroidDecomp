using Engine.Input;
using Godot;

namespace Engine.Ui;

/// <summary>
/// A control on the screen (#4627, #4814): a place over play that the fingers on a touch screen hold, as a controller's
/// buttons are held, or the pointer presses, a click or a tap, for the update it is pressed in; each holding the actions it
/// stands for. What is shown over play lays them out (<see cref="GameHud"/>), and play is played with what they hold
/// (<see cref="GameHud.WithControlsHeld"/>). It shows what holds it as it likes; it reads no device.
/// </summary>
public abstract partial class ScreenControl : Control
{
    /// <summary>A control the pointer and the fingers reach through, Godot's own handling of them left aside.</summary>
    protected ScreenControl() => MouseFilter = MouseFilterEnum.Ignore;

    /// <summary>
    /// The actions held by the fingers on the screen, each by its number and where it stands in this control's own
    /// coordinates: any number of them, any or none on it. It is asked once an update, with no fingers too, so that a
    /// control may keep a finger that went down on it for as long as it stays down (#4846). A control the pointer presses
    /// holds nothing by the fingers.
    /// </summary>
    public virtual IReadOnlySet<GameAction> HeldBy(IReadOnlyList<(int Finger, Vector2 At)> fingers) => new HashSet<GameAction>();

    /// <summary>
    /// The actions pressed, for the update, by the pointer pressed at <paramref name="at"/>, in this control's own
    /// coordinates. A control the fingers hold presses nothing by the pointer.
    /// </summary>
    public virtual IReadOnlySet<GameAction> PressedBy(Vector2 at) => new HashSet<GameAction>();
}

/// <summary>A control the pointer presses anywhere in its rectangle, pressing its actions: a part of the HUD (#4627).</summary>
public partial class AreaControl : ScreenControl
{
    /// <summary>The actions it presses.</summary>
    public IReadOnlySet<GameAction> Presses { get; init; } = new HashSet<GameAction>();

    /// <inheritdoc/>
    public override IReadOnlySet<GameAction> PressedBy(Vector2 at) => new Rect2(Vector2.Zero, Size).HasPoint(at) ? Presses : new HashSet<GameAction>();
}
