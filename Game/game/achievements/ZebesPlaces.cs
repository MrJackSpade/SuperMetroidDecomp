namespace Game.Achievements;

/// <summary>
/// The rooms and kinds of enemy of Zebes some achievements go by (#5971), which nothing in the world's data sets apart: taken from
/// the asset extractor's definitions of the cartridge's rooms, doors and enemies, by the names the game's files give them.
/// </summary>
internal static class ZebesPlaces
{
    /// <summary>
    /// Kraid's Lair: the rooms reached through Warehouse Entrance's left door, as the randomizer's areas divide Brinstar, with the
    /// junction of Warehouse Entrance itself left out.
    /// </summary>
    public static readonly IReadOnlySet<string> KraidsLair = new HashSet<string>(StringComparer.Ordinal)
    {
        "rooms/brinstar/warehouse_zeela.room", "rooms/brinstar/warehouse_energy_tank.room", "rooms/brinstar/warehouse_kihunter.room",
        "rooms/brinstar/warehouse_save.room", "rooms/brinstar/mini_kraid.room", "rooms/brinstar/kraid_eye_door.room",
        "rooms/brinstar/kraid_refill.room", "rooms/brinstar/kraid.room", "rooms/brinstar/varia_suit.room",
    };

    /// <summary>
    /// Lower Norfair: the cartridge's block of Norfair's rooms from the Acid Statue on, where its music is Lower Norfair's; the
    /// elevator's upper room and the Lava Dive are Upper Norfair's.
    /// </summary>
    public static readonly IReadOnlySet<string> LowerNorfair = new HashSet<string>(StringComparer.Ordinal)
    {
        "rooms/norfair/acid_statue.room", "rooms/norfair/main_hall.room", "rooms/norfair/golden_torizo.room",
        "rooms/norfair/fast_ripper.room", "rooms/norfair/golden_torizo_energy_refill.room", "rooms/norfair/ridley.room",
        "rooms/norfair/lower_norfair_farming.room", "rooms/norfair/fast_pillars_setup.room", "rooms/norfair/mickey_mouse.room",
        "rooms/norfair/pillar.room", "rooms/norfair/plowerhouse.room", "rooms/norfair/worst_room_in_the_game.room",
        "rooms/norfair/amphitheatre.room", "rooms/norfair/lower_norfair_spring_ball_maze.room",
        "rooms/norfair/lower_norfair_escape_power_bombs.room", "rooms/norfair/red_kihunter_shaft.room", "rooms/norfair/wasteland.room",
        "rooms/norfair/metal_pirates.room", "rooms/norfair/three_musketeers.room", "rooms/norfair/ridley_energy_tank.room",
        "rooms/norfair/screw_attack.room", "rooms/norfair/lower_norfair_fireflea.room", "rooms/norfair/lower_norfair_save.room",
    };

    /// <summary>
    /// The rooms of Zebes whose map is hidden as they are first come into, so that their cells are not marked then: Ridley's, whose
    /// map shows only once he is dead.
    /// </summary>
    public static readonly IReadOnlySet<string> HidesMap = new HashSet<string>(StringComparer.Ordinal) { "rooms/norfair/ridley.room" };

    /// <summary>The rooms of Maridia entered only by sinking through quicksand from the room above.</summary>
    public static readonly IReadOnlySet<string> BeneathQuicksand = new HashSet<string>(StringComparer.Ordinal)
    {
        "rooms/maridia/botwoon_quicksand.room", "rooms/maridia/west_aqueduct_quicksand.room", "rooms/maridia/east_aqueduct_quicksand.room",
        "rooms/maridia/plasma_beach_quicksand.room", "rooms/maridia/west_sand_hole.room", "rooms/maridia/east_sand_hole.room",
    };

    /// <summary>The room of Lower Norfair whose gold ninja pirates shut Samus in until they are dead.</summary>
    public const string GoldPiratesRoom = "rooms/norfair/metal_pirates.room";

    /// <summary>The gold ninja pirates' data file.</summary>
    public const string GoldPirate = "enemies/ninja_pirate_gold.json";

    /// <summary>
    /// Every kind of enemy placed in the rooms of Zebes that can be killed, by its data file: the bosses and their parts left
    /// out, and what cannot be harmed, what is placed only in the escape, the shutters and barriers a power bomb clears, the flames
    /// a swooper leaves, and the Shaktool, which digs Samus's way.
    /// </summary>
    public static readonly IReadOnlySet<string> Species = new HashSet<string>(StringComparer.Ordinal)
    {
        "enemies/alcoon.json", "enemies/armored_zoomer.json", "enemies/atomic.json", "enemies/beetom.json", "enemies/boulder.json",
        "enemies/boyon.json", "enemies/bull.json", "enemies/cacatac.json", "enemies/choot.json", "enemies/covern.json",
        "enemies/dessgeega.json", "enemies/dessgeega_large.json", "enemies/dragon.json", "enemies/evir.json", "enemies/fake_kraid.json",
        "enemies/fireflea.json", "enemies/fune.json", "enemies/gamet.json", "enemies/geega.json", "enemies/geruta.json",
        "enemies/grapple_ripper.json", "enemies/holtz.json", "enemies/jet_ripper.json", "enemies/kago.json", "enemies/ki_hunter_green.json",
        "enemies/ki_hunter_red.json", "enemies/ki_hunter_yellow.json", "enemies/magdollite.json", "enemies/maridia_fly.json",
        "enemies/mella.json", "enemies/mellow.json", "enemies/metaree.json", "enemies/metroid.json", "enemies/mochtroid.json",
        "enemies/multiviola.json", "enemies/namihe.json", "enemies/ninja_pirate_gold.json", "enemies/orange_zoomer.json",
        "enemies/owtch.json", "enemies/powamp.json", "enemies/puyo.json", "enemies/rinka.json", "enemies/rio.json", "enemies/ripper.json",
        "enemies/sciser.json", "enemies/sidehopper.json", "enemies/sidehopper_large.json", "enemies/sidehopper_tourian.json",
        "enemies/skree.json", "enemies/skultera.json", "enemies/sova.json", "enemies/squeept.json", "enemies/tripper.json",
        "enemies/viola.json", "enemies/walking_pirate_gold.json", "enemies/walking_pirate_green.json", "enemies/walking_pirate_grey.json",
        "enemies/walking_pirate_magenta.json", "enemies/walking_pirate_red.json", "enemies/wall_pirate_gold.json",
        "enemies/wall_pirate_grey.json", "enemies/wall_pirate_magenta.json", "enemies/waver.json", "enemies/yapping_maw.json",
        "enemies/yard.json", "enemies/zeb.json", "enemies/zebbo.json", "enemies/zeela.json", "enemies/zero.json", "enemies/zoa.json",
        "enemies/zoomer.json",
    };
}
