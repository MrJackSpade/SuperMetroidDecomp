using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Composes the sheet of Samus's atmospheric effects (#1392) over the standard OBJ sheet: the footstep and shared
/// lava-and-dust small sprites in each frame, as their extracted attributes name them, and the diving splash's and
/// bubbles' spritemaps, coloured as Samus's other sheets are.
/// </summary>
internal static partial class SamusAtmosphereSheetComposer
{
    /// <summary>What the atmosphere sheet composes with the body's spritemaps and atmospheric attributes.</summary>
    /// <param name="inputs">Samus's decoded artwork, whose body supplies the spritemaps and attributes too.</param>
    internal static SpriteSheetSources Sources(SamusSheetInputs inputs) =>
        Sources(inputs, Ensure.NotNull(inputs).SamusBody.Body.Spritemaps, inputs.SamusBody.Body.Atmosphere);

    /// <summary>What the atmosphere sheet composes with <paramref name="spritemaps"/> and <paramref name="atmosphere"/>.</summary>
    /// <param name="inputs">Where the standard OBJ characters, the suit colours and the shades come from.</param>
    /// <param name="spritemaps">The spritemaps the diving splash's and bubbles' frames show.</param>
    /// <param name="atmosphere">The attributes of the footstep's and the lava and dust's small sprites.</param>
    internal static SpriteSheetSources Sources(SamusSheetInputs inputs, SamusSpritemapSources spritemaps,
        SamusAtmosphericSourceArtwork atmosphere)
    {
        Ensure.NotNull(inputs);
        Ensure.NotNull(spritemaps);
        Ensure.NotNull(atmosphere);
        var frames = new List<SheetFrameSource>();
        // Each picture of a small-sprite effect shows the effect's appearance at its own frame of the effect's animation.
        frames.AddRange(SamusAtmosphereSheetDefinitions.FootstepSplash.Select((picture, frame) =>
            Direct(inputs, atmosphere, SamusAtmosphereSheetDefinitions.FrameName(picture), SamusAtmosphericPictures.FootstepSplash, frame)));
        frames.AddRange(SamusAtmosphereSheetDefinitions.LavaAndDust.Select((picture, frame) =>
            Direct(inputs, atmosphere, SamusAtmosphereSheetDefinitions.FrameName(picture), SamusAtmosphericPictures.LavaAndDust, frame)));
        foreach (SamusAtmosphereFrame frame in SamusAtmosphereSheetDefinitions.DivingSplash.Concat(SamusAtmosphereSheetDefinitions.Bubbles))
            frames.Add(Spritemap(inputs, spritemaps, SamusAtmosphereSheetDefinitions.FrameName(frame)));
        return new SpriteSheetSources(frames, inputs.SuitedColours(), ObjectSelectionCodec.GameplaySizes, Shades: inputs.Shades);
    }

    /// <summary>A small sprite whose extracted attributes name its character, palette, depth and flips.</summary>
    /// <param name="inputs">Gives the standard OBJ characters the sprite is drawn with.</param>
    /// <param name="atmosphere">The attribute lists the appearance is looked up in.</param>
    /// <param name="name">The name the frame gets on the sheet.</param>
    /// <param name="type">Which effect's list is read.</param>
    /// <param name="frame">The place in that list, from 0; one the list lacks throws.</param>
    private static SheetFrameSource Direct(SamusSheetInputs inputs, SamusAtmosphericSourceArtwork atmosphere, string name,
        SamusAtmosphericPictures type, int frame)
    {
        if (!atmosphere.TryResolve(type, frame, out SpritePart appearance))
            throw new InvalidDataException($"Atmospheric type {type} frame {frame} has no installed sprite.");
        return new(name, SpritePartFrames.SmallObject(appearance, 0), inputs.StandardObjects);
    }

    /// <summary>
    /// The Samus spritemap the atmosphere frame <paramref name="name"/> shows over the standard OBJ sheet. A frame the extractor
    /// decoded no composition for names direct-page scratch the port does not model and draws nothing (owner decision on
    /// #1318), so its frame is empty.
    /// </summary>
    /// <param name="inputs">Gives the standard OBJ characters the spritemap's parts name.</param>
    /// <param name="spritemaps">The decoded compositions, looked up by the frame's name.</param>
    /// <param name="name">The name of the frame, the same on the sheet as among the compositions.</param>
    private static SheetFrameSource Spritemap(SamusSheetInputs inputs, SamusSpritemapSources spritemaps, string name) =>
        new(name, spritemaps.TryGetAtmosphereFrame(name, out SpriteFrame? frame) ? frame : new SpriteFrame(name, []), inputs.StandardObjects);
}
