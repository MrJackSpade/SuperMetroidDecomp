using Engine.Configuration;
using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// Play of the game begun straight in a room, for a check that sets up what one of Classic's glitch verifications sets
/// up and plays it on, update by update, with the input it gives. It runs under the checks' stage, on a folder of
/// saves of its own, which it takes away again when it is done with.
/// </summary>
public sealed class GlitchPlay : IDisposable
{
    /// <summary>The game's loop, in the check runner's stage but not stepped by itself.</summary>
    private readonly GameLoop _loop;

    /// <summary>The play's own folder of saved games, options and mods, deleted with it.</summary>
    private readonly string _saves;

    /// <summary>The scene of the room play was begun in, which it is restarted in too.</summary>
    private readonly string _room;

    /// <summary>The game's definition the play made, let go as it ends.</summary>
    private readonly GlitchGame _definition;

    /// <summary>The assets of a synthetic room's play that it made and takes away; none for a scene of the game's, or shared ones.</summary>
    private readonly GlitchAssets? _ownAssets;

    /// <summary>What was held on the update last played, from which the next update's presses are told.</summary>
    private HashSet<GameAction> _held = [];

    /// <summary>
    /// Begins play in <paramref name="room"/>, a scene of the game's, with Samus at <paramref name="at"/> facing
    /// <paramref name="facing"/>, and the view's top-left corner at <paramref name="viewAt"/>, or about her with none.
    /// </summary>
    /// <param name="room">The room's scene.</param>
    /// <param name="at">Her middle, in the room's pixels and parts of them.</param>
    /// <param name="facing">The way she faces.</param>
    /// <param name="viewAt">The room's place at the screen's top left corner, in whole pixels; null for a view that follows her from the start.</param>
    /// <param name="projectMods">The project's own mods it plays with (<see cref="ProjectMods"/>), with the options of each named, the first laid over the rest; with none, the game's own assets alone.</param>
    /// <param name="tasSync">Whether TAS SYNC is on as play begins, as it is for the harnesses that play recordings.</param>
    /// <param name="configured">What is set of the player's configuration as play begins.</param>
    /// <param name="first">The mode the game begins in instead of play in the room, for a check that begins on a page
    /// (the difficulties, say); with none, play in the room.</param>
    public GlitchPlay(string room, PixelPosition at, Facing facing, (int X, int Y)? viewAt = null,
        IReadOnlyList<ProjectMod>? projectMods = null, bool tasSync = true,
        Action<Engine.Configuration.IConfiguration>? configured = null, Func<GameMode>? first = null)
        : this(room, null, at, facing, viewAt, null, projectMods, tasSync, configured, first)
    {
    }

    /// <summary>
    /// Begins play in <paramref name="room"/>, a room no scene has, with Samus at <paramref name="at"/> facing
    /// <paramref name="facing"/>, and the view's top-left corner at <paramref name="viewAt"/>, or about her with none.
    /// </summary>
    /// <param name="room">The room as the check draws it, whose layout is written into the assets.</param>
    /// <param name="at">Her middle, in the room's pixels and parts of them.</param>
    /// <param name="facing">The way she faces.</param>
    /// <param name="viewAt">The room's place at the screen's top left corner, in whole pixels; null for a view that follows her from the start.</param>
    /// <param name="assets">
    /// Assets to write the room's layout into and play from, which the check that gives them takes away itself, so
    /// that its many plays share one folder; with none, the play makes its own.
    /// </param>
    /// <param name="projectMods">The project's own mods it plays with (<see cref="ProjectMods"/>), with the options of each named, the first laid over the rest; with none, the game's own assets alone.</param>
    /// <param name="tasSync">Whether TAS SYNC is on as play begins, as it is for the harnesses that play recordings.</param>
    public GlitchPlay(GlitchRoom room, PixelPosition at, Facing facing, (int X, int Y)? viewAt = null, GlitchAssets? assets = null,
        IReadOnlyList<ProjectMod>? projectMods = null, bool tasSync = true)
        : this(GlitchRoom.ScenePath, room, at, facing, viewAt, assets, projectMods, tasSync)
    {
    }

    /// <summary>Writes the room's layout if no scene has it, and starts the game in the room, in a folder of its own.</summary>
    /// <param name="scene">The room's scene; <see cref="GlitchRoom.ScenePath"/> for one no scene has.</param>
    /// <param name="synthetic">The room no scene has; null for a scene of the game's.</param>
    /// <param name="at">Her middle, in the room's pixels and parts of them.</param>
    /// <param name="facing">The way she faces.</param>
    /// <param name="viewAt">The room's place at the screen's top left corner; null for a view that follows her.</param>
    /// <param name="shared">Assets another takes away, for a room no scene has; null to make the play's own.</param>
    /// <param name="projectMods">The project's mods it plays with, the first laid over the rest; null or none for the game alone.</param>
    /// <param name="tasSync">Whether TAS SYNC is on as play begins.</param>
    /// <param name="configured">Sets the player's configuration further, after TAS SYNC; null for nothing.</param>
    /// <param name="first">Makes the mode the game begins in instead; null for play in the room.</param>
    private GlitchPlay(string scene, GlitchRoom? synthetic, PixelPosition at, Facing facing, (int X, int Y)? viewAt, GlitchAssets? shared = null,
        IReadOnlyList<ProjectMod>? projectMods = null, bool tasSync = true,
        Action<Engine.Configuration.IConfiguration>? configured = null, Func<GameMode>? first = null)
    {
        _room = scene;
        Engine.Content.ContentLibrary content;
        (GlitchRoom Room, string Layout)? built = null;
        if (synthetic is not null)
        {
            GlitchAssets assets = shared ?? (_ownAssets = new GlitchAssets());
            built = (synthetic, assets.WriteLayout(synthetic));
            content = assets.Library;
        }
        else
        {
            content = Engine.Content.ContentLibrary.ForProject();
        }

        var definition = _definition =
            GlitchGame.Of(ProjectDefinition.Loaded, scene, Arrival(at, facing, viewAt), built, first);
        _saves = Path.Combine(Path.GetTempPath(), "glitch-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_saves);
        Options options = Options.Load(Path.Combine(_saves, "options.json"), definition.StandardBindings);
        // Recordings of the cartridge play as the cartridge does (#4375).
        Engine.Configuration.IConfiguration configuration = definition.ConfigurationOf(options);
        configuration.Update<Game.Settings.PlaySettings>(play => play with { TasSync = tasSync });
        configured?.Invoke(configuration);
        _loop = new GameLoop { Name = "GlitchLoop" };
        Engine.Content.InstalledMods mods = projectMods is { Count: > 0 } ids
            ? ProjectMods.InstallInto(Path.Combine(_saves, Engine.Content.InstalledMods.Folder), ids)
            : Engine.Content.InstalledMods.None;

        // The world of the rooms is worked out first, which makes a room built by a check once: what the check keeps of what
        // it furnishes the room with is then the room's in play, made last.
        WorldIndex.Of(definition, content);
        _loop.Start(definition, new NothingPressed(), content, mods, new SaveFile(_saves, definition.SaveSlots), options);
        TestRunner.Stage.AddChild(_loop);
        _loop.SetPhysicsProcess(false);
    }

    /// <summary>
    /// Lays the world out as authored, but with <paramref name="objectives"/> for its game's objectives and
    /// <paramref name="escape"/> for its escape (<see cref="WorldLayout.Objectives"/>, <see cref="LaidEscape"/>), as a
    /// randomizer game lays them.
    /// </summary>
    public void LayOutAsAuthored(IReadOnlyList<LayoutObjective>? objectives = null, LaidEscape? escape = null)
    {
        WorldIndex index = Session.WorldIndex;
        Session.UseLayout(index.Laid(index.Authored.Leads, index.Authored.Items, index.Authored.Places, new Dictionary<string, Godot.Vector2I>(),
            objectives: objectives, added: escape?.AsAdded()));
    }

    /// <summary>The game being played.</summary>
    public GameSession Session => _loop.Session;

    /// <summary>The room being played.</summary>
    public Room Room => (Session.Mode as PlayingMode ?? throw new InvalidOperationException("The game is not in play.")).Room;

    /// <summary>Samus.</summary>
    public Samus Samus => (Samus)Session.Player;

    /// <summary>
    /// Sets the room up afresh, as entering it does, with Samus arriving at <paramref name="at"/> facing
    /// <paramref name="facing"/>, standing at rest, and the view as <paramref name="viewAt"/> puts it: for a check that
    /// tries one room from many places, or with many inputs.
    /// </summary>
    /// <param name="at">Her middle, in the room's pixels and parts of them.</param>
    /// <param name="facing">The way she faces.</param>
    /// <param name="viewAt">The room's place at the screen's top left corner; null for a view that follows her.</param>
    /// <exception cref="InvalidOperationException">The game is not in play, as in a door's passage.</exception>
    public void Restart(PixelPosition at, Facing facing, (int X, int Y)? viewAt = null)
    {
        PlayingMode playing = Session.Mode as PlayingMode ?? throw new InvalidOperationException("The game is not in play.");
        Samus.ChangeState(new StandingState());
        playing.ChangeRoom(_room, Arrival(at, facing, viewAt));
        _held = [];
    }

    /// <summary>
    /// Sets the room up afresh, as entering it does, with Samus brought in through its way in named
    /// <paramref name="entryPoint"/>, facing <paramref name="facing"/>, in the state she is in: as a passage through that
    /// door brings her, so that the way in she came by does not take her back until she has been clear of it.
    /// </summary>
    /// <param name="entryPoint">The name of the way in, a door of the room's.</param>
    /// <param name="facing">The way she faces as she comes in.</param>
    /// <exception cref="InvalidOperationException">The game is not in play.</exception>
    public void RestartThrough(string entryPoint, Facing facing)
    {
        PlayingMode playing = Session.Mode as PlayingMode ?? throw new InvalidOperationException("The game is not in play.");
        playing.ChangeRoom(_room, new RoomEntry(entryPoint, PixelVelocity.Zero, facing));
        _held = [];
    }

    /// <summary>
    /// Where Samus stands at rest on the first floor in <paramref name="x"/>'s column from <paramref name="firstRow"/>
    /// down: a whole block's top, her standing half height above it.
    /// </summary>
    /// <param name="x">A place across the room, in pixels; the column of blocks it is in is the one looked down.</param>
    /// <param name="firstRow">The highest row of blocks looked at, 0 being the top.</param>
    /// <returns>Her middle's place down the room, in pixels.</returns>
    public int RestingY(int x, int firstRow)
    {
        Terrain terrain = Room.Terrain;
        int size = terrain.TileSize, column = x / size;
        for (int row = firstRow; row * size < terrain.HeightInPixels; row++)
        {
            // A whole block: what is solid with its slopes taken away. A slope's floor is none the records stand on.
            if (terrain.IsSolidIn(new PixelRect(column * size, row * size, size, size), Engine.Collision.SlopeTreatment.Ignore))
                return row * size - Samus.HalfHeightOf(Player.Standing);
        }

        throw new CheckFailedException($"No floor stands in the column of {x} from block row {firstRow} down.");
    }

    /// <summary>
    /// Has <paramref name="held"/> held already as the next update begins, as a state set up mid-way was being held
    /// into: none of it is pressed afresh on that update.
    /// </summary>
    /// <param name="held">All that counts as held; what is left out counts as let go.</param>
    public void HoldAlready(params GameAction[] held) => _held = [.. held];

    /// <summary>
    /// Plays one update with <paramref name="held"/> held: each one not held on the update before is pressed on this
    /// one, as a controller's buttons are.
    /// </summary>
    /// <param name="held">The actions, whatever the control scheme; none for nothing held.</param>
    public void Step(params GameAction[] held)
    {
        var now = new HashSet<GameAction>(held);
        Session.Step(new GameInput(now, now.Where(action => !_held.Contains(action))));
        _held = now;
    }

    /// <summary>The inputs held on the update before (<see cref="StepInputs"/>).</summary>
    private HashSet<string> _inputsHeld = [];

    /// <summary>
    /// Plays one update with the control scheme's inputs <paramref name="held"/> held, by name: each one not held on the
    /// update before is pressed on this one. What they mean is the scheme's, the one the settings choose.
    /// </summary>
    /// <param name="held">The inputs' names, as the scheme gives them; none for nothing held.</param>
    public void StepInputs(params string[] held)
    {
        HashSet<string> now = [.. held];
        Session.Step(InputSample.None with { Down = now, Pressed = now.Where(input => !_inputsHeld.Contains(input)).ToHashSet() });
        _inputsHeld = now;
    }

    /// <summary>
    /// Plays one update with nothing held and the pointer moved onto the middle of <paramref name="area"/> as the display
    /// shows it, pressed there or not (#4627).
    /// </summary>
    /// <param name="area">What is pointed at, such as a row of a menu.</param>
    /// <param name="press">Whether the pointer is pressed there on that update.</param>
    public void PointAt(Godot.Control area, bool press)
    {
        Godot.Vector2 middle = area.GetGlobalTransformWithCanvas() * (area.Size / 2);
        var at = new Godot.Vector2I(Godot.Mathf.FloorToInt(middle.X), Godot.Mathf.FloorToInt(middle.Y));
        Session.Step(new GameInput([], [], pointer: new Pointer(at, Moved: true, Pressed: press, Back: false, Wheel: 0)));
        _held = [];
    }

    /// <summary>
    /// Plays <paramref name="count"/> updates with nothing held and a finger on a touch screen at <paramref name="at"/>
    /// in <paramref name="control"/>'s own coordinates, as the display shows it (#4814).
    /// </summary>
    /// <param name="control">What is touched, such as a touch control.</param>
    /// <param name="at">The place from the control's own top left corner, before it is scaled or moved.</param>
    /// <param name="count">How many updates the finger stays down for.</param>
    public void TouchAt(Godot.Control control, Godot.Vector2 at, int count)
    {
        Godot.Vector2 shown = control.GetGlobalTransformWithCanvas() * at;
        var finger = new Godot.Vector2I(Godot.Mathf.FloorToInt(shown.X), Godot.Mathf.FloorToInt(shown.Y));
        for (int update = 0; update < count; update++)
            Session.Step(new GameInput([], [], touches: [new Touch(0, finger)]));
        _held = [];
    }

    /// <summary>Plays <paramref name="count"/> updates with nothing held.</summary>
    /// <param name="count">How many are played; 0 for none.</param>
    public void Steps(int count)
    {
        for (int update = 0; update < count; update++)
            Step();
    }

    /// <summary>An arrival at a place given, with the view where given or about her.</summary>
    /// <param name="at">Her middle, in the room's pixels and parts of them.</param>
    /// <param name="facing">The way she faces, at rest.</param>
    /// <param name="viewAt">The room's place at the screen's top left corner; null for a view about her.</param>
    /// <returns>An entry by no way in of the room's.</returns>
    private static RoomEntry Arrival(PixelPosition at, Facing facing, (int X, int Y)? viewAt) =>
        new("", PixelVelocity.Zero, facing) { At = at, ViewAt = viewAt };

    /// <inheritdoc/>
    public void Dispose()
    {
        TestRunner.Stage.RemoveChild(_loop);
        _loop.Free();
        Directory.Delete(_saves, recursive: true);
        _ownAssets?.Dispose();
        _definition.Dispose();
    }
}
