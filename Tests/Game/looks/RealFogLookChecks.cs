using Engine.World.Effects;
using Engine.Configuration;
using Engine.Tests;
using Engine.World;
using Game.Effects;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The game's own fog, a look of the game's own in the one look system (#5311): what it draws with no mod on, and how a mod's
/// look takes its place by name, or has it made under its own.
/// </summary>
public sealed class RealFogLookChecks
{
    /// <summary>A room of fog, placed always.</summary>
    private const string Room = "rooms/crateria/statues_hallway.room";

    /// <summary>The door of <see cref="Room"/> Samus comes in by, on the side of the green pirates' shaft.</summary>
    private const string Entry = "ToGreenPiratesShaft";

    /// <summary>
    /// With no mod the fog is drawn with its own shader, between the doors' caps and the beacon among the room's children, and
    /// that look is off when the 3D effects are.
    /// </summary>
    [Check]
    public void WithNoModTheFogShowsItsOwnLookWhereTheRoomPlacesItAndNotWithThe3DEffectsOff()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        var fog = room.GetNode<RealFog>("Fog");
        Expect.True(fog.IsShown && fog.Visible, "the fog's own look is shown");
        Expect.True(fog.Material is ShaderMaterial, "drawn in the haze's look, not the overlay's pictures");

        // Where the room's file gives it among its things: after the doors' caps, before the beacon's flashing.
        string order = string.Join(" ", room.GetChildren().Select(child => child.Name.ToString()).Where(name => name is "BlueCap2" or "Fog" or "BeaconFlashing"));
        Expect.Equal("BlueCap2 Fog BeaconFlashing", order);

        new PlayerChoices(play.Session.Configuration).Effects3D = false;
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
        Expect.False(fog.IsShown, "with the 3D effects off, the fog's own look is not shown");
    }

    /// <summary>Over 60 updates and frames with nothing changed, Godot never reports the fog shown or hidden, and it stays shown.</summary>
    [Check]
    public void WithNoModAndNothingChangingTheFogIsNeverShownOrHidden()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        var fog = room.GetNode<RealFog>("Fog");
        int changes = 0;
        void Changed() => changes++;
        fog.VisibilityChanged += Changed;
        for (int frame = 0; frame < 60; frame++)
        {
            play.Run(1);
            play.Session.DrawLooks();
        }

        fog.VisibilityChanged -= Changed;
        Expect.Equal(0, changes);
        Expect.True(fog.Visible && fog.IsShown, "the fog is shown, as on the first frame");
    }

    /// <summary>
    /// A mod's empty <c>load_real_fog</c> leaves the room without the game's fog; one that calls <c>draw_base()</c> has it made and
    /// shown.
    /// </summary>
    [Check]
    public void AModsLoadRealFogTakesTheFogsPlaceWhichIsNeverMadeAndDrawBaseMakesIt()
    {
        using (var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_real_fog = function(self, thing) end }")))
        {
            Room room = play.Enter(Room, Entry);
            play.Session.DrawLooks();
            Expect.True(room.GetNodeOrNull("Fog") is null, "the game's fog is not made");
        }

        using var based = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_real_fog = function(self, thing) self:draw_base() end }"));
        Room again = based.Enter(Room, Entry);
        based.Session.DrawLooks();
        Expect.True(again.GetNodeOrNull("Fog") is RealFog { IsShown: true, Visible: true }, "draw_base has the game's fog made in its place, and it is shown");
    }

    /// <summary>A room of a low haze, with an entry.</summary>
    private const string HazeRoom = "rooms/crateria/bomb_torizo.room", HazeEntry = "ToFlyway";

    private const System.Reflection.BindingFlags Inside = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

    [Check]
    public void TheFogIsWorkedOutOnWholePixelsAndTheLowHazeIsPlain()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        foreach ((string scene, string entry, bool low) in new[] { (Room, Entry, false), (HazeRoom, HazeEntry, true) })
        {
            Room room = play.Enter(scene, entry);
            play.Run(2);
            play.Session.DrawLooks();
            RealFog fog = room.GetChildren().OfType<RealFog>().Single();
            Expect.Equal(low, fog.Low);
            Expect.Equal(RoomDepth.Fog, fog.ZIndex);
            Expect.Equal(0, fog.LightMask, "none of the room's lights falls on it");
            var look = (ShaderMaterial)fog.Material;
            Expect.Equal(!low, look.GetShaderParameter("whole_pixels").AsBool(), "fog is worked out once a pixel of the room, a low haze where it is drawn");
            Expect.Equal(HazeLook.DriftOf(OverlayEffect.ReadLook(room.Content, "effects/fog.json")), (Vector2)look.GetShaderParameter("drift"));
        }
    }

    /// <summary>The title's haze lies over a floor that turns and has no pixels of the game: it is worked out where it is drawn, as it was.</summary>
    [Check]
    public void ALowHazeOfThePlainLookIsNotOnWholePixels()
    {
        ShaderMaterial look = HazeLook.LowHaze(OverlayEffect.ReadLook(Engine.Content.ContentLibrary.ForProject(), "effects/fog.json"), new ImageTexture(), 4);
        Expect.True(look.GetShaderParameter("whole_pixels").Obj is null, "whole_pixels is left as the look has it");
    }

    /// <summary>
    /// In a room of fog and one of low haze, what a mod's <c>load_real_fog</c> is handed says which it is, that it drifts as the game's
    /// data has it, and the ground under each tile as the game works it out.
    /// </summary>
    /// <summary>No low haze shows in the passages of the sleeping Wrecked Ship's shaft (#5764): not in one a tile high, nor in one whose tiles all lie in front.</summary>
    [Check]
    public void NoLowHazeShowsInAPassage()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Terrain terrain = play.Enter("rooms/wrecked_ship/wrecked_ship_main_shaft.room", "ToWreckedShipEntrance").Terrain;
        Vector3[,] grounds = RealFog.GroundsOf(terrain);
        int size = terrain.TileSize, low = 0, covered = 0, lying = 0;
        for (int column = 0; column < grounds.GetLength(0); column++)
        {
            for (int row = 1; row < grounds.GetLength(1) - 1; row++)
            {
                if (IsSolid(row) || !IsSolid(row + 1))
                    continue;
                int over = row;
                while (over >= 0 && !IsSolid(over) && terrain.HasFrontAt(over, column))
                    over--;
                bool isLow = IsSolid(row - 1), isCovered = over >= 0 && over < row && IsSolid(over);
                (low, covered, lying) = (low + (isLow ? 1 : 0), covered + (isCovered ? 1 : 0), lying + (grounds[column, row].Z == 0 ? 1 : 0));
                Expect.Equal(isLow || isCovered, grounds[column, row].Z == HazeLook.Closed, $"column {column}, row {row}");
            }

            bool IsSolid(int row) => terrain.IsSolidIn(new Engine.Shared.PixelRect(column * size, row * size, size, size), Engine.Collision.SlopeTreatment.Climb);
        }

        Expect.True(low > 0 && covered > 0 && lying > 0, $"{low} floors of low passages, {covered} of covered ones and {lying} the haze lies on");
    }

    [Check]
    public void AModsLoadRealFogIsHandedHowItDriftsAndWhereTheGroundLies()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_real_fog = function(self, fog) if fog:low() and fog:tile_size() ~= 16 then error('a tile of ' .. fog:tile_size()) end end }"));
        foreach ((string scene, string entry, bool low) in new[] { (Room, Entry, false), (HazeRoom, HazeEntry, true) })
        {
            Room room = play.Enter(scene, entry);
            play.Run(2);
            object seen = room.OnlyLooks.Single(static place => place.LookName == "real_fog").Seen ?? throw new CheckFailedException("the look was handed what it sees of the fog");
            Expect.True(seen is SeenFog, $"it sees the game's fog: {seen.GetType().Name}");
            Expect.Equal(low, (bool)Told("Low"));
            Expect.Equal(HazeLook.DriftOf(OverlayEffect.ReadLook(room.Content, "effects/fog.json")), new Vector2((float)(double)Told("DriftX"), (float)(double)Told("DriftY")));
            Vector3[,] grounds = RealFog.GroundsOf(room.Terrain);
            System.Reflection.MethodInfo groundAt = typeof(SeenFog).GetMethod("GroundAt", Inside)!;
            int some = 0;
            for (int column = 0; column < grounds.GetLength(0); column++)
            {
                for (int row = 0; row < grounds.GetLength(1); row++)
                {
                    var told = (FogGround?)groundAt.Invoke(seen, [column, row]);
                    Expect.True(grounds[column, row].X == HazeLook.NoGround || grounds[column, row].Z > 0 ? told is null : told is { } ground && ground.Top == grounds[column, row].X && ground.Fall == grounds[column, row].Y,
                        $"column {column}, row {row}: {told}");
                    some += told is null ? 0 : 1;
                }
            }

            Expect.True(some > 0, "some ground lies in the room");

            object Told(string name) => typeof(SeenFog).GetProperty(name, Inside)!.GetValue(seen)!;
        }
    }
}
