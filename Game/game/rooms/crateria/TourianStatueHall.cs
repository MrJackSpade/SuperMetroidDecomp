using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Rooms.Crateria;

/// <summary>
/// The hall of the golden statue at the way into Tourian. The eyes of each of its four guardians glow and dim in
/// turn. A guardian whose boss has been beaten is let go, one at a time: its eyes go out, a light gathers at them
/// and bursts into sparks that fall into the water, its spirit rises out of the room, and it turns grey for good.
/// When all four are grey the statue sinks, shaking the room, and the way down is open from then on. The sinking is
/// played as each update opens, before the update's random number is drawn, as the cartridge played it; the rest
/// with the room's sequences.
/// </summary>
/// <remarks>
/// The statue it is given is what sinks. It lies in the layer behind the room, as the cartridge has it: the backdrop it
/// is given, which shows no picture of its own, says how that layer follows the view and is thrown as the room shakes.
/// Under the statue are a visual for each guardian, named "Kraid", "Phantoon", "Draygon" and "Ridley", one over
/// each for it turned grey, named with "Grey" after, and one named "Base". Its data names, under "statues", each
/// guardian's pictures ("bright", "dim", "dark", "released", "grey"), each the whole of its figure, where they lie from
/// the statue ("offset", "grey_offset"), the steps it greys by as it is let go ("greying_updates": how many updates each
/// is held, the first showing none of its grey, the last all of it, and each between as much more as the one before),
/// whether the guardian stands in front of the room's tiles or lies behind them ("in_room"), and its effects by the data
/// files of their timelines: "eye_glow", "particle", "tail" and "splash", each cut in the colours of the light of its eyes,
/// and "soul", which is the same for all four (those of the particle and the soul loop). It names "base" (a "picture" and
/// its "offset"); the "dust" the sinking statue raises, by the data file of its timeline, with "dust_puffs", "dust_rounds",
/// "dust_updates" and the "dust_scatter" it is thrown by;
/// "floor_crumble", the change to the terrain that opens the way down; and "quake_sound" and "release_sound".
/// Once the hall
/// has settled as the room is entered, the sequence is gone from the room, which is what the hall's door waits for.
/// </remarks>
public partial class TourianStatueHall : RoomSequence, IOpeningStep, IStepsWithBlocks, Engine.Core.ITakes<Assists.TesterAssists>
{
    /// <summary>The session's tester's assists, handed as this is made.</summary>
    private Assists.TesterAssists _assists = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Assists.TesterAssists>.Take(Assists.TesterAssists service) => _assists = service;

    /// <summary>The data file of its pictures and effects.</summary>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    /// <summary>The statue, which sinks.</summary>
    [Export]
    public NodePath Statue { get; set; } = new();

    /// <summary>The camera zone of the hall itself, open aligned to its top until the way down is, and open from then.</summary>
    [Export]
    public NodePath UpperView { get; set; } = new();

    /// <summary>The camera zone below the hall, closed until the way down is open, and open from then.</summary>
    [Export]
    public NodePath LowerView { get; set; } = new();

    /// <summary>The backdrop whose layer the statue lies in: it scrolls and is thrown by a shake as that backdrop is.</summary>
    [Export]
    public NodePath Backdrop { get; set; } = new();

    /// <summary>The terrain patch that leaves the floor clear when the room is entered with the way already open.</summary>
    [Export]
    public string ClearPatch { get; set; } = "";

    /// <summary>What a guardian's eyes are doing.</summary>
    private enum Stage
    {
        /// <summary>The room has just been set up: its eyes are bright until its own first wait is over.</summary>
        Entering,

        /// <summary>Its eyes glow and dim, round and round, until its boss is found beaten at the end of a round.</summary>
        Glowing,

        /// <summary>It is being let go: its eyes go out, its light bursts, its spirit rises and it greys.</summary>
        Releasing,

        /// <summary>It is grey for good.</summary>
        Done,
    }

    /// <summary>How the letting go of the guardians stands, of whom one at a time is let go.</summary>
    private enum Releases
    {
        /// <summary>None is being let go, and some are still to be.</summary>
        None,

        /// <summary>One is being let go, and the others wait for it.</summary>
        One,

        /// <summary>All four are recorded as grey, and one has yet to finish being let go.</summary>
        AllButTheOneUnderWay,

        /// <summary>All four have been let go, and none is part-way through it.</summary>
        All,
    }

    /// <summary>One guardian of the statue.</summary>
    /// <param name="name">What it is called: its visual's name, and in small letters its place in the data's "statues".</param>
    /// <param name="boss">The boss who must be beaten for it to be let go.</param>
    /// <param name="greyFact">What the game's progress records once it has turned grey.</param>
    /// <param name="eyeX">How far right of the statue's own place its eyes are, in pixels.</param>
    /// <param name="eyeY">How far below the statue's own place its eyes are, in pixels.</param>
    /// <param name="firstUpdates">How many updates its eyes stay bright first, so that the four do not glow in step.</param>
    private sealed class Guardian(string name, string boss, string greyFact, int eyeX, int eyeY, int firstUpdates)
    {
        /// <summary>What it is called, its visual and its entry in the data being found by it.</summary>
        public string Name => name;

        /// <summary>The boss who must be beaten for it to be let go.</summary>
        public string Boss => boss;

        /// <summary>What the game's progress records once it is grey, by which it is grey when the hall is next entered.</summary>
        public string GreyFact => greyFact;

        /// <summary>Where its eyes are from the statue's own place: its light, its sparks and its spirit come from there.</summary>
        public PixelOffset Eye => PixelOffset.FromWhole(eyeX, eyeY);

        /// <summary>How many updates its eyes stay bright once the room is entered, before their first round of glowing.</summary>
        public int FirstUpdates => firstUpdates;

        /// <summary>What its eyes are doing.</summary>
        public Stage Stage { get; set; }

        /// <summary>Which picture of its glow or of its letting go its eyes are at, from 0; -1 before its first turn.</summary>
        public int Frame { get; set; } = -1;

        /// <summary>How many more updates that picture shows.</summary>
        public int Left { get; set; }

        /// <summary>How many updates it has been turning grey; -1 while it has not begun to.</summary>
        public int GreyingFor { get; set; } = -1;

        /// <summary>How many updates each step of its greying is held.</summary>
        public IReadOnlyList<int> GreyingUpdates { get; set; } = [];

        /// <summary>How much of its grey shows once it has been greying <see cref="GreyingFor"/> updates: none in its first step, all in its last.</summary>
        public float GreyShown
        {
            get
            {
                int step = 0;
                for (int passed = GreyingFor - 1; step < GreyingUpdates.Count - 1 && passed >= GreyingUpdates[step]; step++)
                    passed -= GreyingUpdates[step];
                return (float)step / (GreyingUpdates.Count - 1);
            }
        }
    }

    /// <summary>How long the statue waits once all four are grey, how far it sinks, and how far each update.</summary>
    private const int DescentDelay = 301, DescentDistance = 240;

    /// <summary>How far the statue sinks each update: a quarter of a pixel.</summary>
    private static readonly Pixels DescentStep = Pixels.FromNumber(0.25);


    /// <summary>How long a shake is kept going each time it is asked for.</summary>
    private const int ShakeUpdates = 32;

    /// <summary>How long after entering the hall may settle.</summary>
    private const int SettleUpdates = 128;

    /// <summary>How long a light at a guardian's eyes lasts before it bursts, and how many sparks it bursts into.</summary>
    private const int EyeGlowUpdates = 111, Sparks = 4;

    /// <summary>The eyes' pictures while they glow, and for how long each.</summary>
    private static readonly (Func<StatueData, string> Picture, int Updates)[] Glow =
        [(statue => statue.Dim, 12), (statue => statue.Dark, 12), (statue => statue.Dim, 12), (statue => statue.Bright, 16)];

    /// <summary>The eyes' pictures while a guardian is let go.</summary>
    private static readonly (Func<StatueData, string> Picture, int Updates)[] Release =
        [(statue => statue.Dim, 16), (statue => statue.Dark, 16), (statue => statue.Released, 192), (statue => statue.Released, 128)];

    /// <summary>The four guardians, in the order they take their turns on each update.</summary>
    private readonly Guardian[] _guardians =
    [
        new("Kraid", Bosses.Kraid, StoryEvents.KraidStatueGrey, 104, 114, 4),
        new("Phantoon", Bosses.Phantoon, StoryEvents.PhantoonStatueGrey, 132, 144, 6),
        new("Draygon", Bosses.Draygon, StoryEvents.DraygonStatueGrey, 158, 128, 8),
        new("Ridley", Bosses.Ridley, StoryEvents.RidleyStatueGrey, 122, 81, 10),
    ];

    /// <summary>
    /// The guardians not yet done with what they began as the room was entered: a first round of glowing, or being let
    /// go straight after it. The hall does not settle while there is one.
    /// </summary>
    private readonly HashSet<Guardian> _firstGlow = [];

    /// <summary>The lights gathering at guardians' eyes: where each is, how many updates until it bursts, and whose it is.</summary>
    private readonly List<(PixelPosition At, int Left, Guardian Of)> _glows = [];

    /// <summary>The sparks in flight: each one's speed, how many updates it has flown, and whose light it burst from.</summary>
    private readonly List<(Effect Spark, PixelVelocity Speed, int Age, Guardian Of)> _sparks = [];

    /// <summary>The change to the terrain that opens the floor once the statue has sunk; null before the hall begins.</summary>
    private PatchSequence? _floorCrumble;

    /// <summary>How many more rounds of dust the sinking statue raises.</summary>
    private int _dustRoundsLeft;

    /// <summary>How many updates until the next round of dust.</summary>
    private int _dustWait;

    /// <summary>The tails sparks have left behind them, and how many updates each has been there, by which it drops.</summary>
    private readonly List<(Effect Tail, int Age)> _tails = [];

    /// <summary>
    /// The pictures of the statue that are things of their own on the cartridge, each one of the enemies' shots, in
    /// the order it makes them as the room is set up: the base, and the two guardians that stand in the room.
    /// </summary>
    private static readonly string[] Decorations = ["Base", "Ridley", "Phantoon"];

    /// <summary>What holds each decoration's place among the room's places for what enemies launch; null for one the room had no place for, which is not there.</summary>
    private readonly Dictionary<string, Effect?> _decorationHolds = new(StringComparer.Ordinal);

    /// <summary>
    /// What holds the place of each puff of the sinking statue's dust for as long as the dust is raised: on the
    /// cartridge each puff is one of the enemies' shots that throws itself again each round. Only those the room had a
    /// place for are here, and only they are raised.
    /// </summary>
    private readonly List<Effect> _dustHolds = [];

    /// <summary>The spirits rising out of the room, each with its speed down, less than nothing as it rises faster and faster.</summary>
    private readonly List<(Effect Soul, Pixels Speed)> _souls = [];

    /// <summary>The hall's pictures and effects, read as it begins; null before.</summary>
    private StatueHallData? _data;

    /// <summary>Where the statue's node stood in the scene as the hall began, from which its sinking and shaking move it.</summary>
    private Vector2 _statueHome;

    /// <summary>How the letting go of the guardians stands.</summary>
    private Releases _releases;

    /// <summary>How far the statue's sinking has got, each stage of it a state of its own.</summary>
    private readonly StateMachine<TourianStatueHall> _descent;

    /// <summary>The hall, as the step of the sinking's stage is given it this update.</summary>
    private Room _hall = null!;

    /// <summary>Makes it, in the first of its stages.</summary>
    public TourianStatueHall()
    {
        _descent = new StateMachine<TourianStatueHall>(this, new AwaitingReleases());
    }

    /// <summary>How far down the statue has sunk, from nothing to the whole of <see cref="DescentDistance"/>.</summary>
    private Pixels _sunk;

    /// <summary>
    /// How many whole pixels the statue lies down, as the cartridge reckons it: the whole pixels of the sinking's
    /// negative, so that any part of a pixel sunk counts as a whole one. It reaches the whole descent with the
    /// sinking a step past one pixel short of it, and that is when the floor gives way.
    /// </summary>
    private int SunkBy => -(-_sunk).Whole;

    /// <summary>How many more updates the room shakes before the statue starts to sink.</summary>
    private int _wait;

    /// <summary>Whether the hall has settled, and its sequence is marked as gone from the room, which opens its door.</summary>
    private bool _settled;

    /// <summary>The rhythm the quake is heard in from when all four are grey until the statue has sunk.</summary>
    private readonly QuakeRumble _rumble = Rooms.CartridgeRumble.New();

    /// <summary>Whether the hall has begun: its pictures are up and its data is read.</summary>
    private bool _begun;

    /// <summary>The hall begins as its room is set up, as the cartridge's does: what it clears, opens and shows is so before the first update.</summary>
    protected override void OnStarted() => Begin(Room);

    /// <summary>The statue's sinking, which reads the random number as the update before left it.</summary>
    /// <param name="room">The hall, which shakes and whose floor gives way.</param>
    public void StepOpening(Room room)
    {
        if (!_begun)
            Begin(room);
        StepDescent(room);
    }

    /// <inheritdoc/>
    protected override bool Play(Room room, int elapsed)
    {
        if (!_begun)
            Begin(room);
        // The guardians are played after the rest, as the cartridge plays them among the room's blocks once its
        // enemies' projectiles have had their turns: what a guardian leaves first moves on the update after.
        StepEffects(room);
        StepDust(room);
        StepGuardians(room);

        // The hall has settled once it has stood a while with no guardian part-way through anything. On the cartridge
        // it is the base's decoration that sees this, so without it the hall never settles.
        if (!_settled && elapsed >= SettleUpdates && _firstGlow.Count == 0 && _releases == Releases.None && _decorationHolds["Base"] is not null)
            Settle(room);
        return false;
    }

    /// <summary>
    /// Reads the hall's data and puts everything as it is when the room is entered: the statue's pictures up, no
    /// guardian yet glowing, and, where the way down was opened before, the statue sunk and the floor gone.
    /// </summary>
    /// <param name="room">The hall, whose places for effects the statue's decorations take.</param>
    private void Begin(Room room)
    {
        _begun = true;
        _data = room.Content.Data<StatueHallData>(DataFile);
        _statueHome = StatueNode().Position;
        _floorCrumble = ContentLibrary.Made(DataFile, () => PatchSequence.From(Data().FloorCrumble));
        (_dustRoundsLeft, _dustWait) = (0, 0);
        ActorVisual footing = Visual("Base");
        footing.Bind(room.Content);
        footing.PictureOffset = Offset(Data().Base.Offset);
        footing.Show(Data().Base.Picture);
        (_releases, _settled, _sunk) = (Releases.None, false, Pixels.Zero);
        _rumble.StartOver();
        _firstGlow.Clear();
        _glows.Clear();
        _sparks.Clear();
        _tails.Clear();
        _souls.Clear();
        _dustHolds.Clear();
        foreach (Guardian guardian in _guardians)
        {
            (guardian.Stage, guardian.Frame, guardian.Left, guardian.GreyingFor) = (Stage.Entering, -1, 0, -1);
            StatueData pictures = StatueOf(guardian);
            guardian.GreyingUpdates = [.. pictures.GreyingUpdates];
            if (guardian.GreyingUpdates.Count < 2)
                throw new ContentException(DataFile, $"gives the statue of {guardian.Name} fewer than two steps of greying.");
            Visual(guardian.Name).Bind(room.Content);
            Visual(guardian.Name).PictureOffset = Offset(pictures.Offset);
            Visual(guardian.Name + "Grey").PictureOffset = Offset(pictures.GreyOffset);
            ActorVisual grey = Visual(guardian.Name + "Grey");
            grey.Bind(room.Content);
            grey.Show(StatueOf(guardian).Grey);
            grey.Tint(new Color(1, 1, 1, 0));

            // One that lies behind the room's tiles is hidden by the floor as it sinks.
            if (!pictures.InRoom)
            {
                foreach (ActorVisual visual in new[] { Visual(guardian.Name), grey })
                    (visual.ZAsRelative, visual.ZIndex) = (false, RoomDepth.BehindRoom);
            }
        }

        // The decorations take their places as the room is set up; one the room has no place for is not there.
        _decorationHolds.Clear();
        foreach (string decoration in Decorations)
        {
            Effect hold = Effect.HoldingPlace(PixelPosition.FromWhole(0, 0));
            _decorationHolds[decoration] = room.Spawn(hold) ? hold : null;
            bool there = _decorationHolds[decoration] is not null;
            Visual(decoration).SetShown(there);
            if (decoration != "Base")
                Visual(decoration + "Grey").SetShown(there);
        }

        if (room.Progress.Has(StoryEvents.TourianUnlocked) || _assists.Now(room.Session).TourianOpen)
        {
            // The way down was opened before, or the tester's assists hold it open: the statue is already sunk and
            // the floor already gone.
            _sunk = Pixels.FromWhole(DescentDistance);
            if (ClearPatch.Length > 0)
                room.Terrain.ApplyPatch(ClearPatch);
            Open(room);
        }
        else
        {
            _descent.ChangeTo(new AwaitingReleases());
        }
    }

    /// <summary>
    /// The guardians' eyes go on with the room's animated blocks through a door's passage, as the cartridge plays them
    /// among those blocks: once as the blocks are first stepped and on each update of the fade in.
    /// </summary>
    /// <param name="room">The hall being entered.</param>
    public void StepWithBlocks(Room room)
    {
        if (!_begun)
            Begin(room);
        StepGuardians(room);
    }

    /// <summary>Plays one update of each guardian's eyes.</summary>
    /// <param name="room">The hall, whose game's progress says which bosses are beaten.</param>
    private void StepGuardians(Room room)
    {
        foreach (Guardian guardian in _guardians)
        {
            // It greys a step at a time: each step shows so much more of its grey, and the last leaves it grey.
            if (guardian.GreyingFor >= 0 && guardian.GreyingFor < guardian.GreyingUpdates.Sum())
            {
                guardian.GreyingFor++;
                Visual(guardian.Name + "Grey").Tint(new Color(1, 1, 1, guardian.GreyShown));
            }

            if (guardian.Stage == Stage.Done || (guardian.Left > 0 && --guardian.Left > 0))
                continue;
            Advance(room, guardian);
        }
    }

    /// <summary>Takes a guardian on to what its eyes show next.</summary>
    /// <param name="room">The hall, which its light and spirit are left in and whose game records that it is grey.</param>
    /// <param name="guardian">The guardian, the picture it shows having had its time.</param>
    private void Advance(Room room, Guardian guardian)
    {
        switch (guardian.Stage)
        {
            case Stage.Entering:
                if (guardian.Frame < 0)
                {
                    _firstGlow.Add(guardian);
                    if (room.Progress.Has(guardian.GreyFact))
                    {
                        // It was let go before: it is grey, and has nothing more to do.
                        FinishRelease(guardian);
                        Visual(guardian.Name).Show(StatueOf(guardian).Released);
                        Visual(guardian.Name + "Grey").Tint(Colors.White);
                        guardian.Stage = Stage.Done;
                        return;
                    }

                    Show(guardian, statue => statue.Bright, guardian.FirstUpdates);
                    guardian.Frame = 0;
                    return;
                }

                StartGlowing(guardian);
                return;

            case Stage.Glowing:
                if (++guardian.Frame < Glow.Length)
                {
                    Show(guardian, Glow[guardian.Frame].Picture, Glow[guardian.Frame].Updates);
                    return;
                }

                // At the end of each round of its glow, one whose boss has been beaten is let go, unless another is
                // part-way through being let go, in which case it glows another round and asks again.
                if (!room.Progress.Has(Bosses.Defeated(guardian.Boss)))
                {
                    _firstGlow.Remove(guardian);
                    StartGlowing(guardian);
                    return;
                }

                if (_releases is Releases.One or Releases.AllButTheOneUnderWay)
                {
                    StartGlowing(guardian);
                    return;
                }

                _releases = _releases is Releases.AllButTheOneUnderWay or Releases.All ? Releases.AllButTheOneUnderWay : Releases.One;
                (guardian.Stage, guardian.Frame) = (Stage.Releasing, 0);
                Show(guardian, Release[0].Picture, Release[0].Updates);
                return;

            case Stage.Releasing:
                guardian.Frame++;
                PixelPosition eye = StatuePlace() + guardian.Eye;
                switch (guardian.Frame)
                {
                    case 2:
                        // A light gathers at its eyes; it is the light that bursts, so one the room has no place
                        // for bursts into nothing.
                        if (Leave(room, guardian, statue => statue.EyeGlow, eye) is not null)
                            _glows.Add((eye, EyeGlowUpdates, guardian));
                        break;
                    case 3:
                        // Its spirit leaves it, and it begins to turn grey.
                        if (Leave(room, guardian, statue => statue.Soul, eye) is { } soul)
                            _souls.Add((soul, Pixels.FromWhole(-4)));
                        guardian.GreyingFor = 0;
                        break;
                    case 4:
                        room.Progress.Record(guardian.GreyFact);
                        FinishRelease(guardian);
                        guardian.Stage = Stage.Done;
                        return;
                }

                Show(guardian, Release[guardian.Frame].Picture, Release[guardian.Frame].Updates);
                return;

            default:
                throw new InvalidOperationException($"A guardian of the statue has no stage {guardian.Stage}.");
        }
    }

    /// <summary>Begins a round of a guardian's glow from its first picture.</summary>
    /// <param name="guardian">The guardian, fresh from entering or from the round before.</param>
    private void StartGlowing(Guardian guardian)
    {
        (guardian.Stage, guardian.Frame) = (Stage.Glowing, 0);
        Show(guardian, Glow[0].Picture, Glow[0].Updates);
    }

    /// <summary>Notes that a guardian is done being let go, or was found grey, so that another may be, and the hall may settle.</summary>
    /// <param name="guardian">The guardian, which no longer keeps the hall from settling.</param>
    private void FinishRelease(Guardian guardian)
    {
        _releases = _releases is Releases.AllButTheOneUnderWay or Releases.All ? Releases.All : Releases.None;
        _firstGlow.Remove(guardian);
    }

    /// <summary>Shows a guardian's eyes in one of their pictures for so many updates.</summary>
    /// <param name="guardian">The guardian whose visual shows it.</param>
    /// <param name="picture">Picks the picture out of those its data gives.</param>
    /// <param name="updates">How many updates pass before it goes on to what is next.</param>
    private void Show(Guardian guardian, Func<StatueData, string> picture, int updates)
    {
        Visual(guardian.Name).Show(picture(StatueOf(guardian)));
        guardian.Left = updates;
    }

    /// <summary>Plays one update of the lights, sparks, tails and spirits the guardians have let out.</summary>
    /// <param name="room">The hall they are in, whose water the sparks splash in.</param>
    private void StepEffects(Room room)
    {
        for (int index = _glows.Count - 1; index >= 0; index--)
        {
            (PixelPosition at, int left, Guardian of) = _glows[index];
            if (--left > 0)
            {
                _glows[index] = (at, left, of);
                continue;
            }

            // The light bursts: the room shakes, and its sparks fly up and out.
            _glows.RemoveAt(index);
            room.Sounds.Request(Data().ReleaseSound, channel: "room");
            room.SustainShake(1, ShakeUpdates, ShakeWay.Down, ShakeReach.Tiles);
            for (int spark = 0; spark < Sparks; spark++)
            {
                // A spark the room has no place for is not made, and draws no number for its way.
                if (Leave(room, of, statue => statue.Particle, at) is not { } made)
                    continue;
                // Across a pixel and up four at the peak, each by the cartridge's sine in 256ths with nothing dropped.
                int angle = room.Random.Draw().Part(0, 6) - 32;
                var speed = new PixelVelocity(CartridgeAngles.From256ths(CartridgeAngles.SignedSine(angle)),
                    CartridgeAngles.From256ths(4 * CartridgeAngles.SignedSine(angle - Turns.PerTurn / 4)));
                _sparks.Add((made, speed, 0, of));
            }
        }

        Pixels? surface = room.Liquid?.Surface;
        for (int index = _sparks.Count - 1; index >= 0; index--)
        {
            (Effect spark, PixelVelocity speed, int age, Guardian from) = _sparks[index];
            bool wasUnder = surface is { } before && spark.Position.Y >= before;
            spark.Position += speed.OverOneUpdate;
            bool isUnder = surface is { } after && spark.Position.Y >= after;
            if (wasUnder != isUnder && surface is { } line)
                Leave(room, from, statue => statue.Splash, new PixelPosition(spark.Position.X, line - Pixels.FromWhole(4)));

            // Every twelfth update, half-way through its turn, a spark leaves a tail behind it.
            if (age % 12 == 6 && Leave(room, from, statue => statue.Tail, spark.Position) is { } tail)
                _tails.Add((tail, 0));
            if (spark.Position.Y.Whole >= 256)
            {
                room.Remove(spark);
                _sparks.RemoveAt(index);
                continue;
            }

            _sparks[index] = (spark, speed.WithY(speed.Y + Pixels.FromNumber(0.0625)), age + 1, from);
        }

        for (int index = _tails.Count - 1; index >= 0; index--)
        {
            (Effect tail, int age) = _tails[index];
            age++;
            int drop = age switch { 4 => 8, 8 => 4, 12 => 2, _ => 0 };
            tail.Position += PixelOffset.FromWhole(0, drop);
            if (age >= 16)
                _tails.RemoveAt(index);
            else
                _tails[index] = (tail, age);
        }

        for (int index = _souls.Count - 1; index >= 0; index--)
        {
            (Effect soul, Pixels speed) = _souls[index];
            soul.Position += new PixelOffset(Pixels.Zero, speed);
            if (soul.Position.Y.IsNegative)
            {
                room.Remove(soul);
                _souls.RemoveAt(index);
                continue;
            }

            _souls[index] = (soul, speed - Pixels.FromNumber(0.5));
        }
    }

    /// <summary>Plays one update of the statue's sinking.</summary>
    /// <param name="room">The hall, which shakes as it sinks and whose game records that the way down is unlocked.</param>
    private void StepDescent(Room room)
    {
        _hall = room;
        _descent.Step();
    }

    /// <summary>It stands until all four guardians are grey.</summary>
    private sealed class AwaitingReleases : State<TourianStatueHall>
    {
        /// <inheritdoc/>
        public override State<TourianStatueHall> Step(TourianStatueHall hall)
        {
            Room room = hall._hall;
            if (!hall._guardians.All(guardian => room.Progress.Has(guardian.GreyFact)))
                return hall._descent.Current;
            hall._releases = hall._releases is Releases.One or Releases.AllButTheOneUnderWay ? Releases.AllButTheOneUnderWay : Releases.All;
            if (hall._releases == Releases.AllButTheOneUnderWay)
                return hall._descent.Current;
            hall._wait = DescentDelay;
            hall._descent.ChangeTo(new Holding());
            return hall._descent.Current;
        }
    }

    /// <summary>All four are grey: the room shakes for a while before it moves.</summary>
    private sealed class Holding : State<TourianStatueHall>
    {
        /// <inheritdoc/>
        public override State<TourianStatueHall> Step(TourianStatueHall hall)
        {
            Room room = hall._hall;
            hall.Rumble(room);
            if (--hall._wait > 0)
                return hall._descent.Current;
            (hall._dustRoundsLeft, hall._dustWait) = (hall.Data().DustRounds, 0);

            // The puffs of dust take their places once, for every round they are raised.
            for (int puff = 0; puff < hall.Data().DustPuffs; puff++)
            {
                Effect hold = Effect.HoldingPlace(DustAt);
                if (room.Spawn(hold))
                    hall._dustHolds.Add(hold);
            }

            hall._descent.ChangeTo(new Lowering());
            return hall._descent.Current;
        }
    }

    /// <summary>It sinks, shaking the room and raising dust.</summary>
    private sealed class Lowering : State<TourianStatueHall>
    {
        /// <inheritdoc/>
        public override State<TourianStatueHall> Step(TourianStatueHall hall)
        {
            Room room = hall._hall;
            hall.Rumble(room);
            hall._sunk += DescentStep;
            if (hall.SunkBy < DescentDistance)
                return hall._descent.Current;
            room.Play((hall._floorCrumble ?? throw new InvalidOperationException("The statue hall has not begun.")).FromStart());
            room.Progress.Record(StoryEvents.TourianUnlocked);
            hall._descent.ChangeTo(new Unlocked());
            return hall._descent.Current;
        }
    }

    /// <summary>Sunk, and the way down unlocked: its screens open on the next update.</summary>
    private sealed class Unlocked : State<TourianStatueHall>
    {
        /// <inheritdoc/>
        public override State<TourianStatueHall> Step(TourianStatueHall hall)
        {
            Room room = hall._hall;
            // The cartridge's sequence opens the screens on its next update, finding the way unlocked.
            hall.Open(room);
            return hall._descent.Current;
        }
    }

    /// <summary>The way down is open, now or since the room was entered, and there is nothing more to play.</summary>
    private sealed class OpenStage : State<TourianStatueHall>
    {
        /// <inheritdoc/>
        public override string Name => "Open";

        /// <inheritdoc/>
        public override State<TourianStatueHall> Step(TourianStatueHall hall)
        {
            return hall._descent.Current;
        }
    }

    /// <summary>The hall shakes and rumbles, each update the statue is held before it sinks and each it sinks on.</summary>
    /// <param name="room">The hall.</param>
    private void Rumble(Room room)
    {
        room.SustainShake(2, ShakeUpdates, ShakeWay.Down, ShakeReach.TilesAndBackdrops);
        _rumble.Step(room, Data().QuakeSound, chanceAt: 0);
    }

    /// <summary>
    /// The way down is open: both of its screens open fully, so the view may follow Samus down and rest anywhere in
    /// the hall, and the hall is settled for good.
    /// </summary>
    /// <param name="room">The hall, in which this sequence is marked as gone.</param>
    private void Open(Room room)
    {
        _descent.ChangeTo(new OpenStage());
        foreach (NodePath view in new[] { UpperView, LowerView })
        {
            (GetNode(view) as CameraZone
                ?? throw new InvalidOperationException($"The statue hall \"{Name}\" is to open \"{view}\", but that is no camera zone."))
                .Triggered("open_fully");
        }

        Settle(room);
    }

    /// <summary>Settles the hall: it is marked as gone from the room, which lets the hall's door open, though it plays on.</summary>
    /// <param name="room">The hall it is marked in.</param>
    private void Settle(Room room)
    {
        _settled = true;
        room.MarkGone(Name);
    }

    /// <summary>The backdrop whose layer the statue lies in, as the room's scene gives it; anything else there throws.</summary>
    private Backdrop BackdropNode() => GetNode(Backdrop) as Backdrop
        ?? throw new InvalidOperationException($"The statue hall \"{Name}\" is given \"{Backdrop}\" as its backdrop, which is none.");

    /// <summary>
    /// Lays the statue's pictures where it stands now: as far down as it has sunk, and where its backdrop's layer lies,
    /// scrolled with the view and thrown as the room shakes it. The whole statue goes as one piece, so a quake never
    /// parts a grey from what it greys (#4423) nor the statue's middle from the rest (#4613). Presentation alone.
    /// </summary>
    /// <param name="delta">How many seconds have gone by since the last frame, which the places do not go by.</param>
    public override void _Process(double delta)
    {
        if (!_begun)
            return;
        StatueNode().Position = _statueHome + new Vector2(0, SunkBy) + BackdropNode().Position;
    }

    /// <summary>
    /// Plays one update of the dust the sinking statue raises: so many puffs at a time, each thrown a chance distance
    /// from under the statue, and again as often as its data says, a puff's length apart. Only the puffs that hold a
    /// place are raised, and as the last round ends they give their places back.
    /// </summary>
    /// <param name="room">The hall the puffs are left in, whose game's random number throws them.</param>
    private void StepDust(Room room)
    {
        if (_dustHolds.Count == 0 || --_dustWait > 0)
            return;
        if (_dustRoundsLeft == 0)
        {
            foreach (Effect hold in _dustHolds)
                room.Remove(hold);
            _dustHolds.Clear();
            return;
        }

        _dustRoundsLeft--;
        _dustWait = Data().DustUpdates;
        DustScatterData scatter = Data().DustScatter;
        FrameTimeline dust = FrameTimeline.Read(room.Content, Data().Dust);
        for (int puff = 0; puff < _dustHolds.Count; puff++)
        {
            PixelOffset thrown = room.Random.Scatter(scatter.Width, scatter.Height, scatter.MiddleX, scatter.MiddleY);
            room.Spawn(Effect.Of(dust, DustAt + thrown));
        }
    }

    /// <summary>Where the sinking statue's dust is thrown from.</summary>
    private static PixelPosition DustAt => PixelPosition.FromWhole(128, 188);

    /// <summary>A place from the statue, as its data gives one.</summary>
    /// <param name="offset">How far right and down of the statue's own place, in pixels.</param>
    private static Vector2I Offset(Point offset) => new(offset.X, offset.Y);

    private Effect? Leave(Room room, Guardian guardian, Func<StatueData, string> leaves, PixelPosition at)
    {
        string file = leaves(StatueOf(guardian));
        if (file.Length == 0)
            return null;
        // Each is one of the enemies' shots on the cartridge: it holds one of the room's places, and with none free it is
        // not made.
        Effect effect = Effect.Of(FrameTimeline.Read(room.Content, file), at, holdsPlace: true);
        return room.Spawn(effect) ? effect : null;
    }

    /// <summary>What the data gives for a guardian: its pictures, where they lie, its greying and its effects.</summary>
    /// <param name="guardian">The guardian, found by its name in small letters; one the data does not give throws.</param>
    private StatueData StatueOf(Guardian guardian) => Data().Statues.TryGetValue(guardian.Name.ToLowerInvariant(), out StatueData? statue)
        ? statue
        : throw new ContentException(DataFile, $"gives no statue of {guardian.Name}.");

    /// <summary>The hall's data, which must have been read: it is once the hall has begun.</summary>
    private StatueHallData Data() => _data ?? throw new InvalidOperationException("The statue hall has not begun.");

    /// <summary>The statue's node, which holds its pictures and is moved as it sinks; anything that cannot be moved throws.</summary>
    private Node2D StatueNode() => GetNode(Statue) as Node2D
        ?? throw new InvalidOperationException($"The statue hall \"{Name}\" is given \"{Statue}\" as its statue, which is nothing that can be moved.");

    /// <summary>The statue's own place in the room, which its guardians' eyes are reckoned from: the room's corner, and as far down as it has sunk.</summary>
    private PixelPosition StatuePlace() => PixelPosition.FromWhole(0, SunkBy);

    /// <summary>One of the visuals under the statue.</summary>
    /// <param name="name">A guardian's name, the same with "Grey" after, or "Base"; one that is not there throws.</param>
    private ActorVisual Visual(string name) => StatueNode().GetNodeOrNull<ActorVisual>(name)
        ?? throw new InvalidOperationException($"The statue of \"{Name}\" has no visual named \"{name}\".");
}
