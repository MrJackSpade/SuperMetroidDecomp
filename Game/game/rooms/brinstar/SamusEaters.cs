using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Rooms.Brinstar;

/// <summary>
/// The plants of Brinstar that seize Samus: each is a block of the room's terrain, in a floor or a ceiling. When she
/// comes into one, level with it, it holds her where she is and chews, hurting her at each bite, and then lets her go
/// and stays shut a while before it can seize her again. It holds her by the whole pixel: she moves as she would on
/// each update and is put back at the pixel she is held at, keeping whatever part of a pixel her own move left her,
/// as the cartridge's plant writes her position and leaves her subposition alone.
/// </summary>
/// <remarks>
/// Its data names, under "floor" and "ceiling", the kind of plant: the data file of its "block"; how many blocks to
/// the left of that block its mouth also reaches ("reach_left"); how far from where she was Samus is held
/// ("held_offset", in pixels down); its "chew", the looks it goes through once with how many "updates" each shows
/// and whether it "bites" and is heard ("sound") as the look comes; how many "chews" it takes; and the look it has
/// once it has "released" her. Each look is a patch of the room's terrain, named "plant_", the column and row of
/// the plant's block, and the look's name, with underscores between; until it first chews it is as the room has it. The patch
/// says what kind each block then is; the plant seen in that look is a thing the room places there and shows while the
/// patch is applied (<see cref="Engine.World.Objects.Fixture"/>), and the plant seen waiting is another, hidden while any
/// of the patches it chews with is. The data
/// also gives the "release_updates" it stays shut, the look it has from then on until it chews again ("waiting_again", which is
/// seen as the plant waiting is, and which the X-ray scope sees more of), the "damage_hundredths" of a bite, the "chew_sound", and how many
/// updates nothing else hurts her while she is held and once she is let go ("held_invincible_updates",
/// "released_invincible_updates").
/// </remarks>
public partial class SamusEaters : RoomSequence, IPlaysBeforeView
{
    /// <summary>The data file of the plants.</summary>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    /// <summary>The name its bites' damage goes by.</summary>
    private const string DamageSource = "plant";

    /// <summary>What a plant is doing.</summary>
    private enum Stage
    {
        /// <summary>It is open, and seizes Samus when she comes into its mouth.</summary>
        Waiting,

        /// <summary>It holds her and goes through the looks of its chew, so many times over.</summary>
        Chewing,

        /// <summary>It has let her go, and cannot seize her again until its time is up.</summary>
        Shut,
    }

    /// <summary>One plant of the room: where its block is, what kind it is, and what it is doing.</summary>
    /// <param name="kind">What the data gives for plants of a floor or of a ceiling, whichever it is in.</param>
    /// <param name="inCeiling">Whether it hangs in a ceiling, and not in a floor.</param>
    /// <param name="column">The column of its block, counted in blocks from the room's left.</param>
    /// <param name="row">The row of its block, counted in blocks from the room's top.</param>
    private sealed class Plant(PlantKindData kind, bool inCeiling, int column, int row)
    {
        /// <summary>What the data gives for its kind: its reach, its chew and its looks.</summary>
        public PlantKindData Kind { get; } = kind;

        /// <summary>Whether it is in a ceiling, and so takes her by the head and not by the feet.</summary>
        public bool InCeiling { get; } = inCeiling;

        /// <summary>The column of its block, by which its looks' patches are named too.</summary>
        public int Column { get; } = column;

        /// <summary>The row of its block, by which its looks' patches are named too.</summary>
        public int Row { get; } = row;

        /// <summary>What it is doing now; it begins waiting.</summary>
        public Stage Doing { get; set; }

        /// <summary>The name of the look whose patch is laid on the terrain now; empty while it is as the room has it.</summary>
        public string Shown { get; set; } = "";

        /// <summary>The whole pixel she is held at.</summary>
        public (int X, int Y) Held { get; set; }

        /// <summary>Which look of its chew it is on, by its place among them.</summary>
        public int Look { get; set; }

        /// <summary>How many more updates that look lasts, or, once it has let her go, it stays shut.</summary>
        public int UpdatesLeft { get; set; }

        /// <summary>How many more times it goes through its chew before it lets her go, the one under way counted.</summary>
        public int ChewsLeft { get; set; }
    }

    /// <summary>The room's plants, those of floors first, found as the room begins to be played.</summary>
    private readonly List<Plant> _plants = [];

    /// <summary>The plants' data, read as the room begins to be played; null before.</summary>
    private SamusEatersData? _data;


    /// <inheritdoc/>
    protected override bool Play(Room room, int elapsed)
    {
        if (elapsed == 0)
            Find(room);
        foreach (Plant plant in _plants)
            Step(room, plant);
        return false;
    }

    /// <summary>Finds the room's plants: every block of the terrain that is of a plant's type.</summary>
    /// <param name="room">The room, whose terrain is looked through and whose content holds the data.</param>
    private void Find(Room room)
    {
        _data = room.Content.Data<SamusEatersData>(DataFile);
        _plants.Clear();
        int size = room.Terrain.TileSize;
        foreach ((PlantKindData kind, bool inCeiling) in new[] { (_data.Floor, false), (_data.Ceiling, true) })
        {
            string file = kind.Block;
            foreach (Block block in room.Terrain.Blocks.Where(block => block.Type.File == file))
                _plants.Add(new Plant(kind, inCeiling, block.Rect.Left / size, block.Rect.Top / size));
        }
    }

    /// <summary>The plants' data, which must have been read: it is once the plants have been found.</summary>
    private SamusEatersData Data() => _data ?? throw new InvalidOperationException($"The plants \"{Name}\" have not begun.");

    /// <summary>Plays one update of one plant.</summary>
    /// <param name="room">The room, whose player it may seize, hold and let go.</param>
    /// <param name="plant">The plant, moved on by the update.</param>
    private void Step(Room room, Plant plant)
    {
        Player samus = room.Player;
        List<PlantChewData> chew = plant.Kind.Chew;
        switch (plant.Doing)
        {
            case Stage.Waiting:
                if (!Seizes(room, plant))
                    return;
                plant.Held = (samus.Position.X.Whole, ((Samus)samus).YAsMoveDownBegan.Whole + plant.Kind.HeldOffset);
                (plant.Doing, plant.Look, plant.ChewsLeft) = (Stage.Chewing, 0, plant.Kind.Chews);
                Take(room, plant, chew[0]);
                return;

            case Stage.Chewing:
                // She moves as she would and is then put back at the pixel she is held at, with the part of a pixel
                // her move left her, and nothing else hurts her meanwhile.
                samus.BeMovedTo(new PixelPosition(samus.Position.X.WithWhole(plant.Held.X), samus.Position.Y.WithWhole(plant.Held.Y)));
                samus.BeInvincibleFor(Data().HeldInvincibleUpdates);
                if (--plant.UpdatesLeft > 0)
                    return;
                if (++plant.Look == chew.Count)
                {
                    plant.Look = 0;
                    if (--plant.ChewsLeft == 0)
                    {
                        samus.BeInvincibleFor(Data().ReleasedInvincibleUpdates);
                        (plant.Doing, plant.UpdatesLeft) = (Stage.Shut, Data().ReleaseUpdates);
                        Show(room, plant, plant.Kind.Released);
                        return;
                    }
                }

                Take(room, plant, chew[plant.Look]);
                return;

            case Stage.Shut:
                if (--plant.UpdatesLeft > 0)
                    return;
                Show(room, plant, Data().WaitingAgain);
                plant.Doing = Stage.Waiting;
                return;

            default:
                throw new InvalidOperationException($"A plant of \"{Name}\" is doing something that is nothing a plant does.");
        }
    }

    /// <summary>Takes up one look of a plant's chewing: it shows, and bites and is heard if the look says so.</summary>
    /// <param name="room">The room, whose player is bitten and whose game is asked for the sound.</param>
    /// <param name="plant">The plant that chews.</param>
    /// <param name="look">The look: its patch's name, how long it lasts, and whether it bites and is heard.</param>
    private void Take(Room room, Plant plant, PlantChewData look)
    {
        plant.UpdatesLeft = look.Updates;
        Show(room, plant, look.Look);
        if (look.Sound)
            room.Sounds.Request(Data().ChewSound, channel: "room");
        if (look.Bites)
            room.Player.AddOngoingDamage(DamageSource, Data().DamageHundredths);
    }

    /// <summary>
    /// Whether a waiting plant seizes Samus now: the middle of her body, at her feet, her middle or her head, is in its
    /// mouth, and she is level with it: her feet at the bottom of a block for one in a floor, her head at the top of a
    /// block for one in a ceiling. Not on an update she moved through knocked back: the pose a knockback leaves her in is
    /// hers only from the next ($90:DE48, Redux's $91:E9BD). The cartridge's plant is set off as her move up or down meets its
    /// block, so her body is as that move found it (<see cref="Samus.BodyAsMoveDownBegan"/>): falling onto it, where she was
    /// before the fall's move of the update, and as tall as she fell.
    /// </summary>
    /// <param name="room">The room, for its player's body and the size of its blocks.</param>
    /// <param name="plant">The plant, whose mouth is its block and as many to the left as its kind reaches.</param>
    private static bool Seizes(Room room, Plant plant)
    {
        if (room.Player.MovedAs is KnockedBackState)
            return false;
        int size = room.Terrain.TileSize;
        PixelRect body = ((Samus)room.Player).BodyAsMoveDownBegan;
        int reach = plant.Kind.ReachLeft;
        var mouth = new PixelRect((plant.Column - reach) * size, plant.Row * size, (reach + 1) * size, size);
        bool level = plant.InCeiling ? body.Top % size == 0 : body.Bottom % size == 0;
        if (!level)
            return false;
        int middle = body.Left + body.Width / 2;
        return mouth.Contains(middle, body.Bottom - 1) || mouth.Contains(middle, body.Top + body.Height / 2) || mouth.Contains(middle, body.Top);
    }

    /// <summary>Shows a plant in one of its looks, by the look's name, or as the room has it for no name.</summary>
    /// <param name="room">The room whose terrain the looks' patches are laid on and taken off.</param>
    /// <param name="plant">The plant; where it shows the look already nothing changes.</param>
    /// <param name="look">The look's name in the data; empty for none.</param>
    private static void Show(Room room, Plant plant, string look)
    {
        if (plant.Shown == look)
            return;
        if (plant.Shown.Length > 0)
            room.Terrain.RevertPatch(PatchOf(plant, plant.Shown));
        if (look.Length > 0)
            room.Terrain.ApplyPatch(PatchOf(plant, look));
        plant.Shown = look;
    }

    /// <summary>The name of the terrain's patch that is a plant in one of its looks.</summary>
    /// <param name="plant">The plant, whose block's column and row are part of the name.</param>
    /// <param name="look">The look's name, not empty.</param>
    private static string PatchOf(Plant plant, string look) => $"plant_{plant.Column}_{plant.Row}_{look}";
}
