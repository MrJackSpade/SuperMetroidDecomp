using Engine.Configuration;
using Engine.Input;
using Engine.Ui;

namespace Game.Menus;

/// <summary>ADVANCED, which opens the page a layout of the player's own is made on for a controller Godot reads wrongly, on Windows alone (#4753).</summary>
[ConfigurationRow("Gamepad:Advanced", Order = 50)]
public sealed class AdvancedRows : SettingsRows
{
    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() => Godot.OS.GetName() == "Windows" ? [Make.Opener(OptionsMenuMode.AdvancedPage)] : [];
}

/// <summary>
/// What the face buttons of the controller held are labelled, which the glyphs show and the menus confirm by: shown while a
/// controller is connected, last, its glyphs in a line under it. It is kept as it is stepped: the one held as it is shown or
/// stepped, or the one held as the page was made, once none is.
/// </summary>
[ConfigurationRow("Gamepad:FaceLabels", Order = 60)]
public sealed class FaceLabelsRows : SettingsRows
{
    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows()
    {
        if (Controllers.Held is not { } controller)
            return [];
        int Now() => Controllers.Held ?? controller;
        string Id() => ControllerInput.IdOf(Now());
        return
        [
            new(Words("menu_face_buttons"), () => Words($"menu_face_buttons_{Session.Options.ChosenLabels(Id()).ToString().ToLowerInvariant()}"), by =>
            {
                Session.Options.Label(Id(), FaceButtons.Step(Session.Options.ChosenLabels(Id()), by));
                Session.Options.Save();
            }, Glyphs: () => FaceButtons.GlyphsOf(ControllerInput.LabelsOf(Session.Options, Now()))),
        ];
    }
}
