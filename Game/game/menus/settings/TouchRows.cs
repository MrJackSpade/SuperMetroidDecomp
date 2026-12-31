using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Data;
using Game.Schemes;
using Game.Settings;

namespace Game.Menus;

// The touch screen's settings (#4814, #4841), on Android alone: they are the machine's, as the window's rows are.

/// <summary>TOUCH CONTROLS, the controls laid over play on a touch screen, on or off as they are now (<see cref="TouchOverlay.ShownWith"/>).</summary>
[SettingRows("Touch:TouchControls")]
public sealed partial class TouchControlsRows : SettingsRows
{
    /// <summary>TOUCH CONTROLS as the player has set it, or none.</summary>
    [Configuration("Touch:TouchControls")]
    private partial bool? TouchControls { get; set; }

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() => !Godot.OS.HasFeature("android") ? [] :
        [Make.Toggle("menu_touch_controls", () => TouchOverlay.ShownWith(TouchControls), on => TouchControls = on)];
}

/// <summary>SCHEME, the touch screen's control scheme, stepped through those there are.</summary>
[SettingRows("Touch:Scheme")]
public sealed class TouchSchemeRows : SettingsRows, ITakes<SamusSchemes>
{
    /// <summary>The session's control schemes, handed as this is made.</summary>
    private SamusSchemes _schemes = null!;

    /// <inheritdoc/>
    void ITakes<SamusSchemes>.Take(SamusSchemes service) => _schemes = service;

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() => !Godot.OS.HasFeature("android") ? [] :
        [StyleRows.SchemeRow(Make, _schemes, Session, "menu_scheme", SchemeFor.Touch, () => _schemes.Touch(Session).Name) with { About = Make.About("menu_scheme") }];
}

/// <summary>LAYOUT, which opens the screen the player gives the scheme's controls their places on (#5084), laid over the menu.</summary>
[SettingRows("Touch:Places")]
public sealed partial class TouchPlacesRows : SettingsRows
{
    /// <summary>Where the player has put each of the touch controls, which the screen LAYOUT opens sets: the setting this class makes the row of.</summary>
    [Configuration("Touch:Places")]
    private partial IReadOnlyDictionary<string, string> TouchPlaces { get; }

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() => !Godot.OS.HasFeature("android") ? [] :
    [
        new(Words("menu_touch_layout"), () => "", OnConfirm: () => Menu.Open(TouchLayoutMode.Over(Menu.Mode, Session)), About: Make.About("menu_touch_layout")),
    ];
}

/// <summary>OPACITY, how much the touch controls show (#5196).</summary>
[SettingRows("Touch:TouchOpacity")]
public sealed class TouchOpacityRows : SettingsRows
{
    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() => !Godot.OS.HasFeature("android") ? [] : [Make.Of(Setting)];
}

/// <summary>
/// MAPPING, which opens the page that maps CLASSIC's buttons laid over play (#4814), held while the scheme is another, which has
/// none to map (#4840). On that page each button's row steps through the inputs the Mapping page offers of CLASSIC but the
/// directions, and RESET TO DEFAULT puts each back on what the player has on its control. The machine's, as the buttons are.
/// </summary>
[SettingRows("Touch:Mappings")]
public sealed partial class TouchMappingsRows : SettingsRows, ITakes<SamusSchemes>
{
    /// <summary>CLASSIC's buttons laid over play that may be mapped, each by the name of its words and the cartridge's control it stands for.</summary>
    private static readonly (string Words, string Control)[] TouchButtons =
    [
        (ClassicTouchScheme.WordsOf(Controls.A), Controls.A), (ClassicTouchScheme.WordsOf(Controls.B), Controls.B),
        (ClassicTouchScheme.WordsOf(Controls.X), Controls.X), (ClassicTouchScheme.WordsOf(Controls.Y), Controls.Y),
        (ClassicTouchScheme.WordsOf(Controls.L), Controls.L), (ClassicTouchScheme.WordsOf(Controls.R), Controls.R),
        (ClassicTouchScheme.WordsOf(Controls.Select), Controls.Select),
    ];

    /// <summary>The session's control schemes, handed as this is made.</summary>
    private SamusSchemes _schemes = null!;

    /// <inheritdoc/>
    void ITakes<SamusSchemes>.Take(SamusSchemes service) => _schemes = service;

    /// <summary>What the touch screen's buttons are mapped to, by the control each is for.</summary>
    [Configuration("Touch:Mappings")]
    private partial IReadOnlyDictionary<string, string> TouchMappings { get; set; }

    /// <summary>Where the menu's pages stand what is theirs, as the data has them.</summary>
    private OptionsMenuPagesData Placed => Session.Content.Data<MenuRowsData>(OptionsPieces.DataFile).OptionsMenu;

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() => !Godot.OS.HasFeature("android") ? [] :
    [
        Make.Opener(OptionsMenuMode.TouchMappingPage, OptionsMenuMode.MappingPage) with
        {
            Locked = () => !_schemes.Touch(Session).IsMapped, HeldWhy = Make.WordsIfHad("menu_held_unmapped"),
        },
    ];

    /// <inheritdoc/>
    protected override OptionsPage[] MadePages()
    {
        if (!Godot.OS.HasFeature("android"))
            return [];
        SchemeInput[] choices = [.. ClassicScheme.AllInputs.Where(input => !GameAction.Directions.Any(direction => direction.Name == input.Name))];
        int At(string control) => Array.FindIndex(choices, choice => choice.Name == new PlayerSettings(Configuration).TouchActionOf(Session.Options, control));
        return
        [
            new(OptionsMenuMode.TouchMappingPage, Words(OptionsMenuMode.TouchMappingPage),
            [
                .. TouchButtons.Select(button => new OptionsRow(Words(button.Words), () => Words(At(button.Control) is var at and >= 0 ? choices[at].Words : "menu_none"),
                    by => new PlayerSettings(Configuration).MapTouch(button.Control, choices[Choices.SteppedAt(Math.Max(0, At(button.Control)), by, choices.Length)].Name))),
                new(Words("menu_reset_to_default"), () => "", OnConfirm: () => TouchMappings = new Dictionary<string, string>()),
            ], Values: Placed.TouchMappingValueX),
        ];
    }
}
