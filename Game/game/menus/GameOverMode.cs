using Engine.Configuration;
using Game.Settings;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Shared;
using Engine.Ui;
using Game.Data;
using Godot;

namespace Game.Menus;

/// <summary>
/// The cartridge's game over screen, and what the menus' own has of it (<see cref="ModernGameOverMode"/>), which is shown in its
/// place where play is not held to the cartridge's (<see cref="Of"/>). It stays black while the room's sounds stop, it is set up (the larva starting, the music
/// stopping and the title's set of music loading) and the music's queue empties, and then it comes up out of black with
/// its own music: its page, with the larva crying over its egg, and a cursor beside yes or no. Item select, up and down move the cursor; confirming fades the
/// screen out, the larva holding its look, and yes goes back to the saved game by the map of where it was saved,
/// no to the title. A yes for the game saved on arriving at Ceres starts it at once, with no fade; one for the game
/// saved as Ceres was left fades out and takes it up with Ceres blowing up. Its fades go a level of brightness an update.
/// With a mod's style of the HUD whose look draws pages (<see cref="HudStage.ForPage"/>) the page is that look's to draw: where it
/// would fade in, its lines come on, all by the end of the cartridge's fade; where an answer would fade it out, they go within the
/// fade's updates; and it takes an answer when the cartridge does. With REDUCED MOTION on it fades in and out as the cartridge's
/// page does, all its lines shown.
/// </summary>
/// <remarks>
/// Its data names its "music", its "backdrop" colour, its "page" picture, the sound of the cursor moving
/// ("move_sound"), the updates it stays black before it is set up ("entry_black_updates"), the levels of brightness its fades go through
/// ("fade_levels"), the updates the larva holds its
/// look once an answer is given ("answer_hold_updates"), its timelines "baby" (which gives the cues "sound:" and a
/// sound's name), "egg" and "cursor", and the "places" of the "baby" (the egg lies there too) and of the cursor
/// beside each answer ("cursor_yes", "cursor_no").
/// </remarks>
public partial class GameOverMode : GameMode, Engine.Core.ITakes<HudStyles>
{
    /// <summary>The session's styles of the HUD, handed as this is made.</summary>
    private HudStyles _hudStyles = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<HudStyles>.Take(HudStyles service) => _hudStyles = service;

    /// <summary>
    /// The screen a game over in <paramref name="session"/> shows: the menus' own, or this one where play is held to the
    /// cartridge's, or where the look of a mod's style of the HUD draws its page.
    /// </summary>
    public static GameOverMode Of(GameSession session, HudStyles styles) =>
        MainMenu.Drawn(session) && !styles.Draws(session, HudPages.GameOver) ? new ModernGameOverMode() : new GameOverMode();

    /// <summary>The data file of what it shows.</summary>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "menus/game_over.json";

    /// <summary>What a cue of the larva's timeline begins with; the name of the sound it asks for follows.</summary>
    private const string SoundCue = "sound:";

    /// <summary>What <see cref="DataFile"/> says of the screen; null until it is shown.</summary>
    private GameOverData? _data;

    /// <summary>The larva, crying over its egg; null until the screen is shown.</summary>
    private CinematicSprite? _baby;

    /// <summary>The larva's egg, drawn at the same place as it; null until the screen is shown.</summary>
    private CinematicSprite? _egg;

    /// <summary>What stands beside the answer chosen; null until the screen is shown.</summary>
    private CinematicSprite? _cursor;

    /// <summary>An answer a tap gave, waiting out its flash (#4838).</summary>
    private readonly TapTake _tapTake = new();

    /// <summary>What the screen comes up out of black and goes back into it by, unseen as it comes up where a look brings the page's lines on; null until it is shown.</summary>
    private ScreenFade? _fade;

    /// <summary>Whether the cursor is on yes.</summary>
    private bool _yes = true;

    /// <summary>The answer given, true to go on with the saved game; null until one is.</summary>
    private bool? _continues;

    /// <summary>The map of where the game was saved, which a yes leads to; null for a game the map marks no place of, which is loaded.</summary>
    private GameMode? _map;

    /// <summary>How many levels of brightness its fades go through, an update to each.</summary>
    private int _levels;

    /// <summary>How many updates the larva still holds its look for, once an answer is given.</summary>
    private int _holdLeft;

    /// <summary>How many of the black updates it begins with have passed.</summary>
    private int _blackUpdates;

    /// <summary>Whether it has been set up: the music stopped, the title's set asked for and the larva started.</summary>
    private bool _setUp;

    /// <summary>Whether the update after the set-up, on which nothing happens, has passed.</summary>
    private bool _setUpWaitedOut;

    /// <summary>Whether its own music has been asked for, after which it comes up and takes answers.</summary>
    private bool _musicAsked;

    /// <summary>What the sounds are given as the update now taken closes: nothing on one that finishes a wait for a frame of the display.</summary>
    private ClosingSoundWork _closing = ClosingSoundWork.Usual;

    /// <summary>REDUCED MOTION: what shakes, flickers or slides for show alone holds steady or fades in its place.</summary>
    [Configuration("Graphics:ReducedMotion")]
    private partial bool ReducedMotion { get; }

    /// <inheritdoc/>
    protected override void Enter()
    {
        _data = Session.Content.Data<GameOverData>(DataFile);
        GameOverData read = _data;
        TimelineSet timelines = ContentLibrary.Made(DataFile, () => TimelineSet.From(DataFile, read.Timelines));
        var layer = new ScreenLayer { Name = "Screen" };
        AddChild(layer);
        var backdrop = new ScreenCover { Name = "Backdrop", Color = new Color(_data.Backdrop) };
        layer.AddChild(backdrop);
        Node shown = layer;
        _stage = _hudStyles.StageOf(Session, HudPages.GameOver);
        if (_stage is not null)
        {
            layer.AddChild(_stage);
            // Nothing of the page shows until its lines begin to come on, where it would begin to fade in.
            _stage.Visible = false;
            shown = _stage.Drawn!;
        }

        _page = new Sprite2D { Name = "Page", Centered = false, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        Engine.Ui.PlacedWords.Show(_page, _data.Page, Session.Content, Session.Text);
        shown.AddChild(_page);
        _baby = CinematicSprite.Of(Session.Content, timelines.Get("baby"), Place("baby"));
        _egg = CinematicSprite.Of(Session.Content, timelines.Get("egg"), Place("baby"));
        _cursor = CinematicSprite.Of(Session.Content, timelines.Get("cursor"), Place("cursor_yes"));
        shown.AddChild(_baby);
        shown.AddChild(_egg);
        shown.AddChild(_cursor);
        OnLaid(layer);
        // Drawn by a mod's look the page comes on line by line in place of fading in: the fade still counts its updates,
        // unseen, until an answer fades the screen out.
        _powersOn = _stage is not null && !ReducedMotion;
        _fade = new ScreenFade { Name = "Fade", Layer = 20, Visible = !_powersOn };
        AddChild(_fade);
        // Its fades go a level of brightness an update, by the engine's own stepped fade.
        _levels = _data.FadeLevels;
        _fade.Levels = _levels;
        _fade.FadeIn(_levels);
    }

    /// <summary>Called once the page's pictures are laid on <paramref name="layer"/>: for a screen whose words are its own.</summary>
    protected virtual void OnLaid(ScreenLayer layer)
    {
    }

    /// <summary>Takes away the page's words and its cursor, for a screen that shows its own: the larva and its egg stay.</summary>
    protected void HideWords() => (_page ?? throw NotShown()).Visible = (_cursor ?? throw NotShown()).Visible = false;

    /// <summary>Whether the cursor is on yes.</summary>
    protected bool IsOnYes => _yes;

    /// <inheritdoc/>
    public override bool GivesMusicItsTurn => !WaitsOutDisplayFrame;

    /// <inheritdoc/>
    public override ClosingSoundWork SoundWorkAtClose => _closing;

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        // Every update of the old game over screen draws a random number first and gives the sounds their turns, but for
        // one that finishes a wait for a frame of the display.
        if (!WaitsOutDisplayFrame)
            Session.OpenUpdate();
        _closing = WaitsOutDisplayFrame ? ClosingSoundWork.None : ClosingSoundWork.Usual;
        ScreenFade fade = _fade ?? throw NotShown();
        if (_blackUpdates < Data().EntryBlackUpdates)
        {
            // Every sound stops on its first update.
            if (_blackUpdates++ == 0)
                Session.Sounds.StopAll();
            return this;
        }

        if (!_setUp)
        {
            // Its set-up stops the music, loads the title's set and starts the larva, this update counting as the first
            // of its first look.
            _setUp = true;
            Session.Sounds.RequestMusic("");
            Compatibility.CartridgeSounds.Of(Session).AskMusicSet(Game.Data.MusicSets.TitleSequence);
            StepBaby();
            return this;
        }

        if (!_setUpWaitedOut)
        {
            // The old game waits out the set-up's update before it looks at the music.
            _setUpWaitedOut = true;
            return this;
        }

        if (!_musicAsked)
        {
            // Nothing moves while the music's queue empties; once it has, the screen asks for its own and fades in.
            if (Session.Sounds.HasQueuedMusic)
                return this;
            _musicAsked = true;
            Session.Sounds.RequestMusic(Data().Music);
            return this;
        }

        StepSprites();
        if (_stage is not null)
            _stage.Visible = true;
        ShowPage();
        if (_continues is { } continues)
        {
            fade.Step();
            if (!fade.IsDone)
                return this;
            if (!continues)
                return new TitleMode();

            // A saved game shows where it was saved before it starts again, as from the options; the one saved as
            // Ceres was left is taken up with Ceres blowing up.
            return _map is { } map ? map : GameLoad.OfSlot(appears: false);
        }

        if (!fade.IsDone)
        {
            fade.Step();
            return this;
        }

        // The pointer marks the answer it moves onto, yes above no, and a press there gives it (#4627).
        (int? pointed, bool taken) = input.Pointer.Asks(AnswerAt(input.Pointer));

        // A tap flashes what it takes, and takes it once the flash has played (#4838).
        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => Flash(pointed ?? throw new InvalidOperationException("A tap took no answer.")));
        // An update the cursor moves in gives no answer but the pointer's press.
        bool moved = true;
        if (pointed is { } answer && answer == 0 != _yes)
            Choose(yes: answer == 0);
        else if (!taken && AnswerAsked(input) is { } asked && asked != _yes)
            Choose(yes: asked);
        else
            moved = false;
        if (taken || (!moved && input.WasPressed(GameAction.Confirm)))
        {
            if (_yes)
            {
                _map = SaveMapMode.Of(Session, _hudStyles);
                // The game saved on arriving at Ceres starts on this update, with no hold and no fade; the one saved as
                // Ceres was left fades out first, as one the map shows does.
                if (_map is null && !GameLoad.SavedLeavingCeres(Session))
                    return GameLoad.OfSlot(appears: false);
            }

            _continues = _yes;
            fade.FadeOut(_levels);
            _holdLeft = Data().AnswerHoldUpdates;
        }

        return this;
    }

    /// <summary>How far down the cursor stands beside each answer, yes above no.</summary>
    private int[] RowsDown => [Place("cursor_yes").Y.Whole, Place("cursor_no").Y.Whole];

    /// <summary>The answer the pointer is on, yes being 0 and no 1; null for neither.</summary>
    protected virtual int? AnswerAt(Pointer pointer) => CursorRows.At(pointer.Beside(_cursor ?? throw NotShown()), RowsDown, OptionsMenuLook.ScreenWidth);

    /// <summary>Flashes the answer a tap took, yes being 0 and no 1.</summary>
    protected virtual void Flash(int answer) => CursorRows.Flash((_cursor ?? throw NotShown()).GetParent(), RowsDown, answer, OptionsMenuLook.ScreenWidth);

    /// <summary>The answer the buttons ask the cursor to go to, true for yes; null where they ask nothing: item select, up and down go to the other.</summary>
    protected virtual bool? AnswerAsked(GameInput input) =>
        Actions.AsksInMenu(input, Actions.MenuOther) || input.WasAsked(GameAction.MenuUp) || input.WasAsked(GameAction.MenuDown) ? !_yes : null;

    /// <summary>
    /// Whether the update finishes a wait for a frame of the display: in the old game the last of the black updates
    /// (after the sounds are stopped) and the one after the set-up.
    /// </summary>
    private bool WaitsOutDisplayFrame => _blackUpdates == Data().EntryBlackUpdates - 1 || (_setUp && !_setUpWaitedOut);

    // Drawn by the look of a mod's style of the HUD: the stage the page is laid on, whether its lines come on and go one by
    // one, the page, its lines, and how many updates they have been coming on and going.
    /// <summary>The stage a mod's look draws the page on; null where the page is drawn as the cartridge's.</summary>
    private HudStage? _stage;

    /// <summary>Whether the page's lines come on and go one by one in place of fading in: with a look that draws it, and motion not reduced.</summary>
    private bool _powersOn;

    /// <summary>The page's picture, with its words; null until the screen is shown.</summary>
    private Sprite2D? _page;

    /// <summary>The page's lines, laid the first time a look is shown them; null until then.</summary>
    private List<HudLine>? _lines;

    /// <summary>How many updates the look has been shown the page for.</summary>
    private int _shownFor;

    /// <summary>How many updates the lines have been going for; below nothing until an answer is given, and where they do not go one by one.</summary>
    private int _endingFor = -1;

    /// <summary>
    /// Says how the page stands to the look that draws it, from the update it would begin to fade in: wholly shown by the end of
    /// the cartridge's fade, whose updates it takes, and gone, last line first, within the fade out.
    /// </summary>
    private void ShowPage()
    {
        if (_stage is null || !_stage.IsInsideTree())
            return;
        if (_powersOn && _continues is not null)
            _endingFor++;
        _stage.Show(new HudPage(HudPages.GameOver, _lines ??= LinesOfPage(), _shownFor++, _levels, _endingFor < 0 ? null : _endingFor));
    }

    /// <summary>The lines of the page as a look draws them, laid once.</summary>
    private List<HudLine> LinesOfPage()
    {
        Sprite2D page = _page ?? throw NotShown();
        var lines = new List<Rect2I>();
        foreach (Node word in page.GetNode(Engine.Ui.PlacedWords.WordsNode).GetChildren())
        {
            if (word is Control text)
                lines.Add(new Rect2I((Vector2I)text.Position, (Vector2I)text.GetCombinedMinimumSize()));
        }

        // The larva's egg, and the cursor's two places, join the lines they lie among.
        GameOverLinesData reach = Data().Lines;
        PixelPosition baby = Place("baby");
        Rect2I egg = new(baby.X.Whole - reach.EggHalfWidth, baby.Y.Whole - reach.EggAbove, reach.EggHalfWidth * 2, reach.EggHeight);
        Rect2I Cursor(string at) => new(Place(at).X.Whole - reach.Cursor, Place(at).Y.Whole - reach.Cursor, reach.Cursor * 2, reach.Cursor * 2);
        return [.. PageLines(lines, egg, [Cursor("cursor_yes"), Cursor("cursor_no")]).Select(line => new HudLine(line.Position.X, line.Position.Y, line.Size.X, line.Size.Y, 0))];
    }

    /// <summary>
    /// The lines a look draws the page in, top to bottom: each row of <paramref name="lines"/> (lines that share rows,
    /// as an answer and the words after it, are one), <paramref name="egg"/> one of its own, and each of
    /// <paramref name="cursors"/> joined to the row it lies beside.
    /// </summary>
    /// <param name="lines">Where each of the page's words lies on the standard screen, in any order.</param>
    /// <param name="egg">Where the larva and its egg lie.</param>
    /// <param name="cursors">Where the cursor lies beside each answer; one beside no row is left out.</param>
    public static List<Rect2I> PageLines(IEnumerable<Rect2I> lines, Rect2I egg, IEnumerable<Rect2I> cursors)
    {
        static bool Level(Rect2I a, Rect2I b) => a.Position.Y < b.End.Y && b.Position.Y < a.End.Y;
        var rows = new List<Rect2I>();
        foreach (Rect2I line in lines.OrderBy(line => line.Position.Y))
        {
            int row = rows.FindIndex(row => Level(row, line));
            if (row >= 0)
                rows[row] = rows[row].Merge(line);
            else
                rows.Add(line);
        }

        foreach (Rect2I cursor in cursors)
        {
            int row = rows.FindIndex(row => Level(row, cursor));
            if (row >= 0)
                rows[row] = rows[row].Merge(cursor);
        }

        return [.. rows.Append(egg).OrderBy(row => row.Position.Y)];
    }

    /// <summary>Plays one update of the larva, its egg and the cursor, and of what a screen shows beside them.</summary>
    protected virtual void StepSprites()
    {
        StepBaby();
        (_egg ?? throw NotShown()).Step();
        (_cursor ?? throw NotShown()).Step();
    }

    /// <summary>Plays one update of the larva; its cries are heard as its timeline reaches them.</summary>
    private void StepBaby()
    {
        // Once an answer is given the larva holds the look it has for the old game's hold, through the fade.
        bool holds = _continues is not null && _holdLeft-- > 0;
        IReadOnlyList<string> cues = holds ? [] : (_baby ?? throw NotShown()).Step();
        foreach (string cue in cues)
        {
            if (!cue.StartsWith(SoundCue, StringComparison.Ordinal))
                throw new InvalidOperationException($"The larva's timeline gives the cue \"{cue}\", which the game over screen does not know.");
            Session.Sounds.Request(cue[SoundCue.Length..], channel: "menu");
        }
    }

    /// <summary>Moves the cursor onto yes, or onto no, with the sound of it moving.</summary>
    /// <param name="yes">True for yes, to go on with the saved game; false for no.</param>
    private void Choose(bool yes)
    {
        _yes = yes;
        CinematicSprite cursor = _cursor ?? throw NotShown();
        cursor.Place = Place(_yes ? "cursor_yes" : "cursor_no");
        cursor.ShowPlace();
        OnChosen();
        Session.Sounds.Request(Data().MoveSound, channel: "menu");
    }

    /// <summary>Called as the cursor moves to the other answer.</summary>
    protected virtual void OnChosen()
    {
    }

    /// <summary>Where one of the data's named places is on the standard screen.</summary>
    /// <param name="name">"baby", "cursor_yes" or "cursor_no".</param>
    protected PixelPosition Place(string name)
    {
        PlaceData at = Data().Places[name];
        return PixelPosition.FromWhole(at.X, at.Y);
    }

    /// <summary>What <see cref="DataFile"/> says of the screen; an error before it is shown.</summary>
    protected GameOverData Data() => _data ?? throw NotShown();

    /// <summary>The error of using the screen before it has been entered.</summary>
    private static InvalidOperationException NotShown() => new("The game over screen has not been shown.");
}
