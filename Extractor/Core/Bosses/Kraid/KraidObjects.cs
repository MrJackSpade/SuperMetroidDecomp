using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Bosses.Kraid;

/// <summary>Chooses the room objects Kraid's sinking steps spawn.</summary>
public static partial class KraidObjects
{
    /// <summary>Returns the platform mutation paired with a sinking-schedule step.</summary>
    /// <param name="step">The point of his sinking reached, each of which takes away one of the six blocks of the two platforms.</param>
    public static RoomObjectSpawnRequest<KraidRoomMutation> ForSinkStep(KraidSinkStep step) =>
        KraidObjectDefinitions.SinkMutations[step];
}
