using Engine.Actors;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Looks;
using Engine.Tests;
using Engine.Ui;
using Engine.World;
using Game.Settings;
using Game.Tests.Glitches;
using Godot;

namespace Game.Tests.Looks;

/// <summary>What a look of a message is offered (#5468), by a look made for the check: which messages it is shown with, what it draws in the place of, and what it is told.</summary>
public sealed class MessageLookChecks
{
    private const string PlayedRoom = "rooms/brinstar/skree_boost.room", Entry = "ToRedTower";

    /// <summary>An item's message, a station's notice that asks nothing and one that asks.</summary>
    private const string Item = "speed_booster", Notice = "save_completed", Question = "save_confirmation";

    private const string Letters = """ "letters": { "depth": "on_message" } """;

    /// <summary>A game played with a look of a message whose pens are <paramref name="pens"/> and code <paramref name="code"/>.</summary>
    private static ModPlaying Playing(string code = "return {}", string pens = Letters)
    {
        var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, code, $$"""{ "of": "message", "pens": { {{pens}} }, "code": "looks/probe/look.luau" }"""));
        play.Enter(PlayedRoom, Entry);
        play.Run(2);
        return play;
    }

    /// <summary>Has <paramref name="message"/> shown over play, as the game shows it, and gives what shows it.</summary>
    private static ShownMessage Show(ModPlaying play, string message, int hold = 0)
    {
        if (message == Question)
            play.Session.RequestQuestion(message, static _ => { });
        else
            play.Session.RequestMessage(message, holdUpdates: hold);
        play.Until(static session => session.Mode is MessageBoxMode);
        return Shown(play);
    }

    private static ShownMessage Shown(ModPlaying play) =>
        play.Session.Mode.FindChild("MessageBox", recursive: true, owned: false) is MessageBox { Shown: { } shown } ? shown : throw new CheckFailedException("No message is shown.");

    private static MessageLooks? LooksOf(ShownMessage shown) => shown.FindChild("Looks", recursive: true, owned: false) as MessageLooks;

    private static BandWord[] WordsOf(ShownMessage shown) => [.. shown.FindChildren("*", "", recursive: true, owned: false).OfType<BandWord>()];

    /// <summary>Under each style of the HUD the look is shown with an item's message and a station's notice on the band, in the picture of its words, and with neither in the cartridge's box.</summary>
    [Check]
    public void ItIsShownWithAMessageOnTheBandUnderEachStyleOfTheHudAndNotWithTheCartridgesBox()
    {
        foreach (string style in new[] { HudStyles.Classic, HudStyles.Floating })
        {
            foreach (string message in new[] { Item, Notice, Question })
            {
                foreach (bool banners in new[] { true, false })
                {
                    using ModPlaying play = Playing();
                    new PlayerChoices(play.Session.Configuration).HudStyle = style;
                    new PlayerChoices(play.Session.Configuration).ModernBanners = banners;
                    ShownMessage shown = Show(play, message);
                    string said = $"\"{message}\" with the {style} HUD and MODERN BANNERS {(banners ? "on" : "off")}";
                    Expect.Equal(banners, shown is VisorBand, said);
                    MessageLooks? looks = LooksOf(shown);
                    Expect.Equal(banners, looks is not null, said);
                    if (looks is null)
                        continue;
                    Expect.True(looks.GetViewport() is SubViewport { Name: var picture } && picture == "Drawn", "its pens lie in the picture of the band's words");
                    Expect.True(looks.GetChild(0).GetNode("letters") is LookPen, "the look's pen is made");
                }
            }
        }
    }

    /// <summary>The band's words are drawn by the look that gives their function: hidden where it does not ask for the band's own, shown where it does, and all else of the band as it was.</summary>
    [Check]
    public void ItDrawsTheBandsWordsInTheirPlaceAndTheBandsOwnWhereItAsks()
    {
        foreach ((string code, bool own) in new[]
        {
            ("return { draw_message_words = function(self, message) self:pen('letters'):rect(0, 0, 4, 4) end }", false),
            ("return { draw_message_words = function(self, message) self:draw_base() end }", true),
            ("return {}", true),
        })
        {
            foreach (string message in new[] { Item, Question })
            {
                using ModPlaying play = Playing(code);
                ShownMessage shown = Show(play, message);
                BandWord[] words = WordsOf(shown);
                Expect.True(words.Length > 1 && words.All(word => word.Visible), "before the message opens its words are as they were laid");
                play.Run(20);
                Expect.True(words.All(word => word.Visible == own), $"with {code} the words of \"{message}\" are {(own ? "" : "not ")}drawn");
                Expect.True(words[0].GetParent().GetChildren().OfType<Control>().All(drawn => drawn is BandWord || drawn.Visible), "what is drawn among them stays the band's");
            }
        }
    }

    [Check]
    public void WhatALookOfAMessageMayNotHaveIsRefused()
    {
        foreach ((string data, string says) in new[]
        {
            (""" "pens": {}, "rooms": ["rooms/crateria/landing_site.room"] """, "names no rooms"),
            (""" "pens": { "one": { "depth": "on_hud" } } """, "is no depth a look of a message draws at"),
            (""" "pens": { "one": { "depth": "on_message", "reads_beneath": true } } """, "with nothing of the room beneath them"),
        })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return {}", $$"""{ "of": "message", {{data}} }"""));
            Room room = play.Enter(PlayedRoom, Entry);
            string told = "";
            try
            {
                MessageBoxStyle style = MessageBoxStyle.Read(play.Session.Content, play.Session.Definition.MessageBoxFile);
                play.Session.Definition.ShowsMessage(play.Session, Item, asks: false, style)?.Free();
            }
            catch (ContentException wrong)
            {
                told = wrong.Message;
            }

            Expect.True(told.Contains(says, StringComparison.Ordinal), told);
        }
    }

    /// <summary>What an item's message is told as: its lines, each letter where the band's own word has it and in its colour, the button's key among them; its hold, how long it has been shown, how far its lines are typed and its closing, at named updates.</summary>
    [Check]
    public void ItSeesTheMessageAsTheBandHasItNow()
    {
        using ModPlaying play = Playing();
        ShownMessage shown = Show(play, Item, hold: 40);
        SeenMessage seen = LooksOf(shown)!.Message;
        Expect.True(seen.IsItem, "it is an item's");
        IReadOnlyList<MessageLine> lines = seen.Lines;
        Expect.Equal("Title Use Description", string.Join(" ", lines.Select(line => line.Part).Distinct()));
        Expect.Equal("SPEEDBOOSTER", string.Concat(lines[0].Letters.Select(letter => letter.Text)));
        Expect.Equal("B", string.Join(" ", lines[1].Keys.Select(key => key.Letter)));
        BandWord[] words = WordsOf(shown);
        Vector2 corner = ((Control)words[0].GetParent()).Position;
        foreach (BandWord word in words)
        {
            MessageLetter first = lines.SelectMany(line => line.Letters).Single(letter => new Vector2((float)letter.X, (float)letter.Y) == corner + word.Position);
            Expect.Equal(LookColour.Of(word.Ink), first.Colour);
        }

        foreach (MessageLine line in lines)
        {
            Expect.True(line.Letters.All(letter => letter.X >= line.X && letter.X + letter.Width <= line.X + line.Width && letter.Top >= line.Y && letter.Top + letter.Height <= line.Y + line.Height), "its letters stand in their line");
            Expect.True(line.Letters.Zip(line.Letters.Skip(1)).All(two => two.First.X + two.First.Width <= two.Second.X), "from its left");
        }

        Expect.Equal((40, 0, false), (seen.HoldsFor, seen.ShownFor, seen.Closing));
        Expect.True(seen.Typed.Count == lines.Count && seen.Typed.All(typed => typed == 0), "nothing is typed before it shows");
        while (seen.ShownFor < 30)
            play.Run(1);
        Expect.True(seen.Typed[0] == 1 && seen.Typed[^1] == 0, $"thirty updates in the title is typed and the last line is not: {string.Join(" ", seen.Typed)}");
        while (seen.ShownFor < 90)
            play.Run(1);
        Expect.True(seen.Typed.All(typed => typed == 1) && !seen.Closing, "all is typed, and it waits for a press");
        play.Press(Engine.Input.GameAction.Confirm);
        Expect.True(seen.Closing, "a press has it close");
    }

    /// <summary>A line of the band is shown, and the glass dark under it, as far as the look that draws it said it reaches and no further, never less than its own, until the words are drawn again; when it is typed is as it was; and with a look that says nothing each line is as wide as the band's own words, as with no look where the message is too brief to be in the Chozo's script.</summary>
    [Check]
    public void ALineIsShownAsFarAsItsLookSaysItReachesAndTypedAsItWas()
    {
        const string Code = """
            return {
                step = function(self) if self:message():shown_for() == 60 then self:redraw() end end,
                draw_message_words = function(self, message)
                    if message:shown_for() < 60 then
                        self:reaches(1, 250)
                        self:reaches(3, message:lines()[3].x + 10)
                    end
                end,
            }
            """;
        using ModPlaying told = Playing(Code), plain = Playing("return { draw_message_words = function(self, message) end }"), none = new(ModPlaying.NewGame, static _ => { });
        none.Enter(PlayedRoom, Entry);
        none.Run(2);
        VisorBand[] bands = [.. new[] { told, plain, none }.Select(play => (VisorBand)Show(play, Item, hold: play == none ? 0 : 360))];
        Expect.True(LooksOf(bands[2]) is null, "one has no look");
        List<Rect2> own = bands[2].Revealed;
        int typing = 0;
        for (int update = 1; update < 120; update++)
        {
            foreach (ModPlaying play in new[] { told, plain, none })
                play.Run(1);
            Expect.Equal(string.Join(" ", bands[2].State.Typed), string.Join(" ", bands[0].State.Typed), "each line is typed as it was");
            typing += bands[0].State.Typed.Any(typed => typed is > 0 and < 1) ? 1 : 0;
            Expect.Equal(string.Join(" ", own), string.Join(" ", bands[1].Revealed), "a look that says nothing");
            Expect.Equal(bands[2].DarkUnder, bands[1].DarkUnder);
            if (bands[0].ShownFor == 0)
                continue;
            bool reaching = bands[0].ShownFor < 60;
            List<Rect2> wanted = [.. own];
            if (reaching)
                wanted[0] = new Rect2(own[0].Position, 250 - own[0].Position.X, own[0].Size.Y);
            Expect.Equal(string.Join(" ", wanted), string.Join(" ", bands[0].Revealed), $"{bands[0].ShownFor} updates in");
            Expect.Equal(reaching ? 250 : bands[2].DarkUnder.End.X, bands[0].DarkUnder.End.X);
        }

        Expect.True(typing > 10, "the lines were seen being typed");
    }

    /// <summary>How far a line reaches is said only as the words are drawn, and only of a line the message has.</summary>
    [Check]
    public void HowFarALineReachesIsSaidOnlyOfTheWordsAsTheyAreDrawn()
    {
        foreach ((string code, string says) in new[]
        {
            ("return { step = function(self) self:reaches(1, 200) end }", "only within draw_message_words"),
            ("return { draw_message_words = function(self, message) self:reaches(#message:lines() + 1, 200) end }", "The message has no line"),
            ("return { draw_message_words = function(self, message) self:reaches(0, 200) end }", "The message has no line"),
        })
        {
            using ModPlaying play = Playing(code);
            MessageBoxStyle style = MessageBoxStyle.Read(play.Session.Content, play.Session.Definition.MessageBoxFile);
            // A band no box shows is freed here: no box takes it to free, and Dispose would let go of its wrapper alone.
            var band = (VisorBand)play.Session.Definition.ShowsMessage(play.Session, Item, asks: false, style)!;
            string told = "";
            try
            {
                band.Open(0, 1, 10);
                band.Step();
            }
            catch (Engine.Scripting.ModCodeException wrong)
            {
                told = wrong.Message;
            }
            finally
            {
                band.Free();
            }

            Expect.True(told.Contains(says, StringComparison.Ordinal), told);
        }
    }
}
