using Engine.Actors.Components;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The flames of a swooper's tail (<see cref="Swooper"/>), a thing of the room in their own right as the cartridge
/// has them: placed right after their swooper, they take their turn among the enemies after it, and only within the
/// window enemies take their turns in, by where the flames themselves last stood. On a turn they draw a random
/// number nothing uses and then go to their swooper: unseen while it shows no flames, and otherwise put as far below
/// it as it says, playing the flames it says. Out of the window they stay where they were and draw nothing, though
/// their swooper flies on. Nothing hits them and they touch nothing.
/// </summary>
/// <remarks>
/// Under a frozen swooper they are unseen and stay where they were, and are not frozen themselves: they go on
/// taking their turns within the window and drawing their number on each, as the cartridge's flames copy their
/// swooper's freeze time and nothing else of its being frozen. They have no data of their own: their pictures are
/// their swooper's, the timelines "flames_down" and "flames_up" of its data file, drawn at the offset its own are.
/// </remarks>
public partial class SwooperFlames : RoomObject
{
    /// <summary>The swooper they are the flames of.</summary>
    [Export]
    public NodePath Leader { get; set; } = new();

    private Swooper? _swooper;
    private TimelinePlayer? _playing;
    private string _playingName = "";

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _swooper = GetNodeOrNull<Swooper>(Leader)
            ?? throw new InvalidOperationException($"The flames \"{Name}\" name no swooper they are the flames of.");

        // They are a second of their swooper's kind in the room, and as wide.
        TurnHalfWidth = _swooper.BodyHalfWidth;
        (_playing, _playingName) = (null, "");
        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>())
        {
            visual.PictureOffset = _swooper.PictureOffset;
            visual.SetShown(false);
        }
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        Swooper swooper = _swooper ?? throw new InvalidOperationException($"The flames \"{Name}\" are in no room.");
        Room.Session.Random.Next();
        if (swooper.IsDead)
        {
            Room.Remove(this);
            return;
        }

        if (swooper.IsFrozen || swooper.FlamesShown is not { } flames)
        {
            Show(false);
            return;
        }

        if (_playing is null || _playingName != flames)
            (_playing, _playingName) = (new TimelinePlayer(swooper.Timelines.Get(flames)), flames);
        _playing.Step();
        Position = PixelPosition.FromWhole(swooper.Position.X.Whole, swooper.Position.Y.Whole + swooper.FlamesBelow);
        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>())
        {
            visual.SetShown(true);
            visual.Show(_playing.Shown);
        }
    }

    private void Show(bool shown)
    {
        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>())
            visual.SetShown(shown);
    }
}
