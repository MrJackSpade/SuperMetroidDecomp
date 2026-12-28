using Engine.Content;
using Engine.Input;
using Engine.Ui;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// The settings on the pause screen's bar: with the menus' modern look L is their own on every page, SETTINGS beside it on
/// the plate CONFIG has, and drops them over the page it is pressed on. The cartridge has none, so while play is held to
/// the cartridge's the bar is as it was, the options a page of its ring.
/// </summary>
public partial class PauseScreen
{
    /// <summary>The letters of the settings' plate; null until they are first asked for.</summary>
    private LetterFont? _settingsLetters;

    /// <summary>Whether L drops the settings rather than turning to the page before.</summary>
    private bool LeftIsSettings => Menus.MainMenu.Drawn(Session);

    /// <summary>The settings' word and the letters it is written in: its own, or CONFIG in CONFIG's where a language's word has a letter they lack.</summary>
    private (LetterFont Letters, string Words) SettingsLettering()
    {
        _settingsLetters ??= LetterFont.Read(Session.Content, "pause/settings_letters.json");
        string words = Session.Text.Get("title_menu_options");
        return words.All(_settingsLetters.Has) ? (_settingsLetters, words)
            : (_optionsButtonLetters ??= LetterFont.Read(Session.Content, "pause/config_letters.json"), Session.Text.Get("pause_config"));
    }

    /// <summary>
    /// How much wider the plates at both sides of the bar are than their pictures, each toward EXIT, for the settings' word to
    /// fit its own and the bar to stay even about its middle; none where the bar is the cartridge's.
    /// </summary>
    private int Widened
    {
        get
        {
            if (!LeftIsSettings)
                return 0;
            (LetterFont letters, string words) = SettingsLettering();
            return Math.Max(0, 2 * (int)OptionsButtonWords.X + letters.WidthOf(words) - OptionsButton.GetWidth());
        }
    }

    /// <summary>The bar's light edge, as the plates' own top rows have it; read as it is first shown, once <see cref="OptionsButton"/> is there.</summary>
    private static Color BarEdge => s_barEdge ??= OptionsButton.GetImage().GetPixel(0, 0);

    private static Color? s_barEdge;

    /// <summary>Shows <paramref name="plate"/>, a side's, at <paramref name="at"/> in <paramref name="parent"/>, <see cref="Widened"/>, with the bar's edge at its ends.</summary>
    private void PlacePlate(Node2D parent, Texture2D plate, Vector2 at)
    {
        if (Widened == 0)
        {
            Place(parent, plate, at);
            return;
        }

        parent.AddChild(new ColorRect
        {
            Name = "Edge", Color = BarEdge, Position = at - new Vector2(1, 0), Size = plate.GetSize() + new Vector2(Widened + 2, 0),
            MouseFilter = Control.MouseFilterEnum.Ignore,
        });
        parent.AddChild(new NinePatchRect
        {
            Name = "Plate", Texture = plate, Position = at, Size = plate.GetSize() + new Vector2(Widened, 0),
            PatchMarginLeft = 2, PatchMarginTop = 2, PatchMarginRight = 3, PatchMarginBottom = 4,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest, MouseFilter = Control.MouseFilterEnum.Ignore,
        });
    }

    /// <summary>Shows the settings' plate at <paramref name="at"/> in <paramref name="parent"/>, its word in its middle.</summary>
    private void ShowSettingsPlate(Node2D parent, Vector2 at)
    {
        (LetterFont letters, string words) = SettingsLettering();
        PlacePlate(parent, OptionsButton, at);
        int wide = OptionsButton.GetWidth() + Widened;
        parent.AddChild(new Label
        {
            Name = "Settings", Text = words, LabelSettings = letters.Layers[^1],
            Position = at + new Vector2((wide - letters.WidthOf(words)) / 2, OptionsButtonWords.Y),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest, MouseFilter = Control.MouseFilterEnum.Ignore,
        });
    }

    /// <summary>
    /// Whether <paramref name="input"/> presses L where it is the settings' own, or clicks or taps its side of the bar. Only
    /// as it goes down: held on from play or from the settings just closed, it drops none.
    /// </summary>
    private bool AsksForSettings(GameInput input) =>
        LeftIsSettings && (input.WasPressed(Actions.MenuPageLeft) || PressedOn(input, _sides?.Left));

    /// <summary>Drops the settings over the page showing, which stays as it is, once this update is done; L stays pressed till they lift.</summary>
    private void DropSettings()
    {
        Sound(_ => Sounds.SheetDrop);
        ShowPressed(_sides?.Left);
        (_lit, _turn) = (Lit.OnOptionsPage, PageTurn.Loading);
    }
}
