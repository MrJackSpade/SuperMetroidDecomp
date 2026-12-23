using Engine.Configuration;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Game.Data;
using Game.Menus;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The stations' messages: their notices are on the band with MODERN BANNERS on and, with a mod's style of the HUD that tells of a
/// station's work, the message that it is done goes unsaid while play is not held to the cartridge's
/// (<see cref="StationMessages"/>). While play is held to it every style takes the same updates.
/// </summary>
public sealed class StationMessagesChecks
{
    /// <summary>The HUD's styles the checks go through: the game's own two and the mod's.</summary>
    private static readonly string[] Styles = [HudStyles.Classic, HudStyles.Floating, Visor];

    /// <summary>The style of the project's mod Visor HUD, a style of a mod's that curves the band and tells that a station's work is done, and the mod with its option on.</summary>
    private const string Visor = Looks.VisorModChecks.Visor;

    /// <summary>What the checks play with: Visor HUD alone, its option on by which its bar tells of a station's work.</summary>
    private static readonly ProjectMod[] Mods = [new("visor", "station_bar_tells")];

    /// <summary>The notices a station or the gunship shows, and whether each asks.</summary>
    private static readonly (string Message, bool Asks)[] Notices =
    [
        ("save_confirmation", true), ("gunship_save_confirmation", true), ("save_completed", false),
        ("energy_recharge_completed", false), ("missile_recharge_completed", false), ("map_data_access_completed", false),
    ];

    /// <summary>A play on a floor, with the HUD style <paramref name="style"/>.</summary>
    /// <param name="style">One of <see cref="Styles"/>.</param>
    private static GlitchPlay Standing(string style)
    {
        var play = new GlitchPlay(GlitchRoom.Open("station_floor", 32, 16, (_, row) => row >= 14), PixelPosition.FromWhole(256, 176), Facing.Right, projectMods: Mods, tasSync: false);
        play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = style });
        play.Step();
        return play;
    }

    /// <summary>
    /// With MODERN BANNERS, on by default, every station's notice is on the band whatever the HUD, curved with the visor's
    /// glass with the VISOR HUD alone, a question with both its answers, the one chosen lit in place; without it each is
    /// the cartridge's box (#5306).
    /// </summary>
    [Check]
    public void AStationsNoticeIsOnTheBandWithModernBannersWhateverTheHud()
    {
        using GlitchPlay play = Standing(HudStyles.Classic);
        GameSession session = play.Session;
        MessageBoxStyle look = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile);
        Expect.True(session.Configuration.Get<DisplaySettings>().ModernBanners, "MODERN BANNERS is on by default");
        foreach (bool banners in new[] { true, false })
        {
            foreach (string style in Styles)
            {
                session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = style, ModernBanners = banners });
                foreach ((string message, bool asks) in Notices)
                {
                    ShownMessage? shown = session.Definition.ShowsMessage(session, message, asks, look);
                    Expect.Equal(banners, shown is VisorBand, $"with MODERN BANNERS {(banners ? "on" : "off")} and the {style} HUD \"{message}\" is on the band");
                    if (shown is VisorBand band)
                        Expect.Equal(style == Visor, band.Curve > 0, $"with the {style} HUD \"{message}\"'s band is curved with the visor's glass");
                    if (shown is not null)
                        Expect.Equal(asks, shown.AnswerArea(true) is not null, $"\"{message}\" has answers where it asks");
                    shown?.Free();
                }
            }
        }

        session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = HudStyles.Classic, ModernBanners = true });

        ShownMessage question = session.Definition.ShowsMessage(session, "save_confirmation", asks: true, look)!;
        try
        {
            var (yes, no) = (question.FindChild("Yes", true, false) as BandWord, question.FindChild("No", true, false) as BandWord);
            if (yes is null || no is null)
                throw new CheckFailedException("The question's band writes no answers.");
            Expect.True(yes.Ink == Colors.White && no.Ink != Colors.White, "YES is chosen at first");
            question.Choose(false);
            Expect.True(no.Ink == Colors.White && yes.Ink != Colors.White, "NO is chosen in place");
        }
        finally
        {
            question.Free();
        }
    }

    /// <summary>
    /// The save settings ease the game's saves each as it says, by default only NO SAVE PAUSE; a no is always asked again
    /// once Samus steps out and back in; and none of it holds while play is held to the cartridge's.
    /// </summary>
    [Check]
    public void EachSaveSettingEasesSavesAsItSaysAndNoneInHeldPlay()
    {
        using GlitchPlay play = Standing(HudStyles.Classic);
        GameSession session = play.Session;
        Engine.World.Objects.SaveEase held = Engine.World.Objects.SaveEase.NoHoldsForVisit;
        Expect.Equal(Engine.World.Objects.SaveEase.NoPause, session.Definition.SaveEaseOf(session), "by default");
        (string Name, Func<PlaySettings, bool, PlaySettings> Set, Engine.World.Objects.SaveEase Ease)[] each =
        [
            ("FAST SAVES", static (play, on) => play with { FastSaves = on }, Engine.World.Objects.SaveEase.Fast),
            ("NO SAVE PROMPT", static (play, on) => play with { NoSavePrompt = on }, Engine.World.Objects.SaveEase.NoPrompt),
            ("NO SAVE PAUSE", static (play, on) => play with { NoSavePause = on }, Engine.World.Objects.SaveEase.NoPause),
        ];
        foreach ((string name, _, Engine.World.Objects.SaveEase ease) in each)
        {
            foreach ((string other, Func<PlaySettings, bool, PlaySettings> set, _) in each)
                session.Configuration.Update<PlaySettings>(play => set(play, other == name));
            Expect.Equal(ease, session.Definition.SaveEaseOf(session), $"{name} alone");
            session.Configuration.Update<PlaySettings>(group => group with { TasSync = true });
            Expect.Equal(held, session.Definition.SaveEaseOf(session), $"{name} under TAS SYNC");
            session.Configuration.Update<PlaySettings>(group => group with { TasSync = false });
        }
    }

    /// <summary>The done messages of the stations whose work the mod's style tells of.</summary>
    private static readonly string[] Told = ["save_completed", "energy_recharge_completed", "missile_recharge_completed", "map_data_access_completed"];

    /// <summary>The message that a station's work is done goes unsaid with the mod's style that tells of it alone, and never while play is held to the cartridge's.</summary>
    [Check]
    public void AStyleThatTellsOfAStationsWorkReplacesItsDoneMessageAndNeverInHeldPlay()
    {
        using GlitchPlay play = Standing(HudStyles.Classic);
        GameSession session = play.Session;
        foreach (bool held in new[] { false, true })
        {
            session.Configuration.Update<PlaySettings>(group => group with { TasSync = held });
            foreach (string style in Styles)
            {
                session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = style });
                foreach (string done in Told)
                    Expect.Equal(held || style != Visor, session.Definition.ShowsDoneMessage(session, done), $"with the {style} HUD, TAS SYNC {held}, \"{done}\" shows as its message");
                Expect.True(session.Definition.ShowsDoneMessage(session, "bombs"), "another message shows as it is");
            }
        }
    }

    /// <summary>
    /// A station whose done message the style does not tell of, as another mod's may be, shows its message and lets Samus go with
    /// every HUD (#5162). The message is a notice that no style tells of and that names no item: an item's message on the band shows
    /// the item, which has no picture in the graphics of a station's room, where the game shows none (#5514).
    /// </summary>
    [Check]
    public void AStationTheStyleDoesNotTellOfShowsItsMessageWithEveryHud()
    {
        foreach (string style in Styles)
        {
            using var play = new GlitchPlay("rooms/brinstar/green_brinstar_missile_refill.room", PixelPosition.FromWhole(130, 150), Facing.Left, projectMods: Mods, tasSync: false);
            play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = style });
            play.Samus.Inventory.SetCapacity(Amounts.Missiles, 10);
            play.Samus.Inventory.Restore(Amounts.Missiles, 2);
            Engine.World.Objects.Station station = play.Room.Objects.OfType<Engine.World.Objects.Station>().Single();
            station.DoneMessage = "save_confirmation";
            play.Steps(30);
            bool shown = false;
            for (int update = 0; update < 1200 && (update < 60 || play.Samus.State is UsingStationState || play.Session.Mode is not PlayingMode); update++)
            {
                shown |= play.Session.Mode is MessageBoxMode;
                if (update % 2 == 0)
                    play.Step(GameAction.Left, GameAction.Confirm, GameAction.Jump);
                else
                    play.Step(GameAction.Left);
            }

            Expect.True(shown, $"with the {style} HUD the station shows its message");
            Expect.True(play.Session.Mode is PlayingMode && play.Samus.State is not UsingStationState, $"with the {style} HUD she is let go");
        }
    }

    /// <summary>
    /// With TAS SYNC on, and in a movie, a missile station holds Samus, and a map station works until the pause screen opens, the same number
    /// of updates with every HUD: the band, and the visor's bar, take no update of play.
    /// </summary>
    [Check]
    public void AStationTakesTheSameUpdatesWithEveryHudInHeldPlay()
    {
        // Confirm is pressed on every other update, beginning with the first and then with the second, so that a style an
        // update slower than another is seen whichever update the cartridge takes it on (#5164).
        foreach ((string room, int x, GameAction toward) in new[]
                 {
                     ("rooms/brinstar/green_brinstar_missile_refill.room", 130, GameAction.Left), ("rooms/crateria/crateria_map.room", 110, GameAction.Right),
                 })
        {
            foreach (bool odd in new[] { false, true })
            {
                int classic = Took(room, x, toward, HudStyles.Classic, movie: false, odd);
                foreach (bool movie in new[] { false, true })
                {
                    Expect.Equal(classic, Took(room, x, toward, HudStyles.Floating, movie, odd), $"{room} with the FLOATING HUD, as a movie {movie}, pressed on {(odd ? "odd" : "even")} updates");
                    Expect.Equal(classic, Took(room, x, toward, Visor, movie, odd), $"{room} with the VISOR HUD, as a movie {movie}, pressed on {(odd ? "odd" : "even")} updates");
                }
            }
        }
    }

    /// <summary>
    /// How many updates pass from a station in <paramref name="room"/> taking Samus until it lets her go or the game pauses,
    /// every message dismissed as soon as it can be: confirm pressed on every other update, beginning with the first, or the
    /// second where <paramref name="odd"/>. Play is held to the cartridge's by TAS SYNC unless it is a <paramref name="movie"/>.
    /// </summary>
    /// <param name="room">The station's room, by its scene.</param>
    /// <param name="x">Where she stands beside it, across the room in pixels.</param>
    /// <param name="toward">The way to the station, left or right.</param>
    /// <param name="style">The HUD's style.</param>
    /// <param name="movie">Whether the game is played as a movie, with TAS SYNC off.</param>
    /// <param name="odd">Whether confirm is pressed on the second update, the fourth and so on.</param>
    private static int Took(string room, int x, GameAction toward, string style, bool movie, bool odd = false)
    {
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(x, 150), toward == GameAction.Left ? Facing.Left : Facing.Right, projectMods: Mods, tasSync: !movie);
        ((GlitchGame)play.Session.Definition).Movie = movie;
        play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = style });
        play.Samus.Inventory.SetCapacity(Amounts.Missiles, 10);
        play.Samus.Inventory.Restore(Amounts.Missiles, 2);
        play.Steps(30);
        for (int update = 0; play.Samus.State is not UsingStationState; update++)
        {
            if (update == 60)
                throw new CheckFailedException($"{room}: the station does not take her.");
            play.Step(toward);
        }

        int updates = 0;
        for (; play.Samus.State is UsingStationState && play.Session.Mode is not PauseScreen; updates++)
        {
            if (updates == 1200)
                throw new CheckFailedException($"{room} with the {style} HUD: the station is not done with her after 1200 updates, in {play.Session.Mode.GetType().Name}.");
            if (updates % 2 == (odd ? 1 : 0))
                play.Step(GameAction.Confirm, GameAction.Jump);
            else
                play.Step();
        }

        return updates;
    }

    /// <summary>An item's message is up for the same updates with every HUD, TAS SYNC on or off: the band keeps the cartridge's window's time.</summary>
    [Check]
    public void AMessageOnTheBandIsDismissedOnTheSameUpdateAsInTheBox()
    {
        int classic = Shown(HudStyles.Classic);
        Expect.Equal(classic, Shown(HudStyles.Floating), "with the FLOATING HUD");
        Expect.Equal(classic, Shown(Visor), "with the VISOR HUD");

        static int Shown(string style)
        {
            using GlitchPlay play = Standing(style);
            play.Session.RequestMessage("charge_beam", holdUpdates: 20);
            play.Step();
            int updates = 0;
            for (; play.Session.Mode is not PlayingMode; updates++)
            {
                if (updates == 600)
                    throw new CheckFailedException($"with the {style} HUD the message is still up after 600 updates.");
                if (updates % 2 == 0)
                    play.Step(GameAction.Confirm, GameAction.Jump);
                else
                    play.Step();
            }

            return updates;
        }
    }
}
