namespace Rebirth.Values;

/// <summary>The Japanese subtitle under Samus's last words, and the languages it shows in.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EndingSubtitleData : PlacedPictureData
{
    /// <summary>The languages it shows in.</summary>
    public List<string> Languages { get; set; } = [];
}
