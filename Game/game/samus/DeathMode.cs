using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Game;

/// <summary>
/// Samus's death, from the update after her energy ran out to the game over screen, as the cartridge plays it.
/// <list type="number">
/// <item>One last update of play, time standing still for everything but her, after which she holds her beam and a
/// hurt's flicker ends.</item>
/// <item>Everything but her goes black, a part an update, play still going on beneath with time standing still; the
/// first of these updates changes nothing, and the update after the last part ends it: every sound is told to
/// stop, the music stops, the death's set of music is asked for and its piece behind it.</item>
/// <item>Nothing plays while the music's queue empties: she is shown as she was.</item>
/// <item>She takes up her death's pose, whose pictures move on for a while; then her colours flash between her
/// death's first two colourings; then, on the flash's last update, her suit begins to break up, each picture in the
/// colouring its step names, and from the update after its second picture first shows everything but her whitens,
/// a colour an update, to rest on its brightest but one. The update after the last picture shows the brightest and
/// nothing of her.</item>
/// <item>The screen goes black, and the game over screen follows.</item>
/// </list>
/// Each of its updates draws the update's random number, as the cartridge's main loop does whatever its mode: those
/// that play on beneath as the room opens it, the rest as they begin.
/// What is not her is covered by a colour laid over the whole screen, and she is shown over that cover as her own
/// picture shows her.
/// </summary>
/// <remarks>
/// Its data names the parts everything goes black in ("fade_parts"); the set of music and the piece asked for and
/// the turns of the music's queue the piece waits ("music_set", "music", "music_wait"); the updates the pose's
/// first picture shows ("pose_first_updates"); how long the pose is shown before the flash and how long the flash
/// lasts ("before_flash_updates", "flash_updates"); the updates before the flash's first colouring
/// ("flash_first_wait"), its colourings in turn, each a step of her death's colours shown for so many updates
/// ("flash"), and the step shown on its last update ("flash_last_shade"); the colours everything whitens through
/// ("whiteout"), the one it rests on ("whiteout_resting") and the last ("whiteout_last"); and the updates the last
/// black-out waits before each level ("final_fade_wait"). Her timelines give the pose ("dying_right",
/// "dying_left": a ball's picture and then the upright one, which a death not begun in a ball starts on) and the
/// suit's breaking up ("death_explosion"), drawn facing right and mirrored where she died facing left, each step of
/// which names the step of her death's colours it is shown in with the cue "shade:" and its number.
/// </remarks>
public partial class DeathMode : GameMode, Engine.Core.ITakes<Compatibility.SharedFadeCount>, Engine.Core.ITakes<Game.Settings.HudStyles>
{
    /// <summary>The session's styles of the HUD, handed as this is made.</summary>
    private Game.Settings.HudStyles _hudStyles = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Game.Settings.HudStyles>.Take(Game.Settings.HudStyles service) => _hudStyles = service;

    /// <summary>The session's count of steps the gradual fades share, handed as this is made.</summary>
    private Compatibility.SharedFadeCount _fadeCount = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Compatibility.SharedFadeCount>.Take(Compatibility.SharedFadeCount service) => _fadeCount = service;

    /// <summary>The data file of how her death is played.</summary>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "samus/death.json";

    /// <summary>The name of a step's cue that names the step of her death's colours it is shown in, its number following.</summary>
    private const string ShadeCue = "shade";

    /// <summary>The layer of the cover over everything but her: above the HUD, beneath the screen's darkness.</summary>
    private const int CoverLayer = 20;

    /// <summary>
    /// The terms play goes on beneath on: nothing follows from her empty energy again, the pause is refused, no
    /// service takes play, and the updates do not count toward the play time.
    /// </summary>
    private static readonly PlayTerms TimeStandingStill = new()
    {
        PlayerMayDie = false, PlayerMayBeSaved = false, MayPause = false, MayConverse = false, ServicesMayTakeOver = false, CountsPlayTime = false,
    };

    /// <summary>The updates her suit has been breaking up for after the one it began on, all of them once it has; none until it begins. A look of the HUD is told it (#5311).</summary>
    internal int? SuitBreaksFor => _stage.Current switch
    {
        BreakingUp when _breaking is { } breaking => breaking.Steps.Take(_breakStep + 1).Sum(step => step.Updates) - _breakLeft - 1,
        FinalBlackOut when _breaking is { } broken => broken.Steps.Sum(step => step.Updates) - 1,
        _ => null,
    };

    /// <summary>The play she died in, which is kept beneath her death and goes on through the first two stages.</summary>
    private readonly PlayingMode _playing;

    /// <summary>How her death is played, read as it takes control; null before.</summary>
    private DeathData? _data;

    /// <summary>The colour laid over everything but her: black and then the whiteout's. Null before her death takes control.</summary>
    private ScreenFade? _cover;

    /// <summary>What she is shown by over the cover, copying her own picture; null before her death takes control.</summary>
    private ActorVisual? _figure;

    /// <summary>How far her death has got, each stage of it a state of its own.</summary>
    private readonly StateMachine<DeathMode> _stage;

    /// <summary>The input of this update, as the step of its stage is given it.</summary>
    private GameInput _input = null!;

    /// <summary>The mode the step of its stage answered this update.</summary>
    private GameMode _next = null!;

    /// <summary>How many steps the black-out of everything but her has taken.</summary>
    private int _fadeSteps;

    /// <summary>Her death's pose: its pictures, the one shown and the updates it has left.</summary>
    private FrameTimeline? _pose;

    /// <summary>Which of the pose's pictures shows, by its place among them.</summary>
    private int _poseStep;

    /// <summary>How many more updates that picture shows; the last shows for as long as the pose does.</summary>
    private int _poseLeft;

    /// <summary>The updates left of the wait before the flash, and then of the flash.</summary>
    private int _left;

    /// <summary>Where the flash stands in its colourings, none shown yet at minus one, and the updates the one shown has left.</summary>
    private int _flashStep = -1;

    /// <summary>How many more updates the flash's colouring lasts, or, before the first, until it shows.</summary>
    private int _flashLeft;

    /// <summary>Her suit breaking up: its pictures, the one shown and the updates it has left.</summary>
    private FrameTimeline? _breaking;

    /// <summary>Whether its pictures are mirrored: she died facing left.</summary>
    private bool _breaksMirrored;

    /// <summary>Which of the breaking up's pictures shows, by its place among them.</summary>
    private int _breakStep;

    /// <summary>How many more updates that picture shows.</summary>
    private int _breakLeft;

    /// <summary>Whether everything but her whitens, and the colour it shows next.</summary>
    private bool _whitens;

    /// <summary>Which of the whiteout's colours everything but her shows next, by its place among them.</summary>
    private int _whiteout;

    /// <summary>Samus's death over <paramref name="playing"/>, on the update after her energy ran out.</summary>
    /// <param name="playing">The play she died in, which is not gone back to.</param>
    public DeathMode(PlayingMode playing)
    {
        _stage = new StateMachine<DeathMode>(this, new LastPass());
        ArgumentNullException.ThrowIfNull(playing);
        _playing = playing;
    }

    /// <inheritdoc/>
    public override GameMode? Keeps => _playing;

    /// <inheritdoc/>
    protected override void Enter()
    {
        _data = Session.Content.Data<DeathData>(DataFile);
        _cover = new ScreenFade { Name = "Cover", Layer = CoverLayer };
        AddChild(_cover);
        var above = new ScreenLayer { Name = "Samus", Layer = CoverLayer + 1 };
        AddChild(above);
        _figure = new ActorVisual { Name = "Figure" };
        above.AddChild(_figure);
        _figure.Bind(Session.Content);
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        _input = input;
        // Play stops part way through her death: from there the death's own updates open as play's did, and her energy on
        // the HUD rolls on to nought by them.
        if (_stage.Current is not (LastPass or BlackingOut))
        {
            Session.OpenUpdate();
            (_playing.Hud as Hud)?.RollOn(Session, _playing.Room);
        }
        _stage.Step();
        return _next;
    }

    /// <summary>One last update of play with time standing still, at whose end she is made ready.</summary>
    private sealed class LastPass : State<DeathMode>
    {
        /// <inheritdoc/>
        public override State<DeathMode> Step(DeathMode death)
        {
            GameInput input = death._input;
            var samus = (Samus)death.Session.Player;
            DeathData data = death._data ?? throw NotEntered();
            ScreenFade cover = death._cover ?? throw NotEntered();
        if (death._playing.PlayBeneath(input, TimeStandingStill) is { } elsewhere)
        {
            death._next = elsewhere;
            return death._stage.Current;
        }

        // The black-out begins, changing nothing yet, and she is made ready.
        cover.Cover(0, data.FadeParts);
        samus.SettleForDeath();
        death._stage.ChangeTo(new BlackingOut());
        death._next = death;
        return death._stage.Current;
        }
    }

    /// <summary>Everything but her goes black, play going on beneath.</summary>
    private sealed class BlackingOut : State<DeathMode>
    {
        /// <inheritdoc/>
        public override State<DeathMode> Step(DeathMode death)
        {
            GameInput input = death._input;
            var samus = (Samus)death.Session.Player;
            DeathData data = death._data ?? throw NotEntered();
            ScreenFade cover = death._cover ?? throw NotEntered();
        if (death._playing.PlayBeneath(input, TimeStandingStill) is { } elsewhere)
        {
            death._next = elsewhere;
            return death._stage.Current;
        }
        int parts = data.FadeParts;
        if (!death._fadeCount.TakeStep(parts))
        {
            // The first step shows everything as it was, and each after it a part darker, to black. When the
            // black-out is over is by the count every fade shares, which a fade cut short before it may
            // have left part way.
            cover.Cover(Math.Min(death._fadeSteps++, parts), parts);
        }
        else
        {
            cover.Cover(parts, parts);

            // The update after the last part: every library is told to stop, which no number of sounds
            // waiting turns away, and the death's music is asked for behind the stop and its set.
            death.Session.Sounds.StopAll(SoundPriority.Essential);
            death.Session.Sounds.RequestMusic("");
            Compatibility.CartridgeSounds.Of(death.Session).AskMusicSet(data.MusicSet);
            death.Session.Sounds.RequestMusic(data.Music, data.MusicWait);
            death._stage.ChangeTo(new WaitingForMusic());
        }

        death.ShowFigure(samus, shows: true);
        death._next = death;
        return death._stage.Current;
        }
    }

    /// <summary>She is shown as she was, alone, until no music asked for is still waiting.</summary>
    private sealed class WaitingForMusic : State<DeathMode>
    {
        /// <inheritdoc/>
        public override State<DeathMode> Step(DeathMode death)
        {
            var samus = (Samus)death.Session.Player;
            DeathData data = death._data ?? throw NotEntered();
        // Nothing plays and she is shown as she was. Once the music's queue is empty her death begins, to
        // be shown from the next update.
        if (!death.Session.Sounds.HasQueuedMusic)
            death.BeginDying(samus, data);
        death._next = death;
        return death._stage.Current;
        }
    }

    /// <summary>She is in her death's pose, its pictures moving on, before her colours flash.</summary>
    private sealed class BeforeFlash : State<DeathMode>
    {
        /// <inheritdoc/>
        public override State<DeathMode> Step(DeathMode death)
        {
            var samus = (Samus)death.Session.Player;
            DeathData data = death._data ?? throw NotEntered();
        // Her pose's pictures move on only through this wait.
        FrameTimeline pose = death._pose ?? throw NotEntered();
        if (--death._poseLeft <= 0 && death._poseStep < pose.Steps.Count - 1)
            death._poseLeft = pose.Steps[++death._poseStep].Updates;
        death.Show(samus, pose.Steps[death._poseStep], mirrored: false);
        if (--death._left == 0)
        {
            death._left = data.FlashUpdates;
            death._stage.ChangeTo(new Flashing());
        }
        death._next = death;
        return death._stage.Current;
        }
    }

    /// <summary>Her colours flash between the colourings of her death's flash.</summary>
    private sealed class Flashing : State<DeathMode>
    {
        /// <inheritdoc/>
        public override State<DeathMode> Step(DeathMode death)
        {
            var samus = (Samus)death.Session.Player;
            DeathData data = death._data ?? throw NotEntered();
        if (--death._left == 0)
        {
            // The flash's last update shows its last colouring, and her suit begins to break up: its first
            // picture is shown on this update, which counts as the first of that picture's.
            FrameTimeline breaking = death._breaking ?? throw NotEntered();
            samus.ShowDeathColours(data.FlashLastShade);
            (death._breakStep, death._breakLeft, death._whitens, death._whiteout) = (0, breaking.Steps[0].Updates, false, 0);
            death._stage.ChangeTo(new BreakingUp());
            death._next = death.StepBreakingUp(samus, data);
            return death._stage.Current;
        }

        if (--death._flashLeft == 0)
        {
            List<DeathFlashStepData> flash = data.Flash;
            death._flashStep = (death._flashStep + 1) % flash.Count;
            death._flashLeft = flash[death._flashStep].Updates;
            samus.ShowDeathColours(flash[death._flashStep].Shade);
        }

        death.ShowAsLastShown(samus, shows: true);
        death._next = death;
        return death._stage.Current;
        }
    }

    /// <summary>Her suit breaks up, and everything else whitens.</summary>
    private sealed class BreakingUp : State<DeathMode>
    {
        /// <inheritdoc/>
        public override State<DeathMode> Step(DeathMode death)
        {
            var samus = (Samus)death.Session.Player;
            DeathData data = death._data ?? throw NotEntered();
        // Everything but her shows the whiteout's next colour, and rests on the one its data says.
        if (death._whitens)
        {
            death.ShowWhiteout(samus, data, death._whiteout);
            death._whiteout = Math.Min(death._whiteout + 1, data.WhiteoutResting);
        }

        death._next = death.StepBreakingUp(samus, data);
        return death._stage.Current;
        }
    }

    /// <summary>Nothing of her is left, and the white screen goes black before the game over screen.</summary>
    private sealed class FinalBlackOut : State<DeathMode>
    {
        /// <inheritdoc/>
        public override State<DeathMode> Step(DeathMode death)
        {
        // The last black-out plays nothing: the screen darkens.
        death._next = death.Session.Darkness.Darken() ? Menus.GameOverMode.Of(death.Session, death._hudStyles) : death;
        return death._stage.Current;
        }
    }

    /// <summary>
    /// Her death begins: she takes up its pose, on the picture a ball begins it on or else its upright one, and the
    /// wait before the flash and the flash's own first wait begin.
    /// </summary>
    /// <param name="samus">Samus, whose facing chooses her timelines and whose form the picture begun on.</param>
    /// <param name="data">How long the pose's first picture, the wait and the flash's first wait last.</param>
    private void BeginDying(Samus samus, DeathData data)
    {
        samus.BeginDeathPose();
        string side = samus.Facing.Word();
        _pose = samus.Timelines.Get($"dying_{side}");
        _breaking = samus.Timelines.Get("death_explosion");
        _breaksMirrored = samus.Facing == Facing.Left;
        _poseStep = samus.Form == Player.Crawling ? 0 : _pose.Steps.Count - 1;
        _poseLeft = data.PoseFirstUpdates;
        _left = data.BeforeFlashUpdates;
        (_flashStep, _flashLeft) = (-1, data.FlashFirstWait);
        _stage.ChangeTo(new BeforeFlash());
    }

    /// <summary>
    /// One update of her suit breaking up. The picture shown moves on as its updates run out, in the colouring its
    /// step names, and the whitening begins from the update after the second picture first shows. The update after
    /// the last picture shows the whiteout's last colour and nothing of her, and the last black-out begins.
    /// </summary>
    /// <param name="samus">Samus, whose picture and colouring it changes.</param>
    /// <param name="data">The whiteout's last colour, and the pace of the last black-out.</param>
    /// <returns>This, which takes the next update too.</returns>
    private GameMode StepBreakingUp(Samus samus, DeathData data)
    {
        FrameTimeline breaking = _breaking ?? throw NotEntered();
        if (--_breakLeft == 0)
        {
            if (++_breakStep == breaking.Steps.Count)
            {
                ShowWhiteout(samus, data, data.WhiteoutLast);
                ShowAsLastShown(samus, shows: false);
                Session.Darkness.Restart(0, data.FinalFadeWait);
                _stage.ChangeTo(new FinalBlackOut());
                return this;
            }

            TimelineStep next = breaking.Steps[_breakStep];
            _breakLeft = next.Updates;
            _whitens = true;
            samus.ShowDeathColours(ShadeOf(next));
        }

        Show(samus, breaking.Steps[_breakStep], _breaksMirrored);
        return this;
    }

    /// <summary>The step of her death's colours a picture of the breaking up names.</summary>
    /// <param name="step">The picture's step of the timeline; one with no cue "shade:" throws.</param>
    private static int ShadeOf(TimelineStep step)
    {
        string cue = step.Cues.FirstOrDefault(cue => Engine.Actors.Cue.Of(cue).Name == ShadeCue)
            ?? throw new InvalidOperationException($"The picture {step.Picture} of Samus's death names no step of her death's colours.");
        return Engine.Actors.Cue.Of(cue).Whole(1);
    }

    /// <summary>Everything but her shows a colour of the whiteout, and her beams' colours whiten with it.</summary>
    /// <param name="samus">Samus, whose beams' colours are changed.</param>
    /// <param name="data">The whiteout's colours.</param>
    /// <param name="step">Which of them, by its place among them.</param>
    private void ShowWhiteout(Samus samus, DeathData data, int step)
    {
        ScreenFade cover = _cover ?? throw NotEntered();
        cover.Colour = new Color(data.Whiteout[step]);
        cover.Cover(1, 1);
        samus.ShowDeathWhiteout(step);
    }

    /// <summary>Shows her in a step of one of her death's timelines.</summary>
    /// <param name="samus">Samus, whose own picture is changed and then copied over the cover.</param>
    /// <param name="step">The step whose picture she takes.</param>
    /// <param name="mirrored">Whether that picture is shown mirrored left to right.</param>
    private void Show(Samus samus, TimelineStep step, bool mirrored)
    {
        samus.GetNode<SamusVisual>("Visual").TakeDyingStep(step, mirrored);
        ShowAsLastShown(samus, shows: true);
    }

    /// <summary>Shows her in the picture she last had, in her colours as they are now; or nothing of her.</summary>
    /// <param name="samus">Samus, whose own picture is copied over the cover.</param>
    /// <param name="shows">Whether anything of her is seen.</param>
    private void ShowAsLastShown(Samus samus, bool shows)
    {
        samus.GetNode<SamusVisual>("Visual").ShowDying(samus, shows);
        ShowFigure(samus, shows);
    }

    /// <summary>Shows over the cover what her own picture shows, where she is on the screen.</summary>
    /// <param name="samus">Samus, whose picture and place in the room are copied.</param>
    /// <param name="shows">Whether she is seen over the cover.</param>
    private void ShowFigure(Samus samus, bool shows)
    {
        ActorVisual figure = _figure ?? throw NotEntered();
        samus.GetNode<SamusVisual>("Visual").ShowEchoOn(samus, figure, shows);
        Vector2I corner = Session.Shown.CornerOf(Session.Camera);
        figure.Position = new Vector2(samus.Position.X.Whole - corner.X, samus.Position.Y.Whole - corner.Y);
    }

    /// <summary>The error thrown where her death is asked for what it has only once it has taken control.</summary>
    private static InvalidOperationException NotEntered() => new("Samus's death is stepped before it is entered.");
}
