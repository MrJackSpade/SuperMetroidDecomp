using Engine.Core;
using Engine.Input;
using Game.Data;

namespace Game.Settings;

/// <summary>
/// The control style (#4295), set on the Controls page: CLASSIC, the cartridge's controls with a SELECT button for each
/// item beside its item select; GBA, the same, with the ARM button held putting the chosen item in her hand and its
/// letting go putting it away; or MODERN, each item on a button of its own that uses it at once. Where play is held to the
/// cartridge's (<see cref="CartridgePlay.Holds"/>) the controls are the cartridge's, whatever is set: Classic with none of
/// the item buttons.
/// </summary>
public static class ControlStyle
{
    /// <summary>The three styles.</summary>
    public enum Kind
    {
        /// <summary>The cartridge's controls, and the item buttons as quick toggles.</summary>
        Classic,

        /// <summary>Classic's, with the chosen item in her hand only while ARM is held.</summary>
        Gba,

        /// <summary>Each item used at once from a button of its own.</summary>
        Modern,
    }

    /// <summary>The style in force for <paramref name="session"/> now.</summary>
    public static Kind Of(GameSession session) => CartridgePlay.Holds(session)
        ? Kind.Classic
        : PlayerSettings.ControlStyle.In(session.Settings) switch
        {
            "CLASSIC" => Kind.Classic,
            "GBA" => Kind.Gba,
            "MODERN" => Kind.Modern,
            string other => throw new InvalidOperationException($"No control style is called \"{other}\"."),
        };

    /// <summary>Whether the item buttons do anything now: not where play is held to the cartridge's.</summary>
    public static bool ItemButtonsWork(GameSession session) => !CartridgePlay.Holds(session);

    /// <summary>
    /// The input play goes by, from what the player is doing (<paramref name="input"/>). In the Modern style item select
    /// and item cancel do nothing, each item having its button (#4455, #4456), and an item's button held holds the
    /// action that uses it, the shot or, for the X-ray scope, the run, and pressed presses it; otherwise it is as it is.
    /// </summary>
    public static GameInput Interprets(GameSession session, GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (Of(session) != Kind.Modern)
            return input;
        input = input.Without(Actions.ItemSelect).Without(Actions.ItemCancel);
        var held = new List<GameAction>();
        var pressed = new List<GameAction>();
        foreach ((GameAction button, string item) in Actions.ItemButtons)
        {
            GameAction uses = UsedBy(item);
            if (input.IsHeld(button))
                held.Add(uses);
            if (input.WasPressed(button))
                pressed.Add(uses);
        }

        return held.Count == 0 && pressed.Count == 0 ? input : input.With(held, pressed);
    }

    /// <summary>The action that uses <paramref name="item"/> once it is in hand: the run for the X-ray scope, the shot for every other.</summary>
    public static GameAction UsedBy(string item) => item == Equipment.XrayScope ? Actions.Run : GameAction.Attack;
}
