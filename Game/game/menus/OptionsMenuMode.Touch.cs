using System.Diagnostics.CodeAnalysis;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Assists;
using Game.Data;
using Engine.Filters;
using Game.Schemes;
using Game.Settings;

namespace Game.Menus;

/// <content>
/// The touch controls' pages: the TOUCH page and its mapping of CLASSIC's buttons.
/// </content>
public partial class OptionsMenuMode
{
    /// <summary>
    /// On Android, the Touch page (#4814, #4841): the controls laid over play on a touch screen, TOUCH CONTROLS, on or off
    /// as they are now, their SCHEME, the LAYOUT the player gives that scheme's controls (#5084), their OPACITY (#5196), and the MAPPING of CLASSIC's
    /// buttons, held while the scheme is another, which has none to map (#4840); and the page that maps them. They are the machine's, as the window's rows are.
    /// </summary>
    private OptionsPage[] TouchPages()
    {
        if (!Godot.OS.HasFeature("android"))
            return [];
        return
        [
            Page(TouchPage,
            [
                Make.Toggle("menu_touch_controls", () => TouchOverlay.ShownWith(TouchControls),
                    on => TouchControls = on),
                SchemeRow("menu_scheme", SchemeFor.Touch, () => _schemes.Touch(Session).Name) with { About = Make.About("menu_scheme") },
                new(Words("menu_touch_layout"), () => "", OnConfirm: () => _opening = TouchLayoutMode.Over(this, Session), About: Make.About("menu_touch_layout")),
                Make.Of("Touch:TouchOpacity"),
                Make.Opener(TouchMappingPage, MappingPage) with
                {
                    Locked = () => !_schemes.Touch(Session).IsMapped, HeldWhy = Make.WordsIfHad("menu_held_unmapped"),
                },
            ], within: ControlsPage, values: Placed.ControlsValueX),
            .. TouchMappingPages(),
        ];
    }

    /// <summary>CLASSIC's buttons laid over play that may be mapped, each by the name of its words and the cartridge's control it stands for.</summary>
    private static readonly (string Words, string Control)[] TouchButtons =
    [
        (ClassicTouchScheme.WordsOf(Controls.A), Controls.A), (ClassicTouchScheme.WordsOf(Controls.B), Controls.B),
        (ClassicTouchScheme.WordsOf(Controls.X), Controls.X), (ClassicTouchScheme.WordsOf(Controls.Y), Controls.Y),
        (ClassicTouchScheme.WordsOf(Controls.L), Controls.L), (ClassicTouchScheme.WordsOf(Controls.R), Controls.R),
        (ClassicTouchScheme.WordsOf(Controls.Select), Controls.Select),
    ];

    /// <summary>
    /// On Android, the page that maps CLASSIC's buttons laid over play (#4814): each button's row steps through the inputs
    /// the Mapping page offers of CLASSIC but the directions, and RESET TO DEFAULT puts each back on what the player has on its
    /// control. The machine's, as the buttons are.
    /// </summary>
    private OptionsPage[] TouchMappingPages()
    {
        if (!Godot.OS.HasFeature("android"))
            return [];
        SchemeInput[] choices = [.. ClassicScheme.AllInputs.Where(input => !GameAction.Directions.Any(direction => direction.Name == input.Name))];
        int At(string control) => Array.FindIndex(choices, choice => choice.Name == new PlayerSettings(Configuration).TouchActionOf(Session.Options, control));
        return
        [
            Page(TouchMappingPage,
            [
                .. TouchButtons.Select(button => new OptionsRow(Words(button.Words), () => Words(At(button.Control) is var at and >= 0 ? choices[at].Words : "menu_none"),
                    by => new PlayerSettings(Configuration).MapTouch(button.Control,
                        choices[Choices.SteppedAt(Math.Max(0, At(button.Control)), by, choices.Length)].Name))),
                new(Words("menu_reset_to_default"), () => "", OnConfirm: () => {
                    TouchMappings = new Dictionary<string, string>();
                }),
            ], within: TouchPage, values: Placed.TouchMappingValueX),
        ];
    }
}
