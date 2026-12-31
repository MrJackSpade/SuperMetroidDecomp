using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// One of the three spikes in Kraid's belly. Once Kraid stands at its full height each, in its turn, pushes out of
/// the belly, flashes as it gathers, and fires across the room, to be loaded again after a while. A spike in flight
/// is a platform Samus can ride; its point knocks her back and hurts her, once for each time it comes out. A touch
/// of Kraid's arm sets the lowest one off at once.
/// </summary>
/// <remarks>It plays "budding" until Kraid has grown and "grown" after. As it gathers it shows, every other update,
/// the colours of its hurt flash ("hurt_colours") in place of Kraid's.</remarks>
[ModOverridable]
public partial class KraidLint : Enemy, IKraidPart
{
    /// <inheritdoc/>
    public override KraidLintValues Values => (KraidLintValues)base.Values;

    /// <inheritdoc/>
    protected override KraidLintValues NewValues() => new();

    /// <summary>How far below Kraid's place it sits, in pixels; above, when less than nothing.</summary>
    [Export]
    public virtual int Height { get; set; }

    /// <summary>How far right of Kraid's place it comes out, in pixels; left, when less than nothing.</summary>
    [Export]
    public virtual int EmergeOffset { get; set; }

    /// <summary>How many updates after Kraid has grown it first comes out.</summary>
    [Export]
    public virtual int InitialDelay { get; set; } = 64;

    /// <summary>Whether it is the one a touch of Kraid's arm sets off.</summary>
    [Export]
    public virtual bool FiresWhenArmTouched { get; set; }

    /// <summary>The Kraid it belongs to; null until its first turn finds him.</summary>
    private Kraid? _kraid;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<KraidLint> _phase;

    /// <summary>Makes it, in the first of its stages.</summary>
    public KraidLint()
    {
        _phase = new StateMachine<KraidLint>(this, new Inactive());
    }

    /// <summary>How many more updates it waits inside his belly, or gathers.</summary>
    private int _wait;

    /// <summary>How far it has come out of his belly, in pixels.</summary>
    private int _travel;

    /// <summary>
    /// Kraid's count of his spikes' settings back (<see cref="Kraid.LintsPlaced"/>) as it last took its height from him.
    /// Until he first sets them it lies where its room places it, as the cartridge's does.
    /// </summary>
    private int _placedAt;

    /// <summary>Whether it hurts no one and is met by no shot, from its striking Samus or flying too far left until it next comes out.</summary>
    private bool _harmless;

    /// <summary>Whether it is in sight.</summary>
    private bool _shown = true;

    /// <summary>Whether it has taken note that Kraid has grown.</summary>
    private bool _begun;

    /// <summary>Whether it has gone out of sight for Kraid's growing, which it does once.</summary>
    private bool _hiddenForGrowth;

    /// <summary>The colours of Kraid's parts, as Kraid last gave them.</summary>
    private ColourChange? _kraidColours;

    /// <summary>The colours last shown on it.</summary>
    private ColourChange? _coloursShown;

    /// <summary>The colours of its hurt flash, which it shows as it gathers.</summary>
    private ColourChange _flashColours = ColourChange.None;

    /// <summary>Whether it shows its flash's colours this update, in place of Kraid's.</summary>
    private bool _flashing;

    /// <summary>
    /// A shot lands on it until it has struck Samus or flown past where it can hurt, and is a dud there: it is harmed
    /// by none, and stands between her shots and Kraid. Out of sight as Kraid grows it is still met, as the
    /// cartridge's hidden spike still heeds Samus; harmless, it is met by nothing until it comes out again.
    /// </summary>
    /// <param name="side">The side the hit comes from.</param>
    public override bool IsHitBy(HitSide side) => !_harmless && base.IsHitBy(side);

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _flashColours = ColourChange.From(Values.HurtColours ?? throw new InvalidDataException("Kraid's lint must be given its hurt colours."));
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        Play("budding");
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        // Its point hurts by its own rule; the rest of it is only a platform.
    }

    /// <summary>
    /// Shows it in the colours of Kraid's parts at once, in place of those it showed before, unless it shows its
    /// flash's this update. A change is worked out for it by the picture it shows, so while it shows none it is shown
    /// none.
    /// </summary>
    /// <param name="colours">The change of colours Kraid's parts are in, kept until he gives another.</param>
    [ModName("take_kraids_colours")]
    public virtual void ShowColours(ColourChange colours)
    {
        ArgumentNullException.ThrowIfNull(colours);
        _kraidColours = colours;
        ShowColours();
    }

    /// <summary>A touch of Kraid's arm has the one it sets off fire at once, from its first turn on.</summary>
    public virtual void ArmTouched()
    {
        if (FiresWhenArmTouched && _kraid is not null)
            _phase.ChangeTo(new FireStage());
    }

    /// <summary>Shows it in its flash's colours or in Kraid's, whichever it shows this update.</summary>
    [ModName("show_own_colours")]
    protected virtual void ShowColours()
    {
        ColourChange? colours = _flashing ? _flashColours : _kraidColours;
        if (colours is null || Visual is not { } visual || visual.Picture.Length == 0 || ReferenceEquals(_coloursShown, colours))
            return;
        colours.ShowOn(visual, nameof(Kraid));
        _coloursShown = colours;
    }

    /// <summary>Has it show its flash's colours, or Kraid's again.</summary>
    /// <param name="flashing">Whether its flash's colours are shown, from now until it is told otherwise.</param>
    protected virtual void SetFlashing(bool flashing)
    {
        _flashing = flashing;
        ShowColours();
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (_kraid is null)
        {
            _kraid = GroupMembers.OfType<Kraid>().FirstOrDefault()
                ?? throw new InvalidOperationException($"The spike \"{Name}\" is in no group with a Kraid.");

            // Until Kraid has grown, his budding spikes lie behind every tile of the room, and so behind his body, which
            // lies just behind the tiles: at the depth of a room's backdrop, of which his room has none.
            if (!_kraid.HasGrown)
                (ZAsRelative, ZIndex) = (false, RoomDepth.Backdrop);
        }

        Kraid kraid = _kraid;
        if (!IsInstanceValid(kraid) || kraid.IsFinished)
        {
            Die();
            return;
        }

        if (_placedAt != kraid.LintsPlaced)
        {
            _placedAt = kraid.LintsPlaced;
            Position = new PixelPosition(Position.X, Pixels.FromWhole(kraid.Position.Y.Whole + Height));
        }

        if (kraid.HasBegunGrowing && !_hiddenForGrowth)
        {
            // As Kraid begins to rise to its full height its spikes go out of sight, until each next comes out.
            _hiddenForGrowth = true;
            ShowAsPlatform(false);
        }

        if (kraid.HasGrown && !_begun)
        {
            _begun = true;

            // Grown, they stand among the room's things, behind his grown body, and come out from behind his belly.
            RoomDepth.Stand(this, Standing.Behind);
            Play("grown");
            (_wait, _travel) = (InitialDelay, 0);
            _phase.ChangeTo(new Align());
        }

        StrikeSamus();
        _phase.Step();
    }

    /// <summary>It buds in his belly until Kraid has grown, and does nothing.</summary>
    private sealed class Inactive : State<KraidLint>
    {
        /// <inheritdoc/>
        public override State<KraidLint> Step(KraidLint lint)
        {
            return lint._phase.Current;
        }
    }

    /// <summary>It is inside his belly, moving with him, until its turn to come out.</summary>
    private sealed class Align : State<KraidLint>
    {
        /// <inheritdoc/>
        public override State<KraidLint> Step(KraidLint lint)
        {
            Kraid kraid = lint._kraid!;
            int halfWidth = lint.Body is { } body ? body.Rect.Width / 2 : 0;
            lint.SetX(kraid.PlaceBeforeStride.X.Whole - halfWidth);
            if (--lint._wait <= 0)
                lint._phase.ChangeTo(new Produce());
            return lint._phase.Current;
        }
    }

    /// <summary>It pushes out of his belly, a pixel an update.</summary>
    private sealed class Produce : State<KraidLint>
    {
        /// <inheritdoc/>
        public override State<KraidLint> Step(KraidLint lint)
        {
            Kraid kraid = lint._kraid!;
            int emerged = lint.EmergeOffset + kraid.PlaceBeforeStride.X.Whole - lint._travel;
            lint._harmless = false;
            lint.ShowAsPlatform(true);
            lint.SetX(emerged);
            if (++lint._travel >= lint.Values.EmergePixels)
            {
                lint._wait = lint.Values.ChargeUpdates;
                lint._phase.ChangeTo(new Charge());
            }
            return lint._phase.Current;
        }
    }

    /// <summary>It stands out of his belly, flashing as it gathers.</summary>
    private sealed class Charge : State<KraidLint>
    {
        /// <inheritdoc/>
        public override State<KraidLint> Step(KraidLint lint)
        {
            Kraid kraid = lint._kraid!;
            int emerged = lint.EmergeOffset + kraid.PlaceBeforeStride.X.Whole - lint._travel;
            // On the updates with an even count left it shows the flash's colours, and Kraid's on the others.
            lint.SetFlashing(lint._wait % 2 == 0);
            lint.SetX(emerged);
            if (--lint._wait > 0)
                return lint._phase.Current;
            lint._phase.ChangeTo(new FireStage());
            lint.Sound(lint.Values.FireSound);
            return lint._phase.Current;
        }
    }

    /// <summary>It flies across the room to the left.</summary>
    private sealed class FireStage : State<KraidLint>
    {
        /// <inheritdoc/>
        public override string Name => "Fire";

        /// <inheritdoc/>
        public override State<KraidLint> Step(KraidLint lint)
        {
            // It flies on through whatever is there and pushes no one ahead of it, as the cartridge's does not:
            // only Samus standing on it once it has moved goes with it, by its own way, as far as terrain lets her.
            var flown = new PixelOffset(-Pixels.FromNumber(lint.Values.FireSpeed), Pixels.Zero);
            lint.Position += flown;
            if (lint.IsRiddenByPlayer(Riding.FeetAbove))
                lint.ShiftPlayer(flown);
            if (lint.Position.X.Whole < lint.Values.HarmlessX)
                lint._harmless = true;
            if (lint.Position.X.Whole >= lint.Values.ReturnX)
                return lint._phase.Current;
            lint.ShowAsPlatform(false);
            (lint._wait, lint._travel) = (lint.Values.ReloadUpdates, 0);
            lint._phase.ChangeTo(new Align());
            return lint._phase.Current;
        }
    }

    /// <summary>Its point, meeting Samus, knocks her back and hurts her, and then is harmless until it comes out again.</summary>
    protected virtual void StrikeSamus()
    {
        Player samus = Room.Player;
        if (_harmless || !_shown || samus.IsInvincible)
            return;
        // Its point is the one column of pixels just left of where its data puts it, from as far above its height
        // as its data says, as tall as its data says.
        var point = new PixelRect(Position.X.Whole + Values.PointX - 1, Position.Y.Whole - Values.PointAbove, 1, Values.PointHeight);
        PixelRect body = samus.BodyRect;
        if (!body.Overlaps(point))
            return;
        ShiftPlayer(PixelOffset.FromWhole(-(body.Width / 2 + Values.KnockPastHalfSamus), 0));
        samus.TakeHit(new Hit(Values.ContactDamage, HitSide.Enemies, HitKind.Contact) { Direction = PixelOffset.FromWhole(-1, 0), Source = this }, samus.Hurtbox);
        _harmless = true;
    }

    /// <summary>Shows or hides it; hidden, it is no platform either.</summary>
    /// <param name="shown">Whether it is in sight and can be stood on.</param>
    protected virtual void ShowAsPlatform(bool shown)
    {
        _shown = shown;
        Visual?.SetShown(shown);
        if (Solid is { } solid)
            solid.Enabled = shown;
    }

    /// <summary>Puts it at a place across the room, at the height it is at.</summary>
    /// <param name="x">How far across, in whole pixels; the part of a pixel it has is kept, as the cartridge sets only the whole of its place, which its last flight left a half over.</param>
    protected virtual void SetX(int x) => Position = new PixelPosition(Position.X.WithWhole(x), Position.Y);
}
