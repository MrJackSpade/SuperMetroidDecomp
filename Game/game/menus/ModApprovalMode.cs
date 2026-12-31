using System.Globalization;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Cinematics;
using Game.Data;

namespace Game.Menus;

/// <summary>
/// Asks the player whether a mod may reach its host and keep its store (#5922): the host its manifest names, with the caps it
/// gives, and the storage, in the look of the Godot game's own menus (<see cref="OptionsMenuLook"/>), over two rows, ALLOW and
/// DON'T ALLOW. It is asked the first time the mod is played with, as the title is first shown or the MODS page is left, and
/// again whenever its manifest changes; allowed, it is kept on the device (<see cref="Engine.Mods.ModApprovals"/>), and not
/// allowed, it is asked again as the game next starts. Each mod that waits is asked in turn, then <paramref name="then"/> is
/// gone on to.
/// </summary>
/// <param name="mod">The mod asked about.</param>
/// <param name="then">What is gone on to once no mod waits to be asked about.</param>
public partial class ModApprovalMode(InstalledMod mod, Func<GameMode> then) : RowsScreen, Settings.IShownUnfiltered
{
    /// <summary>Where the lines stand, how far apart, how many of them there is room for, and how many letters fit in one.</summary>
    private const int LinesX = 8, LinesY = 36, LineStep = 9, LinesMost = 14, LineLetters = (OptionsMenuLook.ScreenWidth - 2 * LinesX) / OptionsMenuLook.CellWidth;

    /// <summary>Where the first row stands, beneath the lines.</summary>
    private const int RowY = 176;

    /// <summary>The look and the sounds of the options' menus, which the screen shares; null until it is shown.</summary>
    private OptionsMenuData? _data;

    /// <summary>The screen that asks about the first mod of <paramref name="session"/> that waits to be asked about, going on to <paramref name="then"/> after the last; none where none waits.</summary>
    /// <param name="session">The game.</param>
    /// <param name="then">What is gone on to once no mod waits.</param>
    public static GameMode? Due(GameSession session, Func<GameMode> then)
    {
        ArgumentNullException.ThrowIfNull(session);
        return !session.Online.PlaysRecording && session.Online.Approvals.ToAsk(session.Mods) is [var first, ..] ? new ModApprovalMode(first, then) : null;
    }

    /// <inheritdoc/>
    protected override Laid Lay()
    {
        OptionsMenuData data = _data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        layer.AddChild(OptionsMenuLook.Heading(Session, data, Session.Text.Get("mod_allow_heading"), 0, OptionsMenuLook.ScreenWidth));
        string[] lines = [.. Said().SelectMany(line => (string[])[.. OptionsMenuLook.Wrapped(line, LineLetters), ""])];
        for (int at = 0; at < Math.Min(lines.Length, LinesMost); at++)
            layer.AddChild(OptionsMenuLook.Words(Session.Content, $"Line{at}", lines[at], OptionsMenuLook.Lettering.Small, LinesX, LinesY + at * LineStep));
        MenuRows rows = OptionsMenuLook.Rows(Session.Content, [new MenuRows.Row(Session.Text.Get("mod_allow")), new MenuRows.Row(Session.Text.Get("mod_refuse"))],
            OptionsMenuLook.NameX, values: null, firstRowY: RowY);
        layer.AddChild(rows);
        return new Laid(rows, cursor, Fade: null, data.MoveSound);
    }

    /// <summary>What the screen says of what the mod asks for: its host and caps, and its storage, each where it asks for it.</summary>
    private IEnumerable<string> Said()
    {
        string name = mod.Manifest.Name.ToUpperInvariant();
        if (mod.Manifest is { Host: { } host, Caps: { } caps })
        {
            yield return Session.Text.Get("mod_allow_host", ("mod", name), ("host", host.ToUpperInvariant()));
            yield return Session.Text.Get("mod_allow_caps", ("out", Figure(caps.MessageOut)), ("per_out", Figure(caps.PerSecondOut)), ("in", Figure(caps.MessageIn)), ("per_in", Figure(caps.PerSecondIn)));
        }

        if (mod.Manifest.Storage is { } storage)
            yield return Session.Text.Get("mod_allow_storage", ("mod", name), ("bytes", Figure(storage)));
    }

    /// <summary>A number as the screen writes it.</summary>
    /// <param name="number">The number.</param>
    private static string Figure(int number) => number.ToString(CultureInfo.InvariantCulture);

    /// <inheritdoc/>
    protected override GameMode Take(int row)
    {
        Sound((_data ?? throw new InvalidOperationException("The screen has not been shown.")).SelectSound);
        if (row == 0)
            Session.Online.Approvals.Allow(mod);
        else
            Session.Online.Approvals.Refuse(mod);
        return Due(Session, then) ?? then();
    }

    /// <inheritdoc/>
    protected override GameMode Back() => Take(1);
}
