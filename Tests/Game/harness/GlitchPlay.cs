using Engine.Configuration;
using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Godot;
using Game.Loading;

namespace Game.Tests;

/// <summary>
/// Play of the game begun straight in a room, for a check that sets up what one of Classic's glitch verifications sets
/// up and plays it on, update by update, with the input it gives. What it does with the game besides is any play's (<see cref="PlayedGame"/>).
/// </summary>
public sealed class GlitchPlay : PlayedGame
{
    /// <summary>The scene of the room play was begun in, which it is restarted in too.</summary>
    private readonly string _room;

    /// <summary>
    /// Begins play in <paramref name="room"/>, a scene of the game's, with Samus at <paramref name="at"/> facing
    /// <paramref name="facing"/>, and the view's top-left corner at <paramref name="viewAt"/>, or about her with none.
    /// </summary>
    /// <param name="room">The room's scene.</param>
    /// <param name="at">Her middle, in the room's pixels and parts of them.</param>
    /// <param name="facing">The way she faces.</param>
    /// <param name="viewAt">The room's place at the screen's top left corner, in whole pixels; null for a view that follows her from the start.</param>
    /// <param name="projectMods">The project's own mods it plays with (<see cref="ProjectMods"/>), with the options of each named, the first laid over the rest; null for the game's own assets alone, and an empty list for a store with no mod in it yet (<see cref="PlayedGame.InstallMade"/>).</param>
    /// <param name="tasSync">Whether TAS SYNC is on as play begins, which leaves out what a mod changes of play; null for on with the game alone, as it is for the harnesses that play recordings, and off where <paramref name="projectMods"/> are given.</param>
    /// <param name="configured">What is set of the player's configuration as play begins.</param>
    /// <param name="first">The mode the game begins in instead of play in the room, for a check that begins on a page
    /// (the difficulties, say); with none, play in the room.</param>
    public GlitchPlay(string room, PixelPosition at, Facing facing, (int X, int Y)? viewAt = null,
        IReadOnlyList<ProjectMod>? projectMods = null, bool? tasSync = null,
        Action<IConfiguration>? configured = null, Func<GameMode>? first = null)
        : this(Beginning.In(room, Arrival(at, facing, viewAt), first), room, projectMods, tasSync, configured)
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
    /// <param name="projectMods">The project's own mods it plays with (<see cref="ProjectMods"/>), with the options of each named, the first laid over the rest; null for the game's own assets alone, and an empty list for a store with no mod in it yet (<see cref="PlayedGame.InstallMade"/>).</param>
    /// <param name="tasSync">Whether TAS SYNC is on as play begins, which leaves out what a mod changes of play; null for on with the game alone, as it is for the harnesses that play recordings, and off where <paramref name="projectMods"/> are given.</param>
    /// <param name="configured">What is set of the player's configuration as play begins.</param>
    public GlitchPlay(GlitchRoom room, PixelPosition at, Facing facing, (int X, int Y)? viewAt = null, GlitchAssets? assets = null,
        IReadOnlyList<ProjectMod>? projectMods = null, bool? tasSync = null, Action<IConfiguration>? configured = null)
        : this(Beginning.In(room, Arrival(at, facing, viewAt), assets), GlitchRoom.ScenePath, projectMods, tasSync, configured)
    {
    }

    /// <summary>Starts the game in the room, the mods installed and TAS SYNC and the player's configuration set.</summary>
    /// <param name="begun">The game's definition and assets, made for the room.</param>
    /// <param name="scene">The room's scene; <see cref="GlitchRoom.ScenePath"/> for one no scene has.</param>
    /// <param name="projectMods">The project's mods it plays with, the first laid over the rest; null for the game alone.</param>
    /// <param name="tasSync">Whether TAS SYNC is on as play begins; null to go by whether it plays with mods.</param>
    /// <param name="configured">Sets the player's configuration further, after TAS SYNC; null for nothing.</param>
    private GlitchPlay(Beginning begun, string scene, IReadOnlyList<ProjectMod>? projectMods, bool? tasSync, Action<IConfiguration>? configured)
        : base(begun.Definition, begun.Content, folder =>
        {
            // The world of the rooms is worked out first, which makes a room built by a check once: what the check keeps of what
            // it furnishes the room with is then the room's in play, made last.
            WorldIndex.Of(begun.Definition, begun.Content);
            return projectMods is null ? Engine.Content.InstalledMods.None : ProjectMods.InstallInto(folder, projectMods);
        }, configuration =>
        {
            // Recordings of the cartridge play as the cartridge does (#4375); a check of a mod plays with what it changes.
            new PlayerChoices(configuration).TasSync = tasSync ?? projectMods is null;
            configured?.Invoke(configuration);
        }, begun.Own)
    {
        _room = scene;
    }

    /// <summary>What a play is begun from.</summary>
    /// <param name="Definition">The game's definition, which begins in the room.</param>
    /// <param name="Content">The assets it is played from.</param>
    /// <param name="Own">The assets of a room no scene has that the play takes away itself; null for the game's, or shared ones.</param>
    private sealed record Beginning(GlitchGame Definition, Engine.Content.ContentLibrary Content, GlitchAssets? Own)
    {
        /// <summary>For play in a scene of the game's.</summary>
        /// <param name="scene">The room's scene.</param>
        /// <param name="arrival">How she comes into it.</param>
        /// <param name="first">Makes the mode the game begins in instead; null for play in the room.</param>
        public static Beginning In(string scene, RoomEntry arrival, Func<GameMode>? first) =>
            new(GlitchGame.Of(ProjectDefinition.Loaded, scene, arrival, null, first), Engine.Content.ContentLibrary.ForProject(), null);

        /// <summary>For play in a room no scene has, whose layout is written into the assets.</summary>
        /// <param name="room">The room.</param>
        /// <param name="arrival">How she comes into it.</param>
        /// <param name="shared">Assets another takes away; null to make the play's own.</param>
        public static Beginning In(GlitchRoom room, RoomEntry arrival, GlitchAssets? shared)
        {
            GlitchAssets assets = shared ?? new GlitchAssets();
            try
            {
                (GlitchRoom Room, string Layout) built = (room, assets.WriteLayout(room));
                return new(GlitchGame.Of(ProjectDefinition.Loaded, GlitchRoom.ScenePath, arrival, built, null), assets.Library, shared is null ? assets : null);
            }
            catch
            {
                if (shared is null)
                    assets.Dispose();
                throw;
            }
        }
    }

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
        HoldAlready();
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
        HoldAlready();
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

    /// <summary>An arrival at a place given, with the view where given or about her.</summary>
    /// <param name="at">Her middle, in the room's pixels and parts of them.</param>
    /// <param name="facing">The way she faces, at rest.</param>
    /// <param name="viewAt">The room's place at the screen's top left corner; null for a view about her.</param>
    /// <returns>An entry by no way in of the room's.</returns>
    private static RoomEntry Arrival(PixelPosition at, Facing facing, (int X, int Y)? viewAt) =>
        new("", PixelVelocity.Zero, facing) { At = at, ViewAt = viewAt };
}
