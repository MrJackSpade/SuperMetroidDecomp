using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;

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

    private readonly TapTake _tapTake = new();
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

    /// <summary>How many of the mods the game would begin with are named.</summary>
    private const int ModsNamed = 2;

    /// <summary>The mods the game would begin with, as a line at the page's foot; null with none on.</summary>
    private string? ModsOn()
    {
        string[] names = [.. Session.Mods.All.Where(Session.Mods.IsPlayedWith).Select(mod => mod.Manifest.Name)];
        if (names.Length == 0)
            return null;
        // One more is named rather than counted.
        bool all = names.Length <= ModsNamed + 1;
        string named = string.Join(", ", all ? names : names.Take(ModsNamed));
        return Session.Text.Get("menus_mods_on", ("mods", all ? named : Session.Text.Get("menus_mods_more", ("mods", named), ("count", $"{names.Length - ModsNamed}"))));
    }

    /// <summary>Shows the page as it now stands.</summary>
    private void ShowPage()
    {
        // Each difficulty is a row of its own, which begins the game: one press, with what each does there to be read.
        string Words(string name) => string.Join('\n', Session.Text.Get(name).Split('\n').Select(ModernWords.Cased));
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

        // The pointer marks the row it is on as it moves onto it, and a press there chooses it too.
        (int? pointed, bool taken) = input.Pointer.Asks(corner.On(input.Pointer) ? null : modern.Page.RowAt(input.Pointer));
        if (pointed is { } row && row != _row)
        {
            MoveTo(row);
            if (!taken)
                return this;
        }

        // A tap flashes what it takes, and takes it once the flash has played (#4838).
        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => modern.Page.Flash(_row));

        // Up wins when both are pressed, as in the options.
        int move = input.WasAsked(GameAction.MenuUp) ? Rows - 1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (move != 0 && !taken)
        {
            MoveTo((_row + move) % Rows);
            return this;
        }

        int left = _row;
        // All the mods on are seen in their own list, which comes back here with the row as it was.
        if (!taken && corner.Pressed(input, Data.Controls.X))
        {
            Sound(_data!.SelectSound);
            return TurnTo(() => new ModsMode(back: () => new NewGameMode(left)));
        }

        if (!taken && !input.WasPressed(GameAction.Pause) && !input.WasPressed(GameAction.Confirm) && !corner.Pressed(input, Data.Controls.A))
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
