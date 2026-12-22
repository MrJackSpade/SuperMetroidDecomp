namespace Rebirth.Values;

/// <summary>
/// A row a control adds to its column of the equipment page: the picture of the column's box made longer, laid over the
/// page's base where the box ended.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EquipmentRowData : PlacedPictureData
{
    /// <summary>How far down it moves the controls beneath it.</summary>
    public int Height { get; set; }
}
