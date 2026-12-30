using Engine.Ui;
using Godot;

namespace Game;

/// <summary>
/// A shoulder button of the pause screen's bar drawn pressed: the part of the bar's own picture that shows it, drawn a pixel
/// lower, so that it sinks into its well, its body lit and the end of its lower edge lit in the colours the pause screen's data
/// gives, its shine as it is; its letter, which is written over the bar and is not of its picture, sinks with it
/// (<see cref="Sinks"/>). No picture is made of it: the bar's is drawn again there with those colours changed
/// (<see cref="Recolouring"/>).
/// </summary>
public static class PressedShoulder
{
    /// <summary>How many pixels a button sinks as it is pressed.</summary>
    public const int Sinks = 1;

    /// <summary>
    /// The part <paramref name="button"/> of <paramref name="bar"/> drawn as <paramref name="lit"/> changes its colours, hidden,
    /// named "Pressed", and over it the part <paramref name="edge"/> drawn as <paramref name="litEdge"/> changes its, where it
    /// lies in the bar. Whoever asks places it.
    /// </summary>
    /// <param name="bar">The bar's picture, as the bar is drawn with it.</param>
    /// <param name="button">The part of the picture that sinks, in its pixels.</param>
    /// <param name="edge">The part of the button's lower edge that lights, in the picture's pixels.</param>
    /// <param name="lit">The body's colour in the picture, and the colour it lights to.</param>
    /// <param name="litEdge">The edge's colour in the picture, and the colour it lights to.</param>
    public static Sprite2D Of(Texture2D bar, Rect2 button, Rect2 edge, ColourSwap lit, ColourSwap litEdge)
    {
        ArgumentNullException.ThrowIfNull(bar);
        Sprite2D pressed = Part("Pressed", bar, button, lit);
        pressed.Visible = false;
        Sprite2D lower = Part("Edge", bar, edge, litEdge);
        lower.Position = edge.Position - button.Position;
        pressed.AddChild(lower);
        return pressed;
    }

    /// <summary>The part <paramref name="part"/> of <paramref name="bar"/>, drawn from its corner with <paramref name="swap"/> changing its colours.</summary>
    /// <param name="name">What the node is named, and what the change of colours is asked under.</param>
    /// <param name="bar">The bar's picture.</param>
    /// <param name="part">The part drawn, in the picture's pixels.</param>
    /// <param name="swap">The one colour changed.</param>
    private static Sprite2D Part(string name, Texture2D bar, Rect2 part, ColourSwap swap)
    {
        var sprite = new Sprite2D
        {
            Name = name, Texture = bar, Centered = false, RegionEnabled = true, RegionRect = part,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
        };
        new Recolouring(sprite).Recolour(name, [swap]);
        return sprite;
    }
}
