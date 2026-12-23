using Engine.Core;
using Game.Data;

namespace Game.Schemes;

/// <summary>
/// Which of the cartridge's controls each action of play is on (<see cref="Controls"/>): the cartridge's controller
/// settings, which put its seven actions on seven of its controller's buttons, one on each. An action that is none of
/// them is on a control of its own, of the action's name. The player's buttons are bound to the controls, so CLASSIC
/// keeps each input's buttons under its control's name (<see cref="ClassicScheme"/>). The cartridge keeps which is on
/// which with each saved game; this game keeps it with the player's options, one set shared by every game (#4647), an
/// action the options name no control for being on the one a new game has it on.
/// </summary>
public static class CartridgeControls
{
    /// <summary>The control each action of play is on in a new game.</summary>
    private static readonly Dictionary<string, string> Standard = Actions.StandardControls;

    /// <summary>The control an action is on: the one the player put it on, the one a new game has it on, or its own, of the action's name.</summary>
    /// <param name="options">The player's options, which keep the controls.</param>
    /// <param name="action">The action's name.</param>
    public static string ControlOf(Options options, string action)
    {
        ArgumentNullException.ThrowIfNull(options);
        return options.Controls.GetValueOrDefault(action) ?? Standard.GetValueOrDefault(action, action);
    }

    /// <summary>The buttons that give an action now: those bound to the control it is on.</summary>
    /// <param name="options">The player's options.</param>
    /// <param name="action">The action's name.</param>
    public static IReadOnlyList<string> ButtonsOf(Options options, string action)
    {
        ArgumentNullException.ThrowIfNull(options);
        return options.ButtonsOf(ControlOf(options, action));
    }

    /// <summary>
    /// Puts an action on a control. Among the actions of <paramref name="keptApart"/>, when the action is one of
    /// them, no two are on one control: the one that was on this control takes the one this action leaves, so the two
    /// swap.
    /// </summary>
    /// <param name="options">The player's options, which keep the controls.</param>
    /// <param name="action">The action's name.</param>
    /// <param name="control">The control's name; the one it is on already changes nothing.</param>
    /// <param name="keptApart">The names of the actions of which no two may be on one control.</param>
    public static void PutOn(Options options, string action, string control, IReadOnlyCollection<string> keptApart)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        ArgumentException.ThrowIfNullOrWhiteSpace(control);
        ArgumentNullException.ThrowIfNull(keptApart);
        string left = ControlOf(options, action);
        if (left == control)
            return;
        options.Controls[action] = control;
        if (!keptApart.Contains(action))
            return;
        foreach (string other in keptApart)
        {
            if (other != action && ControlOf(options, other) == control)
                options.Controls[other] = left;
        }
    }

    /// <summary>
    /// Leaves each of <paramref name="controls"/> one button: a controller's, when the player is on one and the
    /// control has one, a key otherwise, and failing that the first it has. A control's standard buttons name one
    /// for the keyboard and one for a controller, so that either works before anything is chosen; a control the
    /// player sets has one, and this settles which, by the device they are using.
    /// </summary>
    /// <param name="options">The player's options, which keep the buttons.</param>
    /// <param name="controls">The controls' names; one with no more than one button is left as it is.</param>
    /// <param name="onController">Whether the player is using a controller, not the keyboard.</param>
    public static void KeepOneButton(Options options, IEnumerable<string> controls, bool onController)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(controls);
        foreach (string control in controls)
        {
            if (!options.Bindings.TryGetValue(control, out List<string>? held) || held.Count <= 1)
                continue;
            options.Bindings[control] = [held.FirstOrDefault(button => Options.IsKey(button) != onController) ?? held[0]];
        }
    }
}
