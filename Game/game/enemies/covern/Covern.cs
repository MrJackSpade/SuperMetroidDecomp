using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Covern: a ghost of the Wrecked Ship. Unseen, it watches how Samus moves; when she has stood still for a while,
/// or kept one course for a moment, it appears ahead of her, flickering in, bobs there for a time, able to hurt and
/// be hurt, and fades away again.
/// </summary>
/// <remarks>
/// Its timeline is "floating". Its data lists its flicker under "flicker": each step's length in updates, and whether
/// the step leaves it shown. Its colours are changes of its pictures' colours: "dark", as it starts, and one for each
/// update's step of its "brightening" from the dark to white, its "materialising" from white into its own colours and
/// its "vanishing" to white; each ends on the update after its last step.
/// </remarks>
[ModOverridable]
public partial class Covern : Enemy
{
    /// <inheritdoc/>
    public override CovernValues Values => (CovernValues)base.Values;

    /// <inheritdoc/>
    protected override CovernValues NewValues() => new();

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Covern> _doing;

    /// <summary>A Covern, away.</summary>
    public Covern() => _doing = new StateMachine<Covern>(this, new Away(Countdown.Over));

    /// <summary>The name its colours are shown under.</summary>
    private const string FadeColours = "CovernFade";

    /// <summary>What it flickers by while it is coming into sight or going, as its data gives it.</summary>
    private Flicker _flicker = new([]);

    /// <summary>The colours it starts in, before it first appears.</summary>
    private ColourChange _dark = ColourChange.None;

    /// <summary>The steps of its colours from the dark to white, one an update.</summary>
    private ColourChange[] _brightening = [];

    /// <summary>The steps of its colours from white to its own.</summary>
    private ColourChange[] _materialising = [];

    /// <summary>The steps of its colours from its own to white.</summary>
    private ColourChange[] _vanishing = [];

    /// <summary>The updates Samus must still stand still for before it appears.</summary>
    private Countdown _still;

    /// <summary>The updates she must still keep her course for before it appears.</summary>
    private Countdown _steady;

    /// <summary>The steps its colours are on: its brightening, its materialising or its vanishing.</summary>
    private ColourChange[] _fade = [];

    /// <summary>The number of the next of those steps; past the last once all have shown.</summary>
    private int _fadeStep;

    /// <summary>Where Samus was when it last watched her, or as it finished appearing, in pixels.</summary>
    private (int X, int Y) _lastSamus;

    /// <summary>
    /// The way she has been moving, across and down: 1 for right or down, -1 for left or up, 0 for neither. One that has not
    /// appeared yet takes her as having moved up and to the left, as the cartridge's does, so its first watch counts her
    /// course anew for each way she is not moving so; once it has appeared it takes her as still.
    /// </summary>
    private (int X, int Y) _course = (-1, -1);

    /// <summary>
    /// Whether it has a box about where Samus last was to find her still within: not before it first watches her, nor
    /// on the first update it watches her after each appearance.
    /// </summary>
    private bool _hasStillBox;

    /// <inheritdoc/>
    public override bool IsHitBy(HitSide side) => _doing.Current is Bobbing && base.IsHitBy(side);

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _flicker = new Flicker(Values.Flicker.Select(step => (step.Updates, step.Shows)));
        _dark = ColourChange.From(Values.Dark);
        _brightening = [.. Values.Brightening.Select(ColourChange.From)];
        _materialising = [.. Values.Materialising.Select(ColourChange.From)];
        _vanishing = [.. Values.Vanishing.Select(ColourChange.From)];
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Play("floating");
        Visual?.SetShown(false);
        _doing.ChangeTo(new Away(Countdown.Of(Values.ReappearanceDelay + Values.FirstExtraDelay)));
        // It starts dark, and its first appearance brightens it from there.
        BeginFade(_brightening);
        if (Visual is { } visual)
            _dark.ShowOn(visual, FadeColours);
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        if (_doing.Current is Bobbing)
            base.Touch(part);
    }

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>It is gone for a while.</summary>
    /// <param name="wait">The updates it stays away for.</param>
    private sealed class Away(Countdown wait) : State<Covern>
    {
        /// <summary>The updates it stays away for.</summary>
        private Countdown _wait = wait;

        /// <inheritdoc/>
        public override State<Covern> Step(Covern covern) => Countdown.EndsOnStep(ref _wait) ? new Watching() : this;
    }

    /// <summary>Unseen, it watches how Samus moves.</summary>
    private sealed class Watching : State<Covern>
    {
        /// <inheritdoc/>
        public override State<Covern> Step(Covern covern)
        {
            covern.Watch();
            return covern._doing.Current;
        }
    }

    /// <summary>It flickers in, brightening to white where it is still dark.</summary>
    private sealed class Brightening : State<Covern>
    {
        /// <inheritdoc/>
        public override State<Covern> Step(Covern covern)
        {
            // It brightens from the dark to white once; already white, as it is after vanishing, it goes
            // straight on to its own colours.
            covern.StepFlicker();
            if (covern.StepFade(covern._brightening))
                return this;
            covern.BeginFade(covern._materialising);
            return new Materialising();
        }
    }

    /// <summary>It goes from white into its own colours, and its flicker plays out.</summary>
    private sealed class Materialising : State<Covern>
    {
        /// <inheritdoc/>
        public override State<Covern> Step(Covern covern)
        {
            bool settling = covern.StepFade(covern._materialising);
            covern.StepFlicker();
            if (covern._flicker.IsRunning || settling)
                return this;
            covern.Visual?.SetShown(true);
            covern.Velocity = new PixelVelocity(Pixels.Zero, Pixels.FromNumber(covern.Values.BobStartSpeed));
            covern._course = (0, 0);
            covern._lastSamus = (covern.Target.X.Whole, covern.Target.Y.Whole);
            covern._hasStillBox = false;
            return new Bobbing(Countdown.Of(covern.Values.VisibleUpdates), covern.Position.Y.Whole);
        }
    }

    /// <summary>It bobs where it appeared, able to hurt and be hurt.</summary>
    /// <param name="wait">The updates it bobs for.</param>
    /// <param name="appearedAtY">How far down the room it appeared, in pixels, which it bobs about.</param>
    private sealed class Bobbing(Countdown wait, int appearedAtY) : State<Covern>
    {
        /// <summary>The updates it bobs for.</summary>
        private Countdown _wait = wait;

        /// <inheritdoc/>
        public override State<Covern> Step(Covern covern)
        {
            covern.Position += new PixelOffset(Pixels.Zero, covern.Velocity.Y);
            Pixels pull = Pixels.FromNumber(covern.Values.BobQuickening);
            covern.Velocity = covern.Velocity.WithY(covern.Velocity.Y + (covern.Position.Y.Whole < appearedAtY ? pull : -pull));
            if (!Countdown.EndsOnStep(ref _wait))
                return this;
            covern.BeginFade(covern._vanishing);
            return new Vanishing();
        }
    }

    /// <summary>It fades to white, and is then gone.</summary>
    private sealed class Vanishing : State<Covern>
    {
        /// <inheritdoc/>
        public override State<Covern> Step(Covern covern)
        {
            if (covern.StepFade(covern._vanishing))
                return this;
            covern.Visual?.SetShown(false);
            return new Away(Countdown.Of(covern.Values.ReappearanceDelay));
        }
    }

    /// <summary>Starts its colours on the steps of <paramref name="fade"/>.</summary>
    /// <param name="fade">The steps, one an update.</param>
    protected virtual void BeginFade(ColourChange[] fade) => (_fade, _fadeStep) = (fade, 0);

    /// <summary>
    /// Shows its colours a step on along <paramref name="fade"/>, if they are on that fade's steps and it has one left,
    /// and returns whether they changed: a fade ends on the update they do not.
    /// </summary>
    /// <param name="fade">The steps, which must be the very ones its colours were started on.</param>
    /// <returns>True while the fade goes on.</returns>
    protected virtual bool StepFade(ColourChange[] fade)
    {
        if (!ReferenceEquals(_fade, fade) || _fadeStep >= fade.Length)
            return false;
        ColourChange colours = fade[_fadeStep++];
        if (Visual is { } visual)
            colours.ShowOn(visual, FadeColours);
        return true;
    }

    /// <summary>Watches Samus for one update, and appears if she has stood still, or kept one course, long enough.</summary>
    protected virtual void Watch()
    {
        (int X, int Y) samus = (Target.X.Whole, Target.Y.Whole);
        bool still = _hasStillBox && Math.Abs(samus.X - _lastSamus.X) <= 1 && Math.Abs(samus.Y - _lastSamus.Y) <= 1
            && samus.X - _lastSamus.X < 1 && samus.Y - _lastSamus.Y < 1;
        if (still)
        {
            if (Countdown.EndsOnStep(ref _still))
            {
                _course = (0, 0);
                Appear(samus);
                return;
            }
        }
        else
        {
            _still = Countdown.Of(Values.StillUpdates);
            int across = Math.Sign(samus.X - _lastSamus.X), down = Math.Sign(samus.Y - _lastSamus.Y);
            if (across != _course.X)
            {
                _course = (across, _course.Y);
                _steady = Countdown.Of(Values.SteadyCourseUpdates);
            }
            else if (down != _course.Y)
            {
                _course = (_course.X, down);
                _steady = Countdown.Of(Values.SteadyCourseUpdates);
            }
            else if (Countdown.EndsOnStep(ref _steady))
            {
                Appear(samus);
                return;
            }
        }

        _lastSamus = samus;
        _hasStillBox = true;
    }

    /// <summary>Appears ahead of Samus along her course, and starts flickering in.</summary>
    /// <param name="samus">Where she is, in pixels; with no course it appears right on her.</param>
    protected virtual void Appear((int X, int Y) samus)
    {
        // Heading up and to the right, it appears level with her: the cartridge's table has it so.
        // Only its whole pixels are put there: the part of a pixel its last bobbing left it at stays.
        int down = _course is (1, -1) ? 0 : _course.Y;
        Position = new PixelPosition(
            Position.X.WithWhole(samus.X + _course.X * Values.LeadDistance), Position.Y.WithWhole(samus.Y + down * Values.LeadDistance));
        _doing.ChangeTo(new Brightening());
        _flicker.Begin();
        _still = Countdown.Of(Values.StillUpdates);
        _steady = Countdown.Of(Values.SteadyCourseUpdates);
    }

    /// <summary>Moves its flicker on by one update: at the end of a step that shows it, it is shown.</summary>
    protected virtual void StepFlicker()
    {
        if (_flicker.Step())
            Visual?.SetShown(true);
    }
}
