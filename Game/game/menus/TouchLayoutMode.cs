using Engine.Core;
using Engine.Ui;

namespace Game.Menus;

/// <summary>
/// The screen the player moves and resizes the controls laid over play on (#5084), come to from the options' Touch page,
/// as the engine has it (<see cref="TouchLayoutScreen"/>): in the menus' small lettering, with the options' sound of a choice.
/// </summary>
/// <param name="over">The options menu it was opened from, kept beneath it and handed back to.</param>
public partial class TouchLayoutMode(GameMode over) : TouchLayoutScreen(over)
{
    /// <inheritdoc/>
    protected override TouchLook Look => MenuTouchLook.Instance;

    /// <inheritdoc/>
    protected override string ChoiceSound => Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile).SelectSound;
}
