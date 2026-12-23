using System.Runtime.CompilerServices;
using Engine.World;
using Rebirth.Json;

namespace Game;

/// <summary>
/// The escape of a world laid out anew (#5242), which may lead through any room of it: what is so of the world from its
/// beginning on, whether its stations save through it, what more Samus's beam opens through it, and how long it lasts.
/// It is what the game adds to such a layout (<see cref="WorldLayout.Added"/>), under <see cref="Part"/>, and is kept
/// and saved with it.
/// </summary>
[JsonSerializable]
[JsonNaming(JsonCase.Pascal)]
[Rebirth.Shared.NotForMods("A saved game holds it.")]
public sealed partial class LaidEscape
{
    /// <summary>The name it is added to a layout under.</summary>
    public const string Part = "escape";

    /// <summary>The escapes read of the layouts asked about, each read once.</summary>
    private static readonly ConditionalWeakTable<WorldLayout, Kept> OfLayouts = new();

    /// <summary>What a layout was read to add: its escape, or none.</summary>
    private sealed record Kept(LaidEscape? Escape);

    /// <summary>The facts recorded as it begins, so that no room the way out leads through is held shut.</summary>
    [JsonName("Records")]
    public List<string> RecordsAsItBegins { get; set; } = [];

    /// <summary>Whether a station saves while it is under way.</summary>
    public bool StationsSave { get; set; }

    /// <summary>The kinds of hit her strongest beam carries besides its own while it is under way, by name.</summary>
    public List<string> BeamAlsoCarries { get; set; } = [];

    /// <summary>How long it lasts, in hundredths of a second; none for the game's own time.</summary>
    public int? Time { get; set; }

    /// <summary>It as a layout is given it to add (<see cref="WorldIndex.Laid"/>).</summary>
    public IReadOnlyDictionary<string, string> AsAdded() => new Dictionary<string, string> { [Part] = Serialize() };

    /// <summary>The escape <paramref name="layout"/> adds; none for a world whose escape is the game's own, as the authored one.</summary>
    public static LaidEscape? Of(WorldLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        return OfLayouts.GetValue(layout, static laid =>
        {
            if (!laid.Added.TryGetValue(Part, out string? written))
                return new Kept(null);
            var escape = new LaidEscape();
            escape.Deserialize(written);
            return new Kept(escape);
        }).Escape;
    }
}
