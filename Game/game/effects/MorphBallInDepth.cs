using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game.Effects;

/// <summary>
/// The Morph Ball lying in the room as a 3D model (#3999), in place of its item's pictures, which are
/// made clear and go on being read by everything of play as before. Its pictures show a ball within a ball: a shell,
/// its rim white (or yellow) about a dark blue band and a black ring, round a core of pink (or yellow) with a bright
/// glint, the two looks taking turns as the item's timeline steps. Here the shell is a sphere seen through, its edge
/// going from the band's blue to the rim's colour and its inside black, and the core a shining sphere within it, lit
/// from above and to the left so the glint stands on it; each takes its colours from whichever look the item shows
/// now. It is drawn at the window's size where the item's picture lies, at its depth, and takes the room's light and
/// dark as the picture would; and it shines strongly over that (the owner's, #4382), drawn again on itself brought back up
/// to its own colours whatever the dark, but never past them, and throws a light about it in its core's colour. With
/// effects in depth switched off the item's pictures show and the light alone is left, thrown from them (#4638).
/// Every item carries one (game/objects/item/item.tscn), and it is the Morph Ball's alone, wherever a world lays it: on
/// an item of any other type it leaves at once, that item's pictures shown as they are (#4935).
/// Presentation alone: nothing of play reads it.
/// </summary>
/// <remarks>
/// It is one of the game's own looks (#5311), a part of its item as a vent's steam is of its vent: it joins the room's looks
/// as it comes into the room with its item and leaves them as it goes, and is settled by them once a frame shown. On the
/// first frame it knows its item to be the Morph Ball, the model is made through the room's looks: a mod's look takes its
/// place by <c>load_morph_ball_in_depth</c>, handed the item as a look sees a thing of the room, and the item's own pictures
/// then show, nothing of the model made, its light neither; a look that calls <c>draw_base()</c> has it made too.
/// </remarks>
public partial class MorphBallInDepth : Node2D, Engine.Looks.IDrawnLook
{
    /// <summary>The name a look takes its place by, after <c>load_</c>.</summary>
    public const string LookName = "morph_ball_in_depth";

    /// <summary>
    /// Its looks' uniforms, each named once: a name given as text is made a new name each time it is set, an
    /// object the collector must finalize.
    /// </summary>
    private static readonly StringName BandUniform = "band";

    /// <summary>The uniform of the shell's colour at its edge.</summary>
    private static readonly StringName RimUniform = "rim";

    /// <summary>The colours of one of the item's two looks: its shell's rim, its shell's band, and its core.</summary>
    /// <param name="Rim">The shell's colour at its edge.</param>
    /// <param name="Band">The shell's colour just within its rim.</param>
    /// <param name="Core">The core's colour, and that of the light it throws.</param>
    private sealed record Look(Color Rim, Color Band, Color Core);

    /// <summary>
    /// The item's looks, each by the name a form shows it by (<see cref="InDepthFormData.BallLook"/>), as the data has them
    /// (<see cref="InDepthMorphBallData.Looks"/>): of "primary" the rim white and the core pink, of "alternate" the rim and
    /// the core yellow. Read as the model is first asked for.
    /// </summary>
    private Dictionary<string, Look> _looks = [];

    /// <summary>What the data says is drawn for each form a timeline's step names (<see cref="InDepthData.Forms"/>), read with the looks.</summary>
    private Dictionary<string, InDepthFormData> _forms = [];

    /// <summary>The shell's radius, and the core's, in pixels of the game, as the pictures draw them.</summary>
    private const float ShellRadius = 7.5f, CoreRadius = 4.6f;

    /// <summary>The shell's shader: clear seen straight on, its band and rim toward its edge, and black within.</summary>
    private const string ShellShader = """
        shader_type spatial;
        render_mode unshaded, cull_disabled, depth_draw_always;
        uniform vec3 band : source_color;
        uniform vec3 rim : source_color;
        void fragment() {
            if (!FRONT_FACING) {
                // Its inside, seen past the core: the black ring.
                ALBEDO = vec3(0.0);
                ALPHA = 1.0;
            } else {
                // Seen straight on it is clear, and toward its edge the band's blue and then the rim's colour.
                float edge = 1.0 - abs(dot(NORMAL, VIEW));
                // As the pictures draw it: the band from some five and a half pixels out, the rim from some six and a half.
                ALBEDO = mix(band, rim, smoothstep(0.45, 0.58, edge));
                ALPHA = smoothstep(0.24, 0.34, edge);
            }
        }
        """;

    /// <summary>
    /// The core: shaded as Godot shades a standard material of roughness 0.2 and full specular, its light worked out here,
    /// from where and as strong as the scene's is (the key light and the light about it, below), never by Godot's lighting,
    /// whose shader the drivers of some cards crash compiling (#4960, #5886).
    /// </summary>
    private const string CoreUnlitCode = """
        shader_type spatial;
        render_mode unshaded;
        uniform vec3 colour : source_color;
        """ + WorkedOutLight.Code + """
        void fragment() {
            ALBEDO = worked_out_light(colour, vec3(0.0), normalize(NORMAL), VIEW, vec3(-0.526541, 0.573576, 0.627507), 1.1, 0.55, 0.2, 1.0, 0.0, 0.0, true);
        }
        """;

    /// <summary>The uniform of the core's colour, where its light is worked out by the shader.</summary>
    private static readonly StringName ColourUniform = "colour";

    /// <summary>
    /// Its shining: the ball drawn again over itself and added on, as much of each pixel's colour as the world's dark
    /// takes from it, so it shows at its own colours however dark the room, and never past them (#4382).
    /// </summary>
    private const string ShineCode = """
        shader_type canvas_item;
        render_mode blend_add, unshaded;
        uniform float shining = 1.0;
        void fragment() {
            vec4 seen = texture(TEXTURE, UV);
            COLOR = vec4(seen.rgb * max(1.0 - 1.0 / shining, 0.0), seen.a);
        }
        """;

    /// <summary>The uniform of how many times brighter the ball must be drawn to show its own colours in the dark: 1 where there is none.</summary>
    private static readonly StringName ShiningUniform = "shining";

    /// <summary>How strongly its light falls, at the usual darkness.</summary>
    private const float Strength = 1.6f;

    /// <summary>The model: its 3D scene, what shows it in the room, and its light. Made for the Morph Ball alone, once the item is known to be it.</summary>
    private sealed class Model
    {
        /// <summary>The 3D scene the ball is drawn in, a world of its own, as large in pixels as the ball is on the window.</summary>
        public readonly SubViewport Scene = new()
        {
            Name = "Scene", OwnWorld3D = true, TransparentBg = true, Msaa3D = Viewport.Msaa.Msaa4X, Size = new Vector2I(16, 16),
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
        };

        /// <summary>
        /// What sees the ball straight on, with no perspective, and the light all about it, which lights nothing, every look
        /// of the scene being unshaded: it is the light <see cref="CoreUnlitCode"/> works out.
        /// </summary>
        public readonly Camera3D Camera = new()
        {
            Name = "Camera", Projection = Camera3D.ProjectionType.Orthogonal, Size = 16, Near = 1, Far = 100, Position = new Vector3(0, 0, 50),
            Environment = new Godot.Environment
            {
                BackgroundMode = Godot.Environment.BGMode.ClearColor,
                AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 0.55f,
            },
        };

        /// <summary>The shell's look.</summary>
        public readonly ShaderMaterial Shell = new() { Shader = KeptShaders.Of(ShellShader) };

        /// <summary>The core's look.</summary>
        public readonly ShaderMaterial Core = new() { Shader = KeptShaders.Of(CoreUnlitCode) };

        /// <summary>The ball as the scene draws it, shown where the item's picture lies.</summary>
        public readonly Sprite2D Shown = new() { Name = "Shown" };

        /// <summary>How its shining is drawn.</summary>
        public readonly ShaderMaterial ShineLook = new() { Shader = KeptShaders.Of(ShineCode) };

        /// <summary>Its shining: the ball again, laid over itself and added on.</summary>
        public readonly Sprite2D Shine = new() { Name = "Shine" };

        /// <summary>The light it throws about it, in its core's colour: strong, reaching some three tiles.</summary>
        public readonly PointLight2D Light = new()
        {
            Name = "Light", Texture = LightPictures.Round, TextureScale = 0.35f, Energy = Strength, Height = 60,
            ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf5,
        };

        /// <summary>The model, built and put under its owner.</summary>
        /// <param name="owner">The ball in depth it is the model of.</param>
        public Model(Node2D owner)
        {
            Scene.AddChild(Camera);
            // A light from above and to the left, which lights nothing, every look of the scene being unshaded: it is the light
            // CoreUnlitCode works out, so the core shows its roundness and its glint. It stays, as the scene the shaders are
            // drawn in before play has one (ShaderSetup): without a directional light the renderer compiles every shader
            // again, unshaded ones too, and play would compile what the setup did not (#5886).
            Scene.AddChild(new DirectionalLight3D { Name = "Key", Rotation = new Vector3(Mathf.DegToRad(-35), Mathf.DegToRad(-40), 0), LightEnergy = 1.1f });
            Scene.AddChild(new MeshInstance3D
            {
                Name = "Core", Mesh = new SphereMesh { Radius = CoreRadius, Height = CoreRadius * 2, RadialSegments = 32, Rings = 16 }, MaterialOverride = Core,
            });
            Scene.AddChild(new MeshInstance3D
            {
                Name = "Shell", Mesh = new SphereMesh { Radius = ShellRadius, Height = ShellRadius * 2, RadialSegments = 32, Rings = 16 }, MaterialOverride = Shell,
            });
            owner.AddChild(Scene);
            Camera.Current = true;
            Shown.Texture = Scene.GetTexture();
            owner.AddChild(Shown);
            Shine.Texture = Scene.GetTexture();
            Shine.Material = ShineLook;
            owner.AddChild(Shine);
            GlowLight.Throw(Light);
            owner.AddChild(Light);
        }
    }

    /// <summary>The model, once the item is known to be the Morph Ball and no look took its place.</summary>
    private Model? _model;

    /// <summary>Whether the game's own model was made, as the item was first known to be the Morph Ball: false where a look took its place; none before.</summary>
    private bool? _isGames;

    /// <summary>The room whose looks it has joined, as it came into it with its item; none while it is in none.</summary>
    private Room? _room;

    /// <summary>It joins the looks of the room it comes into with its item.</summary>
    public override void _EnterTree()
    {
        _room = Room.Of(this);
        _room?.JoinLook(this);
    }

    /// <summary>It leaves the room's looks as it goes out of the room with its item.</summary>
    public override void _ExitTree()
    {
        _room?.LeaveLook(this);
        _room = null;
    }

    /// <inheritdoc/>
    public int Rank => Engine.Looks.ILook.GamesOwn;

    /// <summary>It is shown whatever the display: with effects in depth switched off, the model's light is left, thrown from the item's picture.</summary>
    public bool IsShown => true;

    /// <summary>It gives no function in the place of another's.</summary>
    /// <param name="name">The function's name, as a mod's look would give it.</param>
    public Engine.Looks.LookFunction? Gives(string name) => null;

    /// <summary>A frame is about to be shown: what it shows is settled after.</summary>
    /// <param name="frame">The frame about to be shown, not used.</param>
    public void DrawLook(in Engine.Looks.LookFrame frame)
    {
    }

    /// <summary>The frame is settled: the model, its shining and its light are shown as the item's picture is, or the picture itself.</summary>
    /// <param name="shown">Whether the looks have it shown, not used: it goes by the item's picture and the display.</param>
    public void SettleLook(bool shown)
    {
        if (GetParent().GetChildren().OfType<ActorVisual>().FirstOrDefault() is not { } visual || _room is not { } room)
        {
            Hide3D();
            return;
        }

        // The item has its pictures, so it has read its type: on any but the Morph Ball the model has nothing to show.
        if (GetParent<Item>().Type.GrantsEquipment != Data.Equipment.MorphBall)
        {
            QueueFree();
            return;
        }

        // Known to be the Morph Ball, the model is made through the room's looks, once; where a look took its place, the
        // item's own pictures show.
        if (_isGames is null)
        {
            _isGames = false;
            InDepthData told = room.Content.Data<InDepthData>(ShotsInDepth.DataFile);
            _forms = told.Forms;
            _looks = told.MorphBall.Looks.ToDictionary(static look => look.Key,
                static look => new Look(Color.FromHtml(look.Value.Rim), Color.FromHtml(look.Value.Band), Color.FromHtml(look.Value.Core)));
            room.LoadLook(LookName, this, static ball => new Engine.Looks.SeenObject(ball.GetParent<Item>()), static ball => (ball._isGames, ball._model) = (true, new Model(ball)));
            if (_isGames is false)
                visual.Modulate = Colors.White;
        }

        if (_model is not { } model)
            return;

        // With effects in depth switched off, the ball's own picture shows, and only the model's light is left of
        // this, thrown about it from its picture as from the model (#4638).
        bool inDepth = room.Light.Shows(Engine.World.Look.InDepth);
        visual.Modulate = inDepth ? new Color(1, 1, 1, 0) : Colors.White;
        if (!visual.IsVisibleInTree() || visual.ShownPicture is null)
        {
            Hide3D();
            return;
        }

        // Which of its two looks it shows is what the step its item's timeline shows names, by its form.
        if (_forms.GetValueOrDefault(visual.Form)?.BallLook is not { } shownAs || !_looks.TryGetValue(shownAs, out Look? look))
            throw new InvalidOperationException($"The Morph Ball's picture \"{visual.Picture}\", of the form \"{visual.Form}\", is neither of its two looks.");
        if (!inDepth)
        {
            model.Shown.Visible = false;
            model.Shine.Visible = false;
            Throw(model, room, visual.Position + visual.ShownMiddle, look);
            return;
        }

        model.Shell.SetShaderParameter(BandUniform, look.Band);
        model.Shell.SetShaderParameter(RimUniform, look.Rim);
        model.Core.SetShaderParameter(ColourUniform, look.Core);

        // Drawn at the window's size: as many of the window's pixels to each of the game's as the display shows.
        PixelRect view = room.Shown.RectOf(room.Camera);
        float each = Math.Max(1f, (float)GamePicture.PixelsAround(this).Y / view.Height);
        int across = Mathf.CeilToInt(ShellRadius * 2 * each);
        if (model.Scene.Size.X != across)
            model.Scene.Size = new Vector2I(across, across);
        model.Camera.Size = ShellRadius * 2;
        model.Shown.Visible = true;
        model.Shown.Position = visual.Position + visual.ShownMiddle;
        model.Shown.Scale = new Vector2(ShellRadius * 2 / across, ShellRadius * 2 / across);
        (model.Shown.ZIndex, model.Shown.ZAsRelative) = (visual.ZIndex, visual.ZAsRelative);
        // Its shining and its light: the shining lies over it at its depth; the light stands at its middle, its core's colour.
        model.Shine.Visible = true;
        (model.Shine.Position, model.Shine.Scale, model.Shine.ZIndex, model.Shine.ZAsRelative) = (model.Shown.Position, model.Shown.Scale, model.Shown.ZIndex, model.Shown.ZAsRelative);
        model.ShineLook.SetShaderParameter(ShiningUniform, room.Light.Shining.R);
        Throw(model, room, model.Shown.Position, look);
    }

    /// <summary>Throws its light from <paramref name="middle"/> in its core's colour, while the room is lit.</summary>
    /// <param name="model">The model whose light it is.</param>
    /// <param name="room">The room, whose lights say whether and how strongly it shines.</param>
    /// <param name="middle">The ball's middle, about the item's own place, in pixels.</param>
    /// <param name="look">The look the item shows now.</param>
    private static void Throw(Model model, Room room, Vector2 middle, Look look)
    {
        model.Light.Enabled = room.Light.Shows(Engine.World.Look.Lighting);
        // At the share every light is given (#4673).
        model.Light.Energy = Strength * room.Light.Given;
        model.Light.Position = middle;
        model.Light.Color = look.Core;
    }

    /// <summary>Shows nothing of the ball in depth: not the ball, its shining nor its light.</summary>
    private void Hide3D()
    {
        if (_model is not { } model)
            return;
        model.Shown.Visible = false;
        model.Shine.Visible = false;
        model.Light.Enabled = false;
    }
}
