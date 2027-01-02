using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Tests;
using Engine.Ui;
using Game.Settings;
using Game.Tests.Looks;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// An item's words on the band of MODERN BANNERS as they are first read (<see cref="ChozoScript"/>, #5402, #5403): in the Chozo's script as
/// they are typed, laid as the script's font lays it, then decoding on the updates the pull request has each letter do, and ending in the
/// band's own words; with less motion at once; from the first where the message is brief; a notice never; and play is as with the
/// cartridge's box.
/// </summary>
public sealed class ChozoScriptChecks
{
    private const string Room = "rooms/brinstar/skree_boost.room", Entry = "ToRedTower";

    /// <summary>The longest of the items' messages, whose use names a button, and how long an item's message is held.</summary>
    private const string Item = "speed_booster";
    private const int Hold = 360;

    /// <summary>When the caret begins, in updates since the band first showed, as the pull request has it.</summary>
    private const int Begins = 45;

    /// <summary>A game played with no mod.</summary>
    private static ModPlaying Playing() => Begun(new ModPlaying(ModPlaying.NewGame));

    /// <summary>A game played with a look of a message whose code is <paramref name="code"/>: with one that draws nothing the band draws its own words, and what the look is told of them says where the band has each.</summary>
    private static ModPlaying Looked(string code = "return {}") =>
        Begun(new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, code, """{ "of": "message", "pens": { "letters": { "depth": "on_message" } }, "code": "looks/probe/look.luau" }""")));

    private static ModPlaying Begun(ModPlaying play)
    {
        new PlayerChoices(play.Session.Configuration).TasSync = false;
        play.Enter(Room, Entry);
        play.Run(2);
        return play;
    }

    private static VisorBand Show(ModPlaying play, string message = Item, int hold = Hold)
    {
        play.Session.RequestMessage(message, holdUpdates: hold);
        play.Until(static session => session.Mode is MessageBoxMode);
        return ((MessageBox)play.Session.Mode.FindChild("MessageBox", recursive: true, owned: false)).Shown as VisorBand ?? throw new CheckFailedException("The message is on no band.");
    }

    private static MessageLooks LooksOf(VisorBand band) => band.FindChild("Looks", recursive: true, owned: false) as MessageLooks ?? throw new CheckFailedException("No look is shown with the message.");

    private static ChozoScript ScriptOf(VisorBand band) => band.FindChild("ChozoScript", recursive: true, owned: false) as ChozoScript ?? throw new CheckFailedException("The band has nothing of the Chozo's script.");

    /// <summary>What the band's words are laid on, whose place is the corner of the words.</summary>
    private static Control ColumnOf(VisorBand band) => (Control)band.FindChild("Words", recursive: true, owned: false);

    /// <summary>What the band draws among its words, as the keys of buttons.</summary>
    private static Control[] AmongWords(VisorBand band) => [.. ColumnOf(band).GetChildren().OfType<Control>().Where(drawn => drawn is not BandWord)];

    /// <summary>A band made with the message, as the game makes it, opened and held long enough to be decoded, without the game played under it.</summary>
    private static VisorBand Opened(ModPlaying play, string message)
    {
        MessageBoxStyle style = MessageBoxStyle.Read(play.Session.Content, play.Session.Definition.MessageBoxFile);
        VisorBand band = play.Session.Definition.ShowsMessage(play.Session, message, asks: false, style) as VisorBand ?? throw new CheckFailedException($"\"{message}\" is on no band.");
        band.Holds(Hold);
        band.Open(0, 1, 10);
        return band;
    }

    /// <summary>The items' messages of the language played in.</summary>
    private static string[] Messages(ModPlaying play) =>
        [.. play.Session.Text.Names.Where(name => name.EndsWith("_description", StringComparison.Ordinal)).Select(name => name[..^"_description".Length]).Where(name => play.Session.Text.Has(name + "_title")).Order(StringComparer.Ordinal)];

    private static bool ShowsItsOwn(VisorBand band)
    {
        BandWord[] words = [.. band.FindChildren("*", "", recursive: true, owned: false).OfType<BandWord>()];
        Expect.True(words.All(word => word.Visible == words[0].Visible), "all of the band's words are shown or none");
        if (band.FindChild("ChozoScript", recursive: true, owned: false) is ChozoScript script)
            Expect.True(script.Visible != words[0].Visible, "the script is shown or the band's words, and never both");
        return words[0].Visible;
    }

    private static void StepTo(ModPlaying play, VisorBand band, int update)
    {
        while (band.ShownFor < update)
            play.Run(1);
        Expect.Equal(update, band.ShownFor);
    }

    /// <summary>What a letter shows, as the pull request names it.</summary>
    private enum Shows
    {
        Glyph,
        Caret,
        Letter,
    }

    /// <summary>
    /// The pull request's own working out (<c>ChozoScript</c>): what the letter or key at so far along its line, so far down and so wide
    /// shows so many updates after the caret begins.
    /// </summary>
    private sealed class PullRequests
    {
        private readonly (float Top, float Before)[] _titleLines;
        private readonly float _titleSpeed, _restAcross, _restTop, _restBottom;
        private readonly int _restBegins, _lag;

        public PullRequests(IReadOnlyList<MessageLine> lines)
        {
            MessageLine[] title = [.. lines.Where(line => line.Part != MessagePart.Description)], rest = [.. lines.Where(line => line.Part == MessagePart.Description)];
            float before = 0;
            _titleLines = new (float, float)[title.Length];
            for (int line = 0; line < title.Length; line++)
                (_titleLines[line], before) = (((float)title[line].Y, before), before + (float)title[line].Width);
            _titleSpeed = Math.Max(1f, before) / 48;
            _restBegins = (int)Math.Ceiling(_titleLines[^1].Before / _titleSpeed);
            _lag = Math.Min(36, 6 * Math.Max(0, rest.Length - 1));
            if (rest.Length > 0)
                (_restAcross, _restTop, _restBottom) = ((float)rest.Max(line => line.Width), (float)rest[0].Y, (float)(rest[^1].Y + rest[^1].Height));
            Ends = rest.Length == 0 ? 48 : Math.Max(48, _restBegins + 36 + _lag);
        }

        public int Ends { get; }

        public Shows At(int since, bool title, double x, double y, double width)
        {
            float front;
            if (since < 0)
                return Shows.Glyph;
            if (title)
                front = since * _titleSpeed - _titleLines.MinBy(line => Math.Abs(line.Top - (float)y)).Before;
            else
            {
                int lag = (int)(Math.Max(0, (float)y - _restTop) * _lag / Math.Max(1, _restBottom - _restTop));
                int swept = since - _restBegins - lag;
                front = swept < 0 ? float.NegativeInfinity : swept * _restAcross / 36;
            }

            return front >= x + width ? Shows.Letter : title && front >= x ? Shows.Caret : Shows.Glyph;
        }
    }

    /// <summary>A letter or a button's key of a line, as the band has it, or neither, for another picture it draws there, which lies as far as the next begins; and whether a new word begins with it.</summary>
    private sealed record Thing(MessageLetter? Letter, MessageKey? Key, double X, double Width, bool Apart)
    {
        public static Thing[] On(VisorBand band, MessageLine line)
        {
            var things = new List<Thing>();
            IEnumerable<Thing> others = AmongWords(band).Select(drawn => ColumnOf(band).Position + drawn.Position)
                .Where(at => at.Y >= line.Y && at.Y < line.Y + line.Height && !line.Keys.Any(key => key.X == at.X))
                .Select(at => new Thing(null, null, at.X, line.Letters.Select(letter => letter.X).Concat(line.Keys.Select(key => key.X)).Append(line.X + line.Width).Where(x => x > at.X).Min() - at.X, false));
            foreach (Thing thing in others.Concat(line.Letters.Select(letter => new Thing(letter, null, letter.X, letter.Width, false)).Concat(line.Keys.Select(key => new Thing(null, key, key.X, key.Width, false)))).OrderBy(thing => thing.X))
                things.Add(thing with { Apart = things.Count > 0 && thing.X > things[^1].X + things[^1].Width });
            return [.. things];
        }
    }

    /// <summary>What is drawn of a line, where along it: a glyph of the script by its character, a key as "[]", the caret as "_", and a letter read as itself after a "=".</summary>
    private sealed record Mark(string Said, double X, double Width);

    /// <summary>The script's own font, and what it has of the characters of the game's letterings.</summary>
    private sealed class Script(ContentLibrary content)
    {
        private readonly FontFile _font = content.LoadFont(ChozoScript.ScriptFont);

        public double Space => Advance(" ");

        /// <summary>What a thing is in the script: a key's mark, or a letter's glyph; none for what it has nothing for.</summary>
        public string? Of(Thing thing) => thing.Key is not null ? "[]" : thing.Letter is { } letter ? GlyphOf(letter.Text) : null;

        /// <summary>The glyph a character is in the script: its own, or its letter's without the accent; none where the script has neither.</summary>
        public string? GlyphOf(string character) =>
            _font.HasChar(character[0]) ? character : character.Normalize(System.Text.NormalizationForm.FormD)[..1] is var plain && _font.HasChar(plain[0]) ? plain : null;

        public double Advance(string glyph) => _font.GetCharSize(glyph[0], 16).X;
    }

    /// <summary>All that is drawn in the place of the band's words, line by line and from the left, each glyph as tall as its line's letters and on their foot, and no more than that.</summary>
    private static Mark[][] MarksOf(VisorBand band, IReadOnlyList<MessageLine> lines, Script script)
    {
        IReadOnlyList<ChozoMark> drawn = ScriptOf(band).Marks;
        Vector2 corner = ColumnOf(band).Position;
        int counted = 0;
        Mark[][] marks = [.. lines.Select(line =>
        {
            var on = new List<Mark>();
            MessageLetter first = line.Letters[0];
            foreach (ChozoMark each in drawn)
            {
                Rect2 at = each.Place with { Position = each.Place.Position + corner };
                switch (each.Drawn)
                {
                    case ChozoDrawn.Glyph when at.End.Y == (float)(first.Top + first.Height):
                        Expect.Equal((float)first.Height, at.Size.Y);
                        string glyph = each.Character!.Value.ToString();
                        on.Add(new Mark(glyph, at.Position.X, script.Advance(glyph) * first.Height / 10));
                        break;
                    case ChozoDrawn.Letter when at.Position.Y == (float)first.Y:
                        on.Add(new Mark($"={each.Character}", at.Position.X, line.Letters.Single(letter => (float)letter.X == at.Position.X).Width));
                        break;
                    case ChozoDrawn.Key when line.Keys.Any(key => at.Position.Y == (float)key.Y && at.Size == new Vector2((float)key.Width, (float)key.Height)):
                        on.Add(new Mark("[]", at.Position.X, at.Size.X));
                        break;
                    case ChozoDrawn.Caret when at.Position.Y == (float)first.Top && at.Size.Y == (float)first.Height:
                        on.Add(new Mark("_", at.Position.X, at.Size.X + 1));
                        break;
                    default:
                        continue;
                }

                counted++;
            }

            return on.OrderBy(mark => mark.X).ToArray();
        })];
        Expect.Equal(drawn.Count, counted, "nothing else is drawn");
        return marks;
    }

    private static void Near(double wanted, double found, string said) => Expect.True(Math.Abs(wanted - found) < 0.01, $"{said}: {found} where {wanted} was wanted");

    /// <summary>
    /// In every language each item's message, before its caret begins, is laid by the script's font: from where the band's line begins, every
    /// character the script has a glyph of as that glyph, the small lettering's I, L and Y among them, all of a line of one size, each
    /// as far from the last as the font has it and two words by the font's space; a character it has none of is not there and takes no
    /// room, nor does a picture the band draws among them, as an item's icon or a key's name, which is hidden; a button's key stands among
    /// them as a word does; and the band shows each line as far as the script goes.
    /// </summary>
    [Check]
    public void EachLineIsLaidAsTheScriptsFontLaysIt() => LaidAsTheFontLays("english", "french", "german");

    /// <summary>The same of the other languages.</summary>
    [Check]
    public void EachLineIsLaidAsTheScriptsFontLaysItInTheOtherLanguages() => LaidAsTheFontLays("italian", "spanish", "brazilian_portuguese");

    /// <summary>Checks where the script's font lays each mark of each line of the messages.</summary>
    /// <param name="languages">The languages they are read in.</param>
    private static void LaidAsTheFontLays(params string[] languages)
    {
        int glyphs = 0, leftOut = 0, small = 0, pictures = 0;
        foreach (string language in languages)
        {
            using ModPlaying play = Looked();
            new PlayerChoices(play.Session.Configuration).Language = language;
            var script = new Script(play.Session.Content);
            foreach (string message in Messages(play))
            {
                VisorBand band = Opened(play, message);
                using var freed = new FreedNode(band);
                IReadOnlyList<MessageLine> lines = LooksOf(band).Message.Lines;
                Mark[][] marks = MarksOf(band, lines, script);
                List<Rect2> shown = [.. band.Revealed.Where(row => row.Size.Y >= 3)];
                for (int at = 0; at < lines.Count; at++)
                {
                    MessageLine line = lines[at];
                    string said = $"{language} \"{message}\" line {at + 1}";
                    double scale = line.Letters[0].Height / 10, along = line.X;
                    bool apart = false;
                    int mark = 0;
                    foreach (Thing thing in Thing.On(band, line))
                    {
                        apart |= thing.Apart;
                        string? glyph = script.Of(thing);
                        if (thing.Letter is null)
                            Expect.True(IsHidden(band, line, thing), $"{said}: what the band has at {thing.X} is hidden");
                        if (glyph is null)
                        {
                            leftOut += thing.Letter is null ? 0 : 1;
                            pictures += thing.Letter is null ? 1 : 0;
                            continue;
                        }

                        if (apart && mark > 0)
                            along += script.Space * scale;
                        Expect.Equal(glyph, marks[at][mark].Said, $"{said}, its mark {mark}");
                        Near(along, marks[at][mark].X, $"{said}, \"{glyph}\" at {mark}");
                        along += thing.Key?.Width ?? script.Advance(glyph) * scale;
                        (apart, mark) = (false, mark + 1);
                        glyphs++;
                        if (line.Part == MessagePart.Description && glyph is "I" or "L" or "Y")
                            small++;
                    }

                    Expect.Equal(mark, marks[at].Length, said);
                    Near(Math.Max(along, line.X + line.Width), shown[at].End.X, $"{said} is shown as far as it goes");
                    Expect.True(band.DarkUnder.End.X >= shown[at].End.X - 0.01, $"{said} lies on dark glass");
                }
            }
        }

        GD.Print($"[chozo] {glyphs} glyphs and keys laid, {small} of them a small I, L or Y, {leftOut} characters left out, {pictures} pictures among the words");
        Expect.True(glyphs > 5000 && small > 500 && leftOut > 0 && pictures > 0, "the messages have all of them");
    }

    /// <summary>Whether a key or a picture of the band's is hidden.</summary>
    private static bool IsHidden(VisorBand band, MessageLine line, Thing thing) =>
        !AmongWords(band).Single(drawn => ColumnOf(band).Position + drawn.Position is var at && at.X == (float)thing.X && at.Y >= line.Y && at.Y < line.Y + line.Height).Visible;

    /// <summary>
    /// On every update of the longest message, and of the one with a button's key in its description in three languages, each letter and key shows
    /// as the pull request has it: in the script until the caret begins, then under the caret or the wave, and all in the band's own words
    /// from the update the sweeps end. What is read, and the caret, stand at the band's places; the script still to be read goes on after them,
    /// where it was laid or further on where they reach it, as the font has it, and nothing lies over anything. The key stands among the
    /// script until it is read, the band's own hidden, and is then the band's.
    /// </summary>
    [Check]
    public void EachLetterTurnsOnTheUpdateThePullRequestHasItTurnAndTheScriptGoesOnAfterIt()
    {
        foreach ((string language, string message) in new[] { ("english", Item), ("english", "space_jump"), ("french", "space_jump"), ("spanish", "space_jump"), ("english", "missile_tank") })
        {
            using ModPlaying play = Looked();
            new PlayerChoices(play.Session.Configuration).Language = language;
            var script = new Script(play.Session.Content);
            VisorBand band = Opened(play, message);
            using var freed = new FreedNode(band);
            SeenMessage seen = LooksOf(band).Message;
            IReadOnlyList<MessageLine> lines = seen.Lines;
            Thing[][] things = [.. lines.Select(line => Thing.On(band, line))];
            var asks = new PullRequests(lines);
            Mark[][] laid = MarksOf(band, lines, script);
            Expect.True(lines.Sum(line => line.Keys.Count) > 0, "a button's key is among its words");
            var said = new Dictionary<int, string>();
            bool keyRead = false;
            for (int update = 1; update <= Begins + asks.Ends + 5; update++)
            {
                band.Step();
                int since = update - Begins;
                Expect.Equal(since >= asks.Ends, ShowsItsOwn(band), $"{language} \"{message}\" {since} updates after the caret begins");
                if (since >= asks.Ends)
                {
                    Expect.Equal(0, ScriptOf(band).Marks.Count + AmongWords(band).Count(drawn => !drawn.Visible));
                    Expect.True(band.Revealed.Where(row => row.Size.Y >= 3).Zip(lines).All(row => row.First.End.X == (float)(row.Second.X + row.Second.Width)), "each line is shown as far as the band's own words go");
                    continue;
                }

                Mark[][] marks = MarksOf(band, lines, script);
                int unread = 0;
                var words = new System.Text.StringBuilder();
                for (int at = 0; at < lines.Count; at++)
                {
                    MessageLine line = lines[at];
                    bool title = line.Part != MessagePart.Description;
                    double scale = line.Letters[0].Height / 10;
                    string where = $"{language} \"{message}\" line {at + 1}, {since} updates after the caret begins";
                    int mark = 0, glyph = 0;
                    // Where the script goes on: after the last of it there is, once some is.
                    double? along = null;
                    bool apart = false, waits = false;
                    foreach (Thing thing in things[at])
                    {
                        apart |= thing.Apart;
                        // A key among a line's letters is swept with them.
                        Shows wanted = asks.At(since, title, thing.X - line.X, line.Letters[0].Y, thing.Width);
                        string? inScript = script.Of(thing);
                        int own = inScript is null ? -1 : glyph++;
                        words.Append(wanted switch { Shows.Glyph => inScript is null ? '-' : '#', Shows.Caret => '_', _ => thing.Letter?.Text[0] ?? '^' });
                        if (thing.Letter is null)
                        {
                            Expect.Equal(wanted == Shows.Glyph, IsHidden(band, line, thing), $"{where}: what the band has at {thing.X} is hidden until it is read");
                            unread += wanted == Shows.Glyph ? 1 : 0;
                        }

                        if (wanted == Shows.Glyph)
                        {
                            if (own < 0)
                            {
                                // Nothing is there, and the script after it stands where it would, or where it was laid.
                                if (along is null && glyph < laid[at].Length)
                                    (along, waits) = (Math.Max(thing.X, laid[at][glyph].X), true);
                                continue;
                            }

                            Expect.Equal(inScript!, marks[at][mark].Said, where);
                            along = along is null ? Math.Max(thing.X, laid[at][own].X) : along.Value + (apart && !waits ? script.Space * scale : 0);
                            Near(along.Value, marks[at][mark].X, $"{where}, \"{inScript}\"");
                            along += thing.Key?.Width ?? script.Advance(inScript!) * scale;
                            (apart, waits) = (false, false);
                            mark++;
                        }
                        else if (thing.Key is not null)
                        {
                            keyRead |= wanted == Shows.Letter;
                            if (wanted == Shows.Caret)
                                Expect.Equal(new Mark("[]", thing.X, thing.Width), marks[at][mark++], $"{where}: a blank key under the caret");
                        }
                        else if (thing.Letter is not null)
                            Expect.Equal(new Mark(wanted == Shows.Caret ? "_" : $"={thing.Letter.Text}", thing.X, thing.Width), marks[at][mark++], where);
                    }

                    Expect.Equal(mark, marks[at].Length, where);
                    for (int next = 1; next < marks[at].Length; next++)
                        Expect.True(marks[at][next].X >= marks[at][next - 1].X + marks[at][next - 1].Width - 0.01, $"{where}: \"{marks[at][next].Said}\" lies over \"{marks[at][next - 1].Said}\"");
                    // A key that is read is the band's own, and is not drawn over.
                    foreach (Thing read in things[at].Where(thing => thing.Key is not null && asks.At(since, title, thing.X - line.X, line.Letters[0].Y, thing.Width) == Shows.Letter))
                        Expect.False(marks[at].Any(drawn => drawn.X < read.X + read.Width - 0.01 && drawn.X + drawn.Width > read.X + 0.01), $"{where}: something lies over the key once it is read");
                    words.Append(' ');
                }

                Expect.Equal(unread, AmongWords(band).Count(drawn => !drawn.Visible), "nothing else is hidden");
                Expect.Equal(lines.Sum(line => line.Keys.Count(key => key.Letter is not null && asks.At(since, line.Part != MessagePart.Description, key.X - line.X, line.Letters[0].Y, key.Width) == Shows.Glyph)), ScriptOf(band).Marks.Count(mark => mark is { Drawn: ChozoDrawn.Key, Character: not null }), "the glyph is cut out of each");
                said[since] = words.ToString();
            }

            Expect.True(keyRead, "the key was read before all was");
            Expect.True(said[-1].All(shown => shown is '#' or ' ' or '-'), $"in the script the update before the caret begins: {said[-1]}");
            if (message != Item)
                continue;
            Expect.True(said[0].StartsWith("_###########", StringComparison.Ordinal), $"the caret over the first letter as it begins: {said[0]}");
            Expect.True(said[12].StartsWith("SPEED", StringComparison.Ordinal) && said[12].Contains('_', StringComparison.Ordinal) && said[12].Contains('#', StringComparison.Ordinal), $"mid-decode twelve updates on: {said[12]}");
            Expect.Equal(90, asks.Ends, "Speed Booster is read 90 updates after its caret begins, 135 after its band shows");
        }
    }

    /// <summary>Each letter that is read, before the band draws its own words, is in the colour the band draws them in.</summary>
    [Check]
    public void EachLetterReadIsDrawnInTheColourOfTheBandsWords()
    {
        using ModPlaying play = Playing();
        VisorBand band = Opened(play, Item);
        using var freed = new FreedNode(band);
        // By now some of the description is read, whose small lettering is black of itself (#5749), and some is not.
        for (int update = 0; update < Begins + 50; update++)
            band.Step();
        Label[] read = [.. ScriptOf(band).FindChildren("Layer*", "Label", recursive: true, owned: false).Cast<Label>().Where(label => ((CanvasItem)label.GetParent()).Visible)];
        Color[] words = [.. ColumnOf(band).GetChildren().OfType<BandWord>().Select(word => word.Ink).Distinct()];
        Expect.True(read.Length > 60, $"{read.Length} letters are read");
        Expect.True(read.All(label => words.Contains(label.LabelSettings.FontColor)), "each is in the colour of the band's words");
    }

    /// <summary>In the lines of the Space Jump's message that name a button, the key stands a space after the script before it, and the script goes on a space after it.</summary>
    [Check]
    public void TheKeyStandsAWordsSpaceFromTheScriptOnEitherSide()
    {
        foreach (string language in new[] { "english", "french", "spanish" })
        {
            using ModPlaying play = Looked();
            new PlayerChoices(play.Session.Configuration).Language = language;
            var script = new Script(play.Session.Content);
            VisorBand band = Opened(play, "space_jump");
            using var freed = new FreedNode(band);
            IReadOnlyList<MessageLine> lines = LooksOf(band).Message.Lines;
            int at = Enumerable.Range(0, lines.Count).Single(line => lines[line].Keys.Count == 1);
            Mark[] marks = MarksOf(band, lines, script)[at];
            int key = Array.FindIndex(marks, mark => mark.Said == "[]");
            double space = script.Space * lines[at].Letters[0].Height / 10;
            Near(marks[key - 1].X + marks[key - 1].Width + space, marks[key].X, $"{language}: the key");
            Near(marks[key].X + marks[key].Width + space, marks[key + 1].X, $"{language}: what follows the key");
            while (band.ShownFor < 134)
                band.Step();
            Expect.True(AmongWords(band).All(drawn => drawn.Visible), $"{language}: once read the key is the band's own");
        }
    }

    /// <summary>With REDUCED MOTION on, the words are in the script until the update the caret would begin and are read on it, all at once; and a message too brief for the sweeps is the band's own from its first update.</summary>
    [Check]
    public void WithLessMotionTheWordsTurnAtOnceAndABriefMessageIsReadFromTheFirst()
    {
        using ModPlaying still = Playing();
        new PlayerChoices(still.Session.Configuration).ReducedMotion = true;
        VisorBand band = Show(still);
        StepTo(still, band, Begins - 1);
        Expect.False(ShowsItsOwn(band));
        StepTo(still, band, Begins);
        Expect.True(ShowsItsOwn(band), "read at once as the lines are typed");

        // The sweeps of this message end 135 updates after the band shows: one held a single update less is brief.
        foreach ((int hold, bool own) in new[] { (NoItemFanfare.MessageHoldUpdates, true), (134, true), (135, false) })
        {
            using ModPlaying play = Playing();
            band = Show(play, hold: hold);
            foreach (int update in new[] { 1, 30, 50 })
            {
                StepTo(play, band, update);
                Expect.Equal(own, ShowsItsOwn(band), $"held {hold} updates, {update} updates in");
            }
        }
    }

    /// <summary>However long it is held.</summary>
    [Check]
    public void AStationsNoticeIsNeverInTheScript()
    {
        using ModPlaying play = Playing();
        VisorBand band = Show(play, "save_completed");
        for (int update = 1; update < 60; update++)
        {
            StepTo(play, band, update);
            Expect.True(ShowsItsOwn(band) && band.FindChild("ChozoScript", recursive: true, owned: false) is null, $"{update} updates in the notice is the band's own");
        }
    }

    /// <summary>It is shown whatever the HUD, a mod's style among them.</summary>
    [Check]
    public void ItIsShownUnderEachStyleOfTheHud()
    {
        foreach (string style in new[] { HudStyles.Classic, HudStyles.Floating, MadeHud.Style })
        {
            using ModPlaying play = Begun(new ModPlaying(ModPlaying.NewGame, MadeHud.Install));
            new PlayerChoices(play.Session.Configuration).HudStyle = style;
            play.Run(2);
            Expect.Equal(style, play.Session.Service<HudStyles>().Chosen(play.Session));
            VisorBand band = Show(play);
            StepTo(play, band, 30);
            Expect.False(ShowsItsOwn(band));
        }
    }

    /// <summary>A mod's look that draws the message's words draws them in the place of the script, the keys among them the band's own; and one that asks for the band's has the script, decoding.</summary>
    [Check]
    public void AModsLookTakesTheWordsFromTheScriptOrHasItDrawn()
    {
        foreach ((string code, bool own) in new[]
        {
            ("return { draw_message_words = function(self, message) self:pen('letters'):rect(0, 0, 4, 4) end }", false),
            ("return { draw_message_words = function(self, message) self:draw_base() end }", true),
        })
        {
            using ModPlaying play = Looked(code);
            VisorBand band = Show(play);
            foreach (int update in new[] { 10, Begins + 12 })
            {
                StepTo(play, band, update);
                string said = $"with {code}, {update} updates in";
                Expect.Equal(own, ScriptOf(band).Visible, said);
                Expect.True(band.FindChildren("*", "", recursive: true, owned: false).OfType<BandWord>().All(word => !word.Visible), said);
                Control[] among = AmongWords(band);
                Expect.True(among.Length > 0 && among.All(drawn => drawn.Visible != own), $"{said}: the key is the band's own only where the look draws the words");
            }

            StepTo(play, band, 135);
            Expect.False(ScriptOf(band).Visible, "all is read");
            Expect.True(band.FindChildren("*", "", recursive: true, owned: false).OfType<BandWord>().All(word => word.Visible == own), $"with {code}, once all is read");
        }
    }

    /// <summary>An item's message takes the same updates with MODERN BANNERS on as off, dismissed as soon as it can be, and Samus's place on each and the game's next random number are the same.</summary>
    [Check]
    public void PlayIsTheSameWithModernBannersOnAndOff()
    {
        var told = new List<string>();
        foreach (bool on in new[] { true, false })
        {
            using ModPlaying play = Playing();
            new PlayerChoices(play.Session.Configuration).ModernBanners = on;
            play.Session.RequestMessage(Item, holdUpdates: Hold);
            var modes = new System.Text.StringBuilder();
            var places = new System.Text.StringBuilder();
            for (int update = 0; update < 600; update++)
            {
                play.Session.Step(new GameInput([GameAction.Confirm], []));
                modes.Append(play.Session.Mode is MessageBoxMode ? 'm' : 'p');
                places.Append(play.Session.Player.Position).Append(' ');
            }

            Expect.True(modes.ToString().Count(mode => mode == 'm') > Hold, "the message was shown and held");
            told.Add($"{modes} {places}{play.Session.Player.Velocity} {play.Session.PlayedUpdates} {play.Session.Random.Next()}");
        }

        Expect.Equal(told[1], told[0]);
    }
}
