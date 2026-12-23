using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Which sets of graphics draw a door's cap, a gate's housing and a gate's switch in the same colours (#5514).</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The colouring of a door's cap or a part of a gate in every set of graphics that has none of its own for it.</summary>
    private const string PlainBarrierColouring = "plain";

    /// <summary>
    /// The colourings of each door's cap and part of a gate other than the plain one, by the thing's name as paths name it:
    /// the colouring's, which says whose colours they are, and the sets of graphics that show it. Every other set shows the
    /// plain one. The sets said to show one colouring draw every picture of the thing alike, which is held to as they are
    /// written (<see cref="EngineRoomObjects.WriteInColourings"/>).
    /// </summary>
    private static readonly Dictionary<string, (string Colouring, RoomGraphicsSet[] Sets)[]> BarrierColourings = new(StringComparer.Ordinal)
    {
        ["blue_cap"] = [OwnColouring(RoomGraphicsSet.Crocomire), OwnColouring(RoomGraphicsSet.WreckedShipMapPowerOff)],
        ["red_cap"] = [OwnColouring(RoomGraphicsSet.Crocomire), OwnColouring(RoomGraphicsSet.WreckedShipMapPowerOff)],
        ["green_cap"] = [OwnColouring(RoomGraphicsSet.Crocomire)],
        ["yellow_cap"] = [OwnColouring(RoomGraphicsSet.Crocomire)],
        ["grey_cap"] = [OwnColouring(RoomGraphicsSet.Crocomire), OwnColouring(RoomGraphicsSet.Kraid)],
        // The doorway a cap of any colour leaves as it stands open.
        ["open_cap"] = [OwnColouring(RoomGraphicsSet.Crocomire)],
        ["gate_housing"] =
        [
            ("brinstar", [RoomGraphicsSet.GreenBlueBrinstar, RoomGraphicsSet.RedBrinstarKraid]),
            OwnColouring(RoomGraphicsSet.HeatedNorfair), OwnColouring(RoomGraphicsSet.UnheatedNorfair), OwnColouring(RoomGraphicsSet.SandlessMaridia),
        ],
        ["blue_gate_switch"] =
        [
            ("brinstar", [RoomGraphicsSet.GreenBlueBrinstar, RoomGraphicsSet.RedBrinstarKraid]),
            ("norfair", [RoomGraphicsSet.HeatedNorfair, RoomGraphicsSet.UnheatedNorfair]), OwnColouring(RoomGraphicsSet.SandlessMaridia),
        ],
        ["red_gate_switch"] =
        [
            OwnColouring(RoomGraphicsSet.GreenBlueBrinstar), OwnColouring(RoomGraphicsSet.RedBrinstarKraid),
            ("norfair", [RoomGraphicsSet.HeatedNorfair, RoomGraphicsSet.UnheatedNorfair]), OwnColouring(RoomGraphicsSet.SandlessMaridia),
        ],
        ["green_gate_switch"] = [],
        ["yellow_gate_switch"] =
        [
            ("brinstar", [RoomGraphicsSet.GreenBlueBrinstar, RoomGraphicsSet.RedBrinstarKraid]),
            OwnColouring(RoomGraphicsSet.HeatedNorfair), OwnColouring(RoomGraphicsSet.UnheatedNorfair), OwnColouring(RoomGraphicsSet.SandlessMaridia),
        ],
    };

    /// <summary>The colouring one set of graphics alone shows, named as the set is.</summary>
    /// <param name="set">The set.</param>
    private static (string Colouring, RoomGraphicsSet[] Sets) OwnColouring(RoomGraphicsSet set) => (EngineRoomObjects.GraphicsName(set.ToString()), [set]);

    /// <summary>
    /// Writes a picture of a door's cap or a part of a gate once for each colouring the sets of graphics show it in, says which
    /// each shows, and returns the one path that names them all.
    /// </summary>
    /// <param name="folder">The folder of the asset tree its pictures go under.</param>
    /// <param name="name">The picture's name.</param>
    /// <param name="thing">The thing, one of <see cref="BarrierColourings"/>.</param>
    /// <param name="drawings">What each set that can show it draws, by the old game's names for the sets.</param>
    private string WriteBarrierPicture(string folder, string name, string thing, IReadOnlyDictionary<string, EngineRoomObjects.SetDrawing> drawings)
    {
        var coloured = new Dictionary<string, (string Colouring, EngineRoomObjects.SetDrawing Drawing)>(StringComparer.Ordinal);
        foreach ((string graphicsSet, EngineRoomObjects.SetDrawing drawing) in drawings)
        {
            string colouring = BarrierColourings[thing].Where(each => each.Sets.Any(set => set.ToString() == graphicsSet)).Select(each => each.Colouring).SingleOrDefault() ?? PlainBarrierColouring;
            SayColouring(EngineRoomObjects.GraphicsName(graphicsSet), thing, colouring);
            coloured.Add(graphicsSet, (colouring, drawing));
        }

        return RoomObjects.WriteInColourings(folder, name, thing, coloured);
    }
}
