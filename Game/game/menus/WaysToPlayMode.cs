using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Cinematics;
using Game.Data;
using Godot;

namespace Game.Menus;

/// <summary>
/// The page a new game goes on to while a mod gives a way to play (#4979): the game itself, and each way the mods laid
/// give (<see cref="ScriptedMode"/>), with what each is under its name. A row pressed begins it; going back goes to the
/// page of the new game, as it was left.
/// </summary>
/// <param name="newGameFacts">The facts the game begun records as it begins: its difficulty (<see cref="NewGameMode"/>).</param>
/// <param name="back">The page of the new game as it was left, which going back goes to.</param>
public partial class WaysToPlayMode(IReadOnlyList<string> newGameFacts, Func<GameMode> back) : GameMode, Settings.IShownUnfiltered
{
    /// <summary>The ways the mods give, each its data file and what that says, in the order of their rows; none until the page is shown.</summary>
    private (string Path, ScriptedScreenData Data)[] _ways = [];

    /// <summary>The sounds of the options' menus, which the page shares; null until it is shown.</summary>
    private OptionsMenuData? _data;

    /// <summary>A take a tap asked for, waiting out its flash.</summary>
    private readonly TapTake _tapTake = new();

    private ModernScreen? _modern;
    private Func<GameMode>? _afterwards;

    /// <summary>The row the cursor is on, the game itself being 0.</summary>
    private int _row;

    /// <summary>Whether <paramref name="content"/> holds a way to play: whether a mod laid over the assets gives one.</summary>
    /// <param name="content">The game's content, the mods that are on laid over it.</param>
    public static bool AreIn(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return content.FilesWithin(ScriptedMode.Folder).Count > 0;
    }

    /// <inheritdoc/>
    protected override void Enter()
    {
        _ways = [.. Session.Content.FilesWithin(ScriptedMode.Folder).Select(file => $"{ScriptedMode.Folder}/{file}").Select(way => (way, ScriptedScreen.Read(Session.Content, way)))];
        _data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        _modern = new ModernScreen(this, Session, depth: 10);
        ShowModern();
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        ModernScreen modern = _modern ?? throw NotShown();
        modern.Step();
        if (_afterwards is { } then)
            return modern.Gone ? then() : this;
        CornerButtons corner = modern.Corner;
        corner.Show([new CornerButtons.Button(Controls.B, "menu_back"), _row == 0 ? new CornerButtons.Button(Controls.A, "new_game_start") : MenuTop.Next]);
        modern.Page.Hover(input.Touches.Count == 0 ? input.Pointer : null);
        if (input.AsksBack || corner.Pressed(input, Controls.B) || (input.Pointer.Pressed && modern.Page.TabAt(input.Pointer) is not null))
        {
            Sound(Sounds.MenuBack);
            return Leave(back, sceneToo: false);
        }

        (int? pointed, bool taken) = input.Pointer.Asks(corner.On(input.Pointer) ? null : modern.Page.RowAt(input.Pointer));
        if (pointed is { } row && row != _row)
            MoveTo(row);
        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => modern.Page.Flash(_row));
        int rows = _ways.Length + 1, move = input.WasAsked(GameAction.MenuUp) ? rows - 1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (move != 0 && !taken)
        {
            MoveTo((_row + move) % rows);
            return this;
        }

        if (!taken && !input.WasPressed(GameAction.Confirm) && !input.WasPressed(GameAction.Pause) && !corner.Pressed(input, Controls.A))
            return this;
        Sound(_data!.SelectSound);
        int chosen = _row;
        return Leave(() => chosen == 0 ? GameLoad.OfNewGameBegun(Session, newGameFacts)
            : new ScriptedMode(_ways[chosen - 1].Path, newGameFacts, () => new WaysToPlayMode(newGameFacts, back)), sceneToo: chosen == 0);
    }

    private WaysToPlayMode Leave(Func<GameMode> then, bool sceneToo)
    {
        _afterwards = then;
        _modern!.Leave(sceneToo);
        return this;
    }

    private void MoveTo(int row)
    {
        _row = row;
        Sound(_data!.MoveSound);
        ShowModern();
    }

    private void ShowModern()
    {
        string Words(string words) => string.Join(' ', words.Split('\n')) is var line && line == line.ToUpperInvariant() ? ModernWords.Cased(line) : line;
        _modern!.Page.Show(new ModernSheet(Session.Text.Get("menus_ways"),
            [
                new ModernRow(Session.Text.Get("menus_ways_game")) { Under = Words(Session.Text.Get("modes_game_description")) },
                .. _ways.Select(way => new ModernRow(way.Data.Name) { Under = Words(way.Data.Description ?? "") }),
            ], _row)
        {
            Large = true, From = Session.Text.Get("menus_new_game"),
        });
    }

    private void Sound(string sound) => Session.Sounds.Request(sound, channel: "menu");

    /// <summary>The error of using the page before it has been entered.</summary>
    private static InvalidOperationException NotShown() => new("The page of ways to play has not been shown.");
}
