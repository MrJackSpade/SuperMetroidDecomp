using Engine.Mods;
using System.Globalization;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Magdollite: a creature of lava. Its head watches Samus from the surface; when she comes within range it sinks,
/// and a pillar of lava with a hand on top rises as high as she stands and flings blobs of lava at her, then sinks
/// back, and the head comes up again.
/// </summary>
/// <remarks>
/// The head plays "idle_left", "idle_right", "submerge_left", "submerge_right", "emerge_left" and "emerge_right",
/// whose cues are "move:&lt;down&gt;", which moves the head, "pillar:&lt;down&gt;", which moves head and pillar,
/// "sink_and_show", "submerged", "restore", "surface_and_hide" and "surfaced". The visual named "Pillar" plays
/// "pillar_1" through "pillar_8". The visual named "Hand" plays "cap", "throw_left" and "throw_right", whose cues are
/// "throw_sound", "cooldown", "shift:&lt;across&gt;:&lt;down&gt;", "lava" and "thrown". Its shot is "lava". Its one
/// hurtbox grows to cover the whole of it, head to hand. It glows: "glow" lists the changes of its colours its glow
/// goes round through (<see cref="ColourChange"/>), each shown for "glow_updates", and "lava_glow" the same steps for
/// the lava it has thrown, which shows its thrower's glow while it flies. The list "grows_at_full_height" says, for
/// each place in a room's list of enemies, whether a pillar listed there grows one more length on reaching its full
/// height.
/// <para>
/// The cartridge lists it as three enemies in a row, its head, its rising body and the overlay that follows the
/// body, each with the creature's health, and carries a hit on any of them onto the two enemies listed after the
/// one struck: a part the hit destroyed deletes them outright. Shots and touches reach only the head, whose two are
/// its own body and overlay, so the creature dies whole. A power bomb's blast strikes the body and the overlay as
/// well, which nothing else can touch, and theirs reach past the creature: the enemies the room lists first and
/// second after its overlay (<see cref="ListedAfter"/>, <see cref="ListedSecondAfter"/>) are taken out of the room
/// with no death.
/// </para>
/// </remarks>
[ModOverridable]
public partial class Magdollite : Enemy
{
    /// <inheritdoc/>
    public override MagdolliteValues Values => (MagdolliteValues)base.Values;

    /// <inheritdoc/>
    protected override MagdolliteValues NewValues() => new();

    /// <summary>How fast its pillar rises and falls, as a number of pixels an update.</summary>
    [Export]
    public virtual double Speed { get; set; } = 1;

    /// <summary>How near across Samus must be, in pixels, for it to attack.</summary>
    [Export]
    public virtual int Range { get; set; } = 96;

    /// <summary>
    /// Where its pillar came in the original's list of the room's enemies, counting from nought. The original decides
    /// by this, and nothing else, whether a pillar that reaches its full height grows one last length there.
    /// </summary>
    [Export]
    public virtual int ListedAt { get; set; }

    /// <summary>
    /// The enemy the room lists first after its overlay, its last part, written by the rooms' generator; empty where
    /// that place holds nothing the Godot room places.
    /// </summary>
    [Export]
    public virtual NodePath ListedAfter { get; set; } = new();

    /// <summary>The enemy the room lists second after its overlay, written by the rooms' generator; empty as <see cref="ListedAfter"/> is.</summary>
    [Export]
    public virtual NodePath ListedSecondAfter { get; set; } = new();

    /// <summary>What its head is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Magdollite> _head;

    /// <summary>Makes it, in the first of its stages.</summary>
    public Magdollite()
    {
        _hand = new StateMachine<Magdollite>(this, new WaitingForAttack());
        _pillar = new StateMachine<Magdollite>(this, new Dormant());
        _head = new StateMachine<Magdollite>(this, new Waiting());
    }

    /// <summary>What its pillar is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Magdollite> _pillar;

    /// <summary>What its hand is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Magdollite> _hand;

    /// <summary>The height in the room it was placed at, in pixels, which its head and its pillar are put back by.</summary>
    private int _originY;

    /// <summary>The height in the room of its pillar's foot.</summary>
    private Pixels _pillarY;

    /// <summary>How many whole pixels the pillar has risen since it was let go, less what it has come back down.</summary>
    private int _risen;

    /// <summary>How many lengths long the pillar is; none until it is first let go.</summary>
    private int _lengths;

    /// <summary>Where in the room the hand is, in pixels.</summary>
    private (int X, int Y) _handAt;

    /// <summary>Where the hand was as its throw began, in pixels: its timeline's shifts are measured from there, and it goes back there after.</summary>
    private (int X, int Y) _throwFrom;

    /// <summary>The way it throws, settled as the throw begins.</summary>
    private Facing _throws;

    /// <summary>The updates left before the head next looks whether Samus is within range.</summary>
    private Countdown _cooldown;

    /// <summary>Whether its pillar and hand are seen: from the head's cue "sink_and_show" to its cue "surface_and_hide".</summary>
    private bool _partsShown;

    /// <summary>What steps the timeline of the pillar at its length; null until it has entered its room.</summary>
    private TimelinePlayer? _pillarPlayer;

    /// <summary>What steps the hand's timeline; null until it has entered its room.</summary>
    private TimelinePlayer? _handPlayer;

    /// <summary>Whether its pillar grows one more length on reaching its full height, as its data says for where it is listed.</summary>
    private bool _growsAtFullHeight;

    /// <summary>The steps of its glow, in the order it goes round through them.</summary>
    private readonly List<ColourChange> _glow = [];

    /// <summary>The same steps for the lava it throws, one for each of its own.</summary>
    private readonly List<ColourChange> _lavaGlow = [];

    /// <summary>The lava it has thrown that may still fly; what has ended is dropped as the glow next steps.</summary>
    private readonly List<Projectile> _lava = [];
    /// <summary>The round of colours it glows by; none until its data has been read.</summary>
    private ColourSteps? _round;

    /// <summary>Its glow going round its steps, by its own count of updates.</summary>
    protected virtual ColourSteps Round => _round ?? throw new InvalidOperationException($"The Magdollite \"{Name}\" is in no room.");

    /// <summary>The name its glow's colours are shown under.</summary>
    private const string GlowColours = "Glow";

    /// <summary>The health its rising body and its overlay have left: parts with health of their own that only a power bomb's blast strikes.</summary>
    private int _bodyHealth, _overlayHealth;

    /// <summary>
    /// A power bomb's blast strikes its overlay, then its rising body, before its head, as the blast sweeps the
    /// room's enemies last listed first.
    /// </summary>
    /// <param name="hit">The hit, whose kinds tell a power bomb's blast.</param>
    /// <param name="part">The collider of the creature's it met: its one hurtbox.</param>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        if (!IsDead && hit.Carries(new HitKind(Data.HitKinds.PowerBomb)))
            StrikeTrailingParts(hit, part);
        return base.TakeHit(hit, part);
    }

    /// <summary>
    /// The blast's hit on the overlay and on the rising body, each of which answers it as the head does and loses the
    /// hit's damage. A part the hit destroys deletes the two enemies listed after it: the overlay's are the two
    /// listed after the creature, and the body's are its own overlay and the first of those. (A part's own death, its
    /// burst and what it would drop, is not carried: the head's hit deletes both parts on the same blast.)
    /// </summary>
    /// <param name="hit">The blast's hit, whose damage each part with health left loses.</param>
    /// <param name="part">The collider it met, by which the reaction both parts share with the head is found.</param>
    protected virtual void StrikeTrailingParts(Hit hit, Collider part)
    {
        int damage = DamageOf(ReactionTo(hit, part), hit);
        if (damage <= 0)
            return;
        if (_overlayHealth > 0 && (_overlayHealth -= damage) <= 0)
        {
            TakeOut(ListedAfter);
            TakeOut(ListedSecondAfter);
        }

        if (_bodyHealth > 0 && (_bodyHealth -= damage) <= 0)
        {
            _overlayHealth = 0;
            TakeOut(ListedAfter);
        }
    }

    /// <summary>Takes the enemy at <paramref name="listed"/> out of the room with no death, if the room places one there and it still lives.</summary>
    /// <param name="listed">The path from this enemy to that one, as the room gives it; empty for none.</param>
    protected virtual void TakeOut(NodePath listed)
    {
        if (!listed.IsEmpty && GetNodeOrNull<Enemy>(listed) is { IsDead: false } next)
            next.BeTakenOut();
    }

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        List<bool> byPlace = Values.GrowsAtFullHeight;
        if (ListedAt < 0 || ListedAt >= byPlace.Count)
            throw new InvalidDataException($"A Magdollite's data says nothing of a pillar listed at {ListedAt}.");
        _growsAtFullHeight = byPlace[ListedAt];
        _glow.Clear();
        _glow.AddRange(Values.Glow.Select(ColourChange.From));
        _lavaGlow.Clear();
        _lavaGlow.AddRange(Values.LavaGlow.Select(ColourChange.From));
        if (_glow.Count == 0 || _lavaGlow.Count != _glow.Count)
            throw new InvalidDataException($"A Magdollite's data gives its glow {_glow.Count} steps and its lava's {_lavaGlow.Count}, where both go round through the same steps.");
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _bodyHealth = _overlayHealth = Values.MaxHealth;
        _originY = Position.Y.Whole;
        _pillarY = Pixels.FromWhole(_originY + Values.HiddenDepth);
        _handAt = (Position.X.Whole, _originY + Values.HiddenDepth);
        _cooldown = Countdown.Of(Values.AttackPollUpdates);
        Play(TowardPlayer == Facing.Left ? "idle_left" : "idle_right");
        _pillarPlayer = new TimelinePlayer(Timelines.Get("pillar_1"));
        _handPlayer = new TimelinePlayer(Timelines.Get("cap"));
        ShowPillarParts();
        // Its glow goes round from the moment its room is set up, and shows its first step at once.
        _lava.Clear();
        _round = ColourSteps.Round(_glow, Values.GlowUpdates, GlowColours);
        _round.GoTo(0);
        ShowGlow();
    }

    /// <summary>
    /// Moves its glow on: as the cartridge's glow steps once the enemies have had their update, each step shows from
    /// the update its time comes, counted from the room's setup.
    /// </summary>
    protected virtual void StepGlow()
    {
        if (Round.GoTo(Updates + 1))
            ShowGlow();
    }

    /// <summary>Shows the step of its glow it has come to on all of it and on the lava it has thrown that still flies.</summary>
    protected virtual void ShowGlow()
    {
        int step = Round.At;
        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>())
            Round.Now.ShowOn(visual, GlowColours);
        _lava.RemoveAll(lava => !IsInstanceValid(lava) || lava.HasEnded);
        foreach (Projectile lava in _lava)
            _lavaGlow[step].ShowOn(lava, GlowColours);
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        Cue parts = Cue.Of(cue);
        switch (parts[0])
        {
            case "move":
                Position += PixelOffset.FromWhole(0, Number(parts, 1));
                break;
            case "pillar":
                Position += PixelOffset.FromWhole(0, Number(parts, 1));
                _pillarY += Pixels.FromWhole(Number(parts, 1));
                break;
            case "sink_and_show":
                SetHeadAndPillar(_originY + Values.SunkDepth);
                _partsShown = true;
                break;
            case "submerged":
                _head.ChangeTo(new Submerged());
                break;
            case "restore":
                SetHeadAndPillar(_originY);
                break;
            case "surface_and_hide":
                SetHeadAndPillar(_originY + Values.SurfacedDepth);
                _partsShown = false;
                break;
            case "surfaced":
                _head.ChangeTo(new Surfaced());
                break;
            default:
                base.OnCue(cue);
                break;
        }
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        _head.Step();

        StepPillar();
        StepHand();
        ShowPillarParts();
        StepGlow();
    }

    /// <summary>It watches from the surface, and looks now and then whether Samus is within range.</summary>
    private sealed class Waiting : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            string side = magdollite.TowardPlayer.Word();
            magdollite.Play($"idle_{side}");
            if (magdollite._cooldown.IsRunning)
                return magdollite._head.Current;
            magdollite._cooldown = Countdown.Of(magdollite.Values.AttackPollUpdates);
            if (!magdollite.PlayerWithinAcross(magdollite.Range))
                return magdollite._head.Current;
            magdollite.Play($"submerge_{side}", restart: true);
            magdollite._head.ChangeTo(new Submerging());
            return magdollite._head.Current;
        }
    }

    /// <summary>It sinks, until its timeline's cue "submerged".</summary>
    private sealed class Submerging : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            return this;
        }
    }

    /// <summary>It has sunk, and lets the pillar go on its next turn.</summary>
    private sealed class Submerged : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            magdollite._pillar.ChangeTo(new Released());
            magdollite._head.ChangeTo(new WaitingForArm());
            return magdollite._head.Current;
        }
    }

    /// <summary>It stays under until the pillar has come back down.</summary>
    private sealed class WaitingForArm : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            return this;
        }
    }

    /// <summary>The pillar is back down, and it starts to come up on its next turn.</summary>
    private sealed class ArmLanded : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            string side = magdollite.TowardPlayer.Word();
            magdollite.Play($"emerge_{side}", restart: true);
            magdollite._head.ChangeTo(new Emerging());
            return magdollite._head.Current;
        }
    }

    /// <summary>It comes up, until its timeline's cue "surfaced".</summary>
    private sealed class Emerging : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            return this;
        }
    }

    /// <summary>It is up, and watches again from its next turn.</summary>
    private sealed class Surfaced : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            string side = magdollite.TowardPlayer.Word();
            magdollite.Play($"idle_{side}");
            magdollite._head.ChangeTo(new Waiting());
            return magdollite._head.Current;
        }
    }

    /// <summary>While a hurt holds its behaviour off, its glow still goes round.</summary>
    protected override void WhileHurt() => StepGlow();

    /// <summary>The whole number a cue carries after its name.</summary>
    /// <param name="parts">The cue, its name and what follows it.</param>
    /// <param name="at">Which part of the cue, the name being 0.</param>
    /// <returns>The number.</returns>
    protected virtual int Number(Cue parts, int at) => parts.Whole(at);

    /// <summary>How far above the pillar's foot the hand sits when the pillar is <paramref name="lengths"/> long.</summary>
    /// <param name="lengths">How many lengths the pillar is; none counts as one.</param>
    /// <returns>How far above, in pixels.</returns>
    protected virtual int HandAbove(int lengths) => Values.PillarLength / 2 + Values.PillarLength * Math.Max(1, lengths);

    /// <summary>Puts the head and the pillar's foot at one height.</summary>
    /// <param name="y">The height in the room, in whole pixels; each keeps the part of a pixel it had.</param>
    protected virtual void SetHeadAndPillar(int y)
    {
        Position = new PixelPosition(Position.X, Position.Y.WithWhole(y));
        _pillarY = _pillarY.WithWhole(y);
    }

    /// <summary>Moves the pillar on by one update: it rises to Samus's height, growing as it goes, and falls back shrinking.</summary>
    protected virtual void StepPillar()
    {
        _pillar.Step();
    }

    /// <summary>It is down, and waits for the head to let it go.</summary>
    private sealed class Dormant : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            return this;
        }
    }

    /// <summary>The head has let it go, and it is put at its start, one length long.</summary>
    private sealed class Released : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            magdollite._pillar.ChangeTo(new Rising());
            magdollite._risen = 0;
            magdollite._lengths = 1;
            magdollite._pillarY = magdollite._pillarY.WithWhole(magdollite._originY);
            return magdollite._pillar.Current;
        }
    }

    /// <summary>It rises, growing as it goes.</summary>
    private sealed class Rising : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            Pixels speed = Pixels.FromNumber(magdollite.Speed);
            int before = magdollite._pillarY.Whole;
            magdollite._pillarY -= speed;
            magdollite._risen += before - magdollite._pillarY.Whole;
            bool atMost = magdollite._risen >= magdollite.Values.MaximumRise;
            bool pastSamus = magdollite._pillarY.Whole - magdollite.HandAbove(magdollite._lengths) < magdollite.Target.Y.Whole;
            // At its full height the original asks something else: an answer that goes by where the pillar is listed.
            bool grows = magdollite._lengths < magdollite.Values.MostLengths && (atMost ? magdollite._growsAtFullHeight : magdollite._risen >= magdollite._lengths * magdollite.Values.PillarLength * 2);
            if (atMost || pastSamus)
                magdollite._pillar.ChangeTo(new AtApex());
            if (!grows)
                return magdollite._pillar.Current;
            magdollite._lengths++;
            magdollite._pillarY += Pixels.FromWhole(magdollite.Values.PillarLength);
            return magdollite._pillar.Current;
        }
    }

    /// <summary>It stands as high as Samus, or as it can, while the hand throws.</summary>
    private sealed class AtApex : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            return this;
        }
    }

    /// <summary>It sinks back, shrinking.</summary>
    private sealed class Falling : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            Pixels speed = Pixels.FromNumber(magdollite.Speed);
            int from = magdollite._pillarY.Whole;
            magdollite._pillarY += speed;
            magdollite._risen -= magdollite._pillarY.Whole - from;
            if (magdollite._risen <= 0)
            {
                magdollite._pillar.ChangeTo(new Dormant());
                magdollite._head.ChangeTo(new ArmLanded());
                return magdollite._pillar.Current;
            }

            if (magdollite._lengths <= 1 || magdollite._risen >= (magdollite._lengths - 1) * magdollite.Values.PillarLength * 2)
                return magdollite._pillar.Current;
            magdollite._lengths--;
            magdollite._pillarY -= Pixels.FromWhole(magdollite.Values.PillarLength);
            return magdollite._pillar.Current;
        }
    }

    /// <summary>Moves the hand on by one update: it rides the top of the pillar, and throws when the pillar is up.</summary>
    protected virtual void StepHand()
    {
        _cooldown = _cooldown.Stepped();
        _hand.Step();
    }

    /// <summary>It waits for the head to sink.</summary>
    private sealed class WaitingForAttack : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            if (magdollite._head.Current is Submerging or Submerged)
                magdollite._hand.ChangeTo(new RisingWithPillar());
            return magdollite._hand.Current;
        }
    }

    /// <summary>It flings its lava, until its timeline's cue "thrown".</summary>
    private sealed class Throwing : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            return this;
        }
    }

    /// <summary>It has thrown, and sends the pillar down on its next turn.</summary>
    private sealed class Thrown : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            magdollite._handPlayer = new TimelinePlayer(magdollite.Timelines.Get("cap"));
            magdollite._pillar.ChangeTo(new Falling());
            magdollite._hand.ChangeTo(new FallingWithPillar());
            magdollite._handAt = magdollite._throwFrom;
            return magdollite._hand.Current;
        }
    }

    /// <summary>It rides the pillar up, until the pillar stops.</summary>
    private sealed class RisingWithPillar : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            if (magdollite._pillar.Current is AtApex)
            {
                magdollite._throws = magdollite.TowardPlayer;
                magdollite._handPlayer = new TimelinePlayer(magdollite.Timelines.Get(magdollite._throws == Facing.Right ? "throw_right" : "throw_left"));
                magdollite._hand.ChangeTo(new Throwing());
                magdollite._throwFrom = magdollite._handAt;
            }
            else
            {
                magdollite._handAt = (magdollite._handAt.X, magdollite._pillarY.Whole - magdollite.HandAbove(magdollite._lengths));
            }

            return magdollite._hand.Current;
        }
    }

    /// <summary>It rides the pillar down, until the head watches again.</summary>
    private sealed class FallingWithPillar : State<Magdollite>
    {
        /// <inheritdoc/>
        public override State<Magdollite> Step(Magdollite magdollite)
        {
            if (magdollite._head.Current is Waiting)
                magdollite._hand.ChangeTo(new WaitingForAttack());
            else
                magdollite._handAt = (magdollite._handAt.X, magdollite._pillarY.Whole - magdollite.HandAbove(magdollite._lengths));
            return magdollite._hand.Current;
        }
    }

    /// <summary>Acts on one cue of the hand's timeline.</summary>
    /// <param name="cue">The cue as the timeline writes it: its name, and any numbers it carries after colons.</param>
    protected virtual void OnHandCue(string cue)
    {
        Cue parts = Cue.Of(cue);
        switch (parts[0])
        {
            case "throw_sound":
                // Heard while the hand is in the enemies' view, which reaches further below the screen than the screen.
                if (Room.IsInView(_handAt.X, _handAt.Y))
                    Sound(Values.ThrowSound);
                break;
            case "cooldown":
                _cooldown = Countdown.Of(Values.AttackCooldown);
                break;
            case "shift":
                _handAt = (_throwFrom.X + Number(parts, 1), _throwFrom.Y + Number(parts, 2));
                break;
            case "lava":
                Projectile lava = Fire("lava", PixelPosition.FromWhole(_handAt.X, _handAt.Y + Values.LavaDrop), new PixelVelocity(_throws.Toward(Shot("lava").Speed), Pixels.Zero));
                // Lava with no place free in the room is not thrown. What is thrown is in its thrower's glow from the
                // start, and goes round with it while it flies.
                if (lava.GetParent() != Room)
                    break;
                _lavaGlow[Round.At].ShowOn(lava, GlowColours);
                _lava.Add(lava);
                break;
            case "thrown":
                _hand.ChangeTo(new Thrown());
                break;
            default:
                throw Cue.Unknown(cue, $"The Magdollite \"{Name}\"'s hand");
        }
    }

    /// <summary>Moves the pillar's and hand's pictures on, puts them where they are, and sizes the hurtbox to cover head to hand.</summary>
    protected virtual void ShowPillarParts()
    {
        if (_pillarPlayer is not null && GetNodeOrNull<ActorVisual>("Pillar") is { } pillar)
        {
            FrameTimeline lengths = Timelines.Get($"pillar_{Math.Max(1, _lengths)}");
            if (_pillarPlayer.Timeline != lengths)
                _pillarPlayer = new TimelinePlayer(lengths);
            else
                _pillarPlayer.Step();
            pillar.SetShown(_partsShown);
            pillar.Position = new Vector2(0, _pillarY.Whole - Position.Y.Whole);
            pillar.Show(_pillarPlayer.Shown.Picture);
        }

        if (_handPlayer is not null)
        {
            foreach (string cue in _handPlayer.Step())
                OnHandCue(cue);
            if (GetNodeOrNull<ActorVisual>("Hand") is { } hand)
            {
                hand.SetShown(_partsShown);
                hand.Position = new Vector2(_handAt.X - Position.X.Whole, _handAt.Y - Position.Y.Whole);
                hand.Show(_handPlayer.Shown.Picture);
            }
        }

        if (EntityNode.ColliderOf(this, ColliderRole.Hurtbox) is not { } hurtbox)
            return;
        int reach = Math.Max(Position.Y.Whole - _handAt.Y + Values.ReachPastHand, Values.SmallestReach);
        hurtbox.Rect = new PixelRect(-hurtbox.Size.X / 2, -reach, hurtbox.Size.X, reach * 2);
    }
}
