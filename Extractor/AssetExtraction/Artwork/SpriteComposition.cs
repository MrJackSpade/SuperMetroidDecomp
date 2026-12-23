using System.Collections.Immutable;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>Immutable ordered visual parts. No collision, attack or attachment mechanics are stored here.</summary>
public sealed partial class SpriteComposition
{
    /// <summary>Ordered immutable parts, including per-part palette inheritance choices.</summary>
    internal readonly IReadOnlyList<CompiledSpritePart> parts;
    /// <summary>Copies authored parts so later document edits cannot alter a compiled composition.</summary>
    /// <param name="parts">The parts, the first in front.</param>
    internal SpriteComposition(CompiledSpritePart[] parts) => this.parts = (CompiledSpritePart[])parts.Clone();
    /// <summary>
    /// The composition as a whole frame over artwork whose character 0 is sheet character <paramref name="firstCharacter"/>,
    /// on a screen drawing the <see cref="SpritePartFrames.StandardSizes"/>.
    /// </summary>
    /// <param name="name">The frame's name.</param>
    /// <param name="firstCharacter">The sheet character the artwork begins at, taken off each part's character.</param>
    internal SpriteFrame ToFrame(string name, int firstCharacter) => ToFrame(name, firstCharacter, SpritePartFrames.StandardSizes);

    /// <summary>
    /// The composition as a whole frame over artwork whose character 0 is sheet character <paramref name="firstCharacter"/>,
    /// on a screen whose objects draw at <paramref name="sizes"/>.
    /// </summary>
    /// <param name="name">The frame's name.</param>
    /// <param name="firstCharacter">The sheet character the artwork begins at, taken off each part's character.</param>
    /// <param name="sizes">The pixel sizes of the screen's small and large objects.</param>
    internal SpriteFrame ToFrame(string name, int firstCharacter, ScreenObjectSizes sizes)
    {
        var converted = ImmutableArray.CreateBuilder<SpriteFramePart>(parts.Count);
        foreach (CompiledSpritePart part in parts)
            converted.Add(part.Part.ToFramePart(firstCharacter, sizes, part.InheritPalette));
        return new(name, converted.MoveToImmutable());
    }

}
