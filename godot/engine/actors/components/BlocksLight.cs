using Engine.Collision;
using Engine.Shared;
using Godot;

namespace Engine.Actors.Components;

/// <summary>
/// A thing light does not pass (the experiment of #3999), as a closed door does: an occluder over one of its colliders,
/// casting the room's shadows as the terrain's solid tiles do, while that collider is enabled; none while it is not, as
/// when the door has opened. It stands where its thing stands. One a glow makes for itself (<see cref="OwnGlowMask"/>,
/// <see cref="SurfaceEmission.BlockedBy"/>) stops that glow's light alone. Presentation alone: nothing of play reads it.
/// </summary>
public partial class BlocksLight : LightOccluder2D
{
    /// <summary>
    /// The occluder mask it casts for: every light of the room stops at it (each lists it among the occluders it takes
    /// shadows from) but its own thing's glow, which lies within it and would light nothing but the door itself.
    /// </summary>
    public const int Mask = 8;

    /// <summary>
    /// The occluder mask of what stops a glow's own light alone (<see cref="SurfaceEmission.BlockedBy"/>): Spore Spawn's
    /// shells, about the lights in his mouth (#4401), which no other light stops at.
    /// </summary>
    public const int OwnGlowMask = 256;

    /// <summary>The group every one is in while it is in play, so the air's bake finds what stops its lights (#4715).</summary>
    public static readonly StringName Group = "blocks_light";

    public BlocksLight() => OccluderLightMask = Mask;

    /// <inheritdoc/>
    public override void _EnterTree() => AddToGroup(Group);

    /// <summary>The collider whose rectangle blocks the light, from the thing.</summary>
    [Export]
    public NodePath Blocking { get; set; } = "../Solid";

    private Collider? _of;

    /// <summary>The rectangle it blocks light over, in its thing's pixels.</summary>
    internal PixelRect Covers => (_of ?? throw new InvalidOperationException($"\"{Name}\" blocks light over no collider yet.")).Rect;
    private PixelRect _shaped;

    /// <inheritdoc/>
    public override void _Ready() => _of = GetNode<Collider>(Blocking);

    /// <summary>The room it is in: the nearest above it; none before its thing has joined one.</summary>
    private World.Room? FindRoom()
    {
        for (Node? node = GetParent(); node is not null; node = node.GetParent())
        {
            if (node is World.Room room)
                return room;
        }

        return null;
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_of is not { } collider)
            return;
        Visible = collider.Enabled && (FindRoom()?.Session.Light.Shows(World.Look.Lighting) ?? true);
        PixelRect rect = collider.Rect;
        if (Occluder is not null && rect == _shaped)
            return;
        _shaped = rect;
        using var polygon = new OccluderPolygon2D
        {
            Polygon = [new(rect.Left, rect.Top), new(rect.Right, rect.Top), new(rect.Right, rect.Bottom), new(rect.Left, rect.Bottom)],
            // Wound with the solid on the right, as the rock's outline is, and casting only on its far side as the rock's
            // does: the light falls on the thing itself and stops behind it.
            CullMode = World.TerrainShadows.FarSide,
        };
        Occluder = polygon;
    }
}
