using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>Validated decoding of top-level music track control words.</summary>
internal static partial class MusicTrackControls
{
    /// <summary>The track word naming each control.</summary>
    private static readonly Dictionary<int, MusicTrackControl> controls = new()
    {
        [0x0080] = MusicTrackControl.FastForwardOn,
        [0x0081] = MusicTrackControl.FastForwardOff,
    };

    /// <summary>Distinguishes a control word from a phrase pointer, end marker or repeat count.</summary>
    /// <param name="record">A word of a track's top-level program.</param>
    /// <param name="control">The control it is; the enum's default where it is something else.</param>
    /// <returns>Whether it is a control.</returns>
    internal static bool TryDecode(int record, out MusicTrackControl control) => controls.TryGetValue(record, out control);

    /// <summary>True when <paramref name="record"/> is exactly <paramref name="control"/>.</summary>
    /// <param name="record">A word of a track's top-level program.</param>
    /// <param name="control">The control asked about.</param>
    internal static bool Is(int record, MusicTrackControl control) =>
        TryDecode(record, out MusicTrackControl decoded) && decoded == control;

    /// <summary>The control word of <paramref name="control"/>.</summary>
    /// <param name="control">Fast forward turned on ($0080) or off ($0081).</param>
    /// <exception cref="InvalidOperationException">The control has no word.</exception>
    internal static int Encode(MusicTrackControl control) => controls.Single(entry => entry.Value == control).Key;
}
