using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Cinematics;

/// <summary>
/// The Metroid egg Samus finds, in the opening's flashback. When she comes near it rocks and hatches, its shell
/// flying apart; the larva rises out of it, shedding slime, hangs a while above her, and then follows her about,
/// crying. Once the egg's remains have lain long enough it asks for the next page, and it is gone once that has come.
/// </summary>
/// <remarks>
/// Its data names the timelines of its two visuals, "Egg" and "Baby": "intact", "hatching" (which gives the cues
/// "burst" and "next_page") and "baby"; the six pictures of its "shell" pieces and where a piece's picture lies from
/// the piece's place ("shell_offset"); how many updates a piece of shell's curve covers ("shell_curve_updates"), after
/// which a piece still in the air is gone; its effects "slime" (which loops)
/// and "slime_splash" by the data files of their timelines; and its "hatch_sound" and "cry_sound".
/// </remarks>
[ModOverridable]
public partial class IntroEgg : RoomObject
{
    /// <inheritdoc/>
    public override IntroEggValues Values => (IntroEggValues)base.Values;

    /// <inheritdoc/>
    protected override IntroEggValues NewValues() => new();

    /// <summary>What the larva is doing.</summary>
    protected internal enum Baby
    {
        /// <summary>It lies in the egg until the shell bursts.</summary>
        WaitingForHatch,

        /// <summary>It rises out of the egg to above Samus, shedding its slime on the way.</summary>
        Rising,

        /// <summary>It hangs at the top of its rise.</summary>
        Idling,

        /// <summary>It follows Samus about, to the end of the scene.</summary>
        Dancing,
    }

    /// <summary>How near Samus comes, across the room, before it hatches.</summary>
    private const int HatchX = 169;

    /// <summary>Where the larva sheds its slime, where slime and shell land, and how far above Samus it rises and then keeps.</summary>
    private const int SlimeShedY = 145, LandingY = 168, RiseAboveSamus = 32, DanceAboveSamus = 8;

    /// <summary>How long the larva hangs at the top of its rise, and for how long after it cries as it follows her.</summary>
    private const int HangUpdates = 128, CryingUpdates = 128;

    /// <summary>What the larva's speed changes by each update, and the most it comes to up or down and across, in pixels an update.</summary>
    private static readonly Pixels Gain = Pixels.FromNumber(0.125), MostDown = Pixels.FromNumber(2.125), MostAcross = Pixels.FromNumber(2.5);

    /// <summary>How fast a thrown thing rises on each of its first updates; after them it falls an eighth of a pixel faster each update.</summary>
    private static readonly double[] LowThrow = [-2, -1.25, -1.375, -1.5, -1.625, -1.75, -1.875, -1, -0.25, -0.375, -0.5, -0.625, -0.75, -0.875];

    /// <summary>The same for a thing thrown high: seven faster updates, and then those of the low throw.</summary>
    private static readonly double[] HighThrow = [-3, -2.25, -2.375, -2.5, -2.625, -2.75, -2.875, .. LowThrow];

    /// <summary>The shell's pieces: where each starts and how far across it flies each update.</summary>
    private static readonly (int X, int Y, double Drift)[] ShellPieces =
    [
        (108, 147, -0.75), (115, 147, 0.25), (105, 152, -0.5), (112, 150, -0.875), (118, 153, 0.5), (115, 155, 0.125),
    ];

    /// <summary>The drops of slime: how far across each flies each update, and whether it is thrown high.</summary>
    private static readonly (double Drift, bool High)[] SlimeDrops = [(-1, true), (-0.5, false), (1, true), (0.5, false)];

    /// <summary>
    /// How many updates a piece of shell's curve covers. A piece still in the air after them is gone: the cartridge
    /// reads past its curve there and throws the piece thousands of pixels off the screen, never to be seen again.
    /// </summary>
    private int _shellCurveUpdates;

    /// <summary>The pictures of the shell's pieces, in the order of <see cref="ShellPieces"/>.</summary>
    private readonly List<string> _shellPictures = [];

    /// <summary>Where a piece's picture is drawn from the piece's place, in pixels.</summary>
    private (int X, int Y) _shellOffset;

    /// <summary>
    /// The shell's pieces and the drops of slime in the air: how far across each flies each update, whether it was thrown
    /// high, how many updates it has flown, and whether it is slime.
    /// </summary>
    private readonly List<(Effect Thing, double Drift, bool High, int Age, bool IsSlime)> _thrown = [];

    /// <summary>The timelines its data names; none until its values are read.</summary>
    private TimelineSet _timelines = TimelineSet.None;

    /// <summary>What plays the egg's timeline; null until it is in a room.</summary>
    private TimelinePlayer? _egg;

    /// <summary>What plays the larva's timeline; null until it is in a room.</summary>
    private TimelinePlayer? _babyLook;

    /// <summary>What the larva is doing.</summary>
    private Baby _baby;

    /// <summary>Where the larva is in the room.</summary>
    private PixelPosition _babyAt;

    /// <summary>How fast the larva moves.</summary>
    private PixelVelocity _babySpeed;

    /// <summary>Whether Samus has come near enough for the egg to hatch.</summary>
    private bool _hatching;

    /// <summary>Whether the shell has flown apart.</summary>
    private bool _burst;

    /// <summary>Whether the larva has shed its slime.</summary>
    private bool _shedSlime;

    /// <summary>How many more updates the larva hangs at the top of its rise.</summary>
    private int _wait;

    /// <summary>How many updates it has followed Samus, counted until it cries no more.</summary>
    private int _crying;

    /// <summary>Whether its remains have lain long enough that the page should turn.</summary>
    public virtual bool WantsNextPage { get; private set; }

    /// <summary>
    /// Whether the larva is, this update, on the near side of Samus: it is until it dances, and then while it moves
    /// left; moving right, she is shown over it.
    /// </summary>
    public virtual bool BabyIsInFront { get; private set; }

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _timelines = TimelineSet.From(DataFile, Values.Timelines);
        _shellPictures.Clear();
        _shellPictures.AddRange(Values.Shell);
        if (_shellPictures.Count != ShellPieces.Length)
            throw new InvalidDataException($"The egg must name {ShellPieces.Length} pieces of shell.");
        _shellOffset = (Values.ShellOffset.X, Values.ShellOffset.Y);
        _shellCurveUpdates = Values.ShellCurveUpdates;
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        (_hatching, _burst, _shedSlime, WantsNextPage, BabyIsInFront) = (false, false, false, false, true);
        (_baby, _babyAt, _babySpeed) = (Baby.WaitingForHatch, Position, PixelVelocity.Zero);
        _thrown.Clear();
        _egg = new TimelinePlayer(_timelines.Get("intact"));
        _babyLook = new TimelinePlayer(_timelines.Get("baby"));
        Visual("Egg").Show(_egg.Shown);
        Visual("Baby").Show(_babyLook.Shown);
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        Player samus = Room.Player;
        if (!_hatching && samus.Position.X.Whole < HatchX)
        {
            _hatching = true;
            _egg = new TimelinePlayer(_timelines.Get("hatching"));
        }

        TimelinePlayer egg = _egg ?? throw new InvalidOperationException("The egg is not in a room.");
        foreach (string cue in egg.Step())
        {
            switch (cue)
            {
                case "burst":
                    Burst();
                    break;
                case "next_page":
                    WantsNextPage = true;
                    break;
                default:
                    throw new InvalidOperationException($"The egg's timeline gives the cue \"{cue}\", which it does not know.");
            }
        }

        Visual("Egg").Show(egg.Shown);
        StepBaby(samus);
        StepThrown();
    }

    /// <summary>Takes the egg and the larva out of the room, as the crossfade back to the page nears its end.</summary>
    public virtual void Leave()
    {
        foreach ((Effect thing, _, _, _, _) in _thrown)
            Room.Remove(thing);
        _thrown.Clear();
        Room.Remove(this);
    }

    /// <summary>The shell flies apart.</summary>
    protected virtual void Burst()
    {
        _burst = true;
        for (int piece = 0; piece < ShellPieces.Length; piece++)
        {
            (int x, int y, double drift) = ShellPieces[piece];
            var still = new FrameTimeline([new TimelineStep(_shellPictures[piece], 1, []) { Offset = _shellOffset }], 0);
            Effect shell = Effect.Of(still, PixelPosition.FromWhole(x, y));
            Room.Spawn(shell);
            _thrown.Add((shell, drift, false, 0, false));
        }

        if (Values.HatchSound.Length > 0)
            Room.Session.Sounds.Request(Values.HatchSound, channel: "objects");
    }

    /// <summary>Plays the larva's update: moves it, has it cry, and shows it and the egg on their side of Samus.</summary>
    /// <param name="samus">Samus, whom it rises above and then follows.</param>
    protected virtual void StepBaby(Player samus)
    {
        switch (_baby)
        {
            case Baby.WaitingForHatch:
                if (_burst)
                    (_baby, _babySpeed) = (Baby.Rising, PixelVelocity.Zero);
                break;

            case Baby.Rising:
                if (_babyAt.Y.Whole == SlimeShedY && !_shedSlime)
                {
                    _shedSlime = true;
                    foreach ((double drift, bool high) in SlimeDrops)
                    {
                        if (Values.SlimeEffect.Length == 0)
                            continue;
                        Effect drop = Effect.Of(FrameTimeline.Read(Room.Content, Values.SlimeEffect), _babyAt);
                        Room.Spawn(drop);
                        _thrown.Add((drop, drift, high, 0, true));
                    }

                    Cry();
                }

                _babySpeed = _babySpeed.WithY(Toward(_babyAt.Y.Whole, samus.Position.Y.Whole - RiseAboveSamus, _babySpeed.Y, MostDown));
                _babyAt = new PixelPosition(_babyAt.X, _babyAt.Y + _babySpeed.Y);

                // It has passed the height it was making for and stopped: it hangs there.
                if (!_babySpeed.Y.IsNegative)
                    (_baby, _wait) = (Baby.Idling, HangUpdates);
                break;

            case Baby.Idling:
                if (--_wait > 0)
                    break;
                (_baby, _crying) = (Baby.Dancing, 0);
                _babySpeed = _babySpeed.WithY(Pixels.Zero);
                break;

            case Baby.Dancing:
                if (_crying < CryingUpdates && ++_crying % 64 == 0)
                    Cry();
                _babySpeed = new PixelVelocity(
                    Toward(_babyAt.X.Whole, samus.Position.X.Whole, _babySpeed.X, MostAcross), _babySpeed.Y);
                BabyIsInFront = _babySpeed.X.IsNegative;
                _babyAt = new PixelPosition(_babyAt.X + _babySpeed.X, _babyAt.Y);
                _babySpeed = _babySpeed.WithY(Toward(_babyAt.Y.Whole, samus.Position.Y.Whole - DanceAboveSamus, _babySpeed.Y, MostDown));
                _babyAt = new PixelPosition(_babyAt.X, _babyAt.Y + _babySpeed.Y);
                break;

            default:
                throw new InvalidOperationException($"The larva has no way of moving named {_baby}.");
        }

        TimelinePlayer look = _babyLook ?? throw new InvalidOperationException("The egg is not in a room.");
        look.Step();
        ActorVisual baby = Visual("Baby");
        baby.Show(look.Shown);
        // It is shown at its own whole pixel, as the egg is at its.
        baby.Position = new Vector2(_babyAt.X.Whole - Position.X.Whole, _babyAt.Y.Whole - Position.Y.Whole);
        baby.ZIndex = BabyIsInFront ? 1 : RoomDepth.BehindThings;

        // The egg is drawn over the larva, on whichever side of Samus the larva is, as the cartridge draws the egg
        // before the larva among the flashback's actors: at the larva's depth, listed after it.
        Visual("Egg").ZIndex = baby.ZIndex;
    }

    /// <summary>The speed that takes something a step nearer a place, never past its limit either way.</summary>
    /// <param name="from">Where it is along one axis, in whole pixels.</param>
    /// <param name="to">Where the place is along that axis.</param>
    /// <param name="speed">Its speed along it now.</param>
    /// <param name="limit">The most its speed may come to.</param>
    /// <returns>The speed after the step.</returns>
    protected virtual Pixels Toward(int from, int to, Pixels speed, Pixels limit)
    {
        if (to >= from)
            return speed + Gain > limit ? limit : speed + Gain;
        return speed - Gain < -limit ? -limit : speed - Gain;
    }

    /// <summary>Flies the shell's pieces and the slime: up at first, then falling, until they land.</summary>
    protected virtual void StepThrown()
    {
        for (int index = _thrown.Count - 1; index >= 0; index--)
        {
            (Effect thing, double drift, bool high, int age, bool isSlime) = _thrown[index];
            if (!isSlime && age >= _shellCurveUpdates)
            {
                // A piece of shell still in the air as its curve ends is gone.
                Room.Remove(thing);
                _thrown.RemoveAt(index);
                continue;
            }

            double[] rise = high ? HighThrow : LowThrow;
            Pixels down = age < rise.Length ? Pixels.FromNumber(rise[age]) : Pixels.FromNumber(0.125 * (age - rise.Length));
            thing.Position += new PixelOffset(Pixels.FromNumber(drift), down);
            if (thing.Position.Y.Whole < LandingY)
            {
                _thrown[index] = (thing, drift, high, age + 1, isSlime);
                continue;
            }

            if (isSlime && Values.SlimeSplashEffect.Length > 0)
                Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, Values.SlimeSplashEffect), thing.Position));
            Room.Remove(thing);
            _thrown.RemoveAt(index);
        }
    }

    /// <summary>Asks for the larva's cry, where its data names one.</summary>
    protected virtual void Cry()
    {
        if (Values.CrySound.Length > 0)
            Room.Session.Sounds.Request(Values.CrySound, channel: "objects");
    }

    /// <summary>One of its two visuals.</summary>
    /// <param name="name">The node's name: "Egg" or "Baby".</param>
    /// <returns>The visual.</returns>
    /// <exception cref="InvalidOperationException">Its scene has no visual of that name.</exception>
    protected virtual ActorVisual Visual(string name) => GetNodeOrNull<ActorVisual>(name)
        ?? throw new InvalidOperationException($"The egg has no visual named \"{name}\".");
}
