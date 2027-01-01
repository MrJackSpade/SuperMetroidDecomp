using Engine.Configuration;
using Engine.Core;
using Engine.Ui;
using Game.Assists;

namespace Game.Menus;

// The tester's debug page's rows (#4572).

/// <summary>ENDING TIME, the clear time the ending takes, a tester's tool for reaching each of its endings (#4447): off, then from nothing up by the hour, round again.</summary>
[SettingRows("Debug:EndingTime")]
public sealed partial class EndingTimeRows : SettingsRows
{
    /// <summary>The time, in minutes, the ending takes the game to have been cleared in; none for the time played.</summary>
    [Configuration("Debug:EndingTime")]
    private partial int? EndingTime { get; set; }

    /// <summary>Where the menu's pages stand what is theirs, and the ending's time's steps, as the data has them.</summary>
    private OptionsMenuPagesData Placed => Session.Content.Data<MenuRowsData>(OptionsPieces.DataFile).OptionsMenu;

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() =>
        [new(Words("menu_ending_time"), () => EndingTime is { } minutes ? $"{minutes / 60}.{minutes % 60:00}" : Words("menu_off"), Step)];

    /// <summary>The ending's time one step on or back.</summary>
    /// <param name="by">1 for an hour on, -1 for one back.</param>
    private void Step(int by)
    {
        int step = Placed.EndingStep;
        int steps = Placed.EndingMost / step + 2;
        int at = EndingTime is { } minutes ? minutes / step + 1 : 0;
        at = (at + by + steps) % steps;
        EndingTime = at == 0 ? null : (at - 1) * step;
    }
}

/// <summary>The tester's assists, before the ending's time: INVINCIBILITY, INFINITE AMMO, ALL EQUIPMENT, UNLOCK TOURIAN, RESET BOSSES, HOLD COUNTDOWN and REVEAL MAP.</summary>
[ConfigurationRow("Debug:Assists", Order = 10)]
public sealed class AssistRows : SettingsRows, ITakes<TesterAssists>
{
    /// <summary>The session's tester's assists, handed as this is made.</summary>
    private TesterAssists _assists = null!;

    /// <inheritdoc/>
    void ITakes<TesterAssists>.Take(TesterAssists service) => _assists = service;

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows()
    {
        AssistSettings assists = _assists.Settings;
        return
        [
            Make.Toggle("menu_invincibility", () => assists.Invincible, on => assists.Invincible = on),
            Make.Toggle("menu_infinite_ammo", () => assists.AmmoNeverRunsOut, on => assists.AmmoNeverRunsOut = on),
            Make.Toggle("menu_all_equipment", () => assists.GrantsAllEquipment, on => assists.GrantsAllEquipment = on),
            Make.Toggle("menu_unlock_tourian", () => assists.TourianOpen, on => assists.TourianOpen = on),
            Make.Toggle("menu_reset_bosses", () => assists.ResetsBossesOnLoad, on => assists.ResetsBossesOnLoad = on),
            Make.Toggle("menu_hold_countdown", () => assists.CountdownHolds, on => assists.CountdownHolds = on),
            new(Words("menu_reveal_map"),
                () => Words(assists.MapReveal switch { MapReveal.AsPlayed => "menu_off", MapReveal.Charted => "menu_reveal_public", _ => "menu_reveal_secret" }),
                by => assists.MapReveal = (MapReveal)(((int)assists.MapReveal + by + 3) % 3)),
        ];
    }
}

/// <summary>The glitch beams, each switched on here, no more than one at a time (#4585).</summary>
[ConfigurationRow("Debug:GlitchBeams", Order = 100)]
public sealed class GlitchBeamRows : SettingsRows
{
    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() =>
    [
        .. GlitchBeams.All.Select(glitch => Make.Toggle(glitch.Words, () => GlitchBeams.IsOn(Session.Player.Inventory, glitch.Beams),
            on => GlitchBeams.Switch(Session.Player.Inventory, glitch.Beams, on))),
    ];
}

/// <summary>HYPER BEAM, the one the end of the game gives, switched on and off here.</summary>
[ConfigurationRow("Debug:HyperBeam", Order = 110)]
public sealed class HyperBeamRows : SettingsRows
{
    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() =>
        [Make.Toggle("menu_hyper_beam", () => HyperBeamAssist.IsOn(Session.Player.Inventory), on => HyperBeamAssist.Switch(Session.Player.Inventory, on))];
}
