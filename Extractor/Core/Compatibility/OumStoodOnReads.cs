using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// What the Oum's shove takes for its own place and size as it asks whether Samus stands on it (#5917). A box that only
/// shoves asks with the box's own record still in hand where the Oum's should be, so the words it reads are bytes of the
/// Oum's code bank past that record, the same on every touch of the box. A box that hurts her first asks truly, and has
/// none.
/// </summary>
/// <remarks>
/// Consulted as a box that only shoves is touched. Evidence: the touch is jumped to from $A0:9B4C with X holding the
/// box's record ($1878), and the shove at $A2:D38C calls $A0:ABE7 without setting X, which reads the Oum's place and
/// radii at $0F7A, $0F82, $0F7E and $0F84 indexed by X, in the Oum's bank. The jet's touch, $A2:D388, runs the common
/// touch at $A0:A477 first, which leaves X at the Oum's slot ($0E54).
/// </remarks>
public sealed partial class OumStoodOnReads
{
    /// <summary>Keeps the decoded words.</summary>
    /// <param name="byFrame">Each picture's boxes in their order, with the words each reads; null for a box that asks truly.</param>
    public OumStoodOnReads(IReadOnlyDictionary<EnemyFrameId, OumStoodOnWords?[]> byFrame) => ByFrame = Ensure.NotNull(byFrame);

    /// <summary>Each picture's boxes in their order, with the words each reads; null for a box that asks truly.</summary>
    public IReadOnlyDictionary<EnemyFrameId, OumStoodOnWords?[]> ByFrame { get; }
}

/// <summary>The four words a box of the Oum that only shoves reads as the Oum's place and radii.</summary>
public sealed partial class OumStoodOnWords
{
    /// <summary>Keeps the words, each as the sixteen bits read.</summary>
    /// <param name="x">Read as the Oum's place across.</param>
    /// <param name="xRadius">Read as its radius across.</param>
    /// <param name="y">Read as its place down.</param>
    /// <param name="yRadius">Read as its radius down.</param>
    public OumStoodOnWords(int x, int xRadius, int y, int yRadius) => (X, XRadius, Y, YRadius) = (x, xRadius, y, yRadius);

    /// <summary>Read as the Oum's place across.</summary>
    public int X { get; }

    /// <summary>Read as its radius across.</summary>
    public int XRadius { get; }

    /// <summary>Read as its place down.</summary>
    public int Y { get; }

    /// <summary>Read as its radius down.</summary>
    public int YRadius { get; }
}
