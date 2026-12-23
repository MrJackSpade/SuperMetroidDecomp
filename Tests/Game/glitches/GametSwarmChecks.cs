using Engine.Collision;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Enemies;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>Checks of the Gamets' swarms, each placed in its room's file as its leader alone (#5495).</summary>
public sealed class GametSwarmChecks
{
    /// <summary>
    /// In every room with a swarm its five are there from the start, in one pipe, where the five stood when the room's file
    /// gave each: straight after the leader in the order of the enemies' turns, of the room's children (which is that they
    /// are drawn in) and of what overlaps the pipe.
    /// </summary>
    [Check]
    public void TheFiveStandStraightAfterTheirLeader()
    {
        foreach ((string name, string entry, string enemies) in new[]
                 {
                     ("acid_snakes_tunnel", "ToCrocomireSpeedway", "Gamet Gamet2 Gamet3 Gamet4 Gamet5 Dragon Dragon2"),
                     ("bat_cave", "ToBubbleMountain", "Gamet Gamet2 Gamet3 Gamet4 Gamet5 Skree Skree2 Skree3"),
                     ("grapple_tutorial3", "ToGrappleTutorial2", "Gamet Gamet2 Gamet3 Gamet4 Gamet5 Puyo Puyo2 Puyo3 Puyo4 Puyo5"),
                     ("post_crocomire_farming", "ToCrocomire", "Gamet Gamet2 Gamet3 Gamet4 Gamet5 GrappleRipper SuspensorPlatform"),
                     ("post_crocomire_missile", "ToPostCrocomireShaft", "Metaree Metaree2 Gamet Gamet2 Gamet3 Gamet4 Gamet5"),
                     ("purple_farming", "ToPurpleShaft", "Gamet Gamet2 Gamet3 Gamet4 Gamet5"),
                     ("upper_norfair_farming", "ToBubbleMountain", "Fune Gamet Gamet2 Gamet3 Gamet4 Gamet5"),
                 })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            Room room = play.Enter($"rooms/norfair/{name}.room", entry);
            const string five = "Gamet Gamet2 Gamet3 Gamet4 Gamet5";
            Expect.Equal(enemies, string.Join(' ', room.Enemies.Select(enemy => enemy.Name)), $"{name}: the enemies' turns");
            Expect.Equal(enemies, string.Join(' ', room.GetChildren().OfType<Engine.Actors.Enemy>().Select(enemy => enemy.Name)), $"{name}: the enemies among the room's children");
            Gamet[] swarm = [.. room.Enemies.OfType<Gamet>()];
            Expect.True(swarm.All(member => member.Position == swarm[0].Position && member.Speed == swarm[0].Speed && member.Group == swarm[0].Group && member.AlwaysActive),
                $"{name}: the five are in one pipe, as fast as one another, in one group and active wherever the view is");
            Expect.Equal(five, string.Join(' ', room.Collision.Overlapping(swarm[0].GetNode<Collider>("Hurtbox").RoomRect, ColliderRole.Hurtbox)
                .Select(hurtbox => hurtbox.CollisionOwner).OfType<Gamet>().Select(member => member.Name)), $"{name}: what overlaps the pipe");
        }
    }

    /// <summary>A leader killed comes back in its place, first of its five, and makes no others.</summary>
    [Check]
    public void ALeaderThatComesBackMakesNoOthers() => OneKilledComesBackInItsPlace(0);

    /// <summary>Each of the four a leader makes comes back, once killed, in the pipe and in its own place among the five.</summary>
    [Check]
    public void EachOfTheOthersComesBackInThePipe()
    {
        for (int place = 1; place < 5; place++)
            OneKilledComesBackInItsPlace(place);
    }

    /// <summary>
    /// Kills one of a swarm and waits until it is back, which is once its death has played, its drop has run out and the pause
    /// of a spent drop is over. Samus wears the Varia Suit: the room's heat would kill her before that.
    /// </summary>
    /// <param name="place">Which of the five is killed, the leader being the first, counted from none.</param>
    private static void OneKilledComesBackInItsPlace(int place)
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/norfair/purple_farming.room", "ToPurpleShaft");
        play.Session.Player.Inventory.Grant(Equipment.VariaSuit);
        Gamet[] Swarm() => [.. room.Enemies.OfType<Gamet>().Where(member => !member.IsDead)];
        Gamet[] before = Swarm();
        Gamet killed = before[place];
        PixelPosition pipe = killed.Position;
        (string group, double speed) = (killed.Group, killed.Speed);
        killed.TakeHit(new Hit(100_000, HitSide.Player, new HitKind(HitKinds.PowerBomb)), killed.GetNode<Collider>("Hurtbox"));
        Expect.Equal(4, Swarm().Length, $"how many are left with number {place} killed");
        play.Until(_ => Swarm().Length >= before.Length);
        play.Run(2);
        Gamet[] after = Swarm();
        Expect.Equal(before.Length, after.Length, $"how many there are once number {place} has come back");
        Expect.True(after[place] != killed && after.Where((_, at) => at != place).SequenceEqual(before.Where((_, at) => at != place)),
            $"number {place} has come back in its place among the five, and the others are those there were");
        Expect.True(after[place].Position == pipe && after[place].Group == group && after[place].Speed == speed,
            $"number {place} has come back in the pipe, in the group and as fast as it was");
    }
}
