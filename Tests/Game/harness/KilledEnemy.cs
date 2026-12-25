using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Godot;

namespace Game.Tests;

/// <summary>An enemy killed for a check: what it left, and what it showed as it died, as a look sees it.</summary>
/// <param name="Remains">The remains it left in the room.</param>
/// <param name="Visual">The one picture the remains show, clear where a look draws the death instead.</param>
/// <param name="Pictures">What it showed just before the hit that killed it, one for each of its pictures seen.</param>
internal sealed record KilledEnemy(Remains Remains, ActorVisual Visual, IReadOnlyList<SeenPicture> Pictures)
{
    /// <summary>
    /// Puts an enemy in the open air above Samus, held still, lets the looks see it for a few updates, and kills it with a
    /// missile going right that she launched.
    /// </summary>
    /// <param name="play">The game being played, Samus standing with open air above her.</param>
    /// <param name="file">The enemy's data file, by its path among the assets.</param>
    /// <param name="told">Whether to play the update the looks are told of the death in, and draw a frame; false leaves the game at the hit.</param>
    /// <param name="look">Which of the enemy's looks it wears; empty for its usual one.</param>
    /// <param name="frozen">Whether it is frozen just before the hit.</param>
    /// <param name="dropsMissiles">Whether its drop is made certain to be missiles, for which she is given room; false leaves it to its own table.</param>
    public static KilledEnemy By(PlayedGame play, string file, bool told = true, string look = "", bool frozen = false, bool dropsMissiles = false)
    {
        Room room = play.Room;
        Enemy enemy = play.PlaceEnemy(file, play.AboveSamus(), look);
        enemy.HoldOff(100_000);
        play.Frames(3);
        if (frozen)
            enemy.BeginStatus(Enemy.Frozen, 400);
        if (dropsMissiles)
        {
            play.Session.Player.Inventory.SetCapacity("missiles", 10);
            typeof(Enemy).GetField("_drops", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                .SetValue(enemy, DropTable.From(new Engine.Values.DropTableData { Major = new() { ["pickups/missile.json"] = 1 } }));
        }

        SeenPicture[] pictures = [.. enemy.Visuals.Select(visual => SeenPicture.Of(visual, room)).OfType<SeenPicture>()];
        Expect.True(pictures.Length > 0, $"{file} shows a picture");
        Collider part = EntityNode.ColliderOf(enemy, ColliderRole.Hurtbox) ?? throw new CheckFailedException($"{file} has nowhere to be hurt");
        var missile = new Hit(100_000, HitSide.Player, new HitKind("missile")) { Direction = PixelOffset.FromWhole(4, 0), Source = play.Session.Player };
        Expect.Equal(HitResult.Destroyed, enemy.TakeHit(missile, part));
        Remains remains = room.GetChildren().OfType<Remains>().Last();
        if (told)
            play.Frames(1);
        return new KilledEnemy(remains, remains.GetChildren().OfType<ActorVisual>().Single(), pictures);
    }
}
