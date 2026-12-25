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

    /// <summary>The updates a check watches a vent over, in which the vents with no mod stream their jets.</summary>
    private const int Watched = 300;

    /// <summary>
    /// With no mod a vent's pictures are clear and the game's steam streams from it within 300 updates; with the 3D effects off
    /// the pictures show and nothing streams.
    /// </summary>
    [Check]
    public void WithNoModTheSteamDrawsInTheVentsPlaceAndStreamsAndNotWithThe3DEffectsOff()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = EnterEscaping(play);
        play.Session.DrawLooks();
        (Hazard vent, SteamJet steam, Node2D jet, ActorVisual pictures) = VentOf(room);
        Expect.True(steam.IsShown, "the steam is shown");
        Expect.Equal(0f, pictures.Modulate.A);
        Expect.True(StreamsWithin(play, steam), "and its jet streams as the vent shows its jet");

        new PlayerChoices(play.Session.Configuration).Effects3D = false;
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
        Expect.False(steam.IsShown, "with the 3D effects off, the steam is not shown");
        Expect.Equal(1f, pictures.Modulate.A);
        Expect.False(jet.Visible, "and no puffs show");
        Expect.True(vent.Visible, "the vent itself is there as ever");
    }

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

    /// <summary>A mod's empty <c>draw_ceres_steam_up</c> leaves the vent's pictures clear and nothing streaming from it.</summary>
    [Check]
    public void AModsEmptyDrawOfTheVentSwitchesTheGamesSteamOffAndTheVentsPicturesWithIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { draw_ceres_steam_up = function(self, vent) end }"));
        Room room = EnterEscaping(play);
        play.Session.DrawLooks();
        (_, SteamJet steam, Node2D jet, ActorVisual pictures) = VentOf(room);
        Expect.Equal(0f, pictures.Modulate.A);
        Expect.False(StreamsWithin(play, steam) || jet.Visible, "the game's steam does not stream");
    }

    /// <summary>
    /// A mod's <c>draw_ceres_steam_up</c> is handed the vent of that definition, and calling <c>draw_base()</c> has the game's steam
    /// stream in place of the pictures.
    /// </summary>
    [Check]
    public void AModsDrawOfTheVentThatCallsDrawBaseHasTheGamesSteamDrawnUnderIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            return { draw_ceres_steam_up = function(self, vent)
                if vent:definition() ~= "objects/ceres_steam_up.json" then error("the vent is " .. vent:definition()) end
                self:draw_base()
            end }
            """));
        Room room = EnterEscaping(play);
        play.Session.DrawLooks();
        (_, SteamJet steam, _, ActorVisual pictures) = VentOf(room);
        Expect.Equal(0f, pictures.Modulate.A);
        Expect.True(StreamsWithin(play, steam), "the game's steam streams, the next one down");
    }

    [Check]
    public void ThePuffsStreamFromTheVentsMouthTheWayItJetsOnceForEachUpdateAndHoldWhilePlayDoes()
    {
        string? first = null;
        foreach (int updates in new[] { 1, 2 })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            Room room = EnterEscaping(play);
            var vent = room.GetNode<Engine.World.Objects.SteamVent>("Steam");
            (_, SteamJet steam, Node2D jet, _) = VentOf(room);
            Expect.True(jet.ZIndex > RoomDepth.InFrontOfThings && jet.ZIndex < RoomDepth.Frontmost, "in front of what stands in front of the player");
            var each = new System.Text.StringBuilder();
            play.Session.DrawLooks();
            int thrown = 0;
            for (int played = 0; played < Watched; played += updates)
            {
                for (int update = 0; update < updates; update++)
                {
                    play.Run(1);
                    (double X, double Y, int Age, int Size)[] now = PuffsOf(steam);
                    int young = now.Count(static puff => puff.Age == 1);
                    Expect.Equal(vent.Jetting ? 3 : 0, young, "three puffs for each update the vent jets");
                    thrown += young;
                    foreach ((double x, double y, int age, _) in now)
                    {
                        Expect.True(Math.Abs(x - vent.Position.X.ToNumber()) < 40 && y <= vent.Position.Y.ToNumber() + 2, $"a puff at {x}, {y}, of a vent that jets up at {vent.Position}");
                        Expect.True(age is >= 1 and < 44, $"a puff {age} updates old");
                    }

                    each.AppendJoin(' ', now).Append('\n');
                }

                string stands = string.Join(' ', PuffsOf(steam));
                play.Session.DrawLooks();
                play.Session.DrawLooks();
                Expect.Equal(stands, string.Join(' ', PuffsOf(steam)), "drawing a frame moves no puff");
            }

            Expect.True(thrown > 0, "the vent jetted");
            Expect.Equal(first ?? each.ToString(), each.ToString(), "the same whether a frame shows one update or two");
            first = each.ToString();
        }
    }

    /// <summary>
    /// Over 300 updates of the escape what a mod's <c>draw_ceres_steam_up</c> is handed of the vent says whether it jets and which way.
    /// </summary>
    [Check]
    public void AModsDrawOfTheVentIsHandedWhetherItJetsAndWhichWay()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            return { draw_ceres_steam_up = function(self, vent)
                if vent:jets() and (vent:way_x() ~= 0 or vent:way_y() ~= -1) then error("it jets " .. vent:way_x() .. ", " .. vent:way_y()) end
            end }
            """));
        Room room = EnterEscaping(play);
        var vent = room.GetNode<Engine.World.Objects.SteamVent>("Steam");
        int jetted = 0;
        for (int frame = 0; frame < Watched; frame++)
        {
            play.Run(1);
            play.Session.DrawLooks();
            Expect.True(play.Session.Mode is Engine.Core.PlayingMode, "the look's code ran whole");
            object seen = vent.Seen;
            Expect.Equal(vent.Jetting, (bool)Told("Jets")!);
            Expect.Equal(vent.Way?.X, (float?)(double?)Told("WayX"));
            Expect.Equal(vent.Way?.Y, (float?)(double?)Told("WayY"));
            jetted += vent.Jetting ? 1 : 0;

            object? Told(string name) => seen.GetType().GetProperty(name, Inside)!.GetValue(seen);
        }

        Expect.True(jetted > 0, "the vent jetted");
    }

    /// <summary>As Ceres's shaft tilts, a vent's puffs are shown leaving its mouth where the vent is shown, and not where it would stand were the shaft level (#5748).</summary>
    [Check]
    public void ThePuffsTiltWithTheShaft()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        play.Until(static session => session.Mode is Engine.Core.PlayingMode);
        foreach (string fact in new[] { Game.Data.Bosses.Defeated(Game.Data.Bosses.CeresRidley), Game.Data.StoryEvents.CeresRidleyEscaped, Game.Data.StoryEvents.CeresElevatorDoorDestroyed })
            play.Session.Progress.Record(fact);
        Room room = play.Enter("rooms/ceres/ceres_elevator.room", "ToFallingTile");
        play.Session.DrawLooks();
        int seen = 0;
        for (int update = 0; update < 400; update++)
        {
            play.Run(1);
            play.Session.DrawLooks();
            foreach (Engine.World.Objects.SteamVent vent in room.GetChildren().OfType<Engine.World.Objects.SteamVent>())
            {
                Vector2 shown = ((Node2D)vent).Position, level = new(vent.Position.X.Whole, vent.Position.Y.Whole);
                if (shown.DistanceTo(level) < 30)
                    continue;
                foreach ((double x, double y, int age, _) in PuffsOf(vent.GetNode<SteamJet>("Steam")))
                {
                    if (age != 1)
                        continue;
                    seen++;
                    Vector2 puff = SteamJet.ShownAt(room, vent, x, y);
                    Expect.True(puff.DistanceTo(shown) < 14, $"a puff just thrown is shown at {puff}, its vent at {shown}, which would be at {level} were the shaft level");
                }
            }
        }

        Expect.True(seen > 0, "a vent jetted while the shaft was tilted");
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

    private const System.Reflection.BindingFlags Inside = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

    /// <summary>Where each of the puffs of <paramref name="steam"/> is, its age and how wide it left.</summary>
    private static (double X, double Y, int Age, int Size)[] PuffsOf(SteamJet steam) =>
        [.. ((System.Collections.IEnumerable)typeof(SteamJet).GetField("_puffs", Inside)!.GetValue(steam)!).Cast<object>().Select(puff => ((double)Of(puff, "X"), (double)Of(puff, "Y"), (int)Of(puff, "Age"), (int)Of(puff, "Size")))];

    private static object Of(object puff, string name) => puff.GetType().GetField(name)!.GetValue(puff)!;

    /// <summary>Puts Samus in the Landing Site once the escape has begun, as its vents are placed only then.</summary>
    /// <param name="play">A game just begun, whose story is moved on to the escape.</param>
    private static Room EnterEscaping(ModPlaying play)
    {
        play.Until(static session => session.Mode is Engine.Core.PlayingMode);
        play.Session.Progress.Record(Game.Data.StoryEvents.EscapeStarted);
        return play.Enter(Room, Entry);
    }

    /// <summary>Whether puffs stream from <paramref name="steam"/> on any frame of <see cref="Watched"/> updates played, one a frame.</summary>
    /// <param name="play">The game being played, left at the first frame puffs stream on, or at the last.</param>
    /// <param name="steam">The game's steam at a vent.</param>
    private static bool StreamsWithin(ModPlaying play, SteamJet steam)
    {
        for (int frame = 0; frame < Watched; frame++)
        {
            play.Run(1);
            play.Session.DrawLooks();
            if (PuffsOf(steam).Length > 0)
                return true;
        }

        return false;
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
