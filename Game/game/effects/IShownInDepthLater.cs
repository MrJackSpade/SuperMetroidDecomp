namespace Game.Effects;

/// <summary>
/// A shot that is in the room for a time before it is something to see, as one that gathers inside what fires it. It
/// says only whether that time is over; what is drawn for it, or not drawn, is the effects' to decide.
/// </summary>
public interface IShownInDepthLater
{
    /// <summary>Whether the shot is shown in depth yet: false while it is still unseen, as while it gathers.</summary>
    bool IsShownInDepth { get; }
}
