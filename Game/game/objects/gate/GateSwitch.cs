using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game.Objects;

/// <summary>
/// The switch of a downward gate, which the gate lays beside itself (<see cref="Gate.Lays"/>): a barrier that never opens
/// and tells its gate each time the right shot lands. What sets it off, and the sound of a shot it turns away, are its
/// data's to say for each colour, and for each side where they differ (<see cref="GateSwitchValues.Colours"/>).
/// </summary>
/// <remarks>
/// It stands at its gate's own place. Its data has its boxes, and a timeline for each colour by the colour's name, as they
/// are for one on the gate's left; on the right both are turned over about the middle of the gate's column, where its
/// visual stands. It looks the same however often it is struck.
/// </remarks>
[ModOverridable]
public partial class GateSwitch : Barrier, Rooms.IShownAtRest
{
    /// <summary>Its colour.</summary>
    [Export]
    public virtual Gate.Colour Colour { get; set; } = Gate.Colour.Blue;

    /// <summary>The side of its gate it is on.</summary>
    [Export]
    public virtual Facing Side { get; set; } = Facing.Left;

    /// <summary>The colour's name in its data.</summary>
    protected virtual string ColourName => Colour.ToString().ToLowerInvariant();

    /// <inheritdoc/>
    public override GateSwitchValues Values => (GateSwitchValues)base.Values;

    /// <inheritdoc/>
    protected override GateSwitchValues NewValues() => new();

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        if (!Values.Colours.TryGetValue(ColourName, out GateSwitchColourData? colour))
            throw new ContentException(DataFile, $"says nothing of a switch that is {ColourName} (\"colours\").");
        DamagedBy = new Dictionary<string, int>(Side == Facing.Right && colour.DamagedByOnRight is { } onRight ? onRight : colour.DamagedBy);
        RefusedSound = colour.RefusedSound;

        if (Side != Facing.Right)
            return;
        int middle = (int)GetNode<ActorVisual>("Visual").Position.X;
        foreach (Collider collider in EntityNode.CollidersOf(this))
        {
            PixelRect onLeft = collider.Rect;
            collider.Rect = new PixelRect(2 * middle - onLeft.Right, onLeft.Top, onLeft.Width, onLeft.Height);
        }
    }

    /// <summary>What it shows as its room is entered: its colour's look, turned to its side of the gate.</summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>The picture.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        ActorVisual visual = GetNode<ActorVisual>("Visual");
        visual.Turned = Side == Facing.Right ? PictureTurn.FlipX : PictureTurn.None;
        return [Rooms.RestPicture.Of(content, visual, TimelineSet.From(DataFile, Values.Timelines).Get(ColourName).Steps[0])];
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        GetNode<ActorVisual>("Visual").Turned = Side == Facing.Right ? PictureTurn.FlipX : PictureTurn.None;
        base.OnEnterRoom();
        ShowLook(TimelineSet.From(DataFile, Values.Timelines).Get(ColourName));
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        base.OnStep();
        StepLookWithNoCues();
    }
}
