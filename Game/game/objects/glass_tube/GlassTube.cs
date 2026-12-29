using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Objects;

/// <summary>
/// The glass tube of Maridia. It shows its glass, one picture (#5578), until it bursts; what is solid of it is the room's
/// layout's to say. The mouths of the pipe it joins, whole and then torn, are things of their own, which the room shows by the
/// change to its layout that opens the tube. Only a power bomb harms it. Once one has gone off against it, the next thing Samus
/// does starts it cracking: she is held where she is, the crack spreads, and the tube bursts into shards and
/// bubbles, shaking the room. From then on it is broken for good and the water is in. The shards and bubbles are
/// its own, and it stays until the last of them is gone: a shard flies out and then sinks, swaying along an arc; a
/// bubble rises, and sways as it goes. Each draws a random number for where its sway starts as it begins to sway.
/// A shard is shown on every update, and one the cartridge shows by turns at its own column and mirrored across the
/// tube is shown at both at once (#3743). A shard is taken
/// away once it is far enough below the view.
/// </summary>
/// <remarks>
/// Its data names its pictures "intact", "cracking" and "shattered"; its effect "crack"; the effects the crack flies apart
/// in, "flying_shards" to the left and "mirrored_flying_shards" to the right, which are shown mirrored and start with it,
/// showing nothing until it has spread (#5501); the timelines of a "bubble" and of the ten "shards", each one sprite,
/// mirrored for its mirror image, two of them the same sprite, turned for one; the terrain patch that opens it, "open_patch";
/// and its sounds. Its hurtbox is what a power bomb's blast reaches. A piece's timeline gives the cue "reflected", for a shard shown at its mirror image too; "rise" and "fall", which set it moving or sinking;
/// "sway", on which it draws the number its sway starts at; and "end", which takes it away.
/// <para>It shows its looks (#5311) the cue "glass_tube_shattered" at the crack as it bursts; and a look may draw in its place
/// by <c>draw_glass_tube</c>, handed it as it sees it (<see cref="SeenGlassTube"/>), while its own pieces are made clear. Its glass,
/// whole, goes on being shown.</para>
/// </remarks>
[ModOverridable]
public partial class GlassTube : RoomObject, IHittable, Engine.Looks.IDrawnByLook, Rooms.IShownAtRest
{
    /// <summary>How the shards the tube breaks into fly.</summary>
    private static class Shard
    {
        /// <summary>A shard's speed, from numbers of pixels an update.</summary>
        /// <param name="across">To the right as a positive number.</param>
        /// <param name="down">Downward as a positive number.</param>
        /// <returns>The speed, in pixels an update.</returns>
        public static PixelVelocity Speed(double across, double down) => new(Pixels.FromNumber(across), Pixels.FromNumber(down));
    }

    /// <inheritdoc/>
    public override GlassTubeValues Values => (GlassTubeValues)base.Values;

    /// <inheritdoc/>
    protected override GlassTubeValues NewValues() => new();

    /// <summary>How a piece moves: not yet, flying straight, or swaying as it goes.</summary>
    protected internal enum Motion
    {
        /// <summary>Not at all, as a bubble until its timeline has it rise.</summary>
        Still,

        /// <summary>Straight, at its own speed, as a shard from the burst.</summary>
        Flying,

        /// <summary>Up or down at its own speed, swaying to either side.</summary>
        Swaying,
    }

    /// <summary>The cue its looks are shown as it bursts, at the crack (#5311).</summary>
    public const string ShatteredCue = "glass_tube_shattered";

    /// <summary>Where the crack starts, from where the tube stands, in pixels.</summary>
    private static readonly PixelOffset CrackAt = PixelOffset.FromWhole(96, 48);

    /// <summary>
    /// Twice the column of the room a shard is mirrored across, counted along the edges between the room's pixels: the
    /// middle of the pixels of column 128, which the cartridge draws every mirror image across but one, or the edge at
    /// their left, which it draws the last shard's across.
    /// </summary>
    private const int AcrossColumn = 257, AcrossEdge = 256;

    /// <summary>Where each shard starts from the crack, how it flies, and what it is mirrored across; null for the one shown at its own column alone.</summary>
    /// <returns>The speed.</returns>
    private static readonly (PixelOffset From, PixelVelocity Speed, int? MirrorSpan)[] Shards =
    [
        (PixelOffset.FromWhole(-56, 8), Shard.Speed(-1.5, 1.25), AcrossColumn), (PixelOffset.FromWhole(-64, -12), Shard.Speed(-1.5, -1), AcrossColumn),
        (PixelOffset.FromWhole(-20, -26), Shard.Speed(-0.625, -1.625), AcrossColumn), (PixelOffset.FromWhole(-40, -24), Shard.Speed(-1.125, -1.125), AcrossColumn),
        (PixelOffset.FromWhole(-64, -32), Shard.Speed(-1.125, -1.125), AcrossColumn), (PixelOffset.FromWhole(-48, 28), Shard.Speed(-1.25, 1.75), AcrossColumn),
        (PixelOffset.FromWhole(-24, 16), Shard.Speed(-0.375, 2.25), AcrossColumn), (PixelOffset.FromWhole(-40, -8), Shard.Speed(-1.375, -0.375), AcrossColumn),
        (PixelOffset.FromWhole(0, -24), Shard.Speed(0, -1.125), null), (PixelOffset.FromWhole(-8, 16), Shard.Speed(-0.25, 1.5), AcrossEdge),
    ];

    /// <summary>Where each bubble starts, from where the tube stands.</summary>
    private static readonly PixelOffset[] Bubbles =
    [
        PixelOffset.FromWhole(40, 80), PixelOffset.FromWhole(80, 72), PixelOffset.FromWhole(104, 84),
        PixelOffset.FromWhole(120, 32), PixelOffset.FromWhole(152, 64), PixelOffset.FromWhole(184, 84),
    ];

    /// <summary>How fast a bubble rises, the whole of its life.</summary>
    private static readonly PixelVelocity BubbleSpeed = new(Pixels.Zero, Pixels.FromWhole(-5));

    /// <summary>How fast a shard sinks once it sways.</summary>
    private static readonly Pixels ShardSinkSpeed = Pixels.FromNumber(0.75);

    /// <summary>How many steps of a turn a shard's sway, and a bubble's, goes round each update.</summary>
    private const int ShardSwaySteps = 1, BubbleSwaySteps = 2;

    /// <summary>How long the burst tube stays before it is done and the water is in.</summary>
    private const int ShatteredUpdates = 96;

    /// <summary>How far below the top of the view a shard is taken away.</summary>
    private const int ShardGoneBelowView = 288;

    /// <summary>One of its shards or bubbles: where it is, how it moves and is shown, and the visual that shows it.</summary>
    /// <param name="isShard">Whether it is a shard, which flies from the first, and not a bubble, which waits.</param>
    /// <param name="timeline">Its looks and the cues that move it, played from the beginning.</param>
    /// <param name="visual">What shows it at its own column.</param>
    /// <param name="mirror">What shows its mirror image.</param>
    /// <param name="mirrorSpan">Twice the column of the room it is mirrored across; null for one with no mirror image.</param>
    /// <param name="at">Where in the room it starts.</param>
    /// <param name="speed">How it goes once it moves, in pixels an update.</param>
    protected internal sealed class Piece(
        bool isShard, FrameTimeline timeline, ActorVisual visual, ActorVisual mirror, int? mirrorSpan, PixelPosition at, PixelVelocity speed)
    {
        /// <summary>Whether it is a shard, and not a bubble.</summary>
        public bool IsShard { get; } = isShard;

        /// <summary>Its looks and cues as they play, whose end takes it away.</summary>
        public TimelinePlayer Timeline { get; } = new(timeline);

        /// <summary>The visual that shows it at its own column.</summary>
        public ActorVisual Visual { get; } = visual;

        /// <summary>The visual that shows its mirror image across the tube, its own picture mirrored, while it is <see cref="Reflected"/>.</summary>
        public ActorVisual Mirror { get; } = mirror;

        /// <summary>Twice the column of the room it is mirrored across; null for one with no mirror image.</summary>
        public int? MirrorSpan { get; } = mirrorSpan;

        /// <summary>Its own column, which it is shown at or mirrored across the tube from.</summary>
        public Pixels X { get; set; } = at.X;

        /// <summary>How far down the room it is.</summary>
        public Pixels Y { get; set; } = at.Y;

        /// <summary>How it goes, in pixels an update; swaying, only up or down is read of it.</summary>
        public PixelVelocity Speed { get; set; } = speed;

        /// <summary>How it moves now, as its timeline's cues have it.</summary>
        public Motion Moving { get; set; } = isShard ? Motion.Flying : Motion.Still;

        /// <summary>Whether it is shown at its mirror image across the tube as well as at its own column.</summary>
        public bool Reflected { get; set; }

        /// <summary>Where its sway is round the turn, in the cartridge's 256 steps of it.</summary>
        public int Sway { get; set; }
    }

    /// <summary>The files of its shards' timelines, in the order of <see cref="Shards"/>; none until its data is read.</summary>
    private readonly List<string> _shardTimelines = [];

    /// <summary>Its shards and bubbles still there, in the order they were let out; none before it bursts.</summary>
    private readonly List<Piece> _pieces = [];

    /// <summary>What has become of it so far, each stage of it a state of its own.</summary>
    private readonly StateMachine<GlassTube> _phase;

    /// <summary>Makes it, in the first of its stages.</summary>
    public GlassTube()
    {
        _phase = new StateMachine<GlassTube>(this, new Intact());
    }
    /// <summary>The hold it has on Samus while it breaks.</summary>
    private readonly Hold _hold = new();

    /// <summary>How many updates are left of its cracking, or of its lying burst.</summary>
    private int _timer;

    /// <summary>Whether its pieces' pictures are shown, not made clear for a look drawn in its place.</summary>
    private bool _showsOwn = true;

    /// <summary>What a look that draws in its place sees of it, once asked.</summary>
    private SeenGlassTube? _seen;

    /// <summary>What a look draws it by: its definition's file's name, <c>glass_tube</c>.</summary>
    /// <remarks>Its definition's file's name, <c>glass_tube</c>.</remarks>
    public virtual string LookName => Path.GetFileNameWithoutExtension(DataFile);

    /// <summary>What a look sees of it.</summary>
    public virtual object Seen => _seen ??= new SeenGlassTube(this);

    /// <summary>
    /// Its pieces' pictures are shown, or made clear, as the look that draws in its place has it (#5311): made clear, they go on
    /// being stepped and moved as ever, and a piece let out from then is made clear too.
    /// </summary>
    /// <param name="shown">False while a look draws in its place.</param>
    public virtual void ShowOwn(bool shown)
    {
        if (_showsOwn == shown)
            return;
        _showsOwn = shown;
        foreach (Piece piece in _pieces)
        {
            piece.Visual.Tint(shown ? Colors.White : new Color(1, 1, 1, 0));
            piece.Mirror.Tint(shown ? Colors.White : new Color(1, 1, 1, 0));
        }
    }

    /// <summary>The visuals of its shards, each and its mirror image across the tube, in the order they were let out.</summary>
    internal virtual IEnumerable<ActorVisual> ShardVisuals => _pieces.Where(piece => piece.IsShard).SelectMany(piece => new[] { piece.Visual, piece.Mirror });

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _shardTimelines.Clear();
        _shardTimelines.AddRange(Values.Shards);
        if (_shardTimelines.Count != Shards.Length)
            throw new InvalidDataException($"The glass tube must name {Shards.Length} shards.");
    }

    /// <summary>The water the tube holds back.</summary>
    /// <exception cref="InvalidOperationException">The tube's room has no liquid.</exception>
    protected virtual Liquid Water => Room.Liquid ?? throw new InvalidOperationException($"The glass tube \"{Name}\" stands in a room with no liquid to hold back.");

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        if (Room.Progress.Has(StoryEvents.MaridiaTubeBroken))
        {
            // It was broken before: it is open, and the water is in.
            Water.LetIn();
            Room.Terrain.ApplyPatch(Values.OpenPatch);
            Room.Remove(this);
            return;
        }

        _phase.ChangeTo(new Intact());
        Show(Values.IntactPicture);
    }

    /// <summary>What it shows as its room is entered, before anything in it has played: whole, as it is until it is broken: its intact picture on each of its visuals.</summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>The pictures, the first beneath the others.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        var intact = new TimelineStep(Values.IntactPicture, 1, []);
        return [.. GetChildren().OfType<ActorVisual>().Select(visual => Rooms.RestPicture.Of(content, visual, intact))];
    }

    /// <summary>Whether hits of a side can land on it now: not the enemies', and only while it is whole.</summary>
    /// <param name="side">Whose hit it is: the player's, the enemies' or the room's.</param>
    /// <returns>True where one can.</returns>
    public virtual bool IsHitBy(HitSide side) => side != HitSide.Enemies && _phase.Current is Intact;

    /// <summary>Its glass is a wall of the room, and what is solid of it the room's blocks.</summary>
    public virtual bool IsOfTheRoom => true;

    /// <summary>Takes a hit that landed on it: a power bomb's cracks it, and any other does nothing.</summary>
    /// <param name="hit">The hit.</param>
    /// <param name="part">The part of it the hit landed on.</param>
    /// <returns>What became of the hit.</returns>
    public virtual HitResult TakeHit(Hit hit, Collider part)
    {
        if (_phase.Current is not Intact)
            return HitResult.Ignored;
        if (!hit.Carries(new HitKind(HitKinds.PowerBomb)))
        {
            Sound(Values.DudSound);
            return HitResult.Absorbed;
        }

        _phase.ChangeTo(new WaitingForSamus());
        return HitResult.Hurt;
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        _phase.Step();
    }

    /// <summary>Whole, until a power bomb's blast reaches it.</summary>
    private sealed class Intact : State<GlassTube>
    {
        /// <inheritdoc/>
        public override State<GlassTube> Step(GlassTube glassTube)
        {
            return glassTube._phase.Current;
        }
    }

    /// <summary>Hit, and waiting for the next thing Samus does.</summary>
    private sealed class WaitingForSamus : State<GlassTube>
    {
        /// <inheritdoc/>
        public override State<GlassTube> Step(GlassTube glassTube)
        {
            Player samus = glassTube.Room.Player;
            GameInput input = samus.Input;
            bool acted = input.WasPressed(Actions.Run) || input.WasPressed(Actions.ItemCancel) || input.WasPressed(GameAction.Left)
                || input.WasPressed(GameAction.Right) || input.WasPressed(GameAction.Jump) || samus.IsShotPressed(input);
            if (!acted)
                return glassTube._phase.Current;

            // She is stopped as she is while it breaks, and goes on from there with the speed she had.
            glassTube._hold.TakeAsTheyAre(samus, shownStill: true);
            // The shards the crack flies apart in stay about it until their own timelines have them fall.
            glassTube.Leave(glassTube.Values.CrackEffect, mirrored: false);
            foreach (string shard in glassTube.Values.FlyingShards)
                glassTube.Leave(shard, mirrored: false);
            foreach (string shard in glassTube.Values.MirroredFlyingShards)
                glassTube.Leave(shard, mirrored: true);
            glassTube.Show(glassTube.Values.CrackingPicture);
            glassTube._timer = 50;
            glassTube._phase.ChangeTo(new Cracking());
            return glassTube._phase.Current;
        }
    }

    /// <summary>The crack spreads while she is held.</summary>
    private sealed class Cracking : State<GlassTube>
    {
        /// <inheritdoc/>
        public override State<GlassTube> Step(GlassTube glassTube)
        {
            if (--glassTube._timer > 0)
                return glassTube._phase.Current;
            glassTube.Sound(glassTube.Values.BreakSound);
            // Its own picture is shown before its pieces are let out, whose visuals are theirs.
            glassTube.Show(glassTube.Values.ShatteredPicture);
            glassTube._pieces.Clear();
            for (int shard = 0; shard < Shards.Length; shard++)
                glassTube.LetOut(true, glassTube._shardTimelines[shard], CrackAt + Shards[shard].From, Shards[shard].Speed, Shards[shard].MirrorSpan);
            foreach (PixelOffset bubble in Bubbles)
                glassTube.LetOut(false, glassTube.Values.BubbleTimeline, bubble, BubbleSpeed, mirrorSpan: null);

            glassTube.Room.Shake(1, 64, ShakeWay.Both, ShakeReach.TilesAndBackdrops);
            glassTube.Room.Terrain.ApplyPatch(glassTube.Values.OpenPatch);
            if (glassTube.Room.TellsLooks)
                glassTube.Room.Shows(ShatteredCue, glassTube.Position + CrackAt);
            glassTube._timer = ShatteredUpdates;
            glassTube._phase.ChangeTo(new Shattered());
            return glassTube._phase.Current;
        }
    }

    /// <summary>Burst, its pieces flying, until it is broken for good and she is let go.</summary>
    private sealed class Shattered : State<GlassTube>
    {
        /// <inheritdoc/>
        public override State<GlassTube> Step(GlassTube glassTube)
        {
            glassTube.StepPieces();
            if (--glassTube._timer > 0)
                return glassTube._phase.Current;
            glassTube.Room.Progress.Record(StoryEvents.MaridiaTubeBroken);
            glassTube.Water.LetIn();
            glassTube._hold.LetGo();
            glassTube._phase.ChangeTo(new Settling());
            if (glassTube._pieces.Count == 0)
                glassTube.Room.Remove(glassTube);
            return glassTube._phase.Current;
        }
    }

    /// <summary>Done, but for the last of its pieces.</summary>
    private sealed class Settling : State<GlassTube>
    {
        /// <inheritdoc/>
        public override State<GlassTube> Step(GlassTube glassTube)
        {
            // It is done once the last of its pieces is gone.
            glassTube.StepPieces();
            if (glassTube._pieces.Count == 0)
                glassTube.Room.Remove(glassTube);
            return glassTube._phase.Current;
        }
    }

    /// <summary>
    /// Lets out a shard or a bubble at <paramref name="from"/>, going at <paramref name="speed"/>. It shows nothing
    /// until its first update, the one after the burst, plays its timeline's first step.
    /// </summary>
    /// <param name="isShard">Whether it is a shard, and not a bubble.</param>
    /// <param name="timelineFile">Where its timeline lies in the assets tree.</param>
    /// <param name="from">From where the tube stands.</param>
    /// <param name="speed">In pixels an update; a bubble goes at it only once its timeline has it rise.</param>
    /// <param name="mirrorSpan">Twice the column of the room it is mirrored across; null for one with no mirror image.</param>
    protected virtual void LetOut(bool isShard, string timelineFile, PixelOffset from, PixelVelocity speed, int? mirrorSpan)
    {
        FrameTimeline timeline = FrameTimeline.Read(Room.Content, timelineFile);
        ActorVisual Visual(string name)
        {
            var visual = new ActorVisual { Name = name, ZAsRelative = false, ZIndex = RoomDepth.Launched };
            AddChild(visual);
            visual.Bind(Room.Content);
            visual.SetShown(false);
            if (!_showsOwn)
                visual.Tint(new Color(1, 1, 1, 0));
            return visual;
        }

        string name = isShard ? "Shard" : "Bubble";
        ActorVisual own = Visual(name), mirror = Visual(name + "Mirror");
        mirror.Mirror(true);
        _pieces.Add(new Piece(isShard, timeline, own, mirror, mirrorSpan, Position + from, speed));
    }

    /// <summary>Plays an update of each of its pieces in turn, and takes away those that are gone.</summary>
    protected virtual void StepPieces()
    {
        for (int index = 0; index < _pieces.Count; index++)
        {
            Piece piece = _pieces[index];
            if (StepPiece(piece))
                continue;
            foreach (ActorVisual visual in new[] { piece.Visual, piece.Mirror })
            {
                visual.SetShown(false);
                visual.QueueFree();
            }

            _pieces.RemoveAt(index--);
        }
    }

    /// <summary>
    /// Plays one update of a piece: it moves, and a shard far enough below the view is taken away before its turn to
    /// be shown, as the cartridge's moves come before its animations; then its timeline's cues are acted on and it is
    /// shown. Returns whether it is still there.
    /// </summary>
    /// <param name="piece">A shard or bubble let out and not yet gone.</param>
    /// <returns>True while the piece is still there.</returns>
    protected virtual bool StepPiece(Piece piece)
    {
        Move(piece);
        if (piece.IsShard && piece.Y.Whole - Room.Camera.Top >= ShardGoneBelowView)
            return false;

        foreach (string cue in piece.Timeline.Step())
        {
            switch (cue)
            {
                case "reflected":
                    piece.Reflected = true;
                    break;
                case "rise":
                    piece.Moving = Motion.Flying;
                    break;
                case "fall":
                    piece.Moving = Motion.Swaying;
                    break;
                case "sway":
                    // The sway starts at the step of the first half turn the top seven bits of the number name; a
                    // shard sinks from then on.
                    piece.Sway = Room.Random.Draw().Part(9, 7);
                    if (piece.IsShard)
                        piece.Speed = piece.Speed.WithY(ShardSinkSpeed);
                    break;
                case "end":
                    return false;
                default:
                    throw new InvalidOperationException($"A piece of the glass tube's timeline gives the cue \"{cue}\", which it does not know.");
            }
        }

        ShowPiece(piece);
        return true;
    }

    /// <summary>Moves a piece an update as it moves now.</summary>
    /// <param name="piece">Whose place is changed, and its sway's step moved on while it sways.</param>
    protected virtual void Move(Piece piece)
    {
        switch (piece.Moving)
        {
            case Motion.Still:
                break;
            case Motion.Flying:
                (piece.X, piece.Y) = (piece.X + piece.Speed.X, piece.Y + piece.Speed.Y);
                break;
            case Motion.Swaying:
                (piece.X, piece.Y) = (piece.X + SwaySpeed(piece.Sway), piece.Y + piece.Speed.Y);
                piece.Sway = (piece.Sway + (piece.IsShard ? ShardSwaySteps : BubbleSwaySteps)) & 255;
                break;
            default:
                throw new InvalidOperationException($"A piece of the glass tube moves in no way {piece.Moving}.");
        }
    }

    /// <summary>
    /// How far across a piece sways an update at a step of its sway: a quarter of the cartridge's sine there, in
    /// 256ths of a pixel, rounded down. The cartridge keeps the step it reads to the turn's second and fourth
    /// quarters: one in the first or third is read a quarter turn on.
    /// </summary>
    /// <param name="sway">The step, 0 to 255, a whole turn being 256.</param>
    /// <returns>How far, in pixels; less than nothing for leftward.</returns>
    protected virtual Pixels SwaySpeed(int sway)
    {
        int step = sway % 128 < 64 ? (sway + 64) & 255 : sway;
        return CartridgeAngles.From256ths(CartridgeAngles.SignedSine(step) >> 2);
    }

    /// <summary>Shows a piece where it is, at its own column, and at its mirror image across the tube while it is reflected.</summary>
    /// <param name="piece">Shown in its timeline's picture now; a reflected one must be one with a mirror image.</param>
    protected virtual void ShowPiece(Piece piece)
    {
        TimelineStep shown = piece.Timeline.Shown;
        int column = piece.X.Whole, down = piece.Y.Whole - Position.Y.Whole;
        piece.Visual.Show(shown);
        piece.Visual.SetShown(true);
        piece.Visual.Position = new Vector2(column - Position.X.Whole, down);

        bool mirrored = piece.Reflected && shown.Picture.Length > 0;
        piece.Mirror.SetShown(mirrored);
        if (!mirrored)
            return;
        int span = piece.MirrorSpan
            ?? throw new InvalidOperationException($"A piece of the glass tube showing \"{shown.Picture}\" is reflected, and has nothing it is mirrored across.");
        piece.Mirror.Show(shown);
        piece.Mirror.Position = new Vector2(span - column - Position.X.Whole, down);
    }

    /// <summary>Leaves an effect in the room at the crack, which goes on by itself.</summary>
    /// <param name="effect">Where its timeline lies in the assets tree; empty for none.</param>
    /// <param name="mirrored">Whether it is shown mirrored left to right about the crack.</param>
    protected virtual void Leave(string effect, bool mirrored)
    {
        if (effect.Length == 0)
            return;
        Effect left = Effect.Of(FrameTimeline.Read(Room.Content, effect), Position + CrackAt);
        Room.Spawn(left);
        if (mirrored)
            EntityNode.ChildrenOf<ActorVisual>(left).Single().Mirror(true);
    }

    /// <summary>Shows one of its own pictures; its pieces' visuals show theirs.</summary>
    /// <param name="picture">The tube whole, cracking or burst, by its path in the assets tree.</param>
    protected virtual void Show(string picture)
    {
        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>())
        {
            if (!_pieces.Any(piece => piece.Visual == visual || piece.Mirror == visual))
                visual.Show(picture);
        }
    }
}
