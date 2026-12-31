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
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Spore Spawn: a great pod hanging on a stalk from the ceiling of its chamber. It lowers itself, then swings in a
/// figure of eight, shut tight, while the ceiling rains spores; every so often it stops and opens, and only then can
/// its core be hurt. Each hurt sends it swinging the other way, faster once it is weak, and shows how hurt it is in
/// its colours. Killed, it drifts back to the middle, hardens into a husk Samus can climb, and the ceiling above it
/// crumbles.
/// </summary>
/// <remarks>
/// Its timelines are "husk", "awaiting_descent", "fight_started", "open_and_stop", "close_and_move" and "death".
/// Their cues are "movement:&lt;idle|descending|moving|setup_death|dying&gt;"; "sway:&lt;radius&gt;:&lt;steps&gt;",
/// which sets how wide it swings and how many angle steps a swing turns each update, backwards when below nothing;
/// "spores:&lt;on|off&gt;"; "pose:&lt;name&gt;", which puts its parts where its data's "poses" have them under that
/// name (<see cref="ColliderPoses"/>); "shade:&lt;name&gt;", which shows it, its stalk and the room's own pictures in
/// the colours "hardening_colours" gives that step of its hardening; "widen", "reopen", "harden", "drops",
/// "hardening_dust" and "dying_explosion". "ceiling_crumble" is the change to the terrain that brings the ceiling above
/// it down as it dies (<see cref="PatchSequence"/>), which it keeps and does not play: what it tells of its room
/// (<see cref="ToldOfRoom"/>) plays the room's own file of it.
/// <code>
/// "poses": { "spore_spawn_ajar": { "core_takes_shots": true,
///            "colliders": { "UpperShell": { "left": -45, "top": -38, "width": 89, "height": 29 }, "Core": { ... } } } },
/// "health_shades": [ { "health": 770, "body": { ... }, "stalk": { ... } }, { "health": 0, "body": { ... }, "stalk": { ... } } ],
/// "hardening_colours": [ { "shade": "hardening_0", "body": { ... }, "stalk": { ... }, "room": { ... } } ],
/// "emitters": [ { "x": -96, "y": -104, "drift": "right" } ]
/// </code>
/// Its hurtboxes are "UpperShell", "LowerShell", "Core" and "Crown", and a shot that reaches several meets the first of
/// them in that order. Each has a hitbox named for it with "Touch" after, which Samus's touch meets, a pixel down
/// and right of the hurtbox as the cartridge meets the two. Only "Core" can be hurt, and only in a pose that says so; every other part turns shots away. A
/// pose that does not name a part leaves it switched off. "health_shades" lists, most health first, the changes of the
/// colours of its body ("body") and its stalk ("stalk") it shows from the first hurt of an opening on, by the least
/// health each is shown at (<see cref="ColourChange"/>); a step of its hardening ("hardening_colours") changes them in
/// place of that, and the room's own pictures ("room") with them. A room where it has been beaten is shown in the
/// colours of the last step of its hardening from the moment it is set up. The visuals "Stalk1" through "Stalk4" are
/// its stalk, ceiling end first, shown by the timeline "stalk" in its colours, and "Emitter1" through "Emitter4" the
/// places in the ceiling its spores come from, playing "emitter_closed" and "emitter_release", whose cue "spore" lets
/// the spore go; an emitter keeps the colours the fight began in. "emitters" gives each one's place from where Spore
/// Spawn hangs and the way its spores first drift. Its stalk and emitters go on while it flashes hurt. Its shot is
/// "spore".
/// </remarks>
[ModOverridable]
public partial class SporeSpawn : Boss
{
    /// <inheritdoc/>
    public override SporeSpawnValues Values => (SporeSpawnValues)base.Values;

    /// <inheritdoc/>
    protected override SporeSpawnValues NewValues() => new();

    /// <summary>
    /// His body is solid rock, as the cartridge draws it with the room's tiles, lit at its edges alone, and glows no more
    /// than the rock does (the owner's, 2026-12-03, #4401).
    /// </summary>
    protected override bool GlowsFaintly => false;

    /// <summary>Whether this is the husk left after the fight: solid, still and harmless.</summary>
    [Export]
    public virtual bool Husk { get; set; }

    /// <summary>
    /// What changes its room for it. It is told "dying" on the update of the shot that kills it: the floor that keeps
    /// the view from rising above its chamber lets go, if it is in the room (it is not in a randomizer game, where Samus
    /// may come in above the chamber, #5004), and the ceiling above it starts to come down. It is told "hardening_" and a step's number, counted from none in the order its data lists
    /// them, as it shows that step of its hardening: the room's own pictures are shown in the step's colours.
    /// </summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldOfRoom { get; set; } = [];

    /// <summary>
    /// How many places in the ceiling its scene shows spores coming from ("Emitter1" to "Emitter4"), which its data must
    /// give: no more than what its data is held to (<see cref="ReadValues"/>). What is kept for each emitter is sized
    /// by the emitters its data gives.
    /// </summary>
    private const int Emitters = 4;

    /// <summary>Its hurtboxes, in the order a shot meets them.</summary>
    private static readonly string[] Parts = ["UpperShell", "LowerShell", "Core", "Crown"];

    /// <summary>How many updates each emitter waits before it lets out another spore; at none it opens. Made as its values are read, a place for each emitter they give.</summary>
    private int[] _emitterWait = [];

    /// <summary>What each emitter plays; null for one that is not there. Made as its values are read.</summary>
    private TimelinePlayer?[] _emitterPlayers = [];

    /// <summary>Where each emitter is from the middle it swings about, and whether its spores first drift left.</summary>
    private readonly List<(PixelOffset Place, bool DriftsLeft)> _emitters = [];

    /// <summary>Whether its core can be hurt in each of its poses, by the pose's name.</summary>
    private readonly Dictionary<string, bool> _coreTakesShotsIn = new(StringComparer.Ordinal);

    /// <summary>The change to the terrain that brings the ceiling above it down as it dies; null until its values are read.</summary>
    private PatchSequence? _ceilingCrumble;

    /// <summary>The colours of its body and its stalk as hurt as it may be, most health first, by the least health each is shown at.</summary>
    private readonly HealthBands<(ColourChange Body, ColourChange Stalk)> _healthShades = new();

    /// <summary>Each step of its hardening, in turn: the step's name, and its body, its stalk and the room's own pictures in its colours.</summary>
    private readonly List<(string Shade, ColourChange Body, ColourChange Stalk, ColourChange Room)> _hardening = [];

    /// <summary>The word that has its room shown in the colours of each step of its hardening, by the step's number (<see cref="ToldOfRoom"/>).</summary>
    private string[] _hardeningWords = [];

    /// <summary>How it moves, each stage of it a state of its own.</summary>
    private readonly StateMachine<SporeSpawn> _moving;

    /// <summary>Makes it, in the first of its stages.</summary>
    public SporeSpawn()
    {
        _moving = new StateMachine<SporeSpawn>(this, new Idle());
    }

    /// <summary>Where the room placed it, in the middle of its chamber: what it swings about and dies at.</summary>
    private PixelPosition _centre;

    /// <summary>How far round its swing it is, as an angle.</summary>
    private int _angle;

    /// <summary>How wide it swings, in pixels from the middle.</summary>
    private int _radius;

    /// <summary>How far round its swing goes each update, in steps of an angle; the other way, where less than nothing.</summary>
    private int _turn;

    /// <summary>Whether no more spores are let out, as its timeline has it.</summary>
    private bool _sporesHeldBack;

    /// <summary>Whether its core has been hurt since it last opened, after which another hurt does not shut it again.</summary>
    private bool _hurtThisOpening;

    /// <summary>Whether it has been killed; it stays in the room as a husk.</summary>
    private bool _dying;

    /// <summary>Whether, killed, it has hardened into the husk, solid and met by shots again.</summary>
    private bool _hardened;

    /// <summary>Whether its core can be hurt in the pose it is in.</summary>
    private bool _coreTakesShots;

    /// <summary>What every link of its stalk plays; null until it is in its room.</summary>
    private TimelinePlayer? _stalk;

    /// <summary>
    /// What holds each link of its stalk's place among the room's places for what enemies launch, for good: on the
    /// cartridge each is a shot of its own. Null for a link the room had no place for, which is not there. Made as its
    /// values are read, a place for each link they give.
    /// </summary>
    private Effect?[] _stalkHolds = [];

    /// <summary>
    /// What holds each emitter's place among the room's places for what enemies launch, until it dies: on the cartridge
    /// each is a shot of its own. Null for an emitter the room had no place for, which is not there and lets out nothing.
    /// Made as its values are read.
    /// </summary>
    private Effect?[] _emitterHolds = [];

    /// <inheritdoc/>
    /// <remarks>Shots pass it from its death until it hardens; the husk turns them away.</remarks>
    public override bool IsHitBy(HitSide side) => (Husk || _hardened || !_dying) && base.IsHitBy(side);

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _emitters.Clear();
        _emitters.AddRange(Values.Emitters.Select(emitter =>
            (PixelOffset.FromWhole(emitter.X, emitter.Y), emitter.Drift switch
            {
                "left" => true,
                "right" => false,
                _ => throw new InvalidDataException($"A spore emitter drifts \"{emitter.Drift}\", neither \"left\" nor \"right\"."),
            })));
        if (_emitters.Count != Emitters)
            throw new InvalidDataException($"Spore Spawn must be given {Emitters} emitters.");

        // What is kept for each emitter and each link of its stalk is made here, of the sizes its values give: nothing
        // reads any of it before it is in its room.
        (_emitterWait, _emitterPlayers, _emitterHolds) = (new int[_emitters.Count], new TimelinePlayer?[_emitters.Count], new Effect?[_emitters.Count]);
        _stalkHolds = new Effect?[Values.StalkLinks];

        PoseColliders = ColliderPoses.From(Values.Poses, this);
        _coreTakesShotsIn.Clear();
        foreach ((string name, SporeSpawnPoseData pose) in Values.Poses)
            _coreTakesShotsIn[name] = pose.CoreTakesShots;
        _ceilingCrumble = PatchSequence.From(Values.CeilingCrumble);

        _healthShades.Clear();
        foreach (var shade in Values.HealthShades)
            _healthShades.Add(shade.Health, (ColourChange.From(shade.Body), ColourChange.From(shade.Stalk)));
        _hardening.Clear();
        _hardening.AddRange(Values.HardeningColours.Select(step => (step.Shade,
            ColourChange.From(step.Body), ColourChange.From(step.Stalk), ColourChange.From(step.Room))));
        _hardeningWords = [.. Enumerable.Range(0, Values.HardeningColours.Count).Select(step => $"hardening_{step}")];
        if (_hardening.Count == 0)
            throw new InvalidDataException("Spore Spawn must be given the steps of its hardening.");
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _centre = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
        _stalk = new TimelinePlayer(Timelines.Get("stalk"));
        AlwaysActive = true;
        // Its parts are nowhere until its first pose puts them.
        foreach (string part in Parts)
        {
            GetNode<Collider>(part).Enabled = false;
            GetNode<Collider>(part + "Touch").Enabled = false;
        }

        // Its stalk's links take their places as it is set up, the husk's as well, the lowest first and the one at the
        // ceiling last.
        for (int link = Values.StalkLinks - 1; link >= 0; link--)
            _stalkHolds[link] = HoldPlace();

        // Its stalk and the places its spores come from are things it launched and keeps by it, which the cartridge
        // draws behind Samus; the pod itself stands in front of her.
        foreach (string launched in new[] { "Stalk1", "Stalk2", "Stalk3", "Stalk4", "Emitter1", "Emitter2", "Emitter3", "Emitter4" })
        {
            if (GetNodeOrNull<ActorVisual>(launched) is { } visual)
                RoomDepth.Stand(visual, Standing.Hindmost);
        }

        if (Husk)
        {
            Play("husk");
            if (Solid is { } shell)
                shell.Enabled = true;
            ShowShellParts();
            // A room where it has been beaten, and the husk in it, are in the colours of its last step of hardening
            // from the moment it is set up, so through the door's passage too.
            ShowHardening(_hardening[^1].Shade);
            return;
        }

        if (Solid is { } inert)
            inert.Enabled = false;
        Play("awaiting_descent");
        Position -= PixelOffset.FromWhole(0, Values.StartRise);
        // Then its emitters take theirs, in order.
        for (int emitter = 0; emitter < _emitters.Count; emitter++)
        {
            _emitterHolds[emitter] = HoldPlace();
            if (_emitterHolds[emitter] is not null)
                _emitterPlayers[emitter] = new TimelinePlayer(Timelines.Get("emitter_closed"));
        }

        ShowShellParts();
    }

    /// <summary>Takes one of the room's places for what enemies launch, for a part of it; null when none is free.</summary>
    /// <returns>What holds the place; none when no place is free.</returns>
    protected virtual Effect? HoldPlace()
    {
        Effect place = Effect.HoldingPlace(Position);
        return Room.Spawn(place, from: this) ? place : null;
    }

    /// <inheritdoc/>
    protected override Reaction ReactionTo(Hit hit, Collider part)
    {
        Reaction reaction = base.ReactionTo(hit, part);
        if (part.Name != "Core" || !_coreTakesShots)
            return reaction.TakingNothing();

        // Its open core turns a beam that is not charged away unharmed, as the cartridge's core marks it without an
        // impact: no dud is shown, and a plasma beam flies on.
        return hit.Carries(new HitKind(HitKinds.Beam)) && !hit.Carries(new HitKind(HitKinds.Charged))
            ? reaction.TakingNothing() with { Touches = true }
            : reaction;
    }

    /// <inheritdoc/>
    protected override void OnHurt(Hit hit, Collider part) => ReactWhileFlashing();

    /// <inheritdoc/>
    protected override void OnAbsorbed(Hit hit, Collider part)
    {
        // A bomb on the open core, which does it no harm, still shuts it while an earlier hit's flash shows.
        if (part.Name == "Core" && _coreTakesShots && IsFlashing && hit.Carries(new HitKind(HitKinds.Bomb)))
            ReactWhileFlashing();
    }

    /// <summary>What a hit on its core does while it flashes hurt: it swings, faster once weak, and the first of an opening shuts it.</summary>
    protected virtual void ReactWhileFlashing()
    {
        _moving.ChangeTo(new Swinging());
        if (Health.Current < Values.FastSwingBelow)
            _turn = _turn < 0 ? -Values.FastSwayStep : Values.FastSwayStep;
        if (_hurtThisOpening)
            return;
        // The first hurt of each opening shuts it, sends it swinging the other way and shows how hurt it now is.
        _turn = -_turn;
        _hurtThisOpening = true;
        Play("close_and_move", restart: true);
        (ColourChange body, ColourChange stalk) = _healthShades.At(Health.Current);
        ShowColours(body, stalk);
    }

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        // The hit that kills it is a hit on its core like any other first: it is set swinging, the faster and the
        // other way as any such hit sets it, and with its hurt ended it swings one step on this turn before its
        // death moves it, as the cartridge answers the hit before it looks whether its health is gone.
        ReactWhileFlashing();
        _dying = true;
        _sporesHeldBack = false;
        // Its death begins at once, not when the flash of the hit that killed it is over, and ends any time the hit left
        // it unhittable for: that time would stand while it cannot be reached, and meet its hardened husk.
        EndHurt();
        BeUnhittableFor(0);
        // Everything the enemies have launched or left goes with its death, whatever it is and whoever made it:
        // spores, dust, blasts, drops. Only its stalk stays, for its death to show, and its emitters, which go next.
        foreach (IRoomEntity held in Room.PlaceHolders.Where(held => !_stalkHolds.Contains(held as Effect) && !_emitterHolds.Contains(held as Effect)).ToList())
            Room.Remove(held);
        // The places its spores came from go with them, and give back the room's places they held.
        for (int emitter = 0; emitter < _emitters.Count; emitter++)
        {
            _emitterPlayers[emitter] = null;
            GetNode<ActorVisual>($"Emitter{emitter + 1}").Show("");
            if (_emitterHolds[emitter] is { } held)
                Room.Remove(held);
            _emitterHolds[emitter] = null;
        }

        Play("death", restart: true);
        // The fight is won from this moment, though what is left of it stays where it is.
        RecordWon();
        // What it tells lets the view's floor go, where the room has it, and brings the ceiling above it down.
        this.Tell(ToldOfRoom, "dying");
        return false;
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        if (!Husk && !_dying)
            base.Touch(part);
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        Cue parts = Cue.Of(cue);
        switch (parts[0])
        {
            case "movement":
                _moving.ChangeTo(parts[1] switch
                {
                    "idle" => new Idle(),
                    "descending" => new Descending(),
                    "moving" => new Swinging(),
                    "setup_death" => new SetupDeath(),
                    "dying" => new Dying(),
                    _ => throw new InvalidOperationException($"Spore Spawn has no movement named \"{parts[1]}\"."),
                });
                break;
            case "sway":
                _radius = parts.Whole(1);
                _turn = parts.Whole(2);
                break;
            case "spores":
                _sporesHeldBack = parts[1] == "off";
                break;
            case "shade":
                ShowHardening(parts[1]);
                break;
            case "widen":
                if (_radius < Values.WidenedSwayLimit)
                    _radius += Values.SwayWidening;
                break;
            case "reopen":
                _hurtThisOpening = false;
                break;
            case "harden":
                Position = _centre;
                _hardened = true;
                if (Solid is { } shell)
                    shell.Enabled = true;
                break;
            case "drops":
                DropScattered(Drops, Values.DeathDrops, Engine.Shared.Scatter.From(Values.DropScatter), _centre);

                break;
            case "hardening_dust":
                // Its dust is one of the enemies' shots on the cartridge, which holds one of the room's places; its
                // explosions are not.
                SporeSpawnScatterData dust = Values.HardeningDustScatter;
                Scatter(Values.DustEffect, dust.AcrossDigits, dust.DownDigits, dust.Left, dust.Up, holdsPlace: true);
                Sound(Values.HardeningSound);
                break;
            case "dying_explosion":
                SporeSpawnScatterData explosion = Values.DyingExplosionScatter;
                Scatter(Values.ExplosionEffect, explosion.AcrossDigits, explosion.DownDigits, explosion.Left, explosion.Up);
                Sound(Values.ExplosionSound);
                break;
            default:
                throw new InvalidOperationException($"Spore Spawn's timeline \"{Playing}\" gives the cue \"{cue}\", which it does not know.");
        }
    }

    /// <summary>
    /// Shows it, its stalk and the room's own pictures, its level and its background, in the colours of a step of its
    /// hardening, at once: its own it shows itself, and the room's by telling what changes its room the step's number
    /// (<see cref="ToldOfRoom"/>).
    /// </summary>
    /// <param name="shade">The step's name in its data; one its data does not have throws.</param>
    protected virtual void ShowHardening(string shade)
    {
        for (int step = 0; step < _hardening.Count; step++)
        {
            (string name, ColourChange body, ColourChange stalk, _) = _hardening[step];
            if (name == shade)
            {
                ShowColours(body, stalk);
                this.Tell(ToldOfRoom, _hardeningWords[step]);
                return;
            }
        }

        throw new InvalidOperationException($"Spore Spawn has no step of its hardening named \"{shade}\".");
    }

    /// <summary>Shows its body and its stalk in other colours at once, in place of those it showed them in before.</summary>
    /// <param name="body">The change of its body's colours.</param>
    /// <param name="stalk">The change of its stalk's colours, shown on each link.</param>
    [ModName("show_own_colours")]
    protected virtual void ShowColours(ColourChange body, ColourChange stalk)
    {
        if (Visual is { } shown)
            body.ShowOn(shown, nameof(SporeSpawn));
        for (int link = 0; link < Values.StalkLinks; link++)
        {
            if (GetNodeOrNull<ActorVisual>($"Stalk{link + 1}") is { } visual)
                stalk.ShowOn(visual, nameof(SporeSpawn));
        }
    }

    /// <summary>Its core takes shots or not as the pose it has taken says.</summary>
    protected override void OnPoseTaken(string pose) => _coreTakesShots = _coreTakesShotsIn[pose];

    /// <inheritdoc/>
    protected override void Behave()
    {
        _moving.Step();

        if (!Husk && !_dying)
            ReleaseSpores();
        ShowShellParts();
    }

    /// <summary>It stays where it is.</summary>
    private sealed class Idle : State<SporeSpawn>
    {
        /// <inheritdoc/>
        public override State<SporeSpawn> Step(SporeSpawn sporeSpawn)
        {
            return this;
        }
    }

    /// <summary>It lowers itself to the middle of its chamber, where the fight starts.</summary>
    private sealed class Descending : State<SporeSpawn>
    {
        /// <inheritdoc/>
        public override State<SporeSpawn> Step(SporeSpawn sporeSpawn)
        {
            sporeSpawn.Position += PixelOffset.FromWhole(0, sporeSpawn.Values.DescentSpeed);
            if (sporeSpawn.Position.Y.Whole >= sporeSpawn._centre.Y.Whole)
                sporeSpawn.Play("fight_started", restart: true);
            sporeSpawn._angle = sporeSpawn.Values.SwingStartAngle;
            return sporeSpawn._moving.Current;
        }
    }

    /// <summary>It swings in its figure of eight.</summary>
    private sealed class Swinging : State<SporeSpawn>
    {
        /// <inheritdoc/>
        public override State<SporeSpawn> Step(SporeSpawn sporeSpawn)
        {
            // Across it swings once for every twice it swings up and down: a figure of eight.
            int behind = Turns.Wrap(sporeSpawn._angle - Turns.PerTurn / 4);
            sporeSpawn.Position = PixelPosition.FromWhole(
                sporeSpawn._centre.X.Whole + CartridgeAngles.CircleCosine(sporeSpawn._angle, sporeSpawn._radius).Whole,
                sporeSpawn._centre.Y.Whole + CartridgeAngles.CircleSine(behind * 2 + Turns.PerTurn / 2, sporeSpawn._radius - sporeSpawn.Values.VerticalSwayNarrowing).Whole);
            sporeSpawn._angle = Turns.Wrap(sporeSpawn._angle + sporeSpawn._turn);
            return sporeSpawn._moving.Current;
        }
    }

    /// <summary>Killed, it takes its way back to the middle.</summary>
    private sealed class SetupDeath : State<SporeSpawn>
    {
        /// <inheritdoc/>
        public override State<SporeSpawn> Step(SporeSpawn sporeSpawn)
        {
            int bearing = CartridgeAngles.AimAngle(sporeSpawn._centre.X.Whole - sporeSpawn.Position.X.Whole, sporeSpawn._centre.Y.Whole - sporeSpawn.Position.Y.Whole);
            sporeSpawn.Velocity = CartridgeAngles.VelocityAlong(bearing, sporeSpawn.Values.DeathDriftSpeed);
            return sporeSpawn._moving.Current;
        }
    }

    /// <summary>It drifts back to the middle, dust falling from the ceiling.</summary>
    private sealed class Dying : State<SporeSpawn>
    {
        /// <inheritdoc/>
        public override State<SporeSpawn> Step(SporeSpawn sporeSpawn)
        {
            sporeSpawn.Position += new PixelOffset(sporeSpawn.Velocity.X, sporeSpawn.Velocity.Y);
            if (Math.Abs(sporeSpawn.Position.X.Whole - sporeSpawn._centre.X.Whole) < sporeSpawn.Values.DeathArrivalWithin && Math.Abs(sporeSpawn.Position.Y.Whole - sporeSpawn._centre.Y.Whole) < sporeSpawn.Values.DeathArrivalWithin)
                sporeSpawn._moving.ChangeTo(new Idle());
            if (sporeSpawn.Room.Clock.Updates % sporeSpawn.Values.CeilingDustEvery == 0 && sporeSpawn.Values.CeilingDustEffect.Length > 0)
            {
                RandomDraw draw = sporeSpawn.Random.Draw();
                SporeSpawnScatterData dust = sporeSpawn.Values.CeilingDustScatter;
                sporeSpawn.LeaveEffect(sporeSpawn.Values.CeilingDustEffect, sporeSpawn._centre + PixelOffset.FromWhole(draw.Part(0, dust.AcrossDigits) - dust.Left, draw.Part(8, dust.DownDigits) - dust.Up));
            }

            return sporeSpawn._moving.Current;
        }
    }

    /// <summary>
    /// Its emitters and stalk are things of their own on the cartridge, which a hurt does not hold: while it flashes,
    /// still where it is, the emitters count down to their releases, drawing their numbers, and they and the stalk play
    /// on.
    /// </summary>
    protected override void WhileHurt()
    {
        if (!Husk && !_dying)
            ReleaseSpores();
        ShowShellParts();
    }

    /// <summary>Held off from outside, as by the grapple's line, its emitters and stalk go on as through a hurt.</summary>
    protected override void WhileHeldOff() => WhileHurt();

    /// <summary>
    /// Leaves an effect at a random place about itself: a fresh number gives how far across and down, within the given
    /// bit widths, less the centring. One that holds a place is not made when the room has none free, and is the
    /// cartridge's dust, gone on an update of its own that finds it outside the view its enemies count.
    /// </summary>
    /// <param name="effect">The data file of the effect's timeline; empty for none, a number being drawn all the same.</param>
    /// <param name="acrossBits">How many binary digits of the number, from its lowest, are how far across it lies, in pixels.</param>
    /// <param name="downBits">How many of its digits, from its ninth, are how far down.</param>
    /// <param name="centreAcross">What is taken off how far across.</param>
    /// <param name="centreDown">What is taken off how far down.</param>
    /// <param name="holdsPlace">Whether it holds one of the room's places for what enemies launch while it plays.</param>
    protected virtual void Scatter(string effect, int acrossBits, int downBits, int centreAcross, int centreDown, bool holdsPlace = false)
    {
        RandomDraw draw = Random.Draw();
        if (effect.Length == 0)
            return;
        PixelPosition at = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole) + PixelOffset.FromWhole(draw.Part(0, acrossBits) - centreAcross, draw.Part(8, downBits) - centreDown);
        Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, effect), at, holdsPlace, staysWithin: holdsPlace ? Compatibility.EnemyView.Extent : null));
    }

    /// <summary>Counts each emitter's wait down, and opens any whose wait has run out.</summary>
    protected virtual void ReleaseSpores()
    {
        if (_sporesHeldBack)
            return;
        for (int emitter = 0; emitter < _emitters.Count; emitter++)
        {
            // An emitter that is not there draws no number.
            if (_emitterHolds[emitter] is null)
                continue;
            if (_emitterWait[emitter] == 0)
            {
                _emitterPlayers[emitter] = new TimelinePlayer(Timelines.Get("emitter_release"));
                _emitterWait[emitter] = Random.Draw().Part(0, 9);
            }

            // The wait counts down past nothing and round again.
            _emitterWait[emitter] = (_emitterWait[emitter] - 1) & 0xFFFF;
        }
    }

    /// <summary>
    /// Puts its stalk and its emitters where they are, and lets go the spore of any emitter that has opened. The links
    /// of its stalk run from the ceiling to where it is now: the first at the ceiling, the others a quarter, a half and
    /// three quarters of the way from the stalk's bend.
    /// </summary>
    protected virtual void ShowShellParts()
    {
        _stalk?.Step();
        (int X, int Y) anchor = (_centre.X.Whole, _centre.Y.Whole - Values.StalkAnchorAbove);
        int across = Position.X.Whole - anchor.X, down = Position.Y.Whole - Values.StalkBodyGap - anchor.Y;
        for (int link = 0; link < Values.StalkLinks; link++)
        {
            if (_stalk is null || GetNodeOrNull<ActorVisual>($"Stalk{link + 1}") is not { } visual)
                continue;
            (int x, int y) = link switch
            {
                0 => (_centre.X.Whole, _centre.Y.Whole - Values.CeilingAbove),
                1 => (anchor.X + across / 4, anchor.Y + down / 4),
                2 => (anchor.X + across / 2, anchor.Y + down / 2),
                _ => (anchor.X + across / 4 + across / 2, anchor.Y + down / 4 + down / 2),
            };
            visual.Position = new Vector2(x - Position.X.Whole, y - Position.Y.Whole);
            visual.Show(_stalk.Shown);
            visual.SetShown(_stalkHolds[link] is not null);
        }

        for (int emitter = 0; emitter < _emitters.Count; emitter++)
        {
            if (_emitterPlayers[emitter] is not { } player || GetNodeOrNull<ActorVisual>($"Emitter{emitter + 1}") is not { } visual)
                continue;
            (PixelOffset place, bool driftsLeft) = _emitters[emitter];
            PixelPosition at = _centre + place;
            foreach (string cue in player.Step())
            {
                if (cue != "spore")
                    throw new InvalidOperationException($"An emitter of Spore Spawn's gives the cue \"{cue}\", which it does not know.");
                // The speed it is launched with only says which way it drifts.
                if (!Husk && !_dying)
                    Fire("spore", at, new PixelVelocity(Pixels.FromWhole(driftsLeft ? -1 : 1), Pixels.Zero));
            }

            visual.Position = new Vector2(at.X.Whole - Position.X.Whole, at.Y.Whole - Position.Y.Whole);
            // An emitter keeps the colours the fight began in.
            visual.Show(player.Shown);
        }
    }
}
