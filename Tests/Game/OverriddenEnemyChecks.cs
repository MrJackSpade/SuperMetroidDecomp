using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Enemies;
using Game.Menus;

namespace Game.Tests;

/// <summary>Checks of an enemy of the game's own some of whose members a mod's code takes the place of (#5731).</summary>
public sealed class OverriddenEnemyChecks
{
    /// <summary>The room of the Boyons, whose file gives each its own settings.</summary>
    private const string BoyonRoom = "rooms/crateria/crateria_super.room";

    /// <summary>
    /// Code that makes a Boyon fall twice as fast by its curve, goes on as the game's own does for the rest, and tells what it
    /// finds: on its first turn the step its bounce starts at and the height its room gave it, as its speed, which a Boyon has no use for.
    /// </summary>
    private const string Code = """
        --!strict
        local Boyon = {}
        function Boyon.speed_at(self, step)
            return self:base_speed_at(step) * 2
        end
        function Boyon.behave(self)
            local first = self:doing() == "finding_baseline"
            self:base_behave()
            if first then
                assert(self:doing() == "resting", "the game's own ran")
                self:set_velocity(self:step(), self:jump_height())
                self:set_step(3)
                assert(self:step() == 3, "a field is set")
                self:set_step(self:baseline())
            end
        end
        return Boyon
        """;

    /// <summary>
    /// With code named over the game's Boyon alone, every Boyon a room places is still a Boyon with its room's settings, and its
    /// code answers what it has a function for, calls the game's own, and reads and sets what is the Boyon's alone.
    /// </summary>
    [Check]
    public void ABoyonOfTheGamesTakesWhatAModsCodeGives()
    {
        using ModPlaying play = Playing(mods => Install(mods, "boyon", Code));
        Room room = play.Enter(BoyonRoom, Entry);
        Boyon boyon = room.Enemies.OfType<Boyon>().First();
        Expect.True(boyon is IModded, "it is made as the class its code answers for");
        Expect.Equal((8, 64, 32), (boyon.SpeedMultiplier, boyon.JumpHeight, boyon.Reach));

        // It lies out of view of the way in.
        boyon.AlwaysActive = true;
        play.Until(_ => boyon.Velocity.Y == Pixels.FromWhole(64));

        // Its curve's speeds summed, twice over, until they reach the height.
        Pixels fallen = Pixels.Zero;
        int steps = 0;
        for (; fallen < Pixels.FromWhole(64); steps++)
            fallen += Pixels.FromParts(0, (steps < 23 ? steps * (steps + 1) / 2 : 255) * 256) * 8 * 2;
        Expect.Equal(Pixels.FromWhole(steps), boyon.Velocity.X);
    }

    /// <summary>With no code named, a Boyon is made as the game's own class and nothing else.</summary>
    [Check]
    public void ABoyonNoCodeIsNamedForIsTheGamesOwn()
    {
        using ModPlaying play = Playing(static _ => { });
        Room room = play.Enter(BoyonRoom, Entry);
        Expect.True(room.Enemies.OfType<Boyon>().All(static boyon => boyon.GetType() == typeof(Boyon)), "each is a plain Boyon");
    }

    /// <summary>What a fly keeps to itself is what its code reads and sets by the name, though the class of every enemy has a field called the same.</summary>
    [Check]
    public void AFlysOwnRestIsItsCodes()
    {
        using ModPlaying play = Playing(static mods => MadeMod.Install(mods, (InstalledMods.ManifestFile, InstalledMods.MadeManifest("fly", "fly").Serialize()), ("enemies/mellow.json", """{ "code": "code/fly.luau" }"""), ("code/fly.luau", """
            return { on_enter_room = function(self)
                self:base_on_enter_room()
                self:set_rest(7)
                self:set_velocity(self:rest(), 0)
            end }
            """)));
        Room room = play.Enter(BoyonRoom, Entry);
        Enemy fly = play.Session.Content.MakeEnemy("enemies/mellow.json");
        room.Spawn(fly);
        Expect.Equal(Pixels.FromWhole(7), fly.Velocity.X);
    }

    /// <summary>Of two mods that name code for one enemy, the one laid over the other is the whole of its code: what only the other gives is not run.</summary>
    [Check]
    public void TheModLaidOverTheOtherGivesAllTheCode()
    {
        using ModPlaying play = Playing(static mods =>
        {
            // The first of the player's mods is laid over the rest.
            Install(mods, "over", "return { behave = function(self) self:base_behave() self:set_velocity(2, 2) end }");
            Install(mods, "beneath", "return { behave = function(self) self:set_velocity(1, 1) end, speed_at = function() error(\"the mod beneath ran\") end }");
        });
        Room room = play.Enter(BoyonRoom, Entry);
        Boyon boyon = room.Enemies.OfType<Boyon>().First();
        // It lies out of view of the way in.
        boyon.AlwaysActive = true;
        play.Until(_ => boyon.Velocity.X != Pixels.Zero);
        Expect.Equal(Pixels.FromWhole(2), boyon.Velocity.X);
    }

    /// <summary>The way into the Boyons' room.</summary>
    private const string Entry = "DoorToClimbLower";

    /// <summary>The game begun anew with what <paramref name="installs"/> installs, in play.</summary>
    /// <param name="installs">Installs the check's mods, the first laid over the rest.</param>
    private static ModPlaying Playing(Action<InstalledMods> installs)
    {
        var play = new ModPlaying(ModPlaying.NewGame, installs);
        play.Until(static session => session.RoomInPlay is not null);
        return play;
    }

    /// <summary>Installs a mod whose code, <paramref name="code"/>, is the game's Boyon's.</summary>
    /// <param name="mods">The store it is added to.</param>
    /// <param name="id">The mod's name.</param>
    /// <param name="code">The Luau.</param>
    private static void Install(InstalledMods mods, string id, string code) => MadeMod.Install(mods,
        (InstalledMods.ManifestFile, InstalledMods.MadeManifest(id, id).Serialize()), ("enemies/boyon.json", $$"""{ "code": "code/{{id}}.luau" }"""), ($"code/{id}.luau", code));
}
