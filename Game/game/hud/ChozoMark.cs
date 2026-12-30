using Godot;

namespace Game;

/// <summary>Something drawn in the place of the band's words while they decode (<see cref="ChozoScript"/>).</summary>
/// <param name="Drawn">What it is.</param>
/// <param name="Character">The character of the script or of the player's letters it shows; for a key, the glyph cut out of it; none for the caret and for a key with none.</param>
/// <param name="Place">Where it lies from the corner of the words: a glyph as wide as the font has it and as tall as its line's capitals, a letter from its cell's corner, the caret and a key as they are drawn.</param>
/// <param name="Ink">The colour it is drawn in.</param>
internal sealed record ChozoMark(ChozoDrawn Drawn, char? Character, Rect2 Place, Color Ink);
