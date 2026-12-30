using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The items: what each grants, its message, and its two looks, which it shows by turns. A tank looks as the room's
/// own blocks draw it; anything else has a picture of its own, which is on the sheet of every set of graphics but
/// Ceres's, in that set's colours, as the cartridge would draw it in a room of the set. Sets that draw an item alike show one
/// picture of it, named for their colouring (<see cref="ColouringsOf"/>). Every item is written for the sets
/// of every room that has an item, whichever that is: a randomizer game lays any item at any item's place (#4923), and makes
/// no place of its own (#5515). And the shell some items are held in, which any weapon bursts, for the sets of the rooms that
/// have one.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The colourings every item is drawn in but those <see cref="ColouringsOf"/> gives others.</summary>
    private static readonly ThingColourings ItemColourings = new("item",
    [
        ("brinstar_and_crocomire", ["crocomire", "green_blue_brinstar", "red_brinstar_kraid"]),
        ("heated_norfair_and_wrecked_ship", ["heated_norfair", "wrecked_ship_power_off", "wrecked_ship_power_on"]),
        ("old_crateria", ["lower_crateria", "old_tourian"]),
        ("sandless_maridia", ["sandless_maridia"]),
        ("sandy_maridia", ["sandy_maridia"]),
        ("unheated_norfair", ["unheated_norfair"]),
        ("upper_crateria", ["upper_crateria"]),
    ]);

    /// <summary>The colourings of a beam that Crocomire's room draws otherwise than Brinstar: the Plasma Beam, the Wave Beam and the second look of the Ice Beam.</summary>
    private static readonly (string Colouring, string[] Sets)[] BeamColourings =
    [
        ("brinstar", ["green_blue_brinstar", "red_brinstar_kraid"]),
        ("crocomire", ["crocomire"]),
        ("heated_norfair_and_wrecked_ship", ["heated_norfair", "wrecked_ship_power_off", "wrecked_ship_power_on"]),
        ("old_crateria", ["lower_crateria", "old_tourian"]),
        ("sandless_maridia", ["sandless_maridia"]),
        ("sandy_maridia", ["sandy_maridia"]),
        ("unheated_norfair", ["unheated_norfair"]),
        ("upper_crateria", ["upper_crateria"]),
    ];

    /// <summary>The colourings of a look that only the two sets of old Crateria, and the two of the Wrecked Ship, draw alike: the first of the Ice Beam and the second of the X-ray scope.</summary>
    private static readonly (string Colouring, string[] Sets)[] NearlyEachSetsOwn =
    [
        ("crocomire", ["crocomire"]),
        ("green_blue_brinstar", ["green_blue_brinstar"]),
        ("heated_norfair", ["heated_norfair"]),
        ("old_crateria", ["lower_crateria", "old_tourian"]),
        ("red_brinstar_kraid", ["red_brinstar_kraid"]),
        ("sandless_maridia", ["sandless_maridia"]),
        ("sandy_maridia", ["sandy_maridia"]),
        ("unheated_norfair", ["unheated_norfair"]),
        ("upper_crateria", ["upper_crateria"]),
        ("wrecked_ship", ["wrecked_ship_power_off", "wrecked_ship_power_on"]),
    ];

    /// <summary>The colourings of the Plasma Beam, in both its looks.</summary>
    private static readonly ThingColourings PlasmaBeamColourings = new("plasma_beam", BeamColourings);

    /// <summary>The colourings of the Wave Beam, in both its looks.</summary>
    private static readonly ThingColourings WaveBeamColourings = new("wave_beam", BeamColourings);

    /// <summary>The colourings of the Ice Beam's first look.</summary>
    private static readonly ThingColourings IceBeamPrimaryColourings = new("ice_beam_primary", NearlyEachSetsOwn);

    /// <summary>The colourings of the Ice Beam's second look.</summary>
    private static readonly ThingColourings IceBeamAlternateColourings = new("ice_beam_alternate", BeamColourings);

    /// <summary>The colourings of the X-ray scope's first look.</summary>
    private static readonly ThingColourings XrayScopePrimaryColourings = new("xray_scope_primary",
    [
        ("brinstar", ["green_blue_brinstar", "red_brinstar_kraid"]),
        ("crocomire", ["crocomire"]),
        ("heated_norfair", ["heated_norfair"]),
        ("old_crateria", ["lower_crateria", "old_tourian"]),
        ("sandless_maridia", ["sandless_maridia"]),
        ("sandy_maridia", ["sandy_maridia"]),
        ("unheated_norfair", ["unheated_norfair"]),
        ("upper_crateria", ["upper_crateria"]),
        ("wrecked_ship", ["wrecked_ship_power_off", "wrecked_ship_power_on"]),
    ]);

    /// <summary>The colourings of the X-ray scope's second look.</summary>
    private static readonly ThingColourings XrayScopeAlternateColourings = new("xray_scope_alternate", NearlyEachSetsOwn);

    /// <summary>The colourings of the shell an item is held in, whole. Its burst is one picture, the same in every set.</summary>
    private static readonly ThingColourings ItemShellColourings = new("item_shell",
    [
        ("brinstar", ["green_blue_brinstar", "red_brinstar_kraid"]),
        ("heated_norfair_and_wrecked_ship", ["heated_norfair", "wrecked_ship_power_off", "wrecked_ship_power_on"]),
        ("lower_crateria", ["lower_crateria"]),
        ("sandless_maridia", ["sandless_maridia"]),
        ("sandy_maridia", ["sandy_maridia"]),
        ("unheated_norfair", ["unheated_norfair"]),
    ]);

    /// <summary>
    /// The colourings of one look of an item, or null for one every set draws alike. Most items are drawn in the same colours
    /// as each other in every set; some looks of the beams and the X-ray scope are drawn otherwise in some sets, and so have
    /// colourings of their own.
    /// </summary>
    /// <param name="kind">The item.</param>
    /// <param name="look">Which of its two looks.</param>
    private static ThingColourings? ColouringsOf(InWorldCollectibleKind kind, CollectibleLook look) => (kind, look) switch
    {
        (InWorldCollectibleKind.HiJumpBoots or InWorldCollectibleKind.MorphBall, _) => null,
        (InWorldCollectibleKind.PlasmaBeam, _) => PlasmaBeamColourings,
        (InWorldCollectibleKind.WaveBeam, _) => WaveBeamColourings,
        (InWorldCollectibleKind.IceBeam, CollectibleLook.Primary) => IceBeamPrimaryColourings,
        (InWorldCollectibleKind.IceBeam, _) => IceBeamAlternateColourings,
        (InWorldCollectibleKind.XrayScope, CollectibleLook.Primary) => XrayScopePrimaryColourings,
        (InWorldCollectibleKind.XrayScope, _) => XrayScopeAlternateColourings,
        _ => ItemColourings,
    };

    /// <summary>
    /// Writes a picture of a thing once for each of its colourings (<see cref="EngineRoomObjects.InColourings"/>), says which
    /// of them each set of the rooms that place it shows, and returns the one path that names them all.
    /// </summary>
    /// <param name="folder">The folder of the asset tree its pictures go under.</param>
    /// <param name="name">The picture's name.</param>
    /// <param name="placed">The sets of the rooms that place the thing.</param>
    /// <param name="colourings">The thing's colourings, or null for a thing every set draws alike, which no set says a colouring of.</param>
    /// <param name="drawnBy">What a set draws of it, asked by the old game's name for the set.</param>
    private string ColouredPicture(
        string folder, string name, PlacedSets placed, ThingColourings? colourings, Func<string, EngineRoomObjects.SetsDrawing> drawnBy)
    {
        string path = RoomObjects.InColourings(folder, name, placed, colourings, drawnBy);
        foreach (string graphics in placed.Rooms.Keys.Select(EngineRoomObjects.GraphicsName))
        {
            if (colourings is not null)
                SayColouring(graphics, colourings.Thing, colourings.In(graphics));
        }

        return path;
    }

    /// <summary>The name the Godot game asks for one of the old game's messages by.</summary>
    /// <param name="message">The old message, whose own name is written as the files' names are.</param>
    internal static string MessageName(SuperMetroid.Core.Rooms.GameplayMessageId message) => EngineSheets.FileName(message.ToString());

    /// <summary>The name the Godot game asks for one of the old game's pieces of music by.</summary>
    /// <param name="track">The old piece, whose own name is written as the files' names are.</param>
    internal static string MusicName(MusicTrack track) => EngineSheets.FileName(track.ToString());

    /// <summary>Writes every item's type and looks, and the shell.</summary>
    private void WriteItems()
    {
        const string directory = AssetFamilyNames.RoomObjectCollectibleVisualDirectoryName;
        static string Frame(CollectibleDraw draw) => EngineSheets.FileName(draw.ToString()).Replace('_', '-');
        PlacedSets itemPlaces = SetsPlacing("an item", setup => setup is CollectibleSetup);
        PlacedSets shellPlaces = SetsPlacing("an item in a shell", setup => setup is CollectibleSetup { Item.Presentation: CollectiblePresentation.ChozoOrb });

        foreach ((InWorldCollectibleKind kind, CollectibleDefinition item) in CollectibleDefinitions.Items)
        {
            string name = EngineSheets.FileName(kind.ToString());

            // What the old game's grant does, in the Godot game's words. A tank raises a capacity; an energy tank
            // also fills her energy, and a reserve tank gives none of what it holds and switches the reserves to be
            // used by themselves the first time. A beam that cannot be fired with another switches that one off.
            (string Equipment, string Expands, int By, int? Adds, bool Fills, string[] SwitchesOff) grant = kind switch
            {
                InWorldCollectibleKind.EnergyTank => ("", "energy", SamusEnergyDefinitions.EnergyPerTank, null, true, []),
                InWorldCollectibleKind.ReserveTank => ("reserve_tank", "reserve_energy", SamusEnergyDefinitions.EnergyPerTank, 0, false, []),
                InWorldCollectibleKind.MissileTank => ("", "missiles", CollectibleCapacityDefinitions.MissileTankMissiles, null, false, []),
                InWorldCollectibleKind.SuperMissileTank => ("", "super_missiles", CollectibleCapacityDefinitions.SuperMissileTankSuperMissiles, null, false, []),
                InWorldCollectibleKind.PowerBombTank => ("", "power_bombs", CollectibleCapacityDefinitions.PowerBombTankPowerBombs, null, false, []),
                InWorldCollectibleKind.SpazerBeam => ("spazer", "", 0, null, false, ["plasma_beam"]),
                InWorldCollectibleKind.PlasmaBeam => ("plasma_beam", "", 0, null, false, ["spazer"]),
                InWorldCollectibleKind.Bombs or InWorldCollectibleKind.HiJumpBoots or InWorldCollectibleKind.SpeedBooster
                    or InWorldCollectibleKind.SpringBall or InWorldCollectibleKind.XrayScope or InWorldCollectibleKind.GrappleBeam
                    or InWorldCollectibleKind.SpaceJump or InWorldCollectibleKind.ScrewAttack or InWorldCollectibleKind.MorphBall
                    or InWorldCollectibleKind.VariaSuit or InWorldCollectibleKind.GravitySuit or InWorldCollectibleKind.ChargeBeam
                    or InWorldCollectibleKind.IceBeam or InWorldCollectibleKind.WaveBeam => (name, "", 0, null, false, []),
                _ => throw new InvalidDataException($"The item {kind} grants something this does not know."),
            };

            string Look(CollectibleImage image)
            {
                CollectibleLook look = image.What is CollectibleImage.VisibleLook visible
                    ? visible.Look
                    : throw new InvalidDataException("An item lying in the open shows something that is not one of its looks.");
                if (item.Picture == CollectiblePictureSource.SharedTankBlocks)
                {
                    string frame = Frame(CollectibleObjectDraws.TankFrame(kind, look).Frame);
                    return ColouredPicture("items", frame, itemPlaces, ColouringsOf(kind, look), set => RoomObjects.FrameDrawing(set, directory, frame));
                }

                string picture = RoomBlockPictureNames.OfCollectible(new CollectiblePicture(kind, look));
                return ColouredPicture("items", $"{name}_{look}", itemPlaces, ColouringsOf(kind, look), set => RoomObjects.NamedDrawing(set, picture, itemPlaces));
            }

            // The sound each plays where items are announced with no fanfare, by the table of VARIA's NO ITEM FANFARE
            // (#3026; Sadiztyk Fish's itemsounds.asm): the same for an item in the open, in a shell and hidden in
            // scenery. The Varia Suit and the Morph Ball play the sound that stops Samus's sounds, on her channel,
            // which is what the patch's "none" asks for (library 1's sound 2).
            (string Sound, bool OnSamusChannel) brief = kind switch
            {
                InWorldCollectibleKind.EnergyTank or InWorldCollectibleKind.ReserveTank => ("enemy_small_energy_pickup", false),
                InWorldCollectibleKind.MissileTank or InWorldCollectibleKind.SuperMissileTank or InWorldCollectibleKind.PowerBombTank
                    or InWorldCollectibleKind.XrayScope or InWorldCollectibleKind.GrappleBeam => ("samus_menu_cursor", false),
                InWorldCollectibleKind.Bombs => ("enemy_weapon_explosion", false),
                InWorldCollectibleKind.ChargeBeam => ("samus_charged_power_beam", false),
                InWorldCollectibleKind.IceBeam => ("room_enemy_frozen", false),
                InWorldCollectibleKind.HiJumpBoots => ("samus_file_selected", false),
                InWorldCollectibleKind.SpeedBooster => ("room_shinespark", false),
                InWorldCollectibleKind.WaveBeam => ("samus_uncharged_wave_beam", false),
                InWorldCollectibleKind.SpazerBeam => ("samus_uncharged_spazer", false),
                InWorldCollectibleKind.PlasmaBeam => ("samus_uncharged_plasma", false),
                InWorldCollectibleKind.SpringBall => ("room_hard_landing", false),
                InWorldCollectibleKind.GravitySuit => ("enemy_low_bubbles", false),
                InWorldCollectibleKind.SpaceJump => ("samus_space_jump", false),
                InWorldCollectibleKind.ScrewAttack => ("enemy_contact_kill", false),
                InWorldCollectibleKind.VariaSuit or InWorldCollectibleKind.MorphBall => ("samus_stop", true),
                _ => throw new InvalidDataException($"The item {kind} has no sound for being announced with no fanfare."),
            };

            string looks = $"items/{name}_looks.json";
            _tree.WriteData(looks, EngineTimelines.Of(
                CollectibleSequenceAnimations.Segments, CollectibleSequenceAnimations.Exposed, Look, static (CollectiblePhase _) => null).Serialize());

            var type = new ItemTypeData
            {
                Name = name,
                Message = MessageName(item.Message),
                MessageHoldUpdates = GameplayMessageBoxDefinitions.Messages[item.Message].MinimumDisplayFrames
                    ?? throw new InvalidDataException($"The message of the item {kind} has no time it stays up."),
                Fanfare = MusicName(AudioQueueDefinitions.PermanentItemTrack),
                BriefSound = brief.Sound,
                Timeline = looks,

                // A bomb's or a Power Bomb's strike on the block an item lies in raises a room object (#4108).
                StruckBy = ["bomb", "power_bomb"],
            };
            if (brief.OnSamusChannel)
                type.BriefSoundChannel = "samus";
            if (grant.Equipment.Length > 0)
                type.GrantsEquipment = grant.Equipment;
            if (grant.Expands.Length > 0)
            {
                type.Expands = grant.Expands;
                type.ExpandsBy = grant.By;
                if (grant.Adds is { } given)
                    type.Adds = given;
                if (grant.Fills)
                    type.Fills = true;
            }

            if (grant.SwitchesOff.Length > 0)
                type.SwitchesOff = [.. grant.SwitchesOff.Select(off => off)];
            _tree.WriteData($"items/{name}.json", type.Serialize());
        }

        // The shell: an orb that pulses until a shot bursts it. Nothing of it is remembered: it is whole again each
        // time its room is entered, for as long as its item has not been taken. The first hit that lands bursts it, so
        // it never shows itself hurt and has no look for that.
        string Orb(CollectibleImage image)
        {
            CollectibleDraw draw = image.What is CollectibleImage.DrawnImage { Draw: RoomObjectFrameDraw<CollectibleDraw> framed }
                ? framed.Frame
                : throw new InvalidDataException("An item's shell shows something that is not a frame of its own.");
            return draw == CollectibleDraw.Empty ? "" : ColouredPicture("objects/item_shell", Frame(draw), shellPlaces,
                draw == CollectibleDraw.ChozoOrbBurst ? null : ItemShellColourings, set => RoomObjects.FrameDrawing(set, directory, Frame(draw)));
        }

        // As it bursts the shell is in the way only while it shows its burst: the frames of it that show nothing are
        // air on the cartridge, and the burst's own frame a solid block.
        static TimelineData Bursting(TimelineData timeline)
        {
            foreach (TimelineStepData step in timeline.Steps)
                step.Cues = [string.IsNullOrEmpty(step.Picture) ? "passable" : "blocking"];
            return timeline;
        }

        const int block = EngineRoomObjects.Block;
        var burstBy = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (string weapon in EngineLayouts.AnyWeapon())
            burstBy[weapon] = 1;
        new EngineObjectFile<BarrierValues>(_tree, "objects/item_shell.json")
            .With(v => v.MaxHealth = 1)
            .With(v => v.AnyHit = 0)
            .With(v => v.DamagedBy = burstBy)
            .Collider("Solid", 0, 0, block, block)
            .Collider("Hurtbox", 0, 0, block, block)
            .Timeline("closed", EngineTimelines.Of(
                CollectibleSequenceAnimations.Segments, CollectibleSequenceAnimations.OrbPulsing, Orb, static (CollectiblePhase _) => null))
            .Timeline("opening", Bursting(EngineTimelines.Of(
                CollectibleSequenceAnimations.Segments, CollectibleSequenceAnimations.OrbBurst, Orb, static (CollectiblePhase _) => null)))
            .Timeline("open", new TimelineData { Steps = [new TimelineStepData { Picture = "", Updates = 1 }], LoopsTo = 0 })
            .Write();
    }
}
