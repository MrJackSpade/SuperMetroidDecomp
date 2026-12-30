using Engine.Content;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// The scenes it draws in, one for each depth, each drawn only while it holds something seen.
/// </content>
public partial class ShotsInDepth
{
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
            Shown.SelfModulate = room.Light.Shining;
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
    /// For each depth an enemy or a pickup drawn in the scene stands at, a scene drawn at that depth, made the first
    /// time one stands there: a rinka in front of the room's tiles, as its picture is, over the pipe it comes out of.
    /// </summary>
    private readonly Dictionary<int, Layer> _standingLayers = [];

    /// <summary>The scene drawn at the depth a thing stands at, made and laid over the display the first time.</summary>
    /// <param name="frame">The frame being settled, whose room and display a new scene covers.</param>
    /// <param name="depth">The depth the thing is drawn at.</param>
    private Layer StandingAt(Settling frame, int depth)
    {
        if (!_standingLayers.TryGetValue(depth, out Layer? layer))
        {
            _standingLayers[depth] = layer = new Layer(this, $"Standing{depth}");
            layer.Shown.ZIndex = depth;
            layer.Cover(frame.Room, frame.View, frame.Window);
        }

        return layer;
    }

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
}
