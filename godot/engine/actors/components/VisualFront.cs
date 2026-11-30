using Godot;

namespace Engine.Actors.Components;

/// <summary>
/// The part of a visual's picture that lies in front of the things standing in a room: a picture made from the
/// room's blocks has that part beside it, as a tile's has. Its visual makes it, keeps it at the depth of the tiles'
/// own such part (<see cref="World.RoomDepth.TilesInFront"/>) and draws it; it lies, turns and changes colour with
/// the visual, and is lit about its outline only.
/// </summary>
[Tool]
public partial class VisualFront : Node2D
{
    /// <summary>The visual whose picture's front part it draws.</summary>
    internal ActorVisual? Of { get; set; }

    /// <summary>
    /// In front of the room's things it is nearer than every light in the room: it takes none itself and is lit about
    /// its outline only (<see cref="World.EdgeLight"/>), unless its thing gives off its own light.
    /// </summary>
    public VisualFront() => LightMask = 0;

    private World.EdgeLight? _edges;

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (Godot.Engine.IsEditorHint() || Of is not { } visual)
            return;
        if (_edges is null)
        {
            _edges = new World.EdgeLight { Name = "Edges", Draws = on => visual.DrawFront(on), RedrawsEveryUpdate = true };
            AddChild(_edges, forceReadableName: false, InternalMode.Back);
        }

        _edges.Visible = !visual.GivesOwnLight;
    }

    /// <inheritdoc/>
    public override void _Draw() => Of?.DrawFront(this);
}
