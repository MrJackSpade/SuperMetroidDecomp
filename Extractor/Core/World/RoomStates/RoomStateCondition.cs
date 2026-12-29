using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.Core.World.RoomStates;

/// <summary>
/// One test a room's state choice makes before offering a state: a persistent event, a defeated boss of the
/// room's area, or the equipment Samus carries.
/// </summary>
internal abstract partial record RoomStateCondition
{
    /// <summary>Satisfied once <paramref name="storyEvent"/> has happened.</summary>
    /// <param name="storyEvent">An event the save file remembers.</param>
    internal static RoomStateCondition Event(StoryEvent storyEvent) => new EventSet(storyEvent);

    /// <summary>Satisfied once any boss of <paramref name="bosses"/> in the room's area is dead.</summary>
    /// <param name="bosses">One or more of an area's bosses; which boss each stands for depends on the area.</param>
    internal static RoomStateCondition BossDead(DefeatedBosses bosses) => new BossesDead(bosses);

    /// <summary>Satisfied while Samus carries power bombs.</summary>
    internal static RoomStateCondition PowerBombs { get; } = new PowerBombsCarried();

    /// <summary>Satisfied while Samus carries the morph ball and missiles.</summary>
    internal static RoomStateCondition MorphBallAndMissiles { get; } = new MorphBallAndMissilesCarried();

    /// <summary>A persistent event test.</summary>
    /// <param name="StoryEvent">The event that must have happened.</param>
    internal sealed partial record EventSet(StoryEvent StoryEvent) : RoomStateCondition
    {
    }

    /// <summary>A defeated-boss test against the room's area.</summary>
    /// <param name="Bosses">The bosses of which one dead is enough.</param>
    internal sealed partial record BossesDead(DefeatedBosses Bosses) : RoomStateCondition
    {
    }

    /// <summary>The power-bomb equipment test.</summary>
    internal sealed partial record PowerBombsCarried : RoomStateCondition
    {
    }

    /// <summary>The morph-ball-and-missiles equipment test.</summary>
    internal sealed partial record MorphBallAndMissilesCarried : RoomStateCondition
    {
    }
}
