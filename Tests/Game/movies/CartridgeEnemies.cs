namespace Game.Tests.Movies;

/// <summary>
/// How each kind of enemy the cartridge keeps in its list is held against the game: the oracle's side of a movie's
/// check, built up as the movies reach each kind. The cartridge names a kind by the address of its header.
/// </summary>
/// <remarks>
/// <para>
/// The game has no list of places as the cartridge has. Enemies are compared as sets of places: every entry of the
/// cartridge's list whose kind names a type of the game, against every living enemy of that type in the room.
/// </para>
/// <para>
/// Adding a kind: find what it is (<c>Extractor/AssetExtraction/CartridgeTables/EnemyHeaderWords.cs</c>
/// names every header), find what plays it in the game, and say so here. A kind the game plays as one of its enemies
/// names that enemy's type. A kind the game plays as something that is not one of the room's enemies (a room object,
/// a part of a boss that the boss draws itself, a thing a cinematic owns) names no type and says what plays it; its
/// place is then not compared. A kind met in a movie and not listed here is reported when the movie ends, and the
/// movie has not passed while one is.
/// </para>
/// </remarks>
public static class CartridgeEnemies
{
    /// <summary>
    /// How one kind is compared: the name of the game's type that plays it (<c>nameof</c> the enemy's class), or none
    /// with <paramref name="PlayedBy"/> saying what plays it instead; and how many places of the same kind the
    /// cartridge's list holds just before each such enemy's own, for parts of it that the game's enemy plays itself
    /// (<paramref name="PartsBefore"/>, as the Powamp's balloon), and how many just after it (<paramref name="PartsAfter"/>,
    /// as the Dragon's second half and the Squeept's flame). A part's place is not compared. One that is
    /// out of its room unseen (<paramref name="ComparedInRoomOnly"/>) is compared only while its place is in the room:
    /// Ridley, whose place the cartridge keeps above Ceres's room once he has flown from it, where the game's is gone;
    /// Kraid, sunk beneath his room, whom the cartridge keeps there once he is beaten and the game does not; his nails,
    /// which fly beneath his room until he has risen, among whatever the cartridge's memory holds past the room's blocks.
    /// One that waits unseen (<paramref name="ComparedWhileShown"/>) is compared only while it is shown: Kraid's nails,
    /// which the cartridge places hidden and takes away on their first turn in a room he is beaten in, where the game
    /// places none. A part of it that is an enemy of the game's too, of a type of its own, and holds a place of the
    /// same kind on the cartridge (<paramref name="PartType"/>, as the Swooper's flames) is compared among the enemy's own
    /// places. One the cartridge keeps the place of once it has gone (<paramref name="KeptOnceGone"/>) may have places
    /// there that the game has none for: a husk crumbled to dust, which nothing can touch or see, and the game takes away.
    /// </summary>
    /// <param name="GameType">The name of the enemy's class in the game; null where the game plays the kind as no enemy of its own.</param>
    /// <param name="PlayedBy">What plays the kind in the game, in words; empty where <paramref name="GameType"/> says it.</param>
    /// <param name="PartsBefore">How many places of this kind before an enemy's own are parts of it; nought for most.</param>
    /// <param name="ComparedInRoomOnly">Whether a place of it out of the room, on either side, is left out of the comparison.</param>
    /// <param name="ComparedWhileShown">Whether a place of it that is not shown, on either side, is left out of the comparison.</param>
    /// <param name="PartType">The name of the class of a part of it that the game plays as an enemy, whose places on the cartridge are of this kind too; null for most.</param>
    /// <param name="PartsAfter">How many places of this kind after an enemy's own are parts of it; nought for most.</param>
    /// <param name="KeptOnceGone">Whether the cartridge may hold places of it that the game has no enemy at.</param>
    public sealed record Kind(
        string? GameType, string PlayedBy = "", int PartsBefore = 0, bool ComparedInRoomOnly = false, bool ComparedWhileShown = false, string? PartType = null,
        int PartsAfter = 0, bool KeptOnceGone = false);

    /// <summary>Whether the cartridge keeps the places of the enemies of the game's type <paramref name="type"/> once they have gone.</summary>
    /// <param name="type">The name of an enemy's class in the game.</param>
    public static bool IsKeptOnceGone(string type) => Kinds.Values.Any(kind => kind.GameType == type && kind.KeptOnceGone);

    /// <summary>Whether an enemy of the game's type <paramref name="played"/> has its place among those compared as <paramref name="type"/>: that type itself, or a part of it.</summary>
    /// <param name="type">The name of an enemy's class in the game that plays a kind listed here.</param>
    /// <param name="played">The name of the class of an enemy in the room.</param>
    public static bool IsComparedAs(string type, string played) =>
        played == type || Kinds.Values.Any(kind => kind.GameType == type && kind.PartType == played);

    /// <summary>Whether the enemies of the game's type <paramref name="type"/> are compared only while shown.</summary>
    /// <param name="type">The name of an enemy's class in the game.</param>
    public static bool IsComparedWhileShown(string type) => Kinds.Values.Any(kind => kind.GameType == type && kind.ComparedWhileShown);

    /// <summary>Whether the enemies of the game's type <paramref name="type"/> are compared only while in the room.</summary>
    /// <param name="type">The name of an enemy's class in the game.</param>
    public static bool IsComparedInRoomOnly(string type) => Kinds.Values.Any(kind => kind.GameType == type && kind.ComparedInRoomOnly);

    /// <summary>Whether <paramref name="enemy"/> is of a type of the game's that plays a kind of the cartridge's list.</summary>
    /// <param name="enemy">An enemy of the game's, known by its own class alone and not by one it derives from.</param>
    public static bool IsListed(Engine.Actors.Enemy enemy) =>
        Kinds.Values.Any(kind => kind.GameType == enemy.GetType().Name);

    /// <summary>How many places of its parts the cartridge's list holds just before the place of an enemy of <paramref name="enemy"/>'s type.</summary>
    /// <exception cref="InvalidOperationException">The type's kinds disagree about it.</exception>
    /// <param name="enemy">An enemy of a type that plays a kind listed here (<see cref="IsListed"/>).</param>
    public static int PartsBefore(Engine.Actors.Enemy enemy)
    {
        ArgumentNullException.ThrowIfNull(enemy);
        int[] counts = [.. Kinds.Values.Where(kind => kind.GameType == enemy.GetType().Name).Select(kind => kind.PartsBefore).Distinct()];
        return counts.Length == 1 ? counts[0]
            : throw new InvalidOperationException($"The kinds the game's {enemy.GetType().Name} plays disagree about the places of its parts.");
    }

    /// <summary>
    /// Tells the places of parts from the places of the enemies they belong to, walking the cartridge's list in order:
    /// one of a kind with parts before its enemy's own is a part until that many have passed, and after the enemy's own
    /// as many are parts as follow it.
    /// </summary>
    public sealed class PartsWalk
    {
        /// <summary>How many places of the enemy of each kind being walked have passed, its parts and its own, by the address of the kind's header; none for a kind not here.</summary>
        private readonly Dictionary<int, int> _partsSeen = [];

        /// <summary>Whether the next place, of <paramref name="kind"/> as decided by <paramref name="how"/>, is a part's.</summary>
        /// <param name="kind">The address of the header of the kind in that place.</param>
        /// <param name="how">How that kind is compared; one with no parts always answers false.</param>
        public bool IsPart(int kind, Kind how)
        {
            ArgumentNullException.ThrowIfNull(how);
            if (how.PartsBefore == 0 && how.PartsAfter == 0)
                return false;
            int seen = _partsSeen.GetValueOrDefault(kind);
            _partsSeen[kind] = seen < how.PartsBefore + how.PartsAfter ? seen + 1 : 0;
            return seen != how.PartsBefore;
        }
    }

    /// <summary>The kinds decided so far, by the address of the kind's header.</summary>
    public static IReadOnlyDictionary<int, Kind> Kinds { get; } = new Dictionary<int, Kind>
    {
        // Ceres's doors and walls: room objects, each door a Barrier (game/objects/ceres_door), the blocked way to the
        // elevator a CeresElevatorDoor (game/objects/ceres_elevator_door).
        [0xE23F] = new(null, "the room objects of Ceres's doors and walls"),

        // The Waver.
        [0xD63F] = new(nameof(Game.Enemies.Waver)),

        // Crocomire, and its tongue, which Crocomire plays itself as a visual of its own.
        [0xDDBF] = new(nameof(Game.Enemies.Crocomire)),
        [0xDDFF] = new(null, "Crocomire's own tongue"),

        // The Ki-Hunter, green, yellow and red, each with its wings, which the Ki-Hunter plays itself as a visual of
        // its own. The three colours are one type of the game's.
        [0xEABF] = new(nameof(Game.Enemies.KiHunter)),
        [0xEAFF] = new(null, "the Ki-Hunter's own wings"),

        // Spore Spawn. Its stalk and its spores are things it launches, not enemies of the cartridge's list.
        [0xDF3F] = new(nameof(Game.Enemies.SporeSpawn)),
        [0xEB3F] = new(nameof(Game.Enemies.KiHunter)),
        [0xEB7F] = new(null, "the Ki-Hunter's own wings"),
        [0xEBBF] = new(nameof(Game.Enemies.KiHunter)),
        [0xEBFF] = new(null, "the Ki-Hunter's own wings"),

        // Phantoon, and his eye, tentacles and mouth, which Phantoon plays himself as parts of his own.
        [0xE4BF] = new(nameof(Game.Enemies.Phantoon)),
        [0xE4FF] = new(null, "Phantoon's own eye"),
        [0xE53F] = new(null, "Phantoon's own tentacles"),
        [0xE57F] = new(null, "Phantoon's own mouth"),

        // The crawlers: the Sciser, the Zero, the Viola, the Zoomers orange, plain and armoured, the Zeela and the
        // Sova, all one type of the game's.
        [0xD77F] = new(nameof(Game.Enemies.Crawler)),
        [0xD7BF] = new(nameof(Game.Enemies.Crawler)),
        [0xDABF] = new(nameof(Game.Enemies.Crawler)),
        [0xDC3F] = new(nameof(Game.Enemies.Crawler)),
        [0xDC7F] = new(nameof(Game.Enemies.Crawler)),
        [0xDCBF] = new(nameof(Game.Enemies.Crawler)),
        [0xDCFF] = new(nameof(Game.Enemies.Crawler)),
        [0xDD3F] = new(nameof(Game.Enemies.Crawler)),

        // The bugs that live in pipes: the Zeb and the Zebbo, one type of the game's.
        [0xF193] = new(nameof(Game.Enemies.PipeBug)),
        [0xF1D3] = new(nameof(Game.Enemies.PipeBug)),

        // Maridia's turtles: the mama, and her babies.
        [0xCF3F] = new(nameof(Game.Enemies.MamaTurtle)),
        [0xCF7F] = new(nameof(Game.Enemies.BabyTurtle)),

        // Botwoon. The segments of his body are things he launches, not enemies of the cartridge's list.
        [0xF293] = new(nameof(Game.Enemies.Botwoon)),

        // Mother Brain: her body, which the game's Mother Brain is, and her head, which she plays herself.
        [0xEC7F] = new(nameof(Game.Enemies.MotherBrain)),
        [0xEC3F] = new(null, "Mother Brain's own head"),

        // An elevator's platform, and the Etecoons: things of the room, an Elevator (game/objects/elevator) and Etecoons
        // (game/objects/etecoon), and none of its enemies.
        [0xD73F] = new(null, "the room object of an elevator"),
        [0xE5BF] = new(null, "the room's Etecoons, which are none of its enemies"),

        // Ridley in Norfair, and the pieces he comes apart into, which he plays himself.
        [0xE17F] = new(nameof(Game.Enemies.NorfairRidley)),
        [0xE1BF] = new(null, "Ridley's own pieces as he comes apart"),

        // The Zebetite standing, and the lower stub of a pair, which the standing one makes on its first turn.
        [0xE27F] = new(nameof(Game.Enemies.Zebetite)),

        // The Powamp: its balloon holds the place just before its body's, of the same kind. The game's Powamp is the
        // body and plays the balloon itself.
        [0xE8BF] = new(nameof(Game.Enemies.Powamp), PartsBefore: 1),

        // What the cartridge puts in the place of a destroyed enemy that comes back, until it does: the game's enemy waits
        // itself, dead.
        [0xDAFF] = new(null, "the wait of a destroyed enemy that comes back"),

        // The gunship, a thing of the room (game/objects/gunship), whose two halves the cartridge keeps as enemies.
        [0xD07F] = new(null, "the room object of the gunship"),
        [0xD0BF] = new(null, "the room object of the gunship"),

        // The steam of Ceres, the Dachora, the animals of the escape and the eye that watches the ball: things of the room
        // (game/objects), and none of its enemies.
        [0xE1FF] = new(null, "the room object of a steam vent"),
        [0xE5FF] = new(null, "the room's Dachora, which is none of its enemies"),
        [0xF2D3] = new(null, "the room's Etecoons of the escape, which are none of its enemies"),
        [0xF313] = new(null, "the room's Dachora of the escape, which is none of its enemies"),
        [0xE6BF] = new(null, "the room object of the eye that watches the ball"),
        [0xECFF] = new(null, "the tubes of Mother Brain's room, which the room plays itself"),

        // The enemies that are one kind of the cartridge's and one type of the game's.
        [0xCEBF] = new(nameof(Game.Enemies.Boyon)),
        [0xCFBF] = new(nameof(Game.Enemies.Puyo)),
        [0xCFFF] = new(nameof(Game.Enemies.Cacatac)),
        [0xD03F] = new(nameof(Game.Enemies.Owtch)),
        [0xD1BF] = new(nameof(Game.Enemies.Multiviola)),
        [0xD23F] = new(nameof(Game.Enemies.Rinka)),
        [0xD27F] = new(nameof(Game.Enemies.Rio)),
        [0xD2BF] = new(nameof(Game.Enemies.Squeept), PartsAfter: 1),
        [0xD37F] = new(nameof(Game.Enemies.Oum)),
        [0xD3BF] = new(nameof(Game.Enemies.Choot)),
        [0xD4BF] = new(nameof(Game.Enemies.Dragon), PartsAfter: 1),
        [0xD4FF] = new(nameof(Game.Enemies.GrowingShutter)),
        [0xD6BF] = new(nameof(Game.Enemies.Fireflea)),
        [0xD6FF] = new(nameof(Game.Enemies.Skultera)),
        [0xD87F] = new(nameof(Game.Enemies.Sbug)),
        [0xD8FF] = new(nameof(Game.Enemies.Mochtroid)),
        [0xDA7F] = new(nameof(Game.Enemies.Zoa)),
        [0xDBBF] = new(nameof(Game.Enemies.Yard)),
        [0xDD7F] = new(nameof(Game.Enemies.Metroid)),
        [0xDFBF] = new(nameof(Game.Enemies.Boulder)),
        [0xE07F] = new(nameof(Game.Enemies.Hibashi), PartsAfter: 1),
        [0xE0BF] = new(nameof(Game.Enemies.NuclearWaffle)),
        [0xE0FF] = new(nameof(Game.Enemies.FakeKraid)),
        [0xE13F] = new(nameof(Game.Enemies.CeresRidley), ComparedInRoomOnly: true),
        [0xE63F] = new(nameof(Game.Enemies.Evir), PartsAfter: 1),
        [0xE77F] = new(nameof(Game.Enemies.Covern)),
        [0xE7BF] = new(nameof(Game.Enemies.YappingMaw)),
        [0xE7FF] = new(nameof(Game.Enemies.Kago)),
        [0xE83F] = new(nameof(Game.Enemies.Magdollite), PartsAfter: 2),
        [0xE87F] = new(nameof(Game.Enemies.Beetom)),
        [0xE97F] = new(nameof(Game.Enemies.Bull)),
        [0xE9BF] = new(nameof(Game.Enemies.Alcoon)),
        [0xE9FF] = new(nameof(Game.Enemies.Atomic)),
        [0xEA3F] = new(nameof(Game.Enemies.Spark)),
        [0xEA7F] = new(nameof(Game.Enemies.FaceBlock)),
        [0xED3F] = new(nameof(Game.Enemies.DeadTorizo), KeptOnceGone: true),
        [0xED7F] = new(nameof(Game.Enemies.DeadSidehopper), KeptOnceGone: true),
        // The giant Metroid, which the cartridge keeps where it flew to, past the room's edge, once it has left.
        [0xEEBF] = new(nameof(Game.Enemies.BabyMetroid), ComparedInRoomOnly: true),
        [0xEEFF] = new(nameof(Game.Enemies.BombTorizo)),
        [0xEF7F] = new(nameof(Game.Enemies.GoldenTorizo)),
        [0xF07F] = new(nameof(Game.Enemies.Shaktool), PartsBefore: 3, PartsAfter: 3),
        [0xF0FF] = new(nameof(Game.Enemies.ChozoStatue)),
        [0xF213] = new(nameof(Game.Enemies.Gamet)),
        [0xF253] = new(nameof(Game.Enemies.Geega)),

        // The flies: the Mellow, the Mella and Maridia's, one type of the game's.
        [0xD0FF] = new(nameof(Game.Enemies.Fly)),
        [0xD13F] = new(nameof(Game.Enemies.Fly)),
        [0xD17F] = new(nameof(Game.Enemies.Fly)),

        // The Geruta and the Holtz, one type of the game's, each with its flames, which hold the place after its own and are
        // an enemy of the game's too.
        [0xD2FF] = new(nameof(Game.Enemies.Swooper), PartType: nameof(Game.Enemies.SwooperFlames)),
        [0xD33F] = new(nameof(Game.Enemies.Swooper), PartType: nameof(Game.Enemies.SwooperFlames)),

        // The Rippers: the one a grapple holds, the one with a jet and the plain one, one type of the game's.
        [0xD3FF] = new(nameof(Game.Enemies.Ripper)),
        [0xD43F] = new(nameof(Game.Enemies.Ripper)),
        [0xD47F] = new(nameof(Game.Enemies.Ripper)),

        // The shutters that are shot or destroyed and the Kamer, one type of the game's.
        [0xD53F] = new(nameof(Game.Enemies.Shutter)),
        [0xD5BF] = new(nameof(Game.Enemies.Shutter)),
        [0xD5FF] = new(nameof(Game.Enemies.Shutter)),

        // The Metaree and the Skree, one type of the game's.
        [0xD67F] = new(nameof(Game.Enemies.Diver)),
        [0xDB7F] = new(nameof(Game.Enemies.Diver)),

        // The Tripper and the platform that hangs in the air, one type of the game's.
        [0xD7FF] = new(nameof(Game.Enemies.Tripper)),
        [0xD83F] = new(nameof(Game.Enemies.Tripper)),

        // The hoppers: the Sidehopper, small, large and Tourian's, and the Dessgeega, small and large, one type of the game's.
        [0xD93F] = new(nameof(Game.Enemies.Hopper)),
        [0xD97F] = new(nameof(Game.Enemies.Hopper)),
        [0xD9BF] = new(nameof(Game.Enemies.Hopper)),
        [0xD9FF] = new(nameof(Game.Enemies.Hopper)),
        [0xDA3F] = new(nameof(Game.Enemies.Hopper)),

        // Draygon, and its eye, tail and arms, which Draygon plays itself.
        [0xDE3F] = new(nameof(Game.Enemies.Draygon)),
        [0xDE7F] = new(null, "Draygon's own eye"),
        [0xDEBF] = new(null, "Draygon's own tail"),
        [0xDEFF] = new(null, "Draygon's own arms"),

        // The Kzan, and its lower half, which the Kzan plays itself.
        [0xDFFF] = new(nameof(Game.Enemies.Kzan)),
        [0xE03F] = new(null, "the Kzan's own lower half"),

        // Kraid, his arm and foot, which he plays himself, and what he throws, his lints and his nails, which are enemies of their own.
        [0xE2BF] = new(nameof(Game.Enemies.Kraid), ComparedInRoomOnly: true),
        [0xE2FF] = new(null, "Kraid's own arm"),
        [0xE3FF] = new(null, "Kraid's own foot"),
        [0xE33F] = new(nameof(Game.Enemies.KraidLint)),
        [0xE37F] = new(nameof(Game.Enemies.KraidLint)),
        [0xE3BF] = new(nameof(Game.Enemies.KraidLint)),
        [0xE43F] = new(nameof(Game.Enemies.KraidNail), ComparedInRoomOnly: true, ComparedWhileShown: true),
        [0xE47F] = new(nameof(Game.Enemies.KraidNail), ComparedInRoomOnly: true, ComparedWhileShown: true),

        // The Evir's spit, which the Evir plays itself.
        [0xE67F] = new(null, "the Evir's own spit"),

        // The Fune and the Namihe, one type of the game's.
        [0xE6FF] = new(nameof(Game.Enemies.Fune)),
        [0xE73F] = new(nameof(Game.Enemies.Fune)),

        // The work robot, powered and not, one type of the game's.
        [0xE8FF] = new(nameof(Game.Enemies.WorkRobot)),
        [0xE93F] = new(nameof(Game.Enemies.WorkRobot)),

        // The giant Metroid of Mother Brain's room.
        [0xECBF] = new(nameof(Game.Enemies.MotherBrainBaby)),

        // The husks of the Zoomer, the Ripper and the Skree, one type of the game's.
        [0xEDFF] = new(nameof(Game.Enemies.Corpse), KeptOnceGone: true),
        [0xEE3F] = new(nameof(Game.Enemies.Corpse), KeptOnceGone: true),
        [0xEE7F] = new(nameof(Game.Enemies.Corpse), KeptOnceGone: true),

        // The space pirates: those of the walls, the ninjas and those that walk, each one type of the game's whatever its colour.
        [0xF353] = new(nameof(Game.Enemies.WallPirate)),
        [0xF413] = new(nameof(Game.Enemies.WallPirate)),
        [0xF453] = new(nameof(Game.Enemies.WallPirate)),
        [0xF493] = new(nameof(Game.Enemies.WallPirate)),
        [0xF593] = new(nameof(Game.Enemies.NinjaPirate)),
        [0xF613] = new(nameof(Game.Enemies.NinjaPirate)),
        [0xF653] = new(nameof(Game.Enemies.WalkingPirate)),
        [0xF693] = new(nameof(Game.Enemies.WalkingPirate)),
        [0xF6D3] = new(nameof(Game.Enemies.WalkingPirate)),
        [0xF713] = new(nameof(Game.Enemies.WalkingPirate)),
        [0xF753] = new(nameof(Game.Enemies.WalkingPirate)),
        [0xF793] = new(nameof(Game.Enemies.WalkingPirate)),
    };
}
