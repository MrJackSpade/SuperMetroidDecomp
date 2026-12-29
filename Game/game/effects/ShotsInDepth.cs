using Engine.Content;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Samus's beam shots and her charge drawn in three dimensions (the experiment of #3999). A scene of its own, drawn at
/// the window's size and added onto the room at the depth of what is launched, holds each of her beam shots modelled
/// from its picture (<see cref="ShotModel"/>): smooth forms (spheres, stars of cones, cylinders, tori, bars of energy
/// with a bolt over them, a bullet trailing a jet of flame) as large as the picture's pieces and lying as they lie,
/// coloured from the picture. It stands where the shot's picture stands and turns as the picture is
/// mirrored, and casts the picture's most coloured colour into the room as a light. The blasts her weapons leave (each
/// beam's burst, the missiles' and the bomb's explosions, a shot's spark on what it cannot hurt) are drawn
/// as designed effects of their own (<see cref="BlastInDepth"/>), wherever they burn, each lighting the room as it flares and fades. While she charges, the flare at
/// her cannon is built from its own pictures too (<see cref="FlareInDepth"/>). Her grapple beam is a bundle of thin
/// crackling strands of lightning from her cannon to the line's end, in the line's colour, over everything of the room as the line is drawn, a knot of
/// light at its end and lights along it, and the charge flare's starburst at her cannon in the line's colour, the burst
/// it leaves from; and a space pirate's eye beam is one too, laid across its picture's length in its
/// colour, flickering as its picture goes bright and dim, the flare at the pirate's eye before it a knot of light alone
/// (<see cref="BoltInDepth"/>). What an enemy spits in flight is built in a scene of its own behind all the room's
/// things, so it comes out of its spitter's mouth (<see cref="SpitInDepth"/>: a Fune's or a Namihe's fireball, an eye
/// door's spit), its bursts blasts. The shots', the flare's, the line's, the beams' and the
/// spits' own pictures are made clear, not
/// hidden, so everything of play goes on reading them as before. With effects in depth switched off
/// (<see cref="Look.InDepth"/>) none of it is drawn and every one of those pictures shows as it is, from the next
/// frame. Presentation alone: nothing of play reads it.
/// </summary>
/// <remarks>
/// It is one of the game's own looks (#5311), a part of Samus as a vent's steam is of its vent: made once with her and
/// carried from room to room, it joins the looks of the room she is in as it comes into the room with her, and leaves them
/// as it goes, and is driven by them as a mod's look is, settled once a frame shown, shown as 3D EFFECTS has it. What it
/// draws moves by the look clock, its shaders by <c>game_time</c>, so it holds still while play is held. The particles of
/// its blasts and sparks are Godot's own, as they were, which move by Godot's clock and not the look clock. Each thing it
/// draws anew is made through the room's looks as it first makes it for a thing (<see cref="Room.LoadLook"/>): a mod's look
/// takes its place by <c>load_shot_in_depth</c> (a beam shot, handed the shot), <c>load_blast_in_depth</c>,
/// <c>load_spit_in_depth</c>, <c>load_spark_in_depth</c> (handed what shows it: a shot, an enemy, or where it stands),
/// <c>load_bolt_in_depth</c> (a pirate's eye beam, handed the shot, or her grapple beam's bolt, handed her) and
/// <c>load_flare_in_depth</c> (her charge's flare, or her grapple beam's burst, for each charge or line shot, handed her);
/// the game's own is then not made for that thing, and the thing's own picture shows as with effects in depth switched
/// off. A look that calls <c>draw_base()</c> has the game's own made too.
/// </remarks>
public partial class ShotsInDepth : Node2D, Engine.Looks.IDrawnLook
{
    /// <summary>One shot in the scene: its picture made solid, and its light in the room.</summary>
    private sealed class Solid
    {
        /// <summary>What shows the shot in the scene, in the form of the picture it shows now.</summary>
        public required MeshInstance3D Body { get; init; }

        /// <summary>Its light in the room.</summary>
        public required PointLight2D Light { get; init; }

        /// <summary>Whether its shot was found in the frame being settled: one that was not is freed.</summary>
        public bool Seen { get; set; }

        /// <summary>The rainbow laid over a hyper shot's body, made the first time it is one.</summary>
        public StandardMaterial3D? Rainbow { get; set; }

        /// <summary>A hyper shot's colour as its body and its light show it, steadied with SOFT FLASHES.</summary>
        public Engine.World.SteadyLight Steady { get; } = new();
    }

    /// <summary>How far round the rainbow a hyper shot's colour moves each second, in turns.</summary>
    private const float RainbowTurns = 3f;

    /// <summary>A picture's 3D body, about the shot's place, its own colour for its light (its most coloured pixel's), and how far it reaches from that place.</summary>
    /// <param name="Form">The body's form and the jets it trails.</param>
    /// <param name="Colour">The colour of its light.</param>
    /// <param name="Reach">How far its furthest pixel lies from the shot's place, in pixels.</param>
    private sealed record Made(ShotModel.Form Form, Color Colour, float Reach);

    /// <summary>The kind every beam's hit is of, by which her beam shots are told from her other shots.</summary>
    private static readonly HitKind Beam = new("beam");

    /// <summary>
    /// Each shot picture's body, by the name of the picture drawn (<see cref="ActorVisual.ShownName"/>), one drawing turned to
    /// each way a shot flies being a picture for each, and where that picture lies from the shot's place, one sprite moved
    /// from side to side being the same picture at each: worked out once a session. Kept by the picture's texture, it was
    /// worked out again in every room, the texture let go of with the room before (a missile's first flight in a room
    /// held its frame 15 to 30 ms); a shot's pictures are few.
    /// </summary>
    private static readonly Dictionary<(string Name, Vector2I Offset), Made> Solids = [];

    /// <summary>The Samus whose shots and charge these are.</summary>
    internal Samus? Of { get; set; }

    /// <summary>
    /// A 3D scene of its own covering the display, a unit to a game pixel, drawn at the window's size and added onto the
    /// room at one depth: one for the shots, among what is launched, and one for the blasts, over everything of the room.
    /// </summary>
    private sealed class Layer
    {
        /// <summary>The scene, a world of its own on black, as large in pixels as the display is on the window.</summary>
        public SubViewport Scene { get; } = new()
        {
            Name = "Scene", OwnWorld3D = true, TransparentBg = false, Msaa3D = Viewport.Msaa.Msaa4X, Size = new Vector2I(2, 2),
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
        };

        /// <summary>
        /// What sees the part of the scene on the display, with no perspective, and the light all about it, which lights
        /// nothing, every look of the scene being unshaded: it is the light the flare's solid pieces work out
        /// (<see cref="FlareInDepth"/>).
        /// </summary>
        public Camera3D Camera { get; } = new()
        {
            Name = "Camera", Projection = Camera3D.ProjectionType.Orthogonal, Near = 1, Far = 400,
            Environment = new Godot.Environment
            {
                BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = Colors.Black,
                AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 0.75f,
            },
        };

        /// <summary>The scene as drawn, laid over the display and added onto the room at the layer's depth.</summary>
        public Sprite2D Shown { get; } = new() { Name = "Shown", Centered = false, ZAsRelative = false, ZIndex = RoomDepth.Launched };

        /// <summary>A layer with nothing in its scene but its light, at the depth of what is launched until it is given another.</summary>
        /// <param name="owner">What its scene and its picture are put under.</param>
        /// <param name="name">What its nodes' names begin with.</param>
        public Layer(Node owner, string name)
        {
            (Scene.Name, Shown.Name) = (name + "Scene", name + "Shown");
            Scene.AddChild(Camera);

            // A light from above and to the left, which lights nothing, every look of the scene being unshaded: it is the light
            // the flare's solid pieces work out, so each shows its roundness. It stays, as the scene the shaders are drawn in
            // before play has the same (ShaderSetup): without a directional light the renderer compiles every shader again,
            // unshaded ones too, and play would compile what the setup did not (#5886).
            Scene.AddChild(new DirectionalLight3D { Name = "Key", Rotation = new Vector3(Mathf.DegToRad(-40), Mathf.DegToRad(-35), 0), LightEnergy = 0.6f });
            owner.AddChild(Scene);
            Shown.Texture = Scene.GetTexture();
            Shown.Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add, LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
            owner.AddChild(Shown);
        }

        /// <summary>Covers <paramref name="shown"/>, the display in the room, drawn at the window's size.</summary>
        /// <param name="room">The room it is laid over.</param>
        /// <param name="shown">What the display shows of the room, in the room's pixels.</param>
        /// <param name="window">How large the display is on the window, in the window's pixels.</param>
        /// <param name="withinRoom">Whether it is cut off at the room's edges, past which a display larger than the room shows black, as rock.</param>
        public void Cover(Room room, PixelRect shown, Vector2I window, bool withinRoom = false)
        {
            if (Scene.Size != window)
                Scene.Size = window;
            Shown.Visible = true;
            // What is drawn gives off its own light: the world's dark does not dim it.
            Shown.SelfModulate = room.Session.Light.Shining;
            var scale = new Vector2((float)shown.Width / window.X, (float)shown.Height / window.Y);
            var laid = new Rect2(shown.Left, shown.Top, shown.Width, shown.Height);
            if (withinRoom)
                laid = laid.Intersection(new Rect2(0, 0, room.Terrain.WidthInPixels, room.Terrain.HeightInPixels));
            Shown.RegionEnabled = withinRoom;
            Shown.RegionRect = new Rect2((laid.Position - new Vector2(shown.Left, shown.Top)) / scale, laid.Size / scale);
            Shown.GlobalPosition = room.ToGlobal(laid.Position);
            Shown.Scale = scale;
            // The scene is the room's, a unit to a pixel, its Y turned up; the camera looks at the part on the display, so
            // what is thrown into the scene stays where it is in the room as the display moves (#4509).
            Camera.Size = shown.Height;
            Camera.Position = new Vector3(shown.Left + shown.Width / 2f, -(shown.Top + shown.Height / 2f), 100);
        }
    }

    /// <summary>
    /// How far from the display, in pixels, a spark is built (<see cref="SparkInDepth"/>): the furthest anything of it
    /// reaches, its light (128 pixels across its picture's middle, at 0.55) and the sparks it throws (falling 260 pixels a
    /// second each second for their 0.75 seconds, 73 pixels), five tiles.
    /// </summary>
    private const int SparkReach = 80;

    /// <summary>The scene of her shots, the pirates' eye beams and the flare at her cannon, at the depth of what is launched.</summary>
    private readonly Layer _shotsLayer;

    /// <summary>The scene of the blasts and of her grapple beam, over every tile of the room.</summary>
    private readonly Layer _blastsLayer;

    /// <summary>The scene of what enemies spit in flight, behind all the room's things.</summary>
    private readonly Layer _spitsLayer;

    /// <summary>
    /// For each depth an enemy or a pickup drawn in the scene stands at, a scene drawn at that depth, made the first
    /// time one stands there: a rinka in front of the room's tiles, as its picture is, over the pipe it comes out of.
    /// </summary>
    private readonly Dictionary<int, Layer> _standingLayers = [];

    /// <summary>Her beam shots in the scene, each by Godot's number of its shot.</summary>
    private readonly Dictionary<ulong, Solid> _shots = [];

    /// <summary>A blast burning in the scene, and its light in the room.</summary>
    private sealed class Burning
    {
        /// <summary>What burns in the scene, in place of the picture the room would show.</summary>
        public required BlastInDepth Blast { get; init; }

        /// <summary>Its light in the room.</summary>
        public required PointLight2D Light { get; init; }

        /// <summary>Whether what shows it was found in the frame being settled: one whose was not is freed.</summary>
        public bool Seen { get; set; }
    }

    /// <summary>The blasts burning, each by Godot's number of what shows it: an effect, a shot or an enemy's remains.</summary>
    private readonly Dictionary<ulong, Burning> _blasts = [];

    /// <summary>A space pirate's eye beam in the scene, and its light in the room.</summary>
    private sealed class Zapping
    {
        /// <summary>The beam's bolt, or the knot of its flare before it.</summary>
        public required BoltInDepth Bolt { get; init; }

        /// <summary>Its light in the room.</summary>
        public required PointLight2D Light { get; init; }

        /// <summary>Whether its shot was found in the frame being settled: one whose was not is freed.</summary>
        public bool Seen { get; set; }
    }

    /// <summary>The pirates' eye beams in the scene, each by Godot's number of its shot.</summary>
    private readonly Dictionary<ulong, Zapping> _beams = [];

    /// <summary>What an enemy spits, in the scene (<see cref="SpitInDepth"/>), and where in the room it stood last.</summary>
    private sealed class Spitting
    {
        /// <summary>What is spat, as it is built in the scene.</summary>
        public required SpitInDepth Spit { get; init; }

        /// <summary>Whether what shows it was found in the frame being settled: one whose was not is freed.</summary>
        public bool Seen { get; set; }

        /// <summary>Where its middle was as it was last shown, in the room's pixels; null before it first was.</summary>
        public Vector2? Last { get; set; }
    }

    /// <summary>What enemies have spat, enemies that look so and energy to be picked up, each by Godot's number of what shows it.</summary>
    private readonly Dictionary<ulong, Spitting> _spits = [];

    /// <summary>A Wrecked Ship spark, in the scene (<see cref="SparkInDepth"/>).</summary>
    private sealed class Sparking
    {
        /// <summary>The spark, as it is built in the scene.</summary>
        public required SparkInDepth Spark { get; init; }

        /// <summary>Whether what shows it was found near the display in the frame being settled: one whose was not is freed.</summary>
        public bool Seen { get; set; }
    }

    /// <summary>The sparks near the display, each by Godot's number of what shows it: an enemy, a shot or an effect.</summary>
    private readonly Dictionary<ulong, Sparking> _sparks = [];

    /// <summary>For each picture, how far across its drawn pixels reach from its middle, worked out once.</summary>
    private static readonly PerPicture<float> HalfWidths = new();

    /// <summary>Her grapple beam's bolt, the burst at her cannon it leaves from, and its lights, made the first time it is shown.</summary>
    private BoltInDepth? _grappleBolt;

    /// <summary>The burst at her cannon her grapple beam leaves from; null until it is first shown.</summary>
    private FlareInDepth? _grappleBurst;

    /// <summary>The lights along her grapple beam, three of them once it has been shown.</summary>
    private readonly List<PointLight2D> _grappleLights = [];

    /// <summary>The most coloured colour of each picture asked about so far.</summary>
    private static readonly PerPicture<Color> Coloured = new();

    /// <summary>The flare at her cannon while she charges; null until it is first shown.</summary>
    private FlareInDepth? _flare;

    /// <summary>The shots, with their three scenes made and nothing in them.</summary>
    public ShotsInDepth()
    {
        _shotsLayer = new Layer(this, "Shots");
        // A blast is drawn over every tile of the room, the tiles drawn in front of what stands in it as well (a door's
        // shell, the near side of a pipe): it bursts where the shot meets them. What lies in front of the room lies in
        // front of it, as the cartridge draws such things over its bursts.
        _blastsLayer = new Layer(this, "Blasts");
        _blastsLayer.Shown.ZIndex = RoomDepth.Blasts;
        // What an enemy spits lies behind all the room's things, as launched things that they are drawn over: a
        // fireball comes out of its spitter's mouth, not over its face.
        _spitsLayer = new Layer(this, "Spits");
        _spitsLayer.Shown.ZIndex = RoomDepth.BehindAllThings;
    }

    /// <summary>A blast of every kind, made as the scene of blasts is and freed once drawn (<see cref="BlastInDepth.WarmUp"/>).</summary>
    private List<BlastInDepth>? _warming;

    /// <summary>How many frames the blasts made ready have been drawn.</summary>
    private int _warmed;

    /// <summary>The names a look takes the place of each thing it draws anew by, after <c>load_</c>.</summary>
    public const string ShotLookName = "shot_in_depth", BlastLookName = "blast_in_depth", FlareLookName = "flare_in_depth",
        SpitLookName = "spit_in_depth", BoltLookName = "bolt_in_depth", SparkLookName = "spark_in_depth";

    /// <summary>A thing whose look in depth a look took the place of, by its function and the thing: its own picture shows.</summary>
    private sealed class Taken
    {
        /// <summary>Whether the thing was found in the frame being settled: one that was not is forgotten.</summary>
        public bool Seen { get; set; }
    }

    /// <summary>The things a look took the place for, each by the name the look took it by and Godot's number of the thing.</summary>
    private readonly Dictionary<(string Function, ulong Thing), Taken> _taken = [];

    /// <summary>
    /// Whether the game's own is made for her charge's flare, for her grapple beam's bolt and for its burst, as each first
    /// showed this time: true where it is, false where a look took its place, none while it is not shown.
    /// </summary>
    private bool? _flareIsGames, _grappleBoltIsGames, _grappleBurstIsGames;

    /// <summary>Whether a look took the place of the game's own <paramref name="function"/> for the thing <paramref name="id"/>; it is seen this frame.</summary>
    /// <param name="function">The name a look takes the place by, one of the names above.</param>
    /// <param name="id">Godot's number of the thing.</param>
    private bool IsTaken(string function, ulong id)
    {
        if (!_taken.TryGetValue((function, id), out Taken? taken))
            return false;
        taken.Seen = true;
        return true;
    }

    /// <summary>A look took the place of the game's own <paramref name="function"/> for the thing <paramref name="id"/>: its own picture, <paramref name="visual"/>, shows.</summary>
    /// <param name="function">The name the look took the place by.</param>
    /// <param name="id">Godot's number of the thing.</param>
    /// <param name="visual">The visual that shows the thing's own picture.</param>
    private void Take(string function, ulong id, ActorVisual visual)
    {
        _taken[(function, id)] = new Taken { Seen = true };
        ShowOwn(visual);
    }

    /// <summary>Shows <paramref name="visual"/> as it is, giving off light as its effect in depth would, as with effects in depth switched off.</summary>
    /// <param name="visual">The visual, which may have been made clear before.</param>
    private static void ShowOwn(ActorVisual visual)
    {
        visual.Modulate = Colors.White;
        InPlaceGlow.Give(visual);
    }

    /// <summary>How strongly the light of the flare's own picture falls about it, about as the flare in depth's does as it swells.</summary>
    private const float FlareStrength = 1.4f;

    /// <summary>
    /// Shows every picture of <paramref name="flare"/> as it is. It lights the room once, from the ball at its middle, as the
    /// flare in depth does: its rings of sparks shine and light nothing. A light is as strong however small its picture, so
    /// each ring lit the room as a whole shot does, and the three lights together turned the air about her white. The glow her
    /// grapple beam leaves from is the same ball, and as strong.
    /// </summary>
    /// <param name="flare">The flare at Samus's cannon, whose pictures may have been made clear before.</param>
    private static void ShowOwnFlare(SamusFlare flare)
    {
        foreach (ActorVisual part in ChildrenOf<ActorVisual>(flare))
        {
            part.Modulate = Colors.White;
            InPlaceGlow.Give(part, flare.IsSparks(part) ? 0 : FlareStrength);
        }
    }

    /// <summary>
    /// <paramref name="thing"/> as a look sees it, which a look that takes the place of its look in depth is handed: a shot,
    /// an enemy, or, for what no other view is of (an effect, an enemy's remains, a pickup), where it stands.
    /// </summary>
    /// <param name="thing">A shot, an enemy, an effect, an enemy's remains or a pickup; anything else throws.</param>
    private static object SeenOf(Node2D thing) => thing switch
    {
        Projectile shot => new Engine.Looks.SeenShot(shot),
        Enemy enemy => new Engine.Looks.SeenEnemy(enemy),
        Effect effect => new Engine.Looks.SeenPosition(effect, effect.Position),
        Remains remains => new Engine.Looks.SeenPosition(remains, remains.Position),
        Pickup pickup => new Engine.Looks.SeenPosition(pickup, pickup.Position),
        _ => throw new InvalidOperationException($"\"{thing.Name}\", a {thing.GetType().Name}, is nothing a look of the effects in depth is of."),
    };

    /// <summary>The room whose looks it has joined, as it came into it with her; none while it is in none.</summary>
    private Room? _room;

    /// <summary>The look clock's update as it was last settled (<see cref="GameSession.PlayedUpdates"/>); none before it first was.</summary>
    private long? _settledAt;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _shotsLayer.Camera.Current = true;
        _blastsLayer.Camera.Current = true;
        _warming = BlastInDepth.WarmUp(_blastsLayer.Scene);
    }

    /// <summary>It joins the looks of the room it comes into with her, once.</summary>
    public override void _EnterTree()
    {
        _room = Room.Of(this);
        _room?.JoinLook(this);
    }

    /// <summary>It leaves the room's looks as it goes out of the room with her.</summary>
    public override void _ExitTree()
    {
        _room?.LeaveLook(this);
        _room = null;
    }

    /// <inheritdoc/>
    public int Rank => Engine.Looks.ILook.GamesOwn;

    /// <summary>It is shown while effects in depth are (<see cref="Look.InDepth"/>); while they are not, the pictures it draws in place of show as they are.</summary>
    public bool IsShown => _room is { } room && room.Session.Light.Shows(Look.InDepth);

    /// <summary>It gives no function in the place of another's.</summary>
    /// <param name="name">The function's name, as a mod's look would give it.</param>
    public Engine.Looks.LookFunction? Gives(string name) => null;

    /// <summary>A frame is about to be shown: what it shows is settled after.</summary>
    /// <param name="frame">The frame about to be shown, not used.</param>
    public void DrawLook(in Engine.Looks.LookFrame frame)
    {
    }

    /// <summary>
    /// The frame is settled: shown, each thing it draws anew is drawn in its scenes, moved on by the look clock's seconds since
    /// the frame before; not shown, every picture it would draw in place of shows as it is.
    /// </summary>
    /// <param name="shown">Whether it is shown: whether effects in depth are switched on.</param>
    public void SettleLook(bool shown)
    {
        Samus samus = Of ?? throw new InvalidOperationException($"\"{Name}\" is no one's shots.");
        Room room = _room ?? throw new InvalidOperationException($"\"{Name}\" was settled in no room.");
        long played = room.Session.PlayedUpdates;
        float delta = _settledAt is { } before ? (played - before) * GameSession.LookClockStep : 0;
        _settledAt = played;

        // The blasts made ready are drawn in the middle of the scene of blasts, which shows nothing of them, and freed
        // once they have been drawn twice.
        if (_warming is { } warming)
        {
            if (++_warmed > 2)
            {
                foreach (BlastInDepth blast in warming)
                    blast.Free();
                _warming = null;
                _blastsLayer.Shown.Modulate = Colors.White;
            }
            else
            {
                Vector3 middle = _blastsLayer.Camera.Position with { Z = 0 };
                foreach (BlastInDepth blast in warming)
                    blast.Show(middle, delta);
                _blastsLayer.Shown.Modulate = new Color(1, 1, 1, 0);
            }
        }

        if (!shown)
        {
            ShowPictures(samus, room);
            DrawOnlyWhatHolds();
            return;
        }

        // Each scene covers the display, a unit to a pixel of the game, drawn at the window's size.
        PixelRect view = room.Session.Shown.RectOf(room.Session.Camera);
        // Every light the effects throw is given at the share every light is (#4673); what is drawn of them stands in
        // for the cartridge's pictures, and shows whatever it.
        float given = room.Session.Light.Given;
        Vector2I window = GamePicture.PixelsAround(this);
        // A shot no wall stops flies on past the room's edges, and is not seen there. A blast may be seen past them.
        _shotsLayer.Cover(room, view, window, withinRoom: true);
        _blastsLayer.Cover(room, view, window);
        _spitsLayer.Cover(room, view, window, withinRoom: true);
        foreach (Layer standing in _standingLayers.Values)
            standing.Cover(room, view, window);

        // The scene drawn at the depth a thing stands at, made and laid over the display the first time.
        Layer StandingAt(int depth)
        {
            if (!_standingLayers.TryGetValue(depth, out Layer? layer))
            {
                _standingLayers[depth] = layer = new Layer(this, $"Standing{depth}");
                layer.Shown.ZIndex = depth;
                layer.Cover(room, view, window);
            }

            return layer;
        }

        Vector3 InScene(Vector2 global)
        {
            Vector2 inRoom = room.ToLocal(global);
            return new Vector3(inRoom.X, -inRoom.Y, 0);
        }

        foreach (Taken taken in _taken.Values)
            taken.Seen = false;
        foreach (Solid solid in _shots.Values)
            solid.Seen = false;
        foreach (Zapping zapping in _beams.Values)
            zapping.Seen = false;
        foreach (Spitting spitting in _spits.Values)
            spitting.Seen = false;
        foreach (Projectile shot in ChildrenOf<Projectile>(room))
        {
            if (Showing(shot) is not { } visual)
                continue;
            if (IsBeamShotInDepth(shot, visual, samus))
                Show(shot, visual);
            else if (IsPirateBeam(visual.Picture))
                Zap(shot, visual);
            else if (shot is Enemies.DraygonCannonShot { IsLetLoose: false })
                // A wall cannon's shot gathering in its cannon shows nothing: no electricity shows on a turret until it
                // is broken (#4275).
                visual.Modulate = new Color(1, 1, 1, 0);
            else if (!BlastInDepth.IsBlast(visual.Picture, room.Content) && SpitInDepth.Of(visual.Picture) is { } spat)
                Spit(shot, visual, spat, _spitsLayer);
        }

        // An enemy that is itself something spat in flight, as a rinka is, and the energy enemies leave to be picked up:
        // built as what they show.
        foreach (Node2D thing in ChildrenOf<Node2D>(room).Where(thing => thing is Enemy or Pickup))
        {
            if (Showing(thing) is { } visual && SpitInDepth.Of(visual.Picture) is { } spat)
                Spit(thing, visual, spat, StandingAt(visual.ZAsRelative ? thing.ZIndex + visual.ZIndex : visual.ZIndex));
        }

        foreach ((ulong gone, Spitting kept) in _spits)
        {
            if (kept.Seen)
                continue;
            kept.Spit.Free();
            _spits.Remove(gone);
        }

        // The Wrecked Ship's sparks, the ones they drip and the trails those leave: built as what they show, at the depth
        // each stands at. Only those near enough to the display for anything of them to reach into it are: one further
        // off is let go, as one gone is, and built again as it comes near. The awakened Wrecked Ship's main shaft built
        // every spark on its walls and every spark they dripped, the whole shaft over, each frame (#4590).
        foreach (Sparking sparking in _sparks.Values)
            sparking.Seen = false;
        Rect2 near = new Rect2(view.Left, view.Top, view.Width, view.Height).Grow(SparkReach);
        foreach (Node2D thing in ChildrenOf<Node2D>(room).Where(thing => thing is Enemy or Projectile or Effect))
        {
            if (!near.HasPoint(room.ToLocal(thing.GlobalPosition)))
                continue;
            if (ChildrenOf<ActorVisual>(thing).FirstOrDefault() is { } visual && SparkInDepth.Of(visual.Picture) is { } sparked)
                Spark(thing, visual, sparked, StandingAt(visual.ZAsRelative ? thing.ZIndex + visual.ZIndex : visual.ZIndex));
        }

        foreach ((ulong gone, Sparking kept) in _sparks)
        {
            if (kept.Seen)
                continue;
            kept.Spark.Free();
            _sparks.Remove(gone);
        }

        foreach ((ulong gone, Zapping kept) in _beams)
        {
            if (kept.Seen)
                continue;
            kept.Bolt.Free();
            kept.Light.QueueFree();
            _beams.Remove(gone);
        }

        ShowGrapple();

        // The blasts her weapons leave (each beam's burst, the missiles', the bomb's, a shot's on what it cannot hurt) are
        // each a designed effect of their own, lighting the room as they burn.
        foreach (Burning burning in _blasts.Values)
            burning.Seen = false;
        foreach (Node2D thing in ChildrenOf<Node2D>(room))
        {
            // An enemy's death plays on its remains, which then leave its drop; an effect, a shot's burst, plays on its own.
            if (thing is not (Effect or Projectile or Remains) || Showing(thing) is not { ShownPicture: { } picture } visual
                || !ShowsBlast(thing, visual, room)
                || (thing is Remains remains && Crumbling(room, remains)))
                continue;
            ulong id = thing.GetInstanceId();
            if (!_blasts.TryGetValue(id, out Burning? burning))
            {
                if (IsTaken(BlastLookName, id))
                    continue;
                _blastIsGames = false;
                room.LoadLook(BlastLookName, (Shots: this, Id: id, Thing: thing, Visual: visual, Picture: picture, Room: room),
                    static of => SeenOf(of.Thing), static of => of.Shots.BeginBlast(of.Id, of.Thing, of.Visual, of.Picture, of.Room));
                if (!_blastIsGames)
                {
                    Take(BlastLookName, id, visual);
                    continue;
                }

                visual.Modulate = new Color(1, 1, 1, 0);
                if (!_blasts.TryGetValue(id, out burning))
                    continue;
            }

            visual.Modulate = new Color(1, 1, 1, 0);
            burning.Seen = true;
            // An enemy's death burns where its remains lie, whatever they show: the middle of sprites flying apart (#5532) moves.
            Vector2 middle = visual.ToGlobal(thing is Remains ? Vector2.Zero : visual.ShownMiddle);
            burning.Blast.Show(InScene(middle), delta);
            burning.Light.Enabled = burning.Blast.Brightness > 0.02f;
            burning.Light.GlobalPosition = middle;
            burning.Light.Color = burning.Blast.Colour;
            burning.Light.Energy = 3.6f * burning.Blast.Brightness * given;
            burning.Light.TextureScale = 0.35f + burning.Blast.Reach / 28f;
        }

        foreach ((ulong gone, Burning kept) in _blasts)
        {
            if (kept.Seen)
                continue;
            kept.Blast.Free();
            kept.Light.QueueFree();
            _blasts.Remove(gone);
        }

        foreach ((ulong gone, Solid kept) in _shots)
        {
            if (kept.Seen)
                continue;
            kept.Body.QueueFree();
            kept.Light.QueueFree();
            _shots.Remove(gone);
        }

        ShowFlare();
        foreach (((string, ulong) gone, Taken kept) in _taken)
        {
            if (!kept.Seen)
                _taken.Remove(gone);
        }

        DrawOnlyWhatHolds();

        // The flare at her cannon while she charges: for each charge, as its glow first shows, the game's own is made
        // through the room's looks, or a look takes its place and the flare's own pictures show.
        void ShowFlare()
        {
            if (samus.Flare is not { GlowShown: true } flare)
                _flareIsGames = null;
            else if (_flareIsGames is null)
            {
                _flareIsGames = false;
                room.LoadLook(FlareLookName, (Shots: this, Room: room), static of => new Engine.Looks.SeenPlayer(of.Room),
                    static of => (of.Shots._flareIsGames, of.Shots._flare) = (true, of.Shots._flare ?? new FlareInDepth(of.Shots._shotsLayer.Scene, of.Shots)));
                if (_flareIsGames is false)
                {
                    _flare?.Hide();
                    ShowOwnFlare(flare);
                }
            }

            if (_flareIsGames is not false)
                _flare?.Show(samus, InScene, given);
        }

        // A pirate's eye beam: a bolt across its picture's length, or the knot of its flare alone, and its light.
        void Zap(Node2D thing, ActorVisual visual)
        {
            ulong id = thing.GetInstanceId();
            if (!_beams.TryGetValue(id, out Zapping? zapping))
            {
                if (IsTaken(BoltLookName, id))
                    return;
                room.LoadLook(BoltLookName, (Shots: this, Id: id, Thing: thing), static of => SeenOf(of.Thing),
                    static of => of.Shots._beams[of.Id] = new Zapping { Bolt = new BoltInDepth(of.Shots._shotsLayer.Scene, BoltInDepth.Zigzag), Light = of.Shots.MakeLight() });
                if (!_beams.TryGetValue(id, out zapping))
                {
                    Take(BoltLookName, id, visual);
                    return;
                }
            }

            visual.Modulate = new Color(1, 1, 1, 0);
            zapping.Seen = true;
            if (visual.ShownPicture is not { } picture)
            {
                zapping.Bolt.Hide();
                zapping.Light.Enabled = false;
                return;
            }

            string name = System.IO.Path.GetFileNameWithoutExtension(visual.Picture);
            float half = HalfWidthOf(picture);
            Color colour = MostColoured(picture);
            float strength = name.EndsWith("_dim", StringComparison.Ordinal) ? 0.55f : 1f;
            Vector2 middle = visual.ToGlobal(visual.ShownMiddle);
            Vector3 at = InScene(middle);
            if (name.Contains("_flare_", StringComparison.Ordinal))
                zapping.Bolt.Show(at, at, 0, colour, strength, half * 2.6f, delta);
            else
            {
                // Along its picture as that is turned: the scene's heights go up, where the display's go down.
                (float sine, float cosine) = MathF.SinCos(visual.ShownAngle);
                Vector3 along = new Vector3(cosine, -sine, 0) * half;
                zapping.Bolt.Show(at - along, at + along, 5, colour, strength, 0, delta);
            }
            zapping.Light.Enabled = true;
            zapping.Light.GlobalPosition = middle;
            zapping.Light.Color = colour;
            zapping.Light.Energy = 2.2f * strength * given;
            zapping.Light.TextureScale = 0.3f + half / 40f;
        }

        // What an enemy spits, its picture made clear, built in the scene in flight.
        void Spit(Node2D thing, ActorVisual visual, SpitInDepth.Kind kind, Layer layer)
        {
            ulong id = thing.GetInstanceId();
            if (!_spits.TryGetValue(id, out Spitting? spitting))
            {
                if (IsTaken(SpitLookName, id))
                    return;
                room.LoadLook(SpitLookName, (Shots: this, Id: id, Thing: thing, Layer: layer, Kind: kind), static of => SeenOf(of.Thing),
                    static of => of.Shots._spits[of.Id] = new Spitting { Spit = new SpitInDepth(of.Layer.Scene, of.Shots, of.Kind) });
                if (!_spits.TryGetValue(id, out spitting))
                {
                    Take(SpitLookName, id, visual);
                    return;
                }
            }

            visual.Modulate = new Color(1, 1, 1, 0);
            spitting.Seen = true;
            // Hidden, as a killed rinka waiting to form again is (#4705), it shows nothing.
            if (visual.ShownPicture is not { } picture || !visual.IsVisibleInTree())
            {
                spitting.Spit.Hide();
                return;
            }

            Vector2 middle = visual.ToGlobal(visual.ShownMiddle);
            // The way it flies, in the room, from where it stood last: none while it stands.
            Vector2 inRoom = room.ToLocal(middle);
            Vector2 going = spitting.Last is { } last ? inRoom - last : Vector2.Zero;
            spitting.Last = inRoom;
            // Its colours as they are shown now, frozen or flashing from a hit (#4710); a spit's pictures are of one region.
            spitting.Spit.Show(middle, InScene(middle), visual.Picture, picture, colour => visual.ShownAs(colour, 0), delta, going, given);
        }

        // A Wrecked Ship spark, its picture made clear, built in the scene: its knot, arcs and sparks while its picture
        // shows, its sparks burning out between.
        void Spark(Node2D thing, ActorVisual visual, SparkInDepth.Kind kind, Layer layer)
        {
            ulong id = thing.GetInstanceId();
            if (!_sparks.TryGetValue(id, out Sparking? sparking))
            {
                if (IsTaken(SparkLookName, id))
                    return;
                room.LoadLook(SparkLookName, (Shots: this, Id: id, Thing: thing, Layer: layer, Kind: kind), static of => SeenOf(of.Thing),
                    static of => of.Shots._sparks[of.Id] = new Sparking { Spark = new SparkInDepth(of.Layer.Scene, of.Shots, of.Kind) });
                if (!_sparks.TryGetValue(id, out sparking))
                {
                    Take(SparkLookName, id, visual);
                    return;
                }
            }

            visual.Modulate = new Color(1, 1, 1, 0);
            sparking.Seen = true;
            if (visual.ShownPicture is not { } picture || !visual.IsVisibleInTree())
            {
                sparking.Spark.Hide(room.Session.Light, played);
                return;
            }

            Vector2 middle = visual.ToGlobal(visual.ShownMiddle);
            sparking.Spark.Show(middle, InScene(middle), visual.Picture, MostColoured(picture), delta, room.Session.Light, played);
        }

        // Her grapple beam: a bolt from her cannon to the line's end, its pictures made clear, and lights along it.
        void ShowGrapple()
        {
            if (samus.Grapple is not { } grapple)
                return;
            Texture2D? linkPicture = null;
            foreach (ActorVisual part in ChildrenOf<ActorVisual>(grapple))
                linkPicture ??= part.Visible ? part.ShownPicture : null;

            // For each line shot, as it first shows, the game's own bolt and burst are made through the room's looks, or a
            // look takes the place of either; where one takes the bolt's, the line's own pictures show.
            if (grapple.ShownLine is null || linkPicture is null)
                (_grappleBoltIsGames, _grappleBurstIsGames) = (null, null);
            else if (_grappleBoltIsGames is null)
            {
                (_grappleBoltIsGames, _grappleBurstIsGames) = (false, false);
                room.LoadLook(BoltLookName, (Shots: this, Room: room), static of => new Engine.Looks.SeenPlayer(of.Room),
                    static of => (of.Shots._grappleBoltIsGames, of.Shots._grappleBolt) = (true, of.Shots._grappleBolt ?? new BoltInDepth(of.Shots._blastsLayer.Scene, BoltInDepth.Crackling)));
                room.LoadLook(FlareLookName, (Shots: this, Room: room), static of => new Engine.Looks.SeenPlayer(of.Room),
                    static of => (of.Shots._grappleBurstIsGames, of.Shots._grappleBurst) = (true, of.Shots._grappleBurst ?? new FlareInDepth(of.Shots._blastsLayer.Scene, of.Shots)));
                if (_grappleBoltIsGames is false)
                {
                    _grappleBolt?.Hide();
                    foreach (PointLight2D light in _grappleLights)
                        light.Enabled = false;
                    foreach (ActorVisual part in ChildrenOf<ActorVisual>(grapple))
                        ShowOwn(part);
                }

                if (_grappleBurstIsGames is false)
                    _grappleBurst?.Hide();
            }

            if (_grappleBoltIsGames is not false)
            {
                foreach (ActorVisual part in ChildrenOf<ActorVisual>(grapple))
                    part.Modulate = new Color(1, 1, 1, 0);
            }

            if (grapple.ShownLine is not { } line || linkPicture is null)
            {
                _grappleBolt?.Hide();
                _grappleBurst?.Hide();
                foreach (PointLight2D light in _grappleLights)
                    light.Enabled = false;
                return;
            }

            Vector2 from = room.ToGlobal(new Vector2(line.From.X.Whole, line.From.Y.Whole));
            Vector2 to = room.ToGlobal(new Vector2(line.To.X.Whole, line.To.Y.Whole));
            Color colour = MostColoured(linkPicture);
            // The burst at her cannon it leaves from: the charge flare's starburst, in the beam's colour.
            if (_grappleBurstIsGames is true)
                _grappleBurst!.ShowBurst(from, InScene(from), colour, given);
            if (_grappleBoltIsGames is not true)
                return;
            _grappleBolt!.Show(InScene(from), InScene(to), 1.3f, colour, 1f, 8, delta);
            while (_grappleLights.Count < 3)
                _grappleLights.Add(MakeLight());
            for (int i = 0; i < _grappleLights.Count; i++)
            {
                PointLight2D light = _grappleLights[i];
                light.Enabled = true;
                light.GlobalPosition = from.Lerp(to, (i + 1) / 3f);
                light.Color = colour;
                light.Energy = 1.6f * given;
                light.TextureScale = 0.45f;
            }
        }

        // A shot's or a blast's picture made clear, and its 3D body and its light in its place.
        void Show(Projectile shot, ActorVisual visual)
        {
            ulong id = shot.GetInstanceId();
            if (!_shots.TryGetValue(id, out Solid? solid))
            {
                if (IsTaken(ShotLookName, id))
                    return;
                room.LoadLook(ShotLookName, (Shots: this, Id: id, Shot: shot), static of => new Engine.Looks.SeenShot(of.Shot), static of => of.Shots._shots[of.Id] = of.Shots.MakeSolid());
                if (!_shots.TryGetValue(id, out solid))
                {
                    Take(ShotLookName, id, visual);
                    return;
                }
            }

            visual.Modulate = new Color(1, 1, 1, 0);
            solid.Seen = true;
            if (visual.ShownPicture is not { } picture)
            {
                solid.Body.Visible = false;
                solid.Light.Enabled = false;
                return;
            }

            Made made = SolidOf(room.Content.Named(visual.ShownName), visual.ShownOffset, picture);
            // Its light stands at the shot's own place, about which its body is built, wherever its sprites lie: the Wave
            // Beam's orb swings from side to side of a light that flies straight.
            Vector2 place = visual.GlobalPosition;
            solid.Body.Visible = true;
            ShotModel.Dress(solid.Body, made.Form);
            solid.Body.Position = InScene(place);
            solid.Body.Scale = new Vector3(visual.ShownMirrored ? -1 : 1, 1, 1);
            solid.Light.Enabled = true;
            solid.Light.Energy = ShotStrength * given;
            solid.Light.GlobalPosition = place;
            solid.Light.Color = made.Colour;
            // A hyper shot cycles through the rainbow, as the cartridge's does: its body washed in the colour and its
            // light that colour (the owner's, 2026-12-01); with SOFT FLASHES each channel of it moves a fifth an update at most.
            if (shot.Settings.Timeline is { } timeline && timeline.Contains("/hyper_", StringComparison.Ordinal))
            {
                Color hue = solid.Steady.Colour(room.Session.Light, played, Color.FromHsv(room.Session.PlaySeconds * RainbowTurns % 1f, 0.85f, 1f));
                solid.Rainbow ??= new StandardMaterial3D
                {
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, BlendMode = BaseMaterial3D.BlendModeEnum.Mul,
                };
                solid.Rainbow.AlbedoColor = hue;
                solid.Body.MaterialOverlay = solid.Rainbow;
                solid.Light.Color = hue;
            }
            else
            {
                solid.Body.MaterialOverlay = null;
            }

            // A ball of energy lights the room about it, as far again as it is large and more, and shows in the air.
            solid.Light.TextureScale = 0.45f + made.Reach / 50f;
        }
    }

    /// <summary>Whether the game's own is made for the blast now beginning: false where a look took its place.</summary>
    private bool _blastIsGames;

    /// <summary>The game's own blast is made for the thing <paramref name="id"/>, shown by <paramref name="visual"/> in <paramref name="picture"/>: burning in the scene, where its picture is of a blast that has begun.</summary>
    /// <param name="id">Godot's number of the thing.</param>
    /// <param name="thing">The thing, whose timeline tells blasts drawn alike apart.</param>
    /// <param name="visual">The visual that shows it, whose picture's name says which blast it is.</param>
    /// <param name="picture">The picture shown, whose most coloured colour the blast takes.</param>
    /// <param name="room">The room it burns in.</param>
    private void BeginBlast(ulong id, Node2D thing, ActorVisual visual, Texture2D picture, Room room)
    {
        _blastIsGames = true;
        // A shot may show a blast as it flies, as a bomb's burst a Reflec sent down shows a missile's.
        string timeline = thing is Projectile shot ? System.IO.Path.GetFileNameWithoutExtension(shot.ShownTimeline) : TimelineOf(thing);
        if (BlastInDepth.Begin(_blastsLayer.Scene, visual.Picture, timeline, MostColoured(picture), room.Content) is { } begun)
            _blasts[id] = new Burning { Blast = begun, Light = MakeLight() };
    }

    /// <summary>The name of the timeline an effect or an enemy's remains play, by which blasts of the same pictures are told apart (<see cref="BlastInDepth.Begin(Node, string, string, Color, ContentLibrary)"/>); empty for any other thing.</summary>
    /// <param name="thing">A thing of the room.</param>
    private static string TimelineOf(Node2D thing) => thing switch
    {
        Effect effect => effect.LookName,
        Remains remains => remains.LookName,
        _ => "",
    };

    /// <summary>Whether <paramref name="thing"/> shows a blast now, by its picture and, for an effect or an enemy's remains, by its timeline.</summary>
    /// <param name="thing">A thing of the room that is no enemy and no pickup.</param>
    /// <param name="visual">The visual that shows it.</param>
    /// <param name="room">The room it is in.</param>
    private static bool ShowsBlast(Node2D thing, ActorVisual visual, Room room) =>
        BlastInDepth.IsShownBy(visual.Picture, TimelineOf(thing), room.Content);

    /// <summary>
    /// Draws each layer's scene only while it is shown and holds something seen. An empty scene is black and adds nothing
    /// onto the room, yet each is drawn at the window's size, so drawing the empty ones every frame was all waste.
    /// </summary>
    private void DrawOnlyWhatHolds()
    {
        DrawOnlyWhatHolds(_shotsLayer, warming: false);
        // The blasts made ready are drawn while they warm, shown or not (_Ready).
        DrawOnlyWhatHolds(_blastsLayer, warming: _warming is not null);
        DrawOnlyWhatHolds(_spitsLayer, warming: false);
        foreach (Layer standing in _standingLayers.Values)
            DrawOnlyWhatHolds(standing, warming: false);
    }

    /// <summary>
    /// Hides <paramref name="layer"/> while its scene holds nothing seen, and draws the scene only while it is shown or,
    /// <paramref name="warming"/>, drawn for what is made ready in it.
    /// </summary>
    /// <param name="layer">The scene, and what shows it over the room. One already hidden stays so.</param>
    /// <param name="warming">Whether what is in it is being made ready, and so must be drawn though it is not shown.</param>
    private static void DrawOnlyWhatHolds(Layer layer, bool warming)
    {
        bool holds = HoldsSomethingSeen(layer.Scene);
        layer.Shown.Visible &= holds;
        SubViewport.UpdateMode mode = (layer.Shown.Visible || warming) && holds ? SubViewport.UpdateMode.Always : SubViewport.UpdateMode.Disabled;
        if (layer.Scene.RenderTargetUpdateMode != mode)
            layer.Scene.RenderTargetUpdateMode = mode;
    }

    /// <summary>Whether anything under <paramref name="node"/> is drawn: a visible 3D form not being freed, under nothing hidden.</summary>
    /// <param name="node">The scene, or a node of it.</param>
    private static bool HoldsSomethingSeen(Node node)
    {
        foreach (Node child in node.GetChildren())
        {
            if (child is GeometryInstance3D { Visible: true } seen && !seen.IsQueuedForDeletion())
                return true;
            if (child is Node3D { Visible: false })
                continue;
            if (HoldsSomethingSeen(child))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Whether <paramref name="shot"/>, shown by <paramref name="visual"/>, is one of her beam shots, which are drawn in
    /// depth: known by their pictures, since a shinespark's echoes hit as a beam does and repeat her body's picture. A VAR
    /// Beam shot is not: it is black with white highlights (<see cref="VarBeamLook"/>, #4624), which a scene added onto the
    /// room cannot show, so its picture shows as it is, in that look.
    /// </summary>
    /// <param name="shot">Any projectile in the room, hers or an enemy's.</param>
    /// <param name="visual">The visual that shows it.</param>
    /// <param name="samus">Samus, who must have launched it.</param>
    private static bool IsBeamShotInDepth(Projectile shot, ActorVisual visual, Samus samus) =>
        ReferenceEquals(shot.Launcher, samus) && shot.Hit.Kinds.Contains(Beam) && visual.Picture.StartsWith("samus/shots/", StringComparison.Ordinal)
        && shot.GetNodeOrNull<VarBeamLook>("Look") is null;

    /// <summary>
    /// Effects in depth switched off: nothing of them drawn or lit, and every picture they would be drawn in place of
    /// shown as it is: her beam shots, the blasts, the pirates' eye beams, what enemies spit, her grapple beam and the
    /// flare at her cannon; each giving off light as its effect would (<see cref="InPlaceGlow"/>, #4633 to #4637).
    /// </summary>
    /// <param name="samus">Samus, whose grapple beam and flare are among them.</param>
    /// <param name="room">The room she is in, whose things' pictures are shown.</param>
    private void ShowPictures(Samus samus, Room room)
    {
        _shotsLayer.Shown.Visible = false;
        _blastsLayer.Shown.Visible = false;
        _spitsLayer.Shown.Visible = false;
        foreach (Layer standing in _standingLayers.Values)
            standing.Shown.Visible = false;
        foreach (Solid solid in _shots.Values)
        {
            solid.Body.QueueFree();
            solid.Light.QueueFree();
        }

        foreach (Burning burning in _blasts.Values)
        {
            burning.Blast.Free();
            burning.Light.QueueFree();
        }

        foreach (Zapping zapping in _beams.Values)
        {
            zapping.Bolt.Free();
            zapping.Light.QueueFree();
        }

        foreach (Spitting spitting in _spits.Values)
            spitting.Spit.Free();
        _shots.Clear();
        _blasts.Clear();
        _beams.Clear();
        _spits.Clear();
        foreach (Sparking sparking in _sparks.Values)
            sparking.Spark.Free();
        _sparks.Clear();
        _grappleBolt?.Hide();
        _grappleBurst?.Hide();
        foreach (PointLight2D light in _grappleLights)
            light.Enabled = false;
        _flare?.Hide();
        _taken.Clear();
        (_flareIsGames, _grappleBoltIsGames, _grappleBurstIsGames) = (null, null, null);

        foreach (Node2D thing in ChildrenOf<Node2D>(room))
        {
            if (thing is not (Effect or Projectile or Remains or Enemy or Pickup) || Showing(thing) is not { } visual)
                continue;
            bool drawnInDepth = (thing is not (Enemy or Pickup) && ShowsBlast(thing, visual, room)) || IsPirateBeam(visual.Picture) || SpitInDepth.Of(visual.Picture) is not null
                || SparkInDepth.Of(visual.Picture) is not null
                || (thing is Projectile shot && IsBeamShotInDepth(shot, visual, samus));
            if (drawnInDepth)
            {
                visual.Modulate = Colors.White;
                InPlaceGlow.Give(visual);
            }
        }

        if (samus.Grapple is { } grapple)
        {
            foreach (ActorVisual part in ChildrenOf<ActorVisual>(grapple))
            {
                part.Modulate = Colors.White;
                InPlaceGlow.Give(part);
            }
        }

        if (samus.Flare is { } flare)
            ShowOwnFlare(flare);
    }

    /// <summary>Whether the death of an enemy a power bomb killed is crumbling to dust (DustCrumble), and is not seen.</summary>
    /// <param name="room">The room it died in.</param>
    /// <param name="remains">What its death left.</param>
    private static bool Crumbling(Room room, Remains remains)
    {
        foreach (DustCrumble crumble in ChildrenOf<DustCrumble>(room))
        {
            if (crumble.Hides(remains))
                return true;
        }

        return false;
    }

    /// <summary>
    /// The visual of <paramref name="thing"/> while it shows a picture of its own: none before its first, as an effect just made,
    /// whose picture is not yet named, and none while a mod's look draws in its place (#5311), which has its picture made clear
    /// and is not drawn in depth, nor its picture shown, by this.
    /// </summary>
    /// <param name="thing">Anything in the room; the first of its visuals is taken.</param>
    private static ActorVisual? Showing(Node thing) =>
        thing is Effect { ShowsOwnPicture: false } or Projectile { ShowsOwnPicture: false } or Pickup { ShowsOwnPicture: false } or Remains { ShowsOwnPicture: false } ? null
        : ChildrenOf<ActorVisual>(thing).FirstOrDefault() is { ShownPicture: not null } visual ? visual : null;

    /// <summary>
    /// The children of <paramref name="parent"/> of a kind, in its order, read a child at a time: taken whole, as Godot
    /// hands them, they were a new array each time, several times a frame, for the collector to finalize (#4326).
    /// </summary>
    /// <typeparam name="T">The kind of the children wanted; any others are passed over.</typeparam>
    /// <param name="parent">The node, whose children alone are read and not theirs.</param>
    private static IEnumerable<T> ChildrenOf<T>(Node parent)
        where T : Node
    {
        for (int i = 0; i < parent.GetChildCount(); i++)
        {
            if (parent.GetChild(i) is T child)
                yield return child;
        }
    }

    /// <summary>Whether a picture is a space pirate's eye beam's (its flare's too): in a pirate's folder of its laser.</summary>
    /// <param name="picture">The picture's path in the assets tree.</param>
    private static bool IsPirateBeam(string picture) =>
        picture.Contains("_pirate_", StringComparison.Ordinal)
        && (picture.Contains("/laser_left/", StringComparison.Ordinal) || picture.Contains("/laser_right/", StringComparison.Ordinal));

    /// <summary>How far across a picture's drawn pixels reach from its middle, worked out once: an eye beam's half length.</summary>
    /// <param name="picture">The eye beam's picture; one lit by a normal map is measured by its plain picture.</param>
    /// <returns>Half the width of what is drawn of it, in pixels; nothing where nothing is.</returns>
    private static float HalfWidthOf(Texture2D picture)
    {
        if (HalfWidths.TryGetValue(picture, out float known))
            return known;
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = ContentLibrary.PixelsOf(own);
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        int width = image.GetWidth(), height = image.GetHeight(), left = width, right = -1;
        byte[] data = image.GetData();
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (data[(y * width + x) * 4 + 3] < 128)
                    continue;
                left = Math.Min(left, x);
                right = Math.Max(right, x);
            }
        }

        return HalfWidths[picture] = right < left ? 0 : (right - left + 1) / 2f;
    }

    /// <summary>How strongly a shot's light falls, at the usual darkness.</summary>
    private const float ShotStrength = 3.2f;

    /// <summary>A light in the room for a shot or a blast, showing in the air too.</summary>
    private PointLight2D MakeLight()
    {
        var light = new PointLight2D
        {
            Texture = LightPictures.Round, Height = 40, Energy = ShotStrength, ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf5, ShadowItemCullMask = 1 | BlocksLight.Mask,
        };
        AirLight.ShowIn(light);
        AddChild(light);
        return light;
    }

    /// <summary>A picture's most coloured pixel's colour, worked out once: a blast's colour, which its first picture shows.</summary>
    /// <param name="picture">The blast's first picture; one lit by a normal map is read by its plain picture.</param>
    /// <returns>The colour; white for a picture with no opaque pixel.</returns>
    private static Color MostColoured(Texture2D picture)
    {
        if (Coloured.TryGetValue(picture, out Color known))
            return known;
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = ContentLibrary.PixelsOf(own);
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        Color coloured = Colors.White;
        float most = -1;
        for (int y = 0; y < image.GetHeight(); y++)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                Color colour = image.GetPixel(x, y);
                if (colour.A >= 0.5f && colour.S * colour.V > most)
                    (most, coloured) = (colour.S * colour.V, colour);
            }
        }

        return Coloured[picture] = coloured;
    }

    /// <summary>A shot's body, with no form yet, put into the scene of shots, and its light.</summary>
    private Solid MakeSolid()
    {
        var body = new MeshInstance3D();
        _shotsLayer.Scene.AddChild(body);
        return new Solid { Body = body, Light = MakeLight() };
    }

    /// <summary>
    /// A picture's 3D body, worked out once (<see cref="ShotModel"/>); its most coloured pixel's colour for its light;
    /// and how far its pixels reach from the shot's place.
    /// </summary>
    /// <param name="name">The name of the picture drawn, by which, with where it lies, its body is kept.</param>
    /// <param name="offset">Where its top-left corner lies from the shot's place, before it is mirrored.</param>
    /// <param name="picture">The picture, read only the first time.</param>
    private static Made SolidOf(string name, Vector2I offset, Texture2D picture)
    {
        if (Solids.TryGetValue((name, offset), out Made? known))
            return known;
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = ContentLibrary.PixelsOf(own);
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        // Laid on a picture whose middle is the shot's place, from which its body is built and its reach measured.
        Vector2I end = offset + image.GetSize(), half = (-offset).Max(end);
        Image about = Image.CreateEmpty(half.X * 2, half.Y * 2, false, Image.Format.Rgba8);
        about.BlitRect(image, new Rect2I(Vector2I.Zero, image.GetSize()), half + offset);
        int width = about.GetWidth(), height = about.GetHeight();
        byte[] data = about.GetData();
        Color coloured = Colors.White;
        float mostColoured = -1, reach = 0;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int i = (y * width + x) * 4;
                if (data[i + 3] < 128)
                    continue;
                Color colour = Color.Color8(data[i], data[i + 1], data[i + 2]);
                if (colour.S * colour.V > mostColoured)
                    (mostColoured, coloured) = (colour.S * colour.V, colour);
                reach = Math.Max(reach, new Vector2(x + 0.5f - width / 2f, y + 0.5f - height / 2f).Length());
            }
        }

        return Solids[(name, offset)] = new Made(ShotModel.Build(about), coloured, reach);
    }
}
