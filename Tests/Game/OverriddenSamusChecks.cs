using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Menus;

namespace Game.Tests;

/// <summary>Checks of Samus some of whose members a mod's code takes the place of (#5758).</summary>
public sealed class OverriddenSamusChecks
{
    /// <summary>The room she is put in, and one she goes on to.</summary>
    private const string First = "rooms/crateria/crateria_super.room", Second = "rooms/crateria/landing_site.room";

    /// <summary>
    /// Code of hers that has her jump twice as fast as the game's own says, counts the rooms she comes into in a field of its
    /// own, and has a shine she stores last ten updates: read as the game's own left it, and then set.
    /// </summary>
    private const string Code = """
        --!strict
        local Samus = {}
        function Samus.launch_speed(self, off_wall, form)
            return self:base_launch_speed(off_wall, form) * 2
        end
        function Samus.enter_room(self, room)
            self:base_enter_room(room)
            self.entered = (self.entered or 0) + 1
            room:record_fact(`entered_{self.entered}`)
        end
        function Samus.store_shine(self)
            self:base_store_shine()
            self:room():record_fact(`stored_{self:shine()}`)
            self:set_shine(10)
        end
        return Samus
        """;

    /// <summary>
    /// With code named in her data, she is made as the class it answers for, is Samus to the game all the same, and her code
    /// answers what it has a function for, calls the game's own, reads and sets a field of hers, and goes with her from room to room.
    /// </summary>
    [Check]
    public void SamusTakesWhatAModsCodeGives()
    {
        using ModPlaying play = Playing(mods => MadeMod.Install(mods,
            (InstalledMods.ManifestFile, InstalledMods.MadeManifest("samus_code", "samus_code").Serialize()), ("samus/samus.json", """{ "code": "code/samus.luau" }"""), ("code/samus.luau", Code)));
        Room room = play.Enter(First, "DoorToClimbLower");
        var samus = (Samus)room.Player;
        Expect.True(samus is IModded, "she is made as the class her code answers for");
        Expect.Equal(Pixels.FromNumber(samus.MediumBelow(Engine.Actors.Player.Jumping).JumpSpeed) * 2, samus.LaunchSpeed(offWall: false, Engine.Actors.Player.Jumping), "the speed a jump starts with");

        samus.StoreShine();
        Expect.True(play.Session.Progress.Has($"stored_{samus.Values.StoredShineUpdates}"), "the field is read as the game's own left it");

        // The first is lost once her way into the room has played out; the second is counted from when it is stored.
        play.Until(_ => !samus.HasStoredShine);
        samus.StoreShine();
        int lasted = 0;
        for (; samus.HasStoredShine; lasted++)
            play.Step();
        Expect.Equal(10, lasted, "and the shine lasts the updates the code set");

        int entered = Enumerable.Range(1, 99).Last(count => play.Session.Progress.Has($"entered_{count}"));
        play.Enter(Second, "AtGunship");
        Expect.True(play.Session.Progress.Has($"entered_{entered + 1}"), $"her code keeps its count from room to room, {entered} before");
    }

    /// <summary>
    /// A mod's one file of code for her goes by the mod's own options as the player has them, and as they are switched while she
    /// is played; one the mod has not is an error of the code.
    /// </summary>
    [Check]
    public void HerCodeGoesByTheOptionsOfItsMod()
    {
        using ModPlaying play = Playing(static mods => MadeMod.Install(mods,
            (InstalledMods.ManifestFile, """{ "id": "opted", "name": "opted", "options": [{ "id": "high", "name": "high", "on": true }, { "id": "higher", "name": "higher", "on": false }] }"""),
            ("options/high/x.txt", "x"), ("options/higher/x.txt", "x"), ("samus/samus.json", """{ "code": "code/samus.luau" }"""), ("code/samus.luau", """
                local Samus = {}
                function Samus.launch_speed(self, off_wall, form)
                    if form == "crawling" then
                        return option("none") and 0 or 0
                    end
                    return self:base_launch_speed(off_wall, form) * (option("high") and 2 or 1) * (option("higher") and 3 or 1)
                end
                return Samus
                """)));
        var samus = (Samus)play.Enter(First, "DoorToClimbLower").Player;
        Pixels plain = Pixels.FromNumber(samus.MediumBelow(Engine.Actors.Player.Jumping).JumpSpeed);
        Expect.Equal(plain * 2, samus.LaunchSpeed(offWall: false, Engine.Actors.Player.Jumping), "the one on");
        play.Session.Mods.SwitchOption("opted", "higher", on: true);
        // Both, once the other is switched on: taken up on the next update she is played.
        play.Until(_ => samus.LaunchSpeed(offWall: false, Engine.Actors.Player.Jumping) == plain * 6);
        play.Session.Mods.SwitchOption("opted", "high", on: false);
        // The other alone: taken up on the next update she is played.
        play.Until(_ => samus.LaunchSpeed(offWall: false, Engine.Actors.Player.Jumping) == plain * 3);
        string? wrong = null;
        try
        {
            samus.LaunchSpeed(offWall: false, Engine.Actors.Player.Crawling);
        }
        catch (Exception exception)
        {
            wrong = exception.ToString();
        }

        Expect.True(wrong?.Contains("The mod has no option \"none\"", StringComparison.Ordinal) == true, $"told {wrong}");
    }

    /// <summary>A new game begun with what <paramref name="installs"/> installs laid, once she is in its room.</summary>
    /// <param name="installs">Adds the mods to the store.</param>
    private static ModPlaying Playing(Action<InstalledMods> installs)
    {
        var play = new ModPlaying(ModPlaying.NewGame, installs);
        play.Until(static session => session.RoomInPlay is not null);
        return play;
    }
}
