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
/// Adding a kind: find what it is (<c>csharp/src/SuperMetroid.AssetExtraction/CartridgeTables/EnemyHeaderWords.cs</c>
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
    /// with <paramref name="PlayedBy"/> saying what plays it instead.
    /// </summary>
    public sealed record Kind(string? GameType, string PlayedBy = "");

    /// <summary>Whether <paramref name="enemy"/> is of a type of the game's that plays a kind of the cartridge's list.</summary>
    public static bool IsListed(Engine.Actors.Enemy enemy) =>
        Kinds.Values.Any(kind => kind.GameType == enemy.GetType().Name);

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

        // The Zebetite standing, which the game's Zebetite plays, one standing in place of each in turn. The game holds
        // a pair of stubs at the pair's middle, the cartridge at its upper half, each stub's hurtbox where the
        // cartridge's is: its place is not compared.
        [0xE27F] = new(null, "the game's Zebetite, which holds a pair of stubs at the pair's middle"),
    };
}
