using Engine.Actors;
using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// An enemy a power bomb has killed, crumbling to dust where it died (#4320), as the corpses the baby Metroid has
/// drained do, but faster: each of its pictures as it showed them as it died comes apart a row at a time from the bottom
/// up (<see cref="RowCrumble"/>), dust falling from it as its rows reach the ground. The death the cartridge plays for
/// it is not seen while it crumbles; what the death does in play (its drop, its place, what comes back in its stead)
/// goes on as ever. It is no part of the room's play: it lies among the room's nodes only to be drawn with them, and
/// goes once nothing of it is left or the room is left. With effects in depth switched off
/// (<see cref="Look.InDepth"/>) it shows nothing and the death shows as the cartridge's. Presentation alone.
/// </summary>
/// <remarks>
/// It is one of the game's own looks (#5311), made through the room's looks as the enemy dies: a mod's look takes its place
/// by <c>load_dust_crumble</c>, handed the enemy as a look sees it, and the death then shows as the cartridge's; a look that
/// calls <c>draw_base()</c> has it made too. It joins the room's looks as it comes into the room, crumbles once for each
/// update of the look clock, so it holds while play is held, and shows what it has come to once a frame shown. The dust
/// falling from each of its pictures is a look of the game's own of its own, made through the room's looks as the crumbling
/// is made: a mod's look takes its place by <c>load_crumble_dust</c>, handed the piece it falls from as a look sees it
/// (<see cref="SeenCrumbleDust"/>), and the picture then crumbles with no dust of the game's. The game's dust is Godot's own
/// particles, as it was, which move by Godot's clock and not the look clock.
/// </remarks>
public partial class DustCrumble : Node2D, Engine.Looks.ISteppedLook, Engine.Looks.IDrawnLook
{
    /// <summary>The name a look takes its place by, after <c>load_</c>.</summary>
    public const string LookName = "dust_crumble";

    /// <summary>The name a look takes the place of the dust falling from each of its pictures by, after <c>load_</c>.</summary>
    public const string DustLookName = "crumble_dust";

    /// <summary>
    /// How many of the crumbling's steps it plays every two updates: half as fast as it once did (#4609), still faster
    /// than a drained corpse's one an update, which keeps its own.
    /// </summary>
    private const int StepsPerTwoUpdates = 3;

    /// <summary>One of the enemy's pictures as it showed it, how it comes apart, and the game's dust falling from it; none where a look took its place.</summary>
    /// <param name="shown">The picture, as a visual of the crumbling's own.</param>
    /// <param name="crumble">How its rows come apart.</param>
    private sealed class Piece(ActorVisual shown, RowCrumble crumble)
    {
        /// <summary>The picture, shown at the place, depth and colours the enemy showed it in.</summary>
        public ActorVisual Shown { get; } = shown;

        /// <summary>How its rows come apart, and which are left.</summary>
        public RowCrumble Crumble { get; } = crumble;

        /// <summary>The game's dust falling from it; null where a look took its place.</summary>
        public CpuParticles2D? Dust { get; set; }
    }

    /// <summary>The enemy's pictures, one for each of its visuals that crumbles.</summary>
    private readonly List<Piece> _pieces = [];

    /// <summary>The room the enemy died in; null only before the crumbling is made.</summary>
    private Room? _room;

    /// <summary>What the enemy's death left, not seen while it crumbles; null where it left nothing.</summary>
    private Remains? _remains;

    /// <summary>The update of the look clock it has crumbled to.</summary>
    private long _steppedTo;

    /// <summary>Whether it has crumbled since what it shows was last settled.</summary>
    private bool _crumbled;

    /// <summary>
    /// Starts <paramref name="enemy"/>, which a power bomb has just killed, crumbling where it died, in the room it died
    /// in; its death's remains, if it left any, are not seen while it crumbles. Shows nothing with effects in depth
    /// switched off, or for an enemy that showed nothing as it died.
    /// </summary>
    /// <param name="enemy">The enemy, still in its room; one that is in none is passed over.</param>
    public static void Begin(Enemy enemy)
    {
        ArgumentNullException.ThrowIfNull(enemy);
        if (enemy.GetParent() is not Room room || !room.Session.Light.Shows(Look.InDepth))
            return;
        room.LoadLook(LookName, (Enemy: enemy, Room: room), static of => new Engine.Looks.SeenEnemy(of.Enemy), static of => Make(of.Enemy, of.Room));
    }

    /// <summary>Whether <paramref name="visual"/>, one of a dying enemy's, crumbles: it shows a picture of two rows or more, <paramref name="size"/> big.</summary>
    /// <param name="visual">The enemy's visual, which must also be in sight to crumble.</param>
    /// <param name="size">How large the picture it shows is, in pixels; nothing where it shows none.</param>
    private static bool Crumbles(ActorVisual visual, out Vector2 size)
    {
        size = visual.ShownPicture is { } picture ? picture.GetSize() : Vector2.Zero;
        return visual.ShownPicture is not null && visual.IsVisibleInTree() && size.Y >= 2;
    }

    /// <summary>
    /// Where the dust of a picture drawn as <paramref name="visual"/> shows it, <paramref name="size"/> big, falls from, about the
    /// picture's own place: the middle of the foot of what is drawn of it.
    /// </summary>
    /// <param name="visual">The visual that shows the picture, whose offset and mirroring are gone by.</param>
    /// <param name="size">How large the picture is, in pixels.</param>
    private static Vector2 DustFrom(ActorVisual visual, Vector2 size)
    {
        float middle = visual.ShownOffset.X + size.X / 2;
        return new Vector2(visual.ShownMirrored ? -middle : middle, visual.ShownOffset.Y + size.Y * 0.8f);
    }

    /// <summary>How far either side of its middle the dust of a picture <paramref name="size"/> big falls from.</summary>
    /// <param name="size">How large the picture is, in pixels.</param>
    private static float DustWide(Vector2 size) => size.X * 0.35f;

    /// <summary>How many of the crumbling's steps it plays on the update of the look clock after <paramref name="update"/>: those of two updates' whole that fall to it.</summary>
    /// <param name="update">The number of the update of the look clock it has crumbled to.</param>
    private static long StepsAfter(long update) => (update + 1) * StepsPerTwoUpdates / 2 - update * StepsPerTwoUpdates / 2;

    /// <summary>
    /// The update of the look clock on which the last row of a picture <paramref name="rows"/> high that begins to crumble on the
    /// update <paramref name="from"/> comes apart, as the game's crumbling steps it (<see cref="Step"/>).
    /// </summary>
    /// <param name="rows">How many rows of pixels the picture has.</param>
    /// <param name="from">The number of the update it begins on.</param>
    internal static long EndOf(int rows, long from)
    {
        var crumble = new RowCrumble(rows);
        long update = from;
        for (; !crumble.IsOver; update++)
        {
            for (long step = 0; step < StepsAfter(update) && !crumble.IsOver; step++)
                crumble.Step(() => { });
        }

        return update;
    }

    /// <summary>The game's own crumbling of <paramref name="enemy"/>, made in <paramref name="room"/> where no look takes its place.</summary>
    /// <param name="enemy">The enemy as it died, whose visuals are copied.</param>
    /// <param name="room">The room it died in.</param>
    private static void Make(Enemy enemy, Room room)
    {
        var crumble = new DustCrumble { Name = "DustCrumble", _room = room, _remains = enemy.LeftRemains, _steppedTo = room.Session.PlayedUpdates };
        foreach (ActorVisual visual in enemy.Visuals)
        {
            if (!Crumbles(visual, out Vector2 size))
                continue;

            // The picture as it was shown, where it was shown, at the depth it was drawn at, in its colours.
            var shown = new ActorVisual
            {
                Position = room.ToLocal(visual.GlobalPosition), Material = visual.Material,
                Modulate = visual.Modulate, ZIndex = visual.ZAsRelative ? enemy.ZIndex + visual.ZIndex : visual.ZIndex, ZAsRelative = false,
            };
            crumble.AddChild(shown);
            shown.Bind(room.Content);
            shown.Show(visual.Picture);
            shown.PictureOffset = visual.ShownOffset;
            shown.Mirror(visual.ShownMirrored);

            // Its dust falls from the foot of what is drawn of it, made through the room's looks.
            var piece = new Piece(shown, new RowCrumble((int)size.Y));
            crumble._pieces.Add(piece);
            room.LoadLook(DustLookName, (Piece: piece, From: DustFrom(visual, size), Wide: DustWide(size), Rows: (int)size.Y, Begins: crumble._steppedTo),
                static of => new SeenCrumbleDust(of.Piece.Shown, of.Piece.Shown.Position.X + of.From.X, of.Piece.Shown.Position.Y + of.From.Y, of.Wide, of.Rows, of.Begins),
                static of => of.Piece.Shown.AddChild(of.Piece.Dust = MakeDust(of.Piece.Shown, of.From, of.Wide)));
        }

        if (crumble._pieces.Count == 0)
        {
            crumble.Free();
            return;
        }

        // The death the cartridge plays is not seen while it crumbles, from the update it died on.
        crumble._remains?.CrumbleHides(crumble.IsShowing);
        room.AddChild(crumble);
    }

    /// <summary>
    /// The game's own dust falling from <paramref name="shown"/>, a picture of the crumbling, where no look takes its place: from
    /// <paramref name="from"/>, the foot of what is drawn of it, and <paramref name="wide"/> either side of that.
    /// </summary>
    /// <param name="shown">The picture, which the dust is drawn just in front of.</param>
    /// <param name="from">Where the dust falls from, about the picture's own place, in pixels.</param>
    /// <param name="wide">How far either side of that it falls from, in pixels.</param>
    /// <returns>The dust, not yet falling.</returns>
    private static CpuParticles2D MakeDust(ActorVisual shown, Vector2 from, float wide) => new()
    {
        Name = "Dust", Emitting = false, OneShot = false, Amount = 24, Lifetime = 0.6, Explosiveness = 0,
        EmissionShape = CpuParticles2D.EmissionShapeEnum.Rectangle, EmissionRectExtents = new Vector2(wide, 1),
        Position = from,
        Direction = new Vector2(0, -1), Spread = 70, Gravity = new Vector2(0, 160), InitialVelocityMin = 8, InitialVelocityMax = 26,
        ScaleAmountMin = 1, ScaleAmountMax = 2, Color = new Color(0.62f, 0.55f, 0.48f),
        ColorRamp = new Gradient { Colors = [new Color(0.75f, 0.68f, 0.6f, 0.9f), new Color(0.45f, 0.4f, 0.36f, 0)] },
        ZIndex = shown.ZIndex + 1, ZAsRelative = false,
    };

    /// <summary>Whether it keeps <paramref name="remains"/> from being seen: the remains of the enemy crumbling.</summary>
    /// <param name="remains">What a death in the room left.</param>
    public bool Hides(Remains remains) => ReferenceEquals(_remains, remains) && IsShowing;

    /// <summary>Whether it shows now: with effects in depth switched on.</summary>
    private bool IsShowing => _room is { } room && IsInstanceValid(room) && room.Session.Light.Shows(Look.InDepth);

    /// <summary>It joins the looks of the room it comes into.</summary>
    public override void _EnterTree() => Room.Of(this)?.JoinLook(this);

    /// <summary>It leaves the room's looks as it goes out of the room.</summary>
    public override void _ExitTree() => _room?.LeaveLook(this);

    /// <inheritdoc/>
    public int Rank => Engine.Looks.ILook.GamesOwn;

    /// <summary>It is driven whatever the display: with effects in depth switched off it goes on crumbling unseen, and the death shows.</summary>
    public bool IsShown => true;

    /// <summary>It gives no function in the place of another's.</summary>
    /// <param name="name">The function's name, as a mod's look would give it.</param>
    public Engine.Looks.LookFunction? Gives(string name) => null;

    /// <summary>An update of the look clock: each piece crumbles by the update's share of the steps.</summary>
    /// <param name="terrain">The room's terrain, not used.</param>
    public void Step(Terrain terrain)
    {
        foreach (Piece piece in _pieces)
        {
            if (piece.Crumble.IsOver)
                continue;
            // The update's share of the steps: those of the two updates' whole that fall to it.
            long steps = StepsAfter(_steppedTo);
            for (int step = 0; step < steps && !piece.Crumble.IsOver; step++)
                piece.Crumble.Step(() => { });
            _crumbled = true;
        }

        _steppedTo++;
    }

    /// <summary>A frame is about to be shown: what it shows is settled after.</summary>
    /// <param name="frame">The frame about to be shown, not used.</param>
    public void DrawLook(in Engine.Looks.LookFrame frame)
    {
    }

    /// <summary>
    /// It shows while effects in depth do, the death it keeps from being seen hidden while it does; what it has crumbled to
    /// is shown where it crumbled since the frame before; and it goes once nothing of it is left.
    /// </summary>
    /// <param name="shown">Whether the looks have it shown, not used: it goes by whether effects in depth are switched on.</param>
    public void SettleLook(bool shown)
    {
        if (_room is not { } room || !IsInstanceValid(room))
            return;
        bool showing = IsShowing;
        if (Visible != showing)
            Visible = showing;

        // The death the cartridge plays is not seen while it crumbles; switched back to the cartridge's look, it is. Whether the
        // remains' pictures show is theirs to write (Remains.CrumbleHides).
        if (_remains is { } remains && IsInstanceValid(remains))
            remains.CrumbleHides(showing);

        if (_crumbled)
        {
            _crumbled = false;
            foreach (Piece piece in _pieces)
            {
                piece.Shown.ShowRows(piece.Crumble.Rows);
                if (piece.Dust is { } dust && dust.Emitting == piece.Crumble.IsOver)
                    dust.Emitting = !piece.Crumble.IsOver;
                if (piece.Crumble.IsOver && piece.Shown.Picture.Length > 0)
                    piece.Shown.Show("");
            }
        }

        // Gone once nothing of it is left, and the death it keeps from being seen is over: shown again, a death that
        // outlasted it would burst late.
        if (_pieces.All(piece => piece.Crumble.IsOver) && (_remains is null || !IsInstanceValid(_remains) || !_remains.IsInsideTree()))
            QueueFree();
    }
}
