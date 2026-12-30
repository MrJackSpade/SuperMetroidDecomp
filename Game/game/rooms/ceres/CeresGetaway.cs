using Engine.Actors.Components;
using Engine.Configuration;
using Engine.Content;
using Engine.Looks;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game.Rooms.Ceres;

/// <summary>
/// Ridley's getaway from Ceres and what follows it. Told to start as he leaves with the capsule, it shows him flying
/// off over the turning floor toward the screen, throws Samus aside as he passes (unless
/// <see cref="Decisions.RidleyGetawayLeavesSamusBe"/>), and then begins the station's self-destruct: the warning comes
/// up, the escape music starts, the words are typed out, and the countdown begins.
/// The warning stays up, flashing, for as long as the room is there. In the VISOR HUD style the warning is light on
/// Samus's visor, as the HUD is: the heading powers on as it comes up, and the words power on as they begin to be typed.
/// Where he was killed instead (<see cref="StoryEvents.CeresRidleyKilled"/>) nobody flies off, and it begins with the self-destruct.
/// </summary>
/// <remarks>
/// The floor it turns is hidden until the getaway and after it; its parts "Capsule" and "Wings" are the visuals that
/// change as he flies.
/// </remarks>
public partial class CeresGetaway : RoomSequence, IOpeningStep, Engine.Core.ITakes<Escape>, Engine.Core.ITakes<Compatibility.LeftoverStridePace>, Engine.Core.ITakes<HudStyles>
{
    /// <summary>The session's styles of the HUD, handed as this is made.</summary>
    private HudStyles _hudStyles = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<HudStyles>.Take(HudStyles service) => _hudStyles = service;

    /// <summary>The session's escape's countdown, handed as this is made.</summary>
    private Escape _escape = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Escape>.Take(Escape service) => _escape = service;

    /// <summary>The session's pace of a stride the cartridge left over, handed as this is made.</summary>
    private Compatibility.LeftoverStridePace _stridePace = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Compatibility.LeftoverStridePace>.Take(Compatibility.LeftoverStridePace service) => _stridePace = service;

    /// <summary>The floor he flies off over.</summary>
    [Export]
    public NodePath Floor { get; set; } = new();

    /// <summary>The capsule's pictures as it tumbles, in order.</summary>
    [Export]
    public Godot.Collections.Array<string> CapsulePictures { get; set; } = [];

    /// <summary>His wings' pictures as they beat, in order.</summary>
    [Export]
    public Godot.Collections.Array<string> WingPictures { get; set; } = [];

    /// <summary>
    /// The data file of what each of his wings' pictures leaves behind as it is drawn, in the order of
    /// <see cref="WingPictures"/>: under "stride_updates", the lengths of the pictures of Samus's stride at the pace
    /// the cartridge never wrote (<see cref="Compatibility.LeftoverStridePace"/>); empty for none.
    /// </summary>
    [Export(PropertyHint.File)]
    public string WingLeftoversFile { get; set; } = "";

    /// <summary>The sound of him leaving, by name.</summary>
    [Export]
    public string GetawaySound { get; set; } = "";

    /// <summary>The data file of the warning's heading: its words, placed on the screen.</summary>
    [Export(PropertyHint.File)]
    public string HeadingWords { get; set; } = "";

    /// <summary>The warning's words, by their name in the game's words.</summary>
    [Export]
    public string Message { get; set; } = "";

    /// <summary>
    /// The folder, within the assets tree, of the files that say how each warning is laid out: the "font" its words
    /// are typed in, where their first letter's cell lies ("x", "y"), how many updates each letter takes
    /// ("updates_per_letter"), how many letters at the start are followed by the next at once ("undelayed_letters"),
    /// how many letters appear for each sound ("letters_per_sound"), the sound of a letter appearing ("letter_sound"),
    /// and its "second_wordings", each under a name with the "languages" it is shown in and its "pictures", each with
    /// where it goes.
    /// </summary>
    [Export]
    public string LayoutFolder { get; set; } = "";

    /// <summary>The warning's second wording, shown beneath a moment into the typing; by its name in the warning's layout, empty for none.</summary>
    [Export]
    public string Subtitle { get; set; } = "";

    /// <summary>The things told "start" as the countdown begins: the room's shaking, say.</summary>
    [Export]
    public Godot.Collections.Array<NodePath> ToldWhenCountdownBegins { get; set; } = [];

    /// <summary>The music of the escape, by name.</summary>
    [Export]
    public string EscapeMusic { get; set; } = "";

    /// <summary>
    /// The data file of the getaway's own numbers (<see cref="CeresGetawayData"/>): how long the flight lasts, how the
    /// floor turns, shrinks and drifts through it, its colours at each size, how long the warning's heading shows alone,
    /// and the colours the heading flashes through.
    /// </summary>
    internal const string DataFile = "rooms/ceres_getaway.json";

    /// <summary>The getaway's numbers, read as it begins; null before.</summary>
    private CeresGetawayData? _data;

    /// <summary>The name the floor's colours are changed under, as its size changes.</summary>
    private const string ZoomColours = "CeresGetawayZoom";

    /// <summary>The name the heading's colours are changed under, as it flashes.</summary>
    private const string AlarmColours = "CeresGetawayAlarm";

    /// <summary>The floor's colours at each whole size it is shown at, from nearest to farthest, read with the numbers.</summary>
    private ColourChange[] _zoomColours = [];

    /// <summary>The colours the heading flashes through, in order, read with the numbers.</summary>
    private ColourChange[] _alarmColours = [];

    /// <summary>How far it has got, each stage of it a state of its own.</summary>
    private readonly StateMachine<CeresGetaway> _stage;

    /// <summary>The room, as the step of its stage is given it this update.</summary>
    private Room _station = null!;

    /// <summary>How many updates it has played, as the step of its stage is given it this update.</summary>
    private int _elapsed;

    /// <summary>Whether the step of its stage said the getaway is over.</summary>
    private bool _over;

    /// <summary>Makes it, in the first of its stages.</summary>
    public CeresGetaway()
    {
        _stage = new StateMachine<CeresGetaway>(this, new Flying());
    }

    /// <summary>How many more updates the stage it is at waits, where that stage waits a set while.</summary>
    private int _wait;

    /// <summary>How many updates of the flight have been played.</summary>
    private int _flown;

    /// <summary>How far the floor has turned, in 65536ths of a whole turn.</summary>
    private int _angle;

    /// <summary>How far the floor has drifted across and down, in its own pixels.</summary>
    private Vector2I _scroll;

    /// <summary>Which of the capsule's pictures shows, by its place among them.</summary>
    private int _capsule;

    /// <summary>Which of his wings' pictures shows, by its place among them.</summary>
    private int _wings;

    /// <summary>
    /// Which of the flash's colours the heading is in, by its place among them. It is the first before any is shown,
    /// while the heading shows its own colours: the cartridge counts on before it shows, so the first shown is the second.
    /// </summary>
    private int _alarm;

    /// <summary>The heading's lettering, whose colours the flash changes; null until the heading is written, and where there is none.</summary>
    private HeadingLettering? _heading;

    /// <summary>How many updates the words have been typed for, counted only where there is a second wording to show.</summary>
    private int _typedFor;

    /// <summary>The layer the warning is written on, over the room; null until it comes up.</summary>
    private CanvasLayer? _warning;

    // Drawn by the look of a mod's style of the HUD: the stage the warning is laid on, and the updates since its heading came
    // up; and the style it was last shown in.
    /// <summary>What the warning is written on where the HUD's style draws it by a look of its own; null where it does not.</summary>
    private HudStage? _stageOfPage;

    /// <summary>How many updates the warning has shown to that look, from the one its heading came up on.</summary>
    private int _shownFor;

    /// <summary>The HUD's style the warning was last shown in, by which a change of it is seen.</summary>
    private string _style = "";

    /// <summary>The warning's words as they are typed; null until their typing begins.</summary>
    private TypedText? _words;

    /// <summary>The second wording, out of sight until its time; null where there is none in the language read.</summary>
    private Node2D? _subtitle;

    /// <summary>
    /// What each of his wings' pictures leaves behind it, in their order: the lengths, in updates, of the pictures of
    /// Samus's stride. It is empty where no file of them is given.
    /// </summary>
    private IReadOnlyList<int[]> _wingStrideUpdates = [];

    /// <inheritdoc/>
    protected override bool Play(Room room, int elapsed)
    {
        _station = room;
        _elapsed = elapsed;
        if (elapsed == 0)
            Begin(room);
        _stage.Step();
        return _over;
    }

    /// <summary>He flies off over the turning floor.</summary>
    private sealed class Flying : State<CeresGetaway>
    {
        /// <inheritdoc/>
        public override State<CeresGetaway> Step(CeresGetaway getaway)
        {
            Room room = getaway._station;
            getaway.Fly(room);
            getaway.ShowPage();
            getaway._over = false;
            return getaway._stage.Current;
        }
    }

    /// <summary>He is gone, and the warning's layer has not come up yet.</summary>
    private sealed class BeforeWarning : State<CeresGetaway>
    {
        /// <inheritdoc/>
        public override State<CeresGetaway> Step(CeresGetaway getaway)
        {
            Room room = getaway._station;
            if (--getaway._wait > 0)
            {
                getaway.ShowPage();
                getaway._over = false;
                return getaway._stage.Current;
            }
            // The warning's layer comes up, with nothing on it yet.
            getaway._warning = new ScreenLayer { Name = "Warning", Layer = 5 };
            getaway.AddChild(getaway._warning);
            getaway._style = getaway._hudStyles.Chosen(room.Session);
            if ((getaway._stageOfPage = getaway._hudStyles.StageOf(room.Session, HudPages.EscapeWarning)) is not null)
                getaway._warning.AddChild(getaway._stageOfPage);
            getaway._wait = 8;
            getaway._stage.ChangeTo(new BeforeHeading());
            return new BeforeHeading().Step(getaway);
        }
    }

    /// <summary>The warning's layer is up, with nothing written on it yet.</summary>
    private sealed class BeforeHeading : State<CeresGetaway>
    {
        /// <inheritdoc/>
        public override State<CeresGetaway> Step(CeresGetaway getaway)
        {
            Room room = getaway._station;
            if (--getaway._wait > 0)
            {
                getaway.ShowPage();
                getaway._over = false;
                return getaway._stage.Current;
            }
            getaway.ShowHeading(room);
            getaway._shownFor = 0;
            room.Sounds.RequestMusic(getaway.EscapeMusic);
            getaway._wait = getaway.Data().HeadingHeld;
            getaway._stage.ChangeTo(new HoldingHeading());
            getaway.ShowPage();
            getaway._over = false;
            return getaway._stage.Current;
        }
    }

    /// <summary>The heading shows, flashing, and the escape's music plays.</summary>
    private sealed class HoldingHeading : State<CeresGetaway>
    {
        /// <inheritdoc/>
        public override State<CeresGetaway> Step(CeresGetaway getaway)
        {
            Room room = getaway._station;
            getaway.StepAlarm(room);
            if (--getaway._wait > 0)
            {
                getaway.ShowPage();
                getaway._over = false;
                return getaway._stage.Current;
            }
            getaway.BeginTyping(room);
            getaway._stage.ChangeTo(new Typing());
            getaway.ShowPage();
            getaway._over = false;
            return getaway._stage.Current;
        }
    }

    /// <summary>The warning's words are being typed out beneath it.</summary>
    private sealed class Typing : State<CeresGetaway>
    {
        /// <inheritdoc/>
        public override State<CeresGetaway> Step(CeresGetaway getaway)
        {
            Room room = getaway._station;
            getaway.StepAlarm(room);
            TypedText words = getaway._words ?? throw new InvalidOperationException("The warning is not being typed.");
            if (getaway._subtitle is not null && ++getaway._typedFor == 32)
                getaway._subtitle.Visible = true;
            // It is done on the update that would have typed another letter, had there been one.
            if (!words.IsOver)
                words.Step(room.Sounds);
            else
                getaway._stage.ChangeTo(new Finishing());
            getaway.ShowPage();
            getaway._over = false;
            return getaway._stage.Current;
        }
    }

    /// <summary>They are all there: the countdown begins as the next update opens.</summary>
    private sealed class Finishing : State<CeresGetaway>
    {
        /// <inheritdoc/>
        public override State<CeresGetaway> Step(CeresGetaway getaway)
        {
            // The countdown's beginning takes it on from here before it is played again.
            throw new InvalidOperationException("Ridley's getaway has no stage Finishing.");
        }
    }

    /// <summary>The countdown runs, and the warning goes on flashing for as long as the room is there.</summary>
    private sealed class Alarm : State<CeresGetaway>
    {
        /// <inheritdoc/>
        public override State<CeresGetaway> Step(CeresGetaway getaway)
        {
            getaway.StepAlarm(getaway._station);
            getaway.ShowPage();
            getaway._over = false;
            return getaway._stage.Current;
        }
    }

    /// <summary>
    /// The warning typed out, the countdown begins as the next update opens, before anything of the room takes its
    /// turn: the station is going to blow up, and the way out is open. On the cartridge it is Ridley, the first of
    /// the room's enemies, that says so, and the room's door, whose turn comes after his, sees it on that update.
    /// </summary>
    /// <param name="room">The room, whose game's progress records it and whose escape begins its countdown.</param>
    public void StepOpening(Room room)
    {
        if (_stage.Current is not Finishing)
            return;
        room.Progress.Record(StoryEvents.CeresSelfDestructStarted);
        room.Progress.Record(Bosses.Defeated(Bosses.CeresRidley));
        _escape.Begin(Escape.CeresTime);
        this.Tell(ToldWhenCountdownBegins, "start");

        _stage.ChangeTo(new Alarm());
    }

    /// <summary>
    /// Begins the getaway on its first update: his escape is recorded and the turning floor takes the place of the
    /// room's own, or, where he was killed, the station's last moments begin at once.
    /// </summary>
    /// <param name="room">The room he leaves, whose content holds the getaway's numbers and the file of what his wings leave behind.</param>
    private void Begin(Room room)
    {
        if (_data is null)
        {
            _data = room.Content.Data<CeresGetawayData>(DataFile);
            _zoomColours = [.. _data.ZoomColours.Select(ColourChange.From)];
            _alarmColours = [.. _data.AlarmColours.Select(ColourChange.From)];
        }

        room.Progress.Record(StoryEvents.CeresRidleyEscaped);
        (_flown, _angle, _scroll) = (0, 1, new Vector2I(-128, 32));
        _stage.ChangeTo(new Flying());
        (_capsule, _wings, _alarm, _typedFor) = (0, 0, 0, 0);
        (_stageOfPage, _shownFor, _heading) = (null, 0, null);
        if (room.Progress.Has(StoryEvents.CeresRidleyKilled))
        {
            BeginLastMoments();
            return;
        }

        _wingStrideUpdates = WingLeftoversFile.Length == 0
            ? []
            : [.. ReadWingLeftovers(room.Content).StrideUpdates.Select(wing => wing.ToArray())];
        if (_wingStrideUpdates.Count != 0 && _wingStrideUpdates.Count != WingPictures.Count)
            throw new InvalidOperationException($"Ridley's getaway \"{Name}\" has {WingPictures.Count} wing pictures but what {_wingStrideUpdates.Count} of them leave behind.");
        TurningFloor floor = FloorOf();
        floor.Visible = true;

        // The cartridge shows the floor in place of the room's own blocks while he flies, with the room's walls and
        // ground still round it: it lies in front of the room's tiles, behind the part of the room's picture that
        // lies in front of what stands in the room.
        floor.ZIndex = RoomDepth.BehindThings;
        if (CapsulePictures.Count > 0)
            floor.ShowPart("Capsule", CapsulePictures[0]);
        if (WingPictures.Count > 0)
            floor.ShowPart("Wings", WingPictures[0]);
        ShowFloor(floor, Data().SizeCurve[0].From);
    }

    /// <summary>He is gone: the station's last moments begin, the warning a little after.</summary>
    private void BeginLastMoments()
    {
        _wait = 7;
        _stage.ChangeTo(new BeforeWarning());
    }

    /// <summary>Plays one update of the flight, or ends it.</summary>
    /// <param name="room">The room, for its player, whom he throws aside, its sounds and its clock, which times his pictures.</param>
    private void Fly(Room room)
    {
        TurningFloor floor = FloorOf();
        if (_flown == Data().FlightUpdates)
        {
            // He is gone: the floor is put away and the station's last moments begin.
            floor.Visible = false;
            BeginLastMoments();
            return;
        }

        if (_flown == 0 && GetawaySound.Length > 0)
            room.Sounds.Request(GetawaySound, channel: "room");
        // The room is set shaking on the update of the shove, whether or not she is shoved (#5889).
        if (_flown == Data().ShoveUpdate)
            room.Shake(Data().ShoveShakeStrength, Data().ShoveShakeUpdates, ShakeWay.Both, ShakeReach.BackdropsAndThings);
        if (_flown == Data().ShoveUpdate && !room.Player.Decides(Decisions.RidleyGetawayLeavesSamusBe))
            room.Player.ChangeState(ShovedState.Of(room.Player));
        (int size, Vector2I drift) = FlightStep(Data(), _flown);
        _flown++;
        _scroll = new Vector2I(_scroll.X - drift.X, _scroll.Y + drift.Y);
        _angle += Data().TurnPerUpdate;
        ShowFloor(floor, size);

        long updates = room.Clock.Updates;
        if (updates % 4 == 0 && CapsulePictures.Count > 0)
        {
            _capsule = (_capsule + 1) % CapsulePictures.Count;
            floor.ShowPart("Capsule", CapsulePictures[_capsule]);
        }

        if (updates % 8 == 0 && WingPictures.Count > 0)
        {
            _wings = (_wings + 1) % WingPictures.Count;
            floor.ShowPart("Wings", WingPictures[_wings]);

            // The cartridge lays the wings' picture out where Samus's stride reads its unwritten pace.
            if (_wingStrideUpdates.Count != 0)
                _stridePace.TakeLeftByWings(_wingStrideUpdates[_wings]);
        }
    }

    /// <summary>The floor's size and drift on one update of the flight.</summary>
    /// <param name="data">The getaway's numbers, whose curves of size and drift are read.</param>
    /// <param name="update">Which update of the flight, from 0 and below <see cref="CeresGetawayData.FlightUpdates"/>.</param>
    /// <returns>The size, in 256ths of a floor pixel to each screen pixel, and the drift in pixels.</returns>
    private static (int Size, Vector2I Drift) FlightStep(CeresGetawayData data, int update)
    {
        int size = -1, into = update;
        foreach (CeresGetawaySizeData stretch in data.SizeCurve)
        {
            if (into < stretch.Updates)
            {
                size = stretch.From - stretch.LostEachUpdate * into;
                break;
            }

            into -= stretch.Updates;
        }

        into = update;
        foreach (CeresGetawayDriftData stretch in data.DriftCurve)
        {
            if (into < stretch.Updates)
                return (size, new Vector2I(stretch.Across, stretch.Down));
            into -= stretch.Updates;
        }

        throw new ArgumentOutOfRangeException(nameof(update), update, "The flight has no such update.");
    }

    /// <summary>
    /// Shows the floor as it is now turned and drifted, in the colours of its size: the cartridge colours the floor, and
    /// the capsule and the wings shown on it, by how many whole floor pixels lie to each screen pixel, on every update
    /// of the flight.
    /// </summary>
    /// <param name="floor">The floor he flies off over.</param>
    /// <param name="size">How many 256ths of a floor pixel lie to each screen pixel: the more, the farther off it looks.</param>
    private void ShowFloor(TurningFloor floor, int size)
    {
        floor.Turn(_angle * Math.Tau / 65536, size / 256.0, new Vector2(64, 64), _scroll);
        if (_zoomColours.Length == 0)
            return;
        ColourChange colours = _zoomColours[Math.Min(size / 256, _zoomColours.Length - 1)];
        foreach (IRecoloured shown in floor.FindChildren("*", owned: false).OfType<IRecoloured>().Prepend(floor))
            colours.ShowOn(shown, ZoomColours);
    }

    /// <summary>Writes the warning's heading, where it is given one.</summary>
    /// <param name="room">The room, whose content holds the heading's file and font, and whose game holds its words.</param>
    private void ShowHeading(Room room)
    {
        if (HeadingWords.Length == 0)
            return;
        PlacedWordsData words = room.Content.Data<PlacedWordsData>(HeadingWords);
        PixelText heading = PlacedWords.Of(words, Vector2.Zero, room.Content, room.Text);
        heading.Name = "Heading";
        _heading = new HeadingLettering(heading.Font ?? throw new InvalidOperationException("The warning's heading was given no lettering."));
        Written().AddChild(heading);
    }

    /// <summary>
    /// The lettering the warning's heading is written in, which is its own and no other words', as what a change of
    /// colours is shown on: each colour the lettering has its letters in is shown as the change has it.
    /// </summary>
    /// <param name="lettering">The heading's lettering.</param>
    private sealed class HeadingLettering(LetterFont lettering) : IRecoloured
    {
        /// <summary>The colours the lettering has its letters in, in the order of its layers.</summary>
        private readonly Color[] _own = [.. lettering.Layers.Select(layer => layer.FontColor)];

        /// <inheritdoc/>
        public void Recolour(string source, IReadOnlyList<Engine.Shared.ColourSwap> swaps)
        {
            ArgumentNullException.ThrowIfNull(swaps);
            for (int layer = 0; layer < _own.Length; layer++)
            {
                Color own = _own[layer];
                lettering.Layers[layer].FontColor = swaps.Where(swap => swap.From == own).Select(swap => swap.To).DefaultIfEmpty(own).First();
            }
        }

        /// <inheritdoc/>
        public bool ShowsPicturesIn(string place) => Recolouring.LiesIn(lettering.File, place);
    }

    /// <summary>The file of what his wings' pictures leave behind, which must be given (<see cref="WingLeftoversFile"/>).</summary>
    /// <param name="content">What it is read from.</param>
    private WingLeftoversData ReadWingLeftovers(ContentLibrary content)
    {
        WingLeftoversData leftovers = content.Data<WingLeftoversData>(WingLeftoversFile);
        return leftovers;
    }

    /// <summary>
    /// Lays out the warning's words as its layout says and begins their typing, and puts by the second wording, unseen,
    /// where the language read has one.
    /// </summary>
    /// <param name="room">The room, whose game holds the words, the layout and the language they are read in.</param>
    private void BeginTyping(Room room)
    {
        string layoutFile = $"{LayoutFolder}/{Message}.json";
        TypedWarningData layout = room.PlainContent.Data<TypedWarningData>(layoutFile);
        _words = new TypedText
        {
            Name = "Words", Font = LetterFont.Read(room.PlainContent, layout.Font), UpdatesPerCharacter = layout.UpdatesPerLetter,
            UndelayedCharacters = layout.UndelayedLetters, Sound = layout.LetterSound, LettersPerSound = layout.LettersPerSound,
            Position = new Vector2(layout.X, layout.Y),
        };
        Written().AddChild(_words);
        _words.Type(room.Text.Get(Message));
        _typedFor = 0;
        if (Subtitle.Length == 0)
            return;

        // The second wording is words, shown only in the languages that have one.
        if (layout.SecondWordings is not { } wordings || !wordings.TryGetValue(Subtitle, out SecondWordingData? second))
            throw new ContentException(layoutFile, $"gives no second wording \"{Subtitle}\".");
        if (!second.Languages.Contains(Game.Settings.CartridgeLanguage.Of(room.Session)))
            return;
        _subtitle = new Node2D { Name = "Subtitle", Visible = false };
        PlacedWords.Lay(_subtitle, second.Words, room.Content, room.Text);
        Written().AddChild(_subtitle);
    }

    /// <summary>
    /// Moves the heading's flashing on, on every fourth update of the room's clock, by which the cartridge times it as
    /// it times the capsule's tumbling: the heading takes the next of its colours, the first after the last.
    /// </summary>
    /// <param name="room">The room, whose clock times the flashing.</param>
    private void StepAlarm(Room room)
    {
        if (room.Clock.Updates % 4 != 0 || _alarmColours.Length == 0 || _heading is null)
            return;
        _alarm = (_alarm + 1) % _alarmColours.Length;
        _alarmColours[_alarm].ShowOn(_heading, AlarmColours);
    }

    /// <summary>The warning's layer, which must have come up.</summary>
    private CanvasLayer Warning() => _warning ?? throw new InvalidOperationException("The warning has not come up.");

    /// <summary>What the warning's words are drawn in: the picture a mod's look draws them from, else the warning's layer.</summary>
    private Node Written() => _stageOfPage?.Drawn ?? Warning();

    /// <summary>
    /// The getaway's numbers, which must have been read: they are once it has begun. A look is told each line of the
    /// warning comes on <see cref="CeresGetawayData.HeadingHeld"/> updates after the one before.
    /// </summary>
    private CeresGetawayData Data() => _data ?? throw new InvalidOperationException("Ridley's getaway has not begun.");

    /// <summary>
    /// Says how the warning stands to the look that draws it, from the update its heading came up: the heading, then the words,
    /// which come on as their typing begins.
    /// </summary>
    private void ShowPage()
    {
        FollowStyle();
        if (_stageOfPage is null || !_stageOfPage.IsInsideTree())
            return;
        int held = Data().HeadingHeld;
        static Rect2I Area(Control written, Vector2 from) => new((Vector2I)(from + written.Position), (Vector2I)written.GetCombinedMinimumSize());
        List<Rect2I> lines = PageLines(
            Written().GetChildren().OfType<Control>().Select(written => Area(written, Vector2.Zero)),
            _subtitle?.GetChildren().OfType<Control>().Select(line => Area(line, _subtitle.Position)) ?? []);
        _stageOfPage.Show(new HudPage(HudPages.EscapeWarning,
            [.. lines.Select((line, at) => new HudLine(line.Position.X, line.Position.Y, line.Size.X, line.Size.Y, at * held))], _shownFor++, null, null));
    }

    /// <summary>Has the warning's words drawn as the HUD's style is now, as the player changes it while they show (#5127).</summary>
    private void FollowStyle()
    {
        string style = _hudStyles.Chosen(Room.Session);
        if (_warning is null || style == _style)
            return;
        _style = style;
        Node from = Written();
        HudStage? gone = _stageOfPage;
        // Every line of it moves, the second line too, which is laid as a group of its own (#5161).
        Node[] words = [.. from.GetChildren().OfType<CanvasItem>().Where(child => child != gone)];
        _stageOfPage = _hudStyles.StageOf(Room.Session, HudPages.EscapeWarning);
        if (_stageOfPage is not null)
            _warning.AddChild(_stageOfPage);
        if (Written() != from)
        {
            foreach (Node word in words)
                word.Reparent(Written(), keepGlobalTransform: false);
        }

        gone?.QueueFree();
        // They have been up a while, and do not come on again.
        _shownFor = Math.Max(_shownFor, Data().HeadingHeld + 60);
    }

    /// <summary>
    /// The lines a look draws the warning in, in the order they come on: each of <paramref name="written"/>, as the heading and
    /// then the words, and <paramref name="subtitle"/>'s lines joined to the last, as they show with it.
    /// </summary>
    /// <param name="written">Where each piece written on the warning lies, in the screen's pixels.</param>
    /// <param name="subtitle">Where each line of the second wording lies, in the same; none where it has none.</param>
    public static List<Rect2I> PageLines(IEnumerable<Rect2I> written, IEnumerable<Rect2I> subtitle)
    {
        List<Rect2I> lines = [.. written];
        if (lines.Count > 0)
            lines[^1] = subtitle.Aggregate(lines[^1], (whole, line) => whole.Merge(line));
        return lines;
    }

    /// <summary>The floor he flies off over, as the room's scene gives it; anything else there throws.</summary>
    private TurningFloor FloorOf() => GetNode(Floor) as TurningFloor
        ?? throw new InvalidOperationException($"Ridley's getaway \"{Name}\" is to turn \"{Floor}\", but that is no turning floor.");
}
