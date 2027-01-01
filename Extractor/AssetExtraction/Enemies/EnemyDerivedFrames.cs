using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// The enemy frames the cartridge never shows, made of its own: a frame with the change between two others laid on it
/// (#5943). Each is composed after every frame the cartridge stores is read, and is drawn from the bank of the frame it
/// is made from.
/// </summary>
internal static partial class EnemyDerivedFrames
{
    /// <summary>One frame made of the cartridge's.</summary>
    /// <param name="Base">The frame it is made from.</param>
    /// <param name="Plain">A frame that shows a part as <paramref name="Base"/> does.</param>
    /// <param name="Changed">The same frame as <paramref name="Plain"/> with that part drawn differently.</param>
    internal sealed partial record Derived(EnemyFrameId Base, EnemyFrameId Plain, EnemyFrameId Changed);

    /// <summary>Each derived frame, with what it is made of.</summary>
    internal static IReadOnlyDictionary<EnemyFrameId, Derived> Frames { get; } = new Dictionary<EnemyFrameId, Derived>
    {
        // A Chozo statue's eye glowing as it waits with its hands cupped: the cartridge lights it only with the hand open,
        // by one character of its head, which is the same in every pose.
        [EnemyFrameId.ChozoStatueLowerNorfairHandsCuppedEyeGlowing] = new(EnemyFrameId.ChozoStatueLowerNorfairHandsCupped,
            EnemyFrameId.ChozoStatueLowerNorfairHandOpen, EnemyFrameId.ChozoStatueLowerNorfairHandOpenEyeGlowing),
        [EnemyFrameId.ChozoStatueWreckedShipHandsCuppedEyeGlowing] = new(EnemyFrameId.ChozoStatueWreckedShipHandsCupped,
            EnemyFrameId.ChozoStatueWreckedShipHandOpen, EnemyFrameId.ChozoStatueWreckedShipHandOpenEyeGlowing),
    };

    /// <summary>The frame a derived frame is drawn from the bank of: the frame it is made from; any other frame itself.</summary>
    /// <param name="frame">The frame.</param>
    internal static EnemyFrameId StoredFor(EnemyFrameId frame) => Frames.TryGetValue(frame, out Derived? derived) ? derived.Base : frame;

    /// <summary>
    /// The parts of <paramref name="derived"/>: those of its base, each part that its plain frame shows and its changed frame
    /// does not taken from the changed frame, which shows a part of the same place and size in its stead.
    /// </summary>
    /// <param name="derived">The frame and what it is made of.</param>
    /// <param name="frames">The parts of every frame the cartridge stores.</param>
    /// <exception cref="InvalidDataException">
    /// The plain and changed frames do not differ by parts of the same places and sizes, or the base does not show a
    /// changed part as the plain frame does.
    /// </exception>
    internal static SpritePart[] Compose(Derived derived, IReadOnlyDictionary<EnemyFrameId, EnemySpritemapParts> frames)
    {
        EnemySpritemapParts plain = frames[derived.Plain], changed = frames[derived.Changed];
        SpritePart[] was = [.. plain.Except(changed)], now = [.. changed.Except(plain)];
        if (was.Length == 0 || was.Length != now.Length)
            throw new InvalidDataException($"{derived.Plain} and {derived.Changed} do not differ part for part.");
        SpritePart[] parts = [.. frames[derived.Base]];
        foreach (SpritePart part in was)
        {
            SpritePart instead = now.Single(other => other.Offset == part.Offset && other.Large == part.Large);
            int at = Array.IndexOf(parts, part);
            if (at < 0 || Array.IndexOf(parts, part, at + 1) >= 0)
                throw new InvalidDataException($"{derived.Base} does not show the part {derived.Changed} changes once, as {derived.Plain} does.");
            parts[at] = instead;
        }
        return parts;
    }
}
