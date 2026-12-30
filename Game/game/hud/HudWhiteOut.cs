using Engine.Ui;
using Godot;

namespace Game;

/// <summary>
/// The white laid over the screen once the escape's time has run out, over the HUD too. It is shown with the HUD, over
/// play, and not by the time up, because it stays as it stood when something takes play from beneath the time up.
/// </summary>
internal sealed class HudWhiteOut
{
    /// <summary>The white laid over the screen; null until it first shows.</summary>
    private ScreenFade? _fade;

    /// <summary>
    /// Shows how far time running out has whitened the screen, in parts of <see cref="Escape.WhiteOutParts"/>: all of
    /// it, the HUD included.
    /// </summary>
    /// <param name="over">The HUD, which the white is laid a layer over and is a child of.</param>
    /// <param name="parts">How many of those parts are white, 0 for a screen as it is.</param>
    public void Show(Hud over, int parts)
    {
        ArgumentNullException.ThrowIfNull(over);
        if (_fade is null)
        {
            if (parts == 0)
                return;
            _fade = new ScreenFade { Name = "WhiteOut", Colour = Colors.White, Layer = over.Layer + 1 };
            over.AddChild(_fade);
        }

        _fade.Cover(parts, Escape.WhiteOutParts);
    }
}
