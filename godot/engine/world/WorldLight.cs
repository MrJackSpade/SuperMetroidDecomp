using Godot;

namespace Engine.World;

/// <summary>
/// How lit the world is while play is on screen: a canvas modulate over everything drawn on the main canvas, the rooms
/// and all that stands in them, so that only what gives off light shows bright (the experiment of #3999). The world
/// is always somewhat dark (<see cref="WorldDark"/>), and a room may darken it further (<see cref="RoomDark"/>), as a
/// Fireflea room does. A canvas takes one modulate only, so this is the one, kept by the session, and drawn only while
/// play is on screen or kept beneath the mode in control. What is laid over play on a layer of its own (the HUD, the
/// menus) is not darkened. It holds too which of the experiment's looks are shown (<see cref="Shows"/>): each can be
/// switched off on its own, and every effect of a kind reads its switch where it decides whether to show. The lights
/// cast onto the room and what casts their shadows are every light and every occluder in the game, so it switches
/// those itself, as each comes into the game and whenever their look is switched. Presentation alone: nothing of play
/// reads it.
/// </summary>
public sealed class WorldLight
{
    /// <summary>How dark the world always is, as a share taken from every colour: a tenth of what light was left (0.38) taken again.</summary>
    public const float WorldDark = 0.658f;

    /// <summary>
    /// How dark a lit room still is, as a share taken from every colour: slightly, so that what gives off light still
    /// stands out a little in it (the owner's, 2026-12-02, #4274); a little darker again, so it stands out a little more
    /// (the owner's, 2026-12-03, #4408), and darker again on seeing that: "still too bright".
    /// </summary>
    public const float LitRoomDark = 0.45f;

    private readonly CanvasModulate _cover = new() { Name = "WorldLight", Visible = false };
    private readonly HashSet<Look> _off = [];
    private readonly Node _host;
    private bool _watching;
    private bool _drawn;
    private float _roomDark;
    private bool _roomLit;

    /// <summary>The world's light, drawn under <paramref name="host"/>.</summary>
    public WorldLight(Node host)
    {
        ArgumentNullException.ThrowIfNull(host);
        _host = host;
        host.AddChild(_cover);
        if (host.IsInsideTree())
            Watch();
        else
            host.TreeEntered += Watch;
        Show();
    }

    /// <summary>From when its host is in the game: every light and occluder that comes into it takes its look's switch.</summary>
    private void Watch()
    {
        if (_watching)
            return;
        _watching = true;
        SceneTree tree = _host.GetTree();
        tree.NodeAdded += Switched;
        // A session ended takes its switches with it.
        _host.TreeExiting += () =>
        {
            tree.NodeAdded -= Switched;
            _watching = false;
        };
    }

    /// <summary>
    /// A light cast onto the room is shown while thrown light is; an occluder casts shadows while shadows are shown. What
    /// blocks light as a thing does (<see cref="Actors.Components.BlocksLight"/>) reads the switch itself, as it shows
    /// and hides itself.
    /// </summary>
    private void Switched(Node node)
    {
        if (node is PointLight2D light)
            light.Visible = Shows(Look.Lighting);
        else if (node is LightOccluder2D occluder and not Actors.Components.BlocksLight)
            occluder.Visible = Shows(Look.Lighting);
    }

    /// <summary>Every light and occluder in the game, switched as their looks are now.</summary>
    private void SwitchAll(Node node)
    {
        Switched(node);
        foreach (Node child in node.GetChildren(includeInternal: true))
            SwitchAll(child);
    }

    /// <summary>
    /// How much darker a room makes it beyond the world's own dark, as a share taken from what light is left: none, the
    /// usual, to one, black. It is the cartridge's dark, as a Fireflea room's: it is taken whatever the lighting is set
    /// to, switched off or at no darkness (#4513).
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

    /// <summary>
    /// Whether the room in play is lit, so that only a slight dark lies over it (<see cref="LitRoomDark"/>), in place of
    /// the world's own and any of the room's: as inside the Wrecked Ship once its power is back (<see cref="RoomVersion.Lit"/>).
    /// </summary>
    public bool RoomLit
    {
        get => _roomLit;
        set
        {
            _roomLit = value;
            Show();
        }
    }

    /// <summary>
    /// How much light is left on the world, as a share of every colour: the light every light is measured against. What
    /// the lighting leaves, and of that what the room's own dark leaves, which a lit room has none of.
    /// </summary>
    public float Left => LightingLeft * (_roomLit ? 1 : 1 - _roomDark);

    /// <summary>
    /// The light the lighting leaves: all of it while the lighting is switched off; otherwise the world's own dark, or a
    /// lit room's slight one, at the share of it the darkness is set to, up to the usual; and past it, the usual dark
    /// laid over the world again as many times as the share is (#4565): twice, at a share of two, leaves the share of
    /// the light the usual leaves of what it left.
    /// </summary>
    private float LightingLeft
    {
        get
        {
            if (!Shows(Look.Lighting))
                return 1;
            float dark = _roomLit ? LitRoomDark : WorldDark;
            return _darkness <= 1 ? 1 - _darkness * dark : MathF.Pow(1 - dark, _darkness);
        }
    }

    /// <summary>The most the darkness is laid over the world, as a share of the usual: twice it (#4565).</summary>
    public const float MostDarkness = 2;

    private float _darkness = 1;

    /// <summary>
    /// How much of the darkness is laid over the world, as a share of the usual: none, the world as the cartridge shows
    /// it, through one, the usual, to <see cref="MostDarkness"/>, the usual laid twice.
    /// </summary>
    public float Darkness
    {
        get => _darkness;
        set
        {
            _darkness = Math.Clamp(value, 0f, MostDarkness);
            Show();
        }
    }

    /// <summary>
    /// Whether the look <paramref name="look"/> is shown: every look is, until it is switched off, and none is while the
    /// cartridge's look alone is shown (<see cref="ShowsCartridgeOnly"/>).
    /// </summary>
    public bool Shows(Look look) => !_cartridgeOnly && !_off.Contains(look);

    /// <summary>Switches the look <paramref name="look"/> on or off, from the next frame drawn.</summary>
    public void Switch(Look look, bool on)
    {
        if (_off.Contains(look) != on)
            return;
        if (on)
            _off.Remove(look);
        else
            _off.Add(look);
        if (look == Look.Lighting && _host.IsInsideTree())
            SwitchAll(_host.GetTree().Root);
        Show();
    }

    private bool _cartridgeOnly;

    /// <summary>
    /// Whether the cartridge's look alone is shown, every look laid over it held off whatever its switch says: for a
    /// scene shown as the cartridge showed it, as the opening's flashbacks are (#4545). The switches are kept, and show
    /// again as they say once it is let go.
    /// </summary>
    public bool ShowsCartridgeOnly
    {
        get => _cartridgeOnly;
        set
        {
            if (_cartridgeOnly == value)
                return;
            _cartridgeOnly = value;
            if (_host.IsInsideTree())
                SwitchAll(_host.GetTree().Root);
            Show();
        }
    }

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
        _cover.Visible = _drawn && (Shows(Look.Lighting) || left < 1);
    }
}
