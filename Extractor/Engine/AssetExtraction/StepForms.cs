namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Which form each step of a timeline is given (#5864): the name written on the step as its <c>form</c>
/// (<see cref="TimelineStepData.Form"/>), by which the game's data says what is drawn in the step's place. The rows are
/// what the game told a thing by before its steps said their forms: the beginning of its picture's path, a piece of its
/// picture's name, the name of its timeline, and the pictures that share its picture's stored image.
/// </summary>
internal static class StepForms
{
    /// <summary>The name of the timeline of the death of an enemy Samus's touch kills: a blast by that name alone, as it shows other effects' pictures.</summary>
    private const string TouchDeath = "enemy_death_samus_contact";

    /// <summary>The name of the timeline of the explosions of Mother Brain's rainbow beam: it shows the pictures of the burst of Samus's bomb, and is no blast.</summary>
    private const string RainbowBeamExplosion = "dust_mother_brain_rainbow_beam_explosion";

    /// <summary>The pictures that are a blast's: where each one's path begins, and what its path holds besides, or null for nothing more.</summary>
    private static readonly (string StartsWith, string? Holds)[] BlastPictures =
    [
        ("samus/shots/", "_explosion_"),
        ("effects/dud_shot/", null),
        ("effects/dust_big_explosion/", null),
        ("effects/small_explosion/", null),
        ("effects/smoke/", null),
        ("enemies/eye_door_spit/burst/", null),
        ("enemies/eye_door_spit/shot/", null),
    ];

    /// <summary>Which blast a picture of a blast's begins, the first row that fits (<see cref="BlastOf"/>).</summary>
    private static readonly BlastRow[] Blasts =
    [
        new("touch_death") { Timeline = TouchDeath },
        new("dud_shot") { PictureStartsWith = "effects/dud_shot/" },
        new("missile_spark") { PictureStartsWith = "effects/small_explosion/", Timeline = "missile_burst", NameEndsWith = "_spark" },
        new("missile_burst") { PictureStartsWith = "effects/small_explosion/", Timeline = "missile_burst" },
        new("small_explosion") { PictureStartsWith = "effects/small_explosion/" },
        new("super_missile_burst") { PictureStartsWith = "effects/dust_big_explosion/", Timeline = "super_missile_burst" },
        new("big_explosion") { PictureStartsWith = "effects/dust_big_explosion/" },
        new("beam_burst") { NameStartsWith = "beam_explosion_" },
        new("bomb_burst") { NameStartsWith = "bomb_explosion_" },
        new("smoke") { PictureStartsWith = "effects/smoke/" },
        new("eye_door_burst") { PictureStartsWith = "enemies/eye_door_spit/burst/" },
        new("eye_door_struck") { PictureStartsWith = "enemies/eye_door_spit/shot/" },
    ];

    /// <summary>The folders a space pirate's eye beam's pictures lie in, one of which its picture's path holds.</summary>
    private static readonly string[] LaserFolders = ["/laser_left/", "/laser_right/"];

    /// <summary>Where the pictures of an eye door's spit in flight begin.</summary>
    private const string EyeDoorBall = "enemies/eye_door_spit/fired/";

    /// <summary>Where the pictures of the fire of Mother Brain's hand begin.</summary>
    private const string HandFire = "bosses/mother_brain/hand_beam/";

    /// <summary>Where the pictures of the small energy an enemy leaves begin, and of the big.</summary>
    private const string SmallEnergy = "pickups/small_energy_timeline/", BigEnergy = "pickups/big_energy_timeline/";

    /// <summary>Where the pictures of Samus's own shots begin.</summary>
    private const string SamusShots = "samus/shots/";

    /// <summary>
    /// Which form a step's own picture gives it, the first row that fits (<see cref="Of"/>): a row is of a step that is
    /// no blast, but for an eye door's spit as a ring, which is the burst of its energy too and whose form says both.
    /// </summary>
    private static readonly Row[] Rows =
    [
        // A space pirate's eye beam: dim on its dim pictures, and its flare before it leaves the eye.
        new("pirate_beam_dim") { PictureHolds = ["_pirate_"], PictureHoldsOneOf = LaserFolders, NameEndsWith = "_dim" },
        new("pirate_beam_flare") { PictureHolds = ["_pirate_"], PictureHoldsOneOf = LaserFolders, NameHolds = "_flare_" },
        new("pirate_beam") { PictureHolds = ["_pirate_"], PictureHoldsOneOf = LaserFolders },

        // What is spat, in flight.
        new("fireball_left") { PictureHolds = ["/projectile_fune_namihe_fireball_", "_left_"] },
        new("fireball") { PictureHolds = ["/projectile_fune_namihe_fireball_"] },
        new("eye_door_ball_ring_faint") { Blast = "eye_door_burst", PictureStartsWith = EyeDoorBall, Name = "projectile_eye_door_ball_ring_faint" },
        new("eye_door_ball_ring") { Blast = "eye_door_burst", PictureStartsWith = EyeDoorBall, Name = "projectile_eye_door_ball_ring" },
        new("eye_door_ball_ring_cored") { Blast = "eye_door_burst", PictureStartsWith = EyeDoorBall, Name = "projectile_eye_door_ball_ring_cored" },
        new("eye_door_ball_whole") { PictureStartsWith = EyeDoorBall, Name = "projectile_eye_door_ball_whole" },
        new("blaze") { PictureStartsWith = "bosses/ridley/fireball/" },
        new("flame") { PictureStartsWith = "bosses/phantoon/flame_" },
        new("orb_sparks") { PictureStartsWith = "bosses/draygon/cannon_shot/", NameHolds = "_sparks_" },
        new("orb") { PictureStartsWith = "bosses/draygon/cannon_shot/" },
        new("ring") { PictureStartsWith = "enemies/rinka/" },
        new("energy_bright") { PictureStartsWith = SmallEnergy, NameEndsWith = "_bright" },
        new("energy_ringed") { PictureStartsWith = SmallEnergy, NameEndsWith = "_ringed" },
        new("energy_dark") { PictureStartsWith = SmallEnergy, NameEndsWith = "_dark" },
        new("energy_scattered") { PictureStartsWith = SmallEnergy, NameEndsWith = "_scattered" },
        new("energy_bright") { PictureStartsWith = BigEnergy, NameEndsWith = "_bright" },
        new("energy_ringed") { PictureStartsWith = BigEnergy, NameEndsWith = "_ringed" },
        new("energy_dark") { PictureStartsWith = BigEnergy, NameEndsWith = "_dark" },
        new("energy_scattered") { PictureStartsWith = BigEnergy, NameEndsWith = "_scattered" },
        new("blue_ring") { PictureStartsWith = "bosses/mother_brain/ring/" },
        new("hand_fire_small") { PictureStartsWith = HandFire, Name = "projectile_mother_brain_hand_beam_orb_small" },
        new("hand_fire_red") { PictureStartsWith = HandFire, Name = "projectile_mother_brain_hand_beam_orb_red" },
        new("hand_fire_red_yellow_core") { PictureStartsWith = HandFire, Name = "projectile_mother_brain_hand_beam_orb_red_yellow_core" },
        new("hand_fire_orange") { PictureStartsWith = HandFire, Name = "projectile_mother_brain_hand_beam_orb_orange" },
        new("hand_fire_yellow") { PictureStartsWith = HandFire, Name = "projectile_mother_brain_hand_beam_orb_yellow" },
        new("hand_fire_white_core") { PictureStartsWith = HandFire, Name = "projectile_mother_brain_hand_beam_orb_white_core" },
        new("hand_fire_white") { PictureStartsWith = HandFire, Name = "projectile_mother_brain_hand_beam_orb_white" },

        // The sparks of a broken wire: what falls from it, and its crackling, large or small.
        new("spark_trail") { PictureStartsWith = "enemies/spark/falling_spark_trail/" },
        new("spark_skitter") { PictureStartsWith = "enemies/spark/falling_spark_skitter/" },
        new("spark_drop") { PictureStartsWith = "enemies/spark/falling_spark/" },
        new("spark_crackle_large") { PictureStartsWith = "enemies/spark/", PictureHolds = ["_large_"] },
        new("spark_crackle") { PictureStartsWith = "enemies/spark/" },

        // The Morph Ball's two looks, as the item lies in a room.
        new("ball_alternate") { PictureStartsWith = "items/morph_ball_", NameEndsWith = "alternate" },
        new("ball_primary") { PictureStartsWith = "items/morph_ball_", NameEndsWith = "primary" },

        // Samus's own shots, by their pictures; the hyper beam's by its timelines' files.
        new("hyper_beam") { PictureStartsWith = SamusShots, FileHolds = "/hyper_" },
        new("beam") { PictureStartsWith = SamusShots },
    ];

    /// <summary>
    /// The form of a step that shows <paramref name="picture"/>, or null for one given none: the first row of its own
    /// picture's that fits (<see cref="Rows"/>), and where none does, the blast it begins, if it is shown as one.
    /// </summary>
    /// <param name="picture">The picture the step shows, by its path in the tree: its own, or its first piece's.</param>
    /// <param name="timeline">The name of the timeline the step is in: its file's, without the ending, or its name among a file's timelines.</param>
    /// <param name="file">The path of the data file the step is in.</param>
    /// <param name="twins">Every name that shows the picture's stored image the same way round, itself among them, in order of name.</param>
    internal static string? Of(string picture, string timeline, string file, IReadOnlyList<string> twins)
    {
        ArgumentNullException.ThrowIfNull(twins);
        bool shownAsBlast = timeline == TouchDeath || (timeline != RainbowBeamExplosion && twins.Any(IsBlastPicture));
        string? blast = shownAsBlast ? BlastOf(twins, timeline) : null;
        string name = Path.GetFileNameWithoutExtension(picture);
        foreach (Row row in Rows)
        {
            if (row.Blast == blast && row.Fits(picture, name, file))
                return row.Form;
        }

        return blast;
    }

    /// <summary>Whether <paramref name="picture"/> is a blast's own (<see cref="BlastPictures"/>).</summary>
    /// <param name="picture">A picture's path in the tree.</param>
    private static bool IsBlastPicture(string picture)
    {
        foreach ((string startsWith, string? holds) in BlastPictures)
        {
            if (picture.StartsWith(startsWith, StringComparison.Ordinal) && (holds is null || picture.Contains(holds, StringComparison.Ordinal)))
                return true;
        }

        return false;
    }

    /// <summary>The blast begun by the first of <paramref name="twins"/> that a row of <see cref="Blasts"/> fits, by the first row that fits it; null where none fits any.</summary>
    /// <param name="twins">The names that show the step's picture, in order of name.</param>
    /// <param name="timeline">The name of the timeline the step is in.</param>
    private static string? BlastOf(IReadOnlyList<string> twins, string timeline)
    {
        foreach (string twin in twins)
        {
            string name = Path.GetFileNameWithoutExtension(twin);
            foreach (BlastRow row in Blasts)
            {
                if ((row.Timeline is null || timeline == row.Timeline)
                    && (row.PictureStartsWith is null || twin.StartsWith(row.PictureStartsWith, StringComparison.Ordinal))
                    && (row.NameStartsWith is null || name.StartsWith(row.NameStartsWith, StringComparison.Ordinal))
                    && (row.NameEndsWith is null || name.EndsWith(row.NameEndsWith, StringComparison.Ordinal)))
                    return row.Form;
            }
        }

        return null;
    }

    /// <summary>A row of the blasts: the form of a blast begun by a picture, or a picture sharing its stored image, that fits all the row asks.</summary>
    /// <param name="Form">The form's name.</param>
    private sealed record BlastRow(string Form)
    {
        /// <summary>The name of the timeline the step is in; null for any.</summary>
        public string? Timeline { get; init; }

        /// <summary>What the picture's path begins with; null for anything.</summary>
        public string? PictureStartsWith { get; init; }

        /// <summary>What the picture's name, without its folder and its ending, begins with; null for anything.</summary>
        public string? NameStartsWith { get; init; }

        /// <summary>What the picture's name, without its folder and its ending, ends with; null for anything.</summary>
        public string? NameEndsWith { get; init; }
    }

    /// <summary>A row of a step's own picture: the form of a step whose picture, and the file it is in, fit all the row asks.</summary>
    /// <param name="Form">The form's name.</param>
    private sealed record Row(string Form)
    {
        /// <summary>The blast the step begins too (<see cref="Blasts"/>), which the form says with the rest; null for a step that is no blast.</summary>
        public string? Blast { get; init; }

        /// <summary>What the picture's path begins with; null for anything.</summary>
        public string? PictureStartsWith { get; init; }

        /// <summary>What the picture's path holds, every one of them.</summary>
        public string[] PictureHolds { get; init; } = [];

        /// <summary>What the picture's path holds one of; none for anything.</summary>
        public string[] PictureHoldsOneOf { get; init; } = [];

        /// <summary>The picture's name, without its folder and its ending; null for any.</summary>
        public string? Name { get; init; }

        /// <summary>What the picture's name ends with; null for anything.</summary>
        public string? NameEndsWith { get; init; }

        /// <summary>What the picture's name holds; null for anything.</summary>
        public string? NameHolds { get; init; }

        /// <summary>What the path of the data file the step is in holds, a slash put before the path; null for anything.</summary>
        public string? FileHolds { get; init; }

        /// <summary>Whether a step's picture and file fit all the row asks of them.</summary>
        /// <param name="picture">The picture's path in the tree.</param>
        /// <param name="name">The picture's name, without its folder and its ending.</param>
        /// <param name="file">The path of the data file the step is in.</param>
        public bool Fits(string picture, string name, string file) =>
            (PictureStartsWith is null || picture.StartsWith(PictureStartsWith, StringComparison.Ordinal))
            && PictureHolds.All(held => picture.Contains(held, StringComparison.Ordinal))
            && (PictureHoldsOneOf.Length == 0 || PictureHoldsOneOf.Any(held => picture.Contains(held, StringComparison.Ordinal)))
            && (Name is null || name == Name)
            && (NameEndsWith is null || name.EndsWith(NameEndsWith, StringComparison.Ordinal))
            && (NameHolds is null || name.Contains(NameHolds, StringComparison.Ordinal))
            && (FileHolds is null || ("/" + file).Contains(FileHolds, StringComparison.Ordinal));
    }
}
