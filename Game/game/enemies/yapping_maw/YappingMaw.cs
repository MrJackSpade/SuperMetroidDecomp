using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Yapping Maw: a mouth on a long neck, rooted in the floor or the ceiling. When Samus comes within reach it darts
/// out at her; if it catches her it holds her, helpless, while it draws back and chews, and then lets her go, at the end
/// of the update, once she has been held through her move of it, as the cartridge's Maw acts after Samus. Frozen or killed,
/// it lets go at once.
/// </summary>
/// <remarks>
/// Its mouth plays "attack_up", "attack_up_right" and so on round the eight ways it can strike, each with the cue
/// "bite" for its sound, and once it has drawn back "cooldown_straight", "cooldown_right" or "cooldown_left", whose
/// cue "hold:&lt;way&gt;" moves where it holds Samus. The visual named "Root" plays "root" and those named "Link1"
/// through "Link4" play "link". One that strikes downward plays "cooldown_straight_down", "cooldown_right_down",
/// "cooldown_left_down", "root_down" and "link_down" instead. Its data gives where it holds Samus for each way under "held_offsets". How fast it
/// darts follows the speed curve its data names.
/// </remarks>
[ModOverridable]
public partial class YappingMaw : Enemy, Engine.World.IClosingStep
{
    /// <inheritdoc/>
    public override YappingMawValues Values => (YappingMawValues)base.Values;

    /// <inheritdoc/>
    protected override YappingMawValues NewValues() => new();

    /// <summary>How near Samus must come, in pixels, for it to strike.</summary>
    [Export]
    public virtual int ActivationDistance { get; set; } = 64;

    /// <summary>Whether it hangs from the ceiling and strikes downward.</summary>
    [Export]
    public virtual bool StrikesDown { get; set; }

    /// <summary>A quarter and a half of a turn, in 256ths of a turn.</summary>
    private const int QuarterTurn = 64, HalfTurn = 128;

    /// <summary>The distance on one axis, in pixels, from which it measures by that axis alone.</summary>
    private const int ShortProductReach = 255;

    /// <summary>Where it holds Samus from its mouth, by the way's name, read from its data.</summary>
    private readonly Dictionary<string, PixelOffset> _heldOffsets = new(StringComparer.Ordinal);

    /// <summary>
    /// Where the far end of each of its links is from its root, as last bent, the last being its mouth. Made as its
    /// values are read, a place for each link they give; nothing reads it before.
    /// </summary>
    private PixelOffset[] _linkAt = [];

    /// <summary>
    /// What holds each link's place among the room's places for what enemies launch: on the cartridge each link of
    /// its neck is a shot of its own. Null for a link the room had no place for, which shows nothing. Made as its
    /// values are read.
    /// </summary>
    private Effect?[] _linkPlaces = [];

    /// <summary>The curve it darts out and back by, read as it enters its room; null until then.</summary>
    private SpeedCurve? _curve;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<YappingMaw> _doing;

    /// <summary>Where it was placed, on whole pixels: the root of its neck, and what it measures to Samus from.</summary>
    private PixelPosition _origin;

    /// <summary>How far its strike reaches, in pixels: as far as Samus was, or as far as it can.</summary>
    private int _reach;

    // As the cartridge counts it: none right, a quarter turn up.
    /// <summary>The bearing it strikes along, in 256ths of a turn, settled as it sees Samus.</summary>
    private int _bearing;

    /// <summary>Which of the eight ways it strikes, by name: the nearest to its bearing.</summary>
    private string _way = "up";

    /// <summary>Where it holds Samus from its mouth now.</summary>
    private PixelOffset _heldAt;

    /// <summary>How far its neck has curled out, in steps of curl, up to its full stretch.</summary>
    private Pixels _stretch;

    /// <summary>Where on its curve its strike is, in 256ths of a mark: the speed there is how far it curls out or back.</summary>
    private int _place;

    /// <summary>Whether its strike has reached full stretch and comes back.</summary>
    private bool _drawingBack;
    /// <summary>Its hold on Samus, which the engine lets go as it dies or is frozen.</summary>
    private readonly Hold _hold;

    /// <summary>A Yapping Maw, with its hold on Samus.</summary>
    public YappingMaw()
    {
        _doing = new StateMachine<YappingMaw>(this, new Watching());
        _hold = NewHold(new Hold { OnlyLocksOut = true });
    }

    /// <summary>
    /// What it can catch Samus by: only while it reads below nothing. It counts down on every update, round within sixteen
    /// bits, and starts again when she is caught, is too near, or its strike is over.
    /// </summary>
    private int _cooldown;

    /// <summary>
    /// Whether its mouth was in the enemies' view as its last behaviour began, before it moved: its bite is heard only
    /// then, as the cartridge reads it.
    /// </summary>
    private bool _inViewAsTurnBegan = true;

    /// <summary>The updates left of its chewing before it lets Samus go and watches again.</summary>
    private Countdown _drawnBack;

    /// <summary>Whether its chewing is over on this update, so that it lets Samus go at its end.</summary>
    private bool _letsGoClosing;

    /// <summary>What steps the timeline its links all show; null until it has entered its room.</summary>
    private TimelinePlayer? _link;

    /// <summary>What steps the timeline of its root; null until it has entered its room.</summary>
    private TimelinePlayer? _root;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        (_linkAt, _linkPlaces) = (new PixelOffset[Values.Links], new Effect?[Values.Links]);
        _heldOffsets.Clear();
        foreach ((string way, Point offset) in Values.HeldOffsets)
            _heldOffsets[way] = PixelOffset.FromWhole(offset.X, offset.Y);
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _curve = SpeedCurve.Read(Room.Content, Values.SpeedCurveFile);
        _origin = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
        _drawnBack = Countdown.Of(Values.RetractedHold);
        _link = new TimelinePlayer(Timelines.Get(Oriented("link")));
        _root = new TimelinePlayer(Timelines.Get(Oriented("root")));

        // Its links take their places as it is set up, the one at its mouth first.
        for (int link = Values.Links - 1; link >= 0; link--)
        {
            Effect place = Effect.HoldingPlace(Position);
            _linkPlaces[link] = Room.Spawn(place, from: this) ? place : null;
        }

        Play(StrikesDown ? "attack_down" : "attack_up");
        ShowNeck();
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue == "bite")
        {
            if (_inViewAsTurnBegan)
                Sound(Values.BiteSound);
        }
        else if (Cue.Of(cue) is { Name: "hold" } hold)
        {
            _heldAt = HeldOffset(hold[1]);
        }
        else
            base.OnCue(cue);
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        // As every enemy's touch on the cartridge, it meets a Samus still safe from her last hurt only while her body is
        // a weapon, and that meeting ends her safety.
        if (PlayerIsSafeFromBeingTaken())
            return;
        Engine.Actors.Player samus = Room.Player;

        // It can catch her only while its cooldown reads below nothing; having caught her, not again until the strike is over.
        if (_cooldown >= 0 || _hold.Holds || IsDead)
            return;
        _cooldown = 0;

        // The cartridge's Maw only stops her taking part: what she was doing, and the speed she had, are hers again
        // as it lets her go. Out of a spin or a wall jump it stands her up first, body and all, and letting go leaves
        // her standing, in the air or not, as the cartridge's pose stays the stand it set.
        if (((ISpinJumps)samus).IsSpinningInTheAir)
        {
            // The standing body is hers at once, where she is, as the cartridge's Maw sets the standing pose and its size
            // outright and feels no room for it ($90:F17D, $91:F433). The speed she had stays hers, as the cartridge's
            // stand leaves it. Where a stand out of a spin keeps still, so does this one, the spin being the pose before it.
            samus.ChangeState(StandingState.Of(samus, takenWhereTheyAre: true, keepsStill: samus.Decides(PlayerDecisions.LandingHoldsStill)));
            samus.TakeFormOutright(Engine.Actors.Player.Standing, atOnce: true);
        }

        _hold.TakeAsTheyAre(samus, shownStill: false);
    }

    /// <inheritdoc/>
    protected override void OnDied()
    {
        // Its links go with it, and their places are free again.
        for (int link = 0; link < Values.Links; link++)
        {
            if (_linkPlaces[link] is { } place)
                Room.Remove(place);
            _linkPlaces[link] = null;
        }
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        // The cooldown counts down every update with no floor, within 65536: past nothing it lets it catch Samus for
        // 32768 updates, then reads as above nothing again and refuses for 32768, and so on until it starts again.
        _cooldown = unchecked((short)(_cooldown - 1));
        _inViewAsTurnBegan = Room.IsInView(Position.X.Whole, Position.Y.Whole);
        _doing.Step();

        ShowNeck();
    }

    /// <summary>It waits for Samus to come within reach.</summary>
    private sealed class Watching : State<YappingMaw>
    {
        /// <inheritdoc/>
        public override State<YappingMaw> Step(YappingMaw maw)
        {
            (int distance, int bearing) = maw.Measure();
            if (distance < maw.Values.SafetyDistance)
            {
                maw._cooldown = maw.Values.GrabCooldown;
                return maw._doing.Current;
            }

            if (distance >= maw.ActivationDistance)
                return maw._doing.Current;
            maw._reach = Math.Min(distance, maw.Values.LongestReach);
            maw._bearing = bearing;
            maw._doing.ChangeTo(new BeginStrike());
            return maw._doing.Current;
        }
    }

    /// <summary>It picks its way to strike and starts out on its next turn.</summary>
    private sealed class BeginStrike : State<YappingMaw>
    {
        /// <inheritdoc/>
        public override State<YappingMaw> Step(YappingMaw maw)
        {
            maw._stretch = Pixels.Zero;
            maw._place = 0;
            maw._drawingBack = false;
            // The way it strikes is the nearest of eight to its bearing, counted round clockwise from straight up.
            maw._way = CartridgeAngles.EightWays[Turns.Wrap(QuarterTurn - maw._bearing + Turns.PerTurn / 16) * CartridgeAngles.EightWays.Count / Turns.PerTurn];
            maw.Play($"attack_{maw._way}", restart: true);
            maw._heldAt = maw.HeldOffset(maw._way);
            maw._doing.ChangeTo(new Striking());
            return maw._doing.Current;
        }
    }

    /// <summary>It darts out to full stretch and back.</summary>
    private sealed class Striking : State<YappingMaw>
    {
        /// <inheritdoc/>
        public override State<YappingMaw> Step(YappingMaw maw)
        {
            maw.Strike();
            return maw._doing.Current;
        }
    }

    /// <summary>It is back, and chews for a while on whom it caught.</summary>
    private sealed class DrawnBack : State<YappingMaw>
    {
        /// <inheritdoc/>
        public override State<YappingMaw> Step(YappingMaw maw)
        {
            if (maw._hold.Holds)
                maw.HoldSamus();
            maw._drawnBack = maw._drawnBack.Stepped();
            if (maw._drawnBack.IsRunning || maw.Room.Player.IsDying)
                return maw._doing.Current;
            maw._letsGoClosing = true;
            maw._cooldown = maw.Values.GrabCooldown;
            maw._drawnBack = Countdown.Of(maw.Values.RetractedHold);
            maw._doing.ChangeTo(new Watching());
            return maw._doing.Current;
        }
    }

    /// <summary>Moves its strike on by one update: out to full stretch and back, faster all the while.</summary>
    protected virtual void Strike()
    {
        SpeedCurve curve = _curve ?? throw new InvalidOperationException($"The Yapping Maw \"{Name}\" is not in a room.");
        Bend();
        Position = Along(Values.Links);
        Pixels speed = curve.SpeedAt(Math.Min(_place, (curve.Marks - 1) * SpeedCurve.PartsPerMark));
        _stretch += _drawingBack ? -speed : speed;
        _place += SpeedCurve.PartsPerMark;
        if (!_stretch.IsNegative)
        {
            if (_stretch.Whole >= Values.FullStretch)
            {
                _stretch = Pixels.FromWhole(Values.FullStretch);
                if (_drawingBack)
                    _place += SpeedCurve.PartsPerMark;
                _drawingBack = !_drawingBack;
            }

            if (_hold.Holds)
                HoldSamus();
            return;
        }

        _doing.ChangeTo(new DrawnBack());
        _cooldown = Values.GrabCooldown;
        string side = _way == "right" ? "right" : _way == "left" ? "left" : "straight";
        // Its cooldown follows once the strike's picture showing has had its time, as the cartridge changes the list
        // of its pictures and not the time left of the one showing ($A8:A5F1).
        PlayAfterStep(Oriented($"cooldown_{side}"));
        // Only one that strikes downward and bit straight across brings Samus along on the update it draws back; any
        // other leaves her where it last held her until its next update.
        if (_hold.Holds && StrikesDown && side != "straight")
            HoldSamus();
    }

    /// <summary>
    /// How far Samus is, and the bearing it would strike along, as the cartridge measures them. From 255 pixels away on
    /// either axis it measures by that axis alone, and its bearing is straight up; nearer, the distance is the whole
    /// pixels of two short products along its aim at her offsets folded onto the lower right, each axis's offset the
    /// radius of its own, and the bearing its aim at her. It measures from where it is, which after a strike is where the
    /// strike drew it back to and not its root, as the cartridge measures from the enemy's place ($A8:A238).
    /// </summary>
    /// <returns>How far off she is, in pixels, and the bearing toward her.</returns>
    protected virtual (int Distance, int Bearing) Measure()
    {
        int across = Target.X.Whole - Position.X.Whole, down = Target.Y.Whole - Position.Y.Whole;
        int farAcross = Math.Abs(across), farDown = Math.Abs(down);
        if (farAcross >= ShortProductReach)
            return (farAcross, QuarterTurn);
        if (farDown >= ShortProductReach)
            return (farDown, QuarterTurn);
        int folded = CartridgeAngles.AimAngle(farAcross, farDown);
        int distance = Math.Abs(CartridgeAngles.CircleSine(folded - QuarterTurn, farAcross).Whole)
            + Math.Abs(CartridgeAngles.CircleSine(folded, farDown).Whole);
        return (distance, CartridgeAngles.AimAngle(across, down));
    }

    /// <summary>
    /// Bends its four links for how far it has curled, as the cartridge does. Each link turns from a half turn by a
    /// quarter of the curl's whole steps for each link out, the mirrored way when its bearing lies in the turn's second
    /// half, on a circle whose radius across is half its reach and down a quarter, less where an uncurled link would lie.
    /// The bearing then turns a correction whose length is the link's offset across, for both of its parts. The eight
    /// offsets, link by link and across before down, take their corrections in one chain within 65536, each passing the
    /// end moving the next one a pixel further.
    /// </summary>
    protected virtual void Bend()
    {
        int curl = _stretch.Whole;
        if (curl < 0 || curl > Values.FullStretch)
            throw new InvalidOperationException($"The Yapping Maw \"{Name}\" bends with a curl of {curl}, outside 0 through {Values.FullStretch}.");
        int bendStep = curl / Values.CurlPerBendStep;
        int radius = _reach / 2;
        int baselineAcross = AcrossOf(HalfTurn, radius), baselineDown = DownOf(HalfTurn, radius / 2);
        bool mirrored = _bearing >= HalfTurn;
        bool passedEnd = false;
        for (int link = 0; link < Values.Links; link++)
        {
            int multiple = bendStep * (link + 1);
            int linkAngle = mirrored ? HalfTurn + multiple : HalfTurn - multiple;
            int across = Held(AcrossOf(linkAngle, radius) - baselineAcross);
            int down = Held(DownOf(linkAngle, radius / 2) - baselineDown);
            int correctionAcross = Held(AcrossOf(_bearing, across) - AcrossOf(0, across));
            int correctionDown = Held(DownOf(_bearing, across) - DownOf(0, across));
            (across, passedEnd) = Chained(across, correctionAcross, passedEnd);
            (down, passedEnd) = Chained(down, correctionDown, passedEnd);
            _linkAt[link] = PixelOffset.FromWhole(unchecked((short)across), unchecked((short)down));
        }
    }

    /// <summary>An offset as the cartridge holds it, within 65536: one backward as its complement.</summary>
    /// <param name="offset">The offset, in pixels, less than nothing for left or up.</param>
    /// <returns>The offset, from 0 to 65535.</returns>
    protected virtual int Held(int offset) => unchecked((ushort)offset);

    /// <summary>An offset held within 65536 moved by a correction, and a pixel more if the one before passed the end; notes whether this one does.</summary>
    /// <param name="offset">Where a link's end was reckoned along one axis, held within 65536.</param>
    /// <param name="correction">What it is moved by, held within 65536 too.</param>
    /// <param name="passedEnd">Whether the move before this one in the chain passed the end.</param>
    /// <returns>Where it is moved to, held within 65536, and whether this move passed the end.</returns>
    protected virtual (int Offset, bool PassedEnd) Chained(int offset, int correction, bool passedEnd)
    {
        int moved = offset + correction + (passedEnd ? 1 : 0);
        return (Held(moved), moved >= 65536);
    }

    /// <summary>A link's offset across for a turn and a length: its offset down a quarter turn behind.</summary>
    /// <param name="angle">How far the link has turned, in 256ths of a whole turn.</param>
    /// <param name="length">How far from the middle of the turn its end lies, in pixels.</param>
    /// <returns>How far across, in pixels, held within 65536.</returns>
    protected virtual int AcrossOf(int angle, int length) => DownOf(angle - QuarterTurn, length);

    /// <summary>
    /// A link's offset down for a turn and a length, as the cartridge reckons it: the fine sine read coarsely, reversed,
    /// along the length counted within 256, in whole pairs of pixels rounded down.
    /// </summary>
    /// <param name="angle">The turn, in 256ths of a whole one, counted round past either end.</param>
    /// <param name="length">How far from the middle of the turn the link's end lies, in pixels, of which only the part within 256 counts.</param>
    /// <returns>How far down, in pixels, held within 65536.</returns>
    protected virtual int DownOf(int angle, int length)
    {
        int wrapped = Turns.Wrap(angle);
        int share = CartridgeAngles.CoarseSizeOfFineSine(wrapped) * 2;
        int reversed = wrapped >= HalfTurn ? share : -share;
        return reversed * (length % 256) >> 9 << 1;
    }

    /// <summary>Where the <paramref name="link"/>th of its links is, the last being its mouth: the root, then each link's far end as last bent.</summary>
    /// <param name="link">Which place along its neck, 0 for the root through 4 for its mouth.</param>
    /// <returns>The place in the room.</returns>
    protected virtual PixelPosition Along(int link) => link == 0 ? _origin : _origin + _linkAt[link - 1];

    /// <summary>Keeps Samus in its mouth: at the whole pixel its hold puts her, with the part of a pixel she had.</summary>
    protected virtual void HoldSamus()
    {
        PixelPosition at = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole) + _heldAt;
        Engine.Actors.Player samus = Room.Player;
        samus.BeMovedTo(new PixelPosition(samus.Position.X.WithWhole(at.X.Whole), samus.Position.Y.WithWhole(at.Y.Whole)));

        // Each placing has a grapple line she has out drop her, which on her next update stands her where she is
        // within its hold, as the cartridge's sets the line to its dropped step; and it holds the view to following her
        // by twelve pixels and one more.
        if (samus is IGrapples { LineIsOut: true } held)
            held.DropFromLine();
        ((ICanBeSeized)samus).CapViewAsHeld();
    }

    /// <summary>Lets Samus go, if it holds her.</summary>
    protected virtual void LetGo() => _hold.LetGo();

    /// <summary>Lets Samus go once she has moved, where its chewing was over on this update.</summary>
    /// <param name="room">The room it is in.</param>
    public virtual void StepClosing(Engine.World.Room room)
    {
        if (!_letsGoClosing)
            return;
        _letsGoClosing = false;
        LetGo();
    }

    /// <summary>Where it holds Samus when it has struck the given way.</summary>
    /// <param name="way">The way's name, as "up_right"; one its data gives no place for is an error.</param>
    /// <returns>Where she is held, from its mouth.</returns>
    protected virtual PixelOffset HeldOffset(string way) =>
        _heldOffsets.TryGetValue(way, out PixelOffset offset) ? offset : throw new InvalidOperationException($"The Yapping Maw \"{Name}\" has no held offset for \"{way}\".");

    /// <summary>
    /// The name of a timeline that differs by which way it strikes: one that strikes downward has its own, named
    /// with "_down" after.
    /// </summary>
    /// <param name="timeline">The name without it, as "root" or "cooldown_left".</param>
    /// <returns>The timeline's name for the way it strikes.</returns>
    protected virtual string Oriented(string timeline) => StrikesDown ? timeline + "_down" : timeline;

    /// <summary>Puts its root and the links of its neck where they are.</summary>
    protected virtual void ShowNeck()
    {
        _link?.Step();
        _root?.Step();
        if (_root is not null && GetNodeOrNull<ActorVisual>("Root") is { } root)
        {
            root.Position = new Vector2(_origin.X.Whole - Position.X.Whole, _origin.Y.Whole + (StrikesDown ? -Values.RootDistance : Values.RootDistance) - Position.Y.Whole);
            root.Show(_root.Shown);
        }

        for (int link = 0; link < Values.Links; link++)
        {
            if (_link is null || GetNodeOrNull<ActorVisual>($"Link{link + 1}") is not { } visual)
                continue;
            // The links stay where they were last bent, as the mouth does.
            PixelPosition at = Along(link);
            visual.Position = new Vector2(at.X.Whole - Position.X.Whole, at.Y.Whole - Position.Y.Whole);
            visual.Show(_link.Shown);
            visual.SetShown(_linkPlaces[link] is not null);
        }
    }
}
