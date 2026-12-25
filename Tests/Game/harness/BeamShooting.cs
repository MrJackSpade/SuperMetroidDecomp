using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Input;
using Engine.Tests;
using Engine.World;
using Game.Effects;
using Godot;

namespace Game.Tests;

/// <summary>Samus shooting a beam of her own in a long hall, and what her shots show, for the checks of looks of them (#5311).</summary>
internal static class BeamShooting
{
    /// <summary>A long hall, shot along from its door.</summary>
    private const string Room = "rooms/crateria/statues_hallway.room";

    /// <summary>The door she comes into it by, and shoots away from.</summary>
    private const string Entry = "ToGreenPiratesShaft";

    /// <summary>The updates she holds her fire for, to charge it, where she charges.</summary>
    private const int Charging = 100;

    /// <summary>The updates a shot is waited for once she fires.</summary>
    private const int Waited = 30;

    /// <summary>
    /// Puts her in the hall with every piece of her equipment and of her beams <paramref name="beams"/> alone on, has her fire
    /// once, charged where <paramref name="charged"/>, and answers the room and the first look of the kind
    /// <typeparamref name="T"/> made in it; none where none was made within <see cref="Waited"/> updates.
    /// </summary>
    /// <typeparam name="T">The class of the look waited for, a node of the room at any depth.</typeparam>
    /// <param name="play">The game, just begun, with the check's mods on.</param>
    /// <param name="charged">Whether the shot is charged before it is let go.</param>
    /// <param name="beams">The beams switched on, by their equipment's names; none for the Power Beam.</param>
    public static (Room Room, T? Look) Fire<T>(PlayedGame play, bool charged, params string[] beams)
        where T : Node
    {
        Room room = Ready(play, charged, beams);
        for (int update = 0; update < Waited; update++)
        {
            Shoot(play, charged, update);
            if (room.FindChildren("*", "", recursive: true, owned: false).OfType<T>().FirstOrDefault() is { } look)
                return (room, look);
        }

        return (room, null);
    }

    /// <summary>Has her fire as <see cref="Fire"/> does, and answers the mod's failure play stops at; the check fails where play goes on for <see cref="Waited"/> updates.</summary>
    /// <param name="play">The game, just begun, with a mod on whose look fails.</param>
    /// <param name="charged">Whether the shot is charged before it is let go.</param>
    /// <param name="beams">The beams switched on, by their equipment's names; none for the Power Beam.</param>
    public static ModFailure FailureAsFired(PlayedGame play, bool charged, params string[] beams)
    {
        Ready(play, charged, beams);
        return play.FailureOf(() =>
        {
            for (int update = 0; update < Waited; update++)
                Shoot(play, charged, update);
        });
    }

    /// <summary>Puts her in the hall with <paramref name="beams"/> alone on, her fire held until it is charged where <paramref name="charged"/>.</summary>
    /// <param name="play">The game she is put in the hall of.</param>
    /// <param name="charged">Whether her fire is held for <see cref="Charging"/> updates.</param>
    /// <param name="beams">The beams switched on, by their equipment's names.</param>
    private static Room Ready(PlayedGame play, bool charged, string[] beams)
    {
        Room room = play.Enter(Room, Entry);
        play.GiveAllEquipment();
        foreach (string beam in new[] { Game.Data.Equipment.IceBeam, Game.Data.Equipment.WaveBeam, Game.Data.Equipment.Spazer, Game.Data.Equipment.PlasmaBeam })
            play.Session.Player.Inventory.Switch(beam, beams.Contains(beam));
        play.Run(2);
        if (charged)
            play.Run(Charging, GameAction.Attack);

        return room;
    }

    /// <summary>Plays the update <paramref name="update"/>, from nought, after she was made ready: fired, or let go of, on the first; a shot that lasts an update alone is looked for on the update it is fired.</summary>
    /// <param name="play">The game stepped, one update.</param>
    /// <param name="charged">Whether her fire was held till now, so that nothing held on the first update lets it go.</param>
    /// <param name="update">The update's number.</param>
    private static void Shoot(PlayedGame play, bool charged, int update)
    {
        if (update == 0 && !charged)
            play.Step(GameAction.Attack);
        else
            play.Step();
    }

    /// <summary>The updates she holds her fire for, charging, before a frame is drawn.</summary>
    private const int GlowShows = 60;

    /// <summary>The glow at her cannon as she charges her beam in the long hall, once a frame is drawn with it shown.</summary>
    /// <param name="play">A game just begun, in which she is given all her equipment and left holding her fire.</param>
    public static ActorVisual ChargeGlowOf(PlayedGame play)
    {
        play.Enter(Room, Entry);
        play.GiveAllEquipment();
        play.Run(2);
        play.Run(GlowShows, GameAction.Attack);
        SamusFlare flare = play.Samus.Flare ?? throw new InvalidOperationException("She has no flare.");
        Expect.True(flare.GlowShown, "her charge glows at her cannon");
        play.DrawFrame();
        return flare.GetNode<ActorVisual>("Glow");
    }

    /// <summary>Has her fire her power beam once and a frame drawn once the shot shows its picture, and answers the shot and her shots in depth.</summary>
    /// <param name="play">A game just begun; the check fails where no shot comes.</param>
    public static (Projectile Shot, ShotsInDepth Depth) FireAndDraw(PlayedGame play)
    {
        (_, Projectile? shot) = Fire<Projectile>(play, charged: false);
        Expect.True(shot is not null, "the shot is fired");
        play.Frames(1);
        return (shot!, DepthOf(play));
    }

    /// <summary>Her shots in depth, which she made with her.</summary>
    /// <param name="play">A game with Samus in a room.</param>
    public static ShotsInDepth DepthOf(PlayedGame play) =>
        play.Session.Player.GetChildren(includeInternal: true).OfType<ShotsInDepth>().Single();

    /// <summary>The picture <paramref name="thing"/> shows.</summary>
    /// <param name="thing">A shot, effect, drop or remains; where it shows several pictures the first is answered.</param>
    public static ActorVisual PictureOf(Node thing) => thing.GetChildren().OfType<ActorVisual>().First();

    /// <summary>How many bodies of shots the scene of shots shows.</summary>
    /// <param name="depth">Her shots in depth; a body on its way out is not counted.</param>
    public static int BodiesShown(ShotsInDepth depth) =>
        depth.GetNode("ShotsScene").GetChildren().OfType<MeshInstance3D>().Count(body => body.Visible && !body.IsQueuedForDeletion());

    /// <summary>How many blasts the game's shots in depth draw now.</summary>
    /// <param name="play">The game being played, a frame having been drawn.</param>
    public static int BlastsInDepth(PlayedGame play) => LookReading.Read<System.Collections.ICollection>(DepthOf(play), "_blasts").Count;

    /// <summary>The beams Samus has on at once for a charged shot to be the Murder Beam's.</summary>
    public static string[] MurderBeam => [Data.Equipment.IceBeam, Data.Equipment.WaveBeam, Data.Equipment.Spazer, Data.Equipment.PlasmaBeam];
}
