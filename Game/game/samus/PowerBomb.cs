using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game;

/// <summary>
/// One of Samus's power bombs: it lies where it was laid until its fuse runs out, and then its blast spreads out from
/// it as an oval wider than it is tall. On every update of the blast its hit lands on everything the blast reaches
/// that it has not hit lately, and on the blocks along the border of its reach; so what stays inside a blast long
/// enough is hit twice. An enemy is reached by its middle, as the cartridge's sweep of the enemies reaches it; a
/// door or gate only as the border of the reach passes over it, as the cartridge's react to the blocks the blast
/// bombs; anything else by the rectangle of the reach, but that what the enemies have launched is passed by: the few
/// of those the cartridge's blast catches ask it themselves (<see cref="Catches"/>).
/// </summary>
/// <remarks>
/// Its data gives how far the blast reaches across on each of its updates, one after another, from the update after
/// the fuse runs out; nought is an update on which it reaches nothing but the terrain where it lies, as while it
/// gathers. The blast ends on the update after the last of them.
/// <code>{ "fuse_updates": 60, "blast_reaches": [0, 0, 4, 4, 5, 6], "flash_blast_reaches": [4, 4, 5], "height_parts": 3, "width_parts": 4, "rehit_after": 48 }</code>
/// What is seen of a blast is given beside its reaches, update for update: the oval shown ("blast_ovals", how far
/// across, nought for none) and the colour it adds to everything inside it ("blast_glows", as red, green and blue
/// in one number), and the same for a crystal flash's blast ("flash_blast_ovals", "flash_blast_glows"). The ovals
/// are the cartridge's own, close to the blast's reach but not it, and the glow goes on fading after the blast has
/// done growing.
/// A blast that ends where the Samus who laid it lies may start a crystal flash. The bomb is then kept, holding its
/// place among her power bombs, until the flash's rise is done and the flash's own blast begins: that blast is this
/// bomb's too, from where she has risen to, by "flash_blast_reaches", the first of which it reaches on the update it
/// begins. It strikes no terrain and offers no flash.
/// </remarks>
[ModOverridable]
public partial class PowerBomb : Projectile, IOpeningStep, IClosingStep
{
    /// <summary>What its data file gives it, read as it is launched; null before.</summary>
    private PowerBombValues? _values;

    /// <summary>The values its data file gives it.</summary>
    public virtual PowerBombValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <summary>The data file its values are read from, by its path.</summary>
    [Export(PropertyHint.File)]
    public virtual string DataFile { get; set; } = "";

    /// <summary>A power bomb is not tried against the enemies' shots as her shots are.</summary>
    protected override bool MeetsShots => false;

    /// <summary>
    /// The update of the blast on which each thing that is no enemy was last hit, which it is not hit again within so
    /// many of ("rehit_after").
    /// </summary>
    private readonly Dictionary<IHittable, int> _reachedAt = [];

    /// <summary>How many updates of the blast it plays have been played; none until it first reaches out.</summary>
    private int _blastUpdate;

    /// <summary>How far across the blast reaches now either way, in pixels; none before it grows and once it is over.</summary>
    private int _reach;

    /// <summary>
    /// What it is now: a bomb whose fuse runs, a blast that reaches out (its own or a crystal flash's), a blast done that
    /// waits to learn whether a crystal flash takes it, or a blast whose last reach is done. Its stages change as the
    /// update opens; the fuse runs out in the shots' own step.
    /// </summary>
    private readonly StateMachine<PowerBomb> _stage;

    /// <summary>A power bomb, its fuse running.</summary>
    public PowerBomb() => _stage = new StateMachine<PowerBomb>(this, new Fused());

    /// <summary>The bomb lies there, its fuse running.</summary>
    private sealed class Fused : State<PowerBomb>
    {
        /// <inheritdoc/>
        public override State<PowerBomb> Step(PowerBomb bomb) => this;
    }

    /// <summary>Its blast reaches out, a reach further each update.</summary>
    /// <param name="ofFlash">Whether the blast is a crystal flash's, and not the bomb's own.</param>
    private sealed class Blasting(bool ofFlash) : State<PowerBomb>
    {
        /// <summary>Whether the blast is a crystal flash's.</summary>
        public bool OfFlash => ofFlash;

        /// <inheritdoc/>
        public override State<PowerBomb> Step(PowerBomb bomb)
        {
            int[] reaches = ofFlash ? bomb.Values.FlashBlastReaches : bomb.Values.BlastReaches;
            if (bomb._blastUpdate < reaches.Length)
            {
                bomb._reach = reaches[bomb._blastUpdate];
                bomb._blastUpdate++;
                bomb.QueueRedraw();
                return this;
            }

            // The blast is over before anything is asked for again.
            Room room = bomb.Room;
            bomb._reach = 0;
            bomb.QueueRedraw();
            if (bomb.Launcher is not Samus samus)
            {
                bomb._stage.ChangeTo(new Ended(ofFlash));
                bomb.Leave(room);
                return bomb._stage.Current;
            }

            if (ofFlash)
            {
                bomb._stage.ChangeTo(new Ended(ofFlash));
                samus.CrystalFlashBlastEnded();
                bomb.Leave(room);
                return bomb._stage.Current;
            }

            // The blast's end offers a crystal flash to the Samus who laid it, should she lie exactly where it lay.
            // She says on this update whether one begins: the bomb waits for that, and leaves if none does.
            bomb._stage.ChangeTo(new Awaiting());
            samus.PowerBombBlastEnded(bomb);
            return bomb._stage.Current;
        }
    }

    /// <summary>Its blast is done, and it waits to learn whether a crystal flash takes it.</summary>
    private sealed class Awaiting : State<PowerBomb>
    {
        /// <inheritdoc/>
        public override State<PowerBomb> Step(PowerBomb bomb) => this;
    }

    /// <summary>The last reach of the blast it played is done, and it has left.</summary>
    /// <param name="ofFlash">Whether the blast was a crystal flash's.</param>
    private sealed class Ended(bool ofFlash) : State<PowerBomb>
    {
        /// <summary>Whether the blast was a crystal flash's.</summary>
        public bool OfFlash => ofFlash;

        /// <inheritdoc/>
        public override State<PowerBomb> Step(PowerBomb bomb) => this;
    }

    /// <summary>
    /// Whether its blast, or the blast of the crystal flash it started, is under way: from the fuse's end, once the
    /// blast's own sound has been asked for, until its last reach is done. While it waits for a flash's rise no blast
    /// is under way.
    /// </summary>
    public virtual bool IsExploding => _stage.Current is Blasting;

    /// <summary>
    /// The step of the blast's ovals and glows (<see cref="ShownOvals"/>, <see cref="ShownGlows"/>) shown now: the
    /// update the blast last played, from nought; -1 while none is, before the fuse is out, through a crystal flash's
    /// rise and once the blast is over.
    /// </summary>
    public virtual int BlastShown => _stage.Current is Blasting ? _blastUpdate - 1 : -1;

    /// <summary>Whether the blast it plays is a crystal flash's, not its own.</summary>
    public virtual bool PlaysFlashBlast => _stage.Current is Blasting { OfFlash: true } or Ended { OfFlash: true };

    /// <summary>The ovals of the blast it plays, its own or a crystal flash's.</summary>
    public virtual IReadOnlyList<int> ShownOvals => _stage.Current is Blasting { OfFlash: true } or Ended { OfFlash: true } ? Values.FlashBlastOvals : Values.BlastOvals;

    /// <summary>The glows of the blast it plays, its own or a crystal flash's.</summary>
    public virtual IReadOnlyList<int> ShownGlows => _stage.Current is Blasting { OfFlash: true } or Ended { OfFlash: true } ? Values.FlashBlastGlows : Values.BlastGlows;

    /// <summary>The reaches of the blast it plays, its own or a crystal flash's, one an update.</summary>
    public virtual IReadOnlyList<int> ShownReaches => _stage.Current is Blasting { OfFlash: true } or Ended { OfFlash: true } ? Values.FlashBlastReaches : Values.BlastReaches;

    /// <summary>
    /// How many updates it lies there before its blast begins: its values' fuse, unless a game's rule has laid it with a
    /// shorter one (<see cref="ShortenFuse"/>).
    /// </summary>
    public virtual int FuseUpdates { get; private set; }

    /// <summary>Leaves its fuse no more than <paramref name="updates"/> updates long, as a game's rule that lays it with a shorter fuse does.</summary>
    /// <param name="updates">The most updates it may lie there; one shorter already is left as it is.</param>
    public virtual void ShortenFuse(int updates) => FuseUpdates = Math.Min(FuseUpdates, updates);

    /// <summary>How many updates are left of its fuse; nought once it is out.</summary>
    public virtual int FuseLeft => _stage.Current is Fused ? Math.Max(0, FuseUpdates - Age) : 0;

    /// <summary>How far down an oval reaches that reaches <paramref name="across"/> across.</summary>
    /// <param name="across">How far the oval reaches either side of the bomb, in pixels.</param>
    /// <returns>How far it reaches above and below, in pixels.</returns>
    public virtual float DownOf(float across) => across * Values.HeightParts / Math.Max(1, Values.WidthParts);

    /// <summary>
    /// Whether the blast as it stands catches what lies at <paramref name="at"/>: nearer than its reach across, and
    /// than its reach down, as the cartridge's test that the few enemy shots which ask make (<c>$86:8D5C</c>, Draygon's
    /// goop among them). No blast under way catches nothing.
    /// </summary>
    /// <param name="at">The place in the room of the shot that asks, by its whole pixels.</param>
    /// <returns>True where it does.</returns>
    public virtual bool Catches(PixelPosition at)
    {
        if (!IsExploding || _blastUpdate == 0 || _reach <= 0)
            return false;
        int parts = Math.Max(1, Values.WidthParts);
        int down = (_reach * Values.HeightParts + (parts - 1) / 2) / parts;
        return Math.Abs(Position.X.Whole - at.X.Whole) < _reach && Math.Abs(Position.Y.Whole - at.Y.Whole) < down;
    }

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        // Its purple glows as it pulses, lighting nothing (#3999): the extractor's map of its pictures
        // holds that purple alone, as pictured. Presentation alone.
        AddChild(new Engine.Actors.Components.SurfaceEmission { Name = "Glow", GlowsByMap = true, FollowsColours = true, Strength = 0 });
        LoadValues(room.Content);
        FuseUpdates = Values.FuseUpdates;

        // The blast's oval adds its colour to what lies beneath it, over everything of the room; or its explosion is
        // drawn anew, with effects in depth, made through the room's looks (#5311), where no look takes its place.
        Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };
        ZIndex = RoomDepth.Overlay;
        room.LoadLook(Effects.PowerBombInDepth.LookName, this, static bomb => new Engine.Looks.SeenShot(bomb), static bomb => bomb.AddChild(bomb._inDepth = new Effects.PowerBombInDepth()));
        // Its blast's oval is drawn by a look that gives draw_power_bomb_blast, where one does.
        room.JoinDrawn(DrawnBlast.Name, this, static bomb => bomb._drawnBlast = new DrawnBlast(bomb));
    }

    /// <summary>Its explosion drawn anew, where the game's own was made for it; none where a look took its place.</summary>
    private Effects.PowerBombInDepth? _inDepth;

    /// <summary>Its blast's oval, as a thing a look draws in the game's place; none where no look gives the function that draws it.</summary>
    private DrawnBlast? _drawnBlast;

    /// <summary>Whether its blast's oval is drawn, not left to a look drawn in its place.</summary>
    private bool _drawsOwnBlast = true;

    /// <summary>Its blast's oval is drawn by a look no more as it leaves the room.</summary>
    public override void _ExitTree()
    {
        base._ExitTree();
        if (_drawnBlast is { } drawn)
            Room.Of(this)?.LeaveDrawn(drawn);
    }

    /// <summary>
    /// The oval of a power bomb's blast as a thing a look draws in the game's place (#5311): the looks that give
    /// <c>draw_power_bomb_blast</c> are asked to draw it each frame shown while its bomb is in the room, handed the bomb as a
    /// look sees it (<see cref="SeenPowerBomb"/>), and the bomb draws the cartridge's oval only where the last of them asks
    /// (<c>draw_base()</c>). The bomb itself, its blast, its sound and its timing stay the game's.
    /// </summary>
    /// <param name="bomb">The bomb whose blast it is, which draws its own oval again where a look asks.</param>
    protected internal sealed class DrawnBlast(PowerBomb bomb) : Engine.Looks.IDrawnByLook
    {
        /// <summary>The name a look draws it by, after <c>draw_</c>.</summary>
        public const string Name = "power_bomb_blast";

        /// <summary>The bomb as a look sees it, made the first time one asks; null before.</summary>
        private SeenPowerBomb? _seen;

        /// <summary>The name a look draws it by, <see cref="Name"/>.</summary>
        public string LookName => Name;

        /// <summary>The bomb as a look sees it, a <see cref="SeenPowerBomb"/>.</summary>
        public object Seen => _seen ??= new SeenPowerBomb(bomb);

        /// <summary>Has the bomb draw its blast's oval itself, or leave it to the look, drawn again only as this changes.</summary>
        /// <param name="shown">Whether the bomb draws it, as the last look asked by <c>draw_base()</c>.</param>
        public void ShowOwn(bool shown)
        {
            if (bomb._drawsOwnBlast == shown)
                return;
            bomb._drawsOwnBlast = shown;
            bomb.QueueRedraw();
        }
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        // Blasting, it strikes the terrain along the border of its reach here, in the shots' own step.
        if (_stage.Current is not Fused)
        {
            if (StrikesItsBorder)
                StrikeBorder(room, Hit);
            return;
        }

        BallThrow.By(this, FuseUpdates - Age);
        if (Age < FuseUpdates)
            return;

        // The fuse is out: the bomb is gone, and its blast takes its first step as the next update opens.
        // Its own sound is asked for before the blast is under way, which turns every other sound away.
        room.Sounds.Request(Data.Sounds.PowerBombExplosion, channel: "explosions", priority: SoundPriority.Essential);
        // The blast is felt, heavy, for as long as it reaches out: one reach an update.
        room.Sounds.RequestRumble(new Rumble(RumbleStrength.Heavy, Values.BlastReaches.Length));
        _stage.ChangeTo(new Blasting(ofFlash: false));
        StopShowing();
    }

    /// <summary>
    /// Plays one update of the blast as the update opens, before anyone acts: it reaches further, and once its
    /// reaches are done the bomb leaves. Its hit lands on the terrain along the border of its reach in the shots'
    /// own step, and on what it reaches as the update ends, as the cartridge's does.
    /// </summary>
    /// <param name="room">The room it lies in, which it leaves once its blast is over.</param>
    public virtual void StepOpening(Room room)
    {
        _stage.Step();
    }

    /// <summary>No crystal flash takes the bomb whose blast is done: it leaves.</summary>
    /// <param name="room">The room it leaves; a bomb that does not wait stays in it.</param>
    public virtual void LeaveAfterBlast(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        if (_stage.Current is Awaiting)
            Leave(room);
    }

    /// <summary>
    /// The crystal flash this bomb's blast started has finished its rise: the flash's own blast begins from
    /// <paramref name="at"/>, reaching its first reach on this update.
    /// </summary>
    /// <param name="at">Where in the room Samus has risen to, the middle of the flash's blast.</param>
    /// <exception cref="InvalidOperationException">The bomb does not wait for a crystal flash, or its data gives the flash's blast no reach.</exception>
    public virtual void BeginFlashBlast(PixelPosition at)
    {
        if (_stage.Current is not Awaiting || Values.FlashBlastReaches.Length == 0)
            throw new InvalidOperationException("A power bomb begins a crystal flash's blast only while it waits for one, with reaches to give it.");
        Position = at;
        _stage.ChangeTo(new Blasting(ofFlash: true));
        (_reach, _blastUpdate) = (Values.FlashBlastReaches[0], 1);
        QueueRedraw();
    }

    /// <summary>
    /// As the update ends the blast's hit lands on what it reaches; a blast that has not grown from nothing reaches
    /// nothing.
    /// </summary>
    /// <param name="room">The room, whose enemies and other things it reaches.</param>
    public virtual void StepClosing(Room room)
    {
        if (_stage.Current is Fused or Awaiting || _blastUpdate == 0 || _reach <= 0)
            return;
        int parts = Math.Max(1, Values.WidthParts);
        int across = _reach, down = (across * Values.HeightParts + (parts - 1) / 2) / parts;
        var blast = PixelRect.Around(Position.X.Whole, Position.Y.Whole, _reach, down);
        var lately = new HashSet<IHittable> { this };
        foreach ((IHittable reached, int at) in _reachedAt)
        {
            if (_blastUpdate - at < Values.RehitAfter)
                lately.Add(reached);
        }

        // An enemy the blast harms makes no cry, as on the cartridge.
        Hit hit = Hit with { Quiet = true };

        // The enemies are swept in the reverse of the order they take their turns in. One is reached when its middle
        // lies nearer than the reach both across and up and down, and from then on takes its turns however far from
        // the view it is. A kill changes the reach across for the rest of this update's sweep. One still in its own
        // wait after a hit is passed, as the cartridge's sweep passes an enemy whose invincibility runs: the blast's
        // own hit leaves it that wait (a power bomb's reaction's unhittable updates).
        foreach (Enemy enemy in room.Enemies.Reverse().ToList())
        {
            if (enemy.IsDead || enemy.IsSafeFromHits || !(enemy.IsHitBy(hit.Side) || enemy is Enemies.IReachedByBlast { IsReachedByBlast: true }))
                continue;
            if (Math.Abs(Position.X.Whole - enemy.Position.X.Whole) >= across || Math.Abs(Position.Y.Whole - enemy.Position.Y.Whole) >= down)
                continue;
            Collider? hurtbox = EntityNode.CollidersOf(enemy).FirstOrDefault(collider => collider.Enabled && collider.Role == ColliderRole.Hurtbox);
            if (hurtbox is null)
                continue;
            HitResult result = enemy.TakeHit(hit, hurtbox);
            if (result == HitResult.Ignored)
                continue;
            enemy.AlwaysActive = true;
            if (result == HitResult.Destroyed)
            {
                across = enemy.RespawnsWhenKilled ? Values.ReachAfterRespawningKill : 0;
                Effects.DustCrumble.Begin(enemy);
            }
        }

        // What is neither an enemy nor a door or gate is reached by the rectangle of the reach. What the enemies
        // have launched is passed by: the few of it that a blast catches ask it themselves (Catches).
        foreach ((IHittable target, Collider _, HitResult result) in room.DeliverHit(
            hit, blast, from: Launcher, skipping: lately,
            landsOn: target => target is not (Enemy or Engine.World.Objects.Barrier or Projectile { Side: HitSide.Enemies })))
        {
            if (result != HitResult.Ignored)
                _reachedAt[target] = _blastUpdate;
        }
    }

    /// <summary>
    /// Whether the blast strikes the border of its reach on this update: it has grown, and it is no crystal flash's,
    /// which strikes no terrain, nor a bomb's that waits.
    /// </summary>
    public virtual bool StrikesItsBorder => _blastUpdate > 0 && _stage.Current is Blasting { OfFlash: false } or Ended { OfFlash: false };

    /// <summary>
    /// Strikes the border of the blast's reach as it stands with <paramref name="hit"/>, as its own strike does: what a
    /// Chainsaw shot does while the blast goes on, as the cartridge's Chainsaw runs the Power Bomb's own step (#4374).
    /// </summary>
    /// <param name="room">The room whose blocks are struck.</param>
    /// <param name="hit">What they are struck with: the Chainsaw's own hit, say, in place of the blast's.</param>
    public virtual void StrikeBorder(Room room, Hit hit)
    {
        ArgumentNullException.ThrowIfNull(room);
        ArgumentNullException.ThrowIfNull(hit);
        StrikeBorder(room, Math.Max(0, _reach), hit);
    }

    /// <summary>
    /// Strikes only the tiles along the border of a reach, held to the room, as the cartridge's blast does on every update
    /// it runs: its top row left to right, its left column top to bottom, its bottom row left to right and its right column
    /// top to bottom, so that each corner is struck twice and a reach of nought strikes the block it lies in four times.
    /// </summary>
    /// <param name="room">The room whose blocks are struck.</param>
    /// <param name="across">How far across the reach goes either way, in pixels; up and down it goes in proportion, rounded down.</param>
    /// <param name="hit">What they are struck with.</param>
    [ModName("strike_border_at")]
    protected virtual void StrikeBorder(Room room, int across, Hit hit)
    {
        Terrain terrain = room.Terrain;
        int tile = terrain.TileSize, down = across * Values.HeightParts / Math.Max(1, Values.WidthParts);
        int left = Math.Max(0, Position.X.Whole - across) / tile;
        int right = Math.Min(terrain.WidthInPixels / tile - 1, (Position.X.Whole + across) / tile);
        int top = Math.Max(0, Position.Y.Whole - down) / tile;
        int bottom = Math.Min(terrain.HeightInPixels / tile - 1, (Position.Y.Whole + down) / tile);
        for (int column = left; column <= right; column++)
            StrikeTile(room, column, top, hit);
        for (int row = top; row <= bottom; row++)
            StrikeTile(room, left, row, hit);
        for (int column = left; column <= right; column++)
            StrikeTile(room, column, bottom, hit);
        for (int row = top; row <= bottom; row++)
            StrikeTile(room, right, row, hit);
    }

    /// <summary>
    /// Lands the blast's hit on whatever block covers the tile at <paramref name="column"/>, <paramref name="row"/>, and
    /// on a door, a gate or an item that stands in that tile, which the cartridge's blast reaches only so.
    /// </summary>
    /// <param name="room">The room the tile is of.</param>
    /// <param name="column">The tile's column, counted from the room's left.</param>
    /// <param name="row">The tile's row, counted from the room's top.</param>
    /// <param name="hit">What it is struck with.</param>
    protected virtual void StrikeTile(Room room, int column, int row, Hit hit)
    {
        int tile = room.Terrain.TileSize;
        room.Terrain.TakeHit(hit, new PixelRect(column * tile, row * tile, 1, 1));
        var square = new PixelRect(column * tile, row * tile, tile, tile);
        room.DeliverHit(hit, square, from: Launcher, landsOn: target => target is Engine.World.Objects.Barrier);
        Engine.World.Objects.ItemStrike.In(room, hit, square);
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        // What is shown is the oval and the colour of the update the blast last played; a bomb that waits through a
        // crystal flash's rise shows nothing, where the game's own explosion drawn anew was made for it, it is drawn anew in
        // its place with effects in depth (PowerBombInDepth), and a look drawn in its place draws it only where it asks.
        int shown = BlastShown;
        IReadOnlyList<int> ovals = ShownOvals, glows = ShownGlows;
        if (shown < 0 || shown >= ovals.Count || shown >= glows.Count || ovals[shown] <= 0 || !_drawsOwnBlast
            || (_inDepth is not null && GetParent() is Room room && room.Light.Shows(Look.InDepth)))
            return;
        int glow = glows[shown];
        var colour = new Color(((glow >> 16) & 255) / 255f, ((glow >> 8) & 255) / 255f, (glow & 255) / 255f);
        float across = ovals[shown], down = DownOf(ovals[shown]);
        var points = new Vector2[Values.OvalPoints];
        for (int point = 0; point < points.Length; point++)
        {
            float angle = Mathf.Tau * point / points.Length;
            points[point] = new Vector2(Mathf.Cos(angle) * across, Mathf.Sin(angle) * down);
        }

        DrawColoredPolygon(points, colour);
    }

    /// <summary>Reads its values from its data file.</summary>
    /// <param name="content">Where the file is read from: the content of the room it is launched in.</param>
    protected virtual void LoadValues(ContentLibrary content)
    {
        PowerBombValues values = content.Data<PowerBombValues>(DataFile);
        _values = values;
    }
}
