using Engine.Actors.Components;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// The passage through a door, update for update as the cartridge makes it: the room being left fades out while its
/// enemies go on, the view is brought square to a screen, the next room is set up and scrolls in while Samus is
/// carried through the doorway at the door's own speed, and it fades in while its enemies and their shots go on.
/// Play is kept beneath it; Samus is not stepped until it is over.
/// </summary>
/// <remarks>
/// Each step below is a count of updates the old transition takes, and says whether the update opens as an update of
/// play does (the liquid, the statues and the update's random number), with the random number alone, or with
/// neither. A power bomb's blast does not go on through a door.
/// <para>
/// The fade is a black cover, and what the cartridge's fade leaves lit is drawn again over it: the room's tiles in
/// the few colours the passage keeps (<see cref="LitColours"/>, written for each set of graphics), which the doors'
/// frames are drawn in, as dark as the world's light leaves the rooms; and with them its fixtures, which the cartridge
/// draws with the tiles (<see cref="LitFixtures"/>). The room left gives up its terrain as the next is loaded and its screen stays where it was,
/// sliding off as the next room scrolls in round it. Under the cover the rooms and what stands in them are drawn as
/// ever and are not seen. A passage into or out of a room that shows only what stands in it through its doors
/// (<see cref="Door.ShowsTilesThrough"/>, both doors' own) shows no tiles through its scroll.
/// </para>
/// <para>
/// A door entered while an elevator's door is armed is an elevator's. Going down, the ride goes on for a wait of
/// updates before the passage begins. As the next room is set up a ride that was leaving arrives there: its elevator
/// puts Samus above it, and the scroll carries her on from that place.
/// </para>
/// </remarks>
public partial class DoorTransitionMode : GameMode, Engine.Core.ITakes<ElevatorJourney>, Engine.Core.ITakes<SharedFadeCount>, Engine.Core.ITakes<KeptExploredMaps>, Engine.Core.ITakes<Schemes.SamusSchemes>
{
    /// <summary>The session's elevator's journey, handed as this is made.</summary>
    private ElevatorJourney _journey = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<ElevatorJourney>.Take(ElevatorJourney service) => _journey = service;

    /// <summary>The session's count of steps the gradual fades share, handed as this is made.</summary>
    private SharedFadeCount _fadeCount = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<SharedFadeCount>.Take(SharedFadeCount service) => _fadeCount = service;

    /// <summary>The session's explored maps the cartridge keeps, handed as this is made.</summary>
    private KeptExploredMaps _keptMaps = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<KeptExploredMaps>.Take(KeptExploredMaps service) => _keptMaps = service;

    /// <summary>The session's control schemes, handed as this is made.</summary>
    private Schemes.SamusSchemes _schemes = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Schemes.SamusSchemes>.Take(Schemes.SamusSchemes service) => _schemes = service;

    /// <summary>The file of the pace of every door's passage (<see cref="Rebirth.Values.Game.DoorPassageData"/>).</summary>
    private const string PassageFile = "rooms/door_passage.json";

    /// <summary>Half a block: what a doorway across aligns Samus to.</summary>
    private const int HalfBlock = 8;

    /// <summary>The width and height of a block of the rooms, in pixels.</summary>
    private const int Block = 16;

    /// <summary>The play the passage is made in, which changes its room under it and is handed back to at its end.</summary>
    private readonly PlayingMode _playing;

    /// <summary>The room the door leads to, by its scene's file.</summary>
    private readonly string _toRoom;

    /// <summary>The door Samus arrives through there, by its name in that room.</summary>
    private readonly string _toExit;

    /// <summary>The way Samus travels through the door, which the scroll goes too.</summary>
    private readonly Door.Way _way;

    /// <summary>The screen of the next room she arrives in, counted in screens across and down it.</summary>
    private readonly Vector2I _toScreen;

    /// <summary>How far she is carried on each step of the scroll, in 256ths of a pixel, what is finer dropped.</summary>
    private readonly Pixels _samusStep;

    /// <summary>The pace of every door's passage, as its file gives it.</summary>
    private readonly Rebirth.Values.Game.DoorPassageData _pace;

    /// <summary>How far the view moves on each update of the scroll, in pixels (<see cref="Rebirth.Values.Game.DoorPassageData.ScrollStep"/>).</summary>
    private readonly int _viewStep;

    /// <summary>The last of a fade's counted steps that moves its colours, one past its parts; the step after ends it.</summary>
    private readonly int _fadeLastStep;

    /// <summary>The black cover the rooms fade under; null until the passage has taken control.</summary>
    private ScreenFade? _fade;

    /// <summary>The step the passage is at, each stage of it a state of its own.</summary>
    private readonly StateMachine<DoorTransitionMode> _stage;

    /// <summary>The input of this update, as the step of its stage is given it.</summary>
    private GameInput _input = null!;

    /// <summary>The mode the step of its stage answered this update.</summary>
    private GameMode _next = null!;

    /// <summary>How many steps of the fade under way have been taken.</summary>
    private int _fadeSteps;

    /// <summary>How many more updates the wait for the next room's setting up lasts.</summary>
    private int _wait;

    /// <summary>How many steps of the scroll are left.</summary>
    private int _scrollLeft;

    /// <summary>Where Samus stood in the room left as the scroll was begun.</summary>
    private PixelPosition _sourceSamus;

    /// <summary>The corner of the view through the scroll, in the next room's pixels.</summary>
    private Vector2I _view;

    /// <summary>How far across Samus stood as the scroll last put her, which the view takes her to have stood at as play begins.</summary>
    private int _stoodAtX;

    /// <summary>How far down Samus stood as the scroll last put her, which the view takes her to have stood at as play begins.</summary>
    private int _stoodAtY;

    /// <summary>What the sounds waiting are given to do as this update closes: nothing while the next room loads.</summary>
    private ClosingSoundWork _closing = ClosingSoundWork.Usual;

    /// <summary>Whether it has been asked, as it is once, if the door is an elevator's.</summary>
    private bool _elevatorAsked;

    /// <summary>How many more updates an elevator going down rides on before the passage begins.</summary>
    private int _elevatorWait;

    /// <summary>How long the next room's load is taken to last, as the cartridge's hardware has it.</summary>
    private readonly IRoomLoadPace _loads;

    /// <summary>How many of the scroll's updates are left before the main loop's turn, and after it before the room's enemies are set up.</summary>
    private int _turnIn;

    /// <summary>How many of the scroll's updates, once the main loop has had its turn, are left before the next room's enemies are set up.</summary>
    private int _enemiesIn;

    /// <summary>How many updates, once the main loop has had its turn, are left before the next room's load is over.</summary>
    private int _loadEndsIn;

    /// <summary>Whether the next room's enemies have been set up, as they must be before the door goes on past its scroll.</summary>
    private bool _enemiesSetUp;

    /// <summary>
    /// Whether the passage itself has begun: from then until play has control again, what holds still through a
    /// door, as an elevator does, holds still. Before it an elevator going down still rides on.
    /// </summary>
    public bool PassageBegun { get; private set; }

    /// <summary>
    /// The passage that follows Samus entering <paramref name="door"/> during <paramref name="playing"/>, the room
    /// it leads to loaded at the pace <paramref name="loads"/> gives. Where it leads is the world's layout's to say,
    /// and what the passage knows of the door it arrives at is that door's own, as the world's index gives it: the
    /// screen the view comes to rest on is the one Samus arrives in, and she is carried at the pace of her arrival.
    /// </summary>
    /// <param name="playing">The play the door was entered in, its room still the one being left.</param>
    /// <param name="door">The door entered, whose own node goes with its room; one that leads nowhere throws.</param>
    /// <param name="loads">How many updates pass before the main loop's turn and the enemies of the room it leads to.</param>
    public DoorTransitionMode(PlayingMode playing, Door door, IRoomLoadPace loads)
    {
        _stage = new StateMachine<DoorTransitionMode>(this, new Entering());
        ArgumentNullException.ThrowIfNull(playing);
        ArgumentNullException.ThrowIfNull(door);
        ArgumentNullException.ThrowIfNull(loads);
        _loads = loads;
        _playing = playing;
        GameSession session = playing.Room.Session;
        var from = new ExitRef(playing.Room.SceneFilePath, door.Name);
        ExitRef to = session.Layout.LeadsTo(from)
            ?? throw new InvalidOperationException($"The door {from} leads nowhere in this world, and was entered all the same.");
        if (session.WorldIndex.Exit(to) is not AuthoredDoor arrival)
            throw new InvalidOperationException($"The door {from} leads to {to}, which is no door: this game passes between its rooms only through doors.");

        // The door is gone with its room before the passage is over: what it says is taken now.
        (_toRoom, _toExit, _way) = (to.Room, to.Exit, door.Travel);
        _toScreen = new Vector2I(arrival.ArrivalPoint.X.Whole / SuperMetroid.RoomScreen, arrival.ArrivalPoint.Y.Whole / SuperMetroid.RoomScreen);
        _showsTilesThrough = door.ShowsTilesThrough && arrival.ShowsTilesThrough;
        _exchangesExploredMaps = door.ExchangesExploredMaps;

        // The passage's pace is the same for every door. Samus is carried through at the door's own step, written for
        // the cartridge's scroll: a quicker scroll carries her that much farther an update, her step
        // taken in 256ths of a pixel as the cartridge holds it ($82:DE50).
        Rebirth.Values.Game.DoorPassageData pace = session.Content.Data<Rebirth.Values.Game.DoorPassageData>(PassageFile);
        if (pace.ScrollStep <= 0 || 32 % pace.ScrollStep != 0)
            throw new ContentException(PassageFile, $"gives a scroll step of {pace.ScrollStep} pixels: a step divides 32, so that steps fill a screen.");
        if (pace.FadeParts <= 0)
            throw new ContentException(PassageFile, $"gives a fade of {pace.FadeParts} parts: a fade has at least one.");
        _pace = pace;
        _viewStep = pace.ScrollStep;
        _fadeLastStep = pace.FadeParts + 1;
        Pixels step = Pixels.FromNumber(arrival.SamusStep).Share(_viewStep, pace.CartridgeViewStep);
        _samusStep = Pixels.FromParts(step.Whole, step.Fraction & ~0xFF);

        // The layout may hold her place within her screen arriving through the exit, as a world of MAP does through a sand
        // entry: through a sand fall joined to another room's than the cartridge's she came out in the rock beside East
        // Sand Hole's sand fall, out of sight and stuck (#4948, WorldLayout.ArrivalClamps).
        if (session.Layout.ArrivalClamps.TryGetValue(to, out ArrivalClamp clamp))
            _sandRange = (clamp.Least, clamp.Most);
    }

    /// <summary>
    /// The range her place within her screen is clamped into as she arrives, where the layout holds one for the way she
    /// comes in (<see cref="WorldLayout.ArrivalClamps"/>, #4948); none through any other.
    /// </summary>
    private readonly (int Least, int Most)? _sandRange;

    /// <summary>Whether going through into another area exchanges the explored maps kept (<see cref="Door.ExchangesExploredMaps"/>).</summary>
    private readonly bool _exchangesExploredMaps;

    /// <inheritdoc/>
    public override GameMode? Keeps => _playing;

    /// <inheritdoc/>
    protected override void Enter()
    {
        _fade = new ScreenFade { Name = "Fade" };
        AddChild(_fade);
        _fade.Cover(0, _fadeLastStep);

        // The display stays where it stood in the room left until the scroll carries it to the next.
        ShownView shown = Session.Shown;
        _fromShift = shown.Shift;
        shown.Hold(_fromShift);

        // What stays lit is drawn over the cover, in the part of the display below the HUD's strip, where it has one.
        int strip = (_playing.Hud as Hud)?.CoveredRows ?? 0;
        _lit = new LitThroughDoor(this, _fade, Session, strip, _showsTilesThrough, _way);
        _lit.ShowTilesOf(_playing.Room);
        PlaceLit();
    }

    /// <summary>Whether tiles show through the scroll: both doors, the one entered and the one arrived at, show theirs.</summary>
    private readonly bool _showsTilesThrough;

    /// <summary>What stays lit through the passage, drawn over the cover; null until the passage has taken control.</summary>
    private LitThroughDoor? _lit;

    /// <summary>What stays lit through the passage, once the passage has taken control.</summary>
    /// <exception cref="InvalidOperationException">The passage has not taken control.</exception>
    private LitThroughDoor Lit => _lit ?? throw new InvalidOperationException("The door's passage has not taken control.");

    /// <summary>The view at which the scroll into the next room began, which the screen of the room left lies at.</summary>
    private Vector2I _scrollBeganAt;

    /// <summary>How far the display was moved from the camera's view in the room left (<see cref="ShownView.Shift"/>).</summary>
    private Vector2I _fromShift;

    /// <summary>How far it is to be moved in the next room, once the scroll has brought the view to rest there.</summary>
    private Vector2I _toShift;

    /// <summary>How many of the scroll's steps have been taken.</summary>
    private int _scrolled;

    /// <summary>
    /// How far from where the scroll is set up the screen of the room left lies, by the way through the door: the
    /// cartridge places it so, which lines its tiles up with the next room's through the scroll.
    /// </summary>
    private Vector2I KeptScreenOffset => _way switch
    {
        Door.Way.Right => new Vector2I(-_viewStep, 0),
        Door.Way.Left => new Vector2I(_viewStep, 0),
        Door.Way.Down => new Vector2I(0, -1),
        Door.Way.Up => new Vector2I(0, _viewStep + 1),
        _ => throw new InvalidOperationException($"Undefined way {_way} through a door."),
    };

    /// <summary>Samus, who passes through the door.</summary>
    /// <exception cref="InvalidOperationException">The player passing through is not Samus.</exception>
    private Samus Passing => Session.Player as Samus ?? throw new InvalidOperationException("The player passing through a door is not Samus.");

    /// <summary>
    /// Puts what is lit where it is now (<see cref="LitThroughDoor.Place"/>), by the stage the passage is at and how far
    /// the view has scrolled from where the scroll began.
    /// </summary>
    private void PlaceLit() =>
        Lit.Place(_stage.Current is not (Entering or WaitingForSounds or FadingOut or FadingIn), _stage.Current is FadingIn, _scrollBeganAt - _view);

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        _input = input;
        Room room = _playing.Room;
        Samus samus = Passing;
        _closing = _stage.Current is Loading or Scrolling ? ClosingSoundWork.None : ClosingSoundWork.Usual;

        // Through the door's waits and its fades she is shown as in play, and what is pressed there is seen as it is
        // in play: a press made on the door's last update still fires a weapon that takes one an update late. What
        // is looked at once she is shown is looked at on each of them: on the door's first, with sounds still let
        // in, the stop of a spin her last played update ended is asked for once more.
        if (_stage.Current is Entering or WaitingForSounds or FadingOut or FadingIn)
        {
            samus.BeShownUnplayed(HoldsShot(input));
            samus.SeeInput(input);
        }

        // From the update that places Samus for the next room's load to the one that finishes the scroll, the
        // clock's short count is started over on every update, so what is timed by it begins together afterwards.
        if (_stage.Current is PlacingSamus or Loading or Scrolling or AligningSamus or SteppingBlocks
            or WaitingForMusic or Finishing)
            Session.Clock.RestartShort();

        // The next room, begun on the door's first update, is made ready a step an update while the door waits and fades.
        if (_stage.Current is WaitingForSounds or FadingOut)
            _playing.PrepareMore();
        _stage.Step();
        return _next;
    }

    /// <summary>
    /// Takes one step of a fade: its first step shows what it starts from, each later one moves one more part, and
    /// the step after its last ends it. When it ends is by the count every fade of the cartridge shares
    /// (<see cref="SharedFadeCount"/>); how far it shows is by its own steps.
    /// </summary>
    /// <param name="moved">How many of its parts the fade has moved by, none on its first step, for the cover to show.</param>
    /// <returns>Whether the fade ended on this update, moving nothing.</returns>
    private bool TakeFadeStep(out int moved)
    {
        moved = Math.Min(_fadeSteps, _fadeLastStep);
        if (_fadeCount.TakeStep(_fadeLastStep))
        {
            _fadeSteps = 0;
            return true;
        }

        _fadeSteps++;
        return false;
    }

    /// <summary>
    /// Whether VARIA's fast doors (#3025) hold: the view squared two pixels an update and the scroll taken twice as
    /// fast. The fades, the door's own opening and closing and the room's load are as they are.
    /// </summary>
    private bool FastDoors => Game.Settings.CartridgePlay.Allows(Session, FastDoorsSet);

    /// <summary>VARIA's fast doors (#3025): a door's view squared and its scroll taken twice as fast. Off by default.</summary>
    [Configuration("Gameplay:FastDoors", Key = "PlaySettings:FastDoors", Order = 50, Group = "menu_group_quality_of_life", ChangesPlay = true)]
    [Configuration("Pace:FastDoors", Layout = "Modern", Order = 10, Group = "menu_group_rooms")]
    private partial bool FastDoorsSet { get; }

    /// <summary>
    /// Whether the scroll's step is taken twice an update: by VARIA's fast doors, over the cartridge's own pace alone.
    /// VARIA's patch doubles the cartridge's scroll of four pixels; a passage given a pace of its own keeps that pace,
    /// so the two never make together a scroll neither makes.
    /// </summary>
    private bool DoublesScroll => FastDoors && _viewStep == _pace.CartridgeViewStep;
}
