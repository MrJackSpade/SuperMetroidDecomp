using Engine.World.Effects;
using Engine.Configuration;
using Engine.Tests;
using Engine.World;
using Game.Effects;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The game's own rain, a look of the game's own in the one look system (#5311): what it draws with no mod on, and how a mod's
/// look takes its place by name, or has it made under its own.
/// </summary>
public sealed class ParticleRainLookChecks
{
    /// <summary>The landing site, where rain always falls at the beginning of the game.</summary>
    private const string Room = "rooms/crateria/landing_site.room";

    /// <summary>Where in <see cref="Room"/> Samus begins: at her gunship, out in the open.</summary>
    private const string Entry = "AtGunship";

    /// <summary>
    /// With no mod the rain and the far rain behind the room are shown, the rain after the arrival's trigger among the room's
    /// children; with the 3D effects off both are hidden, while the rain goes on as the cartridge's pictures.
    /// </summary>
    [Check]
    public void WithNoModTheRainAndTheFarRainFallWhereTheRoomPlacesItAndNotWithThe3DEffectsOff()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Run(1);
        play.Session.DrawLooks();
        (ParticleRain rain, Node2D distant) = RainOf(room);
        Expect.True(rain.IsShown && rain.IsActive, "the rain falls, as it always does at the beginning");
        Expect.True(distant.Visible, "and the far rain behind the room with it");

        // Where the room's file gives it among its things: after the trigger of the arrival.
        string order = string.Join(" ", room.GetChildren().Select(child => child.Name.ToString()).Where(name => name is "Arriving" or "Rain"));
        Expect.Equal("Arriving Rain", order);

        new PlayerChoices(play.Session.Configuration).Effects3D = false;
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
        Expect.False(rain.IsShown, "with the 3D effects off, the rain's look is not shown");
        Expect.False(distant.Visible, "nor the far rain");
        Expect.True(rain.IsActive, "but the cartridge's rain pictures fall, as the cartridge rains at the beginning");
    }

    /// <summary>Over 60 updates and frames with nothing changed, Godot never reports either rain shown or hidden, and both stay shown.</summary>
    [Check]
    public void WithNoModAndNothingChangingTheFarRainIsShownOnceAndNeverAgain()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Run(1);
        play.Session.DrawLooks();
        (ParticleRain rain, Node2D distant) = RainOf(room);
        int changes = 0;
        void Changed() => changes++;
        rain.VisibilityChanged += Changed;
        distant.VisibilityChanged += Changed;
        for (int frame = 0; frame < 60; frame++)
        {
            play.Run(1);
            play.Session.DrawLooks();
        }

        rain.VisibilityChanged -= Changed;
        distant.VisibilityChanged -= Changed;
        Expect.Equal(0, changes);
        Expect.True(rain.Visible && distant.Visible, "the rain and the far rain are shown, as on the first frame");
    }

    /// <summary>
    /// A mod's empty <c>load_particle_rain</c> leaves the room without the game's rain; one that calls <c>draw_base()</c> has it
    /// made and shown, the far rain with it.
    /// </summary>
    [Check]
    public void AModsLoadParticleRainTakesTheRainsPlaceWhichIsNeverMadeAndDrawBaseMakesIt()
    {
        using (var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_particle_rain = function(self, thing) end }")))
        {
            Room room = play.Enter(Room, Entry);
            play.Session.DrawLooks();
            Expect.True(room.GetNodeOrNull("Rain") is null, "the game's rain is not made");
        }

        using var based = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_particle_rain = function(self, thing) self:draw_base() end }"));
        Room again = based.Enter(Room, Entry);
        based.Run(1);
        based.Session.DrawLooks();
        (ParticleRain rain, Node2D distant) = RainOf(again);
        Expect.True(rain.IsShown && distant.Visible, "draw_base has the game's rain made in its place, and it falls");
    }

    /// <summary>With the example mod on, whose mist gives <c>load_particle_rain</c>, the game's rain is not made. The mist itself is not looked for.</summary>
    [Check]
    public void TheExampleModsMistStillTakesTheRainsPlace()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("example"));
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        Expect.True(room.GetNodeOrNull("Rain") is null, "the game's rain is not made, as the example's mist gives load_particle_rain");
    }

    /// <summary>What the gunship says is its hull's terrain is all of it and nothing else: solid along each side, and open all round it.</summary>
    [Check]
    public void TheGunshipsGroundIsItsHullsTerrainAndNothingElses()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        Engine.Shared.PixelRect hull = room.GetNode<Game.Objects.Gunship>("Gunship").GroundAtRest;
        int tile = room.Terrain.TileSize;
        foreach ((string side, Engine.Shared.PixelRect within, int x, int y) in new[]
        {
            ("top", new Engine.Shared.PixelRect(hull.Left, hull.Top, hull.Width, tile), 0, -tile),
            ("bottom", new Engine.Shared.PixelRect(hull.Left, hull.Bottom - tile, hull.Width, tile), 0, tile),
            ("left", new Engine.Shared.PixelRect(hull.Left, hull.Top, tile, hull.Height), -tile, 0),
            ("right", new Engine.Shared.PixelRect(hull.Right - tile, hull.Top, tile, hull.Height), tile, 0),
        })
        {
            Expect.True(room.Terrain.IsSolidIn(within, Engine.Collision.SlopeTreatment.Wall), $"the hull reaches the {side} of {hull}");
            Expect.False(room.Terrain.IsSolidIn(within.MovedBy(x, y), Engine.Collision.SlopeTreatment.Wall), $"nothing is solid just past the {side}");
        }
    }

    /// <summary>The game's rain in a room, and the far rain it carries, which is drawn behind the room.</summary>
    /// <param name="room">A room the game's own rain has been made in.</param>
    private static (ParticleRain Rain, Node2D Distant) RainOf(Room room)
    {
        var rain = room.GetNode<ParticleRain>("Rain");
        return (rain, rain.GetChildren(includeInternal: true).OfType<DistantRain>().Single());
    }
}
