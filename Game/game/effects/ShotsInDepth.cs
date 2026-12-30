using Engine.Content;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Samus's beam shots and her charge drawn in three dimensions (#3999). A scene of its own, drawn at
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
    /// <summary>The data file that says what the effects in depth are told of the things they are drawn for (<see cref="InDepthData"/>).</summary>
    internal const string DataFile = "effects/in_depth.json";

    /// <summary>What the data file says, read as the first frame is settled; none before.</summary>
    private InDepthData? _told;

    /// <summary>What the data file says; asked before a frame was settled, it throws.</summary>
    private InDepthData Told => _told ?? throw new InvalidOperationException($"\"{Name}\" was asked what the effects in depth are told before it settled a frame.");

    /// <summary>The Samus whose shots and charge these are.</summary>
    internal Samus? Of { get; set; }

    /// <summary>The scene of her shots, the pirates' eye beams and the flare at her cannon, at the depth of what is launched.</summary>
    private readonly Layer _shotsLayer;

    /// <summary>The scene of the blasts and of her grapple beam, over every tile of the room.</summary>
    private readonly Layer _blastsLayer;

    /// <summary>The scene of what enemies spit in flight, behind all the room's things.</summary>
    private readonly Layer _spitsLayer;

    /// <summary>The most coloured colour of each picture asked about so far.</summary>
    private static readonly PerPicture<Color> Coloured = new();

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

    /// <summary>
    /// Whether the game's own is made for her charge's flare, for her grapple beam's bolt and for its burst, as each first
    /// showed this time: true where it is, false where a look took its place, none while it is not shown.
    /// </summary>
    private bool? _flareIsGames, _grappleBoltIsGames, _grappleBurstIsGames;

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
    public bool IsShown => _room is { } room && room.Light.Shows(Look.InDepth);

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
        _told ??= room.Content.Data<InDepthData>(DataFile);
        long played = room.PlayedUpdates;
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
        PixelRect view = room.Shown.RectOf(room.Camera);
        // Every light the effects throw is given at the share every light is (#4673); what is drawn of them stands in
        // for the cartridge's pictures, and shows whatever it.
        float given = room.Light.Given;
        Vector2I window = GamePicture.PixelsAround(this);
        // A shot no wall stops flies on past the room's edges, and is not seen there. A blast may be seen past them.
        _shotsLayer.Cover(room, view, window, withinRoom: true);
        _blastsLayer.Cover(room, view, window);
        _spitsLayer.Cover(room, view, window, withinRoom: true);
        foreach (Layer standing in _standingLayers.Values)
            standing.Cover(room, view, window);

        var frame = new Settling(samus, room, view, window, delta, given, played);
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
            InDepthFormData? form = FormOf(visual);
            if (IsBeamShotInDepth(shot, visual, samus))
                SettleShot(frame, shot, visual);
            else if (form is { EyeBeam: true })
                SettleEyeBeam(frame, shot, visual, form);
            else if (shot is IShownInDepthLater { IsShownInDepth: false })
                // A wall cannon's shot gathering in its cannon shows nothing: no electricity shows on a turret until it
                // is broken (#4275).
                visual.Modulate = new Color(1, 1, 1, 0);
            else if (form is { Blast: null } && SpitInDepth.Of(form) is { } spat)
                SettleSpit(frame, shot, visual, form, spat, _spitsLayer);
        }

        // An enemy that is itself something spat in flight, as a rinka is, and the energy enemies leave to be picked up:
        // built as what they show.
        foreach (Node2D thing in ChildrenOf<Node2D>(room).Where(thing => thing is Enemy or Pickup))
        {
            if (Showing(thing) is { } visual && FormOf(visual) is { } form && SpitInDepth.Of(form) is { } spat)
                SettleSpit(frame, thing, visual, form, spat, StandingAt(frame, visual.ZAsRelative ? thing.ZIndex + visual.ZIndex : visual.ZIndex));
        }

        FreeSpitsUnseen();
        SettleSparks(frame);
        FreeEyeBeamsUnseen();
        SettleGrapple(frame);
        SettleBlasts(frame);
        FreeShotsUnseen();
        SettleFlare(frame);
        foreach (((string, ulong) gone, Taken kept) in _taken)
        {
            if (!kept.Seen)
                _taken.Remove(gone);
        }

        DrawOnlyWhatHolds();
    }

    /// <summary>What the settling of one frame shown is given, the same for each kind of effect.</summary>
    /// <param name="Samus">The Samus whose shots and charge are drawn.</param>
    /// <param name="Room">The room she is in.</param>
    /// <param name="View">What the display shows of the room, in the room's pixels.</param>
    /// <param name="Window">How large the display is on the window, in the window's pixels.</param>
    /// <param name="Delta">The look clock's seconds since the frame before.</param>
    /// <param name="Given">The share every light of the effects is given at (#4673).</param>
    /// <param name="Played">The look clock's update.</param>
    private readonly record struct Settling(Samus Samus, Room Room, PixelRect View, Vector2I Window, float Delta, float Given, long Played)
    {
        /// <summary>Where a place on the display lies in the scenes, which are the room's, a unit to a pixel, their Y turned up.</summary>
        /// <param name="global">The place, as Godot has it on the display.</param>
        public Vector3 InScene(Vector2 global)
        {
            Vector2 inRoom = Room.ToLocal(global);
            return new Vector3(inRoom.X, -inRoom.Y, 0);
        }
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
    /// What the data says is drawn for the form the step <paramref name="visual"/> shows names (<see cref="ActorVisual.Form"/>,
    /// <see cref="InDepthData.Forms"/>): none for a visual that shows a picture by itself, or a step that names no form, and
    /// none for a form the data does not tell of. Each of those is shown as its picture.
    /// </summary>
    /// <param name="visual">The visual of a thing of the room.</param>
    private InDepthFormData? FormOf(ActorVisual visual) => Told.Forms.GetValueOrDefault(visual.Form);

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
}
