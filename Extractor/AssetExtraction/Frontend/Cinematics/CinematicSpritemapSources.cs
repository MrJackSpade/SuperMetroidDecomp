using SuperMetroid.Core.Frontend.Ending;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Frontend.Cinematics;

/// <summary>Where each cinematic sprite pose's spritemap is stored (<see cref="CinematicSpritemapSourceDefinitions"/>).</summary>
internal static partial class CinematicSpritemapSources
{
    /// <summary>Each pose's place in the cartridge's order of the pose spritemaps.</summary>
    private static readonly Dictionary<CinematicSpritePose, int> Places = PlacesOf(CinematicSpritemapSourceDefinitions.Spritemaps);

    /// <summary>Each ending typed text step's spritemap.</summary>
    private static readonly Dictionary<EndingTextTyping, SnesAddress> TypedSpritemaps =
        CinematicSpritemapSourceDefinitions.TypedTextSpritemaps.ToDictionary(source => source.Typed, source => source.Spritemap);

    /// <summary>Each pose of <paramref name="sources"/> by its place among them.</summary>
    /// <param name="sources">The poses in the cartridge's order, each once.</param>
    private static Dictionary<CinematicSpritePose, int> PlacesOf(CinematicSpritemapSource[] sources)
    {
        var places = new Dictionary<CinematicSpritePose, int>();
        for (int place = 0; place < sources.Length; place++)
            places.Add(sources[place].Pose, place);
        return places;
    }

    /// <summary>The bank-$8C pointer to the spritemap pose <paramref name="pose"/> shows.</summary>
    /// <param name="pose">A pose that shows a picture.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="pose"/> is the blank pose, which shows no spritemap, or is undefined.</exception>
    internal static ushort Of(CinematicSpritePose pose) =>
        Places.TryGetValue(pose, out int place) && CinematicSpritemapSourceDefinitions.Spritemaps[place].Spritemap is SnesAddress spritemap
            ? spritemap.Offset
            : throw new ArgumentOutOfRangeException(nameof(pose), pose, "The pose shows no cinematic spritemap.");

    /// <summary>The bank-$8C pointer to the spritemap showing <paramref name="typed"/>, one step of an ending typed text (#2195).</summary>
    /// <param name="typed">The text, and how much of it is typed.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="typed"/> is no step of a typed text.</exception>
    internal static ushort Of(EndingTextTyping typed) =>
        TypedSpritemaps.TryGetValue(typed, out SnesAddress spritemap)
            ? spritemap.Offset
            : throw new ArgumentOutOfRangeException(nameof(typed), typed, "The step shows no cinematic spritemap.");

    /// <summary>
    /// The place of <paramref name="pose"/> in the cartridge's order of the pose spritemaps, which the extractor lays out and
    /// identifies a family's frames in.
    /// </summary>
    /// <param name="pose">The pose looked up; places are counted over every family's together.</param>
    /// <returns>The place, from 0.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="pose"/> is undefined.</exception>
    internal static int CartridgeOrder(CinematicSpritePose pose) =>
        Places.TryGetValue(pose, out int place) ? place : throw new ArgumentOutOfRangeException(nameof(pose), pose, "Undefined cinematic pose.");
}
