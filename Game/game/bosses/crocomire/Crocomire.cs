using Engine.Mods;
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

    /// <summary>
    /// The things of its room told where Samus is to be kept in the view: "set_up" as its room is set up, where it is not
    /// its skeleton already, from when its fight keeps her where a boss's does; "reached_the_wall" as its skeleton comes to the
    /// hidden wall, from when she is kept toward the view's right edge, and "release" as the room's own place for her is
    /// given back (<see cref="ReleaseSamusInView"/>).
    /// </summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldOfView { get; set; } = [];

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

    protected internal sealed record SpikePiece(int Depth, Pixels Growth, Pixels Most, int Fastest, string Sound);


    /// <summary>How far its mouth is open in each of its poses, by the pose's name: "fully_open", "partially_open" or "not_open".</summary>
    private readonly Dictionary<string, string> _mouthIn = new(StringComparer.Ordinal);

    /// <summary>What it is doing in the fight, each stage of it a state of its own.</summary>
    private readonly StateMachine<Crocomire> _phase;

    /// <summary>How far its end has gone, each stage of it a state of its own.</summary>
    private readonly StateMachine<Crocomire> _dying;

    /// <summary>Makes it, in the first of its stages.</summary>
    public Crocomire()
    {
        _phase = new StateMachine<Crocomire>(this, new Dormant());
        _dying = new StateMachine<Crocomire>(this, new Fighting());
    }

    /// <summary>The updates left of whatever wait it is in: a step in the acid, or one between the parts of its end.</summary>
    private int _wait;

    /// <summary>How many more updates its timeline stands still for a shot in its mouth.</summary>
    private int _hold;

    /// <summary>How far its mouth is open in the pose it is in, by which its answer to a power bomb is chosen.</summary>
    private string _mouth = "not_open";

    /// <summary>Its tongue's timeline, which runs on its own; null for a corpse, which has no tongue.</summary>
    private TimelinePlayer? _tongue;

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
            Cue parts = Cue.Of(step);
            _acidScript.Add(parts[0] switch
            {
                "sink" => new AcidStep(Acid.Sink, 0, 0, 0, ""),
                "pause" => new AcidStep(Acid.Pause, 0, 0, 0, ""),
                "rise" => new AcidStep(Acid.Rise, 0, 0, 0, ""),
                "wait" => new AcidStep(Acid.Wait, parts.Whole(1), 0, 0, ""),
                "melt" => new AcidStep(Acid.Melt, Values.MeltUpdates, parts.Whole(1), parts.Whole(2), ""),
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

        // Its fight keeps Samus where a boss's does in the view, from its setup until its skeleton is carried off: what it
        // tells keeps her there.
        this.Tell(ToldOfView, "set_up");
        Play(StartsOn);
        _tongue = new TimelinePlayer(Timelines.Get("tongue"));
        // The screens behind its wall are shut while it lives, but not in a randomizer game, where she may come in behind it by the
        // left door, which opens them for her to be seen in, as Map Rando has it (#5761). The room has them shut from the start.
        if (!Room.Progress.Has(StoryEvents.AllItemsSpawn))
            this.Tell(BehindWallScreens, "close");
        ShapeSolid();
    }

    /// <summary>Has the room given back its own place for Samus in the view, by telling what keeps her there (<see cref="ToldOfView"/>) "release".</summary>
    protected virtual void ReleaseSamusInView() => this.Tell(ToldOfView, "release");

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
                    Stride(parts.Whole(1));
                break;
            case "dust":
                RaiseDust(parts.Whole(1));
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
                Room.Shake(Values.ShakeStrength, Values.ShakeUpdates, ShakeWay.Down, ShakeReach.Tiles);
                Sound(Values.ShakeSound);
                break;
            case "toward_spike_wall":
                if (Stride(Values.WallChargeStep))
                {
                    _phase.ChangeTo(new BackingOffSpikeWall());
                    Play("back_off_from_spike_wall", restart: true);
                }
                else
                {
                    RaiseDust((DrawnInHalfFrom(2048) ? -Values.WallChargeDustAcross : Values.WallChargeDustAcross) + Random.Last.Part(0, 4));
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

    /// <summary>Raises a puff of dust at its feet, a way across from its middle and up to 7 pixels further right by the number last drawn.</summary>
    /// <param name="across">How far right of its middle, in pixels; left, where less than nothing.</param>
    protected virtual void RaiseDust(int across)
    {
        if (Values.DustEffect.Length == 0)
            return;
        int below = (Body?.Size.Y ?? 0) / 2 - Values.DustAboveFeet;
        LeaveHoldingPlace(Values.DustEffect, PixelPosition.FromWhole(Position.X.Whole + across + Random.Last.Part(0, 3), Position.Y.Whole + below));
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
