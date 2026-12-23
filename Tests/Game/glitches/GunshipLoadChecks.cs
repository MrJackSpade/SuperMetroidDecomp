using Game.Settings;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Configuration;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Objects;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>Checks of play begun again from a game saved in the gunship, and of going aboard it.</summary>
public sealed class GunshipLoadChecks
{
    /// <summary>
    /// A game saved in the gunship begins again with Samus on the ship, where the cartridge's load station for it puts
    /// her (1152,1088) and the view (1024,1024) (Classic's LoadStationPlacementDefinitions), and she stays standing there,
    /// not inside its hull (#3929). Play is entered as a load enters it: through the entry point the ship saves at, with
    /// Samus appearing there facing out (<see cref="Samus.Appear"/>, as a load's arrival has her appear).
    /// </summary>
    [Check]
    public void AGameSavedInTheGunshipBeginsAgainOnTheShip()
    {
        using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 900), Facing.Right);
        Gunship ship = play.Room.GetNode<Gunship>("Gunship");
        play.RestartThrough(ship.SavesAt, Facing.Right);
        Samus samus = play.Samus;
        samus.Appear();
        Expect.Equal("1152,1088", $"{samus.Position.X.Whole},{samus.Position.Y.Whole}", "where she begins");
        Expect.Equal("1024,1024", $"{play.Session.Camera.Left},{play.Session.Camera.Top}", "where the view begins");

        for (int update = 0; update < 30; update++)
            play.Step();
        Expect.Equal(1088, samus.Position.Y.Whole, "she stays on the ship, not falling into it");
        Expect.True(samus.IsOnGround, "she stands on the ship");
    }

    /// <summary>
    /// With the mod Visor HUD's style, its station bar telling, and play not held to the cartridge's, the gunship saves in play as she answers yes, its work
    /// shown meanwhile and no message after it; with TAS SYNC on its message tells of it, with no work shown, as on the
    /// cartridge.
    /// </summary>
    [Check]
    public void TheGunshipSavesInPlayWhereTheVisorTellsOfIt()
    {
        foreach (bool held in new[] { false, true })
        {
            using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 900), Facing.Right, projectMods: [new ProjectMod("visor", "station_bar_tells")], tasSync: held);
            play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = Looks.VisorModChecks.Visor });
            play.RestartThrough(play.Room.GetNode<Gunship>("Gunship").SavesAt, Facing.Right);
            Gunship ship = play.Room.GetNode<Gunship>("Gunship");
            play.Samus.Appear();
            for (int update = 0; update < 600 && play.Samus.State is AppearingState; update++)
                play.Step();
            play.Step(GameAction.Down);
            for (int update = 0; update < 1200 && play.Session.Mode is Engine.Core.PlayingMode; update++)
                play.Step();
            Expect.True(play.Session.Mode is Engine.Core.MessageBoxMode, $"TAS SYNC {held}: she is asked whether to save");
            for (int update = 0; update < 300 && play.Session.Mode is not Engine.Core.PlayingMode && ship.WorkDone is null; update++)
            {
                // The question looks at the buttons now and then: each press lasts through more than one look.
                if (update % 40 >= 20)
                    play.Step(GameAction.Confirm);
                else
                    play.Step();
            }

            // Where the visor tells of it the question alone stopped play, and the ship is at work in it.
            int worked = 0;
            float last = 0;
            for (; ship.WorkDone is { } done; worked++)
            {
                Expect.True(done >= last && play.Session.Mode is Engine.Core.PlayingMode, $"TAS SYNC {held}: it works on in play");
                last = done;
                play.Step();
            }

            Expect.Equal(held, worked == 0, $"TAS SYNC {held}: its work is shown for {worked} updates");
            Expect.Equal(held ? 0 : 1f, last, $"TAS SYNC {held}: how far it got");
        }
    }

    /// <summary>
    /// The light the gunship's band of lights throws down stands a pixel right of and 38 below its place, 336 pixels wide and
    /// 288 high, as it did where the lower half of the hull had a picture of its own (#5577).
    /// </summary>
    [Check]
    public void TheBandsLightStandsAtTheLowerHalfOfTheHull()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Engine.World.Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        Gunship ship = room.GetNode<Gunship>("Gunship");
        PointLight2D? light = null;

        // The band is black at the glow's first step, and red at those that follow.
        for (int update = 0; update < 70 && light is not { Enabled: true }; update++)
        {
            play.Run(1);
            ship._Process(0);
            light = ship.GetNodeOrNull<PointLight2D>("BandLight");
        }

        Expect.True(light is { Enabled: true }, "the band's light is on");
        Expect.Equal(new Vector2(1, 38), light!.Position.Round(), "where it stands from the ship's place");
        Expect.Equal(new Vector2(336, 288), light.Texture.GetSize(), "how large it is");
    }

    /// <summary>
    /// Samus taken aboard by a press of down: the hatch opens with its sound and closes over her with its sound,
    /// as the cartridge's ship queues sound 15h as it lowers her in (<c>$A2:AA8F</c>) (#4789).
    /// </summary>
    [Check]
    public void TheHatchSoundsAsItClosesOverSamusGoingAboard()
    {
        using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 900), Facing.Right);
        Gunship ship = play.Room.GetNode<Gunship>("Gunship");
        play.RestartThrough(ship.SavesAt, Facing.Right);
        play.Samus.Appear();
        // She is taken aboard only standing: her appearing ends first.
        for (int update = 0; update < 600 && play.Samus.State is AppearingState; update++)
            play.Step();
        Expect.True(play.Samus.State is not AppearingState, "she has finished appearing");
        play.Session.Sounds.TakeAccepted();

        // The hatch's sounds only: the room's own may be heard meanwhile.
        var heard = new List<string>();
        void Listen() => heard.AddRange(play.Session.Sounds.TakeAccepted().Select(sound => sound.Sound)
            .Where(sound => sound == ship.Values.PadOpeningSound || sound == ship.Values.PadClosingSound));
        play.Step(GameAction.Down);
        Listen();
        for (int update = 0; update < 400 && !heard.Contains(ship.Values.PadClosingSound); update++)
        {
            play.Step();
            Listen();
        }

        Expect.Equal($"{ship.Values.PadOpeningSound},{ship.Values.PadClosingSound}", string.Join(",", heard), "the sounds of her going aboard");
    }

    /// <summary>
    /// Samus taken aboard once the escape has begun: as its engines catch the ship raises three clouds of dust to its right
    /// and then, as far to its left, the same three mirrored (#5529), in the order the cartridge gives them their places.
    /// </summary>
    [Check]
    public void TheDustToTheShipsLeftIsThatToItsRightMirrored()
    {
        using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 900), Facing.Right);
        play.RestartThrough(play.Room.GetNode<Gunship>("Gunship").SavesAt, Facing.Right);
        play.Samus.Appear();
        // She is taken aboard only standing: her appearing ends first.
        for (int update = 0; update < 600 && play.Samus.State is AppearingState; update++)
            play.Step();
        play.Session.Progress.Record(Game.Data.StoryEvents.EscapeStarted);
        play.Step(GameAction.Down);
        Effect[] Dust() => [.. play.Room.GetChildren().OfType<Effect>().Where(effect => effect.LookName.StartsWith("dust_", StringComparison.Ordinal))];
        for (int update = 0; update < 1200 && Dust().Length == 0; update++)
            play.Step();

        Expect.Equal(
            "dust_inner 64 False, dust_middle 72 False, dust_outer 80 False, dust_inner -64 True, dust_middle -72 True, dust_outer -80 True",
            string.Join(", ", Dust().Select(cloud => $"{cloud.LookName} {cloud.Position.X.Whole - play.Samus.Position.X.Whole} {cloud.GetNode<ActorVisual>("Visual").ShownMirrored}")),
            "the clouds of dust, how far across from her each is, and whether it is mirrored");
    }
}
