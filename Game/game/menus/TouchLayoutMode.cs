using Engine.Core;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The screen the player moves and resizes the controls laid over play on (#5084), come to from the options' Touch page,
/// as the engine has it (<see cref="TouchLayoutScreen"/>): in the menus' small lettering, with the options' sound of a choice.
/// Its own two buttons are the modern menus' where the options are; the controls are as they stand over play.
/// </summary>
/// <param name="over">The options menu it was opened from, kept beneath it and handed back to.</param>
public partial class TouchLayoutMode(GameMode over) : TouchLayoutScreen(over), Settings.IShownUnfiltered
{
    /// <summary>Whether the options it was opened from are the modern ones.</summary>
    private bool Modern => Keeps is OptionsMenuMode && MainMenu.Drawn(Session);

    /// <inheritdoc/>
    protected override TouchLook Look => MenuTouchLook.Instance;

    /// <inheritdoc/>
    protected override Color Marks => Modern ? ModernTheme.Now.Accent : base.Marks;

    /// <inheritdoc/>
    protected override TouchButton MakeButton(string words) => Modern ? new ModernTouchButton(ModernWords.Cased(words)) : base.MakeButton(words);

    /// <summary>As tall as the HUD's own strip, so that the controls stand from the title's settings where play has them.</summary>
    protected override int StripWithNoPlay => Session.Content.LoadTexture(Session.Content.Data<Rebirth.Values.Game.HudValues>("hud/hud.json").Template).GetHeight();

    /// <inheritdoc/>
    protected override string ChoiceSound => Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile).SelectSound;
}

/// <summary>A button of the modern menus laid over the controls: rounded, its words in their lettering.</summary>
internal sealed partial class ModernTouchButton(string words) : TouchButton(words, "", SizeOf(words), round: false, MenuTouchLook.Instance)
{
    private const int Tall = 26, Letters = 9;

    private readonly string _said = words;

    private static Vector2 SizeOf(string words) => new(MathF.Ceiling(Math.Max(96, ModernPage.Wide(ModernTheme.Now.Strong, words, Letters) + 24)), Tall);

    /// <inheritdoc/>
    public override void _Draw()
    {
        ModernTheme theme = ModernTheme.Now;
        ModernPage.Round(this, new Rect2(Vector2.Zero, Size), theme.Edge, 5);
        ModernPage.Round(this, new Rect2(Vector2.Zero, Size).Grow(-0.7f), theme.Key, 4.4f);
        ModernPage.Write(this, theme, theme.Strong, _said, Letters, theme.Ink, (Size.X - ModernPage.Wide(theme.Strong, _said, Letters)) / 2, Size.Y / 2);
    }
}
