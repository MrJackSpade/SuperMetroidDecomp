namespace Engine.Core;

/// <summary>
/// What one frame drawn in a diagnostic run cost (<see cref="FrameTimes"/>), in milliseconds but for the counts: where
/// the game was (its mode, and the room in play, empty for none), how many updates of the game were played in it and
/// their time, the time of every node's processing after them, the CPU's drawing of every viewport, the GPU's (Godot
/// knows it a frame or two late: it is the one known as this frame was processed), the time from the start of the
/// frame before to the start of this one, the garbage collector's pauses and collections since the frame before, the
/// draw calls of the last frame drawn, and the lights on, with those that cast shadows (counted every so many frames).
/// </summary>
/// <param name="Frame">Which frame of the run it is, from 1.</param>
/// <param name="Mode">The game's mode as it ended, by its class's name.</param>
/// <param name="Room">The room in play, by its file's name; empty for none.</param>
/// <param name="Updates">How many updates of the game were played in it.</param>
/// <param name="UpdateMs">How long they took, together.</param>
/// <param name="ProcessMs">How long every node's processing took after them.</param>
/// <param name="CpuDrawMs">How long the CPU took to draw every viewport and to set the frame up.</param>
/// <param name="GpuMs">How long the graphics card took to draw every viewport, a frame or two before.</param>
/// <param name="FrameMs">How long after the start of the frame before it started.</param>
/// <param name="GcMs">How long the garbage collector held the game since the frame before.</param>
/// <param name="Gcs">How many collections there were since the frame before.</param>
/// <param name="DrawCalls">The draw calls of the last frame drawn.</param>
/// <param name="LightsOn">How many lights were on when they were last counted.</param>
/// <param name="Shadowed">How many of those cast shadows.</param>
public readonly record struct FrameTime(
    int Frame,
    string Mode,
    string Room,
    int Updates,
    double UpdateMs,
    double ProcessMs,
    double CpuDrawMs,
    double GpuMs,
    double FrameMs,
    double GcMs,
    int Gcs,
    int DrawCalls,
    int LightsOn,
    int Shadowed)
{
    /// <summary>Where the frame was, as the summary groups frames: the room in play, or the mode where none is.</summary>
    public string Place => Room.Length > 0 ? Room : Mode;
}
