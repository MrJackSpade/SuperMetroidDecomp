namespace Rebirth.Values.Game;

/// <summary>A screen of a demo's room whose scrolling the demo sets before play.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class AttractScreenData : PlaceData
{
    /// <summary>How it scrolls.</summary>
    public ScreenScroll Scroll { get; set; }
}
