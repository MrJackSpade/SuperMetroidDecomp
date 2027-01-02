using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Frontend.Menus;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Writes the Godot game's assets from an extraction: its pictures cut from the extracted sheets, and its data
/// files, whose values and timelines come from the old game's own definitions. The Godot project names every file
/// it wants; what is written here is written under those names.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The tree of files everything is written into.</summary>
    private readonly EngineAssetTree _tree;
    /// <summary>The composed sheets, which the pictures are cut from.</summary>
    private readonly EngineSheets _sheets;

    /// <summary>The cartridge's decoded parts, which every data file and picture not cut from a sheet is written from.</summary>
    private readonly DecodedCartridge _cartridge;

    /// <summary>Every family of sheets, composed from <see cref="_cartridge"/> before anything is written.</summary>
    private readonly ComposedSheetFamilies _families;
    /// <summary>What <see cref="RoomObjects"/> gives; null until <see cref="BuildLayouts"/> makes it.</summary>
    private EngineRoomObjects? _roomObjects;

    /// <summary>
    /// Whether what runs is a part written alongside the rooms (<see cref="AlongsideParts"/>), on that part's thread or
    /// one it started: such a part reads neither the rooms' layouts nor their objects, which the rooms' parts are
    /// changing meanwhile.
    /// </summary>
    private readonly AsyncLocal<bool> _alongsideTheRooms = new();

    /// <summary>The pictures of the things drawn with a room's own blocks; there once the layouts have said which sets of graphics there are.</summary>
    /// <exception cref="InvalidOperationException">A part written alongside the rooms asks for them, or they are asked for before the layouts are written.</exception>
    private EngineRoomObjects RoomObjects => _alongsideTheRooms.Value
        ? throw new InvalidOperationException("A part written alongside the rooms asks for the room objects' pictures: it belongs with the rooms (RoomParts).")
        : _roomObjects ?? throw new InvalidOperationException("The room objects' pictures are asked for before the layouts are written.");

    /// <summary>
    /// The pictures the parts read back once written, each part's by its own rule, which the tree keeps as given
    /// (<see cref="EngineAssetTree.KeepForReading"/>).
    /// </summary>
    private static readonly Func<string, bool>[] PicturesReadBack =
    [
        // The emission maps of the glowing enemies that glow by their maps of regions, given after their pictures.
        IsPictureGlowingInRegions,
        // The gates' lamps.
        IsLitGateHousingPicture,
        // The housings of the growing shutters, for their lamps.
        IsShutterHousingPicture,
        // Lamps that are in the rooms' blocks.
        IsRoomBlockPicture,
        // The pause screen's options field and page.
        IsPausePicture,
        // Samus at rest in all her armour in the ending, whom the pause screen draws in colour.
        IsArmouredSamusAtRest,
        // The guardians' eyes in the statue hall.
        IsStatueHallPicture,
        // The stars beside the planet behind the menus, and those about Zebes as it is seen from Ceres.
        IsPictureOfSpace,
    ];

    /// <summary>Whether <paramref name="path"/> is a picture of one of the rooms' blocks.</summary>
    /// <param name="path">A picture's path in the asset tree.</param>
    private static bool IsRoomBlockPicture(string path) => path.StartsWith("tiles/", StringComparison.Ordinal);

    /// <summary>A writer of one set of assets, which tells the tree which pictures its parts will read back before any is written.</summary>
    /// <param name="cartridge">The cartridge's decoded parts.</param>
    /// <param name="families">Every family of sheets, composed already.</param>
    /// <param name="tree">The tree the assets are written into.</param>
    /// <param name="audio">The writing of the sounds and the music, begun already, which the last parts wait for.</param>
    private EngineAssetWriter(DecodedCartridge cartridge, ComposedSheetFamilies families, EngineAssetTree tree, Task audio)
    {
        _tree = tree;
        foreach (Func<string, bool> pictures in PicturesReadBack)
            tree.KeepForReading(pictures);
        tree.KeepRegionsForReading(IsPictureGlowingInRegions);
        tree.WhenGiven(IsOnePicture, GiveEnemyGlows);
        _sheets = new EngineSheets(families);
        _cartridge = cartridge;
        _families = families;
        _audio = audio;
        _menuCursor = new Lazy<EngineSheetPictures>(() => _sheets.CutSprites(_tree, SpriteSheetId.FileSelect, "menus/file_select/cursor", MenuMissileFrames.Names));
        _pauseMapSheets = new Lazy<AreaMapSheets>(WritePauseMapSheets);
    }

    /// <summary>
    /// The parts that make the rooms, in the order they are written, each with what a watcher is told is being written:
    /// the layouts, what is drawn with the rooms' own blocks, and everything that gives the layouts their patches, whose
    /// order is the order of the patches. Written alongside <see cref="AlongsideParts"/>.
    /// </summary>
    private static readonly (string Name, string Writing, Action<EngineAssetWriter> Write)[] RoomParts =
    [
        ("assets_part_rooms_tiles", "the rooms' tiles", writer =>
        {
            writer.BuildLayouts();
            writer.WriteFixtures();
        }),
        ("assets_part_rooms_filled_spaces", "the rooms' filled spaces", writer => writer.WriteFills()),
        ("assets_part_doors_caps", "the doors' caps", writer => writer.WriteDoorCaps()),
        ("assets_part_gates", "the gates", writer => writer.WriteGates()),
        ("assets_part_stations", "the stations", writer => writer.WriteStations()),
        ("assets_part_items", "the items", writer => writer.WriteItems()),
        ("assets_part_glass_tube", "the glass tube", writer => writer.WriteGlassTube()),
        ("assets_part_spore_spawn", "Spore Spawn", writer => writer.WriteSporeSpawn()),
        ("assets_part_kraid", "Kraid", writer => writer.WriteKraid()),
        ("assets_part_crocomire", "Crocomire", writer => writer.WriteCrocomire()),
        ("assets_part_botwoon", "Botwoon", writer => writer.WriteBotwoon()),
        ("assets_part_baby_metroid", "the baby Metroid", writer => writer.WriteBabyMetroid()),
        ("assets_part_mother_brain", "Mother Brain", writer => writer.WriteMotherBrain()),
        ("assets_part_eye_doors", "the eye doors", writer => writer.WriteEyeDoorEye()),
        ("assets_part_chozo_statues", "the Chozo statues", writer => writer.WriteChozoStatues()),
        ("assets_part_torizos", "the Torizos", writer => writer.WriteTorizos()),
        ("assets_part_draygon", "Draygon", writer => writer.WriteDraygon()),
        ("assets_part_rooms_patches", "the rooms' patches", writer => writer.WriteRoomPatches()),
        ("assets_part_backdrops", "the backdrops", writer => writer.WriteBackdrops()),
        ("assets_part_doors_lit_colours", "the doors' lit colours", writer =>
        {
            writer.WriteDoorLitColours();
            writer.WriteDoorPassage();
        }),
        ("assets_part_statue_hall", "the statue hall", writer => writer.WriteStatueHall()),
        ("assets_part_liquids_and_overlays", "the liquids and overlays", writer => writer.WriteLiquidsAndOverlays()),
        ("assets_part_ceres_floors", "Ceres's floors", writer => writer.WriteCeresFloors()),
        ("assets_part_ceres_debris", "Ceres's debris", writer => writer.WriteCeresDebris()),
        ("assets_part_ridley_wings_at_ceres", "Ridley's wings at Ceres", writer =>
        {
            writer.WriteCeresGetawayWings();
            writer.WriteCeresGetaway();
        }),
        ("assets_part_arrival_at_ceres", "the arrival at Ceres", writer => writer.WriteCeresArrival()),
        ("assets_part_samus_eaters", "the Samus eaters", writer => writer.WriteSamusEaters()),
        ("assets_part_status_bar", "the status bar", writer => writer.WriteHud()),
        ("assets_part_menus", "the menus", writer => writer.WriteMenus()),
        ("assets_part_rooms_scrolling", "the rooms' scrolling", writer => writer.WriteScrollLayouts()),
    ];

    /// <summary>
    /// The parts written alongside the rooms (<see cref="RoomParts"/>), in the order they are written: none reads the
    /// rooms' layouts or their objects, which those parts are making meanwhile, and one that tries fails
    /// (<see cref="_alongsideTheRooms"/>).
    /// </summary>
    private static readonly (string Name, string Writing, Action<EngineAssetWriter> Write)[] AlongsideParts =
    [
        ("assets_part_what_rooms_share", "what the rooms share", writer => writer.WriteShared()),
        ("assets_part_enemies", "the enemies", writer => writer.WriteEnemies()),
        ("assets_part_rooms_objects", "the rooms' objects", writer => writer.WriteObjects()),
        ("assets_part_animals", "the animals", writer => writer.WriteAnimals()),
        ("assets_part_yard", "the Yard", writer => writer.WriteYard()),
        ("assets_part_magdollite", "the Magdollite", writer => writer.WriteMagdollite()),
        ("assets_part_shaktool", "Shaktool", writer => writer.WriteShaktool()),
        ("assets_part_nuclear_waffle", "the Nuclear Waffle", writer => writer.WriteNuclearWaffle()),
        ("assets_part_phantoon", "Phantoon", writer => writer.WritePhantoon()),
        ("assets_part_ridley", "Ridley", writer => writer.WriteRidley()),
        ("assets_part_samus", "Samus", writer => writer.WriteSamus()),
        ("assets_part_escape_shaft_wall_blast", "the escape shaft's wall's blast", writer => writer.WriteEscapeShaftWallBlast()),
        ("assets_part_opening", "the opening", writer => writer.WriteIntro()),
        ("assets_part_ceres_destruction", "Ceres's destruction", writer => writer.WriteCeresDestruction()),
        ("assets_part_ending", "the ending", writer => writer.WriteEnding()),
        ("assets_part_pause_screen", "the pause screen", writer => writer.WritePause()),
        ("assets_part_choice_of_saved_game", "the choice of saved game", writer => writer.WriteFileSelect()),
        ("assets_part_options", "the options", writer =>
        {
            writer.WriteOptions();
            writer.WriteNewGame();
        }),
        ("assets_part_save_map", "the save map", writer => writer.WriteSaveMap()),
        ("assets_part_music_sets", "the music sets", writer => writer.WriteMusicSets()),
    ];

    /// <summary>
    /// The parts written once the rooms and what is written alongside them are done, in the order they are written:
    /// those that read what the others gave.
    /// </summary>
    private static readonly (string Name, string Writing, Action<EngineAssetWriter> Write)[] FinishingParts =
    [
        // The sounds and the music, begun with the writing (Write): this part waits for them.
        ("assets_part_sounds_and_music", "the sounds and the music", writer => writer._audio.GetAwaiter().GetResult()),
        // The words once everything that shows words has given them.
        ("assets_part_words", "the words", writer => writer.WriteWords()),
        // The letterings cut from pictures of words once every word has been cut (#4829).
        ("assets_part_cut_letterings", "the cut letterings", writer => writer.WriteCutLetterings()),
        // The layouts after everything that gives them their patches.
        ("assets_part_rooms", "the rooms", writer => writer.Layouts.WriteAll()),
        // The rooms' colour effects read the rooms' pictures as they were cut, and give nothing to anything else.
        ("assets_part_rooms_colour_effects", "the rooms' colour effects", writer => writer.WriteRoomColourEffects()),
        // The hot rooms' glow reads the rooms' blocks as they were cut and their heat effects' colours.
        ("assets_part_hot_rooms_glow", "the hot rooms' glow", writer => writer.WriteHeatGlows()),
        // The rooms' files read the layouts, their fixtures and the colour effects shown on them, the looks of the rooms'
        // enemies and the areas' maps, and whether each picture they name was written (#5821).
        ("assets_part_room_files", "the rooms' files", writer =>
            new RoomFileWriter(writer._tree, writer.Layouts, writer._roomLooks, writer._fixtureColours, writer._areaCells).Write()),
        // The lamps over the growing shutters read the pictures of their housings.
        ("assets_part_shutters_lamps", "the shutters' lamps", writer => writer.WriteShutterLampGlows()),
        // The glowing enemies' emission maps read their pictures once every enemy has written them.
        ("assets_part_glowing_enemies", "the glowing enemies", writer => writer.WriteEnemyGlows()),
        // The fonts, and the pictures' names with the ids of what each shows, once every lettering, picture and map has been given.
        ("assets_part_pictures_names", "the pictures' names", writer =>
        {
            // The sets' colourings, by which pictures are named, once every writer has said its own.
            writer.WriteColourings();
            writer._tree.WriteFonts();
            writer._tree.WritePictureNames();
        }),
    ];

    /// <summary>
    /// Writes <paramref name="parts"/> in order, telling <paramref name="progress"/> of each as it begins by the name of
    /// the words that say it (<see cref="RebirthAssets.SetupWords"/>).
    /// </summary>
    /// <param name="writer">The writer whose assets they are.</param>
    /// <param name="parts">The parts: the name of the words that say each, those words in English, and what writes it.</param>
    /// <param name="progress">Told each part's name; null for a writing nobody watches.</param>
    private static void WriteParts(EngineAssetWriter writer, (string Name, string Writing, Action<EngineAssetWriter> Write)[] parts, IProgress<string>? progress)
    {
        foreach ((string name, _, Action<EngineAssetWriter> write) in parts)
        {
            progress?.Report(name);
            write(writer);
        }
    }

    /// <summary>Writes <see cref="AlongsideParts"/>, as parts that never read the rooms.</summary>
    /// <param name="progress">Told each part's name as it begins; null for a writing nobody watches.</param>
    private void WriteAlongsideTheRooms(IProgress<string>? progress)
    {
        _alongsideTheRooms.Value = true;
        WriteParts(this, AlongsideParts, progress);
    }

    /// <summary>
    /// The name of the words a watcher is told by while every family of sheets is composed, before the first part is
    /// written (<see cref="RebirthAssets.SetupWords"/>).
    /// </summary>
    private const string ComposingTheSheets = "assets_part_sheets";

    /// <summary>
    /// How many parts the assets are written in: how many times <see cref="Write"/> tells its progress or takes a step, the composing of
    /// each family of sheets (<see cref="ComposingTheSheets"/>) and each step of the sounds and the music with the rest. The sheets take a third of the time
    /// before any file is written, and told once left the bar still for all of it, as if nothing were done (#4898).
    /// </summary>
    public static int PartCount => ComposedSheetFamilies.Families + EngineAudio.Steps + RoomParts.Length + AlongsideParts.Length + FinishingParts.Length;

    /// <summary>
    /// Writes the assets from the ROM at <paramref name="rom"/> into the directory <paramref name="assets"/>, which is
    /// the Godot project's <c>assets</c> folder, with the empty <c>.gdignore</c> that keeps the Godot editor from
    /// importing them: the sounds and the music, begun at once, and everything else from the cartridge's decoded parts.
    /// </summary>
    /// <param name="rom">The ROM file the assets are written from.</param>
    /// <param name="assets">The folder the assets are written into.</param>
    /// <param name="progress">Told each part of the writing as it starts; null for a writing nobody watches.</param>
    /// <param name="step">
    /// Told each step of the sounds and the music (<see cref="EngineAudio.Steps"/>), rendered while the parts are written
    /// and in no part of their own until the last; null for a writing nobody watches.
    /// </param>
    /// <param name="written">Told how many files have been written, after each; null for a writing nobody watches.</param>
    /// <param name="refuseCopies">Whether a picture drawn twice is refused (<see cref="EngineAssetTree.WritePicture"/>).</param>
    internal static void Write(string rom, string assets, IProgress<string>? progress, Action? step, Action<int>? written, bool refuseCopies)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rom);
        ArgumentException.ThrowIfNullOrWhiteSpace(assets);
        // The sounds and the music read the cartridge alone and nothing else reads them, and they render on every core:
        // they are written alongside everything else rather than after it, on the processors the rest leaves idle, as
        // nothing waits on them until the end.
        using var idle = new IdleProcessorScheduler();
        using var tree = new EngineAssetTree(assets, refuseCopies, written);
        Task audio = idle.Run(() => EngineAudio.Write(tree, rom, step));
        var failures = new List<Exception>();
        try
        {
            byte[] bytes;
            using (Stream source = File.OpenRead(rom))
                bytes = SupportedCartridge.Read(source);
            var cartridge = new DecodedCartridge(new CartridgeAddressSpace(bytes));

            // Every family of sheets is composed first, all at once on every core, so that nothing waits on one being
            // composed while holding a thread its composition needs (#4774).
            ComposedSheetFamilies families = ComposedSheetFamilies.Compose(cartridge, () => progress?.Report(ComposingTheSheets));
            // What composing them took goes back before anything more is asked for (#4898).
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, blocking: true, compacting: true);
            var writer = new EngineAssetWriter(cartridge, families, tree, audio);

            // The rooms, and what never reads them, are written at once, each in its own order, on threads of their
            // own; what reads what both gave is written once both are done, and not at all if either failed.
            Task rooms = Task.Factory.StartNew(
                () => WriteParts(writer, RoomParts, progress), CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            Task alongside = Task.Factory.StartNew(
                () => writer.WriteAlongsideTheRooms(progress), CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            try
            {
                Task.WaitAll(rooms, alongside);
            }
            catch (AggregateException lanes)
            {
                failures.AddRange(lanes.InnerExceptions);
            }

            if (failures.Count == 0)
                WriteParts(writer, FinishingParts, progress);
        }
        catch (Exception exception)
        {
            failures.Add(exception);
        }

        // Whatever happened to the rest, the sounds and the music, and every file the tree was given, are done before
        // the writing is: never left writing into a folder about to be removed. Every failure is told, each once.
        try
        {
            audio.GetAwaiter().GetResult();
        }
        catch (Exception audioFailed)
        {
            Told(audioFailed);
        }

        // A making that failed writes no pictures' names, so the files held for their steps' forms are never put: the tree
        // lets go of them, and the failure is told rather than waited on for ever.
        if (failures.Count > 0)
            tree.LetGoOfHeld();
        try
        {
            tree.Finish();
        }
        catch (AggregateException treeFailed)
        {
            foreach (Exception each in treeFailed.InnerExceptions)
                Told(each);
        }

        if (failures.Count == 1)
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failures[0]).Throw();
        if (failures.Count > 1)
            throw new AggregateException(failures);

        // Godot leaves a folder holding a .gdignore alone: the game reads its assets as files, never as extracted resources.
        File.WriteAllBytes(Path.Combine(assets, ".gdignore"), []);

        void Told(Exception failure)
        {
            if (!failures.Contains(failure))
                failures.Add(failure);
        }
    }

    /// <summary>The writing of the sounds and the music, begun before the assets are read.</summary>
    private readonly Task _audio;

    /// <summary>Reads the rooms' layouts, which say which sets of graphics there are, and readies the pictures of what is drawn with them.</summary>
    private void BuildLayouts()
    {
        var layouts = new EngineLayouts(_tree, _sheets, _cartridge.RoomTerrain, _cartridge.RoomObjectFrames, _cartridge.XrayReveals, SayColouring);
        layouts.BuildAll();
        _layouts = layouts;
        _roomObjects = new EngineRoomObjects(_tree, _sheets, _cartridge.RoomObjectFrames, layouts.GraphicsSets);
    }

    /// <summary>
    /// Starts an enemy's data file: its pictures are cut from the extracted sheet named for the old enemy, into a
    /// folder beside the file named as the file is.
    /// </summary>
    /// <typeparam name="TValues">The class the Godot type that reads the file reads it as.</typeparam>
    /// <param name="file">The data file, as the Godot project names it.</param>
    /// <param name="id">The old game's enemy.</param>
    /// <param name="sheets">
    /// The extracted sheets its pictures are on, where they are not the one sheet named as the old enemy is: the
    /// sheets of each of its parts.
    /// </param>
    /// <remarks>
    /// One drawn from the sheet of its own name that the old game draws in colours of the room's own, a look for some
    /// rooms and another for others, has a set of its pictures for each look, in a folder named as its own with an
    /// underscore and the look's word after it, which its timelines name by <see cref="LookPlaceholder"/>; the room
    /// places it with the look it is drawn in there.
    /// </remarks>
    /// <exception cref="InvalidDataException">Two of its looks differ in more than their colours.</exception>
    internal EngineEnemy<TValues> Enemy<TValues>(string file, EnemyDefinitionId id, params ReadOnlySpan<string> sheets)
        where TValues : EnemyValues, new()
    {
        string folder = file[..file.LastIndexOf('.')];
        if (sheets.Length > 0)
        {
            var named = new List<string>();
            foreach (string sheet in sheets)
                named.Add(_sheets.EnemySheet(sheet));
            return Enemy<TValues>(file, folder, id, named, new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [folder] = named }, cutsPictures: true);
        }

        string enemy = EnemyDefinitionIdKeys.Written.Of(id);
        IReadOnlyList<EngineEnemyLook> looks = _sheets.EnemyLooks(enemy);
        if (looks.Count == 1)
            return Enemy<TValues>(file, folder, id, [looks[0].Sheet], new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [folder] = [looks[0].Sheet] }, cutsPictures: true);

        // Its pictures are shown only from its looks' folders, so they are laid out under its own name and not cut there.
        var places = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        foreach (EngineEnemyLook look in looks)
            places[$"{folder}_{look.Word}"] = [look.Sheet];
        EngineEnemy<TValues> drawn = Enemy<TValues>(file, folder, id, [looks[0].Sheet], places, cutsPictures: false);
        CutLooks(folder, enemy, looks, drawn.Pictures);
        return drawn.PictureSets(LookPlaceholder);
    }

    /// <summary>
    /// Cuts a set of the pictures of <paramref name="enemy"/>, an old enemy drawn in more than one look, for each of
    /// its looks, into the folder named <paramref name="folder"/> with an underscore and the look's word after it.
    /// </summary>
    /// <param name="folder">The folder its pictures are named under where they name no look.</param>
    /// <param name="enemy">The old enemy, by the assets' name for it.</param>
    /// <param name="looks">Its looks, as the assets list them.</param>
    /// <param name="laidOut">Its pictures as one of its looks lays them out, which every look's set must match.</param>
    /// <exception cref="InvalidDataException">Two of its looks differ in more than their colours.</exception>
    private void CutLooks(string folder, string enemy, IReadOnlyList<EngineEnemyLook> looks, EngineSheetPictures laidOut)
    {
        foreach (EngineEnemyLook look in looks)
        {
            EngineSheetPictures set = _sheets.Cut(_tree, AssetFamilyNames.EnemySheetDirectoryName, $"{folder}_{look.Word}", look.Sheet);
            if (!set.LaidOutAs(laidOut))
                throw new InvalidDataException($"The look {look.Word} of {enemy} ({look.Sheet}) differs from its look {looks[0].Word} ({looks[0].Sheet}) in more than its colours.");
            NoteRoomLooks(enemy, look);
        }
    }

    /// <summary>Notes the look an old enemy is drawn in by the rooms of each population that draws it so (<see cref="WriteRoomLooks"/>).</summary>
    /// <param name="enemy">The old enemy, by the assets' name for it.</param>
    /// <param name="look">The look, with the populations that draw it.</param>
    /// <exception cref="InvalidDataException">The rooms of a population draw it in two looks.</exception>
    private void NoteRoomLooks(string enemy, EngineEnemyLook look)
    {
        foreach (string population in look.Populations)
        {
            lock (_roomLooksGate)
            {
                if (!_roomLooks.TryGetValue(population, out SortedDictionary<string, string>? drawnThere))
                    _roomLooks[population] = drawnThere = new SortedDictionary<string, string>(StringComparer.Ordinal);
                if (drawnThere.TryGetValue(enemy, out string? had) && had != look.Word)
                    throw new InvalidDataException($"The rooms of {population} draw {enemy} in the looks {had} and {look.Word}.");
                drawnThere[enemy] = look.Word;
            }
        }
    }

    /// <summary>
    /// Starts the data file of an enemy that only the rooms whose enemy populations are <paramref name="populations"/>
    /// place: its pictures are cut from the sheet those rooms draw it from, whatever other rooms draw it in.
    /// </summary>
    /// <typeparam name="TValues">The class the Godot type that reads the file reads it as.</typeparam>
    /// <param name="file">The data file, as the Godot project names it.</param>
    /// <param name="id">The old game's enemy.</param>
    /// <param name="populations">The names of the enemy populations, every one of which must place it.</param>
    /// <exception cref="InvalidDataException">The rooms do not all draw it, or draw it in more than one look.</exception>
    internal EngineEnemy<TValues> EnemyPlacedIn<TValues>(string file, EnemyDefinitionId id, IEnumerable<string> populations)
        where TValues : EnemyValues, new()
    {
        string sheet = _sheets.EnemySheetIn(EnemyDefinitionIdKeys.Written.Of(id), populations);
        string folder = file[..file.LastIndexOf('.')];
        return Enemy<TValues>(file, folder, id, [sheet], new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [folder] = [sheet] }, cutsPictures: true);
    }

    /// <summary>
    /// Starts the data file of an enemy that looks as others do and shares their pictures: those of the sheet of
    /// <paramref name="drawnAs"/>, cut once into <paramref name="folder"/> for every enemy shown by them.
    /// </summary>
    /// <typeparam name="TValues">The class the Godot type that reads the file reads it as.</typeparam>
    /// <param name="file">The data file, as the Godot project names it.</param>
    /// <param name="id">The old game's enemy.</param>
    /// <param name="folder">The folder the shared pictures are in.</param>
    /// <param name="drawnAs">The old game's enemy whose sheet holds them.</param>
    private EngineEnemy<TValues> EnemySharingPictures<TValues>(string file, EnemyDefinitionId id, string folder, EnemyDefinitionId drawnAs)
        where TValues : EnemyValues, new()
    {
        string sheet = _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(drawnAs));
        return Enemy<TValues>(file, folder, id, [sheet], new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [folder] = [sheet] }, cutsPictures: true);
    }

    /// <summary>What a picture's name holds where the word of the look it is shown in goes, after the enemy's folder and an underscore.</summary>
    private const string LookPlaceholder = "_{look}";

    /// <summary>For each room's enemy population, the word of the look each enemy drawn in a look of the room's own is drawn in there.</summary>
    private readonly SortedDictionary<string, SortedDictionary<string, string>> _roomLooks = new(StringComparer.Ordinal);

    /// <summary>Taken around each change of <see cref="_roomLooks"/>: enemies are written in the rooms' parts and alongside them at once.</summary>
    private readonly Lock _roomLooksGate = new();

    /// <summary>The colour effects each fixture of each layout is shown, kept for the rooms' files once the rooms' colour effects are written.</summary>
    private FixtureColoursData _fixtureColours = new();

    /// <summary>The cells of each area's map, by the area's name, kept for the rooms' files as the maps are written.</summary>
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, IReadOnlyList<(int Column, int Row)>> _areaCells = new(StringComparer.Ordinal);


    /// <summary>
    /// Starts an enemy's data file whose pictures are cut from the sheets <paramref name="named"/> into
    /// <paramref name="folder"/>, with the colours of its hurt flash and of its being frozen for the places
    /// <paramref name="places"/> its pictures are shown from. Where <paramref name="cutsPictures"/> is not asked, they
    /// are only laid out there, for one shown from other folders alike.
    /// </summary>
    /// <typeparam name="TValues">The class the Godot type that reads the file reads it as.</typeparam>
    /// <param name="file">The data file, as the Godot project names it.</param>
    /// <param name="folder">The folder its pictures are named under: beside the file and named as the file is, or one it shares.</param>
    /// <param name="id">The old game's enemy.</param>
    /// <param name="named">The names of the sheets its pictures are cut from.</param>
    /// <param name="places">Each folder its pictures are shown from, with the sheets those there were cut from.</param>
    /// <param name="cutsPictures">Whether its pictures are cut and written, rather than only measured.</param>
    private EngineEnemy<TValues> Enemy<TValues>(
        string file, string folder, EnemyDefinitionId id, IReadOnlyList<string> named, IReadOnlyDictionary<string, IReadOnlyList<string>> places, bool cutsPictures)
        where TValues : EnemyValues, new()
    {
        const string family = AssetFamilyNames.EnemySheetDirectoryName;
        EngineSheetPictures pictures = cutsPictures ? _sheets.Cut(_tree, family, folder, [.. named]) : _sheets.LayOut(family, folder, [.. named]);
        var enemy = new EngineEnemy<TValues>(_tree, _sheets, file, id, pictures, places);

        // The colours it is shown in on the updates its hurt flash shows: the cartridge's one flash shade over its
        // own pictures, each of their colours as a pale grey or white.
        ColourChangeData flash = ShadeChange(SuperMetroid.Core.Enemies.Drawing.EnemyShades.HurtFlash.Key, family, places);

        // One whose sheets give the flash no colours of its own (a statue, a Torizo, which show a hurt their own way)
        // says nothing, and is shown brighter by the engine.
        if (flash.Any(place => place.Value.Count > 0))
            enemy.Data.HurtColours = flash;

        // The colours it is shown in while it shows frozen: the cartridge's one frozen shade over its own pictures.
        // One whose sheets have no such shade, or give it no colours of its own, says nothing, and is tinted by the
        // engine if it is ever frozen.
        string frozenShade = SuperMetroid.Core.Enemies.Drawing.EnemyShades.Frozen.Key;
        if (places.Values.SelectMany(sheets => sheets).All(sheet => _sheets.HasShade(family, sheet, frozenShade)))
        {
            ColourChangeData frozen = ShadeChange(frozenShade, family, places);
            if (frozen.Any(place => place.Value.Count > 0))
                enemy.Data.FrozenColours = frozen;
        }
        return enemy;
    }
}
