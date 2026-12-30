using Engine.Content;
using Engine.Ui;
using Game.Menus;
using Godot;

namespace Game;

/// <summary>The words on the controls laid over play are in the small lettering of the game's own menus.</summary>
/// <param name="content">Where the lettering's fonts are read from.</param>
public sealed class MenuTouchLook(ContentLibrary content) : TouchLook
{
    /// <inheritdoc/>
    public override Vector2I SizeOf(string words)
    {
        ArgumentNullException.ThrowIfNull(words);
        return new Vector2I(words.Length * OptionsMenuLook.CellWidth, OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Small));
    }

    /// <inheritdoc/>
    public override Control Write(string words) => OptionsMenuLook.Words(content, "Words", words, OptionsMenuLook.Lettering.Small, 0, 0);
}
