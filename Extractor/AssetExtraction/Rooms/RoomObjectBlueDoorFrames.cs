using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The extracted pictures of the sixteen blue-door cap frames (#1557), and the published names that key them.</summary>
public static partial class RoomObjectBlueDoorFrames
{
    /// <summary>
    /// The looks that show another look's artwork, with the look whose artwork each shows: the closed cap drawn solid shows
    /// the closed cap's, so it shares that frame's name.
    /// </summary>
    private static readonly Dictionary<DoorCapLook, DoorCapLook> SharedPictures = new Dictionary<DoorCapLook, DoorCapLook>
    {
        [DoorCapLook.ClosedSolid] = DoorCapLook.Closed,
    };


    /// <summary>The blue-door cap as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Blue-door", Editable, VisualId);

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    /// <param name="pictures">Each extracted frame's picture, by its published name.</param>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(WithClosedSolidCaps(RoomObjectFrameExtractor.Images(pictures, Family)));

    /// <summary>
    /// The extracted caps' pictures and, under each facing's closed cap drawn solid, the picture of that facing's closed
    /// cap, which it shows (#1627).
    /// </summary>
    /// <param name="caps">The sixteen extracted frames; copied.</param>
    internal static RoomObjectFrameImages<RoomObjectDraw> WithClosedSolidCaps(RoomObjectFrameImages<RoomObjectDraw> caps)
    {
        var pictures = new Dictionary<RoomObjectDraw, RoomObjectFrameImage>(caps.All);
        foreach (ColoredDoorOrientation orientation in Enum.GetValues<ColoredDoorOrientation>())
        {
            RoomObjectDraw solid = BlueDoorCaps.ClosedSolid(orientation);
            pictures.Add(solid, caps.Image(BlueDoorCaps.VisualSource(solid)));
        }
        return new RoomObjectFrameImages<RoomObjectDraw>(pictures);
    }

    /// <summary>Sixteen original artwork identities; each facing's closed cap drawn solid shows its closed cap's.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> Editable
    {
        get
        {
            foreach (ColoredDoorOrientation orientation in DoorCapOrientations.InTableOrder)
                foreach (DoorCapLook look in DoorCaps.OpeningLooks)
                {
                    yield return DrawListOf(BlueDoorCaps.Family.Of(new BlueDoorCaps.Draw(orientation, look)));
                }
        }
    }

    /// <summary>The draw list of <paramref name="draw"/>, which must be one of the blue door cap draws.</summary>
    /// <param name="draw">A blue cap facing one of four ways: closed, closed and drawn solid, or sliding aside.</param>
    /// <exception cref="InvalidDataException"><paramref name="draw"/> is not a blue door cap draw.</exception>
    internal static RoomObjectDrawLists.DrawList DrawListOf(RoomObjectDraw draw) =>
        TryGet(draw, out RoomObjectDrawLists.DrawList list) ? list : throw new InvalidDataException($"{draw} is not a blue door cap draw.");

    /// <summary>Builds the draw list of a recognized blue cap from how its cells collide.</summary>
    /// <param name="request">Any room object's draw.</param>
    /// <param name="list">The draw list; the default when the draw is another object's.</param>
    /// <returns>Whether the draw is a blue cap's.</returns>
    internal static bool TryGet(RoomObjectDraw request, out RoomObjectDrawLists.DrawList list)
    {
        bool found = RoomObjectDrawIdentity.TryFrame<BlueDoorCaps.Draw>(request, out BlueDoorCaps.Draw cap);
        list = found ? RoomObjectShapeRun.DrawList(request, cap.Blocks, RoomObjectShapeRun.Line(cap.LineAxis, cap.Blocks)) : default;
        return found;
    }

    /// <summary>Names an editable cap frame by direction and what it shows (#1994).</summary>
    /// <param name="request">The draw; another object's, or a cleared cap, throws.</param>
    internal static string VisualId(RoomObjectDraw request)
    {
        if (!RoomObjectDrawIdentity.TryFrame<BlueDoorCaps.Draw>(request, out var draw))
            throw new InvalidDataException($"Blue-door draw {request} has no visual ID.");
        string direction = DoorCapOrientations.VisualName(draw.Orientation);
        DoorCapLook shown = SharedPictures.TryGetValue(draw.Look, out DoorCapLook picture) ? picture : draw.Look;
        return $"{direction}-{DoorCapLookNames.VisualName(shown)}";
    }

}
