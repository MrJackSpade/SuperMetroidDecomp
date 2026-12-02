using System.IO.Compression;
using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// Classic's native captures of the original CPU, kept beside the glitch checks: where they are, how their lines are
/// read, how they write a word, and how their cases are played through the game.
/// </summary>
internal static class Captures
{
    /// <summary>The path of the capture archive named <paramref name="name"/>.</summary>
    public static string Fixture(string name) => ProjectSettings.GlobalizePath($"res://game/tests/glitches/fixtures/{name}");

    /// <summary>The lines of <paramref name="entry"/> in the archive <paramref name="zip"/>, its header first, empty lines left out.</summary>
    public static string[] Lines(string zip, string entry)
    {
        using ZipArchive archive = ZipFile.OpenRead(Fixture(zip));
        ZipArchiveEntry found = archive.GetEntry(entry) ?? throw new InvalidOperationException($"The capture {zip} holds no {entry}.");
        using var reader = new StreamReader(found.Open());
        return reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    /// <summary>A word as the captures write it.</summary>
    public static string Hex(int word) => (word & 0xFFFF).ToString("X4", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>
    /// Plays each case of a native capture, <paramref name="cases"/> of them keyed by their first four columns, in
    /// the room, place, facing, setting and input <paramref name="setUp"/> gives, comparing her place across and down,
    /// to its parts of a pixel, with the capture's x and y columns on every update.
    /// </summary>
    internal static void RunPositionMatrix(string zip, string entry, int cases,
        Func<int[], CaptureCase, (GlitchRoom Room, PixelPosition At, bool Left, Action<Samus> Settle, Func<int, GameAction[]> Input)> setUp)
        => RunPositionMatrix(zip, entry, cases, 4, (key, recorded) =>
        {
            var (room, at, left, settle, input) = setUp(key, recorded);
            return (room, at, left, (play, samus) => settle(samus), (play, frame) => input(frame));
        });

    /// <summary>
    /// Plays each case of a native capture, <paramref name="cases"/> of them keyed by their first
    /// <paramref name="keyColumns"/> columns, in the room, place, facing, setting and input <paramref name="setUp"/>
    /// gives, these with the play itself, comparing her place across and down, to its parts of a pixel, with the
    /// capture's x and y columns on every update.
    /// </summary>
    internal static void RunPositionMatrix(string zip, string entry, int cases, int keyColumns,
        Func<int[], CaptureCase, (GlitchRoom Room, PixelPosition At, bool Left, Action<GlitchPlay, Samus> Settle, Func<GlitchPlay, int, GameAction[]> Input)?> setUp)
        => RunPositionMatrix(zip, entry, cases, header => [.. Enumerable.Range(0, keyColumns)], CasePlay.Fresh, setUp, []);

    /// <summary>
    /// Plays each case of a native capture, keyed by the columns <paramref name="keyColumns"/> names (in the order it
    /// names them), as <see cref="RunPositionMatrix(string, string, int, int, Func{int[], CaptureCase, ValueTuple{GlitchRoom, PixelPosition, bool, Action{GlitchPlay, Samus}, Func{GlitchPlay, int, GameAction[]}}?})"/> does.
    /// </summary>
    internal static void RunPositionMatrix(string zip, string entry, int cases, string[] keyColumns,
        Func<int[], CaptureCase, (GlitchRoom Room, PixelPosition At, bool Left, Action<GlitchPlay, Samus> Settle, Func<GlitchPlay, int, GameAction[]> Input)?> setUp,
        params (string Column, Func<Samus, string> Actual)[] also)
        => RunPositionMatrix(zip, entry, cases, keyColumns, CasePlay.Fresh, setUp, also);

    /// <summary>
    /// Plays each case of a native capture as <see cref="RunPositionMatrix(string, string, int, string[], Func{int[], CaptureCase, ValueTuple{GlitchRoom, PixelPosition, bool, Action{GlitchPlay, Samus}, Func{GlitchPlay, int, GameAction[]}}?}, ValueTuple{string, Func{Samus, string}}[])"/>
    /// does, each case's play begun as <paramref name="plays"/> says.
    /// </summary>
    internal static void RunPositionMatrix(string zip, string entry, int cases, string[] keyColumns, CasePlay plays,
        Func<int[], CaptureCase, (GlitchRoom Room, PixelPosition At, bool Left, Action<GlitchPlay, Samus> Settle, Func<GlitchPlay, int, GameAction[]> Input)?> setUp,
        params (string Column, Func<Samus, string> Actual)[] also)
        => RunPositionMatrix(zip, entry, cases, header => [.. keyColumns.Select(name => Array.IndexOf(header, name) is var column and >= 0
            ? column : throw new InvalidOperationException($"The capture {entry} has no column \"{name}\"."))], plays, setUp, also);

    /// <param name="also">
    /// Further columns compared on every update with her place, each with what of her the check reads for it, written
    /// as the capture writes the column.
    /// </param>
    /// <param name="plays">Whether each case is played in a play of its own, or the cases of one room in one play restarted.</param>
    internal static void RunPositionMatrix(string zip, string entry, int cases, Func<string[], int[]> keyColumnsOf, CasePlay plays,
        Func<int[], CaptureCase, (GlitchRoom Room, PixelPosition At, bool Left, Action<GlitchPlay, Samus> Settle, Func<GlitchPlay, int, GameAction[]> Input)?> setUp,
        params (string Column, Func<Samus, string> Actual)[] also)
    {
        string[] lines;
        using (ZipArchive archive = ZipFile.OpenRead(Fixture(zip)))
        using (var reader = new StreamReader(archive.GetEntry(entry)!.Open()))
            lines = reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        string[] header = lines[0].Split(',');
        int frameColumn = Array.IndexOf(header, "frame"), xColumn = Array.IndexOf(header, "x"), yColumn = Array.IndexOf(header, "y");
        int[] keyColumns = keyColumnsOf(header);
        int[] alsoColumns = [.. also.Select(column => Array.IndexOf(header, column.Column) is var index and >= 0
            ? index : throw new InvalidOperationException($"The capture {entry} has no column \"{column.Column}\"."))];
        var groups = lines[1..].Select(line => line.Split(',')).GroupBy(fields => string.Join(",", keyColumns.Select(column => fields[column]))).ToList();
        Expect.Equal(cases, groups.Count);
        using var assets = new GlitchAssets();
        using var restarted = new RestartedPlay(assets);
        foreach (var group in groups)
        {
            int[] key = [.. group.Key.Split(',').Select(int.Parse)];
            // A case the check leaves out, under a ticket of its own, is given no setting.
            if (setUp(key, new CaptureCase(header, [.. group])) is not var (room, at, left, settle, input))
                continue;
            Facing facing = left ? Facing.Left : Facing.Right;
            using GlitchPlay? own = plays == CasePlay.Fresh ? new GlitchPlay(room, at, facing, assets: assets) : null;
            GlitchPlay play = own ?? restarted.In(room, at, facing);
            Samus samus = play.Samus;
            settle(play, samus);
            string stateBefore = samus.State.GetType().Name;
            var lately = new Queue<string>();
            foreach (string[] fields in group)
            {
                int frame = int.Parse(fields[frameColumn], System.Globalization.CultureInfo.InvariantCulture);
                play.Step(input(play, frame));
                PixelPosition place = samus.Position;
                string actual = string.Join(",", [$"{Hex(place.X.Whole)}{Hex(place.X.Fraction)}", $"{Hex(place.Y.Whole)}{Hex(place.Y.Fraction)}", .. also.Select(column => column.Actual(samus))]);
                string expected = string.Join(",", [fields[xColumn], fields[yColumn], .. alsoColumns.Select(column => fields[column])]);
                string played = $"frame {frame}: {actual} in {samus.State.GetType().Name}, moving {samus.Velocity.X},{samus.Velocity.Y} {samus.Steering}{(samus.HasMomentum ? " with momentum" : "")}{(samus.IsRising ? " rising" : "")}{(samus.IsAdrift ? " adrift" : "")}";
                if (actual != expected)
                {
                    throw new CheckFailedException($"{zip} case {group.Key} frame {frame}: {string.Join(",", ["x", "y", .. also.Select(column => column.Column)])} expected {expected}, got {actual}, in {samus.State.GetType().Name} after {stateBefore}. " +
                        $"The game's last updates: {string.Join("; ", [.. lately, played])}.");
                }

                stateBefore = samus.State.GetType().Name;
                lately.Enqueue(played);
                if (lately.Count > 4)
                    lately.Dequeue();
            }
        }
    }

    /// <summary>One case of a native capture: its header and its rows, an update to a row.</summary>
    internal sealed record CaptureCase(string[] Header, IReadOnlyList<string[]> Rows)
    {
        /// <summary>
        /// What the probe's controller held on <paramref name="frame"/>, from its recorded input word, under the
        /// button setup every probe gave: B runs, A jumps, X shoots, Y cancels the item, Select selects one, R and L
        /// angle up and down, and Start pauses.
        /// </summary>
        public GameAction[] Held(int frame)
        {
            int frameColumn = Array.IndexOf(Header, "frame"), inputColumn = Array.IndexOf(Header, "input");
            string[] row = Rows.Single(fields => int.Parse(fields[frameColumn], System.Globalization.CultureInfo.InvariantCulture) == frame);
            int word = Convert.ToInt32(row[inputColumn], 16);
            (int Bit, GameAction Action)[] buttons =
            [
                (0x8000, Actions.Run), (0x4000, Actions.ItemCancel), (0x2000, Actions.ItemSelect), (0x1000, GameAction.Pause),
                (0x0800, GameAction.Up), (0x0400, GameAction.Down), (0x0200, GameAction.Left), (0x0100, GameAction.Right),
                (0x0080, GameAction.Jump), (0x0040, GameAction.Attack), (0x0020, Actions.AngleDown), (0x0010, Actions.AngleUp),
            ];
            int unknown = buttons.Aggregate(word, (rest, button) => rest & ~button.Bit);
            if (unknown != 0)
                throw new InvalidOperationException($"The input word {row[inputColumn]} of update {frame} holds buttons {unknown:X4} no probe set up.");
            return [.. buttons.Where(button => (word & button.Bit) != 0).Select(button => button.Action)];
        }
    }

    /// <summary>How each case of a capture is played.</summary>
    internal enum CasePlay
    {
        /// <summary>In a play of its own, begun afresh: nothing of one case is left to the next.</summary>
        Fresh,

        /// <summary>
        /// In one play for all the cases in a room, restarted for each as entering the room does: for a check whose
        /// setting gives her all that its cases read, the rest of her left from the case before.
        /// </summary>
        Restarted,
    }

    /// <summary>One play kept for the cases in one room, restarted for each, and made afresh when the room changes.</summary>
    private sealed class RestartedPlay(GlitchAssets assets) : IDisposable
    {
        private GlitchPlay? _play;
        private GlitchRoom? _room;

        /// <summary>The play, in <paramref name="room"/> with Samus arriving at <paramref name="at"/> facing <paramref name="facing"/>.</summary>
        public GlitchPlay In(GlitchRoom room, PixelPosition at, Facing facing)
        {
            if (_play is not null && ReferenceEquals(room, _room))
            {
                _play.Restart(at, facing);
                return _play;
            }

            _play?.Dispose();
            (_play, _room) = (new GlitchPlay(room, at, facing, assets: assets), room);
            return _play;
        }

        /// <inheritdoc/>
        public void Dispose() => _play?.Dispose();
    }
}
