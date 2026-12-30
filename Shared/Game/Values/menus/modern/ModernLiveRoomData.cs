namespace Rebirth.Values.Game;

/// <summary>How a scene of the game played within a page of the modern menus comes and stays, in updates, and how its words of a failure stand.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernLiveRoomData
{
    /// <summary>The updates the cursor rests before the scene is begun.</summary>
    public int Rests { get; set; }

    /// <summary>How long the cursor rests first where the scene is played behind a page, where it may be only passing.</summary>
    public int RestsBehind { get; set; }

    /// <summary>The updates the scene takes to show or go.</summary>
    public int Shows { get; set; }

    /// <summary>The updates the scene is kept unseen before it is let go.</summary>
    public int Kept { get; set; }

    /// <summary>The updates a message of it is up for before it is put away.</summary>
    public int MessageStays { get; set; }

    /// <summary>For how many updates a filter is asked for before it is made: one passed on the way down a list is not.</summary>
    public int FilterRests { get; set; }

    /// <summary>The size of the words that tell of a failure.</summary>
    public int ToldSize { get; set; }

    /// <summary>How far those words stand in from the frame's edge.</summary>
    public int ToldInset { get; set; }
}
