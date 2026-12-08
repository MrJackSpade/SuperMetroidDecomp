using Engine.Actors.Components;
using Godot;

namespace Engine.World;

/// <summary>
/// The light that stands still in a room, summed once for the room's air (#4715): a lava lamp's, a glowing rock's
/// (<see cref="StillLight"/>, from whatever has them, <see cref="IStillLights"/>). The air's shader reads neither a
/// light's energy nor its way, so what each still light gives the air does not change from frame to frame, and Godot's
/// per-pixel light loop need not work it out again each frame over the whole display. It is made in a viewport of its
/// own, by Godot's own lights and shadows, so nothing of their arithmetic is written twice: a twin of each still light,
/// every one the room has (a lake's lamps all along it, not only those near the view), and a twin of everything that
/// casts shadows on the air (the terrain's rock, <see cref="TerrainShadows"/>, and each <see cref="BlocksLight"/> in the
/// room that stops light now), lighting one plain surface the room's size that adds each light as it comes. The surface
/// is drawn in pieces so that no piece is handed more lights than Godot lights an item with; a place more lights meet
/// than that throws. The sum is shown in the air beside each of its layers (<see cref="BakedAir"/>), times what each
/// pixel's air takes, which is not baked. It is made again on the update anything it is made from changes
/// (<see cref="Inputs"/>), and on no other. Presentation alone: nothing of play reads it.
/// </summary>
public partial class AirBake : Node
{
    /// <summary>
    /// The share of the summed light the bake holds: where lamps overlap the sum passes one, which eight bits a channel
    /// cannot hold, so it holds an eighth of it, given back as it is read. Each bake's brightest texel is read, and a
    /// texel at the top of what it can hold throws (<see cref="Brightest"/>).
    /// </summary>
    internal const float Share = 1f / 8;

    /// <summary>The most lights Godot hands one item: a sixteenth is dropped without a word.</summary>
    internal const int MostLights = 15;

    /// <summary>
    /// How many texels the bake holds for each of the game's pixels, the game shown at <paramref name="shown"/> of the
    /// display's pixels a game pixel: as many as the display shows it at, so the light is as fine as Godot's loop works it
    /// out (4 on a 1080-line display). The one value the bake's size is made from.
    /// </summary>
    internal static int TexelsAPixel(float shown) => Math.Max(1, Mathf.CeilToInt(shown - 0.001f));

    /// <summary>The terrain whose air it lights.</summary>
    internal Terrain? Of { get; init; }

    /// <summary>How bright its last bake's brightest texel was, as a share of what one light at its brightest gives.</summary>
    internal float Brightest { get; private set; }

    /// <summary>How many times it has been made.</summary>
    internal int Bakes { get; private set; }

    private readonly List<IStillLights> _sources = [];
    private readonly List<BakedAir> _shown = [];
    private readonly List<StillLight> _gathered = [];
    private readonly SubViewport _viewport;
    private readonly Node2D _room;
    private Inputs? _made;
    private bool _toCheck;

    private const string ReceiverCode = """
        shader_type canvas_item;
        render_mode blend_disabled;
        uniform float share;
        void fragment() {
            COLOR = vec4(0.0, 0.0, 0.0, 1.0);
        }
        // Each light as it comes, as the air takes it but for what the air takes (AirLight.light()): its colour times its
        // picture, its alpha left to Godot as the air's is, as a share of it.
        void light() {
            LIGHT = vec4(LIGHT_COLOR.rgb * share, LIGHT_COLOR.a);
        }
        """;

    private static readonly Shader Receiving = new() { Code = ReceiverCode };
    private readonly ShaderMaterial _receiving = new() { Shader = Receiving };

    public AirBake()
    {
        // After everything whose lights it bakes has placed them this update.
        ProcessPriority = int.MaxValue;
        _receiving.SetShaderParameter("share", Share);
        _viewport = new SubViewport
        {
            Name = "Bake", Disable3D = true, TransparentBg = false, Size = Vector2I.One,
            RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled,
        };
        _room = new Node2D { Name = "Room" };
        _viewport.AddChild(_room);
        AddChild(_viewport);
    }

    /// <summary>Bakes the still lights <paramref name="source"/> has, from now on, every one of them.</summary>
    internal void Join(IStillLights source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (!_sources.Contains(source))
            _sources.Add(source);
    }

    /// <summary>Bakes <paramref name="source"/>'s lights no more.</summary>
    internal void Leave(IStillLights source) => _sources.Remove(source);

    /// <summary>Shows the bake in <paramref name="air"/>.</summary>
    internal void ShowOn(BakedAir air)
    {
        ArgumentNullException.ThrowIfNull(air);
        _shown.Add(air);
        air.Show(_viewport.GetTexture(), Share);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        Terrain terrain = Of ?? throw new InvalidOperationException("The air's bake has no terrain.");
        if (_toCheck)
        {
            _toCheck = false;
            Check();
        }

        Room? room = RoomOf(terrain);
        if (terrain.Shadows is { IsBuilt: true } shadows)
        {
            Inputs now = InputsNow(terrain, shadows, room);
            if (Wants(now))
                Make(now, shadows);
        }

        // Hidden while lights are (the cartridge's look), as the lights are; a room with no still light has no bake.
        bool shows = _made is { Lights.Length: > 0 } && (room is null || room.Session.Light.Shows(Look.Lighting));
        foreach (BakedAir air in _shown)
            air.Visible = shows;
    }

    /// <summary>Whether a bake is wanted for <paramref name="now"/>: anything it is made from differs from the last bake's. It is remembered as made.</summary>
    internal bool Wants(Inputs now)
    {
        ArgumentNullException.ThrowIfNull(now);
        if (now.Equals(_made))
            return false;
        _made = now;
        return true;
    }

    /// <summary>Everything the bake is made from, as it is now.</summary>
    private Inputs InputsNow(Terrain terrain, TerrainShadows shadows, Room? room)
    {
        Transform2D shown = terrain.GetViewport().GetFinalTransform() * terrain.GetCanvasTransform() * terrain.GetGlobalTransform();
        int texels = TexelsAPixel(Math.Max(Math.Abs(shown.Scale.X), Math.Abs(shown.Scale.Y)));
        _gathered.Clear();
        foreach (IStillLights source in _sources)
            source.StillLights(terrain, _gathered);
        Transform2D fromRoom = terrain.GlobalTransform.AffineInverse();
        var blockers = new List<Blocker>();
        foreach (Node node in GetTree().GetNodesInGroup(BlocksLight.Group))
        {
            var blocks = (BlocksLight)node;
            if (room is not null && !room.IsAncestorOf(blocks) || !blocks.IsVisibleInTree() || blocks.Occluder is not { } polygon)
                continue;
            blockers.Add(new Blocker(polygon, fromRoom * blocks.GlobalTransform, blocks.OccluderLightMask));
        }

        return new Inputs(texels, new Vector2I(terrain.WidthInPixels, terrain.HeightInPixels), shadows.Transform, shadows.Casts,
            [.. _gathered], [.. blockers]);
    }

    /// <summary>Makes the bake from <paramref name="inputs"/>: the twins set out again, and the viewport drawn once.</summary>
    private void Make(Inputs inputs, TerrainShadows shadows)
    {
        foreach (Node old in _room.GetChildren())
        {
            _room.RemoveChild(old);
            old.QueueFree();
        }

        if (inputs.Lights.Length == 0)
        {
            // No still light: nothing is baked, and nothing kept.
            _viewport.Size = Vector2I.One;
            return;
        }

        _viewport.Size = inputs.Room * inputs.Texels;
        _room.Scale = Vector2.One * inputs.Texels;
        foreach (LightOccluder2D rock in shadows.Occluders)
            _room.AddChild(new LightOccluder2D { Occluder = rock.Occluder, Transform = inputs.Turn * rock.Transform, OccluderLightMask = rock.OccluderLightMask });
        foreach (Blocker blocker in inputs.Blockers)
            _room.AddChild(new LightOccluder2D { Occluder = blocker.Polygon, Transform = blocker.At, OccluderLightMask = blocker.Mask });
        // Godot copies a light's picture into its atlas of lights' pictures once, as the first light is handed it, and
        // again only after no light holds it: so a heat glow's light takes each softening it finishes, handed its picture
        // afresh. A twin handed the same picture would hold it, and it and the glow's own light would keep the copy first
        // made. Each bake hands its twins pictures of their own, copied as they are now.
        var copies = new Dictionary<Texture2D, Texture2D>();
        foreach (StillLight light in inputs.Lights)
        {
            if (!copies.TryGetValue(light.Picture, out Texture2D? own))
            {
                own = ImageTexture.CreateFromImage(light.Picture.GetImage());
                copies[light.Picture] = own;
            }

            var twin = new PointLight2D();
            (light with { Picture = own }).Cast(twin, light.At);
            twin.RangeItemCullMask = AirLight.Mask;
            twin.ShadowItemCullMask = light.ShadowMask | AirLight.Mask;
            _room.AddChild(twin);
        }

        foreach (Rect2 piece in Pieces(new Rect2(Vector2.Zero, inputs.Room), [.. inputs.Lights.Select(light => light.Lights)]))
            _room.AddChild(new Receiver(piece, _receiving));
        _viewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Once;
        _toCheck = true;
        Bakes++;
    }

    /// <summary>Reads the bake just made: its brightest texel, which must be short of the top of what a texel holds.</summary>
    private void Check()
    {
        Image made = _viewport.GetTexture().GetImage();
        if (made.GetFormat() != Image.Format.Rgba8)
            throw new InvalidOperationException($"The air's bake was drawn as {made.GetFormat()}, not {Image.Format.Rgba8}.");
        byte[] texels = made.GetData();
        int top = 0;
        for (int at = 0; at < texels.Length; at += 4)
            top = Math.Max(top, Math.Max(texels[at], Math.Max(texels[at + 1], texels[at + 2])));
        Brightest = top / 255f / Share;
        if (top == byte.MaxValue)
            throw new InvalidOperationException($"A texel of {Of?.Name}'s air bake is at the top of what it holds: the still lights there sum to {1 / Share} or more, which it cannot hold.");
    }

    /// <summary>
    /// Cuts <paramref name="area"/> into pieces no more than <see cref="MostLights"/> of <paramref name="lights"/> meet,
    /// each halved across its longer side until it is; a piece a pixel across that more meet throws.
    /// </summary>
    internal static List<Rect2> Pieces(Rect2 area, IReadOnlyList<Rect2> lights)
    {
        ArgumentNullException.ThrowIfNull(lights);
        var pieces = new List<Rect2>();
        Cut(area, lights, pieces);
        return pieces;
    }

    private static void Cut(Rect2 area, IReadOnlyList<Rect2> lights, List<Rect2> into)
    {
        int meeting = lights.Count(light => light.Intersects(area));
        if (meeting <= MostLights)
        {
            into.Add(area);
            return;
        }

        if (area.Size.X <= 1 && area.Size.Y <= 1)
            throw new InvalidOperationException($"{meeting} still lights meet the room's pixel at {area.Position}; Godot lights an item with {MostLights} at most.");
        bool across = area.Size.X >= area.Size.Y;
        float half = Mathf.Floor((across ? area.Size.X : area.Size.Y) / 2);
        Rect2 first = across ? new Rect2(area.Position, new Vector2(half, area.Size.Y)) : new Rect2(area.Position, new Vector2(area.Size.X, half));
        Rect2 second = across
            ? new Rect2(area.Position + new Vector2(half, 0), new Vector2(area.Size.X - half, area.Size.Y))
            : new Rect2(area.Position + new Vector2(0, half), new Vector2(area.Size.X, area.Size.Y - half));
        Cut(first, lights, into);
        Cut(second, lights, into);
    }

    private static Room? RoomOf(Node node)
    {
        for (Node? at = node.GetParent(); at is not null; at = at.GetParent())
        {
            if (at is Room room)
                return room;
        }

        return null;
    }

    /// <summary>
    /// Something that stops light, as the bake takes it: its outline, where it stands in the terrain's pixels, and its
    /// occluder mask. Two are the same outline when they are the same Godot object, whichever wrapper reads it: a thing
    /// that stops light makes a new outline as its shape changes, and lets go of its wrapper.
    /// </summary>
    internal readonly record struct Blocker(OccluderPolygon2D Polygon, Transform2D At, int Mask)
    {
        public bool Equals(Blocker other) => Polygon.GetInstanceId() == other.Polygon.GetInstanceId() && At == other.At && Mask == other.Mask;

        public override int GetHashCode() => HashCode.Combine(Polygon.GetInstanceId(), At, Mask);
    }

    /// <summary>
    /// Everything a bake is made from: how many texels a game pixel, the room's size, how its rock is turned, how many
    /// times its rock's shadows have been cast, every still light, and everything else that stops light. Two equal ones
    /// make the same bake.
    /// </summary>
    internal sealed record Inputs(int Texels, Vector2I Room, Transform2D Turn, int ShadowCasts, StillLight[] Lights, Blocker[] Blockers)
    {
        public bool Equals(Inputs? other) =>
            other is not null && Texels == other.Texels && Room == other.Room && Turn == other.Turn && ShadowCasts == other.ShadowCasts
            && Lights.AsSpan().SequenceEqual(other.Lights) && Blockers.AsSpan().SequenceEqual(other.Blockers);

        public override int GetHashCode() => HashCode.Combine(Texels, Room, Turn, ShadowCasts, Lights.Length, Blockers.Length);
    }

    /// <summary>One piece of the surface the still lights fall on.</summary>
    private sealed partial class Receiver : Node2D
    {
        private readonly Rect2 _piece;

        public Receiver(Rect2 piece, Material look)
        {
            _piece = piece;
            Material = look;
            LightMask = AirLight.Mask;
        }

        public override void _Draw() => DrawRect(_piece, Colors.White);
    }
}
