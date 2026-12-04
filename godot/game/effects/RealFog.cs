using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Fog filling a room (the experiment of #3999, in place of the cartridge's tiled fog picture): banks of mist of a
/// changing thickness, two layers of soft noise drifting past each other at the cartridge fog's own drift, anchored in the room so they stay where
/// they are as the view moves. It lies over everything, what a room keeps hidden too, and takes none of the room's
/// lights, whose shadows would show in it. With fog switched off (<see cref="Look.InDepth"/>) the overlay's own pictures
/// show. Presentation alone: nothing of play reads it.
/// </summary>
public partial class RealFog : OverlayEffect
{
    /// <summary>
    /// Its looks' uniforms, each named once: a name given as text is made a new name each time it is set, an
    /// object the collector must finalize.
    /// </summary>
    private static readonly StringName DriftUniform = "drift";
    private static readonly StringName GroundUniform = "ground";
    private static readonly StringName TileSizeUniform = "tile_size";
    private static readonly StringName LowUniform = "low";

    private const string Code = """
        shader_type canvas_item;
        uniform vec4 tint : source_color = vec4(0.66, 0.68, 0.78, 1.0);
        uniform float density = 0.6;
        // How far the fog drifts each second, in the room's pixels: the cartridge fog's own drift.
        uniform vec2 drift;
        // A low haze: thick over the ground and gone a little way up. Where the ground lies beneath each tile of the
        // room, in the room's pixels, and how big the room is.
        uniform bool low = false;
        uniform sampler2D ground : filter_nearest;
        uniform float tile_size = 16.0;
        varying vec2 world;
        void vertex() {
            world = VERTEX;
        }
        float hash(vec2 p) {
            return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
        }
        float noise(vec2 p) {
            vec2 i = floor(p);
            vec2 f = fract(p);
            vec2 u = f * f * (3.0 - 2.0 * f);
            return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
        }
        // Where the ground lies beneath a column of tiles in a row.
        float ground_under(int column, int row) {
            ivec2 tiles = textureSize(ground, 0);
            return texelFetch(ground, ivec2(clamp(column, 0, tiles.x - 1), clamp(row, 0, tiles.y - 1)), 0).r;
        }
        // How thick a low haze lies at a height over the ground beneath a column of tiles in a row: full on the
        // ground, thinning to nothing four tiles up and soon gone below it, nothing where no ground lies beneath.
        float lying_over(int column, int row, float y) {
            float floor_y = ground_under(column, row);
            return y <= floor_y ? 1.0 - smoothstep(0.0, 64.0, floor_y - y) : 1.0 - smoothstep(0.0, 16.0, y - floor_y);
        }
        // How thick it lies at a place: as over the two columns it lies between, the nearer the more, so it changes
        // smoothly across and spills a little way off a ledge's end; and none within the ground itself.
        float lying(vec2 at) {
            float across = at.x / tile_size - 0.5;
            int left = int(floor(across));
            int row = int(floor(at.y / tile_size));
            float own = ground_under(int(floor(at.x / tile_size)), row);
            return mix(lying_over(left, row, at.y), lying_over(left + 1, row, at.y), fract(across)) * step(at.y, own + 4.0);
        }
        float fbm(vec2 p) {
            float v = 0.0;
            float a = 0.5;
            for (int k = 0; k < 5; k++) {
                v += a * noise(p);
                p *= 2.03;
                a *= 0.5;
            }
            return v;
        }
        void fragment() {
            // The banks drift as the cartridge's fog does; the wisps a little faster, so the two pass each other.
            vec2 banked = (world - drift * TIME) / 110.0;
            vec2 wisped = (world - drift * 1.4 * TIME) / 110.0;
            float banks = fbm(banked * vec2(0.7, 1.4));
            float wisps = fbm(wisped * 2.1 + vec2(7.3, 2.1));
            float thick = smoothstep(0.32, 0.82, banks * 0.65 + wisps * 0.35);
            if (low) {
                // Lying over the ground beneath it, spread over three tiles across so it thins away at a ledge's
                // end rather than stopping at the edge of a tile.
                float spread = 0.0;
                for (int k = -2; k <= 2; k++) {
                    spread += lying(world + vec2(float(k) * 12.0, 0.0));
                }
                thick = (0.35 + 0.65 * thick) * spread / 5.0 * 0.75;
            }
            COLOR = vec4(tint.rgb, thick * density);
        }
        """;

    /// <summary>How many updates the game plays a second, over which the look's drift each update is spread.</summary>
    private const int UpdatesPerSecond = 60;

    private Room? _room;
    private ShaderMaterial? _look;

    /// <summary>Whether it is a low haze lying over the room's floor, not fog through the whole room.</summary>
    [Export]
    public bool Low { get; set; }

    /// <inheritdoc/>
    protected override Look? Own => Look.InDepth;

    /// <inheritdoc/>
    protected override Material? OwnMaterial => _look;

    /// <summary>Over what a room keeps hidden, too: fog reveals nothing of what lies behind the dark that hides it.</summary>
    protected override int OwnDepth => RoomDepth.Hidden + 1;

    /// <inheritdoc/>
    protected override void OnSetup(Room room)
    {
        _room = room;
        DataNode drift = room.Content.ReadData(LookFile).Get("drift");
        _look = new ShaderMaterial { Shader = new Shader { Code = Code } };
        _look.SetShaderParameter(DriftUniform, new Vector2(drift.Distance("x").ToDisplay(), drift.Distance("y").ToDisplay()) * UpdatesPerSecond);
        _look.SetShaderParameter(LowUniform, Low);
        _look.SetShaderParameter(GroundUniform, GroundOf(room.Terrain));
        _look.SetShaderParameter(TileSizeUniform, (float)room.Terrain.TileSize);
        // It takes no light of the room's (its own light mask is none): a light's shadows fall on all it lights, so a
        // closed door's would show in it as a dark box.
        base.OnSetup(room);
    }

    /// <summary>Where the ground lies beneath a tile with none beneath it: so far above it that no haze lies there.</summary>
    private const float NoGround = -100000f;

    /// <summary>
    /// Where the ground lies beneath each tile of the room, for a low haze: the top of the first solid tile below it in
    /// its column, or for a solid tile the top of the rock it is part of (the solid tiles above it in its column, and
    /// itself), in the room's pixels, far above the room where there is none (no haze lies over a pit); by the room's own collision (its
    /// shadows are not yet built as it is set up). One floor for the whole room, found down its middle, left the haze
    /// of a room of several floors ending in a straight line in the air across it, over the floor its middle stood on
    /// (the Wrecked Ship's Basement, #4407).
    /// </summary>
    private static ImageTexture GroundOf(Terrain terrain)
    {
        int size = terrain.TileSize, columns = terrain.WidthInPixels / size, rows = terrain.HeightInPixels / size;
        Image ground = Image.CreateEmpty(columns, rows, false, Image.Format.Rf);
        for (int column = 0; column < columns; column++)
        {
            var solid = new bool[rows];
            for (int row = 0; row < rows; row++)
                solid[row] = terrain.IsSolidIn(new PixelRect(column * size, row * size, size, size), Engine.Collision.SlopeTreatment.Climb);

            // Rock takes the top of the rock it is part of: a tile buried in the floor is no ground of its own.
            float top = NoGround;
            for (int row = 0; row < rows; row++)
            {
                if (solid[row])
                {
                    if (row == 0 || !solid[row - 1])
                        top = row * size;
                    ground.SetPixel(column, row, new Color(top, 0, 0));
                }
            }

            // The open takes the top of the first rock below it.
            float below = NoGround;
            for (int row = rows - 1; row >= 0; row--)
            {
                if (solid[row])
                    below = row * size;
                else
                    ground.SetPixel(column, row, new Color(below, 0, 0));
            }
        }

        return ImageTexture.CreateFromImage(ground);
    }

    /// <inheritdoc/>
    public override void _Process(double delta) => QueueRedraw();

    /// <inheritdoc/>
    protected override void DrawOwn()
    {
        if (_room is not { } room || !IsActive)
            return;
        PixelRect shown = room.Session.Shown.RectOf(room.Session.Camera);
        Rect2 area = new(shown.Left, shown.Top, shown.Width, shown.Height);
        // A low haze lies within the room, not over the dark about it.
        if (Low)
            area = area.Intersection(room.DrawnArea);
        DrawRect(new Rect2(area.Position.X - Position.X, area.Position.Y - Position.Y, area.Size.X, area.Size.Y), Colors.White);
    }
}
