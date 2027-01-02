using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Input;
using Engine.Shared;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// Shows Samus: the timeline for what she is doing, the way she faces and where she aims, in the colours she shows
/// (<see cref="SamusColours"/>), with her flicker after a hit. It is stepped once per update, after she has acted, and only shows; nothing
/// in play reads it.
/// </summary>
/// <remarks>
/// Her timelines are named for her look, then the way she faces, then her aim: "standing_right_up". Where she has no
/// timeline of the whole name, the one without the aim is used, and failing that the one of the look alone. While
/// her energy is low, a timeline of any of those names with "_low" after it is used before them, and wearing the
/// varia or the gravity suit, one with "_suited" after it before those. A step's own offset places its picture, as
/// in any timeline.
/// <para>
/// As her look changes from one to another, a timeline named for both, then the way she faces, is played once
/// between them if her data has one: "falling_to_standing_right" is her landing. It is only shown; what she is doing
/// has already changed.
/// </para>
/// </remarks>
public partial class SamusVisual : PlayerVisual
{
    /// <summary>
    /// Whether the step she is shown in has its picture mirrored left to right, which only those of her suit breaking
    /// up are: every other picture of her is drawn for the way she faces.
    /// </summary>
    private bool _shownMirrored;

    /// <summary>Where her two speed echoes stand in the room; null for one that is not there.</summary>
    private readonly PixelPosition?[] _echoes = new PixelPosition?[2];

    /// <summary>Which of the two is left behind her next.</summary>
    private int _nextEcho;

    /// <summary>How far the echoes move across each update as they close on her, less than nothing for left; none while they are not closing.</summary>
    private int _echoesLeaving;

    /// <summary>Where the arm cannon's cover lies at one step of a timeline: from her place, the way it aims, and whether in front of her body.</summary>
    /// <param name="At">Where its middle lies from her place, in pixels.</param>
    /// <param name="Aim">The way it aims, by which its pictures are found.</param>
    /// <param name="InFront">Whether it is drawn over her body, and not behind it.</param>
    private readonly record struct CoverPlace(Vector2I At, string Aim, bool InFront);

    /// <summary>How the arm cannon's cover is shown the way it aims.</summary>
    /// <param name="Pictures">Its pictures from slightly to fully open, by their paths.</param>
    /// <param name="Turn">What turns them to aim that way.</param>
    private sealed record CoverAim(IReadOnlyList<string> Pictures, PictureTurn Turn);

    /// <summary>The arm cannon's cover, once her data has been read; none before.</summary>
    private ActorVisual? _cover;

    /// <summary>How many updates what she has selected must stay the same before the cover moves, the changing one counted.</summary>
    private int _coverSteadyUpdates;

    /// <summary>Where the corner of the cover's picture lies from the cover's middle, in pixels.</summary>
    private Vector2I _coverOffset;

    /// <summary>What opens the cover while it is selected, by name.</summary>
    private readonly HashSet<string> _coverOpenedBy = new(StringComparer.Ordinal);

    /// <summary>How the cover is shown, by the way it aims, with as many pictures for each.</summary>
    private readonly Dictionary<string, CoverAim> _coverAims = new(StringComparer.Ordinal);

    /// <summary>Where the cover lies at each step of a timeline, by the timeline's name; null at a step that shows none.</summary>
    private readonly Dictionary<string, CoverPlace?[]> _coverPlaces = new(StringComparer.Ordinal);

    /// <summary>What she had selected as the cover last looked, and how many updates more it must stay so before the cover may move.</summary>
    private string _coverSelected = "";

    /// <summary>How many more updates what she has selected must stay so before the cover may move; none once it may.</summary>
    private int _coverUnsteady;

    /// <summary>The cover's picture, from slightly open to fully open, or -1 while it is closed; and whether it is opening (1), closing (-1) or still (0).</summary>
    private int _coverPicture = -1, _coverMoving;

    /// <summary>The look shown by how far she has rolled (her data's "ball_roll"), and the ball's radius; none before her data is read.</summary>
    private string _rollLook = "";

    /// <summary>The radius of the ball, in pixels, by which a distance rolled is a share of a turn.</summary>
    private int _rollRadius;

    /// <summary>How far the ball has rolled to the right in all, and where she was, and in which room, as it was last shown rolling; no place while she is not in its look.</summary>
    private Pixels _rolled;

    /// <summary>Where she was as the ball was last shown rolling; null while she is not in its look.</summary>
    private PixelPosition? _rolledFrom;

    /// <summary>The room she was in then: a change of it is no roll.</summary>
    private Engine.World.Room? _rolledIn;

    /// <summary>
    /// Reads the arm cannon's cover from her data ("arm_cannon"): "steady_updates", how many updates what she has
    /// selected must stay as it is before the cover opens or closes, the changing update counted; "opened_by", the
    /// selections that open it; "aims", by the way it aims, its "pictures", slightly, half and fully open, and the "turn"
    /// they are shown by, the number of a <see cref="PictureTurn"/>; "offset", where a picture's corner lies from the
    /// cover's middle, which it is turned about; and "places", by timeline, a group for each of its steps, empty
    /// where the step shows no cover, and otherwise the "x" and "y" of its middle from her place, its "aim" and whether it
    /// lies "in_front" of her body.
    /// </summary>
    /// <param name="data">"arm_cannon" in her data; read again, it leaves the cover closed.</param>
    public void ReadArmCannon(ArmCannonData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        _coverSteadyUpdates = data.SteadyUpdates;
        _coverOffset = new Vector2I(data.Offset.X, data.Offset.Y);
        _coverOpenedBy.Clear();
        foreach (string item in data.OpenedBy)
            _coverOpenedBy.Add(item);
        _coverAims.Clear();
        foreach ((string aim, ArmCannonAimData shown) in data.Aims)
        {
            var turn = (PictureTurn)shown.Turn;
            if ((turn & ~PictureTurns.Every) != 0)
                throw new InvalidDataException($"Samus's arm cannon turns the cover's pictures by {shown.Turn} aiming \"{aim}\", which is no turn of a picture.");
            _coverAims[aim] = new CoverAim([.. shown.Pictures], turn);
        }

        if (_coverAims.Values.Select(aim => aim.Pictures.Count).Distinct().Count() != 1)
            throw new InvalidDataException("Samus's arm cannon gives the cover's aims different numbers of pictures, or none.");
        _coverPlaces.Clear();
        foreach ((string timeline, List<ArmCannonPlaceData> steps) in data.Places)
        {
            _coverPlaces[timeline] = [.. steps.Select(step => step.Aim is { } aim
                ? new CoverPlace(
                    new Vector2I(step.X ?? throw NoPlace(timeline), step.Y ?? throw NoPlace(timeline)), aim, step.InFront ?? throw NoPlace(timeline))
                : (CoverPlace?)null)];
        }

        static InvalidDataException NoPlace(string timeline) =>
            new($"A step of the arm cannon's places in \"{timeline}\" gives an aim and not its x, y and whether it is in front.");

        (_coverSelected, _coverUnsteady, _coverPicture, _coverMoving) = ("", _coverSteadyUpdates, -1, 0);
        if (_cover is null)
        {
            // Behind her body to begin with, in front of her echoes.
            _cover = new ActorVisual { Name = "ArmCannon", Visible = false };
            AddChild(_cover);
            if (GetNodeOrNull<ActorVisual>("Picture") is { } picture)
                MoveChild(_cover, picture.GetIndex());
        }
    }

    /// <summary>
    /// Reads the ball's roll from her data ("ball_roll"): the "look" whose timelines are shown by how far she has
    /// rolled rather than played, and the ball's "radius" in pixels. Each such timeline is the ball turned through a
    /// whole turn, clockwise, over its steps, so the step shown is how far the ball's rim has rolled, a step for each
    /// share of its round.
    /// </summary>
    /// <param name="data">"ball_roll" in her data; a radius of nothing or less throws.</param>
    public void ReadBallRoll(BallRollData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        _rollLook = data.Look;
        _rollRadius = data.Radius;
        if (_rollRadius <= 0)
            throw new InvalidDataException("Samus's ball roll gives the ball no radius.");
    }

    /// <inheritdoc/>
    protected override void BeforeLook(Player player)
    {
        var samus = (Samus)player;
        StepCover(samus);
        _armOut = samus.IsShotHeld(samus.Input) ? ArmOutUpdates : Math.Max(_armOut - 1, 0);
    }

    /// <inheritdoc/>
    protected override string LookOf(Player player) => SamusLooks.Of((Samus)player);

    /// <inheritdoc/>
    protected override void LookSettled(Player player) => StepRoll((Samus)player);

    /// <summary>Riding an elevator she is drawn on the even counts of the clock only (#5082).</summary>
    /// <inheritdoc/>
    protected override bool MissesUpdate(Player player, bool onOddCount) => player.State is RidingElevatorState && onOddCount;

    /// <summary>
    /// Running, she shows the picture of the stride play counts her boost by, so her stride quickens through the boost's
    /// stages as play's does, however many pictures the timeline draws the stride in; in a spin play counts, its picture; as the ball, the ball turned as far as it has rolled.
    /// </summary>
    /// <inheritdoc/>
    protected override int? CountedStep(Player player)
    {
        var samus = (Samus)player;
        if (ShowsStride(samus))
            return samus.StrideShownIn(Played!.Timeline.Steps.Count);
        if (ShowsSpin(samus))
            return ((SpinJumpingState)samus.State).CountedStepOf(Played!.Timeline);
        if (!ShowsRoll())
            return null;

        // A whole turn of the ball is its round, shared out over the steps.
        int steps = Played!.Timeline.Steps.Count;
        double share = 2 * Math.PI * _rollRadius / steps;
        int turned = (int)Math.Floor(_rolled.ToNumber() / share) % steps;
        return turned < 0 ? turned + steps : turned;
    }

    /// <summary>
    /// Where her head is in the turn her picture shows, from -1, looking back the way she turns from, through 0, looking out of the
    /// screen, to 1, looking the way she turns to: by which of the turn's pictures she is shown in, a third of them each way and
    /// one facing out; a picture drawn in several parts (<see cref="TimelineStep.Part"/>) is one of them, whole. Null while her
    /// picture shows no turn.
    /// </summary>
    internal float? HeadTurn => Played is { } played && Shown is not null && TurningLooks.Any(look => Playing.StartsWith(look, StringComparison.Ordinal))
        ? (2 * WholeSteps(played.Timeline, played.StepIndex) - 1f) / WholeSteps(played.Timeline, played.Timeline.Steps.Count - 1) - 1 : null;

    /// <summary>How many whole steps of <paramref name="timeline"/> are begun by its step <paramref name="last"/>, that one counted.</summary>
    /// <param name="timeline">The timeline, whose steps may be parts of longer ones.</param>
    /// <param name="last">The step counted to, from 0.</param>
    private static int WholeSteps(FrameTimeline timeline, int last) => timeline.Steps.Take(last + 1).Count(step => step.Part.At == 0);

    /// <summary>The looks that show her turning about, on the ground, in the air and out of a walk backwards, which their timelines' names begin with.</summary>
    private static readonly string[] TurningLooks = ["turning_", "air_turning_", "moonwalk_jump_turn"];

    /// <summary>Play's own step of her is drawn for the way she faces, unmirrored, and takes her colours.</summary>
    /// <inheritdoc/>
    protected override void Colour(Player player, ActorVisual picture)
    {
        _shownMirrored = false;
        if (picture.ShownMirrored)
            picture.Mirror(false);
        ((Samus)player).Colours.ShowOn(picture);
    }

    /// <summary>After a hit she flickers, but not while she is thrown back or reads as holding a shine.</summary>
    /// <inheritdoc/>
    protected override bool Flickers(Player player) => base.Flickers(player) && !((Samus)player).ReadsAsHoldingShine;

    /// <inheritdoc/>
    protected override void AfterShown(Player player, ActorVisual picture, int step, bool flickers, bool flashes, bool onOddCount)
    {
        var samus = (Samus)player;

        // The cover is not shown on an elevator's ride, which draws her body alone, and it flickers after a hit
        // whatever she is doing; held steady, it goes by her body.
        ShowCover(samus, picture, samus.State is RidingElevatorState ? "" : Playing, step);
        if (_cover is { } cover)
            Flicker(cover, flashes ? samus.IsInvincible : flickers, flashes, onOddCount);
        StepEchoes(samus, picture);
    }

    /// <inheritdoc/>
    protected override void OnNothingShown() => _cover?.Show("");

    /// <summary>
    /// Leaves and moves her echoes. At full speed one of the two is left where she is every few updates, turn about,
    /// and while a shinespark flies, where she stood before it moved her. When she slows they close on her from behind,
    /// drawing level as they come, and are gone as they reach her. A shinespark's windup holds them until an update of
    /// it launches nothing, which sends them closing on her; its launch and its crash take them away.
    /// They are shown by the visuals "Echo1" and "Echo2", if her scene has them.
    /// </summary>
    /// <param name="samus">Samus, by whether she boosts, sparks or neither, and where she is now.</param>
    /// <param name="picture">Her body's picture, not looked at here.</param>
    private void StepEchoes(Samus samus, ActorVisual picture)
    {
        bool boosting = samus.IsBoosting && samus.State is not ShinesparkState;
        // Timed by the play time, not by the clock.
        bool due = samus.Room.Progress.PlayUpdates % samus.Values.EchoEvery == 0;
        if (samus.State is ShinesparkState { IsWindingUp: false } spark)
        {
            if (spark.FlownFrom is not { } from)
            {
                (_echoes[0], _echoes[1], _nextEcho, _echoesLeaving) = (null, null, 0, 0);
            }
            else if (due)
            {
                _echoes[_nextEcho] = from;
                _nextEcho = 1 - _nextEcho;
            }
        }
        else if (samus.State is ShinesparkState { SendsEchoesOff: false } && _echoesLeaving == 0)
        {
            // Winding up, until an update of it launches nothing, echoes that are not closing on her stay where they
            // were left; from then they close on her.
        }
        else if (boosting && _echoesLeaving == 0)
        {
            if (due)
            {
                _echoes[_nextEcho] = samus.Position;
                _nextEcho = 1 - _nextEcho;
            }
        }
        else if (_echoes[0] is not null || _echoes[1] is not null)
        {
            if (_echoesLeaving == 0)
                _echoesLeaving = samus.Facing == Facing.Left ? -samus.Values.EchoDepartureSpeed : samus.Values.EchoDepartureSpeed;
            for (int echo = 0; echo < _echoes.Length; echo++)
            {
                if (_echoes[echo] is not { } at)
                    continue;
                int y = at.Y.Whole, level = samus.Position.Y.Whole;
                if (y != level)
                    y += y < level ? samus.Values.EchoLevelling : -samus.Values.EchoLevelling;
                int x = at.X.Whole + _echoesLeaving;
                bool reached = _echoesLeaving < 0 ? x < samus.Position.X.Whole : x >= samus.Position.X.Whole;
                _echoes[echo] = reached ? null : PixelPosition.FromWhole(x, y);
            }

            if (_echoes[0] is null && _echoes[1] is null)
                (_nextEcho, _echoesLeaving) = (0, 0);
        }
        else
        {
            _echoesLeaving = 0;
        }

        for (int echo = 0; echo < _echoes.Length; echo++)
        {
            if (GetNodeOrNull<ActorVisual>($"Echo{echo + 1}") is not { } shown)
                continue;
            if (_echoes[echo] is not { } at || !samus.ShowsEchoes)
            {
                shown.Show("");
                continue;
            }

            ShowEchoOn(samus, shown, shows: true);
            shown.Position = new Vector2(at.X.Whole - samus.Position.X.Whole, at.Y.Whole - samus.Position.Y.Whole);
        }
    }

    /// <summary>
    /// Shows on <paramref name="echo"/> the whole picture her body last showed, in her colours: an echo of her repeats
    /// that and nothing of its own. It shows nothing when told not to, or before she has been shown.
    /// </summary>
    /// <param name="samus">Samus, whose colours it takes.</param>
    /// <param name="echo">What draws the echo, placed by whoever asks.</param>
    /// <param name="shows">Whether it shows on this update.</param>
    public void ShowEchoOn(Samus samus, ActorVisual echo, bool shows)
    {
        ArgumentNullException.ThrowIfNull(samus);
        ArgumentNullException.ThrowIfNull(echo);
        if (Shown is null || !shows)
        {
            echo.Show("");
            return;
        }

        ShowStepOn(samus, echo, Shown);
    }

    /// <summary>Shows on <paramref name="visual"/> the picture of the step she is shown in, mirrored where hers is, in her colours.</summary>
    /// <param name="samus">Samus, whose colours it takes.</param>
    /// <param name="visual">Her body's own picture, or what repeats it.</param>
    /// <param name="step">The step she is shown in.</param>
    private void ShowStepOn(Samus samus, ActorVisual visual, TimelineStep step)
    {
        visual.Show(step);
        if (visual.ShownMirrored != _shownMirrored)
            visual.Mirror(_shownMirrored);
        samus.Colours.ShowOn(visual);
    }

    /// <summary>Takes the step her death shows her in, outside play's own update, to be shown by <see cref="ShowDying"/>.</summary>
    /// <param name="step">The step of one of her timelines.</param>
    /// <param name="mirrored">Whether its picture is mirrored left to right.</param>
    public void TakeDyingStep(TimelineStep step, bool mirrored)
    {
        ArgumentNullException.ThrowIfNull(step);
        (Shown, _shownMirrored) = (step, mirrored);
    }

    /// <summary>
    /// Shows her as her death has her, outside play's own update: in the picture she last showed or her death has given
    /// her since (<see cref="TakeDyingStep"/>), in her colours as they are now, whole and with no echo of her; or
    /// nothing of her at all.
    /// </summary>
    /// <param name="samus">Samus, whose colours it takes.</param>
    /// <param name="shows">Whether anything of her is seen.</param>
    public void ShowDying(Samus samus, bool shows)
    {
        ArgumentNullException.ThrowIfNull(samus);
        if (GetNodeOrNull<ActorVisual>("Picture") is not { } picture)
            return;
        if (Shown is null || !shows)
        {
            picture.Show("");
        }
        else
        {
            ShowStepOn(samus, picture, Shown);
        }

        Flicker(picture, flickers: false, flashes: samus.Flashing, onOddCount: false);
        picture.Tint(Colors.White);
        _cover?.Show("");
        ClearEchoes();
        foreach (string echo in (string[])["Echo1", "Echo2"])
            GetNodeOrNull<ActorVisual>(echo)?.Show("");
    }

    /// <summary>
    /// Moves the arm cannon's cover on by one update, as the cartridge does every update she is shown. A change of
    /// what she has selected starts the wait again; once it is over, a cover not open or opening while what she has
    /// selected opens it begins to open, showing its first picture, and one open while nothing selected opens it
    /// begins to close, showing its last; a cover opening or closing shows its next picture each update, until open
    /// or closed, and is not looked at again until then.
    /// </summary>
    /// <param name="samus">Samus, by what she has selected.</param>
    private void StepCover(Samus samus)
    {
        if (_cover is null)
            return;
        string armed = samus._schemes.Armed(samus.Room.Session).Selected;
        if (armed != _coverSelected)
            (_coverSelected, _coverUnsteady) = (armed, _coverSteadyUpdates - 1);
        else if (_coverUnsteady > 0)
            _coverUnsteady--;

        int open = _coverAims.Values.First().Pictures.Count - 1;
        if (_coverMoving != 0)
        {
            _coverPicture += _coverMoving;
            if (_coverPicture == open || _coverPicture < 0)
                _coverMoving = 0;
            return;
        }

        bool opens = _coverOpenedBy.Contains(_coverSelected);
        if (_coverUnsteady > 0 || opens == _coverPicture >= 0)
            return;
        (_coverPicture, _coverMoving) = opens ? (0, 1) : (open, -1);
    }

    /// <summary>
    /// Shows the arm cannon's cover where step <paramref name="step"/> of the timeline named <paramref name="timeline"/>
    /// places it, in front of her body or behind it, in her colours; or nothing, while it is closed or the step shows
    /// no cover.
    /// </summary>
    /// <param name="samus">Samus, whose colours it takes.</param>
    /// <param name="picture">Her body's picture, which it is put before or behind.</param>
    /// <param name="timeline">The timeline's name; one with no places for the cover, empty say, shows none.</param>
    /// <param name="step">Which of the timeline's steps she is shown in, from 0.</param>
    private void ShowCover(Samus samus, ActorVisual picture, string timeline, int step)
    {
        if (_cover is not { } cover)
            return;
        if (_coverPicture < 0 || !_coverPlaces.TryGetValue(timeline, out CoverPlace?[]? places) || places[step] is not { } place)
        {
            cover.Show("");
            return;
        }

        // Moved to the other side of her picture when it lies the other way.
        if (cover.GetIndex() > picture.GetIndex() != place.InFront)
            MoveChild(cover, picture.GetIndex());
        CoverAim aim = _coverAims[place.Aim];
        cover.PictureOffset = _coverOffset;
        cover.Transform = Turned(aim.Turn, place.At);
        cover.Show(aim.Pictures[_coverPicture]);
        samus.Colours.ShowOn(cover);
    }

    /// <summary>
    /// How something that shows a picture about its own place lies for the picture to be turned by <paramref name="turn"/>
    /// there. It is a turn in noughts and ones, so every pixel of the picture lies on one of the room's; the whole of it is
    /// set at once, as a place set alone after it has the turn worked out again as an angle.
    /// </summary>
    /// <param name="turn">The turn, done as a picture's name is turned as it is read.</param>
    /// <param name="at">Where it lies, in whole pixels.</param>
    private static Transform2D Turned(PictureTurn turn, Vector2I at)
    {
        // Where the picture's own right and down point once its rows are its columns, before it is flipped.
        (Vector2 right, Vector2 down) = turn.HasFlag(PictureTurn.SwapAxes) ? (Vector2.Down, Vector2.Right) : (Vector2.Right, Vector2.Down);
        var flipped = new Vector2(turn.HasFlag(PictureTurn.FlipX) ? -1 : 1, turn.HasFlag(PictureTurn.FlipY) ? -1 : 1);
        return new Transform2D(right * flipped, down * flipped, at);
    }

    /// <summary>
    /// How many updates longer than its own a picture of hers is held that begins now: as play holds her timed changes'
    /// (<see cref="Player.PictureHold"/>), whatever she is doing, as the cartridge adds her liquid's delay to every picture
    /// of every pose ($90:82DC, #5060), but none while she faces out of the screen, where it takes the delay away ($90:818B).
    /// </summary>
    /// <inheritdoc/>
    protected override int HeldLonger(Player player, bool asChangeBegins) => SamusLooks.FacesOut((Samus)player) ? 0 : player.PictureHold(asChangeBegins);

    /// <summary>Whether her running look is shown by the picture of her stride play is at, rather than played by itself: while she runs, once any pictures passed through on the way into the run are done.</summary>
    /// <param name="samus">Samus, by whether she runs.</param>
    private bool ShowsStride(Samus samus) => !IsPassing && samus.State is RunningState;

    /// <summary>Whether her look is shown by how far she has rolled, rather than played by itself: as the ball, once any pictures passed through on the way into it are done.</summary>
    private bool ShowsRoll() => !IsPassing && _rollLook.Length > 0 && Look == _rollLook;

    /// <summary>
    /// Whether her spin's look is shown by the picture of the spin play counts, rather than played by itself: in the
    /// spin's own look, while play counts its pictures, once any pictures passed through on the way into it are done.
    /// Play holds each the longer in water as the cartridge does, and the look with it (#4501).
    /// </summary>
    /// <param name="samus">Samus, by the spin jump she is in, if she is in one.</param>
    private bool ShowsSpin(Samus samus) => !IsPassing && samus.State is SpinJumpingState { CountedPicture: not null } spin && Look == spin.Look;

    /// <summary>
    /// Rolls the ball on by how far she has moved across since she was last shown, while she is in its look: it turns
    /// only as she moves, and keeps its turn when she stops or leaves the look. Moving to another room, or into the
    /// look, is no roll.
    /// </summary>
    /// <param name="samus">Samus where she now is, in the room she now is in.</param>
    private void StepRoll(Samus samus)
    {
        if (_rollLook.Length == 0 || Look != _rollLook)
        {
            _rolledFrom = null;
            return;
        }

        if (_rolledFrom is { } from && ReferenceEquals(_rolledIn, samus.Room))
            _rolled += samus.Position.X - from.X;
        (_rolledFrom, _rolledIn) = (samus.Position, samus.Room);
    }

    /// <summary>Takes her echoes away at once, as switching the speed booster off on the pause screen does.</summary>
    public void ClearEchoes() => (_echoes[0], _echoes[1], _nextEcho, _echoesLeaving) = (null, null, 0, 0);


    /// <summary>
    /// The name of the timeline that shows her now, or empty when her data has none for it: by the way she faces and how
    /// she holds her weapon, with another in its stead for the suit she wears (she faces out of the screen in another
    /// pose) or for being short of energy (she breathes faster). Such a one never takes the place of a more exact
    /// timeline, so short of energy she still shows her aim.
    /// </summary>
    /// <inheritdoc/>
    protected override string TimelineFor(Player player, string look)
    {
        var samus = (Samus)player;
        bool suited = samus.SuitWorn != "power", low = samus.Inventory.Amount(Amounts.Energy) <= samus.Values.LowEnergy;
        string[] inItsStead = [.. suited && low ? ["_suited_low"] : (string[])[], .. low ? ["_low"] : (string[])[], .. suited ? ["_suited"] : (string[])[]];
        string Named(string of) => PlayerLooks.TimelineFor(samus.Timelines, of, samus.Facing.Word(), samus.HoldName, inItsStead);
        return look == JumpLook && (samus.IsPastTop || samus.IsFalling) && Named(JumpLook + Sinking) is { Length: > 0 } sinking ? sinking : FiringFor(samus, look) ?? Named(look);
    }

    /// <summary>What a timeline's name has after it that shows her arm held out to fire level where the look itself does not, as only a mod's does: her own looks have her cannon out already.</summary>
    private const string Firing = "_firing";

    /// <summary>How many updates her arm stays out once a shot is let go of.</summary>
    private const int ArmOutUpdates = 24;

    /// <summary>How many updates more her arm is out; none while it is at rest.</summary>
    private int _armOut;

    /// <summary>The timeline of <paramref name="look"/> with her arm out to fire, while it is out and aims level; null where there is none.</summary>
    /// <param name="samus">Samus.</param>
    /// <param name="look">The look she is in.</param>
    private string? FiringFor(Samus samus, string look) =>
        _armOut > 0 && samus.Aim == Aim.Forward && $"{look}_{samus.Facing.Word()}{Firing}" is var firing && samus.Timelines.Has(firing) ? firing : null;

    /// <summary>A shot fired as she lands or crouches brings her arm out at once, where the look has her arm out.</summary>
    /// <inheritdoc/>
    protected override bool CutsPassing(Player player, string passing)
    {
        ArgumentNullException.ThrowIfNull(passing);
        return !passing.EndsWith(Firing, StringComparison.Ordinal) && FiringFor((Samus)player, Look) is not null;
    }

    /// <summary>The look of a jump, and what its timelines' names have after it for the way down from its top, which a mod may draw otherwise than the way up.</summary>
    private const string JumpLook = "jumping", Sinking = "_sinking";

    /// <summary>On the way down from a jump's top she goes on down however she aims, and with her arm brought out or in she breathes on.</summary>
    /// <inheritdoc/>
    protected override bool GoesOnFrom(string from, string to)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        return from == to + Firing || to == from + Firing
            || from.StartsWith(JumpLook + Sinking, StringComparison.Ordinal) && to.StartsWith(JumpLook + Sinking, StringComparison.Ordinal);
    }
}
