using System.Globalization;
using Engine.Settings;
using Game.Data;
using Game.Settings;
using Rebirth.Values;

namespace Game.Menus;

/// <summary>
/// The scenes the settings are shown by, each for the rows it is played beside. A setting of play is shown where nothing
/// else happens, and with the same presses whichever way it is set, so that what differs is what it does.
/// </summary>
internal static class LiveScenes
{
    /// <summary>A long hallway of level ground with nothing living in it, and where Samus stands on its floor.</summary>
    private const string Hallway = "rooms/crateria/statues_hallway.room";
    private const int HallwayFloor = 171;

    /// <summary>The open ground the ship comes down on, high and wide.</summary>
    private const string LandingSite = "rooms/crateria/landing_site.room";

    /// <summary>A hollow among plants that glow, which a hopper comes down into.</summary>
    private const string Hollow = "rooms/brinstar/green_hill_zone.room";

    /// <summary>One of the title's demos: level ground, plants that glow, Samus looking ahead of her, and shots.</summary>
    private static readonly LiveScene Light = new("menus/demos/second_set_3.json") { TellsStill = true };

    /// <summary>Each of what she carries chosen in turn, and two of them fired.</summary>
    private static readonly LiveScene Hud = Of("hud", "rooms/brinstar/morph_ball.room", 1600, 699,
        "50, 3 item_select, 35, 3 attack, 40, 3 item_select, 35, 3 attack, 50, 3 item_select, 60, 3 item_select, 60, 3 item_cancel, 40",
        ["grapple_beam", "xray_scope"], new() { ["energy"] = 299, ["missiles"] = 30, ["super_missiles"] = 10, ["power_bombs"] = 10 }) with { ShowsHud = true };

    /// <summary>What a filter is shown by, drawn through it (<see cref="ModernRow.Filter"/>).</summary>
    public static LiveScene Filtered { get; } = Light with { Tall = 130 };

    /// <summary>The scene of each row, by the name of its words.</summary>
    private static readonly Dictionary<string, LiveScene> Scenes = new(StringComparer.Ordinal)
    {
        ["menu_enable_lights"] = Light, ["menu_darkness"] = Light, ["menu_visor_light"] = Light, ["menu_3d_effects"] = Light,

        // Three shots and a Power Bomb.
        ["menu_soft_flashes"] = Of("soft flashes", Hollow, 1378, 939, "40, 3 attack, 37, 3 attack, 37, 2 choose_power_bomb, 10, 3 down, 8, 3 down, 20, 3 attack, 150",
            ["morph_ball", "bombs"], new() { ["energy"] = 199, ["power_bombs"] = 20 }) with { Flashes = static settings => !new StandardSettings(settings).SoftFlashes },

        // The hopper comes down on her.
        ["menu_flashing"] = Of("flashing", Hollow, 1378, 939, "310", capacities: new() { ["energy"] = 199 }) with { Flashes = static settings => new PlayerSettings(settings).Flashing },

        ["menu_hud_style"] = Hud, ["menu_weapon_display"] = Hud, ["menu_weapon_switcher"] = Hud,

        // The first Missile is shot out of its orb and taken.
        ["menu_modern_banners"] = Of("banners", "rooms/brinstar/first_missile.room", 190, 139, "30, 25 left, 4, 3 attack, 34, 60 left, 100", facing: "left") with { ShowsHud = true },

        // Each tab shows what is most seen of what it holds.
        ["menu_graphics"] = Light, ["menu_hud"] = Hud,

        ["menu_auto_run"] = Of("auto run", Hallway, 100, HallwayFloor, "40, 170 right, 30"),

        // A shot, and back from it with the shot held.
        ["menu_moonwalk"] = Of("moonwalk", Hallway, 500, HallwayFloor, "40, 20 attack, 70 attack left, 50"),

        // A jump straight up, and jump again on the way with a way held.
        ["menu_respin"] = Of("respin", Hallway, 100, HallwayFloor, "40, 14 jump, 4, 20 right, 30 jump right, 40"),

        // A run up, a low leap and the landing.
        ["menu_speedkeep"] = Of("speedkeep", Hallway, 100, HallwayFloor, "30, 105 right run, 8 right run jump, 95 right run, 10", ["speed_booster"]),

        // Jumps too soon after one another for the Space Jump's own timing.
        ["menu_infinite_space_jump"] = Of("infinite space jump", LandingSite, 720, 1190,
            "50, 12 right, 22 right jump, 16 right, 6 right jump, 14 right, 6 right jump, 14 right, 6 right jump, 14 right, 6 right jump, 14 right, 6 right jump, 14 right, 6 right jump, 50 right, 30",
            ["space_jump"]),

        // Falling she aims under her, and then the way behind her is pressed too: over a cliff, which she comes down on or past.
        ["menu_turn_aiming_down"] = Of("turn aiming down", LandingSite, 1580, 330, "8, 12 down right, 12 down, 55 down left, 60", from: "falling"),

        // The hopper comes down on the charge she holds.
        ["menu_charge_saw"] = Of("charge saw", Hollow, 1378, 939, "20, 260 attack, 40", ["charge_beam"], new() { ["energy"] = 199 }),
    };

    /// <summary>The rows shown by a scene, by the names of their words.</summary>
    public static IEnumerable<string> Rows => Scenes.Keys;

    /// <summary>The scene the row whose words are named <paramref name="row"/> is shown by; null for one told in words alone.</summary>
    public static LiveScene? For(string row) => Scenes.GetValueOrDefault(row);

    /// <summary>
    /// A scene of <paramref name="room"/> with Samus at a place of it, standing or as given, and <paramref name="pressed"/>, stretch by
    /// stretch, parted by commas: each its updates and then the actions held through it.
    /// </summary>
    private static LiveScene Of(string name, string room, int x, int y, string pressed, List<string>? equipment = null, Dictionary<string, int>? capacities = null, string facing = "right", string from = "standing")
    {
        List<DemoStretchData> inputs =
        [
            .. from stretch in pressed.Split(',', StringSplitOptions.TrimEntries)
               let words = stretch.Split(' ')
               select new DemoStretchData { Updates = int.Parse(words[0], CultureInfo.InvariantCulture), Held = [.. words.Skip(1)] },
        ];
        return new(name, new AttractDemoData
        {
            Room = room,
            Inputs = inputs,
            LastsUpdates = inputs.Sum(stretch => stretch.Updates),
            Start = new() { X = x, Y = y, Facing = facing, As = from },
            View = new() { X = Math.Max(0, x - 128), Y = Math.Max(0, y - 150) },
            Equipment = equipment,
            Capacities = capacities,
            Amounts = capacities is null ? null : new(capacities),
        });
    }
}
