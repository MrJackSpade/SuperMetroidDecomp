using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Menus;

namespace Game.Demos;

/// <summary>
/// One of the demos the title screen shows when it is left alone: play in a room, with the buttons pressed by a
/// recording. It takes the cartridge's updates: the screen is black for eight while its room is made ready; play is
/// shown for one update and then for as many as the demo lasts, whatever the recording's length; its last picture is
/// held for ninety, nothing moving; and the screen is black for two more, on the second of which the next demo of
/// its set follows, or the title when it was the last. Anything pressed after its first update of play, or while its
/// last picture is held, ends it there: the two black updates, and the title at rest. It goes back to the title at
/// once when play leads anywhere but through a door, as when Samus dies.
/// </summary>
/// <remarks>
/// A demo's file is a recording, with the room it plays in; it gives where in the room Samus starts ("start": "x",
/// "y", the way she is "facing", and what she starts "as": "standing", "facing_forward" as her ship leaves her,
/// "rolling" in the morph ball, "falling", or already flying a "shinespark_across" or a "shinespark_diagonal"; the
/// place is her middle in that body), where the view's top-left corner is as it begins ("view": "x", "y"), how long
/// it lasts ("lasts_updates"), and may list the "equipment" she has,
/// which of it is switched "off", how much of each thing she can carry ("capacities") and how much she has
/// ("amounts"), and the "facts" that are so before its room is entered. It may lay other "items" than the world's own, each by the
/// name its place is remembered by. What it does to its room once the room is
/// built it says too: how screens of the room let the view in ("screens", each "x" and "y" in screens with its
/// "scroll"), as the door the cartridge's demo comes in by sets them and as the demo itself does; and how long Kraid
/// waits before rising in place of his own wait ("kraid_waits_updates").
/// </remarks>
public partial class AttractDemoMode : DemoMode, Engine.Core.ITakes<Schemes.SamusSchemes>, Engine.Core.ITakes<KeptExploredMaps>
{
    /// <summary>The session's control schemes, handed as this is made.</summary>
    private Schemes.SamusSchemes _schemes = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Schemes.SamusSchemes>.Take(Schemes.SamusSchemes service) => _schemes = service;

    /// <summary>The session's explored maps the cartridge keeps, handed as this is made.</summary>
    private KeptExploredMaps _keptMaps = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<KeptExploredMaps>.Take(KeptExploredMaps service) => _keptMaps = service;

    /// <summary>The demo's data file, which what is wrong in it is reported against.</summary>
    private readonly string _file;

    /// <summary>What that file says: how Samus starts and with what, how its room is set up, and how long it lasts.</summary>
    private readonly AttractDemoData _data;

    /// <summary>The saved game a preview takes up; null for one that says itself what Samus has.</summary>
    private readonly SaveData? _save;

    /// <summary>The updates the screen is black before play: the one its room is made ready on, and seven after.</summary>
    private const int LoadingUpdates = 8;

    /// <summary>The updates its last picture is held, and for a preview's.</summary>
    private const int HoldUpdates = 90, PreviewHoldUpdates = 30;

    /// <summary>The updates the screen is black after it: one on which what follows is chosen, and the one it follows on.</summary>
    private const int LeavingUpdates = 2;

    /// <summary>A demo of data already read: play in the recording's room, from where the data starts Samus.</summary>
    /// <param name="file">The demo's data file, which what is wrong in it is reported against.</param>
    /// <param name="data">What that file says of the demo.</param>
    /// <param name="recording">The same file read as a recording: its room and the buttons pressed.</param>
    /// <param name="isPreview">Whether it is a scene the menus show a setting by (<see cref="IsPreview"/>).</param>
    /// <param name="save">The saved game it plays in place of what the data gives; null for none.</param>
    private AttractDemoMode(string file, AttractDemoData data, DemoRecording recording, bool isPreview, SaveData? save)
        : base(StartOf(file, data, save is not null), recording, data.LastsUpdates, LoadingUpdates, isPreview ? PreviewHoldUpdates : HoldUpdates, LeavingUpdates) =>
        (_file, _data, IsPreview, _save) = (file, data, isPreview, save);

    /// <inheritdoc/>
    protected override bool ReadiesFirstRoom => IsPreview;

    /// <summary>
    /// Whether it is no demo of the title's but a scene the menus show a setting by (<see cref="LiveScene"/>). Its room is
    /// made ready a step an update; it is played as the player's settings have it, not held to the cartridge's play; a
    /// message of its play is shown; and once it ends, or play leads elsewhere, the game's first mode follows.
    /// </summary>
    internal bool IsPreview { get; }

    /// <inheritdoc/>
    protected override bool IsOfASet => !IsPreview;

    /// <summary>The scene of a mod that gives a control scheme holds that one's inputs, so that it shows it; any other, and every demo, holds CLASSIC's.</summary>
    /// <inheritdoc/>
    protected override Engine.Input.ControlScheme RecordedIn => _schemes is var schemes && schemes.Shown(Session, SchemeFor.Physical) is not null
        ? schemes.Play(Session) : base.RecordedIn;

    /// <summary>For a preview: ends it here, for the game's first mode to follow.</summary>
    internal void StartAgain() => EndHere();

    /// <inheritdoc/>
    protected override void Enter()
    {
        // A demo is no game's: it plays in the world as the rooms' scenes give it.
        Session.UseLayout(Layout());
        _save?.ApplyTo(Session);

        // What the demo says has already happened is so before its room is entered.
        foreach (string fact in _data.Facts ?? [])
            Session.Progress.Record(fact);

        // While a demonstration plays every sound and all music asked for is turned away, its room's own as it is set up
        // among them: the title's music plays on through it (#5061).
        CartridgeSounds.Of(Session).DemoPlaying = true;

        base.Enter();

        // A demo's load clears the Zebes areas' copies of the explored map the cartridge keeps, and leaves the live map.
        _keptMaps.ClearZebesCopies();
        ShowHudUnlessBlack();
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        GameMode next = base.Step(input);
        if (ReferenceEquals(next, this))
            ShowHudUnlessBlack();
        return next;
    }

    /// <summary>The world as the rooms' scenes give it, with the items the demo's file lays in place of their own.</summary>
    private Engine.World.WorldLayout Layout()
    {
        Engine.World.WorldIndex index = Session.WorldIndex;
        if (_data.Items is not { } laid)
            return index.Authored;
        var items = new Dictionary<string, string>(index.Authored.Items, StringComparer.Ordinal);
        foreach ((string place, string item) in laid)
        {
            if (!items.ContainsKey(place))
                throw new ContentException(_file, $"lays \"{item}\" at \"{place}\", where no item lies.");
            items[place] = item;
        }

        return index.Laid(index.Authored.Leads, items, index.Authored.Places, index.Authored.JoinedAt);
    }

    /// <summary>The HUD is drawn over the screen's darkness, so it is hidden while a demo holds the screen black, before its play and after it.</summary>
    private void ShowHudUnlessBlack() => Hud?.Visible = !Session.Darkness.IsBlack;

    /// <summary>On the first of its black updates Samus is given what the demo gives her and its room is set up.</summary>
    protected override void SetUp()
    {
        Equip(Session.Player.Inventory);
        Stage(Session.Player);
        SetUpRoom();
    }

    /// <summary>Nothing a demo leads to is followed but the change from one room to the next, and in a preview a message of its play.</summary>
    /// <inheritdoc/>
    protected override bool StaysTheDemo(GameMode next) => next is DoorTransitionMode || (IsPreview && next is MessageBoxMode);

    /// <inheritdoc/>
    protected override GameMode Over(bool cutShort, string? next) => cutShort ? BackToTitle() : PlayedOut(next);

    /// <summary>The demo in the file at <paramref name="file"/>, a path within the assets tree.</summary>
    /// <param name="content">The game's content the file is read from, any mods laid over it.</param>
    /// <param name="file">One of the demos the title's sets list.</param>
    public static AttractDemoMode Of(ContentLibrary content, string file)
    {
        ArgumentNullException.ThrowIfNull(content);
        return Of(file, content.Data<AttractDemoData>(file), isPreview: false, save: null);
    }

    /// <summary>The preview <paramref name="data"/> gives, which <paramref name="file"/> names in a failure (<see cref="IsPreview"/>), of <paramref name="save"/> where it takes up a saved game.</summary>
    internal static AttractDemoMode Previewing(string file, AttractDemoData data, SaveData? save) => Of(file, data, isPreview: true, save);

    // A room saved in may go by the name of a file of the game's, so a saved game's is not kept.
    private static AttractDemoMode Of(string file, AttractDemoData data, bool isPreview, SaveData? save) =>
        new(file, data, save is null ? ContentLibrary.Made(file, () => DemoRecording.From(data)) : DemoRecording.From(data), isPreview, save);

    /// <summary>Where Samus starts, as the demo's file says.</summary>
    /// <param name="file">The demo's data file, named in the error where it faces her neither left nor right.</param>
    /// <param name="data">What that file says, of which her place, the way she faces and the view's corner are read.</param>
    /// <param name="byEntryPoint">Whether she starts at the way in the recording names, and not at a place of the file's.</param>
    private static RoomEntry StartOf(string file, AttractDemoData data, bool byEntryPoint)
    {
        AttractStartData start = data.Start;
        Facing facing = start.Facing switch
        {
            "left" => Facing.Left,
            "right" => Facing.Right,
            string other => throw new ContentException(file, $"starts Samus facing \"{other}\", where she must face \"left\" or \"right\"."),
        };
        if (byEntryPoint)
            return new RoomEntry(data.EntryPoint, PixelVelocity.Zero, facing);
        return new RoomEntry("", PixelVelocity.Zero, facing)
        {
            At = PixelPosition.FromWhole(start.X, start.Y),
            ViewAt = (data.View.X, data.View.Y),
        };
    }

    /// <summary>
    /// Puts Samus as the demo says she starts, once she has what the demo gives her: the room set her down standing
    /// at the demo's place, and she takes the body of what she starts as about that same middle.
    /// </summary>
    /// <param name="samus">Samus, standing at the demo's place, who is put in the state it names.</param>
    private void Stage(Player samus)
    {
        int forward = samus.Facing == Facing.Right ? 1 : -1;
        switch (_data.Start.As)
        {
            case "standing":
                break;
            case "facing_forward":
                samus.ChangeState(StandingForwardState.Of(samus));
                break;
            case "rolling":
                Begin(samus, CrawlingState.Of(samus));
                break;
            case "falling":
                Begin(samus, FallingState.Of(samus));
                break;
            case "shinespark_across":
                ((Samus)samus).LaunchShinespark(forward, 0);
                break;
            case "shinespark_diagonal":
                ((Samus)samus).LaunchShinespark(forward, -1);
                break;
            default:
                throw new ContentException(_file, $"starts Samus as \"{_data.Start.As}\", where she must start \"standing\", \"facing_forward\", \"rolling\", \"falling\", \"shinespark_across\" or \"shinespark_diagonal\".");
        }
    }

    /// <summary>Does to the demo's room, now built, what the demo's file says is done to it before play begins.</summary>
    private void SetUpRoom()
    {
        foreach (AttractScreenData screen in _data.Screens ?? [])
            Session.ScrollCells.Write(screen.X, screen.Y, screen.Scroll);
        if (_data.KraidWaitsUpdates is not { } waits)
            return;
        Enemies.Kraid kraid = Room.Enemies.OfType<Enemies.Kraid>().FirstOrDefault()
            ?? throw new ContentException(_file, "gives Kraid a wait before rising for a room that has no Kraid.");
        kraid.WaitBeforeRising(waits);
    }

    /// <summary>Puts Samus in <paramref name="state"/>, in the body that state is entered in, about the middle she has.</summary>
    /// <param name="samus">Samus, whose body is changed first; one that does not fit where she is is an error.</param>
    /// <param name="state">The state she begins the demo in, not yet entered.</param>
    private static void Begin(Player samus, PlayerState state)
    {
        if (state.EntersIn(samus) is { } wants && !samus.TrySetForm(wants.Form, aroundMiddle: true))
            throw new InvalidOperationException($"A demo starts Samus in the body \"{wants.Form}\" where it does not fit.");
        samus.ChangeState(state);
    }

    /// <summary>
    /// The demo has played to its end: the next of its set follows, or, after the last, the music stops and the title
    /// begins again from its opening.
    /// </summary>
    /// <param name="next">The file of the demo that follows it in its set; null after the last.</param>
    private GameMode PlayedOut(string? next)
    {
        CartridgeSounds.Of(Session).DemoPlaying = false;
        Session.BeginAgain();
        if (IsPreview)
            return Session.Definition.CreateFirstMode();
        if (next is not null)
            return Of(Session.Content, next);
        Session.Sounds.RequestMusic("");
        return AfterDemos(cutShort: false);
    }

    /// <summary>The demo was cut short, by a press or by play leading elsewhere: the sounds and music are the game's again, its game is forgotten, and the title follows.</summary>
    private GameMode BackToTitle()
    {
        CartridgeSounds.Of(Session).DemoPlaying = false;
        Session.BeginAgain();
        return IsPreview ? Session.Definition.CreateFirstMode() : AfterDemos(cutShort: true);
    }

    /// <summary>
    /// What follows the demos, which each build gives: after the last of a set, or once one is cut short by a press
    /// (<paramref name="cutShort"/>).
    /// </summary>
    /// <param name="cutShort">False only after the last demo of a set has played out.</param>
    private partial GameMode AfterDemos(bool cutShort);

    /// <summary>Gives Samus what the demo says she has.</summary>
    /// <param name="inventory">Hers, which is given the equipment, what of it is off, and the capacities and amounts; a capacity is raised where an amount is more.</param>
    private void Equip(Inventory inventory)
    {
        foreach (string equipment in _data.Equipment ?? [])
            inventory.Grant(equipment);
        foreach (string equipment in _data.Off ?? [])
            inventory.Switch(equipment, false);
        foreach ((string amount, int quantity) in _data.Capacities ?? [])
            inventory.SetCapacity(amount, quantity);
        foreach ((string amount, int quantity) in _data.Amounts ?? [])
        {
            inventory.SetCapacity(amount, Math.Max(inventory.Capacity(amount), quantity));
            inventory.Restore(amount, quantity);
        }
    }
}
