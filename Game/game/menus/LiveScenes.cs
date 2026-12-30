using Engine.Settings;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// The scenes the settings are shown by, each for the rows it is played beside. A setting of play is shown where nothing
/// else happens, and with the same presses whichever way it is set, so that what differs is what it does. Each is data,
/// written as one of the title's demos is: the room, where Samus stands in it, what she has and what is pressed.
/// </summary>
internal static class LiveScenes
{
    /// <summary>One of the title's demos: level ground, plants that glow, Samus looking ahead of her, and shots.</summary>
    private static readonly LiveScene Light = new("menus/demos/second_set_3.json") { TellsStill = true };

    /// <summary>Each of what she carries chosen in turn, and two of them fired.</summary>
    private static readonly LiveScene Hud = new("menus/live/hud.json") { ShowsHud = true };

    /// <summary>What a filter is shown by, drawn through it (<see cref="ModernRow.Filter"/>).</summary>
    public static LiveScene Filtered { get; } = Light with { Tall = 130 };

    /// <summary>The scene of each row, by the name of its words.</summary>
    private static readonly Dictionary<string, LiveScene> Scenes = new(StringComparer.Ordinal)
    {
        ["menu_enable_lights"] = Light, ["menu_darkness"] = Light, ["menu_visor_light"] = Light, ["menu_3d_effects"] = Light,

        // Three shots and a Power Bomb, in a hollow among plants that glow, which a hopper comes down into.
        ["menu_soft_flashes"] = new("menus/live/soft_flashes.json") { Flashes = static settings => !new StandardSettings(settings).SoftFlashes },

        // The hopper comes down on her.
        ["menu_flashing"] = new("menus/live/flashing.json") { Flashes = static settings => new PlayerSettings(settings).Flashing },

        ["menu_hud_style"] = Hud, ["menu_weapon_display"] = Hud, ["menu_weapon_switcher"] = Hud,

        // The first Missile is shot out of its orb and taken.
        ["menu_modern_banners"] = new("menus/live/banners.json") { ShowsHud = true },

        // Each tab shows what is most seen of what it holds.
        ["menu_graphics"] = Light, ["menu_hud"] = Hud,

        // A long hallway of level ground with nothing living in it.
        ["menu_auto_run"] = new("menus/live/auto_run.json"),

        // A shot, and back from it with the shot held.
        ["menu_moonwalk"] = new("menus/live/moonwalk.json"),

        // A jump straight up, and jump again on the way with a way held.
        ["menu_respin"] = new("menus/live/respin.json"),

        // A run up, a low leap and the landing.
        ["menu_speedkeep"] = new("menus/live/speedkeep.json"),

        // Jumps too soon after one another for the Space Jump's own timing, over the open ground the ship comes down on, high and wide.
        ["menu_infinite_space_jump"] = new("menus/live/infinite_space_jump.json"),

        // Falling she aims under her, and then the way behind her is pressed too: over a cliff, which she comes down on or past.
        ["menu_turn_aiming_down"] = new("menus/live/turn_aiming_down.json"),

        // The hopper comes down on the charge she holds.
        ["menu_charge_saw"] = new("menus/live/charge_saw.json"),
    };

    /// <summary>The rows shown by a scene, by the names of their words.</summary>
    public static IEnumerable<string> Rows => Scenes.Keys;

    /// <summary>The scene the row whose words are named <paramref name="row"/> is shown by; null for one told in words alone.</summary>
    public static LiveScene? For(string row) => Scenes.GetValueOrDefault(row);
}
