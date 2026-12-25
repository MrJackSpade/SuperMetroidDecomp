using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A shutter that grows out of the wall, a section at a time, until it is four sections long. It waits for a set
/// time or for Samus to come near, and then grows up or down. It is solid, and one growing upward lifts Samus when
/// she stands on it; it pushes no one out of its way, up or down.
/// </summary>
/// <remarks>
/// Its timeline is "idle", which shows the whole shutter: while it grows, the middle of that picture is shown, as long
/// as it has grown.
/// </remarks>
[ModOverridable]
public partial class GrowingShutter : Enemy
{
    /// <inheritdoc/>
    public override GrowingShutterValues Values => (GrowingShutterValues)base.Values;

    /// <inheritdoc/>
    protected override GrowingShutterValues NewValues() => new();

    /// <summary>How many updates pass before it grows; zero when it waits for Samus instead.</summary>
    [Export]
    public virtual int WaitUpdates { get; set; }

    /// <summary>How near Samus must come, in pixels across, for one that waits for her.</summary>
    [Export]
    public virtual int WaitsForSamusWithin { get; set; }

    /// <summary>Whether it grows upward, not downward.</summary>
    [Export]
    public virtual bool GrowsUp { get; set; }

    /// <summary>How fast it grows, in pixels an update.</summary>
    [Export]
    public virtual double GrowthSpeed { get; set; } = 1;

    /// <summary>How many sections it grows, one after another.</summary>
    private const int Sections = 4;

    /// <summary>How long each section is, how far each starts from the one before, and how far back it sits while the next is still to come, in pixels.</summary>
    private const int SectionLength = 16, SectionSpacing = 8, Inset = 7;

    /// <summary>Whether it has been set off; it stays so once it is full grown.</summary>
    private bool _growing;

    /// <summary>For one that waits a set time: the updates left before it grows.</summary>
    private int _timer;

    /// <summary>The height in the room it was placed at, in pixels, which how far each section comes out is measured from.</summary>
    private int _home;

    /// <summary>The section coming out, counted from nought; as many as there are once it is full grown.</summary>
    private int _section;

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part) => HitResult.Absorbed;

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        // It hurts nothing.
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        (_growing, _timer, _home, _section) = (false, WaitUpdates + 1, Position.Y.Whole, 0);
        Play("idle");
        ShowSection();
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (!_growing)
        {
            bool due = WaitsForSamusWithin > 0
                ? Math.Abs(Room.Player.Position.X.Whole - Position.X.Whole) < WaitsForSamusWithin
                : --_timer <= 0;
            if (!due)
                return;
            _growing = true;
            if (Room.IsInView(Position.X.Whole, Position.Y.Whole))
                Sound(Values.ActivationSound);
            return;
        }

        if (_section >= Sections)
            return;
        int way = GrowsUp ? -1 : 1;
        int before = Position.Y.Whole;
        Position += new PixelOffset(Pixels.Zero, Pixels.FromNumber(GrowthSpeed * way));
        int target = _home + (_section * SectionSpacing + SectionLength) * way;
        bool reached = GrowsUp ? Position.Y.Whole <= target : Position.Y.Whole > target;
        if (reached)
        {
            // The section is out: it settles, a little back while there is more to come, and the next begins.
            bool last = _section + 1 >= Sections;
            Position = new PixelPosition(Position.X, Pixels.FromWhole(last ? target : target - Inset * way));
            _section++;
            if (!last)
                ShowSection();
        }

        // Growing up, it takes whoever stands on it, as it now stands, up by the whole pixels it rose. Growing down
        // it moves no one.
        int risen = Position.Y.Whole - before;
        if (GrowsUp && risen < 0 && IsRiddenByPlayer(Riding.FeetAbove))
            ShiftPlayer(PixelOffset.FromWhole(0, risen));
    }

    /// <summary>Shows as much of it as has grown, the middle of its picture, and makes it as tall as that.</summary>
    protected virtual void ShowSection()
    {
        // It reaches as far above its place as below it, and its whole picture lies about that place too.
        const int whole = Sections * SectionLength;
        int reach = 8 * (_section + 1);
        int hidden = whole / 2 - reach;
        Visual?.ShowRows(hidden == 0 ? null : [.. Enumerable.Range(0, whole).Select(row => row >= hidden && row < whole - hidden ? row : (int?)null)]);
        foreach (Collider part in GetChildren().OfType<Collider>())
        {
            PixelRect rect = part.Rect;
            part.Rect = new PixelRect(rect.Left, -reach, rect.Width, reach * 2);
        }
    }
}
