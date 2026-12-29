using Engine.Core;
using Engine.Ui;
using Godot;

namespace Game.Menus;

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
