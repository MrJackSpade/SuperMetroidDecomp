using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Assists;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// The Godot game's own options menu: a page for each kind of setting (graphics, controls, gameplay, audio, and the
/// tester's debug settings), listed on its first page, each a row for each setting with what it is now set to. It is
/// come to from the home screen, where what is set is the home layer of the settings that every new game starts from,
/// and over the paused game, where what is set is that game's own layer, which overrides the home layer for it alone
/// and is kept with its save (<see cref="LayeredSettings"/>). Up and down move between the rows; left, right and
/// confirm change a setting, confirm opens a page; cancel goes back a page, and from the first leaves, as confirm does
/// on its last row. Over the paused game, pause and item select leave at once. It is drawn on the options' background
/// with the options' cursor and sounds, in the game's font. Nothing of it is the cartridge's.
/// </summary>
public partial class OptionsMenuMode : GameMode
{
    /// <summary>
    /// One row: its name, what it now shows, what a step one way or the other does to it, whether it is held as it is
    /// for now, and the page it opens, if it is a row of the first page.
    /// </summary>
    private sealed record Row(string Name, Func<string> Shows, Action<int>? Changes = null, Func<bool>? Locked = null, int? Opens = null);

    /// <summary>One page: its heading and its rows.</summary>
    private sealed record Page(string Heading, Row[] Rows);

    private const int HeadingX = 56, HeadingY = 16;

    /// <summary>Where the line naming the room stands on the debug page: below the heading, centred on the standard screen.</summary>
    private const int RoomY = 26, ScreenWidth = 256;
    private const int NameX = 56, ValueX = 184, FirstRowY = 40, RowStep = 16;

    /// <summary>Where the cursor lies beside a row: as far left of the row's name, and as far below its top, as the options' page of buttons has it.</summary>
    private const int CursorX = 40, CursorBelow = 8;

    /// <summary>How many minutes one step of the ending's time is, and the most it can be set to.</summary>
    private const int EndingStep = 60, EndingMost = 99 * 60;

    /// <summary>The data file of the options, whose background, cursor, fades and sounds this menu uses.</summary>
    private const string OptionsFile = "menus/options.json";

    private readonly GameMode? _over;
    private readonly string _room;
    private Dictionary<string, string> _writes = [];
    private readonly List<ChoiceList> _values = [];
    private readonly List<Node> _lines = [];
    private Page[] _pages = [];
    private DataNode? _data;
    private CinematicSprite? _cursor;
    private ScreenLayer? _layer;
    private ScreenFade? _fade;
    private Func<GameMode?>? _afterFade;

    /// <summary>The page shown: none for the first page, which lists the others.</summary>
    private int? _page;
    private int _row;
    private bool _grantedAtEntry;

    private OptionsMenuMode(GameMode? over, string room)
    {
        _over = over;
        _room = room;
    }

    /// <summary>The menu come to from the home screen, setting the home layer, and going back to the home screen.</summary>
    public static OptionsMenuMode AtHome() => new(over: null, room: "");

    /// <summary>
    /// The menu laid over <paramref name="over"/>, a mode of the game being played, which it hands back to, setting that
    /// game's layer. The debug page names under its heading the room being played, by the scene it is made from
    /// (<paramref name="roomScene"/>), so that a tester can report where; a room made from no scene is not named.
    /// </summary>
    public static OptionsMenuMode Over(GameMode over, string roomScene)
    {
        ArgumentNullException.ThrowIfNull(over);
        ArgumentNullException.ThrowIfNull(roomScene);
        return new OptionsMenuMode(over, System.IO.Path.GetFileNameWithoutExtension(roomScene).Replace('_', ' '));
    }

    /// <inheritdoc/>
    public override GameMode? Keeps => _over;

    private bool AtHomeScreen => _over is null;

    /// <inheritdoc/>
    protected override void Enter()
    {
        _data = Session.Content.ReadData(OptionsFile);
        _writes = AtHomeScreen ? Session.Options.Settings : Session.GameLayer;
        _grantedAtEntry = TesterAssists.Of(Session).Settings.GrantsAllEquipment;
        _pages = [.. MakePages().Where(page => page.Rows.Length > 0)];

        // Over the pause screen and its fade, and covering both; at home, a screen of its own.
        var layer = _layer = new ScreenLayer { Name = "Screen", Layer = AtHomeScreen ? 10 : 30 };
        AddChild(layer);
        layer.AddChild(new ScreenCover { Name = "Backdrop", Color = new Color(_data.Text("backdrop")) });
        layer.AddChild(new WidePicture
        {
            Name = "Background", Centered = false, Texture = Session.Content.LoadTexture(_data.Text("background")),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest, MirroredBeyond = MirroredSides.Left | MirroredSides.Right,
            MirroredWidth = _data.Int("background_stars_width"),
        });
        _cursor = CinematicSprite.Of(Session.Content, TimelineSet.ReadFrom(_data).Get("cursor"), PixelPosition.Origin);
        _cursor.Name = "Cursor";
        layer.AddChild(_cursor);
        ShowPage(null);
        if (!AtHomeScreen)
            return;

        // At home it fades in and out as the options do.
        _fade = new ScreenFade { Name = "Fade", Layer = 20, Levels = _data.Int("fade_levels") };
        AddChild(_fade);
        _fade.FadeIn(_fade.Levels);
    }

    /// <summary>The pages, each with its rows: graphics, controls, gameplay, audio and debug.</summary>
    private Page[] MakePages()
    {
        LayeredSettings settings = Session.Settings;
        AssistSettings assists = TesterAssists.Of(Session).Settings;
        return
        [
            new("GRAPHICS",
            [
                Flag("ENABLE LIGHTS", PlayerSettings.Lights),
                new("DARKNESS", () => LightsOff() ? "0" : $"{PlayerSettings.Darkness.In(settings)}",
                    by => PlayerSettings.Darkness.Set(_writes, PlayerSettings.Darkness.In(settings) + by * PlayerSettings.Darkness.Step), LightsOff),
                Flag("3D EFFECTS", PlayerSettings.Effects3D),
            ]),
            new("CONTROLS", []),
            new("GAMEPLAY",
            [
                Flag("TAS SYNC", PlayerSettings.TasSync),
                Flag("ACCURATE TIME", PlayerSettings.AccurateTime),
                Flag("FAST DOORS", PlayerSettings.FastDoors),
                Flag("FAST ELEVATORS", PlayerSettings.FastElevators),
                Flag("NO ITEM FANFARE", PlayerSettings.NoItemFanfare),
                Flag("RESPIN", PlayerSettings.Respin),
                Flag("SPEEDKEEP", PlayerSettings.Speedkeep),
                Flag("INFINITE SPACE JUMP", PlayerSettings.InfiniteSpaceJump),
                new("ENDING TIME", () => PlayerSettings.EndingTime.In(settings) is { } minutes ? $"{minutes / 60}.{minutes % 60:00}" : "OFF", StepEndingTime),
            ]),
            new("AUDIO",
            [
                Level("MUSIC", PlayerSettings.MusicVolume),
                Level("SOUND EFFECTS", PlayerSettings.SoundVolume),
            ]),
            new("DEBUG",
            [
                Toggle("INVINCIBILITY", () => assists.Invincible, on => assists.Invincible = on),
                Toggle("INFINITE AMMO", () => assists.AmmoNeverRunsOut, on => assists.AmmoNeverRunsOut = on),
                Toggle("ALL EQUIPMENT", () => assists.GrantsAllEquipment, on => assists.GrantsAllEquipment = on),
                Toggle("UNLOCK TOURIAN", () => assists.TourianOpen, on => assists.TourianOpen = on),
                Toggle("RESET BOSSES", () => assists.ResetsBossesOnLoad, on => assists.ResetsBossesOnLoad = on),
                Toggle("HOLD COUNTDOWN", () => assists.CountdownHolds, on => assists.CountdownHolds = on),
                new("REVEAL MAP",
                    () => assists.MapReveal switch { MapReveal.AsPlayed => "OFF", MapReveal.Charted => "PUBLIC", _ => "SECRET" },
                    by => assists.MapReveal = (MapReveal)(((int)assists.MapReveal + by + 3) % 3)),
            ]),
        ];
    }

    /// <summary>Whether the lights are off, which holds the darkness at none.</summary>
    private bool LightsOff() => !PlayerSettings.Lights.In(Session.Settings);

    /// <summary>A row for one of the settings that is on or off: any step changes it to the other, in the layer this menu sets.</summary>
    private Row Flag(string name, FlagSetting setting) => Toggle(name, () => setting.In(Session.Settings), on => setting.Set(_writes, on));

    /// <summary>A row for one of the settings that is a level: each step moves it a step up or down, in the layer this menu sets.</summary>
    private Row Level(string name, LevelSetting setting) =>
        new(name, () => $"{setting.In(Session.Settings)}", by => setting.Set(_writes, setting.In(Session.Settings) + by * setting.Step));

    /// <summary>A row that is on or off: any step changes it to the other.</summary>
    private static Row Toggle(string name, Func<bool> isOn, Action<bool> set) =>
        new(name, () => isOn() ? "ON" : "OFF", _ => set(!isOn()));

    /// <summary>The ending's time one step on or back: off, then from nothing up by the hour, and round again.</summary>
    private void StepEndingTime(int by)
    {
        int steps = EndingMost / EndingStep + 2;
        int at = PlayerSettings.EndingTime.In(Session.Settings) is { } minutes ? minutes / EndingStep + 1 : 0;
        at = (at + by + steps) % steps;
        PlayerSettings.EndingTime.Set(_writes, at == 0 ? null : (at - 1) * EndingStep);
    }

    /// <summary>The rows of the page shown: on the first page, a row for each page that has any.</summary>
    private Row[] Rows => _page is { } page
        ? _pages[page].Rows
        : [.. _pages.Select((each, index) => new Row(each.Heading, () => "", Opens: index))];

    /// <summary>The row to leave the page by, below its settings.</summary>
    private int LeaveRow => Rows.Length;

    /// <summary>Lays out <paramref name="page"/>, or the first page: a line for each of its rows and their settings, the cursor on <paramref name="row"/>.</summary>
    private void ShowPage(int? page, int row = 0)
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        _page = page;
        foreach (Node line in _lines)
            line.QueueFree();
        _lines.Clear();
        _values.Clear();
        AddLine(layer, "Heading", page is { } shown ? _pages[shown].Heading : "OPTIONS", HeadingX, HeadingY);
        if (page is { } open && _pages[open].Heading == "DEBUG" && _room.Length > 0)
        {
            int roomWidth = _room.Length * Font().Cell.X;
            AddLine(layer, "Room", _room, Math.Max(0, (ScreenWidth - roomWidth) / 2), RoomY);
        }

        Row[] rows = Rows;
        for (int index = 0; index <= rows.Length; index++)
        {
            int y = FirstRowY + index * RowStep;
            string name = index < rows.Length ? rows[index].Name : page is null ? "EXIT" : "BACK";
            AddLine(layer, $"Name{index + 1}", name, NameX, y);
            if (index < rows.Length)
                _values.Add(AddLine(layer, $"Value{index + 1}", "", ValueX, y));
        }

        _row = row;
        ShowValues();
        PlaceCursor();
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        // What is held is noted for Samus, who plays none of these updates, as on the pause screen.
        if (!AtHomeScreen)
            Session.Player.NoteHeld(input);
        (_cursor ?? throw NotShown()).Step();
        if (_fade is { } fade && !fade.IsDone)
        {
            fade.Step();
            if (!fade.IsDone || _afterFade is not { } then)
                return this;
            _afterFade = null;
            return then() ?? this;
        }

        if (!AtHomeScreen && (input.WasPressed(GameAction.Pause) || input.WasPressed(Actions.ItemSelect)))
            return Leave();

        // Laid over a screen it is a page of, that screen's own buttons turn from it to its other pages.
        if (_over is IPageRing ring && ring.TurnsFromOptions(input) is { } turned)
        {
            Keep();
            return turned;
        }
        if (input.WasPressed(GameAction.Cancel))
        {
            Sound("select_sound");
            if (_page is { } open)
            {
                ShowPage(null, open);
                return this;
            }

            return Leave();
        }

        // Up wins when both are pressed, as in the options.
        int rows = Rows.Length + 1;
        int move = input.WasPressed(GameAction.Up) ? rows - 1 : input.WasPressed(GameAction.Down) ? 1 : 0;
        if (move != 0)
        {
            _row = (_row + move) % rows;
            Sound("move_sound");
            PlaceCursor();
            return this;
        }

        // At home, pause confirms, as on the cartridge's menus.
        bool confirm = input.WasPressed(GameAction.Confirm) || (AtHomeScreen && input.WasPressed(GameAction.Pause));
        int by = confirm || input.WasPressed(GameAction.Right) ? 1 : input.WasPressed(GameAction.Left) ? -1 : 0;
        if (by == 0)
            return this;
        if (_row == LeaveRow)
        {
            if (!confirm)
                return this;
            Sound("select_sound");
            if (_page is { } open)
            {
                ShowPage(null, open);
                return this;
            }

            return Leave();
        }

        Row row = Rows[_row];
        if (row.Opens is { } page)
        {
            if (!confirm)
                return this;
            Sound("select_sound");
            ShowPage(page);
            return this;
        }

        if (row.Locked?.Invoke() == true || row.Changes is not { } changes)
            return this;
        changes(by);

        // A look changed shows changed at once, over the paused game too.
        ShownSettings.ShowLooks(Session);
        Sound("select_sound");
        ShowValues();
        return this;
    }

    /// <summary>
    /// Keeps what was set and leaves: over play, gives the full inventory if it was switched on here and hands back to
    /// what the menu was laid over; at home, fades out to the home screen.
    /// </summary>
    private GameMode Leave()
    {
        Keep();
        if (AtHomeScreen)
        {
            Session.Options.Save();
            (_fade ?? throw NotShown()).FadeOut((_fade ?? throw NotShown()).Levels);
            _afterFade = static () => new FileSelectMode { StartsOnOptions = true };
            return this;
        }

        return _over ?? throw NotShown();
    }

    /// <summary>Keeps what was set: the tester's settings saved, and over play, the full inventory given if it was switched on here.</summary>
    private void Keep()
    {
        TesterAssists assists = TesterAssists.Of(Session);
        assists.Save();
        if (!AtHomeScreen && assists.Settings.GrantsAllEquipment && !_grantedAtEntry)
            TesterAssists.GrantEquipment(Session);
    }

    /// <summary>Shows each row's setting as it now stands.</summary>
    private void ShowValues()
    {
        Row[] rows = Rows;
        for (int row = 0; row < rows.Length; row++)
            _values[row].Present([InFont(rows[row].Shows())]);
    }

    /// <summary>Puts the cursor beside the row it points at.</summary>
    private void PlaceCursor()
    {
        CinematicSprite cursor = _cursor ?? throw NotShown();
        cursor.Place = PixelPosition.FromWhole(CursorX, FirstRowY + _row * RowStep + CursorBelow);
        cursor.ShowPlace();
    }

    /// <summary>Adds one line in the game's font, with its corner at a place on the screen.</summary>
    private ChoiceList AddLine(ScreenLayer layer, string name, string words, int x, int y)
    {
        var line = new ChoiceList { Name = name, Font = Font(), Mark = "", Position = new Vector2(x, y) };
        if (words.Length > 0)
            line.Present([InFont(words)]);
        layer.AddChild(line);
        _lines.Add(line);
        return line;
    }

    private PixelFont Font() => Session.Font ?? throw new InvalidOperationException("The game has no font to show its options menu in.");

    /// <summary>Words as the game's font can show them: in capitals, with a space for each character the font has not.</summary>
    private string InFont(string words)
    {
        PixelFont font = Font();
        return string.Concat(words.ToUpperInvariant().Select(character => font.Has(character) ? character : ' '));
    }

    private void Sound(string name) => Session.Sounds.Request((_data ?? throw NotShown()).Text(name), channel: "menu");

    private static InvalidOperationException NotShown() => new("The options menu has not been shown.");
}
