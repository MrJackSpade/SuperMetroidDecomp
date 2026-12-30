using Engine.Configuration;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game.Cinematics;

/// <summary>
/// Ceres blowing up. The station is seen from space, blasts breaking out over it as the view draws near, until one
/// great blast takes it. If Samus got away her gunship flies out of the blast, the view cuts to Zebes, coming clear
/// out of coarse blocks, its name comes up, and the gunship flies down to it; play then goes on where she lands. If
/// she was still aboard, the blast is the end of her. If she killed Ridley aboard (#5052) there is nothing to follow him
/// to Zebes for: the blast is followed by the ending's credits.
/// </summary>
/// <remarks>
/// Its data names the timelines of what it shows ("large_asteroids", "small_asteroids", "vortex", "small_explosion",
/// "repeating_small_explosion", "large_explosion", "station_blast", "planet", "stars_upper_left", "stars_upper_right",
/// "stars_lower_left", "stars_lower_right", "title", "second_title"), where each starts ("places"), its pictures
/// ("station_floor", "explosion_floor", "approach_floor", "zebes"), how many columns of
/// stars lie beside the planet in Zebes's picture ("zebes_stars_width"), its "backdrop" colour, the "blast_sound" of the
/// station going up, and the languages its second title is shown in ("second_title_languages"). The title's
/// timeline gives the cues "fade_in", "second_title", "fade_out" and "fly".
/// The great blast that takes the station is a power bomb's, seen as one is: on each update from the one after it
/// goes off, the oval it shows ("blast_ovals", how far across, nought for none) and the colour it adds to everything
/// inside it ("blast_glows", red, green and blue in one number), the oval "blast_height_parts" high for every
/// "blast_width_parts" across; it stays where the station was on the screen as the view moves.
/// How it is staged is in a data file of its own (<see cref="CeresDestructionStagingData"/>): how long its parts last,
/// the points its floors turn about, and its blasts.
/// </remarks>
public partial class CeresDestruction : Cinematic
{
    /// <summary>The data file of what it shows.</summary>
    public string DataFile { get; set; } = "cinematics/ceres_destruction.json";

    /// <summary>Whether Samus was still aboard when the station blew up.</summary>
    public bool SamusAboard { get; set; }

    /// <summary>The room play goes on in afterwards, when she got away.</summary>
    public string LandingRoom { get; set; } = "";

    /// <summary>The entry point she arrives at there.</summary>
    public string LandingEntry { get; set; } = "";

    /// <summary>The parts of the scene, in order.</summary>
    private enum Phase
    {
        /// <summary>Nothing is set up yet, and the screen is black.</summary>
        Opening,

        /// <summary>The station is set up behind the black, until its music has come.</summary>
        WaitingForMusic,

        /// <summary>The screen fades in on the station, which drifts and draws away.</summary>
        FadingInAndDrifting,

        /// <summary>The station drifts on as blasts break out over it, until the great blast.</summary>
        ApproachingExplosion,

        /// <summary>The great blast has gone off, and the view turns as the gunship comes near out of it.</summary>
        FlyingAwayFromExplosion,

        /// <summary>The last of the blast is watched.</summary>
        HoldingAfterExplosion,

        /// <summary>The screen fades out on it; the scene ends here where nothing follows on Zebes.</summary>
        FadingOutCeres,

        /// <summary>The picture of Zebes is set up behind the black.</summary>
        SettingUpZebes,

        /// <summary>The screen fades in on Zebes, still in coarse blocks.</summary>
        FadingInZebes,

        /// <summary>The blocks get finer until Zebes is clear.</summary>
        ClearingZebes,

        /// <summary>The planet's name comes up and goes.</summary>
        ShowingTitle,

        /// <summary>The gunship shrinks away toward the planet.</summary>
        FlyingTowardZebes,

        /// <summary>The gunship turns as it goes.</summary>
        TurningTowardZebes,

        /// <summary>The gunship goes down into the planet, until it is too small to be seen.</summary>
        ClosingInOnZebes,

        /// <summary>The planet and its stars are left alone for a while.</summary>
        HoldingCloseToZebes,

        /// <summary>The planet and its stars slide up off the screen.</summary>
        SlidingAway,

        /// <summary>The scene is over.</summary>
        Finished,
    }

    /// <summary>The data file of how it is staged: how long its parts last, the points its floors turn about, and its blasts.</summary>
    private const string StagingFile = "cinematics/ceres_destruction_staging.json";

    /// <summary>How many updates pass before the station is set up.</summary>
    private int OpeningUpdates => Staging().OpeningUpdates;

    /// <summary>How many turns of the music's queue the station's piece of music waits once at its front.</summary>
    private int MusicWait => Staging().MusicWait;

    /// <summary>How many updates a fade takes.</summary>
    private int FadeUpdates => Staging().FadeUpdates;

    /// <summary>How many steps a fade goes in.</summary>
    private int FadeLevels => Staging().FadeLevels;

    /// <summary>How many updates the title of Zebes takes to fade in, and again to fade out: eight looks of three.</summary>
    private int TitleFadeUpdates => Staging().TitleFadeUpdates;

    /// <summary>How long the last blast is watched.</summary>
    private int ExplosionHoldUpdates => Staging().ExplosionHoldUpdates;

    /// <summary>How long Zebes is held close.</summary>
    private int ZebesHoldUpdates => Staging().ZebesHoldUpdates;

    /// <summary>The point of the station's floor that stays put as it turns.</summary>
    private Vector2 CeresCentre => new(Staging().CeresCentre.X, Staging().CeresCentre.Y);

    /// <summary>The point of the approach's floor that stays put as it turns.</summary>
    private Vector2 ZebesCentre => new(Staging().ZebesCentre.X, Staging().ZebesCentre.Y);

    /// <summary>How many points the great blast's oval is drawn with.</summary>
    private int BlastOvalPoints => Staging().BlastOvalPoints;

    /// <summary>How far a blast is carried each update, as the gunship flies from it.</summary>
    private PixelVelocity BlastDrift => new(Staging().BlastDrift.X, Staging().BlastDrift.Y);

    /// <summary>The first blasts over the station, each by where it goes off from the station's middle and how long it waits.</summary>
    private List<TimedBlastData> FirstBlasts => Staging().FirstBlasts;

    /// <summary>Where each of the blasts that follow, one after another, goes off.</summary>
    private List<Point> FollowingBlasts => Staging().FollowingBlasts;

    /// <summary>The last, larger blasts.</summary>
    private List<TimedBlastData> LastBlasts => Staging().LastBlasts;

    /// <summary>What drifts by about the station: the asteroids and the vortex.</summary>
    private readonly List<CinematicSprite> _spaceThings = [];

    /// <summary>The stars beyond the standard screen's sides while the station is seen; none before or after.</summary>
    private SpaceBeyond? _spaceBeyond;

    /// <summary>The blasts over the station still playing.</summary>
    private readonly List<CinematicSprite> _blasts = [];

    /// <summary>The planet and its stars: how much speed each gains an update as they slide away, and which is the last, whose going ends the scene.</summary>
    private readonly List<(CinematicSprite Sprite, Pixels Gain, bool Last)> _sliders = [];

    /// <summary>How fast each of those slides up; one not in it has yet to move.</summary>
    private readonly Dictionary<CinematicSprite, Pixels> _slideSpeeds = [];

    /// <summary>The planet's name; null before it comes up and once it has played.</summary>
    private CinematicSprite? _title;

    /// <summary>The planet's second name, in the languages that show one; null otherwise.</summary>
    private CinematicSprite? _secondTitle;

    /// <summary>The timelines of what it shows, by the names its data gives them.</summary>
    private TimelineSet _timelines = TimelineSet.None;

    /// <summary>What its data file gives it; null until it begins.</summary>
    private CeresDestructionData? _data;

    /// <summary>How it is staged, as the data file of that says; null until it begins.</summary>
    private CeresDestructionStagingData? _staging;

    /// <summary>The part of the scene it is in.</summary>
    private Phase _phase;

    /// <summary>How many more updates that part lasts, where it has a length.</summary>
    private int _wait;

    /// <summary>How many updates have passed since the station was set up, by which Zebes comes clear.</summary>
    private int _counter;

    /// <summary>The corner of the view on the floor, across and down, in pixels.</summary>
    private double _scrollX = -44, _scrollY = -112;

    /// <summary>How far off the floor is seen: how many 256ths of a pixel of it each pixel of the screen shows, so that less is nearer.</summary>
    private int _size = 256;

    /// <summary>How far the floor is turned, in 256ths of a turn.</summary>
    private int _angle;

    /// <summary>Whether the floor is the approach's, drawn over the sprites and turned about its own point.</summary>
    private bool _floorOverSprites;

    /// <summary>How wide the blocks are that Zebes is shown in, in pixels: one for clear.</summary>
    private int _blockWidth = 1;

    /// <summary>How many updates the station has been seen for, which the blasts come by.</summary>
    private int _spawnerUpdates;

    /// <summary>How many updates the fade of the planet's name has gone on for; at its length none runs.</summary>
    private int _titleFade;

    /// <summary>Whether that fade brings the name in, or takes it away.</summary>
    private bool _titleFadesIn;

    /// <summary>How many updates the great blast has shown itself on; none while there is no blast.</summary>
    private int _blastUpdate;

    /// <summary>Whether the great blast's glow is under way.</summary>
    private bool _blasting;

    /// <summary>What the sounds do as this update closes: nothing on one that finishes a wait of the opening's.</summary>
    private ClosingSoundWork _closing = ClosingSoundWork.Usual;

    /// <summary>The floor that turns and draws near or away: the station, its blast, and then the gunship; null until it begins.</summary>
    private TurningFloor? _floor;

    /// <summary>What holds every sprite of the scene; null until it begins.</summary>
    private Node2D? _sprites;

    /// <summary>
    /// The picture of Zebes that comes clear out of blocks, its stars those shown once it is clear and its planet a drawing of
    /// its own (#5565); null until it begins.
    /// </summary>
    private MosaicPicture? _zebes;

    /// <summary>The oval the great blast adds its colour in, a pixel wide each way before it is scaled; null until it begins.</summary>
    private Polygon2D? _blastGlow;

    /// <summary>The fade of the whole screen; null until it begins.</summary>
    private ScreenFade? _fade;

    /// <inheritdoc/>
    protected override void Enter()
    {
        _data = Session.Content.Data<CeresDestructionData>(DataFile);
        _staging = Session.Content.Data<CeresDestructionStagingData>(StagingFile);

        // No fade of the planet's name runs until its timeline asks for one.
        _titleFade = TitleFadeUpdates;
        CeresDestructionData read = _data;
        _timelines = ContentLibrary.Made(DataFile, () => TimelineSet.From(DataFile, read.Timelines));
        var layer = new ScreenLayer { Name = "Picture", Layer = 1 };
        AddChild(layer);
        var backdrop = new ScreenCover { Name = "Backdrop", Color = new Color(_data.Backdrop) };
        layer.AddChild(backdrop);
        _zebes = new MosaicPicture
        {
            Name = "Zebes", Centered = false, Visible = false, Texture = Session.Content.LoadTexture(_data.Zebes),
            // Space about Zebes reaches on across the wide screen, the stars beside the planet repeated beyond the
            // standard one, the planet not, as it comes clear (#4435, #4518, #4551).
            RepeatedBeyond = SidesBeyond.Left | SidesBeyond.Right, RepeatedWidth = _data.ZebesStarsWidth,
        };
        layer.AddChild(_zebes);
        _floor = new TurningFloor { Name = "Floor", Repeats = false, Visible = false };
        layer.AddChild(_floor);
        _sprites = new Node2D { Name = "Sprites" };
        layer.AddChild(_sprites);
        // The great blast adds its colour to everything inside its oval.
        var oval = new Vector2[BlastOvalPoints];
        float down = (float)_data.BlastHeightParts / _data.BlastWidthParts;
        for (int point = 0; point < oval.Length; point++)
        {
            float angle = Mathf.Tau * point / oval.Length;
            oval[point] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * down);
        }

        _blastGlow = new Polygon2D
        {
            Name = "Blast", Polygon = oval, Visible = false, Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add },
        };
        layer.AddChild(_blastGlow);
        _fade = new ScreenFade { Name = "Fade", Layer = 2, Levels = FadeLevels };
        AddChild(_fade);
        _fade.FadeOut(1);
        _fade.Step();
        _phase = Phase.Opening;
    }

    /// <inheritdoc/>
    public override bool GivesMusicItsTurn => !WaitsOutDisplayFrame;

    /// <inheritdoc/>
    public override ClosingSoundWork SoundWorkAtClose => _closing;

    /// <summary>
    /// Whether the update finishes one of the opening's waits for a frame of the display: each after the first, up to
    /// and with the one that sets the station up. Such an update gives the music and the sounds no turn.
    /// </summary>
    private bool WaitsOutDisplayFrame => Elapsed > 0 && Elapsed <= OpeningUpdates;

    /// <inheritdoc/>
    protected override bool Play(int elapsed)
    {
        // Every update of the old destruction draws a random number first, but for those that finish its opening's waits
        // for a frame of the display.
        if (!WaitsOutDisplayFrame)
            Session.OpenUpdate();
        _closing = WaitsOutDisplayFrame ? ClosingSoundWork.None : ClosingSoundWork.Usual;
        if (elapsed < OpeningUpdates)
            return false;
        if (elapsed == OpeningUpdates)
            SetUpStation();
        else
            StepPhase();

        if (_phase <= Phase.FadingOutCeres)
            StepStation();

        // The lights and the flicker take their turn after what is seen has taken its own, from the update each begins on.
        _navigationLights?.Step();
        _engineFlicker?.Step();
        _counter++;
        ShowFloor();
        return _phase == Phase.Finished;
    }

    /// <inheritdoc/>
    protected override GameMode Next()
    {
        if (SamusAboard)
            return new DeathBlackOut();
        if (RidleyKilled)
            return Ending.Of(Session, startsAtCredits: true);
        return Loading.GameLoad.OfLanding(LandingRoom, LandingEntry);
    }

    /// <summary>Whether she killed Ridley aboard.</summary>
    private bool RidleyKilled => Session.Progress.Has(StoryEvents.CeresRidleyKilled);

    /// <summary>The blinking of the station's navigation lights on the floor, from the station's setup until the planet's.</summary>
    private ColourSteps? _navigationLights;

    /// <summary>The flicker of the gunship's engine, from the planet's setup; seen once the approach's floor is shown.</summary>
    private ColourSteps? _engineFlicker;

    /// <summary>Sets the station up behind the black: its floor, its lights, what drifts about it, and its music, which is asked for.</summary>
    private void SetUpStation()
    {
        ShowFloorPicture(Data().StationFloor);
        _navigationLights = ContentLibrary.Made(DataFile, () => new ColourSteps(Data().NavigationLights, "NavigationLights"));
        _navigationLights.ShowOn(Floor());
        Spawn(_spaceThings, "large_asteroids", Pixels.FromNumber(0.25), loops: true);
        CinematicSprite far = Spawn(_spaceThings, "small_asteroids", Pixels.FromNumber(0.03125), loops: true);
        CinematicSprite vortex = Spawn(_spaceThings, "vortex", Pixels.Zero, loops: false);
        // Drawn from the farthest to the nearest (the owner's look, #4380): the vortex's sparks about the station, its
        // stars, then the small asteroids, far off and drifting slowest, then the large ones. Drawn as the cartridge
        // draws them, a spark showed as a star in front of a large asteroid.
        Sprites().MoveChild(vortex, 0);
        Sprites().MoveChild(far, 1);
        // Beyond the standard screen's sides space shows its stars alone, behind everything: the vortex turned over
        // there showed its nebula again beside the screen (#4435).
        _spaceBeyond = new SpaceBeyond { Name = "SpaceBeyond", Picture = Session.Content.LoadTexture(Data().SpaceBeyond) };
        Sprites().AddChild(_spaceBeyond);
        Sprites().MoveChild(_spaceBeyond, 0);
        Session.Sounds.RequestMusic("");
        Compatibility.CartridgeSounds.Of(Session).AskMusicSet(Game.Data.MusicSets.Ceres);
        Session.Sounds.RequestMusic(SamusAboard ? Music.CeresExplosionWithSamusAboard : Music.CeresExplosion, MusicWait);
        (_phase, _spawnerUpdates) = (Phase.WaitingForMusic, 0);
    }

    /// <summary>Moves the part of the scene it is in on by one update, the great blast's glow first.</summary>
    private void StepPhase()
    {
        StepBlastGlow();
        ScreenFade fade = Fade();
        switch (_phase)
        {
            case Phase.WaitingForMusic:
                // The station fades in once the music asked for has all been carried out.
                if (Session.Sounds.HasQueuedMusic)
                    break;
                fade.FadeIn(FadeUpdates);
                _phase = Phase.FadingInAndDrifting;
                break;

            case Phase.FadingInAndDrifting:
                Drift();
                _size++;
                fade.Step();
                if (fade.IsDone)
                    _phase = Phase.ApproachingExplosion;
                break;

            case Phase.ApproachingExplosion:
                Drift();
                if (_size < 640)
                {
                    _size++;
                    break;
                }

                _size = 768;
                BlowUpStation();
                _phase = Phase.FlyingAwayFromExplosion;
                break;

            case Phase.FlyingAwayFromExplosion:
                _scrollX += 2;
                _angle--;
                if (_size < 16)
                    (_phase, _wait) = (Phase.HoldingAfterExplosion, ExplosionHoldUpdates);
                else
                    _size -= 16;
                break;

            case Phase.HoldingAfterExplosion:
                if (--_wait > 0)
                    break;
                fade.FadeOut(FadeUpdates);
                _phase = Phase.FadingOutCeres;
                break;

            case Phase.FadingOutCeres:
                fade.Step();
                if (!fade.IsDone)
                    break;
                if (SamusAboard)
                {
                    Session.Sounds.RequestMusic("");
                    _phase = Phase.Finished;
                    break;
                }

                if (RidleyKilled)
                {
                    _phase = Phase.Finished;
                    break;
                }

                // The planet is set up on the next update, which is black throughout.
                _phase = Phase.SettingUpZebes;
                break;

            case Phase.SettingUpZebes:
                SetUpZebes();
                _phase = Phase.FadingInZebes;
                break;

            case Phase.FadingInZebes:
                StepBlocks();
                fade.Step();
                if (fade.IsDone)
                    _phase = Phase.ClearingZebes;
                break;

            case Phase.ClearingZebes:
                if (StepBlocks())
                    SetUpApproach();
                break;

            case Phase.ShowingTitle:
                StepZebes(sliding: false);
                break;

            case Phase.FlyingTowardZebes:
                _scrollX -= 0.5;
                _scrollY += 0.125;
                if (_size < 1152)
                    _size += 4;
                else
                    _phase = Phase.TurningTowardZebes;
                StepZebes(sliding: false);
                break;

            case Phase.TurningTowardZebes:
                _scrollX -= 0.5;
                _scrollY += 0.125;
                if (Math.Floor(_scrollX) < -128)
                {
                    _phase = Phase.ClosingInOnZebes;
                }
                else
                {
                    _size += 16;
                    _angle--;
                }

                StepZebes(sliding: false);
                break;

            case Phase.ClosingInOnZebes:
                _scrollX += 0.125;
                _scrollY += 0.125;
                if (_size < 8192)
                {
                    _size += 32;
                }
                else
                {
                    // The gunship has gone down into the planet: only the planet and its stars are left.
                    Floor().Visible = false;
                    (_phase, _wait) = (Phase.HoldingCloseToZebes, ZebesHoldUpdates);
                }

                StepZebes(sliding: false);
                break;

            case Phase.HoldingCloseToZebes:
                StepZebes(sliding: false);
                if (--_wait <= 0)
                    _phase = Phase.SlidingAway;
                break;

            case Phase.SlidingAway:
                StepZebes(sliding: true);
                break;

            case Phase.Finished:
                break;

            default:
                throw new InvalidOperationException($"The destruction of Ceres has no phase {_phase}.");
        }
    }

    /// <summary>The station drifts across the view.</summary>
    private void Drift()
    {
        _scrollX -= 0.25;
        _scrollY += 0.0625;
    }

    /// <summary>Plays one update of what is seen round the station: the blasts breaking out over it, and what drifts by.</summary>
    private void StepStation()
    {
        // The blasts come by the clock: a first wave, six more one after another, and a last, larger wave.
        _spawnerUpdates++;
        if (_spawnerUpdates == 129)
        {
            foreach (TimedBlastData blast in FirstBlasts)
                SpawnBlast("small_explosion", blast.X, blast.Y, blast.Delay);
        }
        else if (_spawnerUpdates > 198 && _spawnerUpdates <= 198 + 12 * FollowingBlasts.Count && (_spawnerUpdates - 198) % 12 == 0)
        {
            Point at = FollowingBlasts[(_spawnerUpdates - 198) / 12 - 1];
            SpawnBlast("repeating_small_explosion", at.X, at.Y, 1);
        }
        else if (_spawnerUpdates == 198 + 12 * FollowingBlasts.Count + 3)
        {
            foreach (TimedBlastData blast in LastBlasts)
                SpawnBlast("large_explosion", blast.X, blast.Y, blast.Delay);
        }

        foreach (List<CinematicSprite> sprites in new[] { _blasts, _spaceThings })
        {
            for (int index = sprites.Count - 1; index >= 0; index--)
            {
                CinematicSprite sprite = sprites[index];
                sprite.Step();
                if (!sprite.IsOver)
                    continue;
                sprite.QueueFree();
                sprites.RemoveAt(index);
            }
        }
    }

    /// <summary>Sets a blast off over the station, to be carried off with the drift of the view.</summary>
    /// <param name="timeline">The name of its timeline.</param>
    /// <param name="x">How far right of the station's middle it is, in pixels.</param>
    /// <param name="y">How far below the station's middle it is, in pixels.</param>
    /// <param name="delay">The update it goes off on, this one counted as the first.</param>
    private void SpawnBlast(string timeline, int x, int y, int delay)
    {
        var at = PixelPosition.FromWhole(
            (int)CeresCentre.X - (int)Math.Floor(_scrollX) + x, (int)CeresCentre.Y - (int)Math.Floor(_scrollY) + y);
        CinematicSprite blast = CinematicSprite.Of(Session.Content, _timelines.Get(timeline), at);
        blast.Velocity = BlastDrift;
        blast.Delay(delay - 1);
        Sprites().AddChild(blast);
        // Blasts, at the station, are drawn over the vortex about it and under the asteroids, which lie nearer.
        Sprites().MoveChild(blast, 1);
        _blasts.Add(blast);
    }

    /// <summary>The station goes up in one great blast.</summary>
    private void BlowUpStation()
    {
        SpawnBlast("station_blast", 0, 0, 1);
        (_blasting, _blastUpdate) = (true, 0);
        Glow().Position = new Vector2(CeresCentre.X - (float)Math.Floor(_scrollX), CeresCentre.Y - (float)Math.Floor(_scrollY));
        Session.Sounds.Request(Data().BlastSound, channel: "explosions", priority: SoundPriority.Essential);
        if (SamusAboard)
            Floor().Visible = false;
        else
            ShowFloorPicture(Data().ExplosionFloor);
    }

    /// <summary>Shows the great blast as it stands on this update, before anything else of the update; done when its glow has faded.</summary>
    private void StepBlastGlow()
    {
        if (!_blasting)
            return;
        Polygon2D glow = Glow();
        List<int> ovals = Data().BlastOvals, glows = Data().BlastGlows;
        if (_blastUpdate >= ovals.Count)
        {
            (_blasting, glow.Visible) = (false, false);
            return;
        }

        int across = ovals[_blastUpdate], colour = glows[_blastUpdate];
        _blastUpdate++;
        glow.Visible = across > 0;
        glow.Scale = new Vector2(across, across);
        glow.Color = new Color(((colour >> 16) & 255) / 255f, ((colour >> 8) & 255) / 255f, (colour & 255) / 255f);
    }

    /// <summary>Clears the station and all about it away behind the black, and puts the picture of Zebes up in coarse blocks, to fade in.</summary>
    private void SetUpZebes()
    {
        foreach (CinematicSprite sprite in _spaceThings.Concat(_blasts))
            sprite.QueueFree();
        _spaceBeyond?.QueueFree();
        _spaceBeyond = null;
        _spaceThings.Clear();
        _blasts.Clear();
        (_blasting, Glow().Visible) = (false, false);
        Floor().Visible = false;
        (_scrollX, _scrollY, _angle, _size) = (0, 0, 0, 256);
        // The station's lights end here, and the gunship's engine begins to flicker; it is seen on the approach's floor.
        _navigationLights?.Stop();
        _navigationLights = null;
        _engineFlicker = ContentLibrary.Made(DataFile, () => new ColourSteps(Data().EngineFlicker, "EngineFlicker"));
        MosaicPicture zebes = _zebes ?? throw NotEntered();
        zebes.Visible = true;
        _blockWidth = 9;
        zebes.BlockWidth = _blockWidth;
        Fade().FadeIn(FadeUpdates);
    }

    /// <summary>Makes Zebes a little clearer every fourth update, and returns whether it has come clear.</summary>
    private bool StepBlocks()
    {
        if (_counter % 4 != 0)
            return false;
        _blockWidth = _blockWidth == 1 ? 16 : _blockWidth - 1;
        (_zebes ?? throw NotEntered()).BlockWidth = _blockWidth;
        return _blockWidth == 1;
    }

    /// <summary>The picture of Zebes gives way to the planet, its stars, its name and the gunship.</summary>
    private void SetUpApproach()
    {
        (_zebes ?? throw NotEntered()).Visible = false;
        _scrollX = 128 + (_scrollX - Math.Floor(_scrollX));
        _scrollY = -104 + (_scrollY - Math.Floor(_scrollY));
        (_angle, _size) = (32, 256);
        ShowFloorPicture(Data().ApproachFloor);

        // The gunship waits past the standard screen's left edge until it flies, which a wider display would show.
        Floor().Visible = false;
        (_engineFlicker ?? throw NotEntered()).ShowOn(Floor());
        _floorOverSprites = true;
        _sliders.Add((Spawn(null, "planet", Pixels.Zero, loops: false), Pixels.FromNumber(0.25), false));
        // The stars reach on across the wide screen as the standard screen's own, repeated a screen's width apart each way
        // (#4435, #4518): beyond its left side its right quarters, and beyond its right side its left quarters, so that no
        // quarter stands beside itself (#5177). Two screens' widths each way fill the widest display.
        int across = GameSession.StandardScreen.X;
        foreach (string stars in new[] { "stars_upper_left", "stars_upper_right", "stars_lower_left", "stars_lower_right" })
        {
            foreach (int screens in new[] { -2, -1, 0, 1, 2 })
            {
                CinematicSprite shown = Spawn(null, stars, Pixels.Zero, loops: false);
                shown.Place = PixelPosition.FromWhole(shown.Place.X.Whole + screens * across, shown.Place.Y.Whole);
                _sliders.Add((shown, Pixels.FromNumber(0.125), stars == "stars_lower_right" && screens == 0));
            }
        }
        _title = Spawn(null, "title", Pixels.Zero, loops: false);
        Engine.Ui.PlacedWords.Lay(_title, Data().TitleWords, Session.Content, Session.Text);
        _title.Tint(new Color(1, 1, 1, 0));
        Node floor = Floor();
        floor.GetParent().MoveChild(floor, -1);
        _phase = Phase.ShowingTitle;
    }

    /// <summary>Plays one update of what is seen round Zebes.</summary>
    /// <param name="sliding">Whether the planet and its stars slide up off the screen, or stand still.</param>
    private void StepZebes(bool sliding)
    {
        if (_title is { } title)
        {
            foreach (string cue in title.Step())
                OnTitleCue(cue);
            if (_titleFade < TitleFadeUpdates)
            {
                _titleFade++;
                float shown = (float)_titleFade / TitleFadeUpdates;
                var tint = new Color(1, 1, 1, _titleFadesIn ? shown : 1 - shown);
                title.Tint(tint);
                _secondTitle?.Tint(tint);
            }

            if (title.IsOver)
            {
                title.QueueFree();
                _title = null;
            }
        }

        if (_secondTitle is { } second)
        {
            second.Step();
            if (second.IsOver)
            {
                second.QueueFree();
                _secondTitle = null;
            }
        }

        for (int index = _sliders.Count - 1; index >= 0; index--)
        {
            (CinematicSprite sprite, Pixels gain, bool last) = _sliders[index];
            if (sliding)
            {
                // Everything slides up off the screen, faster and faster; when the last of it has gone, so has the scene.
                Pixels speed = _slideSpeeds.GetValueOrDefault(sprite) + gain;
                _slideSpeeds[sprite] = speed;
                sprite.Place = new PixelPosition(sprite.Place.X, sprite.Place.Y - speed);
                if (sprite.Place.Y.Whole < -128)
                {
                    if (last)
                    {
                        _phase = Phase.Finished;
                        return;
                    }

                    sprite.QueueFree();
                    _sliders.RemoveAt(index);
                    continue;
                }
            }

            sprite.Step();
        }
    }

    /// <summary>Acts on a cue of the planet's name: its fades, the second name, and the gunship's coming in.</summary>
    /// <param name="cue">The cue: "fade_in", "second_title", "fade_out" or "fly"; any other throws.</param>
    private void OnTitleCue(string cue)
    {
        switch (cue)
        {
            case "fade_in":
                (_titleFade, _titleFadesIn) = (0, true);
                break;
            case "second_title":
                if (!Data().SecondTitleLanguages.Contains(Game.Settings.CartridgeLanguage.Of(Session)))
                    break;
                // It shows its first look on this update, stepped once with the title.
                _secondTitle = Spawn(null, "second_title", Pixels.Zero, loops: false);
                Engine.Ui.PlacedWords.Lay(_secondTitle, Data().SecondTitleWords, Session.Content, Session.Text);
                break;
            case "fade_out":
                (_titleFade, _titleFadesIn) = (0, false);
                break;
            case "fly":
                // The gunship comes in from behind the view, huge, and shrinks away toward the planet.
                _scrollX = 62 + (_scrollX - Math.Floor(_scrollX));
                _scrollY = -112 + (_scrollY - Math.Floor(_scrollY));
                (_angle, _size) = (32, 16);
                Floor().Visible = true;
                _phase = Phase.FlyingTowardZebes;
                break;
            default:
                throw new InvalidOperationException($"The title of Zebes gives the cue \"{cue}\", which the destruction of Ceres does not know.");
        }
    }

    /// <summary>Puts up something the data names, at the place the data gives it.</summary>
    /// <param name="into">The list it is kept in, to be stepped with; null for one its caller keeps.</param>
    /// <param name="name">The name its data has both its timeline and its place under.</param>
    /// <param name="drift">How far right it drifts each update.</param>
    /// <param name="loops">Whether it comes round again, every 512 pixels across.</param>
    /// <returns>The sprite, already among those drawn.</returns>
    /// <exception cref="ContentException">The data gives no place of that name.</exception>
    private CinematicSprite Spawn(List<CinematicSprite>? into, string name, Pixels drift, bool loops)
    {
        PlaceData place = Data().Places.TryGetValue(name, out PlaceData? at) ? at : throw new ContentException(DataFile, $"gives no place \"{name}\".");
        CinematicSprite sprite = CinematicSprite.Of(Session.Content, _timelines.Get(name), PixelPosition.FromWhole(place.X, place.Y));
        sprite.Name = name;
        sprite.Velocity = new PixelVelocity(drift, Pixels.Zero);
        sprite.LoopWidth = loops ? 512 : 0;
        Sprites().AddChild(sprite);
        into?.Add(sprite);
        return sprite;
    }

    /// <summary>Shows the floor with another picture on it.</summary>
    /// <param name="picture">The picture's path in the assets tree.</param>
    private void ShowFloorPicture(string picture)
    {
        TurningFloor floor = Floor();
        floor.Picture = picture;
        floor.Setup(Session.Content, new Vector2I(256, 224));
        floor.Visible = true;
    }

    /// <summary>Shows the floor as the view now has it. At its very nearest one point of it fills the screen.</summary>
    private void ShowFloor()
    {
        Floor().TurnIn256ths(_angle, _size, _floorOverSprites ? ZebesCentre : CeresCentre, _scrollX, _scrollY);
    }

    /// <summary>What its data file gives it, once it has begun.</summary>
    private CeresDestructionData Data() => _data ?? throw NotEntered();

    /// <summary>How it is staged, once it has begun.</summary>
    private CeresDestructionStagingData Staging() => _staging ?? throw NotEntered();

    /// <summary>The fade of the whole screen, once it has begun.</summary>
    private ScreenFade Fade() => _fade ?? throw NotEntered();

    /// <summary>The floor that turns, once it has begun.</summary>
    private TurningFloor Floor() => _floor ?? throw NotEntered();

    /// <summary>What holds the sprites, once it has begun.</summary>
    private Node2D Sprites() => _sprites ?? throw NotEntered();

    /// <summary>The great blast's oval, once it has begun.</summary>
    private Polygon2D Glow() => _blastGlow ?? throw NotEntered();

    /// <summary>The error of asking for any of these before it has begun.</summary>
    private static InvalidOperationException NotEntered() => new("The destruction of Ceres has not begun.");
}
