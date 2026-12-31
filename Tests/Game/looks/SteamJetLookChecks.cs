using Engine.World.Effects;
using Engine.Actors.Components;
using Engine.Configuration;
using Engine.Tests;
using Engine.World;
using Engine.World.Objects;
using Game.Effects;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The game's own steam, a look of the game's own in the one look system (#5311), drawn in place of a vent by the name of the
/// vent's definition: what it draws with no mod on, and how a mod's look takes its place, or has it drawn under its own.
/// </summary>
public sealed class SteamJetLookChecks
{
    /// <summary>The Landing Site in the escape, its vents steaming.</summary>
    private const string Room = "rooms/crateria/landing_site.room";

    /// <summary>The door of <see cref="Room"/> Samus comes in by, from the parlor, as she does when she escapes.</summary>
    private const string Entry = "ToParlor";

    /// <summary>
    /// Over 60 updates and frames with nothing changed, the vent's pictures stay clear and Godot never reports them, the steam or
    /// its jet shown or hidden.
    /// </summary>
    [Check]
    public void WithNoModAndNothingChangingTheVentsPicturesStayClearAndTheSteamIsNeverShownOrHidden()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = EnterEscaping(play);
        play.Session.DrawLooks();
        (_, SteamJet steam, Node2D jet, ActorVisual pictures) = VentOf(room);
        int changes = 0;
        void Changed() => changes++;
        steam.VisibilityChanged += Changed;
        jet.VisibilityChanged += Changed;
        pictures.VisibilityChanged += Changed;
        for (int frame = 0; frame < 60; frame++)
        {
            play.Run(1);
            play.Session.DrawLooks();
            Expect.Equal(0f, pictures.Modulate.A);
        }

        steam.VisibilityChanged -= Changed;
        jet.VisibilityChanged -= Changed;
        pictures.VisibilityChanged -= Changed;
        Expect.Equal(0, changes);
    }

    /// <summary>
    /// The vents of a Ceres room in the escape, which jet all four ways: each points the way its definition is named for, and
    /// has its pictures, drawn jetting left or up, turned over for a jet to the right or down (#5512).
    /// </summary>
    [Check]
    public void EachWaysVentPointsThatWayAndTurnsItsPicturesOverToIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        play.Until(static session => session.Mode is Engine.Core.PlayingMode);
        play.Session.Progress.Record(Game.Data.Bosses.Defeated(Game.Data.Bosses.CeresRidley));
        Room room = play.Enter("rooms/ceres/falling_tile.room", "ToMagnetStairs");
        var ways = new SortedDictionary<string, (Vector2I Points, Vector2 Scale)>(StringComparer.Ordinal);
        foreach (Engine.World.Objects.SteamVent vent in room.GetChildren().OfType<Engine.World.Objects.SteamVent>())
            ways[vent.LookName] = (vent.Points, vent.GetNode<ActorVisual>("Visual").Scale);

        Expect.Equal("ceres_steam_down, ceres_steam_left, ceres_steam_right, ceres_steam_up", string.Join(", ", ways.Keys));
        Expect.Equal((Vector2I.Down, new Vector2(1, -1)), ways["ceres_steam_down"]);
        Expect.Equal((Vector2I.Left, Vector2.One), ways["ceres_steam_left"]);
        Expect.Equal((Vector2I.Right, new Vector2(-1, 1)), ways["ceres_steam_right"]);
        Expect.Equal((Vector2I.Up, Vector2.One), ways["ceres_steam_up"]);
    }

    /// <summary>
    /// The last wisp of a vent's puff is one picture whichever way the vent jets, placed for each way so that it lies where the
    /// jet left it: from the vent's place, as it lies before the vent's pictures are turned over (#5512).
    /// </summary>
    [Check]
    public void TheLastWispIsOnePictureForEveryWayPlacedWhereItsJetLeftIt()
    {
        // The longest a vent waits before its first puff, that puff, and some updates more.
        const int throughAPuff = 80;
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        play.Until(static session => session.Mode is Engine.Core.PlayingMode);
        play.Session.Progress.Record(Game.Data.Bosses.Defeated(Game.Data.Bosses.CeresRidley));
        var wisps = new SortedSet<string>(StringComparer.Ordinal);

        // A vent puffs only in view: those up, down and to the left are at one end of the room, one to the right at the other.
        foreach (string entry in new[] { "ToMagnetStairs", "ToCeresElevator" })
        {
            Room room = play.Enter("rooms/ceres/falling_tile.room", entry);
            for (int update = 0; update < throughAPuff; update++)
            {
                play.Run(1);
                foreach (Engine.World.Objects.SteamVent vent in room.GetChildren().OfType<Engine.World.Objects.SteamVent>())
                {
                    ActorVisual visual = vent.GetNode<ActorVisual>("Visual");
                    if (visual.Picture.Contains("fading", StringComparison.Ordinal))
                        wisps.Add($"{vent.LookName} {visual.Picture} {visual.ShownOffset.X},{visual.ShownOffset.Y}");
                }
            }
        }

        const string wisp = "objects/ceres_steam/ceres_steam_plume_fading.png";
        Expect.Equal($"ceres_steam_down {wisp} -43,-40; ceres_steam_left {wisp} -78,-16; ceres_steam_right {wisp} -78,-16; ceres_steam_up {wisp} -43,-45", string.Join("; ", wisps));
    }

    /// <summary>Puts Samus in the Landing Site once the escape has begun, as its vents are placed only then.</summary>
    /// <param name="play">A game just begun, whose story is moved on to the escape.</param>
    private static Room EnterEscaping(ModPlaying play)
    {
        play.Until(static session => session.Mode is Engine.Core.PlayingMode);
        play.Session.Progress.Record(Game.Data.StoryEvents.EscapeStarted);
        return play.Enter(Room, Entry);
    }

    /// <summary>The room's first vent, the game's steam drawn in its place, what draws the puffs of that steam, and the vent's own pictures.</summary>
    /// <param name="room">The landing site in the escape.</param>
    private static (Hazard Vent, SteamJet Steam, Node2D Jet, ActorVisual Pictures) VentOf(Room room)
    {
        var vent = room.GetNode<Hazard>("Steam");
        var steam = vent.GetNode<SteamJet>("Steam");
        return (vent, steam, steam.GetNode<Node2D>("Puffs"), vent.GetNode<ActorVisual>("Visual"));
    }
}
