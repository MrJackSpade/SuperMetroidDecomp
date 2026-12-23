using Engine.Ui;
using Game.Menus;
using Godot;

namespace Game;

/// <summary>The words on the controls laid over play are in the small lettering of the game's own menus.</summary>
public sealed class MenuTouchLook : TouchLook
{
    /// <summary>The one there is.</summary>
    public static MenuTouchLook Instance { get; } = new();

    /// <summary>The look, which keeps nothing.</summary>
    private MenuTouchLook()
    {
    }

    /// <inheritdoc/>
    public override Vector2I SizeOf(string words)
    {
        ArgumentNullException.ThrowIfNull(words);
        return new Vector2I(words.Length * OptionsMenuLook.CellWidth, OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Small));
    }

    /// <inheritdoc/>
    public override Control Write(string words) => OptionsMenuLook.Words("Words", words, OptionsMenuLook.Lettering.Small, 0, 0);
}
