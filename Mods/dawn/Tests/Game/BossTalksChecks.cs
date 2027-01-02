using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Engine.Values;
using Engine.World;
using Game.Loading;

namespace Game.Tests.Mods.Dawn;

/// <summary>Checks of the talks the Dawn mod's bosses have with her before they fight, had in the game itself.</summary>
public sealed class BossTalksChecks
{
    /// <summary>The style the talks are shown in.</summary>
    private const string Style = "messages/conversation.json";

    /// <summary>The most lines of words the box holds.</summary>
    private const int MostLines = 3;

    /// <summary>Each boss that talks: the conversation's name, the boss's room, a way into it and who speaks first.</summary>
    private static readonly (string Talk, string Room, string Entry, string Speaker)[] Bosses =
    [
        ("spore_spawn", "rooms/brinstar/spore_spawn.room", "ToSporeSpawnKihunters", "BELLADONNA"),
        ("kraid", "rooms/brinstar/kraid.room", "ToKraidEyeDoor", "LIZARD WOMAN"),
        ("botwoon", "rooms/maridia/botwoon.room", "ToBotwoonHallway", "LAMIA"),
        ("draygon", "rooms/maridia/draygon.room", "ToThePrecious", "SHELLY"),
        ("ridley", "rooms/norfair/ridley.room", "ToLowerNorfairFarming", "AURELIA"),
    ];

    /// <summary>The game begun in <paramref name="room"/> with the mod on, its talks with it or not.</summary>
    private static ModPlaying In(string room, string entry, params string[] options) =>
        new(() => GameLoad.OfNewGameIn(room, entry, [], static _ => { }), new ProjectMod("dawn", options));

    /// <summary>Each boss has her word as Dawn comes in, both of them pictured, and the room is played on once it is over.</summary>
    [Check]
    public void TheBossesOfBrinstarHaveAWordBeforeTheFight() => HaveAWord("spore_spawn", "kraid");

    /// <summary>The same of Maridia's.</summary>
    [Check]
    public void TheBossesOfMaridiaHaveAWordBeforeTheFight() => HaveAWord("botwoon", "draygon");

    /// <summary>The same of Ridley.</summary>
    [Check]
    public void RidleyHasAWordBeforeTheFight() => HaveAWord("ridley");

    /// <summary>Checks the word each of the bosses has.</summary>
    /// <param name="talks">The bosses, by their talks.</param>
    private static void HaveAWord(params string[] talks)
    {
        foreach ((string talk, string room, string entry, string speaker) in Bosses.Where(boss => talks.Contains(boss.Talk)))
        {
            using ModPlaying play = In(room, entry, "boss_talks");
            play.Until(static session => session.Mode is ConversationMode);
            var said = (ConversationMode)play.Session.Mode;
            Expect.Equal(speaker, said.Speaker);
            ConversationPart part = ConversationPart.AllOf(play.Session.Content, $"conversations/{talk}.json").Single(static one => one.ResourceName == "first");
            for (int line = 0; line < part.Lines.Length; line++)
            {
                Expect.Equal(part.Lines[line], said.Line);
                play.Press(GameAction.Confirm);
                play.Press(GameAction.Confirm);
            }

            Expect.True(play.Session.Mode is PlayingMode, $"{talk} leaves {play.Session.Mode.GetType().Name} in control");
            Expect.True(play.Session.HasHad($"conversations/{talk}.json"));

            // Come back to, as after a death, she says something else.
            play.Session.RequestConversation($"conversations/{talk}.json");
            play.Until(static session => session.Mode is ConversationMode);
            Expect.Equal($"dawn_{talk}_again_1", ((ConversationMode)play.Session.Mode).Line);
        }
    }

    /// <summary>The two stand as far apart as a wide display lets them and the style says, and the box they stand on reaches from side to side of it.</summary>
    [Check]
    public void TheyStandApartOnAWideDisplay()
    {
        using ModPlaying play = In("rooms/brinstar/kraid.room", "ToKraidEyeDoor", "boss_talks");
        play.Until(static session => session.Mode is ConversationMode);
        play.Press(GameAction.Confirm);
        play.Press(GameAction.Confirm);
        var said = (ConversationMode)play.Session.Mode;

        // A display with this much more of itself on each side of the standard screen, as a 16:9 one has.
        Godot.Viewport display = said.GetNode<Godot.ColorRect>("Conversation/Box").GetViewport();
        Godot.Transform2D was = display.CanvasTransform;
        display.CanvasTransform = was.Translated(new Godot.Vector2(71, 0));
        try
        {
            StandApart(play, said);
        }
        finally
        {
            display.CanvasTransform = was;
        }
    }

    /// <summary>Checks where the two in <paramref name="said"/> stand on the display as it is, once they have come in.</summary>
    private static void StandApart(ModPlaying play, ConversationMode said)
    {
        for (int update = 0; update < 30; update++)
            play.Step();
        ConversationSeatingData seating = play.Session.Content.Data<ConversationStyleData>(Style).Seating ?? throw new CheckFailedException("the style seats no one");
        var box = said.GetNode<Godot.ColorRect>("Conversation/Box");
        Godot.Rect2 whole = ScreenLayer.WholeDisplayAround(box);
        float beside = Math.Max(0, -whole.Position.X);
        foreach (string seat in new[] { "left", "right" })
        {
            var picture = said.GetNode<Godot.TextureRect>($"Conversation/Seats/{seat}");
            ConversationSeatData place = seating.Seats[seat];
            Expect.Equal(place.X + Math.Clamp(place.MovesOut ?? 0, -beside, beside), picture.Position.X + picture.Size.X / 2);
        }

        Expect.Equal(whole.Size.X, box.Size.X);
        Expect.True(beside > 0, $"the display is wider than the standard screen, by {beside} a side");
    }

    /// <summary>With the mod's talks off, a boss says nothing.</summary>
    [Check]
    public void WithTheTalksOffTheFightBeginsAsItDoes()
    {
        using ModPlaying play = In("rooms/brinstar/kraid.room", "ToKraidEyeDoor");
        play.Until(static session => session.RoomInPlay is not null);
        for (int update = 0; update < 30; update++)
        {
            play.Step();
            Expect.True(play.Session.Mode is not ConversationMode, "a conversation is had");
        }
    }

    /// <summary>In every language of the game, every line of every talk fits the box, and every picture named is there.</summary>
    [Check]
    public void EveryLineFitsTheBoxInEveryLanguage()
    {
        using ModPlaying play = In("rooms/brinstar/kraid.room", "ToKraidEyeDoor", "boss_talks");
        play.Until(static session => session.RoomInPlay is not null);
        Engine.Content.ContentLibrary content = play.Session.Content;
        ConversationStyleData style = content.Data<ConversationStyleData>(Style);
        ConversationSeatingData seating = style.Seating ?? throw new CheckFailedException("the style seats no one");
        LetterFont font = LetterFont.Read(content, style.Font);
        int width = style.WordsWidth ?? throw new CheckFailedException("the style gives the words no width");
        foreach (string language in play.Session.Languages)
        {
            GameText text = GameText.Read(content, $"languages/{language}.json");
            foreach ((string talk, _, _, _) in Bosses)
            {
                foreach (ConversationPart part in ConversationPart.AllOf(content, $"conversations/{talk}.json"))
                {
                    foreach (string line in part.Lines)
                    {
                        string[] lines = font.Wrapped(text.Get(line), width).Split('\n');
                        Expect.True(lines.Length <= MostLines, $"{language}'s {line} takes {lines.Length} lines");
                        foreach (string words in lines)
                            Expect.True(font.WidthOf(words) <= width, $"{language}'s {line} is {font.WidthOf(words)} wide: {words}");
                    }

                    foreach (string by in part.SaidBy)
                    {
                        string[] named = by.Split(' ');
                        Expect.True(content.Has(seating.Speakers[named[0]].Portraits[named.Length > 1 ? named[1] : "neutral"]), $"{by} has no picture");
                    }
                }
            }

            foreach (ConversationSpeakerData speaker in seating.Speakers.Values)
                Expect.True(text.Has(speaker.Name), $"{language} has no {speaker.Name}");
        }
    }
}
