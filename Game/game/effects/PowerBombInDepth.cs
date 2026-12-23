using Engine.World.Effects;
using Engine.Actors.Components;
using Engine.Core;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// A power bomb's explosion drawn anew (#4320, the experiment of #3999), in place of the cartridge's oval and its glow.
/// Over the fuse's last updates the picture within the blast's full reach is drawn in toward the bomb. As the fuse
/// runs out the pinch is let go from the bomb outward: its release ripples out as a ring through the picture, a stone's
/// ripple on a pond, the pinch still held beyond the ring until it passes (#4385), while the cartridge's first quick
/// sweep of its oval plays. From then a ball of fire with a noisy, churning surface fills the explosion,
/// as large as the cartridge's oval as it grows and as bright as the cartridge's glow as it fades, lighting the
/// room. The enemies the blast kills crumble to dust (<see cref="DustCrumble"/>). With effects in depth switched off
/// (<see cref="Look.InDepth"/>) none of it is drawn and the bomb draws the cartridge's oval, its light alone lighting the
/// room as the oval burns (#4639). With SOFT FLASHES its light rises and falls by a fifth of its strongest an update at
/// most (<see cref="SteadyLight"/>). Presentation alone: it
/// reads the bomb it belongs to, and nothing of play reads it.
/// </summary>
/// <remarks>
/// It is one of the game's own looks (#5311), made through the room's looks as its bomb is launched: a mod's look takes its
/// place by <c>load_power_bomb_in_depth</c>, handed the bomb as a look sees a shot, and the bomb then draws the cartridge's
/// oval whatever the display; a look that calls <c>draw_base()</c> has it made too. It joins the room's looks as it comes
/// into the room with its bomb, and is settled by them once a frame shown, following the bomb's blast, which holds while
/// play is held, its fire moving by the look clock (<c>game_time</c>).
/// </remarks>
public partial class PowerBombInDepth : Node2D, Engine.Looks.IDrawnLook
{
    /// <summary>The name a look takes its place by, after <c>load_</c>.</summary>
    public const string LookName = "power_bomb_in_depth";

    /// <summary>Over how many of the fuse's last updates the picture is drawn in.</summary>
    private const int PullUpdates = 24;

    /// <summary>How many updates the pinch's release takes to ripple out, and how far it runs, in the blast's full reaches.</summary>
    private const int WaveUpdates = 20;

    /// <summary>How far the release's ring runs out, as a share of the blast's full reach.</summary>
    private const float WaveReach = 1.4f;

    /// <summary>How far the ripple of the release moves the picture to and fro at first, in pixels of the game.</summary>
    private const float WavePush = 9f;

    /// <summary>The picture bent: drawn in within the full reach beyond the release's ring, and rippled about the ring.</summary>
    private const string BendCode = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform sampler2D screen : hint_screen_texture, filter_linear;
        uniform vec2 radii = vec2(1.0);
        uniform float pull;
        uniform float wave_at;
        uniform float wave_push;
        varying vec2 local;
        void vertex() {
            local = VERTEX;
        }
        void fragment() {
            // How far the screen's reading moves for a pixel of the game, across and down.
            vec2 per = vec2(dFdx(SCREEN_UV.x) / dFdx(local.x), dFdy(SCREEN_UV.y) / dFdy(local.y));
            vec2 q = local / radii;
            float r = length(q);
            vec2 from = local;
            vec3 added = vec3(0.0);

            // Drawn in: within the full reach each point shows what lay further out, most toward the bomb; let go
            // within the release's ring as it runs out.
            if (r < 1.0 && r > wave_at) {
                float drawn = pull * 0.6 * (1.0 - r) * (1.0 - r);
                from *= 1.0 + drawn;
                added += vec3(0.75, 0.45, 1.0) * pull * pull * 0.35 * pow(1.0 - r, 3.0);
            }

            // The release: about its ring the picture swings to and fro as the pinch springs back, a ripple on a
            // pond, the crests running out ahead of the trough at the ring itself, dying away behind it.
            if (wave_at >= 0.0 && r > 0.0001) {
                float d = r - wave_at;
                float ring = exp(-(d * d) / 0.012);
                from -= normalize(local) * sin(d * 28.0 + 1.5708) * ring * wave_push;
            }

            COLOR = vec4(texture(screen, SCREEN_UV + (from - local) * per).rgb + added, 1.0);
        }
        """;

    /// <summary>
    /// The ball of fire: a sphere seen face on, its outline pushed in and out by moving noise, its surface churning
    /// flame from white-hot where it faces the viewer through yellow and orange to red toward its edge, a purple glow
    /// at its rim, all as bright as <c>glow</c> says.
    /// </summary>
    private const string BlastCode = """
        shader_type canvas_item;
        render_mode unshaded, blend_add;
        uniform vec2 radii = vec2(1.0);
        uniform float glow;
        uniform float heat;
        uniform float seed;
        varying vec2 local;
        """ + EffectNoise.Code + """
        void vertex() {
            local = VERTEX;
        }
        void fragment() {
            vec2 q = local / radii;
            float angle = atan(q.y, q.x);
            float edge = 1.0 + churn(vec3(cos(angle) * 2.2, sin(angle) * 2.2, 0.0), seed) * 0.14;
            float r = length(q) / edge;
            if (r >= 1.0) {
                discard;
            }
            float facing = sqrt(1.0 - r * r);
            vec3 p = vec3(q / edge, facing);
            float n = noise(p * 3.0 + vec3(seed, 0.0, game_time * 1.4)) * 0.5
                + noise(p * 6.5 - vec3(0.0, game_time * 2.1, seed)) * 0.3
                + noise(p * 13.0 + vec3(game_time * 3.2, seed, 0.0)) * 0.2;
            float t = clamp(heat * (0.3 + 0.85 * facing) + (n - 0.5) * 0.95, 0.0, 1.0);
            vec3 fire = t > 0.75 ? mix(vec3(1.0, 0.85, 0.3), vec3(1.0, 1.0, 0.92), (t - 0.75) / 0.25)
                : t > 0.45 ? mix(vec3(1.0, 0.45, 0.05), vec3(1.0, 0.85, 0.3), (t - 0.45) / 0.3)
                : t > 0.2 ? mix(vec3(0.55, 0.08, 0.04), vec3(1.0, 0.45, 0.05), (t - 0.2) / 0.25)
                : mix(vec3(0.0), vec3(0.55, 0.08, 0.04), t / 0.2);
            vec3 rim = vec3(0.6, 0.2, 0.85) * pow(1.0 - facing, 2.0) * (0.6 + 0.8 * n);
            COLOR = vec4((fire + rim) * glow, 1.0);
        }
        """;

    /// <summary>The screen read afresh for the picture bent, shown only with it.</summary>
    private readonly BackBufferCopy _read = new()
    {
        Name = "ReadScreen", CopyMode = BackBufferCopy.CopyModeEnum.Viewport, ZAsRelative = false, ZIndex = RoomDepth.Overlay + 1, Visible = false,
    };

    /// <summary>The picture drawn in and rippled about the bomb.</summary>
    private readonly Area _bend;

    /// <summary>The ball of fire.</summary>
    private readonly Area _blast;

    /// <summary>The light the fire gives the room, out while nothing burns.</summary>
    private readonly PointLight2D _light = new()
    {
        Name = "Light", Texture = LightPictures.Round, Height = 40, ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf5,
        ShadowItemCullMask = 1 | BlocksLight.Mask, Color = new Color(1, 0.7f, 0.4f), Enabled = false,
    };

    /// <summary>Its light's strength, steadied with SOFT FLASHES.</summary>
    private readonly SteadyLight _steady = new();

    /// <summary>The explosion, its parts made and none of them shown.</summary>
    public PowerBombInDepth()
    {
        Name = "InDepth";
        AddChild(_read);
        _bend = new Area(this, "Bend", BendCode, RoomDepth.Overlay + 1);
        _blast = new Area(this, "Blast", BlastCode, RoomDepth.Overlay + 2);
        AirLight.ShowIn(_light);
        AddChild(_light);
    }

    /// <summary>The room whose looks it has joined, as it came into it with its bomb; none while it is in none.</summary>
    private Room? _room;

    /// <summary>It joins the looks of the room it comes into with its bomb.</summary>
    public override void _EnterTree()
    {
        _room = Room.Of(this);
        _room?.JoinLook(this);
    }

    /// <summary>It leaves the room's looks as it goes out of the room with its bomb.</summary>
    public override void _ExitTree()
    {
        _room?.LeaveLook(this);
        _room = null;
    }

    /// <inheritdoc/>
    public int Rank => Engine.Looks.ILook.GamesOwn;

    /// <summary>It is shown whatever the display: with effects in depth switched off, its light is left, lighting the room as the oval burns.</summary>
    public bool IsShown => true;

    /// <summary>It gives no function in the place of another's.</summary>
    /// <param name="name">The function's name, as a mod's look would give it.</param>
    public Engine.Looks.LookFunction? Gives(string name) => null;

    /// <summary>A frame is about to be shown: what it shows is settled after.</summary>
    /// <param name="frame">The frame about to be shown, not used.</param>
    public void DrawLook(in Engine.Looks.LookFrame frame)
    {
    }

    /// <summary>The frame is settled: the picture drawn in, the ball of fire and its light are shown as the bomb's blast stands.</summary>
    /// <param name="shown">Whether the looks have it shown, not used: it goes by the bomb and the display.</param>
    public void SettleLook(bool shown)
    {
        PowerBomb bomb = GetParent<PowerBomb>();
        Room room = _room ?? throw new InvalidOperationException($"\"{Name}\" was settled in no room.");

        // With effects in depth switched off the bomb draws the cartridge's oval, and only the ball of fire's light is
        // left of this, lighting the room as the oval burns (#4639).
        bool inDepth = room.Session.Light.Shows(Look.InDepth);

        IReadOnlyList<int> ovals = bomb.ShownOvals, glows = bomb.ShownGlows;
        float full = ovals.Count == 0 ? 0 : ovals.Max();
        var reach = new Vector2(full, bomb.DownOf(full));
        int step = bomb.BlastShown;

        // Drawn in over the fuse's last updates, gathering pace; from the blast's first update on, the pinch is let go
        // from the bomb outward, held as it was beyond the release's ring.
        float run = step >= 0 && step <= WaveUpdates ? (float)step / WaveUpdates : -1;
        float pull = run >= 0 ? 1 : bomb.FuseLeft is > 0 and <= PullUpdates ? Mathf.Pow(1 - (float)bomb.FuseLeft / PullUpdates, 2) : 0;
        bool bending = inDepth && full > 0 && (pull > 0 || run >= 0);
        if (bending)
        {
            float waveAt = run >= 0 ? WaveReach * (1 - Mathf.Pow(1 - run, 2)) : -1;
            _bend.Show(reach * (WaveReach + 0.2f), ("radii", reach), ("pull", pull), ("wave_at", waveAt), ("wave_push", run >= 0 ? WavePush * (1 - run) : 0f));
        }

        // The ball of fire follows the cartridge's oval once its first quick sweep is done.
        float peak = glows.Count == 0 ? 0 : glows.Max(Brightness);
        bool burning = step >= 0 && step >= SweepEnd(ovals) && step < ovals.Count && ovals[step] > 0 && step < glows.Count && peak > 0;
        if (burning)
        {
            float bright = Brightness(glows[step]) / peak;
            var radii = new Vector2(ovals[step], bomb.DownOf(ovals[step]));
            if (inDepth)
                _blast.Show(radii * 1.2f, ("radii", radii), ("glow", 1.3f * bright), ("heat", 0.35f + 0.65f * bright), ("seed", Seed(bomb)));
            else
                _blast.Visible = false;
            // At the share every light is given (#4673); the blast drawn stands in for the cartridge's oval, and shows whatever it.
            // With SOFT FLASHES it rises and falls by a fifth of its strongest an update at most, going out as gradually.
            bool soft = room.Session.Light.SoftensFlashes;
            float energy = _steady.Energy(room.Session.Light, room.Session.PlayedUpdates, bright > 0.02f || !soft ? 3.2f * bright * room.Session.Light.Given : 0, 3.2f * room.Session.Light.Given);
            _light.Enabled = bright > 0.02f || (soft && energy > 0);
            _light.Energy = energy;
            _light.TextureScale = Math.Max(0.2f, radii.X / 110f);
        }
        else
        {
            PutOut(room);
        }

        HideUnshown(bend: !bending, blast: !burning);
    }

    /// <summary>Hides what is not shown now.</summary>
    /// <param name="bend">Whether the picture is not bent now, and so its part is hidden.</param>
    /// <param name="blast">Whether nothing burns now, and so the ball of fire is hidden.</param>
    private void HideUnshown(bool bend, bool blast)
    {
        if (bend)
            _bend.Visible = false;
        if (blast)
            _blast.Visible = false;

        _read.Visible = _bend.Visible;
    }

    /// <summary>
    /// Its light, with nothing burning, goes out: at once, or with SOFT FLASHES faded from where it stood by a fifth of its
    /// strongest an update.
    /// </summary>
    /// <param name="room">The room it lights.</param>
    private void PutOut(Room room)
    {
        float left = _light.Enabled ? _steady.Energy(room.Session.Light, room.Session.PlayedUpdates, 0, 3.2f * room.Session.Light.Given) : 0;
        if (left > 0)
        {
            _light.Energy = left;
            return;
        }

        _light.Enabled = false;
        _steady.Dark();
    }

    /// <summary>
    /// The step at which the cartridge's oval, done with its first quick sweep out, starts again from small: the first
    /// that is smaller than the one before it; none, the first step, where it only grows.
    /// </summary>
    /// <param name="ovals">How far across the oval reaches from the bomb at each step of the blast, in pixels.</param>
    private static int SweepEnd(IReadOnlyList<int> ovals)
    {
        for (int step = 1; step < ovals.Count; step++)
        {
            if (ovals[step] < ovals[step - 1])
                return step;
        }

        return 0;
    }

    /// <summary>How bright a glow of the cartridge's is: its brightest part, red, green or blue.</summary>
    /// <param name="glow">The glow's colour: its red, green and blue, a byte each, the red highest.</param>
    private static float Brightness(int glow) => Math.Max((glow >> 16) & 255, Math.Max((glow >> 8) & 255, glow & 255));

    /// <summary>Where the fire's noise starts for this bomb, by where it lies, so no two bombs burn alike.</summary>
    /// <param name="bomb">The bomb, by the whole pixels of its place in the room.</param>
    private static float Seed(PowerBomb bomb) => (bomb.Position.X.Whole * 0.37f + bomb.Position.Y.Whole * 0.11f) % 50f;

    /// <summary>An area about the bomb drawn by a shader of its own, at its own depth.</summary>
    private sealed partial class Area : Node2D
    {
        /// <summary>What it is drawn with.</summary>
        private readonly ShaderMaterial _look;

        /// <summary>How far it reaches each way from the bomb, in pixels, as last shown.</summary>
        private Vector2 _half;

        /// <summary>An area, put under its owner and hidden until it is first shown.</summary>
        /// <param name="owner">The explosion it is a part of.</param>
        /// <param name="name">What the node is named.</param>
        /// <param name="code">The source of the shader it is drawn with, compiled once for all bombs.</param>
        /// <param name="depth">The depth it is drawn at in the room.</param>
        public Area(Node owner, string name, string code, int depth)
        {
            Name = name;
            _look = new ShaderMaterial { Shader = KeptShaders.Of(code) };
            Material = _look;
            (ZIndex, ZAsRelative, Visible) = (depth, false, false);
            owner.AddChild(this);
        }

        /// <summary>Shows it reaching <paramref name="half"/> each way from the bomb, its shader told <paramref name="values"/>.</summary>
        /// <param name="half">How far it reaches across and down, in pixels.</param>
        /// <param name="values">Each uniform's name in the shader, and what it is to be.</param>
        public void Show(Vector2 half, params (string Name, Variant Value)[] values)
        {
            foreach ((string name, Variant value) in values)
                _look.SetShaderParameter(name, value);
            Visible = true;
            _half = half;
            QueueRedraw();
        }

        /// <summary>Draws all the area, for its shader to colour.</summary>
        public override void _Draw() => DrawRect(new Rect2(-_half, _half * 2), Colors.White);
    }
}
