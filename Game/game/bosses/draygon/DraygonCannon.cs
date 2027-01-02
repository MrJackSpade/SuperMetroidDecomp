using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// One of the cannons in the walls of Draygon's chamber. Behind its shield only what its data lets through harms it:
/// a few missiles, or one super missile. Draygon has it fire at Samus. Broken, it spits sparks: it hurts to touch,
/// and a grapple beam takes hold of it and drains her for as long as she holds on, which is Draygon's undoing.
/// </summary>
/// <remarks>
/// It plays "shield", "hit_flash", whose cue "shield" puts its shield back, and "sparks". Their pictures are drawn as
/// it faces left, and are turned over where it faces right. Broken, its two blocks become the spikes they
/// are on the cartridge, by the room's patch it names (<see cref="BrokenPatch"/>), which what it tells lays as it breaks
/// (<see cref="ToldAsItBreaks"/>), or as its room is set up where it is broken from the start: they hurt whoever a move of theirs
/// brings up against them, as spikes do, and no one who only lies beside them. Its data gives under
/// "picture_offsets" where the corner of its pictures lies from its place, as they are shown, when it faces "left" and
/// when it faces "right". Its shot is "shot".
/// <para>The housing it is set in, the wall about it and the cannon itself, is a part of its own, "Housing": it shows
/// "housing_left" or "housing_right", and broken "broken_housing_left" or "broken_housing_right". It lies at the depth of
/// the room's tiles and shakes with them, where the shield shakes as an enemy does.</para>
/// </remarks>
[ModOverridable]
public partial class DraygonCannon : Enemy, ILatchable, Rooms.IShownAtRest
{
    /// <inheritdoc/>
    public override DraygonCannonValues Values => (DraygonCannonValues)base.Values;

    /// <inheritdoc/>
    protected override DraygonCannonValues NewValues() => new();

    // It is two blocks of the room on the cartridge, and its solid stands as part of the room: a shot's hit lands
    // on it by the squares the shot's edge reached, and a shot is stopped by it only as blocks stop one, when
    // every square its edge reached does, so a beam grazing its column from the open side flies on.

    /// <summary>Which of the chamber's cannons it is, as Draygon's data names the cannon of each of its turns.</summary>
    [Export]
    public virtual string Which { get; set; } = "";

    /// <summary>Whether it is already broken when Samus arrives.</summary>
    [Export]
    public virtual bool StartsBroken { get; set; }

    /// <summary>The room's patch that makes its two blocks the spikes they are once it is broken.</summary>
    [Export]
    public virtual string BrokenPatch { get; set; } = "";

    /// <summary>What is told "break" as it breaks, or as its room is set up where it is broken from the start: what makes its two blocks the spikes they then are.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldAsItBreaks { get; set; } = [];

    /// <summary>How far the corner of its pictures lies from its place as they are shown, in pixels, for each way it faces.</summary>
    private readonly Dictionary<Facing, Vector2I> _pictureOffsets = [];

    /// <summary>Whether Samus's grapple holds it, which drains her while it does.</summary>
    private bool _latched;

    /// <summary>The part that is the housing it is set in, and the name of the visual that shows it.</summary>
    private const string HousingPart = "Housing";

    /// <summary>What shows its housing; none before it is in a room.</summary>
    private ActorVisual? _housing;

    /// <summary>Its housing is the room's rock, and glows no more than the rock does: its shield alone is given the faint glow, as it enters.</summary>
    protected override bool GlowsFaintly => false;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _pictureOffsets.Clear();
        _pictureOffsets[Facing.Left] = new Vector2I(Values.PictureOffsets.Left.X, Values.PictureOffsets.Left.Y);
        _pictureOffsets[Facing.Right] = new Vector2I(Values.PictureOffsets.Right.X, Values.PictureOffsets.Right.Y);
    }

    /// <summary>Whether it is broken.</summary>
    public virtual bool IsBroken { get; private set; }

    /// <summary>Whether the grapple beam can take hold of it now: once it is broken and its wires are bare.</summary>
    public virtual bool CanBeLatched => IsBroken;

    /// <summary>Whether the line that holds it took hold of the lower of its two blocks.</summary>
    private bool _latchedLower;

    /// <summary>
    /// Broken, it is two spike blocks, one above the other, and a line holds at the middle of whichever of the two
    /// its end reached, as the cartridge's line holds a block.
    /// </summary>
    public virtual PixelPosition LatchPoint
    {
        get
        {
            int block = Room.Terrain.TileSize;
            return PixelPosition.FromWhole(Position.X.Whole + block / 2, Position.Y.Whole + block / 2 + (_latchedLower ? block : 0));
        }
    }

    /// <summary>Called as the grapple beam takes hold of it.</summary>
    /// <param name="at">Where in the room the beam's end is.</param>
    public virtual void Latched(PixelPosition at) =>
        (_latched, _latchedLower) = (true, at.Y.Whole >= Position.Y.Whole + Room.Terrain.TileSize);

    /// <summary>Called as the grapple beam lets go of it.</summary>
    public virtual void Unlatched() => _latched = false;

    /// <inheritdoc/>
    public override bool IsHitBy(HitSide side) => !IsBroken && base.IsHitBy(side);

    /// <summary>Fires at Samus a shot that appears at <paramref name="from"/>, if it is whole.</summary>
    /// <param name="from">Where in the room the shot appears, which its aim at her is taken from too.</param>
    public virtual void FireAtSamusFrom(PixelPosition from)
    {
        if (IsBroken)
            return;

        // Aimed and split along its aim as the cartridge does, at a whole number of pixels an update.
        int aim = CartridgeAngles.AimAngle(Target.X.Whole - from.X.Whole, Target.Y.Whole - from.Y.Whole);
        Pixels speed = Shot("shot").Speed;
        if (speed.Fraction != 0)
            throw new InvalidOperationException($"The Draygon cannon's shot speed {speed} is not a whole number of pixels.");
        Fire("shot", from, CartridgeAngles.VelocityAlong(aim, speed.Whole));
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        if (Visual is { } visual)
            SurfaceEmission.AddFaintTo(visual, Room.Definition.EnemyGlow);

        _housing = GetNode<ActorVisual>(HousingPart);
        if (StartsBroken)
        {
            // Broken as its room is set up, what it tells lays its patch then, as when a shot breaks it.
            Break();
            this.Tell(ToldAsItBreaks, "break");
        }
        else
        {
            Play("shield", restart: true);
            ShowHousing("housing");
        }

        if (Visual is { } shown)
            FaceOutOfTheWall(shown);
    }

    /// <summary>
    /// Has its pictures, drawn as it faces left and all of one size, reach out of the wall to the side it faces: where it
    /// faces right they are turned over about its place (#5549), and lie before that where the turn brings them to the
    /// place its data gives.
    /// </summary>
    /// <param name="visual">What shows them, showing one.</param>
    protected virtual void FaceOutOfTheWall(ActorVisual visual) =>
        (visual.Turned, visual.PictureOffset) = OutOfTheWall(Facing, (Vector2I)visual.ShownPicture!.GetSize());

    /// <summary>How its pictures are turned as it faces a way, and where their corner then lies from its place (<see cref="FaceOutOfTheWall"/>).</summary>
    /// <param name="facing">The way it faces.</param>
    /// <param name="size">The size of its pictures, all of one size.</param>
    /// <returns>The turn, and the corner.</returns>
    protected virtual (PictureTurn Turn, Vector2I Offset) OutOfTheWall(Facing facing, Vector2I size)
    {
        PictureTurn turn = facing == Facing.Right ? PictureTurn.FlipX : PictureTurn.None;
        // Turning over undoes itself.
        return (turn, PictureTurns.About(turn, new Rect2I(_pictureOffsets[facing], size)).Position);
    }

    /// <summary>What it shows as its room is entered, before anything in it has played: its housing, and its shield or, broken from the start, its sparks, facing out of its wall.</summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>The pictures, the first beneath the others.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        ActorVisual visual = GetNode<ActorVisual>("Visual");
        TimelineStep shown = Timelines.Get(StartsBroken ? "sparks" : "shield").Steps[0];
        (visual.Turned, visual.PictureOffset) = OutOfTheWall(StartsFacing, (Vector2I)content.LoadPicture(shown.Picture).GetSize());
        TimelineStep housing = Timelines.Get($"{(StartsBroken ? "broken_housing" : "housing")}_{StartsFacing.Word()}").Steps[0];
        return [Rooms.RestPicture.Of(content, GetNode<ActorVisual>(HousingPart), housing), Rooms.RestPicture.Of(content, visual, shown)];
    }

    /// <summary>The patches of its room's tiles it lays as its room is entered: its broken patch, where it starts broken.</summary>
    /// <param name="content">The library its definition is read from, which it needs nothing of.</param>
    /// <returns>The patches' names.</returns>
    public virtual IReadOnlyList<string> PatchesAtRest(ContentLibrary content) => StartsBroken ? [BrokenPatch] : [];

    /// <summary>
    /// Keeps its housing with the room's rock as it is drawn: a shake throws the rock one way and shows an enemy shaken
    /// another (<see cref="Enemy.ShakeFor"/>), and the housing takes the rock's throw and none of the cannon's own.
    /// </summary>
    /// <param name="delta">The time since it was last drawn, which is not read.</param>
    public override void _Process(double delta)
    {
        if (_housing is { } housing)
            housing.Position = Room.Terrain.Thrown + Position.ToDisplay() - ((Node2D)this).Position;
    }

    /// <summary>Shows its housing by the timeline of a name for the way it faces.</summary>
    /// <param name="timeline">The timeline's name, without the way it faces.</param>
    protected virtual void ShowHousing(string timeline)
    {
        PlayPart(HousingPart, $"{timeline}_{Facing.Word()}");
        ShowPart(HousingPart);
    }

    /// <inheritdoc/>
    protected override void OnHurt(Hit hit, Collider part) => Play("hit_flash", restart: true);

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        Break();
        this.Tell(ToldAsItBreaks, "break");
        return false;
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue != "shield")
            base.OnCue(cue);
        else if (!IsBroken)
            Play("shield", restart: true);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (_latched)
            Room.Player.AddOngoingDamage("draygon_cannon", Values.GrappleDrain);
    }

    /// <summary>Breaks it: its shield is gone for good and it spits sparks. Its blocks become spikes straight after, by its patch.</summary>
    protected virtual void Break()
    {
        IsBroken = true;
        Play("sparks", restart: true);
        ShowHousing("broken_housing");
    }
}
