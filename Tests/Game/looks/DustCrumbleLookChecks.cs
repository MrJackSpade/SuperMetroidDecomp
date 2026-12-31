using Engine.Tests;
using Engine.World;
using Game.Effects;

namespace Game.Tests.Looks;

/// <summary>
/// The enemies a power bomb kills crumbling to dust (<see cref="DustCrumble"/>), a look of the game's own made through the
/// room's looks as each dies (#5311): made with no mod on, never made where a mod's look takes its place by
/// <c>load_dust_crumble</c>, and made where its function calls <c>draw_base()</c>; and the dust falling from each of its
/// pictures, made through them too: the game's own with no look, and none where a look takes its place by
/// <c>load_crumble_dust</c>, which is told the piece it falls from as the game's crumbling has it; and <see cref="ShotsInDepth"/> leaves the death of one
/// crumbling unseen.
/// </summary>
public sealed class DustCrumbleLookChecks
{
    /// <summary>A shaft of Mellas, whose blast of a power bomb laid at its door kills some.</summary>
    private const string Room = "rooms/crateria/flyway.room";

    /// <summary>The door she comes into it by, beside which the bomb is laid.</summary>
    private const string Entry = "ToParlor";

    /// <summary>The updates the bomb is waited on for its blast to kill.</summary>
    private const int Waited = 400;

    /// <summary>With no mod on, at least one crumbling to dust is made in the room by the blast's end.</summary>
    [Check]
    public void WithNoModAnEnemyThePowerBombKillsCrumbles()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Expect.True(CrumblingAfterTheBlast(play) > 0, "an enemy it kills crumbles to dust");
    }

    /// <summary>Where a mod's look gives <c>load_dust_crumble</c> and does nothing in it, none is made.</summary>
    [Check]
    public void AModsLoadDustCrumbleKeepsEveryCrumblingFromBeingMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_dust_crumble = function(self, crumble) end }"));
        Expect.Equal(0, CrumblingAfterTheBlast(play));
    }

    /// <summary>Where that function calls <c>draw_base()</c> they are made as with no mod, and it is handed the enemy, whose definition it can ask.</summary>
    [Check]
    public void AModsLoadDustCrumbleThatCallsDrawBaseHasEachMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            return { load_dust_crumble = function(self, enemy)
                if enemy:definition() == nil then error("the enemy has no definition") end
                self:draw_base()
            end }
            """));
        Expect.True(CrumblingAfterTheBlast(play) > 0, "the game's crumbling is made, the next one down");
    }

    /// <summary>
    /// Has her lay a power bomb at the shaft's door and plays until its blast is over, drawing a frame after each update, and
    /// answers how many crumblings to dust were made in the room.
    /// </summary>
    /// <param name="play">The game, just begun, with the check's mods on.</param>
    private static int CrumblingAfterTheBlast(ModPlaying play)
    {
        Room room = play.Enter(Room, Entry);
        Game.Assists.TesterAssists.GrantEquipment(play.Session);
        play.Run(2);
        var samus = (Game.Samus)play.Session.Player;
        Game.PowerBomb bomb = Game.Tests.Glitches.Captures.LayPowerBomb(samus, samus.Position);
        var made = new HashSet<DustCrumble>();
        for (int update = 0; update < Waited && room.Projectiles.Contains(bomb); update++)
        {
            play.Session.Step(Engine.Input.GameInput.None);
            play.Session.DrawLooks();
            Expect.True(play.Session.Mode is not Game.Menus.IModFailureScreen, "play does not stop at a failure of the look");
            made.UnionWith(room.GetChildren().OfType<DustCrumble>());
        }

        Expect.False(room.Projectiles.Contains(bomb), "the bomb's blast is over");
        return made.Count;
    }
}
