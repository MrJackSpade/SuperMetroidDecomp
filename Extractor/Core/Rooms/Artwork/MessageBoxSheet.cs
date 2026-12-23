using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.Artwork;

/// <summary>
/// The extracted pre-coloured gameplay message boxes of one tileset's rooms (#1392, #1466): one image of each form a
/// message takes (each button a panel can name, each save choice), named by the frame name of the form it shows and
/// coloured with the tileset's standard effect overlay colours and the two colours a message box installs.
/// </summary>
public sealed partial class MessageBoxSheet
{
    /// <summary>The written name of the message boxes of <paramref name="tileset"/>'s rooms.</summary>
    /// <param name="tileset">The tileset whose colours the boxes are drawn in.</param>
    public static string NameOf(TilesetDefinition tileset) => $"Messages.{RoomBlockSheet.NameOf(tileset)}";
}
