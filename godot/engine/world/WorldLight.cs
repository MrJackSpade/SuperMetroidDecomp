using Godot;

namespace Engine.World;

/// <summary>
/// How lit the world is while play is on screen: a canvas modulate over everything drawn on the main canvas, the rooms
/// and all that stands in them, so that only what gives off light shows bright (the experiment of #3999). The world
/// is always somewhat dark (<see cref="WorldDark"/>), and a room may darken it further (<see cref="RoomDark"/>), as a
/// Fireflea room does. A canvas takes one modulate only, so this is the one, kept by the session, and drawn only while
/// play is on screen or kept beneath the mode in control. What is laid over play on a layer of its own (the HUD, the
/// menus) is not darkened. Presentation alone: nothing of play reads it.
/// </summary>
public sealed class WorldLight
{
    /// <summary>How dark the world always is, as a share taken from every colour: a tenth of what light was left (0.38) taken again.</summary>
    public const float WorldDark = 0.658f;

    private readonly CanvasModulate _cover = new() { Name = "WorldLight", Visible = false };
    private bool _drawn;
    private float _roomDark;

    /// <summary>The world's light, drawn under <paramref name="host"/>.</summary>
    public WorldLight(Node host)
    {
        ArgumentNullException.ThrowIfNull(host);
        host.AddChild(_cover);
        Show();
    }

    /// <summary>
    /// How much darker a room makes it beyond the world's own dark, as a share taken from what light is left: none, the
    /// usual, to one, black.
    /// </summary>
    public float RoomDark
    {
        get => _roomDark;
        set
        {
            _roomDark = Math.Clamp(value, 0f, 1f);
            Show();
        }
    }

    /// <summary>How much light is left on the world, as a share of every colour: the light every light is measured against.</summary>
    public float Left => (1 - WorldDark) * (1 - _roomDark);

    /// <summary>
    /// What something that gives off its own light (a shot, a flare) is modulated by so that it shows as bright as it
    /// is through the dark: the dark undone. White while the dark is not drawn, and while it leaves no light at all,
    /// when nothing can show through it.
    /// </summary>
    public Color Shining => _drawn && Left > 0 ? new Color(1 / Left, 1 / Left, 1 / Left) : Colors.White;

    /// <summary>
    /// What the world is modulated by now: the light left while the dark is drawn, white while it is not. For what is
    /// drawn of the world on a layer of its own, which the dark does not reach, to be as dark as the rest of it.
    /// </summary>
    public Color Dimming => _drawn ? new Color(Left, Left, Left) : Colors.White;

    /// <summary>Draws the dark only while <paramref name="drawn"/>: while play is on screen or kept beneath the mode in control.</summary>
    public void DrawWhile(bool drawn)
    {
        _drawn = drawn;
        Show();
    }

    private void Show()
    {
        float left = Left;
        _cover.Color = new Color(left, left, left);
        _cover.Visible = _drawn;
    }
}
