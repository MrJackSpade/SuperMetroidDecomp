using Engine.Core;
using Engine.Input;
using Engine.World;
using Godot;

namespace Engine.Ui;

/// <summary>
/// What is shown over play: the player's energy, what they carry, where they are. The engine keeps a game's own one
/// on screen while its game is played and tells it when to show itself again; it changes nothing it shows.
/// </summary>
public abstract partial class GameHud : ScreenLayer
{
    /// <summary>Called once as play begins, before the first room is set up.</summary>
    public virtual void Present(GameSession session)
    {
    }

    /// <summary>Called as each room is set up and after each update of play, to show things as they now are.</summary>
    public abstract void Refresh(GameSession session, Room room);

    /// <summary>
    /// The HUD's controls (#4627): the places on it the pointer presses as buttons, each with the actions it presses, as
    /// it now shows them. A control pressed by the pointer presses its actions in that update, as the buttons bound to
    /// them would; touch controls are made of the same (#4814).
    /// </summary>
    protected abstract IEnumerable<(Control Area, IReadOnlyList<GameAction> Presses)> Controls { get; }

    /// <summary>
    /// <paramref name="input"/> with the actions pressed of the control the pointer pressed on, if it pressed on one,
    /// which play is then played with.
    /// </summary>
    public GameInput WithControlsPressed(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (!input.Pointer.Pressed)
            return input;
        foreach ((Control area, IReadOnlyList<GameAction> presses) in Controls)
        {
            if (area.IsVisibleInTree() && input.Pointer.IsOver(area, new Rect2(Vector2.Zero, area.Size)))
                return input.With([], presses);
        }

        return input;
    }
}
