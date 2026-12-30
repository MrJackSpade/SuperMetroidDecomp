using Engine.Content;
using Engine.Configuration;
using Engine.Core;
using Rebirth.Values;

namespace Game.Menus;

/// <summary>
/// A scene the menus play to show what a setting or a mod does (<see cref="ModernLiveRoom"/>): a room, where Samus starts in it, what
/// she has and what is pressed, written as one of the title's demos is.
/// </summary>
/// <param name="Name">What it is known by, which a failure of it names.</param>
/// <param name="Data">The scene; null for one that is a file of the game's, one of the title's own demos or a scene a setting is shown by, whose file <paramref name="Name"/> then is.</param>
internal sealed record LiveScene(string Name, AttractDemoData? Data = null)
{
    /// <summary>How tall it is shown on the page at the most, and the least it is still worth showing at, where more is said over it.</summary>
    public float Tall { get; init; } = TallToCome;

    /// <summary>The least it is still worth showing at.</summary>
    public const float Least = 30;

    /// <summary>
    /// How tall it is shown at the least where what is said over it can be said shorter. One of a mod offered has the room
    /// kept for it while it was still to come (<see cref="KeptToCome"/>), so that nothing moves as it does.
    /// </summary>
    public float Kept => ShowsHud || Among is not null ? KeptToCome : 56;

    /// <summary>How tall the room kept for one still to come is at the least: enough for any.</summary>
    public const float KeptToCome = 74;

    /// <summary>How tall one is shown at the most where nothing else is said of it.</summary>
    public const float TallToCome = 90;

    /// <summary>How large the game's pixels are shown, as a share of the page's own.</summary>
    public float Near { get; init; } = 0.7f;

    /// <summary>Whether it shows the whole of the game's display with its HUD, and not the room close about Samus.</summary>
    public bool ShowsHud { get; init; }

    /// <summary>Whether it tells what it is for standing still too, as a room's light does. It is then shown so with REDUCED MOTION on, where no other is shown.</summary>
    public bool TellsStill { get; init; }

    /// <summary>The mod it shows, by its id, which is then on with what it needs, and no other; null for one that shows a setting, played with the mods as they are.</summary>
    public string? Mod { get; init; }

    /// <summary>The mods <see cref="Mod"/> is among, for one shown by its clip (<see cref="OfferedClips"/>); null for the player's own.</summary>
    public InstalledMods? Among { get; init; }

    /// <summary>What is wrong with the scene its mod gives, which is told in its place; null for one that can be played.</summary>
    public ModFailure? Failure { get; init; }

    /// <summary>The saved game it takes up where it was saved, its world, progress and all Samus carries; null for a scene that says what she has.</summary>
    public SaveData? Save { get; init; }

    /// <summary>The updates a saved game is seen for before it is taken up again.</summary>
    private const int SaveLasts = 3600;

    /// <summary>The room <paramref name="save"/> would be taken up in, with Samus standing there as she is once it is.</summary>
    public static LiveScene Of(SaveData save)
    {
        ArgumentNullException.ThrowIfNull(save);
        return new(save.Room, new AttractDemoData
        {
            Room = save.Room, EntryPoint = save.EntryPoint, Start = new() { Facing = "right", As = "facing_forward" }, LastsUpdates = SaveLasts,
        }) { Save = save };
    }

    /// <summary>
    /// Whether it would flash at who has the settings so. It then keeps still until they are changed, so that it flashes
    /// only for who asked to see it.
    /// </summary>
    public Func<IConfiguration, bool> Flashes { get; init; } = static _ => false;

    /// <summary>The scene as it is played.</summary>
    public AttractDemoData DataIn(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return Data ?? content.Data<AttractDemoData>(Name);
    }
}
