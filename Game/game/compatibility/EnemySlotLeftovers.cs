using Engine.Actors;
using Engine.Core;
using Engine.Shared;
using Engine.World;

namespace Game.Compatibility;

/// <summary>
/// What each of the cartridge's places for what the enemies launch and leave held as the last room was left, for the
/// next room's first holder of each to start from: nothing, as a game begins.
/// </summary>
public sealed class EnemySlotLeftovers : ISessionService
{
    /// <summary>What each place held, by its number; fewer than the places where nothing has been left yet.</summary>
    public IReadOnlyList<SlotLeftover> Left { get; set; } = [];

    /// <inheritdoc/>
    public void BeginAgain() => Left = [];
}
