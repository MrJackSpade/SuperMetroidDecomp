using Engine.Core;
using Engine.Input;
using Game.Data;
using Game.Schemes;

namespace Game.Menus;

/// <summary>
/// How buttons are put on this game's schemes' inputs: used by the options menu's Mapping page for the scheme played with
/// and, where play is held to the cartridge's, by the cartridge's own page of buttons for CLASSIC. CLASSIC goes by the
/// cartridge's controller settings (<see cref="CartridgeControls"/>): a button of one of the cartridge's controls puts
/// the row's action of play on that control, the action that was there taking the one it leaves, and any other button
/// becomes the button of the control the row's action is on; an item's input (#4295) and each of the player's
/// directions (#4747) has a control of its own, which takes any button: one of a cartridge's control's the control gives
/// up (#4457), and one another control of its own has that one gives up. Every other scheme's inputs each take any
/// button, which another of its inputs that has it gives up, as the engine binds them. The menus' directions keep their
/// buttons on the cartridge's own page, which the cartridge's are.
/// </summary>
/// <param name="session">The game, whose options the bindings are written to.</param>
/// <param name="scheme">Asked for the scheme bound each time it is needed, as the player may change it meanwhile.</param>
/// <param name="keepsMenuDirections">True for the cartridge's own page of buttons; false for the Mapping page, where only Start's button is refused.</param>
public sealed class CartridgeMapping(GameSession session, Func<ControlScheme> scheme, bool keepsMenuDirections) : ButtonMapping(session, scheme, keepsMenuDirections)
{
    /// <summary>The cartridge's controls, which the actions of play share out between them.</summary>
    private static IReadOnlyList<string> PlayControls => Controls.All;

    /// <summary>The names of the actions of play, each of which CLASSIC has on one of the cartridge's controls.</summary>
    private static IReadOnlyList<string> PlayActions => [.. Actions.Play.Select(action => action.Name)];

    /// <summary>The controls of their own that CLASSIC's items and the player's directions are on.</summary>
    private static IReadOnlyList<string> OwnControls => [.. PlayInputs.Items.Select(item => item.Input), .. DirectionControls];

    /// <summary>The controls the player's directions are on, each its own.</summary>
    private static IReadOnlyList<string> DirectionControls => [.. GameAction.Directions.Select(direction => direction.Name)];

    /// <inheritdoc/>
    public override bool Bind(string input, string pressed)
    {
        if (!Scheme.IsOnGameControls)
            return base.Bind(input, pressed);
        ArgumentException.ThrowIfNullOrEmpty(pressed);
        if (Keeps(pressed))
            return false;
        Changed = true;
        Options options = Session.Options;
        string? playControl = PlayControls.FirstOrDefault(control => (options.Bindings.GetValueOrDefault(control) ?? []).Contains(pressed));
        if (PlayActions.Contains(input))
        {
            if (playControl is not null)
            {
                CartridgeControls.PutOn(options, input, playControl, PlayActions);
            }
            else
            {
                LetGo(pressed);
                options.Bindings[CartridgeControls.ControlOf(options, input)] = [pressed];
            }
        }
        else
        {
            // An item button or a direction takes the button pressed from whichever control has it, a cartridge's
            // control too: on a controller each of its buttons is one of theirs (#4457).
            if (playControl is not null)
                options.Bindings[playControl] = [.. options.Bindings[playControl].Where(button => button != pressed)];
            LetGo(pressed);
            options.Bindings[input] = [pressed];
        }
        return true;
    }

    /// <summary>
    /// Puts back every control as a new player has it: each action of play on the control a new file has it on, with
    /// the standard button of the device the player is on, the items' with none and the directions with all of theirs, the
    /// keys', the D-pad's and the stick's; and, for a scheme that is not CLASSIC, each input with the scheme's standard buttons.
    /// </summary>
    public override void Reset()
    {
        if (!Scheme.IsOnGameControls)
        {
            base.Reset();
            return;
        }
        Changed = true;
        Options options = Session.Options;
        foreach ((string action, string control) in Actions.StandardControls)
            options.Controls[action] = control;
        options.RestoreBindings(PlayControls, Session.Definition.StandardBindings);
        CartridgeControls.KeepOneButton(options, PlayControls, OnController);
        foreach (string control in OwnControls)
            options.Bindings.Remove(control);
        options.RestoreBindings(DirectionControls, Session.Definition.StandardBindings);
    }

    /// <summary>
    /// Leaves each of the cartridge's controls one button, as its page of buttons shows them: a control that still has
    /// its standard two, a key and a controller's, keeps the one of the device the player is on.
    /// </summary>
    public void KeepOneButton() => CartridgeControls.KeepOneButton(Session.Options, PlayControls, OnController);

    /// <summary>Takes <paramref name="pressed"/> off every control of its own that has it, so that no two give one button.</summary>
    /// <param name="pressed">The button about to be bound elsewhere, as a binding writes it.</param>
    private void LetGo(string pressed)
    {
        foreach (string control in OwnControls)
        {
            if (Session.Options.Bindings.TryGetValue(control, out List<string>? bound))
                bound.Remove(pressed);
        }
    }
}
