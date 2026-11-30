using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A pipe from above Mother Brain's tank, let go as her seeming death brings the tank down: one of her shots, as the
/// cartridge's is. It falls itself through everything, faster each update, and ends in its smoke at the floor it
/// falls to. Its touch knocks Samus back for no damage, and it goes on.
/// </summary>
public partial class MotherBrainCeilingPipe : Projectile, IHasValues
{
    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    /// <summary>The downward speed it gains each update, as a number of pixels.</summary>
    [Export, DataValue("gravity")]
    public double Gravity { get; set; } = 0.0234375;

    /// <summary>How far down the room it ends, in pixels.</summary>
    [Export, DataValue("floor")]
    public int Floor { get; set; } = 208;

    private Pixels _fall;

    /// <inheritdoc/>
    public void ReadValues(DataNode data)
    {
    }

    /// <inheritdoc/>
    public override void _ValidateProperty(Godot.Collections.Dictionary property) => DataValues.Validate(this, property);

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        DataValues.Fill(this, room.Content);

        // It moves itself, faster each update, from rest.
        Velocity = PixelVelocity.Zero;
        _fall = Pixels.Zero;
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        _fall += Pixels.FromNumber(Gravity);
        Position += new PixelOffset(Pixels.Zero, _fall);
        if (Position.Y.Whole >= Floor)
            End(room);
    }
}
