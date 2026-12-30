using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;
using static Game.Menus.ModernFit;

namespace Game.Menus;

/// <content>
/// What the row chosen is for, beside or under the rows: its words, its picture and its help.
/// </content>
internal sealed partial class ModernPage
{
    /// <summary>What the row chosen is for: beside the rows, under its name and ending over the corner's buttons; or under them.</summary>
    private void DrawAbout()
    {
        ReadFrom = float.MaxValue;
        ModernLiveRoom live = _said.GetChild<ModernLiveRoom>(0);
        live.Visible = false;
        if (_sheet is not { Asks: false } sheet || _topAt is not null || (sheet.OnTabs ? sheet.OfTab : sheet.Row >= 0 && sheet.Row < sheet.Rows.Count ? sheet.Rows[sheet.Row] : null) is not { } row || !_aboutPlace.HasArea())
            return;
        // Its night keeps its place too, whether or not this row has anything said of it.
        if (sheet.AboutStays && _display.Size.X >= 360)
            ReadFrom = AboutFrom(sheet, 0) - 16;
        if (row.Help is { } help && !(row.Held && _display.Size.X < 360))
        {
            // It keeps its place at the foot from one of its rows to the next.
            LiveScene? scene = _display.Size.X >= 360 && live.Plays(help.Scene) ? help.Scene : null;
            float under = DrawHelp(sheet, row, help, scene?.Kept ?? 0) + 1, end = _aboutPlace.End.Y + 5;
            if (scene is null || Math.Min(scene.Tall, end - under) is not (>= LiveScene.Least and var tall))
                return;
            var place = new Rect2(_aboutPlace.Position.X, end - tall, _aboutPlace.Size.X, tall);
            (live.Scene, live.Filter, live.Position, live.Size, live.Visible) = (scene, null, place.Position, place.Size, true);
            return;
        }

        LiveScene? played = sheet.AboutStays && live.Plays(row.Scene) ? row.Scene : null;
        bool comes = played is null && sheet.AboutStays && row.SceneComes && live.Allowed, plays = played is not null || comes;
        bool pictured = plays || row.Picture is not null;
        if (row.About is not { Length: > 0 } && !pictured)
            return;
        string about = row.About ?? "";
        if (_display.Size.X < 360)
        {
            SayLines(_said, _theme.Regular, about, SmallSize, _theme.Muted, _aboutPlace, Math.Max(3, sheet.AboutLines));
            return;
        }

        // The page of one thing has its name as the heading, which is not said again.
        string title = row.AboutTitle ?? row.Name;
        bool titled = title != sheet.Heading;
        // As much is said as there is room for over what is played or shown, and no sentence is broken off.
        float over = _aboutPlace.End.Y - AboutFrom(sheet, 0) + (titled ? 0 : 12) - (plays ? (played?.Kept ?? LiveScene.KeptToCome) + 2 : pictured ? PictureKept : 0);
        int most = sheet.AboutStays ? Math.Max(2, (int)(over / 9.5f)) : pictured ? 5 : 12;
        about = WholeSentences(_theme.Regular, about, SmallSize, _aboutPlace.Size.X, most);
        int lines = LinesOf(about, _aboutPlace.Size.X, most);
        float y = AboutFrom(sheet, lines * 9.5f) - (sheet.AboutStays && !titled ? 12 : 0);
        SayLines(_said, _theme.Regular, about, SmallSize, _theme.Muted, new Rect2(_aboutPlace.Position.X, y, _aboutPlace.Size.X, lines * 9.5f), most, 9.5f);
        if (titled)
            Say(_said, _theme.Strong, Fit(_theme.Strong, title, 11, _aboutPlace.Size.X), 11, _theme.Ink, _aboutPlace.Position.X, y - 9);
        float from = y + lines * 9.5f + 7;
        if (plays && Math.Min(played?.Tall ?? LiveScene.TallToCome, _aboutPlace.End.Y + 5 - from) is >= LiveScene.Least and var tallest)
            (live.Scene, live.Filter, live.Position, live.Size, live.Visible) = (played, row.Filter, new Vector2(_aboutPlace.Position.X, from), new Vector2(_aboutPlace.Size.X, tallest), true);
        else if (row.Picture is { } shown && sheet.AboutStays)
            Picture(shown, new Rect2(_aboutPlace.Position.X, from, _aboutPlace.Size.X, _aboutPlace.End.Y - from), fromTop: true);
        else if (row.Picture is { } picture)
            Picture(picture, new Rect2(_aboutPlace.Position.X, _aboutPlace.Position.Y, _aboutPlace.Size.X, y - (titled ? 22 : 7) - _aboutPlace.Position.Y));
    }

    /// <summary>Where the first line of what is said beside the rows stands, its name over it: level with the top of the list where it stays, further up where <paramref name="tall"/> would run into the corner's buttons.</summary>
    private float AboutFrom(ModernSheet sheet, float tall) => sheet.AboutStays
        ? Math.Min(sheet.From is null ? _view.Position.Y + (_touch ? FingerRow : 16) / 2 + 9 : _aboutPlace.Position.Y + 18, _aboutPlace.End.Y + 8 - tall) : _aboutPlace.End.Y - tall;

    /// <summary>How far down the display the room for what is said beside the rows begins: on a page within another, whose heading is short, over the rows.</summary>
    private float AboutTop(ModernSheet sheet) => _display.Position.Y + (sheet.From is null ? 66 : 46);

    /// <summary>How tall a mod's own picture is shown at the least, under what is said of it.</summary>
    private const float PictureKept = 56;

    /// <summary>How far down what is said beside the rows begins, for the planet behind it to be in its night from there; past the display with nothing said.</summary>
    public float ReadFrom { get; private set; } = float.MaxValue;

    /// <summary>The room between two parts of what a row is for, and how far one line of it is under another.</summary>
    private const float HelpGap = 4.5f, HelpLine = 9.5f;

    /// <summary>
    /// What a row is for, part by part: beside the rows what it does, each of its choices on a line of its own with the one
    /// it is set to lit, and what else there is to know; under them, where there is less room, what it does and its choice.
    /// With a scene of it played under it, <paramref name="kept"/> tall, it is said shorter where it would leave that no room,
    /// and its choices are not drawn as well. Returns how far down it ends.
    /// </summary>
    private float DrawHelp(ModernSheet sheet, ModernRow row, ModernHelp help, float kept = 0)
    {
        bool beside = _display.Size.X >= 360;
        float width = _aboutPlace.Size.X, line = beside ? HelpLine : 9, gap = beside ? HelpGap : 0;
        if (beside && help.Draws is not null && kept == 0)
        {
            return DrawPictured(sheet, row, help, width);
        }

        List<List<List<HelpWord>>> parts = [.. HelpParts(row, help, beside).Select(part => HelpLines(part, width))];
        float tall = parts.Sum(part => part.Count) * line + (parts.Count - 1) * gap;
        if (beside && tall > _aboutPlace.Size.Y - kept)
        {
            // More than there is room for: what the choice it is set to does, the others by name alone.
            (parts, gap) = ([.. HelpParts(row, help, beside, brief: true).Select(part => HelpLines(part, width))], 2);
            tall = parts.Sum(part => part.Count) * line + (parts.Count - 1) * gap;
        }

        float y = beside ? AboutFrom(sheet, tall) : _aboutPlace.Position.Y;
        if (beside)
        {
            Say(_said, _theme.Strong, Fit(_theme.Strong, row.Name, 11, width), 11, _theme.Ink, _aboutPlace.Position.X, y - 9);
            ReadFrom = y - 16;
        }

        foreach (List<List<HelpWord>> part in parts)
        {
            foreach (List<HelpWord> words in part)
            {
                float x = _aboutPlace.Position.X;
                foreach (HelpWord word in words)
                {
                    Say(_said, word.Font, word.Said, SmallSize, word.Colour, x, y + SmallSize * 0.5f);
                    x += Wide(word.Font, word.Said, SmallSize) + HelpSpace;
                }

                y += line;
            }

            y += gap;
        }

        return y;
    }

    /// <summary>What a row is for whose choices are drawn: each choice's drawing with its name and a few words beside it, the one set framed. Returns how far down it ends.</summary>
    private float DrawPictured(ModernSheet sheet, ModernRow row, ModernHelp help, float width)
    {
        const float Between = 5, Beside = 7;
        Vector2 size = ModernHudPicture.Size;
        float left = _aboutPlace.Position.X, words = left + size.X + Beside;
        List<List<HelpWord>> what = HelpLines(HelpWords(help.What, _theme.Muted), width), note = HelpLines(HelpWords(help.Note ?? "", _theme.Muted), width);
        float y = AboutFrom(sheet, (what.Count + note.Count) * HelpLine + help.Choices.Length * (size.Y + Between) + 2);
        Say(_said, _theme.Strong, Fit(_theme.Strong, row.Name, 11, width), 11, _theme.Ink, left, y - 9);
        ReadFrom = y - 16;
        SayHelp(what, left, ref y);
        y += 2;
        for (int choice = 0; choice < help.Choices.Length; choice++)
        {
            (string name, string says) = help.Choices[choice];
            bool now = string.Equals(name, row.Value, StringComparison.OrdinalIgnoreCase);
            help.Draws!(_said, choice, new Vector2(left, y), now ? _theme.Ink : _theme.Muted, now ? _theme.Accent : null);
            List<List<HelpWord>> lines = [.. HelpLines(HelpWords(name, now ? _theme.Accent : _theme.Muted, name: true), width - size.X - Beside),
                .. HelpLines(HelpWords(says, now ? _theme.Ink : _theme.Muted), width - size.X - Beside)];
            float at = y + (size.Y - lines.Count * HelpLine) / 2 + 1;
            SayHelp(lines, words, ref at);
            y += size.Y + Between;
        }

        SayHelp(note, left, ref y);
        return y;
    }

    /// <summary>Says <paramref name="lines"/> from <paramref name="left"/> on, the first <paramref name="y"/> down, which is then where the next would be.</summary>
    private void SayHelp(List<List<HelpWord>> lines, float left, ref float y)
    {
        foreach (List<HelpWord> words in lines)
        {
            float x = left;
            foreach (HelpWord word in words)
            {
                Say(_said, word.Font, word.Said, SmallSize, word.Colour, x, y + SmallSize * 0.5f);
                x += Wide(word.Font, word.Said, SmallSize) + HelpSpace;
            }

            y += HelpLine;
        }
    }

    /// <summary>A word of what a row is for, as it is drawn.</summary>
    private readonly record struct HelpWord(string Said, Font Font, Color Colour);

    private string On => ModernWords.Cased(_session.Text, _session.Text.Get("menu_on"));

    private string Off => ModernWords.Cased(_session.Text, _session.Text.Get("menu_off"));

    private float HelpSpace => Wide(_theme.Regular, "a a", SmallSize) - Wide(_theme.Regular, "aa", SmallSize);

    /// <summary>How many lines what is said under the rows takes at the most, whatever the row is set to.</summary>
    private int AboutTall(ModernRow row, float width) => row.Help is not { } help ? LinesOf(row.About ?? "", width, 3)
        : HelpLines(HelpWords(help.What, _theme.Muted), width).Count
            + (help.Choices.Length > 0 ? help.Choices.Max(choice => HelpLines(HelpWords($"*{choice.Choice}* {choice.Says}", _theme.Muted), width).Count)
                : help.Note is { } note ? HelpLines(HelpWords(note.Split('\n')[0], _theme.Muted), width).Count : 0);

    private IEnumerable<List<HelpWord>> HelpParts(ModernRow row, ModernHelp help, bool beside, bool brief = false)
    {
        if (row.Held && row.About is { } held)
            yield return HelpWords(held, _theme.Warning);
        if (help.What.Length > 0)
            yield return HelpWords(help.What, _theme.Muted);
        string set = row.Mark == ModernMark.Switch ? row.On ? On : Off : row.Value;
        foreach ((string choice, string says) in help.Choices)
        {
            bool now = string.Equals(choice, set, StringComparison.OrdinalIgnoreCase);
            if (now || beside)
                yield return [.. HelpWords(choice, now ? _theme.Accent : _theme.Muted, name: true), .. brief && !now ? [] : HelpWords(says, now ? _theme.Ink : _theme.Muted)];
        }

        // Under the rows, what there is to know of a thing with no choices.
        if ((beside || help.Choices.Length == 0) && help.Note is { } note)
        {
            foreach (string part in note.Split('\n').Take(beside ? int.MaxValue : 1))
                yield return HelpWords(part, _theme.Muted);
        }
    }

    /// <summary>The words of <paramref name="said"/>, those between stars standing out.</summary>
    private List<HelpWord> HelpWords(string said, Color colour, bool name = false)
    {
        bool strong = name;
        var words = new List<HelpWord>();
        foreach (string piece in said.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            bool begins = piece.StartsWith('*'), ends = piece.TrimEnd('.', ',', ':').EndsWith('*');
            strong |= begins;
            words.Add(new HelpWord(piece.Replace("*", ""), strong ? _theme.Strong : _theme.Regular, strong && !name ? _theme.Ink : colour));
            strong &= !ends;
        }

        // A choice's name stands a little off from what is said of it.
        if (name)
            words.Add(new HelpWord("", _theme.Regular, colour));
        return words;
    }

    private List<List<HelpWord>> HelpLines(List<HelpWord> words, float width)
    {
        var lines = new List<List<HelpWord>> { new() };
        float x = 0;
        foreach (HelpWord word in words)
        {
            float wide = Wide(word.Font, word.Said, SmallSize);
            if (x > 0 && x + wide > width)
            {
                lines.Add([]);
                x = 0;
            }

            lines[^1].Add(word);
            x += wide + HelpSpace;
        }

        return lines;
    }
}
