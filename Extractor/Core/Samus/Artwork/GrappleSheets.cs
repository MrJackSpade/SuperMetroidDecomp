using SuperMetroid.Core.Assets;
using static SuperMetroid.Core.Samus.Artwork.GrappleSheetDefinitions;

namespace SuperMetroid.Core.Samus.Artwork;

/// <summary>The grapple sheet's endpoint and rope frames.</summary>
public static partial class GrappleSheets
{
    /// <summary>The endpoint showing <paramref name="frame"/>.</summary>
    /// <param name="frame">The endpoint's picture, whose written key ends the frame's name.</param>
    public static string EndpointFrame(GrappleEndpointFrame frame) => $"Endpoint.{GrappleEndpointFrameKeys.Written.Of(frame)}";

    /// <summary>A rope segment of an orientation showing rope picture <paramref name="picture"/>, as the rope's direction mirrors it.</summary>
    /// <param name="orientation">Whether the rope is drawn upright, diagonal or level.</param>
    /// <param name="picture">Which step of the rope's travelling pattern the segment shows.</param>
    /// <param name="mirror">How the picture is flipped; each flipping is a frame of its own.</param>
    public static string RopeFrame(GrappleRopeOrientation orientation, GrappleRopePicture picture, SpriteMirror mirror) =>
        $"Rope.{GrappleRopeOrientationKeys.Written.Of(orientation)}.{GrappleRopePictureKeys.Written.Of(picture)}.{MirrorName(mirror)}";

    /// <summary>The frame-name segment for a rope mirroring.</summary>
    /// <param name="mirror">The flipping to name, no flipping among them.</param>
    private static string MirrorName(SpriteMirror mirror) =>
        MirrorNames[mirror];
}
