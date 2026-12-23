using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The extracted pictures of the twenty station frames (#1557), and the published names that key them.</summary>
public static partial class RoomObjectStationFrames
{

    /// <summary>The station as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Station", All, VisualId);

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    /// <param name="pictures">Each extracted frame's picture, by its published name.</param>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>The draw list of <paramref name="draw"/>, which must be one of the station draws.</summary>
    /// <param name="draw">A station's display, the save pod, or the access arms, each in one of its states.</param>
    /// <exception cref="InvalidDataException"><paramref name="draw"/> is not a station draw.</exception>
    internal static RoomObjectDrawLists.DrawList DrawListOf(RoomObjectDraw draw) =>
        TryGet(draw, out RoomObjectDrawLists.DrawList list) ? list : throw new InvalidDataException($"{draw} is not a station draw.");

    /// <summary>
    /// The draw list of a station draw (#1862): its block shape written as rows, the object's block first. A display writes
    /// its second block beside or above the first, a save pod its six two-block rows upward, and a retracted map arm its
    /// second block three across.
    /// </summary>
    /// <param name="request">Any room object's draw.</param>
    /// <param name="list">The draw list; the default when the draw is another object's.</param>
    /// <returns>Whether the draw is a station's.</returns>
    internal static bool TryGet(RoomObjectDraw request, out RoomObjectDrawLists.DrawList list)
    {
        if (!RoomObjectDrawIdentity.TryShape(StationObjectDraws.Family, request, out RoomBlockShape? shape))
        {
            list = default;
            return false;
        }
        StationDraw frame = RoomObjectDrawIdentity.FrameOf<StationDraw>(request, "station");
        list = RoomObjectShapeRun.DrawList(request, shape, [.. Ensure.Listed(StationFrameDefinitions.Frames, frame).Runs]);
        return true;
    }

    /// <summary>
    /// Published artwork IDs (#1994): each display's dim, lit and bright glow, and the save pod's and the access
    /// arms' states. These are identity selections, independent of the terrain. Only complete lists have IDs.
    /// </summary>
    /// <param name="request">The draw; another object's throws.</param>
    internal static string VisualId(RoomObjectDraw request) =>
        StationDrawKeys.Written.Of(RoomObjectDrawIdentity.FrameOf<StationDraw>(request, "station draw list"));

    /// <summary>Calculates the twenty complete station lists in published enumeration order.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> All
    {
        get
        {
            foreach (StationDraw frame in RoomObjectVisualIdDefinitions.StationPublishedOrder)
            {
                yield return DrawListOf(StationObjectDraws.Family.Of(frame));
            }
        }
    }
}
