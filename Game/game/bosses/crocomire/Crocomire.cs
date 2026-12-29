using Engine.Mods;
using System.Globalization;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Crocomire: a great beast that cannot be hurt, only driven back. It lumbers toward Samus, spitting fire, and she
/// can never get past it. A shot in its open mouth knocks it back a step or more; driven far enough it steps onto a
/// bridge that gives way and drops it into acid, where it thrashes and melts. Its skeleton then comes down the
/// river, bursts through the spike wall behind Samus, and falls apart.
/// </summary>
/// <remarks>
/// <para>Its body's timelines are "idle_sway", "awaiting_hit", "step_forward", "step_forward_after_delay",
/// "step_back", "stepping_back", "projectile_attack", "near_spike_wall_charge", "back_off_from_spike_wall",
/// "power_bomb_reaction_mouth_fully_open", "power_bomb_reaction_mouth_partially_open",
/// "power_bomb_reaction_mouth_not_open", "bridge_collapsed", the melting ones its data's "melt_looks" name,
/// "skeleton_flowing_down_river", "skeleton_falling", "skeleton_falls_apart" and "dead". Their cues are
/// "step:&lt;pixels&gt;:&lt;always|unless_hit|on_screen&gt;" with ":dust" added for a step that raises dust;
/// "dust:&lt;across&gt;"; "fight", at which it decides what to do next; "maybe_projectile"; "shake";
/// "toward_spike_wall"; "skeleton_collapsed"; and "pose:" and a name, which puts its parts where its data's "poses"
/// have them (<see cref="ColliderPoses"/>). The visual "Tongue" plays "tongue" and, once it has begun to melt,
/// "tongue_melting". Its shots are "fire", "bridge_fragment" and "spike_piece". All its places are in the room's own
/// pixels.</para>
/// <para>Its pieces are "Part1" through "Part10", each a hurtbox of that name for a shot and a hitbox named for it with
/// "Touch" after for Samus, a pixel apart at their edges as the cartridge meets the two; a shot or Samus meets the
/// first of them, in that order, that it reaches. A pose says what each does: under "shots", "mouth" for the one a shot moves it by, "dust" for one a shot
/// bursts on, and "absorbed" or "plain" for one that swallows a shot; under "touches", "claw" for one that hurts and
/// knocks back, "plain" for one that only hurts, and "none"; and under "mouth" how far its mouth is open,
/// "fully_open", "partially_open" or "not_open", which picks how it answers a power bomb.</para>
/// <para>Its data also gives "volley", how far down each ball of fire of a volley is aimed over the "reach" to the
/// left; "spit", where its fire leaves it and the "first_step" it moves straight across before it takes its aim; "rumbles", the shakes of the hidden wall, each between a "return" and an
/// "extreme" height so many "repeats" times at a "speed"; "acid_script", what it does in the acid in order: "sink",
/// "pause", "rise", "wait:&lt;updates&gt;", "melt:&lt;shake&gt;:&lt;half period&gt;" with the "melt_updates" a melt
/// lasts, "sound:&lt;name&gt;" and "body:&lt;whole or a name in melt_looks&gt;"; "melt_looks", for each melting body
/// the timeline it shows at or below each height, lowest first; "bridge_fragments", where the pieces of the bridge
/// fall from, one an update; "spike_pieces", the pieces the spike wall breaks into; and "screens", the screens of its
/// room it shuts and opens: "behind_wall" and "arena", lists of them, "hidden_wall", "bridge_left" and "bridge", each
/// a column "x" and a row "y", and "bridge_left_shut_from_x", how far across Samus shuts the screen left of the bridge
/// while it fights.</para>
/// <para>It shows its looks (#5311) the cues "crocomire_bridge_crumbling" where a piece of its bridge breaks under it,
/// "crocomire_bridge_collapsing" at each place along the bridge as it gives way, "crocomire_melting" on each update it shows
/// itself melting in the acid, and "crocomire_skeleton_falls_apart" each time its skeleton does, the last two of itself as it
/// is then.</para>
/// </remarks>
[ModOverridable]
public partial class Crocomire : Boss, ILatchable, Rooms.IShownAtRest
{
    /// <inheritdoc/>
    public override CrocomireValues Values => (CrocomireValues)base.Values;

    /// <inheritdoc/>
    protected override CrocomireValues NewValues() => new();

    /// <summary>Whether this is the skeleton a room where it has been beaten shows: dead and still.</summary>
    [Export]
    public virtual bool Corpse { get; set; }

    /// <summary>How many times the bridge crumbles under its steps before it falls.</summary>
    [Export]
    public virtual int BridgeCrumbles { get; set; }

    /// <summary>
    /// The things of its room told what becomes of its arena, which change the room's terrain for it: "bridge_crumbles_1"
    /// and so on as it steps onto the bridge, "bridge_fell", "reached_the_wall" as its skeleton comes to the hidden wall,
    /// "broke_through", "skeleton_fell", "way_on_opened" and "carried_off".
    /// </summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldOfArena { get; set; } = [];

    /// <summary>The screens behind its wall, shut while it lives.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> BehindWallScreens { get; set; } = [];

    /// <summary>The screens from the left of its room to the one before the bridge, opened when it is beaten.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ArenaScreens { get; set; } = [];

    /// <summary>The screen of the hidden wall, shut as its skeleton comes to it.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> HiddenWallScreens { get; set; } = [];

    /// <summary>The screen left of the bridge.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> BridgeLeftScreens { get; set; } = [];

    /// <summary>The screen of the bridge.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> BridgeScreens { get; set; } = [];

    /// <summary>The music while its skeleton comes down the river, and once it is over, by name.</summary>
    [Export]
    public virtual string TensionMusic { get; set; } = "";

    /// <summary>Its solid body as its data sizes it, before the bridge gives way.</summary>
    private PixelRect _solidWhole;

    /// <summary>
    /// Whether it stands in Samus's way: solid to her, and something her grapple's line takes hold of. It does from
    /// its room's setup until she has come back to the wall its skeleton waits behind; never as a corpse.
    /// </summary>
    protected virtual bool StandsInHerWay => _dying.Current is Fighting or InAcid or FlowingDownRiver or WaitingBehindWall;

    /// <summary>Whether the grapple beam can take hold of it now: while it stands in her way, alive.</summary>
    public virtual bool CanBeLatched => StandsInHerWay && !IsDead;

    /// <summary>Where the grapple beam holds it: at its middle.</summary>
    public virtual PixelPosition LatchPoint => Position;

    /// <summary>Her grapple's line taking hold of it makes it flash, as a hit that hurt it does, and no more.</summary>
    /// <param name="at">Where the line took hold, which makes no difference to it.</param>
    public virtual void Latched(PixelPosition at) => FlashFor(Values.LatchedFlashUpdates);

    /// <summary>Called as the grapple beam lets go of it.</summary>
    public virtual void Unlatched()
    {
    }

    /// <summary>
    /// Puts its solid body as the fight has it: its whole size while it fights, as high as the acid leaves of it once
    /// the bridge has given way, and nothing once it no longer stands in her way.
    /// </summary>
    protected virtual void ShapeSolid()
    {
        Collider solid = Solid ?? throw new InvalidOperationException($"Crocomire \"{Name}\" has no solid collider.");
        solid.Enabled = StandsInHerWay;
        solid.Rect = _dying.Current is Fighting
            ? _solidWhole
            : new PixelRect(_solidWhole.Left, -Values.SinkingHalfHeight, _solidWhole.Width, Values.SinkingHalfHeight * 2);
    }

    // What it does in the acid, a step at a time.
    /// <summary>The kinds of step its data's script of the acid is made of.</summary>
    protected internal enum Acid
    {
        /// <summary>It sinks until it is as far down as it goes.</summary>
        Sink,

        /// <summary>It rests under the acid.</summary>
        Pause,

        /// <summary>It rises until it is as high as it comes.</summary>
        Rise,

        /// <summary>It stays where it is for a number of updates.</summary>
        Wait,

        /// <summary>It melts where it is, shaking from side to side.</summary>
        Melt,

        /// <summary>It makes a sound, which takes no update.</summary>
        Sound,

        /// <summary>It shows another body, further melted, which takes no update.</summary>
        Body,
    }

    /// <summary>One step of what it does in the acid. What a step's kind has no use for is nothing.</summary>
    /// <param name="Does">The kind of step.</param>
    /// <param name="Count">How many updates a wait or a melt lasts.</param>
    /// <param name="Shake">How far right a melt shakes it, in pixels.</param>
    /// <param name="ShakeHalfPeriod">How many updates a melt keeps it to one side before it shakes to the other.</param>
    /// <param name="Name">The name of the sound it makes, or of the body it shows: "whole", or one of its melting ones.</param>
    protected internal sealed record AcidStep(Acid Does, int Count, int Shake, int ShakeHalfPeriod, string Name);

    protected internal sealed record SpikePiece(int Depth, Pixels Growth, Pixels Most, int Fastest, string Sound);


    /// <summary>How far its mouth is open in each of its poses, by the pose's name: "fully_open", "partially_open" or "not_open".</summary>
    private readonly Dictionary<string, string> _mouthIn = new(StringComparer.Ordinal);

    /// <summary>How far down each ball of fire of a volley is aimed over <see cref="_volleyReach"/>, in pixels, in the order they are spat.</summary>
    private readonly List<int> _volley = [];

    /// <summary>
    /// The rattles of the wall it hides behind, in order: the heights it goes between, in pixels from where it stands; how
    /// many times over; and how many pixels it moves each update.
    /// </summary>
    private readonly List<(int Return, int Extreme, int Repeats, int Speed)> _rumbles = [];

    /// <summary>What it does in the acid, in order.</summary>
    private readonly List<AcidStep> _acidScript = [];

    /// <summary>For each melting body by name, the timeline it shows from each height in the room down, looked through in order.</summary>
    private readonly Dictionary<string, List<(int FromY, string Timeline)>> _meltLooks = new(StringComparer.Ordinal);

    /// <summary>How far across the room each piece of the fallen bridge starts, in pixels, in the order they fall.</summary>
    private readonly List<int> _fragmentXs = [];

    /// <summary>The pieces the spike wall breaks into, from its top down.</summary>
    private readonly List<SpikePiece> _spikePieces = [];

    /// <summary>How far left its fire is aimed at, in pixels, over which each ball falls or rises by its gradient.</summary>
    private int _volleyReach = 64;

    /// <summary>Where its fire leaves it, from its middle.</summary>
    private PixelOffset _spitFrom;

    /// <summary>How far across each ball of its fire moves on its first update, in whole pixels, before it takes its aim.</summary>
    private int _spitFirstStep;

    /// <summary>The fire spat in the last update, with the speed each is aimed at from its second update on.</summary>
    private readonly List<(CrocomireFire Fire, PixelVelocity Aimed)> _justSpat = [];

    /// <summary>The height in the room the pieces of the fallen bridge start at, in pixels.</summary>
    private int _fragmentY;

    /// <summary>The least speed a piece of the fallen bridge falls at.</summary>
    private Pixels _fragmentSlowestFall;

    /// <summary>The top of the spike wall, which its pieces start below.</summary>
    private PixelPosition _spikeWallTop;

    /// <summary>The speed down the spike wall's pieces start with; up, where less than nothing.</summary>
    private Pixels _pieceLaunchSpeed;

    /// <summary>The speed down the spike wall's pieces gain each update.</summary>
    private Pixels _pieceGravity;

    /// <summary>The height in the room the spike wall's pieces land at, in pixels.</summary>
    private int _pieceLandingY;

    /// <summary>What it is doing in the fight, each stage of it a state of its own.</summary>
    private readonly StateMachine<Crocomire> _phase;

    /// <summary>The timeline the stage of its fight chose as it was last asked, or none where what it shows plays on.</summary>
    private string? _decided;

    /// <summary>How far its end has gone, each stage of it a state of its own.</summary>
    private readonly StateMachine<Crocomire> _dying;

    /// <summary>Makes it, in the first of its stages.</summary>
    public Crocomire()
    {
        _phase = new StateMachine<Crocomire>(this, new Dormant());
        _dying = new StateMachine<Crocomire>(this, new Fighting());
    }

    /// <summary>How many steps it has yet to be driven back, or, set off by a power bomb, to charge.</summary>
    private int _steps;

    /// <summary>Whether a shot in its mouth has yet to be answered at the next "fight" cue.</summary>
    private bool _hitPending;

    /// <summary>How many balls of the volley under way it has spat.</summary>
    private int _shotsSpat;

    /// <summary>How many places along the bridge have crumbled under it since it last stepped onto it; none again once it is off it.</summary>
    private int _approachStages;

    /// <summary>The number of the step of <see cref="_acidScript"/> it is on.</summary>
    private int _acidStep;

    /// <summary>The updates left of whatever wait it is in: a step in the acid, or one between the parts of its end.</summary>
    private int _wait;

    /// <summary>How many more updates its timeline stands still for a shot in its mouth.</summary>
    private int _hold;

    /// <summary>How fast it moves up or down in the acid, whichever it is doing.</summary>
    private Pixels _downSpeed;

    /// <summary>How much that speed changes by each update, which itself grows.</summary>
    private Pixels _downQuickening;

    /// <summary>How many updates until the acid is next heard burning it.</summary>
    private int _acidSoundIn = 1;

    /// <summary>How many updates until the acid next smokes about it.</summary>
    private int _acidSmokeIn = 1;

    /// <summary>The number of the rattle of <see cref="_rumbles"/> the wall is in.</summary>
    private int _rumble;

    /// <summary>How many more times the wall goes through the rattle it is in.</summary>
    private int _rumbleRepeats;

    /// <summary>How far the wall stands from its own place now, in pixels, down positive.</summary>
    private int _rumbleOffset;

    /// <summary>Whether the wall is on its way to its rattle's extreme, or back.</summary>
    private bool _rumbleToExtreme;

    /// <summary>Whether its timeline has given the cue that its skeleton has fallen apart.</summary>
    private bool _skeletonCollapsed;

    /// <summary>How far its mouth is open in the pose it is in, by which its answer to a power bomb is chosen.</summary>
    private string _mouth = "not_open";

    /// <summary>The body it shows in the acid: "whole", or the name in <see cref="_meltLooks"/> of a melting one.</summary>
    private string _acidBody = "whole";

    /// <summary>How far across the room it was as the melt under way began, in pixels, which its shake is about.</summary>
    private int _meltBaseX;

    /// <summary>How many updates it has spent melting, all its melts together: its shake goes on from one to the next.</summary>
    private int _meltedFor;

    /// <summary>How many pieces of the fallen bridge have been let fall.</summary>
    private int _fragmentsFallen;

    /// <summary>Its tongue's timeline, which runs on its own; null for a corpse, which has no tongue.</summary>
    private TimelinePlayer? _tongue;

    /// <summary>How far the wall it hides behind is rattled up or down this update, in pixels; zero when it is not.</summary>
    public virtual int WallRumble => _dying.Current is Rumbling ? _rumbleOffset : 0;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        PoseColliders = ColliderPoses.From(Values.Poses, this);
        _mouthIn.Clear();
        foreach ((string name, CrocomirePoseData pose) in Values.Poses)
        {
            foreach (string part in (pose.Shots ?? []).Keys)
            {
                if (pose.Touches is not { } touches || !touches.ContainsKey(part))
                    throw new InvalidDataException($"Crocomire's pose \"{name}\" says nothing of how its part \"{part}\" answers a touch.");
            }

            _mouthIn[name] = pose.Mouth;
        }

        _volleyReach = Values.Volley.Reach;
        _volley.Clear();
        _volley.AddRange(Values.Volley.Gradients);
        _spitFrom = PixelOffset.FromWhole(Values.Spit.X, Values.Spit.Y);
        _spitFirstStep = Values.Spit.FirstStep;
        _rumbles.Clear();
        _rumbles.AddRange(Values.Rumbles.Select(rumble => (rumble.Return, rumble.Extreme, rumble.Repeats, rumble.Speed)));
        _acidScript.Clear();
        foreach (string step in Values.AcidScript)
        {
            string[] parts = step.Split(':');
            int Number(int index) => int.Parse(parts[index], CultureInfo.InvariantCulture);
            _acidScript.Add(parts[0] switch
            {
                "sink" => new AcidStep(Acid.Sink, 0, 0, 0, ""),
                "pause" => new AcidStep(Acid.Pause, 0, 0, 0, ""),
                "rise" => new AcidStep(Acid.Rise, 0, 0, 0, ""),
                "wait" => new AcidStep(Acid.Wait, Number(1), 0, 0, ""),
                "melt" => new AcidStep(Acid.Melt, Values.MeltUpdates, Number(1), Number(2), ""),
                "sound" => new AcidStep(Acid.Sound, 0, 0, 0, parts[1]),
                "body" => new AcidStep(Acid.Body, 0, 0, 0, parts[1]),
                _ => throw new InvalidDataException($"\"{step}\" is nothing Crocomire does in the acid."),
            });
        }

        if (_acidScript.Count == 0 || _acidScript[0].Does != Acid.Sink)
            throw new InvalidDataException("What Crocomire does in the acid must begin with a sink.");
        _meltLooks.Clear();
        foreach ((string body, List<CrocomireMeltLookData> looks) in Values.MeltLooks)
            _meltLooks[body] = [.. looks.Select(look => (look.FromY, look.Timeline))];
        CrocomireFragmentsData fragments = Values.BridgeFragments;
        _fragmentY = fragments.Y;
        _fragmentSlowestFall = fragments.SlowestFall;
        _fragmentXs.Clear();
        _fragmentXs.AddRange(fragments.Xs);
        CrocomireSpikePiecesData pieces = Values.SpikePieces;
        _spikeWallTop = PixelPosition.FromWhole(pieces.X, pieces.Y);
        _pieceLaunchSpeed = pieces.LaunchSpeed;
        _pieceGravity = pieces.Gravity;
        _pieceLandingY = pieces.LandingY;
        _spikePieces.Clear();
        _spikePieces.AddRange(pieces.Pieces.Select(piece => new SpikePiece(piece.Depth, piece.Growth, piece.Most, piece.Fastest, piece.Sound)));
    }

    /// <inheritdoc/>
    /// <summary>The timeline it shows as it enters its room: its skeleton's, or its sway as it waits.</summary>
    protected virtual string StartsOn => Corpse ? "dead" : "idle_sway";

    /// <summary>What it shows as its room is entered, before anything in it has played: its skeleton's first picture where it lies beaten, or its sway's as it waits.</summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>The pictures, the first beneath the others.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        return [Rooms.RestPicture.Of(content, GetNode<ActorVisual>("Visual"), Timelines.Get(StartsOn).Steps[0])];
    }

    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        PoseColliders?.TakeNone();
        _solidWhole = (Solid ?? throw new InvalidOperationException($"Crocomire \"{Name}\" has no solid collider.")).Rect;
        if (Corpse)
        {
            _dying.ChangeTo(new CorpseStage());
            ShapeSolid();
            Play(StartsOn);
            // Beaten, its room is open from the left to the screen before the bridge.
            this.Tell(ArenaScreens, "open_to_top");
            return;
        }

        // Its fight keeps Samus where a boss's does in the view, from its setup until its skeleton is carried off.
        Room.KeepPlayerInViewAt(Values.SamusInViewFacingRight, Values.SamusInViewFacingLeft);
        Play(StartsOn);
        _tongue = new TimelinePlayer(Timelines.Get("tongue"));
        // The screens behind its wall are shut while it lives, but not in a randomizer game, where she may come in behind it by the
        // left door, which opens them for her to be seen in, as Map Rando has it (#5761). The room has them shut from the start.
        if (!Room.Progress.Has(StoryEvents.AllItemsSpawn))
            this.Tell(BehindWallScreens, "close");
        ShapeSolid();
    }

    /// <summary>Gives the room back its own place for Samus in the view.</summary>
    protected virtual void ReleaseSamusInView() => Room.KeepPlayerInViewAt(Room.PlayerInView.X, Room.PlayerInView.Y);

    /// <inheritdoc/>
    protected override Reaction ReactionTo(Hit hit, Collider part)
    {
        // Nothing harms it. A part that takes a shot as its own (its mouth, its dust, or one a shot is lost in) is
        // only struck by it, as the cartridge marks such a shot without an impact: only what the part leaves shows,
        // and a plasma beam flies on.
        Reaction reaction = base.ReactionTo(hit, part).TakingNothing();
        return reaction.Passes || reaction.Swallows || hit.Carries(new HitKind(HitKinds.PowerBomb))
            ? reaction
            : reaction with { Touches = ShotOf(part) != "plain" };
    }

    /// <summary>The answers its pieces give a shot are its own: what it does with each is in what it does when one lands.</summary>
    protected override bool HasOwnAnswer(string name) => name is "absorbed" or "plain" or "dust" or "mouth";

    /// <summary>What the piece of it a shot has met does with one, in the pose it is in.</summary>
    /// <param name="part">The piece the shot met.</param>
    /// <returns>What it does with the shot, in the pose's own words.</returns>
    protected virtual string ShotOf(Collider part) =>
        ShotAnswer(part) is { Length: > 0 } shot
            ? shot
            : throw new InvalidOperationException($"Crocomire's pose \"{PoseName}\" does not say what its part \"{part.Name}\" does.");

    /// <summary>What the piece of it Samus has met does at her touch, in the pose it is in.</summary>
    /// <param name="part">The piece Samus met.</param>
    /// <returns>What it does at her touch, in the pose's own words.</returns>
    protected virtual string TouchOf(Collider part) =>
        TouchAnswer(part) is { Length: > 0 } touch
            ? touch
            : throw new InvalidOperationException($"Crocomire's pose \"{PoseName}\" does not say what its part \"{part.Name}\" does.");

    /// <inheritdoc/>
    protected override void OnAbsorbed(Hit hit, Collider part)
    {
        if (hit.Carries(new HitKind(HitKinds.PowerBomb)))
        {
            if (_dying.Current is not Fighting)
                return;
            // A power bomb sets it charging so many steps wherever it lands.
            _steps = Values.PowerBombSteps;
            if (_phase.Current is PowerBombCharge)
                return;
            FlashFor(Values.PowerBombFlash);
            _phase.ChangeTo(new PowerBombCharge());
            Play("power_bomb_reaction_mouth_" + _mouth, restart: true);
            return;
        }

        PixelPosition at = hit.At ?? Position;
        string shot = ShotOf(part);
        switch (shot)
        {
            case "absorbed" or "plain":
                return;
            case "dust":
                BurstShot(hit, at);
                return;
            case "mouth":
                break;
            default:
                throw new InvalidOperationException($"Crocomire's part \"{part.Name}\" meets a shot in a way it does not know.");
        }

        if (_dying.Current is not Fighting)
            return;
        // A shot in the mouth counts for what it is only while its near edge is far enough into view; out of view it
        // is a hit all the same, and drives it back no steps.
        int steps = 0;
        if (NearEdgeIsWithin(Values.MouthShotScreenReach))
        {
            bool beam = hit.Carries(new HitKind(HitKinds.Beam));
            if (beam && !hit.Carries(new HitKind(HitKinds.Charged)))
            {
                // A beam that is not charged only holds it a moment and bursts: what it shows is given the hold's
                // length in place of whatever time it had left, this turn the first of it, and its timeline goes on
                // from what follows, as the cartridge sets the time left of its picture where a harder hit adds to it.
                EndTimelineStep();
                _hold = Values.MouthShotHold - 1;
                BurstShot(hit, at);
                return;
            }

            steps = hit.Carries(new HitKind(HitKinds.SuperMissile)) ? Values.SuperMissileSteps
                : hit.Carries(new HitKind(HitKinds.Missile)) ? Values.MissileSteps
                : beam ? Values.ChargedBeamSteps
                : -1;
        }

        if (steps >= 0)
        {
            _steps += steps;
            if (!_hitPending)
                _hold += Values.MouthShotHold;
            _hitPending = true;
        }

        FlashFor(Values.MouthShotFlash);
    }

    /// <summary>Leaves the burst of a shot that does it no harm: the big one for a super missile.</summary>
    /// <param name="hit">The shot's hit, whose kinds tell a super missile.</param>
    /// <param name="at">Where it bursts.</param>
    protected virtual void BurstShot(Hit hit, PixelPosition at)
    {
        string burst = hit.Carries(new HitKind(HitKinds.SuperMissile)) ? Values.BigDudEffect : Values.DudEffect;
        if (burst.Length > 0)
            LeaveHoldingPlace(burst, at);
    }

    /// <summary>
    /// Leaves dust or a burst: on the cartridge each is one of the enemies' shots, which holds one of the room's places
    /// while it plays and is not made with none free, and is gone on an update of its own that finds it outside the
    /// view its enemies count.
    /// </summary>
    /// <param name="effect">The data file of the effect's timeline.</param>
    /// <param name="at">Where in the room it plays.</param>
    protected virtual void LeaveHoldingPlace(string effect, PixelPosition at) =>
        Compatibility.EnemyEffects.Leave(Room, effect, at);

    /// <summary>Whether its near edge lies less than <paramref name="reach"/> pixels right of the view's left edge.</summary>
    /// <param name="reach">How far right of the view's left edge its near edge may be, in pixels.</param>
    /// <returns>True while it is nearer than that.</returns>
    protected virtual bool NearEdgeIsWithin(int reach) =>
        Position.X.Whole - (Body?.Size.X ?? 0) / 2 - reach < Room.Camera.Left;

    /// <summary>Whether the number last drawn lies in the half of all numbers that begins at <paramref name="from"/>.</summary>
    /// <param name="from">The least number of the half, which runs over the 32768 numbers from it.</param>
    /// <returns>True where the number lies in that half.</returns>
    protected virtual bool DrawnInHalfFrom(int from)
    {
        long above = (long)Random.Last.Number - from;
        return above is >= 0 and < 32768;
    }

    /// <summary>Its mouth is as the pose it has taken has it.</summary>
    protected override void OnPoseTaken(string pose) => _mouth = _mouthIn[pose];

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        Cue parts = Cue.Of(cue);
        switch (parts[0])
        {
            case "step":
                // Its foot raises dust up to 31 pixels to one side of it or the other, by the number last drawn.
                if (parts.Length > 3)
                    RaiseDust((DrawnInHalfFrom(4096) ? -1 : 1) * Random.Last.Part(0, 5));
                bool moves = parts[2] switch
                {
                    "always" => true,
                    "unless_hit" => !_hitPending,
                    "on_screen" => NearEdgeIsWithin(Values.StepBackScreenReach),
                    _ => throw new InvalidOperationException($"Crocomire takes a step \"{parts[2]}\", which it does not know."),
                };
                if (moves)
                    Stride(int.Parse(parts[1], CultureInfo.InvariantCulture));
                break;
            case "dust":
                RaiseDust(int.Parse(parts[1], CultureInfo.InvariantCulture));
                break;
            case "fight":
                if (Decide() is { } next)
                    Play(next, restart: true);
                break;
            case "maybe_projectile":
                // One time in four it stops to spit.
                if (Random.Last.Part(0, 12) < 1024)
                {
                    _phase.ChangeTo(new ProjectileAttack());
                    _shotsSpat = 0;
                    Play("projectile_attack", restart: true);
                }

                break;
            case "shake":
                Room.Shake(2, 5, ShakeWay.Down, ShakeReach.Tiles);
                Sound(Values.ShakeSound);
                break;
            case "toward_spike_wall":
                if (Stride(-4))
                {
                    _phase.ChangeTo(new BackingOffSpikeWall());
                    Play("back_off_from_spike_wall", restart: true);
                }
                else
                {
                    RaiseDust((DrawnInHalfFrom(2048) ? -32 : 32) + Random.Last.Part(0, 4));
                }

                break;
            case "skeleton_collapsed":
                _skeletonCollapsed = true;
                break;
            default:
                throw new InvalidOperationException($"Crocomire's timeline \"{Playing}\" gives the cue \"{cue}\", which it does not know.");
        }
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        if (_dying.Current is not Fighting)
            return;
        string touch = TouchOf(part);
        if (touch == "none")
            return;
        base.Touch(part);
        // A claw knocks her back as well.
        if (touch == "claw")
            ShiftPlayer(PixelOffset.FromWhole(Values.ClawPush, 0));
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        ShapeSolid();
        AimJustSpat();
        // A shot in the mouth holds its timeline where it is for a moment: through so many of its turns, this one,
        // the turn the shot landed on, the first of them.
        HoldsTimeline = _hold > 0;
        if (_hold > 0)
            _hold--;

        if (_dying.Current is Fighting)
        {
            WatchBridge();
            // While it fights, and on the update the bridge gives way too, the screen left of the bridge is shut once
            // Samus is far enough across and open to its top before, and the bridge's screen is open to its top.
            this.Tell(BridgeLeftScreens, Room.Player.Position.X.Whole >= Values.BridgeLeftShutFromX ? "close" : "open_to_top");
            this.Tell(BridgeScreens, "open_to_top");
        }
        else
        {
            StepDeath();
        }

        // It keeps Samus from getting past only while it still fights, after the bridge has been watched.
        if (_dying.Current is Fighting)
            BlockSamus();

        if (_tongue is not null && GetNodeOrNull<ActorVisual>("Tongue") is { } tongue)
        {
            _tongue.Step();
            tongue.Position = new Vector2(Values.TongueAcross, 0);
            // Its tongue shows while it fights, and again in the acid once it has begun to melt.
            tongue.SetShown(_dying.Current is Fighting || (_dying.Current is InAcid && _acidBody != "whole"));
            tongue.Show(_tongue.Shown);

            // Its tongue lies behind its body, as the cartridge draws it behind the tiles' front part and its body in
            // front of them; the arm it shows alone as it melts lies in front of its body, as the cartridge draws it in
            // front of every tile (#3749).
            Node body = GetNode("Visual");
            if (_dying.Current is Fighting ? tongue.GetIndex() > body.GetIndex() : tongue.GetIndex() < body.GetIndex())
                MoveChild(tongue, body.GetIndex());
        }
    }

    /// <summary>Decides, at a pause in its timeline, what it does next; returns the timeline to change to, if any.</summary>
    /// <returns>The timeline's name; none to go on as it is.</returns>
    protected virtual string? Decide()
    {
        _phase.Step();
        return _decided;
    }

    /// <summary>It sways, and has yet to find Samus near.</summary>
    private sealed class Dormant : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (!crocomire.PlayerWithinAcross(crocomire.Values.WakeDistance))
            {
                crocomire._decided = null;
                return crocomire._phase.Current;
            }
            // It wakes with no change of music: the old game asks for none here.
            crocomire._phase.ChangeTo(new WaitingForFirstDamage());
            crocomire._decided = "awaiting_hit";
            return crocomire._phase.Current;
        }
    }

    /// <summary>Awake, it stands until a shot in its mouth drives it back for the first time.</summary>
    private sealed class WaitingForFirstDamage : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            crocomire._decided = crocomire.StepBackIfHit();
            if (crocomire._decided is not null)
                crocomire._phase.ChangeTo(new WaitingForSecondDamage());
            return crocomire._phase.Current;
        }
    }

    /// <summary>It stands until a second hit sets it fighting.</summary>
    private sealed class WaitingForSecondDamage : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            crocomire._decided = crocomire.StepBackIfHit();
            if (crocomire._decided is not null)
                crocomire._phase.ChangeTo(new SteppingBack());
            return crocomire._phase.Current;
        }
    }

    /// <summary>It lumbers toward Samus, now and then stopping to spit.</summary>
    private sealed class SteppingForward : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (crocomire.TakePendingHit() && crocomire._steps != 0)
            {
                crocomire._phase.ChangeTo(new SteppingBack());
                crocomire._decided = "step_back";
                return crocomire._phase.Current;
            }

            if (crocomire.Position.X.Whole >= crocomire.Values.SpikeWallChargeX)
            {
                crocomire._decided = null;
                return crocomire._phase.Current;
            }
            crocomire._phase.ChangeTo(new NearSpikeWallCharge());
            crocomire._decided = "near_spike_wall_charge";
            return crocomire._phase.Current;
        }
    }

    /// <summary>It is driven back, for as many steps as its hits have earned.</summary>
    private sealed class SteppingBack : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (crocomire._steps != 0)
                crocomire._steps--;
            if (crocomire._steps != 0)
            {
                crocomire._decided = "stepping_back";
                return crocomire._phase.Current;
            }
            crocomire._phase.ChangeTo(new SteppingForward());
            crocomire._decided = "step_forward";
            return crocomire._phase.Current;
        }
    }

    /// <summary>It stands and spits its volley.</summary>
    private sealed class ProjectileAttack : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (crocomire.StepBackIfHit() is { } back)
            {
                crocomire._phase.ChangeTo(new SteppingBack());
                crocomire._decided = back;
                return crocomire._phase.Current;
            }
            if (crocomire._shotsSpat < crocomire._volley.Count)
            {
                crocomire.Spit(crocomire._volley[crocomire._shotsSpat++]);
                crocomire._decided = null;
                return crocomire._phase.Current;
            }

            crocomire._phase.ChangeTo(new SteppingForward());
            crocomire._decided = "step_forward_after_delay";
            return crocomire._phase.Current;
        }
    }

    /// <summary>It is close to the spike wall and charges it.</summary>
    private sealed class NearSpikeWallCharge : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            crocomire._decided = crocomire.StepBackIfHit();
            if (crocomire._decided is not null)
                crocomire._phase.ChangeTo(new SteppingBack());
            return crocomire._phase.Current;
        }
    }

    /// <summary>It has run into the spike wall and backs away from it.</summary>
    private sealed class BackingOffSpikeWall : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (crocomire.Position.X.Whole < crocomire.Values.SpikeWallChargeX)
            {
                crocomire._decided = null;
                return crocomire._phase.Current;
            }
            crocomire._phase.ChangeTo(new SteppingForward());
            crocomire._decided = "step_forward";
            return crocomire._phase.Current;
        }
    }

    /// <summary>A power bomb has set it charging for some steps.</summary>
    private sealed class PowerBombCharge : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (crocomire._steps - 1 >= 2)
            {
                crocomire._steps--;
                crocomire._decided = null;
                return crocomire._phase.Current;
            }

            crocomire._steps = 0;
            crocomire._phase.ChangeTo(new SteppingForward());
            crocomire._decided = "step_forward";
            return crocomire._phase.Current;
        }
    }

    /// <summary>Takes note of a waiting hit, and returns whether there was one.</summary>
    /// <returns>True where a hit was waiting.</returns>
    protected virtual bool TakePendingHit()
    {
        bool pending = _hitPending;
        _hitPending = false;
        return pending;
    }

    /// <summary>Steps back if a hit is waiting; the stage that asked goes on to the next where it does.</summary>
    /// <returns>The timeline to change to, or null with no hit waiting.</returns>
    protected virtual string? StepBackIfHit()
    {
        if (!TakePendingHit())
            return null;
        return "step_back";
    }

    /// <summary>Spits one ball of fire, aimed on a slant.</summary>
    /// <param name="gradient">How far down it is aimed over the volley's reach to the left, in pixels; up, where less than nothing.</param>
    protected virtual void Spit(int gradient)
    {
        // As the cartridge counts an angle: none right, a quarter turn up.
        int bearing = CartridgeAngles.AimAngle(-_volleyReach, gradient);
        Pixels speed = Shot("fire").Speed;
        int speedIn256ths = speed.Whole * 256 + speed.Fraction / 256;
        // The old fire first moves straight across once, and takes its aimed speed only from its next update.
        CrocomireFire fire = Fire("fire", Position + _spitFrom, new PixelVelocity(Pixels.FromWhole(_spitFirstStep), Pixels.Zero)) as CrocomireFire
            ?? throw new InvalidOperationException("Crocomire's shot \"fire\" is not a ball of its fire.");
        _justSpat.Add((fire, new PixelVelocity(
            CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(speedIn256ths, bearing + Turns.PerTurn / 4)),
            CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(speedIn256ths, bearing + Turns.PerTurn / 2)))));
        Sound(Values.SpitSound);
    }

    /// <summary>A quickening as a speed takes it: its whole 256ths of a pixel, with what is finer left out.</summary>
    /// <param name="quickening">The quickening, as finely as it is kept.</param>
    /// <returns>The quickening in whole 256ths of a pixel.</returns>
    protected virtual Pixels Whole256ths(Pixels quickening) => Pixels.FromParts(quickening.Whole, quickening.Fraction / 256 * 256);

    /// <summary>Gives the fire spat in the last update the speed it is aimed at.</summary>
    protected virtual void AimJustSpat()
    {
        foreach ((CrocomireFire fire, PixelVelocity aimed) in _justSpat)
        {
            if (!fire.HasEnded)
                fire.Aim(aimed);
        }

        _justSpat.Clear();
    }

    /// <summary>Raises a puff of dust at its feet, a way across from its middle and up to 7 pixels further right by the number last drawn.</summary>
    /// <param name="across">How far right of its middle, in pixels; left, where less than nothing.</param>
    protected virtual void RaiseDust(int across)
    {
        if (Values.DustEffect.Length == 0)
            return;
        int below = (Body?.Size.Y ?? 0) / 2 - 16;
        LeaveHoldingPlace(Values.DustEffect, PixelPosition.FromWhole(Position.X.Whole + across + Random.Last.Part(0, 3), Position.Y.Whole + below));
    }

    /// <summary>
    /// Keeps Samus from ever getting past it: at its near edge she is hurt and thrown back, whether or not a hit a
    /// moment ago has made her safe, as the cartridge hurts her here without asking.
    /// </summary>
    protected virtual void BlockSamus()
    {
        Player samus = Room.Player;
        int halfWidth = (Body?.Size.X ?? 0) / 2;
        int edge = Position.X.Whole - halfWidth - samus.BodyRect.Width / 2;
        if (edge >= samus.Position.X.Whole)
            return;
        ((ITakesHitsRegardless)samus).TakeHitRegardless(new Hit(Values.ContactDamage, HitSide.Enemies, HitKind.Contact) { Direction = PixelOffset.FromWhole(-1, 0), Source = this });
        samus.BeMovedTo(new PixelPosition(samus.Position.X.WithWhole(edge), samus.Position.Y));
        ShiftPlayer(PixelOffset.FromWhole(-4, -1));
    }

    /// <summary>Crumbles the bridge as it steps onto it, and drops it into the acid once it is far enough out.</summary>
    protected virtual void WatchBridge()
    {
        int x = Position.X.Whole;
        if (x < Values.BridgeApproachX)
        {
            _approachStages = 0;
        }
        else
        {
            int stage = (x - Values.BridgeApproachX) / 16;
            if (stage >= _approachStages && stage <= BridgeCrumbles)
            {
                _approachStages = stage + 1;
                PixelPosition dustAt = PixelPosition.FromWhole(Values.BridgeApproachX + 16 * (stage + (stage > 0 ? 1 : 0)), 176);
                Room.Shows("crocomire_bridge_crumbling", dustAt);
                if (stage > 0)
                    this.Tell(ToldOfArena, $"bridge_crumbles_{stage}");
                if (Values.DustEffect.Length > 0)
                    LeaveHoldingPlace(Values.DustEffect, dustAt);
            }
        }

        if (x < Values.BridgeCollapseX)
            return;
        _dying.ChangeTo(new InAcid());
        _acidStep = 0;
        _acidBody = "whole";
        _fragmentsFallen = 0;
        // The acid smokes and burns on its first update in the acid.
        (_acidSmokeIn, _acidSoundIn) = (1, 1);
        _hold = 0;
        Play("bridge_collapsed", restart: true);
        _downSpeed = Pixels.Zero;
        _downQuickening = Pixels.FromNumber(1.0 / 32);
        Sound(Values.BridgeSound);
        // The bridge goes, and Samus is walled in on its side until its skeleton is carried off.
        this.Tell(ToldOfArena, "bridge_fell");
        for (int puff = 0; puff < 7; puff++)
        {
            PixelPosition dustAt = PixelPosition.FromWhole(Values.BridgeApproachX + 16 * puff, puff is 0 or 2 ? 176 : 192);
            Room.Shows("crocomire_bridge_collapsing", dustAt);
            if (Values.DustEffect.Length > 0)
                LeaveHoldingPlace(Values.DustEffect, dustAt);
        }
    }

    /// <summary>Moves its long death on by one update.</summary>
    protected virtual void StepDeath()
    {
        _dying.Step();
    }

    /// <summary>The bridge holds, and it fights.</summary>
    private sealed class Fighting : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            return this;
        }
    }

    /// <summary>It thrashes and melts in the acid.</summary>
    private sealed class InAcid : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            crocomire.StepInAcid();
            return crocomire._dying.Current;
        }
    }

    /// <summary>Its skeleton drifts back along the river, out of sight.</summary>
    private sealed class FlowingDownRiver : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            // Its skeleton drifts back along the river to behind the wall where the fight began.
            crocomire.Position = PixelPosition.FromWhole(crocomire.Position.X.Whole - 2, 220);
            if (crocomire.Position.X.Whole >= 480)
                return crocomire._dying.Current;
            crocomire.Position = PixelPosition.FromWhole(480, 54);
            crocomire._dying.ChangeTo(new WaitingBehindWall());
            return crocomire._dying.Current;
        }
    }

    /// <summary>Its skeleton waits behind the wall for Samus to come back there.</summary>
    private sealed class WaitingBehindWall : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (crocomire.Target.X.Whole >= crocomire.Values.WallApproachX)
                return crocomire._dying.Current;
            crocomire.AskFightMusic();
            crocomire.Tell(crocomire.HiddenWallScreens, "close");
            crocomire.Tell(crocomire.BridgeLeftScreens, "open_to_top");
            // Samus is walled in before the hidden wall until its skeleton lies dead.
            crocomire.Tell(crocomire.ToldOfArena, "reached_the_wall");
            // Until the fight is won Samus is kept toward the view's right edge, whichever way she faces.
            crocomire.Room.KeepPlayerInViewAt(crocomire.Values.SamusInViewAtBreakOut, crocomire.Values.SamusInViewAtBreakOut);
            (crocomire._rumble, crocomire._rumbleOffset, crocomire._rumbleToExtreme, crocomire._rumbleRepeats) = (0, 0, false, crocomire._rumbles.Count > 0 ? crocomire._rumbles[0].Repeats : 0);
            crocomire._hitPending = false;
            crocomire._dying.ChangeTo(new Rumbling());
            return crocomire._dying.Current;
        }
    }

    /// <summary>The wall it hides behind rattles.</summary>
    private sealed class Rumbling : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            crocomire.Rumble();
            return crocomire._dying.Current;
        }
    }

    /// <summary>The wall shows its spikes, for a while before the skeleton breaks through.</summary>
    private sealed class BaringSkeleton : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (--crocomire._wait > 0)
                return crocomire._dying.Current;
            crocomire.Position = PixelPosition.FromWhole(480, 54);
            crocomire._wait = crocomire.Values.FallDelay;
            crocomire.Velocity = PixelVelocity.Zero;
            crocomire.Tell(crocomire.ToldOfArena, "broke_through");
            crocomire.Sound(crocomire.Values.CrumbleSound);
            crocomire.Play("skeleton_falls_apart", restart: true);
            if (crocomire.Room.TellsLooks)
                crocomire.Room.Shows("crocomire_skeleton_falls_apart", crocomire.Position, crocomire.LookFacts);
            // Everything that holds one of the room's places goes first, the enemies' shots and what is dropped or
            // left alike, as the cartridge clears all its enemy projectiles: so every piece of the wall is made.
            foreach (IRoomEntity held in crocomire.Room.PlaceHolders.ToList())
                crocomire.Room.Remove(held);
            // The spike wall flies apart, its lowest piece first.
            foreach (SpikePiece piece in crocomire._spikePieces.AsEnumerable().Reverse())
            {
                Projectile fired = crocomire.Fire("spike_piece", crocomire._spikeWallTop + PixelOffset.FromWhole(0, piece.Depth), PixelVelocity.Zero);
                (fired as CrocomireSpikePiece ?? throw new InvalidOperationException("Crocomire's shot \"spike_piece\" is not a piece of its spike wall."))
                    .Begin(piece.Growth, piece.Most, piece.Fastest, crocomire._pieceLaunchSpeed, crocomire._pieceGravity, crocomire._pieceLandingY, crocomire.Values.DustEffect, piece.Sound, crocomire.Values.ExplosionSound);
            }

            crocomire.Sound(crocomire.Values.WallBreakSound);
            crocomire._dying.ChangeTo(new WaitingToFall());
            return crocomire._dying.Current;
        }
    }

    /// <summary>The wall has burst, and the skeleton stands for a while before it falls.</summary>
    private sealed class WaitingToFall : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (--crocomire._wait > 0)
                return crocomire._dying.Current;
            crocomire.Velocity = crocomire.Velocity.WithX(Pixels.FromWhole(crocomire.Velocity.X.Whole));
            crocomire.Play("skeleton_falling", restart: true);
            crocomire._dying.ChangeTo(new Arcing());
            return crocomire._dying.Current;
        }
    }

    /// <summary>The skeleton falls forward, right and down.</summary>
    private sealed class Arcing : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            Pixels faster = crocomire.Velocity.X + Pixels.FromNumber(1.0 / 32);
            crocomire.Velocity = crocomire.Velocity.WithX(faster.Whole > 5 ? faster.WithWhole(5) : faster);
            crocomire.Position += new PixelOffset(crocomire.Velocity.X, Pixels.FromNumber(0.875));
            if (crocomire.Position.X.Whole < 576)
                return crocomire._dying.Current;
            crocomire.Sound(crocomire.Values.ExplosionSound);
            crocomire.Play("skeleton_falls_apart", restart: true);
            if (crocomire.Room.TellsLooks)
                crocomire.Room.Shows("crocomire_skeleton_falls_apart", crocomire.Position, crocomire.LookFacts);
            crocomire._dying.ChangeTo(new Collapsing());
            return crocomire._dying.Current;
        }
    }

    /// <summary>The skeleton falls apart where it landed.</summary>
    private sealed class Collapsing : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (!crocomire._skeletonCollapsed)
                return crocomire._dying.Current;
            crocomire.Play("dead", restart: true);
            crocomire.Position += PixelOffset.FromWhole(64, 21);
            crocomire.Tell(crocomire.ToldOfArena, "skeleton_fell");
            crocomire.DropScattered(crocomire.Drops, crocomire.Values.DeathDrops, new Engine.Shared.Scatter(PixelOffset.FromWhole(576, 96), 0, 7, 8, 6), PixelPosition.Origin);

            // The way on opens on the next update, and its defeat is settled three updates after that.
            crocomire._wait = 4;
            crocomire._dying.ChangeTo(new Settling());
            return crocomire._dying.Current;
        }
    }

    /// <summary>It lies dead: the way on opens, and a few updates later the fight counts as won.</summary>
    private sealed class Settling : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (crocomire._wait == 4)
            {
                // The screens from the left to the one before the bridge open with the way on.
                crocomire.Tell(crocomire.ArenaScreens, "open_to_top");
                crocomire.Tell(crocomire.ToldOfArena, "way_on_opened");
            }

            if (--crocomire._wait > 0)
                return crocomire._dying.Current;
            if (crocomire.TensionMusic.Length > 0)
                crocomire.Room.Sounds.RequestMusic(crocomire.TensionMusic);
            crocomire.ReleaseSamusInView();
            crocomire.RaiseDust(-16);
            crocomire.RaiseDust(16);
            // The fight is won; what is left of it lies where it fell.
            crocomire.RecordWon();
            crocomire._dying.ChangeTo(new CorpseStage());
            return crocomire._dying.Current;
        }
    }

    /// <summary>It is a dead skeleton and does nothing more, as it is from the start in a room where it was beaten before.</summary>
    private sealed class CorpseStage : State<Crocomire>
    {
        /// <inheritdoc/>
        public override string Name => "Corpse";

        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            return this;
        }
    }

    /// <summary>Moves one update of what it does in the acid.</summary>
    protected virtual void StepInAcid()
    {
        // The pieces of the bridge fall after it, one an update, each a little faster or slower by the number last drawn.
        if (_fragmentsFallen < _fragmentXs.Count)
        {
            Fire("bridge_fragment", PixelPosition.FromWhole(_fragmentXs[_fragmentsFallen++], _fragmentY),
                new PixelVelocity(Pixels.Zero, _fragmentSlowestFall + Pixels.FromNumber(Random.Last.Part(0, 6) / 256.0)));
        }

        // A sound, or a change of the body it shows, takes no update of its own.
        while (_acidScript[_acidStep].Does is Acid.Sound or Acid.Body)
        {
            AcidStep told = _acidScript[_acidStep];
            if (told.Does == Acid.Sound)
            {
                Sound(told.Name);
            }
            else
            {
                if (_acidBody == "whole" && told.Name != "whole" && _tongue is not null)
                    _tongue = new TimelinePlayer(Timelines.Get("tongue_melting"));
                _acidBody = told.Name;
            }

            if (!NextAcidStep())
                return;
        }

        AcidStep step = _acidScript[_acidStep];
        // While it is whole the acid is heard burning it as it sinks, rests under it and rises, and not as it waits.
        if (_acidBody == "whole" && step.Does is Acid.Sink or Acid.Pause or Acid.Rise && --_acidSoundIn <= 0)
        {
            _acidSoundIn = Values.AcidSoundUpdates;
            Sound(Values.AcidSound);
        }

        // The acid smokes about it as it sinks, rises and melts, by where it is before it moves.
        if (step.Does is Acid.Sink or Acid.Rise or Acid.Melt)
            SmokeAcid();
        switch (step.Does)
        {
            case Acid.Sink:
                _hitPending = false;
                if (Position.Y.Whole >= Values.SunkenY)
                {
                    NextAcidStep();
                    _downQuickening = Pixels.Zero;
                    break;
                }

                Pixels quicker = _downQuickening + Pixels.FromNumber(7.0 / 512), most = Pixels.FromNumber(3.0 / 16);
                _downQuickening = quicker < most ? quicker : most;
                // Its speed takes only the whole 256ths of what quickens it, and past its fastest keeps the fastest's
                // whole pixels with its own part of a pixel, so at its fastest it climbs through that pixel and starts over.
                Pixels speed = _downSpeed + Whole256ths(_downQuickening);
                _downSpeed = speed.Whole > 3 ? speed.WithWhole(3) : speed;
                Position += new PixelOffset(Pixels.Zero, _downSpeed);
                break;

            case Acid.Pause:
                if (--_wait > 0)
                    break;
                NextAcidStep();
                _downSpeed = Pixels.FromWhole(3);
                break;

            case Acid.Rise:
                // Risen, it goes on to what it does next with the speed and the quickening the rise left it: it sinks
                // again as fast as it was rising.
                if (Position.Y.Whole < Values.RisenY)
                {
                    NextAcidStep();
                    break;
                }

                Pixels slower = _downQuickening + Pixels.FromNumber(1.0 / 256), least = Pixels.FromNumber(31.0 / 256);
                _downQuickening = slower < least ? slower : least;
                Pixels rise = _downSpeed - Whole256ths(_downQuickening);
                _downSpeed = rise.IsNegative ? Pixels.FromNumber(255.0 / 256) : rise;
                Position -= new PixelOffset(Pixels.Zero, _downSpeed);
                break;

            case Acid.Wait:
                if (--_wait <= 0)
                    NextAcidStep();
                break;

            case Acid.Melt:
                // It shakes as it melts: a little to the right of where the melt began through every other run of
                // updates, the first run of its first melt among them. The runs are counted on from one melt to the
                // next, and it is left where the melt's last update puts it: its first melt leaves it shifted, and
                // its second, begun from there, back where the second began.
                bool shifted = _meltedFor++ / Math.Max(1, step.ShakeHalfPeriod) % 2 == 0;
                Position = new PixelPosition(Pixels.FromWhole(_meltBaseX + (shifted ? step.Shake : 0)), Position.Y);
                if (--_wait > 0)
                    break;

                // Melted, it is at rest, whatever speed its rise left it: it sinks again from nothing, slowly at first.
                (_downSpeed, _downQuickening) = (Pixels.Zero, Pixels.FromNumber(1.0 / 32));
                Position = new PixelPosition(Position.X, Pixels.FromWhole(Position.Y.Whole));
                NextAcidStep();
                break;
        }

        ShowMelting();
    }

    /// <summary>
    /// Each time its wait runs out the acid raises a cloud of smoke about it, by the number last drawn: up to 63 pixels
    /// to one side of it, and up to 31 above a line a little under the acid's surface.
    /// </summary>
    protected virtual void SmokeAcid()
    {
        if (--_acidSmokeIn > 0)
            return;
        _acidSmokeIn = Values.AcidSmokeUpdates;
        if (Values.AcidSmokeEffect.Length == 0)
            return;
        Liquid acid = Room.Liquid ?? throw new InvalidOperationException($"Crocomire \"{Name}\" is in the acid of a room with no liquid.");
        RandomDraw last = Random.Last;
        int across = last.Part(0, 6);
        // Smoke on the left rises a pixel further from it than its mirror on the right.
        if (last.Part(1, 1) == 0)
            across = -(across + 1);
        LeaveEffect(Values.AcidSmokeEffect, PixelPosition.FromWhole(Position.X.Whole + across, acid.Surface.Whole + Values.AcidSmokeDepth - last.Part(8, 5)));
    }

    /// <summary>Shows as much of its melting body as stands above the acid at the height it is at.</summary>
    protected virtual void ShowMelting()
    {
        if (_dying.Current is not InAcid || !_meltLooks.TryGetValue(_acidBody, out List<(int FromY, string Timeline)>? looks))
            return;
        if (Room.TellsLooks)
            Room.Shows("crocomire_melting", Position, LookFacts);
        foreach ((int fromY, string timeline) in looks)
        {
            if (Position.Y.Whole >= fromY)
            {
                Play(timeline);
                return;
            }
        }
    }

    /// <summary>
    /// Goes on to the next thing it does in the acid, and returns whether there is one; after the last, its skeleton
    /// is carried off down the river.
    /// </summary>
    /// <returns>True while there is another.</returns>
    protected virtual bool NextAcidStep()
    {
        if (++_acidStep < _acidScript.Count)
        {
            AcidStep next = _acidScript[_acidStep];
            // A rest under the acid, a wait and a melt each last their own time.
            if (next.Does == Acid.Pause)
                _wait = Values.SubmergedPause;
            else if (next.Does is Acid.Wait or Acid.Melt)
                _wait = next.Count;
            if (next.Does == Acid.Melt)
                _meltBaseX = Position.X.Whole;
            return true;
        }

        _dying.ChangeTo(new FlowingDownRiver());
        if (TensionMusic.Length > 0)
            Room.Sounds.RequestMusic(TensionMusic);
        this.Tell(BridgeLeftScreens, "open_to_top");
        this.Tell(BridgeScreens, "open_to_top");
        this.Tell(ToldOfArena, "carried_off");
        ReleaseSamusInView();
        Play("skeleton_flowing_down_river", restart: true);
        return false;
    }

    /// <summary>Shakes the hidden wall up and down, harder and then easing, until its skeleton is ready to break out.</summary>
    protected virtual void Rumble()
    {
        if (_rumble >= _rumbles.Count)
        {
            _wait = Values.SpikedWallUpdates;
            _dying.ChangeTo(new BaringSkeleton());
            return;
        }

        (int back, int extreme, _, int speed) = _rumbles[_rumble];
        int target = _rumbleToExtreme ? extreme : back;
        if (_rumbleOffset != target)
        {
            _rumbleOffset += _rumbleOffset >= target ? -speed : speed;
            return;
        }

        if (!_rumbleToExtreme)
        {
            _rumbleToExtreme = true;
            return;
        }

        _rumbleToExtreme = false;
        if (_rumbleRepeats > 0)
        {
            _rumbleRepeats--;
            Sound(Values.RumbleSound);
            return;
        }

        if (++_rumble < _rumbles.Count)
            _rumbleRepeats = _rumbles[_rumble].Repeats;
    }

    /// <summary>
    /// How a step across is tried, as the cartridge moves an enemy across: only where it would end, and sloped ground
    /// that holds things up by their middle no part of it.
    /// </summary>
    private static readonly MoveOptions StridesAcross =
        MoveOptions.AmongBlocks with { Tries = WayTried.WhereItEnds, Slopes = SlopeTreatment.IgnoreMiddleHeld };

    /// <summary>Steps him <paramref name="pixels"/> whole pixels across, rightward when more than nothing; returns whether a wall stopped him.</summary>
    /// <param name="pixels">How far, in whole pixels; left, where less than nothing.</param>
    /// <returns>True where a wall stopped him.</returns>
    protected virtual bool Stride(int pixels) =>
        Room.Mover.MoveAcross(
            Body ?? throw new InvalidOperationException("Crocomire has no body collider."), Pixels.FromWhole(pixels), StridesAcross).Blocked;
}
