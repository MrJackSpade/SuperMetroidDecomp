using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Cinematics;
using Game.Schemes;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// What a player whose STYLE was GBA is told once, as the game starts, now that GBA is a mod (#5088): that they play
/// by CLASSIC, and where GBA went. In the look of the Godot game's own menus (<see cref="OptionsMenuLook"/>), over two rows:
/// OK, which goes on to the title, and MODS, which opens the page of mods.
/// </summary>
public partial class GbaMovedMode : RowsScreen, Settings.IShownUnfiltered
{
    /// <summary>The style as the settings had it, up to v2.0.x.</summary>
    private const string Before = "GBA";

    /// <summary>The rows, top to bottom, each by the name of its words.</summary>
    private static readonly string[] Choices = ["menu_ok", "mods_heading"];

    /// <summary>Where the lines stand, how far apart, and how many letters fit in one.</summary>
    private const int LinesX = 8, LinesY = 40, LineStep = 9, LineLetters = (OptionsMenuLook.ScreenWidth - 2 * LinesX) / OptionsMenuLook.CellWidth;

    /// <summary>Where the rows begin, beneath the lines.</summary>
    private const int RowsY = 160;

    /// <summary>The look and the sounds of the options' menus, which the screen shares; null until it is shown.</summary>
    private OptionsMenuData? _data;

    /// <summary>Whether the player of <paramref name="session"/> has GBA set as it was before it was a mod.</summary>
    /// <param name="session">The game, whose configuration holds the player's control style.</param>
    public static bool IsDue(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return new PlayerSettings(session.Configuration).ControlStyle == Before;
    }

    /// <summary>The control STYLE the player has chosen.</summary>
    [Configuration("Controls:Style")]
    private partial string ControlStyle { get; set; }

    /// <inheritdoc/>
    protected override Laid Lay()
    {
        // They are put on CLASSIC as they are told of it.
        ControlStyle = ClassicScheme.Called;
        Session.Options.Save();
        OptionsMenuData data = _data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        layer.AddChild(OptionsMenuLook.Heading(Session, data, Session.Text.Get("menu_controls"), 0, OptionsMenuLook.ScreenWidth));
        string[] lines = [.. Session.Text.Get("gba_moved").Split('\n').SelectMany(line => OptionsMenuLook.Wrapped(line, LineLetters))];
        for (int at = 0; at < lines.Length; at++)
            layer.AddChild(OptionsMenuLook.Words(Session.Content, $"Line{at}", lines[at], OptionsMenuLook.Lettering.Small, LinesX, LinesY + at * LineStep));
        MenuRows rows = OptionsMenuLook.Rows(Session.Content, [.. Choices.Select(choice => new MenuRows.Row(Session.Text.Get(choice)))], OptionsMenuLook.NameX, values: null, firstRowY: RowsY);
        layer.AddChild(rows);
        return new Laid(rows, cursor, Fade: null, data.MoveSound);
    }

    /// <inheritdoc/>
    protected override GameMode Take(int row) => Leave(row);

    /// <inheritdoc/>
    protected override GameMode Back() => Leave(0);

    /// <summary>Goes on at once, with the sound of a choice: to the title from its beginning, or to the page of mods.</summary>
    /// <param name="row">The row taken, of <see cref="Choices"/>; going back counts as OK, the first.</param>
    private GameMode Leave(int row)
    {
        Sound((_data ?? throw NotShown()).SelectSound);
        return row == 0 ? new TitleMode(TitleMode.Beginning.Afresh) : ModsMode.For(Session);
    }

    /// <summary>The error of using the screen before it has been entered.</summary>
    private static InvalidOperationException NotShown() => new("The screen has not been shown.");
}
