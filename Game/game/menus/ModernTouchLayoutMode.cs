using Engine.Core;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The screen the player moves and resizes the controls laid over play on (<see cref="TouchLayoutMode"/>), opened from the
/// options in the menus' modern look: its marks in the theme's accent, and its own two buttons the modern menus'.
/// </summary>
/// <param name="over">The options menu it was opened from, kept beneath it and handed back to.</param>
public partial class ModernTouchLayoutMode(GameMode over) : TouchLayoutMode(over)
{
    /// <inheritdoc/>
    protected override Color Marks => ModernTheme.Now.Accent;

    /// <inheritdoc/>
    protected override TouchButton MakeButton(string words) => new ModernTouchButton(Session.Content, ModernWords.Cased(Session.Text, words), Session.Content.Data<ModernMenuData>(ModernPage.DataFile).TouchButton);
}
