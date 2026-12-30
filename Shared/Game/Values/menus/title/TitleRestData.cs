namespace Rebirth.Values.Game;

/// <summary>Where the title at rest stands its prompt and the box that asks whether to quit, in pixels of the standard screen, and when the prompt shows, in updates.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class TitleRestData
{
    /// <summary>Where PRESS START stands down: in the quiet dark band between the lab's consoles and its floor, where the cartridge's copyright stood, its letters three pixels clear of each.</summary>
    public int PromptY { get; set; }

    /// <summary>How far down the modern prompt's middle stands, clear of the foot of the Metroid's capsule.</summary>
    public float PressY { get; set; }

    /// <summary>How far up from the display's foot the middle of the modern copyright stands.</summary>
    public float CopyrightUp { get; set; }

    /// <summary>How far round the corner's buttons a press takes none of them and does not begin either: a near miss.</summary>
    public int NearMiss { get; set; }

    /// <summary>How long PRESS START, and the corner with it, waits unseen as the title comes to rest.</summary>
    public int PromptWait { get; set; }

    /// <summary>How long it then takes to fade in.</summary>
    public int PromptFadeIn { get; set; }

    /// <summary>How long it shows as it blinks after that.</summary>
    public int PromptShown { get; set; }

    /// <summary>How long it is hidden as it blinks.</summary>
    public int PromptHidden { get; set; }

    /// <summary>How wide the box that asks whether to quit is.</summary>
    public int BoxWidth { get; set; }

    /// <summary>How tall the box is.</summary>
    public int BoxHeight { get; set; }

    /// <summary>Where the box's question stands down within it.</summary>
    public int QuestionY { get; set; }

    /// <summary>Where the box's choices stand down within it.</summary>
    public int ChoicesY { get; set; }

    /// <summary>How far in from its edges the corners of the box's frame reach.</summary>
    public int FrameCorner { get; set; }

    /// <summary>How far left of a choice's words the bullet that marks it chosen stands.</summary>
    public int CursorLeft { get; set; }

    /// <summary>The colour the box is filled with, before how much of it shows.</summary>
    public string BoxFill { get; set; } = "";

    /// <summary>How much of the box's fill shows, 1 being all of it: a little of the title shows through.</summary>
    public float BoxFillShown { get; set; }
}
