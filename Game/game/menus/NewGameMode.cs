using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Game.Loading;

namespace Game.Menus;

/// <summary>
/// The page a new game opens on, before its opening (#3038): NORMAL and HARD, each a row that begins the game on it, the
/// difficulty kept with its file for the whole of it (<see cref="HardModeRules"/>), with what each does under its name. The
/// game begins by the choice of ways to play where a mod gives one (<see cref="WaysToPlayMode"/>), the Randomizer mod's
/// among them (#5242), or else in the world as its scenes give it, with its opening. With mods on the page names some of
/// them, and X lists them all. Going back goes to the choice of saved game. Under TAS SYNC no new game opens on it, as none
/// does on the cartridge (<see cref="SuperMetroid.CreateModeForNewGame"/>).
/// </summary>
public partial class NewGameMode : GameMode, Settings.IShownUnfiltered
{
    /// <summary>The rows: NORMAL, and HARD under it.</summary>
    private const int Rows = 2;

    private readonly RowsAsk _rowsAsk = new();
    private OptionsMenuData? _data;
    private ModernScreen? _modern;
    private ScreenFade? _fade;

    /// <summary>What follows once the page has gone, or the screen faded out; null while the page is the player's.</summary>
    private Func<GameMode>? _afterwards;

    /// <summary>The row the cursor is on.</summary>
    private int _row;

    /// <summary>Whether mods are on, which the page then names some of and leads to the list of.</summary>
    private bool _seesMods;

    /// <summary>The page as a new game opens it: on NORMAL.</summary>
    public NewGameMode()
    {
    }

    /// <summary>The page come back to, on the row it was left on.</summary>
    private NewGameMode(int row) => _row = row;

    /// <inheritdoc/>
    protected override void Enter()
    {
        _data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        _modern = new ModernScreen(this, Session, depth: 10);
        _fade = new ScreenFade { Name = "Fade", Layer = 20, Levels = _data.FadeLevels };
        AddChild(_fade);
        _seesMods = Session.Mods.All.Any(Session.Mods.IsPlayedWith);
        ShowPage();
    }

    /// <summary>The mods the game would begin with, as a line at the page's foot; null with none on.</summary>
    private string? ModsOn()
    {
        // How many of them are named, as the data has it.
        int modsNamed = Session.Content.Data<ModernMenuData>(ModernPage.DataFile).NewGame.ModsNamed;
        string[] names = [.. Session.Mods.All.Where(Session.Mods.IsPlayedWith).Select(mod => mod.Manifest.Name)];
        if (names.Length == 0)
            return null;
        // One more is named rather than counted.
        bool all = names.Length <= modsNamed + 1;
        string named = string.Join(", ", all ? names : names.Take(modsNamed));
        return Session.Text.Get("menus_mods_on", ("mods", all ? named : Session.Text.Get("menus_mods_more", ("mods", named), ("count", $"{names.Length - modsNamed}"))));
    }

    /// <summary>Shows the page as it now stands.</summary>
    private void ShowPage()
    {
        // Each difficulty is a row of its own, which begins the game: one press, with what each does there to be read.
        string Words(string name) => string.Join('\n', Session.Text.Get(name).Split('\n').Select(line => ModernWords.Cased(Session.Text, line)));
        Modern.Page.Show(new ModernSheet(Session.Text.Get("menus_new_game"),
            [new ModernRow(Words("difficulty_normal")) { Under = Words("difficulty_normal_description") }, new ModernRow(Words("difficulty_hard")) { Under = Words("difficulty_hard_description") }], _row)
        {
            Large = true, Told = ModsOn(), Notice = Session.Text.Get(HasWays ? "menus_difficulty_stays_next" : "menus_difficulty_stays"), From = MainMenu.Named(Session, MainMenuItem.SavedGames),
        });
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        ModernScreen modern = Modern;
        CornerButtons corner = modern.Corner;
        corner.Show(
        [
            new CornerButtons.Button(Data.Controls.B, "menu_back"),
            HasWays ? MenuTop.Next : new CornerButtons.Button(Data.Controls.A, "new_game_start"),
            .. _seesMods ? [new CornerButtons.Button(Data.Controls.X, "menus_mods_view")] : Array.Empty<CornerButtons.Button>(),
        ]);
        modern.Step();
        if (_afterwards is { } then)
        {
            if (modern.Leaving)
                return modern.Gone ? then() : this;
            _fade!.Step();
            return _fade.IsDone ? then() : this;
        }

        modern.Page.Hover(input.Touches.Count == 0 ? input.Pointer : null);
        if (input.AsksBack || corner.Pressed(input, Data.Controls.B) || (input.Pointer.Pressed && modern.Page.TabAt(input.Pointer) is not null))
        {
            Sound(Data.Sounds.MenuBack);
            return TurnTo(static () => new SavedGamesMode());
        }

        // A row the pointer only marks is all that update does.
        int was = _row;
        RowsAsk.Asked asked = _rowsAsk.Step(modern, input, () => _row, Rows, MoveTo, aside: taken => _row != was && !taken);
        if (asked is RowsAsk.Asked.Moved or RowsAsk.Asked.Aside)
            return this;

        int left = _row;
        // All the mods on are seen in their own list, which comes back here with the row as it was.
        if (asked != RowsAsk.Asked.TakenByPointer && corner.Pressed(input, Data.Controls.X))
        {
            Sound(_data!.SelectSound);
            return TurnTo(() => ModsMode.For(Session, back: () => new NewGameMode(left)));
        }

        if (asked == RowsAsk.Asked.Nothing)
            return this;
        Sound(_data!.SelectSound);
        IReadOnlyList<string> facts = _row == 1 ? [HardModeRules.Fact] : [];
        if (HasWays)
            return TurnTo(() => new WaysToPlayMode(facts, () => new NewGameMode(left)));

        // Straight into the game: with its opening, unless its data has it begin in the gunship.
        _fade!.FadeOut(_fade.Levels);
        _afterwards = () => GameLoad.OfNewGameBegun(Session, facts);
        return this;
    }

    /// <summary>Whether a mod gives a way to play, which is chosen before the game begins.</summary>
    private bool HasWays => WaysToPlayMode.AreIn(Session.Content);

    private ModernScreen Modern => _modern ?? throw new InvalidOperationException("The page of a new game has not been shown.");

    /// <summary>Goes on to another menu, the page alone going, over the same scene.</summary>
    private NewGameMode TurnTo(Func<GameMode> then)
    {
        Modern.Leave();
        _afterwards = then;
        return this;
    }

    /// <summary>Moves the cursor onto <paramref name="row"/>, with the sound of it moving.</summary>
    private void MoveTo(int row)
    {
        _row = row;
        Sound(_data!.MoveSound);
        ShowPage();
    }

    private void Sound(string sound) => Session.Sounds.Request(sound, channel: "menu");
}
