using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.Tests;
using Engine.Values;
using Engine.World;

namespace Game.Tests;

/// <summary>Checks of the game's own pickups, shots and things of a room some of whose members a mod's code takes the place of (#5731).</summary>
public sealed class OverriddenThingChecks
{
    /// <summary>The room of a missile tank in the open, and the way into it.</summary>
    private const string TankRoom = "rooms/crateria/crateria_super.room", Entry = "DoorToClimbLower";

    /// <summary>A pickup whose data names code is moved by it on each of its turns, and otherwise lies as the game's own does.</summary>
    [Check]
    public void APickupDoesWhatAModsCodeGives()
    {
        using ModPlaying play = Playing(("pickups/small_energy.json", """{ "code": "code/thing.luau" }"""), ("code/thing.luau", """
            return { take_turn = function(self)
                local x, y = self:position()
                self:set_position(x + 2, y)
                self:base_take_turn()
            end }
            """));
        EnterTankRoom(play);
        PixelPosition at = play.Session.Player.Position + PixelOffset.FromWhole(60, -40);
        Pickup drop = play.PlacePickup("pickups/small_energy.json", at);
        int left = drop.UpdatesLeft;

        play.Until(_ => drop.UpdatesLeft <= left - 3);

        // Two pixels for each turn it took.
        Expect.Equal(at.X + Pixels.FromWhole(2 * (left - drop.UpdatesLeft)), drop.Position.X);
    }

    /// <summary>A shot whose data names a scene and code is of its scene's class, and does what its code gives.</summary>
    [Check]
    public void AShotKeepsItsSceneAndDoesWhatAModsCodeGives()
    {
        using ModPlaying play = Playing(("code/thing.luau", """
            return { take_turn = function(self)
                local x, y = self:position()
                self:set_position(x, y - 1)
            end }
            """));
        Room room = EnterTankRoom(play);
        var shot = ShotType.From(new ShotData { Damage = 1, Scene = "res://game/samus/missile.tscn", Code = "code/thing.luau" }, play.Session.Content);
        PixelPosition at = play.Session.Player.Position + PixelOffset.FromWhole(60, -40);
        Projectile fired = shot.Launch(at, new PixelVelocity(Pixels.FromWhole(3), Pixels.Zero), HitSide.Player, play.Session.Player, play.Session.Player);
        Expect.True(fired is Missile and IModded, $"it is a {fired.GetType().Name}");
        room.Spawn(fired);

        play.Until(_ => fired.Position.Y < at.Y - Pixels.FromWhole(2));

        // Its code is the whole of its turn: it goes straight up, and not across as it was fired.
        Expect.Equal(at.X, fired.Position.X);
    }

    /// <summary>A thing its data file names code for, and one the room alone names it for, do what the code gives, and keep what their room set.</summary>
    [Check]
    public void AThingOfTheRoomDoesWhatAModsCodeGives()
    {
        using ModPlaying play = Playing(
            (TankRoom, """{ "things": { "SuperMissileTank": { "code": "code/thing.luau" } } }"""),
            ("objects/save_station.json", """{ "code": "code/thing.luau" }"""),
            ("code/thing.luau", "return { on_step = function(self) self:set_position(100, 120) end }"));
        Room tanks = play.Enter(TankRoom, Entry);
        RoomObject tank = tanks.Objects.Single(static thing => thing.Name == "SuperMissileTank");
        Expect.True(tank is IModded, "the room's own code is its");
        Expect.Equal("crateria_super_exposed_super_missile_tank", tank.RememberedAs);
        play.Run(2);
        Expect.Equal(PixelPosition.FromWhole(100, 120), tank.Position);

        // One its data file names it for is made so wherever it is placed.
        Godot.Node station = play.Session.Content.MakeFrom("objects/save_station.json");
        Expect.True(station is IModded, $"the station is a {station.GetType().Name}");
        station.Free();
    }

    /// <summary>Puts Samus in the missile tank's room, clear of the door she came by, which holds the room while she stands in it.</summary>
    /// <param name="play">The game in play.</param>
    private static Room EnterTankRoom(ModPlaying play)
    {
        Room room = play.Enter(TankRoom, Entry);
        play.Session.Player.Position += PixelOffset.FromWhole(64, 0);
        return room;
    }

    /// <summary>The game begun anew with a mod of <paramref name="files"/>, in play.</summary>
    /// <param name="files">The mod's files, each by its path, with its text.</param>
    private static ModPlaying Playing(params (string Path, string Text)[] files)
    {
        var play = new ModPlaying(ModPlaying.NewGame, mods => MadeMod.Install(mods, files));
        play.Until(static session => session.RoomInPlay is not null);
        return play;
    }
}
