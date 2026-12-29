using Engine.Ui;
using Engine.Looks;
using Godot;

namespace Game;

/// <summary>A line of words laid on a message's band: which of the message's words it is of, its place among all the band types, the rule among them, where it lies from the corner of the words, the letters it is in, and what lies on it.</summary>
internal sealed record LaidLine(MessagePart Part, int Row, Rect2I Place, BandLetters Letters, IReadOnlyList<LaidPiece> Pieces)
{
    /// <summary>Keeps in <paramref name="kept"/> the lines at <paramref name="places"/>, of <paramref name="part"/>, the first of them the band's row <paramref name="row"/>, in <paramref name="letters"/>, with <paramref name="pieces"/> on each.</summary>
    public static void Keep(List<LaidLine> kept, MessagePart part, int row, IReadOnlyList<Rect2I> places, BandLetters letters, IReadOnlyList<IReadOnlyList<LaidPiece>> pieces)
    {
        for (int line = 0; line < places.Count; line++)
            kept.Add(new LaidLine(part, row + line, places[line], letters, pieces[line]));
    }
}
