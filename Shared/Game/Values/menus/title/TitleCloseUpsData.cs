namespace Rebirth.Values.Game;

/// <summary>The numbers of the lit opening's scenes between its cards, which are not the cartridge's: how long each lasts, what of the lab each looks at and how the capsule's cold lies in them.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class TitleCloseUpsData
{
    /// <summary>How long each scene but the last lasts, in updates.</summary>
    public List<int> Lastings { get; set; } = [];

    /// <summary>The fewest updates the last scene is given, however long the cards are.</summary>
    public int ShortestLast { get; set; }

    /// <summary>The update of the opening, from its first, the entrance begins on under the theme.</summary>
    public int EntranceOnTheTheme { get; set; }

    /// <summary>The capsule the first scene looks at, in the floor's own points.</summary>
    public PlaceData Capsule { get; set; } = new();

    /// <summary>How far the first scene's look sinks as it draws closer, in the floor's own points.</summary>
    public float CapsuleBaseDrop { get; set; }

    /// <summary>The point of the floor between the two monitors, a little below them, in the floor's own points.</summary>
    public PlaceData Monitors { get; set; } = new();

    /// <summary>The faint cold light the fog is seen by in the second and third scenes.</summary>
    public double FogSeen { get; set; }

    /// <summary>When the capsule vents in the first scene, in seconds into it.</summary>
    public double VentsAt { get; set; }

    /// <summary>How far the capsule's cold has lifted off the floor in the monitors' scene and as the dead's begins, a share of its whole lift.</summary>
    public double FloorLift { get; set; }

    /// <summary>How far the capsule's cold has lifted by the end of the dead's scene, a share of its whole lift.</summary>
    public double DeadLift { get; set; }

    /// <summary>The dead lying before the capsule, in the floor's own points.</summary>
    public PlaceData Dead { get; set; } = new();

    /// <summary>The longest a card stays once typed in the lit opening, in updates.</summary>
    public int CardHold { get; set; }

    /// <summary>How long the first card waits lit before typing, in updates.</summary>
    public int FirstCardWait { get; set; }

    /// <summary>The middle of the standard screen, in pixels, where each scene's point of the floor is put.</summary>
    public PlaceData ScreenMiddle { get; set; } = new();

    /// <summary>How far a card's glow reaches past its words, in pixels.</summary>
    public float CardGlowReach { get; set; }

    /// <summary>The least of a card's words that shows as they flicker, 1 being all of them.</summary>
    public float CardFlickerLeast { get; set; }

    /// <summary>How much more of a card's words shows at the flicker's brightest.</summary>
    public float CardFlickerSwing { get; set; }
}
