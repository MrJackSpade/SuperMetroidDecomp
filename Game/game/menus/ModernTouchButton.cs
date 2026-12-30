using Engine.Content;
using Engine.Core;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>A button of the modern menus laid over the controls: rounded, its words in their lettering, as tall and lettered as large as the data has it (<see cref="ModernTouchButtonData"/>).</summary>
/// <param name="content">Where the lettering the controls' own words are in is read from.</param>
/// <param name="words">What it says.</param>
/// <param name="look">How tall it is and how large its words are.</param>
internal sealed partial class ModernTouchButton(ContentLibrary content, string words, ModernTouchButtonData look) : TouchButton(words, "", SizeOf(words, look), round: false, new MenuTouchLook(content))
{
    private readonly string _said = words;

    /// <summary>The size its words are written at.</summary>
    private readonly int _letters = look.Letters;

    private static Vector2 SizeOf(string words, ModernTouchButtonData look) => new(MathF.Ceiling(Math.Max(96, ModernFit.Wide(ModernTheme.Now.Strong, words, look.Letters) + 24)), look.Tall);

    /// <inheritdoc/>
    public override void _Draw()
    {
        ModernTheme theme = ModernTheme.Now;
        ModernPage.Round(this, new Rect2(Vector2.Zero, Size), theme.Edge, 5);
        ModernPage.Round(this, new Rect2(Vector2.Zero, Size).Grow(-0.7f), theme.Key, 4.4f);
        ModernPage.Write(this, theme, theme.Strong, _said, _letters, theme.Ink, (Size.X - ModernFit.Wide(theme.Strong, _said, _letters)) / 2, Size.Y / 2);
    }
}
