using Engine.Configuration;
using Game.Settings;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Menus;
using Godot;

namespace Game.Cinematics;

/// <summary>
/// The ending. The gunship climbs out through Zebes's clouds; the planet cracks, glows and blows apart; the gunship
/// flies out of the blast and away, and the mission's result and clear time are typed over it. The credits roll.
/// Then, among shooting stars, Samus is seen waiting, shows herself as the clear time has earned, leaps and fires at
/// the screen; her emblem comes together, the share of items found is typed, and she signs off.
/// Shoot or start held through the credits skips them, as the opening's hold skips it (#4618), to the waiting that
/// follows them; start on the last screen leaves for the title, the game's save made at her ship, its game completed
/// (#4619). Neither is the cartridge's.
/// After Ridley is killed aboard Ceres it begins at the credits (<see cref="StartsAtCredits"/>).
/// </summary>
/// <remarks>
/// This file is its order of events, its floor and the things it shows; its others are the escape from the planet, the
/// credits and waiting, Samus's reward and sign-off, and what follows it in the game. Its data names the timelines of what it shows, its
/// pictures, and the names of its words.
/// </remarks>
public partial class Ending : Cinematic, Engine.Core.ITakes<Schemes.SamusSchemes>
{
    /// <summary>The session's control schemes, handed as this is made.</summary>
    private Schemes.SamusSchemes _schemes = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Schemes.SamusSchemes>.Take(Schemes.SamusSchemes service) => _schemes = service;

    /// <summary>The data file of what it shows.</summary>
    public string DataFile { get; set; } = "cinematics/ending.json";

    /// <summary>The time the game was cleared in, which the reward goes by: the time played, or the one the player has set.</summary>
    public TimeSpan ClearTime { get; set; }

    /// <summary>
    /// The time the clear time shows in its place, to the second (ACCURATE TIME, #3035); none to show that. The reward
    /// still goes by that.
    /// </summary>
    public TimeSpan? ShownTime { get; set; }

    /// <summary>How many of the hundred things to find were found.</summary>
    public int ItemsFound { get; set; }

    /// <summary>Whether the animals were let out during the escape.</summary>
    public bool AnimalsEscaped { get; set; }

    /// <summary>Whether it begins at the credits, with nothing of Zebes's end before them: after Ridley was killed aboard Ceres (#5052).</summary>
    public bool StartsAtCredits { get; set; }

    /// <summary>The ending of <paramref name="session"/>'s game, telling of it what it has come to now; from its credits on where <paramref name="startsAtCredits"/> says.</summary>
    /// <param name="session">The session whose game is over: its settings, its time played, what its player carries and what happened in it.</param>
    /// <param name="startsAtCredits">Whether nothing of Zebes's end is seen before the credits.</param>
    public static Ending Of(GameSession session, bool startsAtCredits = false)
    {
        ArgumentNullException.ThrowIfNull(session);
        // The settings may give the ending a clear time of their own; the time played is not changed.
        var settings = new PlayerSettings(session.Configuration);
        int? setTime = settings.EndingTime;
        return new Ending
        {
            ClearTime = setTime is { } minutes ? TimeSpan.FromMinutes(minutes) : Figures.Played(session),
            // ACCURATE TIME shows every update the game was under way, to the second, at sixty updates a second.
            ShownTime = setTime is null && settings.AccurateTime
                ? TimeSpan.FromSeconds(session.Progress.GameUpdates / 60) : null,
            ItemsFound = CountItems(session.Player.Inventory),
            AnimalsEscaped = session.Progress.Has(StoryEvents.AnimalsEscaped),
            StartsAtCredits = startsAtCredits,
        };
    }

    /// <summary>The parts of the ending, in order: which file plays each goes by where it lies among them.</summary>
    private enum Phase
    {
        /// <summary>The updates before anything is set up.</summary>
        Setup,

        /// <summary>The first clouds are set up behind the black, until their music has come.</summary>
        WaitingForEscapeMusic,

        /// <summary>The screen fades in on the clouds at the sides.</summary>
        FadingInSideClouds,

        /// <summary>The gunship climbs between them, the view drawing back.</summary>
        SideClouds,

        /// <summary>The screen fades out on them.</summary>
        FadingOutSideClouds,

        /// <summary>The screen fades in on the clouds above and below.</summary>
        FadingInTopAndBottomClouds,

        /// <summary>The gunship climbs between those.</summary>
        TopAndBottomClouds,

        /// <summary>The screen fades out on them.</summary>
        FadingOutTopAndBottomClouds,

        /// <summary>The screen fades in on the planet from space, which comes in over what lay behind it meanwhile.</summary>
        FadingInExplosion,

        /// <summary>The planet goes on coming in, with the screen fully lit.</summary>
        ExplosionCrossfade,

        /// <summary>The planet is seen whole for a moment.</summary>
        ExplosionHold,

        /// <summary>The planet blows apart, until its timelines say that is over.</summary>
        ExplosionAnimation,

        /// <summary>The screen is white, for a while before the credits' music is asked for.</summary>
        WaitingForCreditsMusic,

        /// <summary>The credits' music is waited for.</summary>
        WaitingForCreditsMusicToCome,

        /// <summary>The gunship comes spinning out of the white, fast and shaking.</summary>
        PlanetEscapeFast,

        /// <summary>It slows, still turning.</summary>
        PlanetEscapeSlow,

        /// <summary>It flies by, gathering speed.</summary>
        PlanetEscapeAccelerating,

        /// <summary>The mission's result and clear time are typed over it.</summary>
        CompletionText,

        /// <summary>The screen fades out on them.</summary>
        FadingOutToCredits,

        /// <summary>The credits roll.</summary>
        Credits,

        /// <summary>The screen stays dark after them.</summary>
        PostCreditsBlank,

        /// <summary>The screen comes up on the shooting stars.</summary>
        PostCreditsFadeIn,

        /// <summary>The backdrop Samus waits against comes in over the stars.</summary>
        ShootingStars,

        /// <summary>Samus is seen as a wavering glow over the backdrop.</summary>
        WaitingBackdrop,

        /// <summary>The result's panel is shown alone.</summary>
        WaitingSamus,

        /// <summary>Samus is revealed as she waits, the copyright shown half way.</summary>
        RewardReveal,

        /// <summary>She makes her gesture.</summary>
        Gesture,

        /// <summary>She leaps, falls back and lands, until she fires.</summary>
        Jump,

        /// <summary>Her shot comes at the view.</summary>
        Shot,

        /// <summary>The white it leaves clears.</summary>
        WhiteFlash,

        /// <summary>Her emblem comes together.</summary>
        Logo,

        /// <summary>The share of items found is typed and held.</summary>
        ItemPercentage,

        /// <summary>It moves down the screen.</summary>
        ItemPercentageDrop,

        /// <summary>Her sign-off is typed, and stays until start is pressed.</summary>
        FinalMessage,
    }

    /// <summary>The ways the things the ending shows move, and when they go.</summary>
    private enum Motion
    {
        /// <summary>It stays where it is.</summary>
        Still,

        /// <summary>A cloud at the right side: it hangs until the view has drawn back, then slides left and up.</summary>
        SideCloudFromRight,

        /// <summary>A cloud at the left side: the same, right and down.</summary>
        SideCloudFromLeft,

        /// <summary>A cloud above: it hangs until the view is found near enough, as it is when these clouds are set up, and then moves down.</summary>
        CloudDown,

        /// <summary>A cloud below: the same, up.</summary>
        CloudUp,

        /// <summary>Something that lies over the planet: it stays still, and is gone once the planet is.</summary>
        ExplosionLayer,

        /// <summary>The stars seen past the blast: they drift by as the gunship flies away, and go as the result is typed.</summary>
        FlyawayStars,

        /// <summary>The afterglow of the blast: it stays still, and goes as the result is typed.</summary>
        FinaleExit,

        /// <summary>The animals' pod: it flies off to the right, and is gone past the screen's edge.</summary>
        AnimalPod,
    }

    /// <summary>One thing the ending shows, with the way it moves.</summary>
    /// <param name="role">What it is in the ending, by which it is found again; several things may have one role.</param>
    /// <param name="sprite">What shows it.</param>
    /// <param name="motion">The way it moves.</param>
    private sealed class Actor(string role, CinematicSprite sprite, Motion motion)
    {
        /// <summary>What it is in the ending.</summary>
        public string Role => role;

        /// <summary>What shows it, whose place is where it is.</summary>
        public CinematicSprite Sprite => sprite;

        /// <summary>The way it moves.</summary>
        public Motion Motion => motion;

        /// <summary>Whether what it waited for before it moves has come: for a cloud, the view far or near enough; for the stars, the end of the blast.</summary>
        public bool Released { get; set; }

        /// <summary>Whether the stars have begun to drift.</summary>
        public bool Moving { get; set; }

        /// <summary>How fast the stars drift right, a little slower each update.</summary>
        public Pixels Speed { get; set; }

        /// <summary>
        /// The colours it is loaded with, kept under their source, for a thing pictured in its sheet's own colours: shown
        /// once it shows its first picture, then left to whatever changes its colours after.
        /// </summary>
        public (ColourChange Colours, string Source)? LoadedColours { get; set; }

        /// <summary>A colour effect it plays on itself, a step each update it plays, for as long as it is there; none until given one.</summary>
        public ColourSteps? Colours { get; set; }
    }

    /// <summary>How many updates the set-up waits out before the update that sets the clouds up.</summary>
    private const int SetupWaits = 9;

    /// <summary>How many turns of the music's queue each of its pieces of music waits once at its front.</summary>
    private const int MusicWait = 14;

    /// <summary>How many updates a quick fade of the whole screen takes, and how many steps it goes in.</summary>
    private const int FadeUpdates = 30, FadeLevels = 15;

    /// <summary>How many steps a wash of white over the whole screen clears in: the cartridge's thirty-one levels of added white.</summary>
    private const int WashLevels = 31;

    /// <summary>The points of the floor that stay put as it turns: among the clouds and over the planet, and behind the gunship.</summary>
    private static readonly Vector2 AtmosphereCentre = new(128, 128), GunshipCentre = new(56, 24);

    /// <summary>How the gunship is shaken from side to side as it leaves fast, and then slowly.</summary>
    private static readonly double[] FastShake = [0.5, 0.5, 0.5, 0.5, -0.5, -0.5, 0.5, 0.5, 0.5, 0.5, -0.5, -0.5, 0.5, 0.5, -0.5, -0.5];

    /// <summary>How far the slow shake moves the gunship each update, in pixels of the floor, taken round and round.</summary>
    private static readonly double[] SlowShake = [1, 1, 1, -1, -1, 1, 1, -1];

    /// <summary>The things put up, in the order they play.</summary>
    private readonly List<Actor> _actors = [];

    /// <summary>What its data file gives it; null until it begins.</summary>
    private EndingData? _data;

    /// <summary>The timelines of what it shows, by the names its data gives them.</summary>
    private TimelineSet _timelines = TimelineSet.None;

    /// <summary>The part of the ending it is in.</summary>
    private Phase _phase;

    /// <summary>How many more updates that part, or the step of it that is under way, lasts.</summary>
    private int _wait;

    /// <summary>How many of the set-up's updates have been waited out.</summary>
    private int _setupWaited;

    /// <summary>What the sounds do as this update closes: nothing on one that finishes a wait of the set-up's.</summary>
    private ClosingSoundWork _closing = ClosingSoundWork.Usual;

    /// <summary>How many updates have been played since the set-up, by which some steps come every second or fourth.</summary>
    private int _frame;

    /// <summary>The fade of the whole screen to and from black; null until it begins.</summary>
    private ScreenFade? _fade;

    /// <summary>The wash of white over the whole screen; null until it begins.</summary>
    private ScreenFade? _white;

    /// <summary>The circle that fills as shoot or start is held to skip the credits.</summary>
    private HoldToSkip? _skip;

    /// <summary>How many updates in a row shoot or start is held to end the credits' roll: five seconds.</summary>
    private const int SkipHeldUpdates = 300;

    /// <summary>What holds everything it shows but the washes and the hold's circle; null until it begins.</summary>
    private CanvasLayer? _picture;

    /// <summary>The plain colour behind everything: black, or the colour of space as the planet blows apart; null until it begins.</summary>
    private ColorRect? _backdrop;

    /// <summary>The floor that turns and draws near or away: the clouds, the planet, the gunship and then her shot; null until it begins.</summary>
    private TurningFloor? _floor;

    /// <summary>What holds the things put up; null until it begins.</summary>
    private Node2D? _sprites;

    /// <summary>
    /// The things put up that are drawn in front of the floor wherever it shows, as the cartridge's highest-priority sprites
    /// are drawn over its mode 7 picture: the clear time's figures in front of the departing gunship.
    /// </summary>
    private Node2D? _spritesOverFloor;

    /// <summary>Where the things put up are drawn among the picture's parts, over the floor and the blast's picture, unless a floor is in front of them.</summary>
    private int _spritesPlace;

    /// <summary>The picture of the planet's blast; null until the ending begins, and unseen until the blast.</summary>
    private ActorVisual? _explosionPicture;

    /// <summary>The blast's glow, added over its picture; null until the ending begins.</summary>
    private ActorVisual? _explosionGlow;

    /// <summary>The lines of the mission's result, by the names of their words, each unseen until it is typed.</summary>
    private readonly Dictionary<string, PixelText> _resultTexts = [];

    /// <summary>The figures of the clear time; null until the ending begins.</summary>
    private PixelText? _clearTime;

    /// <summary>The corner of the view on the floor, across and down, in pixels.</summary>
    private double _floorX, _floorY;

    /// <summary>How far off the floor is seen: how many 256ths of a pixel of it each pixel of the screen shows, so that less is nearer.</summary>
    private int _floorSize = 256;

    /// <summary>How far the floor is turned, in 256ths of a turn, counted on without end either way.</summary>
    private int _floorAngle;

    /// <summary>The point of the floor's view that stays put as it turns.</summary>
    private Vector2 _floorCentre = AtmosphereCentre;

    /// <summary>How many updates the planet has been coming in for.</summary>
    private int _crossfade;

    /// <summary>The number of the shake's step the gunship takes next.</summary>
    private int _shake;

    /// <summary>Whether the gunship is shaken slowly, or fast.</summary>
    private bool _slowShake;

    /// <summary>How fast the view moves across the floor as the gunship flies by, in pixels an update: right at first, and then left.</summary>
    private double _planetSpeed;

    /// <summary>How many more updates the white the blast left is held before it clears.</summary>
    private int _whiteHold;

    /// <summary>The name of the result's line being typed.</summary>
    private string _typing = "";

    /// <summary>How many characters of the line being typed are shown, the result's or her last words'.</summary>
    private int _typed;

    /// <summary>How many more updates until its next letter.</summary>
    private int _typeWait;

    /// <summary>How many figures of the clear time are shown.</summary>
    private int _digitsShown;

    /// <summary>The steps of white the wash over the screen has left, how many updates each takes, and how many until the next.</summary>
    private int _washLeft, _washPace, _washWait;

    /// <inheritdoc/>
    public override bool GivesMusicItsTurn => !WaitsOutDisplayFrame;

    /// <inheritdoc/>
    public override ClosingSoundWork SoundWorkAtClose => _closing;

    /// <summary>
    /// Whether the update finishes a wait of the set-up for a frame of the display, as every update of the old set-up
    /// after its first does, the one that sets the clouds up included: such an update gives the music and the sounds no turn.
    /// </summary>
    private bool WaitsOutDisplayFrame => _phase == Phase.Setup && _setupWaited > 0;

    /// <inheritdoc/>
    protected override void Enter()
    {
        _data = Session.Content.Data<EndingData>(DataFile);
        EndingData read = _data;
        _timelines = ContentLibrary.Made(DataFile, () => TimelineSet.From(DataFile, read.Timelines));
        _picture = new ScreenLayer { Name = "Picture", Layer = 1 };
        AddChild(_picture);
        _backdrop = new ScreenCover { Name = "Backdrop", Color = Colors.Black };
        _picture.AddChild(_backdrop);
        _floor = new TurningFloor { Name = "Floor", Visible = false };
        _picture.AddChild(_floor);
        _explosionPicture = new ActorVisual { Name = "Explosion", Visible = false };
        _picture.AddChild(_explosionPicture);
        _explosionPicture.Bind(Session.Content);
        _sprites = new Node2D { Name = "Sprites" };
        _picture.AddChild(_sprites);
        _spritesPlace = _sprites.GetIndex();
        _spritesOverFloor = new Node2D { Name = "SpritesOverFloor" };
        _picture.AddChild(_spritesOverFloor);
        _explosionGlow = new ActorVisual
        {
            Name = "Glow", Visible = false, Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add },
        };
        // The blast's glow is drawn with its picture, added over it, and over all beneath it where the blast shows it so.
        _explosionPicture.AddChild(_explosionGlow);
        _explosionGlow.Bind(Session.Content);
        foreach ((string words, PlacedFontData line) in _data.ResultTexts)
        {
            var text = new PixelText
            {
                Name = words, Font = LetterFont.Read(Session.Content, line.Font), Position = new Vector2(line.X, line.Y),
                Text = Session.Text.Get(words), VisibleCharacters = 0, Visible = false,
            };
            _picture.AddChild(text);
            _resultTexts[words] = text;
        }

        ClearTimeFiguresData figures = _data.ClearTimeFigures;
        if (figures.PutUp.Any(static together => together < 1))
            throw new ContentException(DataFile, "puts up fewer than one of the clear time's figures at a step.");
        _clearTime = new PixelText
        {
            Name = "ClearTime", Font = LetterFont.Read(Session.Content, figures.Font), Position = new Vector2(figures.X, figures.Y),
            VisibleCharacters = 0, Visible = false,
        };
        _picture.AddChild(_clearTime);
        _white = new ScreenFade { Name = "White", Layer = 3, Colour = Colors.White };
        AddChild(_white);
        _fade = new ScreenFade { Name = "Fade", Layer = 5, Levels = FadeLevels };
        AddChild(_fade);
        _fade.FadeOut(1);
        _fade.Step();

        // The hold to skip's circle lies over everything, the fade's black included.
        var skipLayer = new ScreenLayer { Name = "Skip", Layer = 6 };
        AddChild(skipLayer);
        _skip = new HoldToSkip { Name = "HoldToSkip", Visible = false, HeldUpdates = SkipHeldUpdates };
        skipLayer.AddChild(_skip);
        (_phase, _setupWaited) = (Phase.Setup, 0);
    }

    /// <inheritdoc/>
    protected override bool Play(int elapsed)
    {
        // Every update of the old credits draws a random number first, but for one that finishes a wait for a frame of
        // the display.
        if (!WaitsOutDisplayFrame)
            Session.OpenUpdate();

        // Start on the last screen leaves for the title, the game saved at her ship (#4619).
        if (_phase == Phase.FinalMessage && Input.WasPressed(Engine.Input.GameAction.Pause))
        {
            SaveAtShip();
            return true;
        }

        _closing = WaitsOutDisplayFrame ? ClosingSoundWork.None : ClosingSoundWork.Usual;
        if (_phase == Phase.Setup)
        {
            // The old set-up waits out nine updates and sets the clouds up on the tenth.
            if (_setupWaited < SetupWaits)
            {
                _setupWaited++;
                return false;
            }

            // The update that sets the clouds up goes on, as the old ending's does, and counts as one of its updates.
            if (StartsAtCredits)
            {
                RequestCreditsMusic();
            }
            else
            {
                SetUpSideClouds();
                Session.Sounds.RequestMusic("");
                Compatibility.CartridgeSounds.Of(Session).AskMusicSet(Game.Data.MusicSets.ZebesExplosion);
                Session.Sounds.RequestMusic(Music.ZebesExplosion, MusicWait);
                _phase = Phase.WaitingForEscapeMusic;
            }
        }
        else if (_phase < Phase.Credits)
            StepEscape();
        else if (_phase < Phase.Gesture)
            StepCreditsAndWaiting();
        else
            StepReward();
        if (_phase >= Phase.PostCreditsBlank)
            StepShootingStars();
        _frame++;
        ShowFloor();
        return false;
    }

    /// <inheritdoc/>
    protected override GameMode Next() => AfterEnding();

    /// <summary>What follows the ending, which each build gives.</summary>
    private partial GameMode AfterEnding();

    /// <summary>
    /// Makes the game's save as though she had saved in her gunship and the game were completed (#4619): its last save,
    /// from before Mother Brain was beaten, so she can be fought again from it, resumed in the gunship, everything she
    /// carries refilled as the gunship refills it, that it was saved there remembered as a save there remembers it, and
    /// the game's completion recorded.
    /// </summary>
    private void SaveAtShip()
    {
        SaveData saved = Session.Saves.Read(Session.Slot);
        saved.Room = Gunship.Room;
        saved.EntryPoint = Gunship.EntryPoint;
        foreach ((string amount, int most) in saved.Capacities)
            saved.Amounts[amount] = most;
        saved.Facts = [.. saved.Facts.Union([SaveData.SavedAtFact(Gunship.EntryPoint), StoryEvents.GameCompleted]).Order(StringComparer.Ordinal)];
        Session.Saves.Write(Session.Slot, saved);
    }

    /// <summary>Whether shoot or start is held to skip: never under TAS SYNC or in a movie, where the ending plays through as on the cartridge.</summary>
    private bool HoldsToSkip() =>
        !Settings.CartridgePlay.HoldsThroughout(Session)
        && (_schemes.Armed(Session).HoldsShot(Input) || Input.IsHeld(Engine.Input.GameAction.Pause));

    /// <summary>
    /// Puts up something the data has a timeline for, at a place, with the way it moves: behind every other thing put up,
    /// as the old game's later actors are drawn behind its earlier ones (#4296), the planet in front of its lava, its glow
    /// and the stars. Over the floor (<paramref name="overFloor"/>) it is drawn in front of the floor even where the others
    /// pass behind it.
    /// </summary>
    /// <param name="role">What it is in the ending, by which it is found again.</param>
    /// <param name="timeline">The name of its timeline.</param>
    /// <param name="x">How far across the standard screen it starts, in pixels; it may be beyond an edge.</param>
    /// <param name="y">How far down the standard screen it starts, in pixels.</param>
    /// <param name="motion">The way it moves.</param>
    /// <param name="shownBeyond">The sides of the standard screen a wider display shows it again beyond.</param>
    /// <param name="turnsOverBeyond">Whether it is mirrored there.</param>
    /// <param name="overFloor">Whether it is in front of the floor whatever the others are.</param>
    /// <returns>The thing, which plays last of those put up.</returns>
    private Actor Spawn(string role, string timeline, int x, int y, Motion motion, SidesBeyond shownBeyond = SidesBeyond.None,
        bool turnsOverBeyond = false, bool overFloor = false)
    {
        CinematicSprite sprite = CinematicSprite.Of(Session.Content, _timelines.Get(timeline), PixelPosition.FromWhole(x, y));
        sprite.Name = role;
        sprite.ShownBeyond = shownBeyond;
        sprite.TurnsOverBeyond = turnsOverBeyond;
        Node2D sprites = (overFloor ? _spritesOverFloor : _sprites) ?? throw NotEntered();
        int[] beside = _actors.Where(actor => actor.Sprite.GetParent() == sprites).Select(actor => actor.Sprite.GetIndex()).ToArray();
        int? behindAll = beside.Length > 0 ? beside.Min() : null;
        sprites.AddChild(sprite);
        if (behindAll is int place)
            sprites.MoveChild(sprite, place);
        var actor = new Actor(role, sprite, motion);
        _actors.Add(actor);
        return actor;
    }

    /// <summary>Takes away everything put up.</summary>
    private void ClearActors()
    {
        foreach (Actor actor in _actors)
            actor.Sprite.QueueFree();
        _actors.Clear();
    }

    /// <summary>
    /// Moves and plays everything on show in order, acting on the cues its timelines give. Something a cue puts up
    /// after the one playing plays later in the same update; something put in ahead of it waits for the next.
    /// </summary>
    private void StepActors()
    {
        for (int place = 0; place < _actors.Count; place++)
        {
            Actor actor = _actors[place];
            bool stays = Move(actor);
            if (stays)
            {
                foreach (string cue in actor.Sprite.Step())
                    OnCue(cue);
                if (actor.LoadedColours is { } loaded && loaded.Colours.On(actor.Sprite).Count > 0)
                {
                    loaded.Colours.ShowOn(actor.Sprite, loaded.Source);
                    actor.LoadedColours = null;
                }

                actor.Colours?.Step();

                stays = !actor.Sprite.IsOver;
            }

            place = _actors.IndexOf(actor);
            if (place < 0)
                throw new InvalidOperationException($"The ending's {actor.Role} was taken off the stage by its own update.");
            if (stays)
                continue;
            _actors.RemoveAt(place--);
            actor.Sprite.QueueFree();
        }
    }

    /// <summary>Moves one thing by its way of moving, and returns whether it is still there.</summary>
    /// <param name="actor">The thing, whose way of moving also says when it goes.</param>
    private bool Move(Actor actor)
    {
        CinematicSprite sprite = actor.Sprite;
        switch (actor.Motion)
        {
            case Motion.Still:
                return true;

            case Motion.SideCloudFromRight:
            case Motion.SideCloudFromLeft:
                // The clouds at the sides hang until the view has drawn back far enough, then slide past.
                if (!actor.Released)
                {
                    actor.Released = _floorSize >= 96;
                    return true;
                }

                sprite.Place += actor.Motion == Motion.SideCloudFromRight ? PixelOffset.FromWhole(-1, -2) : PixelOffset.FromWhole(1, 2);
                return true;

            case Motion.CloudDown:
            case Motion.CloudUp:
                if (!actor.Released)
                {
                    actor.Released = _floorSize < 176;
                    return true;
                }

                sprite.Place += PixelOffset.FromWhole(0, actor.Motion == Motion.CloudDown ? 1 : -1);
                return true;

            case Motion.ExplosionLayer:
                // What lies over the planet goes when the planet does.
                return _actors.Any(other => other.Role == "exploding_planet");

            case Motion.FlyawayStars:
                if (_phase == Phase.CompletionText)
                    return false;
                if (actor.Released && !actor.Moving && _phase == Phase.PlanetEscapeFast)
                    (actor.Moving, actor.Speed) = (true, Pixels.FromNumber(0.25));
                else if (actor.Moving)
                {
                    actor.Speed -= Pixels.FromNumber(1.0 / 2048);
                    sprite.Place = new PixelPosition(sprite.Place.X + actor.Speed, sprite.Place.Y);
                }

                return true;

            case Motion.FinaleExit:
                return _phase != Phase.CompletionText;

            case Motion.AnimalPod:
                sprite.Place = new PixelPosition(sprite.Place.X + Pixels.FromWhole(1), sprite.Place.Y + Pixels.FromNumber(1.0 / 512));
                return sprite.Place.X.Whole < 272;

            default:
                throw new InvalidOperationException($"The ending has no way of moving named {actor.Motion}.");
        }
    }

    /// <summary>
    /// Shows the floor's picture for a shot, level and at its own size until it is set otherwise, repeated beyond its
    /// edges or with nothing beyond them as <paramref name="repeats"/> says, and its colour added again over itself and
    /// all in front of it where <paramref name="addsOverFront"/> says, as the old game's escape through the clouds has it.
    /// The things put up are drawn in front of the floor, or behind it where <paramref name="inFrontOfThings"/> says, as the
    /// old game's flight away draws its actors behind the gunship.
    /// </summary>
    /// <param name="file">The picture's path in the assets tree.</param>
    /// <param name="centre">The point of the view that stays put as the floor turns.</param>
    /// <param name="repeats">Whether the picture goes on, over and over, beyond its edges.</param>
    /// <param name="addsOverFront">Whether its colour is added again over itself and all in front of it.</param>
    /// <param name="inFrontOfThings">Whether it is drawn in front of the things put up.</param>
    private void ShowFloorPicture(string file, Vector2 centre, bool repeats, bool addsOverFront = false, bool inFrontOfThings = false)
    {
        TurningFloor floor = _floor ?? throw NotEntered();
        Node2D sprites = _sprites ?? throw NotEntered();
        CanvasLayer picture = _picture ?? throw NotEntered();
        if (!inFrontOfThings)
            picture.MoveChild(sprites, _spritesPlace);
        else if (sprites.GetIndex() > floor.GetIndex())
            picture.MoveChild(sprites, floor.GetIndex());
        TakeBackFloorColours();
        floor.Picture = file;
        floor.Repeats = repeats;
        floor.AddsOverFront = addsOverFront;
        floor.Setup(Session.Content, new Vector2I(256, 224));
        floor.Visible = true;
        _floorCentre = centre;
    }

    /// <summary>Shows the floor as the view now has it. At its very nearest one point of it fills the screen.</summary>
    private void ShowFloor()
    {
        (_floor ?? throw NotEntered()).TurnIn256ths(_floorAngle, _floorSize, _floorCentre, _floorX, _floorY);
    }

    /// <summary>Puts the floor where a shot begins with it.</summary>
    /// <param name="x">How far across it the view's corner is, in whole pixels.</param>
    /// <param name="y">How far down it the view's corner is, in pixels.</param>
    /// <param name="size">How far off it is seen, in 256ths of a pixel of it for each pixel of the screen.</param>
    /// <param name="angle">How far it is turned, in 256ths of a turn.</param>
    private void SetFloor(double x, double y, int size, int angle)
    {
        // Setting the floor's place keeps the part of a pixel it had across.
        _floorX = x + (_floorX - Math.Floor(_floorX));
        (_floorY, _floorSize, _floorAngle) = (y, size, angle);
    }

    /// <summary>Washes the screen fully white; it clears a step on the first update it is stepped and every <paramref name="pace"/> updates after.</summary>
    /// <param name="pace">How many updates each step of its clearing takes.</param>
    private void BeginWhiteWash(int pace)
    {
        (_washLeft, _washPace, _washWait) = (WashLevels, pace, 1);
        (_white ?? throw NotEntered()).Cover(WashLevels, WashLevels);
    }

    /// <summary>Plays one update of the wash of white, which stays clear once it has cleared.</summary>
    private void StepWhiteWash()
    {
        if (_washLeft == 0 || --_washWait > 0)
            return;
        (_washLeft, _washWait) = (_washLeft - 1, _washPace);
        (_white ?? throw NotEntered()).Cover(_washLeft, WashLevels);
    }

    /// <summary>The fade of the whole screen, once the ending has begun.</summary>
    private ScreenFade Fade() => _fade ?? throw NotEntered();

    /// <summary>What its data file gives it, once it has begun.</summary>
    private EndingData Data() => _data ?? throw NotEntered();

    /// <summary>The error of asking for any part of it before it has begun, or before that part is set up.</summary>
    private static InvalidOperationException NotEntered() => new("The ending has not begun.");

    /// <summary>
    /// How many of the hundred things to find an inventory holds: each tank and expansion, and each piece of
    /// equipment and beam that is found rather than given.
    /// </summary>
    /// <param name="inventory">What the player carries, its tanks and expansions counted by how much of each amount it can hold.</param>
    public static int CountItems(Engine.Actors.Inventory inventory)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        return CountItems(inventory.Capacity, inventory.Owns);
    }

    /// <summary>As <see cref="CountItems(Engine.Actors.Inventory)"/>, of what <paramref name="capacity"/> and <paramref name="owns"/> say is held, as a saved game's.</summary>
    internal static int CountItems(Func<string, int> capacity, Func<string, bool> owns)
    {
        int count = capacity(Amounts.Energy) / Hud.EnergyPerTank + capacity(Amounts.ReserveEnergy) / Hud.EnergyPerTank
            + capacity(Amounts.Missiles) / 5 + capacity(Amounts.SuperMissiles) / 5 + capacity(Amounts.PowerBombs) / 5;
        string[] found =
        [
            Equipment.VariaSuit, Equipment.SpringBall, Equipment.MorphBall, Equipment.ScrewAttack, Equipment.GravitySuit,
            Equipment.HiJumpBoots, Equipment.SpaceJump, Equipment.Bombs, Equipment.SpeedBooster, Equipment.GrappleBeam,
            Equipment.XrayScope, Equipment.WaveBeam, Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam, Equipment.ChargeBeam,
        ];
        count += found.Count(owns);
        return Math.Clamp(count, 0, 100);
    }
}
