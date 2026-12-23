using SuperMetroid.AssetExtraction.Frontend.Intro;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Areas.Ceres;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Cinematics;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;
using SuperMetroid.Core.Spatial;
using System.Buffers.Binary;

namespace SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;

/// <summary>
/// One cinematic sprite family's compositions, each read from the spritemap its pose names with the part count the
/// cartridge gives it, keyed by the pose that shows it (#1392).
/// </summary>
public sealed partial class CinematicSpriteFamilyFrames : ICinematicSpriteFrames
{
    /// <summary>Each composition, by the pose that shows it.</summary>
    private readonly Dictionary<CinematicSpritePose, SpriteComposition> frames;

    /// <summary>Keeps the family's compositions.</summary>
    /// <param name="family">The scene's actors the compositions picture, which names their frames on a sheet.</param>
    /// <param name="frames">Its composition of each pose.</param>
    private CinematicSpriteFamilyFrames(CinematicSpriteFamily family, Dictionary<CinematicSpritePose, SpriteComposition> frames)
    {
        Family = family;
        this.frames = frames;
    }

    /// <inheritdoc/>
    public CinematicSpriteFamily Family { get; }

    /// <inheritdoc/>
    public IReadOnlyDictionary<CinematicSpritePose, SpriteComposition> Frames => frames;

    /// <summary><paramref name="family"/>'s compositions, one for each of <paramref name="definitions"/>.</summary>
    /// <param name="bus">The cartridge, whose bank $8C holds every cinematic spritemap.</param>
    /// <param name="family">The family the definitions are of; it is kept and not checked against them.</param>
    /// <param name="definitions">Each composition's name, pose and part count.</param>
    /// <exception cref="InvalidDataException">A spritemap does not hold the parts its definition names.</exception>
    internal static CinematicSpriteFamilyFrames Read(ISnesAddressSpace bus, CinematicSpriteFamily family, IEnumerable<CinematicSpriteFrameDefinition> definitions)
    {
        Ensure.NotNull(bus);
        return new(family, definitions.ToDictionary(definition => definition.Pose,
            definition => Frame(bus, CinematicSpritemapSources.Of(definition.Pose), definition.StockPartCount, definition.Name)));
    }

    /// <summary>The composition of the spritemap at <paramref name="source"/>, which holds <paramref name="stockPartCount"/> parts.</summary>
    /// <param name="bus">The cartridge the one spritemap is read from.</param>
    /// <param name="source">The spritemap's address within bank $8C.</param>
    /// <param name="stockPartCount">The parts it must have.</param>
    /// <param name="name">The composition's name, for the errors.</param>
    /// <exception cref="InvalidDataException">The spritemap does not hold that many parts.</exception>
    internal static SpriteComposition Frame(ISnesAddressSpace bus, int source, int stockPartCount, string name) =>
        IntroCinematicSpriteCompiler.Compile(IntroCinematicSpriteFrameExtractor.Extract(bus, source, stockPartCount, name), name);
}
