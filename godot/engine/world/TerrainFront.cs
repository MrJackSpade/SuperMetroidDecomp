using Godot;

namespace Engine.World;

/// <summary>
/// The part of a room's tiles that lies in front of the things standing in the room: grass she walks behind, the near
/// side of a pipe. Its terrain makes it, keeps it at its own depth (<see cref="RoomDepth.TilesInFront"/>) and draws
/// it; it shows the terrain's changes of colour with it. A terrain has two: that of its solid tiles, whose faces take
/// the room's lights as all rock does (the experiment of #3999), and that of its open ones, the grass and weed she
/// passes behind, which is nearer than every light in the room and takes none.
/// </summary>
[Tool]
public partial class TerrainFront : Node2D
{
    /// <summary>The terrain whose tiles' front parts it shows.</summary>
    internal Terrain? Of { get; set; }

    /// <summary>Whether it shows the front parts of the solid tiles, or of the open ones.</summary>
    internal bool OfSolid { get; init; }

    /// <inheritdoc/>
    public override void _Draw() => Of?.DrawFront(this, OfSolid);
}
