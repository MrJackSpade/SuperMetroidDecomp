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

    /// <summary>
    /// The bar as the menus are drawn now: the settings can change that while the screen is up. While a movie is played it
    /// is the cartridge's own, whatever the menus' look.
    /// </summary>
    private Bar BarNow => Settings.CartridgePlay.PlaysMovie(Session) ? s_cartridgeBar
        : Menus.MainMenu.Drawn(Session) ? _settingsBar ??= new SettingsBar(this) : s_bar;

    private static readonly Bar s_bar = new();

    private static readonly CartridgeBar s_cartridgeBar = new();

    private SettingsBar? _settingsBar;

    /// <summary>The pause screen's bar as the cartridge has it: L and R turn through the pages, the options one of them.</summary>
    private class Bar
    {
        /// <summary>The screen opens at the player's asking.</summary>
        public virtual void Opened()
        {
        }

        /// <summary>Whether L turns to the page before.</summary>
        public virtual bool LeftTurnsBack => true;

        /// <summary>Adds the options to <paramref name="ring"/>, the pages turned through, where they are one of them.</summary>
        public virtual void AddOptions(List<Named> ring) => ring.Add(Named.Options);

        /// <summary>What L and R turn to from the page at <paramref name="at"/> of <paramref name="ring"/>, <paramref name="next"/> being the one after it.</summary>
        public virtual (Named? Left, Named? Right) Sides(List<Named> ring, int at, Named next) => (ring[(at + ring.Count - 1) % ring.Count], next);

        /// <summary>How much wider the plates at both sides of the bar are than their pictures.</summary>
        public virtual int Widened => 0;

        /// <summary>Whether <paramref name="input"/> asks for the settings by the bar.</summary>
        public virtual bool AsksForSettings(GameInput input) => false;

        /// <summary>Shows the plate that names the options at <paramref name="at"/> in <paramref name="parent"/>, where the bar has one of its own; whether it did.</summary>
        public virtual bool ShowsOptionsPlate(Node2D parent, Vector2 at) => false;
    }

    /// <summary>
    /// The bar while a movie is played: the cartridge's, whose L turns to the page before and R to the page after, none
    /// beyond either end, and which has no options among its pages. The owner's decision, #5917: "Cartridge pages in
    /// movies"; TAS SYNC keeps the options a page of the ring.
    /// </summary>
    private sealed class CartridgeBar : Bar
    {
        /// <inheritdoc/>
        public override void AddOptions(List<Named> ring)
        {
        }

        /// <summary>The pages before and after, none past the ring's ends.</summary>
        /// <inheritdoc/>
        public override (Named? Left, Named? Right) Sides(List<Named> ring, int at, Named next) =>
            (at > 0 ? ring[at - 1] : null, at < ring.Count - 1 ? ring[at + 1] : null);
    }

    /// <summary>The bar with the menus' modern look: L is the settings' own on every page, and drops them over the page it is pressed on.</summary>
    private sealed class SettingsBar(PauseScreen screen) : Bar
    {
        /// <summary>The planet the settings show is made while the screen opens, to be there as their sheet drops.</summary>
        /// <inheritdoc/>
        public override void Opened() => Menus.ZebesMap.Begin();

        /// <inheritdoc/>
        public override bool LeftTurnsBack => false;

        /// <inheritdoc/>
        public override void AddOptions(List<Named> ring)
        {
        }

        /// <summary>The settings, and the next page round, none where there is but one.</summary>
        /// <inheritdoc/>
        public override (Named? Left, Named? Right) Sides(List<Named> ring, int at, Named next) => (Named.Options, ring.Count > 1 ? next : null);

        /// <summary>For the settings' word to fit its own plate and the bar to stay even about its middle, each plate is widened toward EXIT.</summary>
        /// <inheritdoc/>
        public override int Widened
        {
            get
            {
                (LetterFont letters, string words) = screen.SettingsLettering();
                return Math.Max(0, 2 * (int)screen.OptionsButtonWords.X + letters.WidthOf(words) - screen.OptionsButton.GetWidth());
            }
        }

        /// <summary>L pressed, or its side of the bar clicked or tapped. Only as it goes down: held on from play or from the settings just closed, it drops none.</summary>
        /// <inheritdoc/>
        public override bool AsksForSettings(GameInput input) => input.WasPressed(Actions.MenuPageLeft) || PressedOn(input, screen._sides?.Left);

        /// <inheritdoc/>
        public override bool ShowsOptionsPlate(Node2D parent, Vector2 at)
        {
            screen.ShowSettingsPlate(parent, at);
            return true;
        }
    }

    /// <summary>The settings' word and the letters it is written in: its own, or CONFIG in CONFIG's where a language's word has a letter they lack.</summary>
    private (LetterFont Letters, string Words) SettingsLettering()
    {
        _settingsLetters ??= LetterFont.Read(Session.Content, "pause/settings_letters.json");
        string words = Session.Text.Get("title_menu_options");
        return words.All(_settingsLetters.Has) ? (_settingsLetters, words)
            : (_optionsButtonLetters ??= LetterFont.Read(Session.Content, "pause/config_letters.json"), Session.Text.Get("pause_config"));
    }

    /// <summary>How much wider the plates at both sides of the bar are than their pictures, each toward EXIT; none where the bar is the cartridge's.</summary>
    private int Widened => BarNow.Widened;

    /// <summary>The bar's light edge, as the plates' own top rows have it; read as it is first shown, once <see cref="OptionsButton"/> is there.</summary>
    private Color BarEdge => s_barEdge ??= OptionsButton.GetImage().GetPixel(0, 0);

    private static Color? s_barEdge;

    /// <summary>Shows <paramref name="plate"/>, a side's, at <paramref name="at"/> in <paramref name="parent"/>, <see cref="Widened"/>, with the bar's edge at its ends.</summary>
    private void PlacePlate(Node2D parent, Texture2D plate, Vector2 at)
    {
        if (Widened == 0)
        {
            PauseDrawing.Place(parent, plate, at);
            return;
        }

        EdgesData margins = ScreenData().OptionsButtonMargins;
        parent.AddChild(new ColorRect
        {
            Name = "Edge", Color = BarEdge, Position = at - new Vector2(1, 0), Size = plate.GetSize() + new Vector2(Widened + 2, 0),
            MouseFilter = Control.MouseFilterEnum.Ignore,
        });
        parent.AddChild(new NinePatchRect
        {
            Name = "Plate", Texture = plate, Position = at, Size = plate.GetSize() + new Vector2(Widened, 0),
            PatchMarginLeft = margins.Left, PatchMarginTop = margins.Top, PatchMarginRight = margins.Right, PatchMarginBottom = margins.Bottom,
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

    /// <summary>Whether <paramref name="input"/> asks for the settings by the bar.</summary>
    private bool AsksForSettings(GameInput input) => BarNow.AsksForSettings(input);

    /// <summary>Drops the settings over the page showing, which stays as it is, once this update is done; L stays pressed till they lift.</summary>
    private void DropSettings()
    {
        Sound(_ => Sounds.SheetDrop);
        ShowPressed(_sides?.Left);
        _lit = Named.Options;
        Turn().Load();
    }
}
