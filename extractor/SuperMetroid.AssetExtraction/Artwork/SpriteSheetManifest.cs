using SuperMetroid.Core;
using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>Reads an extracted sprite sheet's frame manifest and cuts its frames from the sheet image (#1502, #1633, #1635).</summary>
public static partial class SpriteSheetManifest
{
    /// <summary>
    /// The manifest schema revision this reader reads: 13 marks no pixel as lying in a front tile, a picture of a layer's
    /// tiles being extracted as its part behind and its part in front instead (#1634); 14 names no colour by a place: its
    /// shades recolour by colour key, its backdrop is a colour key, each frame says whether it blends, and it says which maps
    /// the sheet has (#1633); 15 names the size of the sheet's image and where the picture store holds each frame's picture,
    /// the maps being the store's pages' (#1635); 16 installs no part of a picture that shows nothing, neither as a frame nor
    /// by name, naming as showing nothing only a picture neither part of which shows anything (#1636); 17 names each frame's
    /// picture by its tag as well (#1639); 18 names the recolour-region and blend maps each frame shows its picture with, the
    /// stored picture being its pixels only (#1644); 19 names each frame's picture's size and its place in the frame's
    /// rectangle, the stored picture being the box of what the frame shows (#1646); 20 marks a picture a frame shows repeated
    /// over its rectangle, the stored picture being one period of a turning floor the game repeats beyond its edges (#1651);
    /// 21 names a room block's pictures by the block's number and a colour group's animated shades as its colour animation's
    /// (#1712); 22 names the depth between a room's back and front parts BehindFrontParts and a block animation's frames by
    /// its block animation, not by the hardware's tiles (#1726); 23 names the four Maridia water blends' shades by the tint
    /// each shows instead of a letter (#1740); 24 names the cinematic sprites' frames by their poses, the Ceres floor's Baby
    /// and wing frames by what they show and the Tourian statues' eye glows by their statues, not by numbers (#1747); 25 names the Torizos'
    /// artwork looks for the stage of the eyes, gut, face or chest each shows, not by swap numbers (#1761); 26 names Samus's
    /// projectile, charge-flare and hit-burst frames by the pose each composition shows, not by its place in its family (#1762); 27 names each of the grapple rope's frames by its mirroring, not by the value of its flip bits (#1797).
    /// </summary>
    public const int Version = 27;

    /// <summary>
    /// Camel-case manifest fields; unknown fields are rejected. The extractor writes manifests with the same settings, unindented:
    /// sheet manifests run to hundreds of megabytes across an extraction, and indenting them more than doubles what the
    /// install writes and every load parses (#1530).
    /// </summary>
    internal static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = false,
    };
}
