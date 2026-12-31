using Engine.Core;
using Game.Compatibility;
using Godot;

namespace Game.Tests.Movies;

/// <summary>
/// The game as a movie's host begins it: the game's own definition, with the one thing a host of a recording
/// supplies in place of the game's own, the timing of the hardware the recording was made on. Its sound program
/// answers when the cartridge's answered (<see cref="CapturedSoundProgram"/>), its doors load their rooms at the
/// pace the console did (<see cref="CapturedRoomLoadPace"/>), and its sets of music take the frames the console's
/// did (<see cref="CapturedMusicLoadTime"/>). A movie recorded on a mod's ROM is held to that ROM's play: the mods it was
/// recorded with are laid whole, what they change of play among it (<see cref="RecordedOnMods"/>, #5894).
/// </summary>
public partial class MovieGame : SuperMetroid, IPlaysMovie
{
    /// <summary>The pace its doors load their rooms at.</summary>
    internal CapturedRoomLoadPace Loads { get; } = new();

    /// <summary>How long its sets of music take to load.</summary>
    internal CapturedMusicLoadTime MusicLoads { get; } = new();

    /// <inheritdoc/>
    public bool PlaysMovie => true;

    /// <inheritdoc/>
    protected override IRoomLoadPace RoomLoadPace => Loads;

    /// <summary>
    /// Whether the movie was recorded on a mod's ROM, whose mods are the only ones installed: play is then held to what that
    /// ROM does, and not to the game's own, so the mods are laid whole and their schemes and rules of the controls go on. The
    /// player's own options stay set aside, as in every movie (<see cref="Settings.CartridgePlay"/>).
    /// </summary>
    internal bool RecordedOnMods { get; set; }

    /// <inheritdoc/>
    public override bool HoldsPlayToItsOwn(GameSession session) => !RecordedOnMods && base.HoldsPlayToItsOwn(session);

    /// <summary>
    /// Makes the mode the next game begun begins in, in place of the title, once: for a movie that begins from a snapshot of a
    /// game that is not at the title (<see cref="MovieStart.NewGame"/>). Null for the title, as a game switched on begins.
    /// </summary>
    internal Func<GameMode>? FirstMode { get; set; }

    /// <inheritdoc/>
    public override GameMode CreateFirstMode()
    {
        if (FirstMode is not { } first)
            return base.CreateFirstMode();
        FirstMode = null;
        return first();
    }

    /// <summary>A recording plays as the cartridge played it: with none of the tester's assists, whatever they last kept.</summary>
    protected override Assists.TesterAssists CreateAssists() => Assists.TesterAssists.Off();

    /// <summary>The sound program of the game last begun; null before one is.</summary>
    internal CapturedSoundProgram? Program { get; private set; }

    /// <summary>The definition <paramref name="game"/>, everything it was given kept, as a movie's host begins it.</summary>
    /// <param name="game">The project's own definition of the game, as Godot loads it.</param>
    public static MovieGame Of(GameDefinition game) => GameHosting.Of<MovieGame>(game);

    /// <inheritdoc/>
    public override ISoundFlow CreateSoundFlow(Engine.Content.ContentLibrary content)
    {
        Program = new CapturedSoundProgram(new SoundProgramClock(CartridgeSounds.Libraries));
        return new CartridgeSounds(content, Program, MusicLoads);
    }
}
