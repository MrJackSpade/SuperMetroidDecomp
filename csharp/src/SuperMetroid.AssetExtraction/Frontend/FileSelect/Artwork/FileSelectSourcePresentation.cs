using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.AssetExtraction.Frontend.Map;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend;
using SuperMetroid.Core.Frontend.FileSelect;
using SuperMetroid.Core.Frontend.FileSelect.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Menus;
using SuperMetroid.Core.Saves;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;

/// <summary>
/// The file-select presentation as the import pipeline reads it (#1463, #1638): the layout the game binds
/// (<see cref="Presentation"/>), read from the installed layout document, and the pages, fields and the border, cursor and
/// helmet compositions the file-select sheets are composed from, read from the import-data artwork document, which the game
/// never receives (#1616).
/// </summary>
public sealed partial class FileSelectSourcePresentation
{
    /// <summary>Each bordered heading's sprite.</summary>
    internal readonly Dictionary<FileSelectBorder, SpriteComposition> borderSprites;
    /// <summary>The missile cursor's sprite by animation frame.</summary>
    internal readonly Dictionary<MenuMissileFrame, SpriteComposition> cursorSprites;
    /// <summary>The selected slot's helmet sprite by animation frame.</summary>
    internal readonly Dictionary<FileSelectHelmetFrame, SpriteComposition> helmetSprites;

    /// <summary>Stores the compiled presentation and its sprite compositions.</summary>
    private FileSelectSourcePresentation(FileSelectPresentation presentation, int objectPalette, FileSelectPages pages,
        FileSelectGlyphs glyphs, FileSelectSprites sprites, string contentIdentity)
    {
        Presentation = presentation;
        ContentIdentity = contentIdentity;
        ObjectPalette = objectPalette;
        this.pages = pages.Foreground;
        background = pages.Background;
        patches = pages.Patches;
        digits = glyphs.Digits;
        slotLetters = glyphs.SlotLetters;
        borderSprites = sprites.Borders;
        cursorSprites = sprites.Cursors;
        helmetSprites = sprites.Helmets;
    }
    /// <summary>The slot fields, anchors and durations the game places its actors by.</summary>
    public FileSelectPresentation Presentation { get; }

    /// <summary>Uppercase SHA-256 digest of the loaded layout and artwork JSON bytes, identifying the selected presentation including its encoding.</summary>
    public string ContentIdentity { get; }

    /// <summary>The OBJ palette the borders, cursor and helmets are composed in.</summary>
    internal int ObjectPalette { get; }

    /// <summary>The slot fields, anchors and durations of a validated document, which the game places its actors by.</summary>
    /// <remarks>
    /// The document lists each page's cursor anchors in its rows' order from the top, which keys them by row (#2359).
    /// </remarks>
    private static FileSelectPlacements Placements(FileSelectLayoutDocument document) => new()
    {
        MainSlots = Keyed(SaveSlotKeys.Installed, SaveSlots.All, document.MainSlots, "main slot fields"),
        DataSlots = Keyed(SaveSlotKeys.Installed, SaveSlots.All, document.DataSlots, "data slot fields"),
        BorderAnchors = FileSelectPresentationFormat.Borders.ToDictionary(border => border,
            border => document.BorderAnchors[FileSelectPresentationFormat.BorderName(border)]),
        MainCursorAnchors = Keyed(FileSelectItemKeys.Installed, FileSelectItemRows.MainWithData, document.MainCursorAnchors, "main cursor anchors"),
        DataCursorAnchors = Keyed(FileSelectItemKeys.Installed, FileSelectItemRows.Data, document.DataCursorAnchors, "data cursor anchors"),
        ConfirmationCursorAnchors = Keyed(YesNoChoiceKeys.Installed, FileSelectItemRows.Confirmation, document.ConfirmationCursorAnchors,
            "confirmation cursor anchors"),
        HelmetAnchors = Keyed(SaveSlotKeys.Installed, SaveSlots.All, document.HelmetAnchors, "helmet anchors"),
        DynamicAnchors = FileSelectPresentationFormat.Anchors.ToDictionary(anchor => anchor,
            anchor => document.DynamicAnchors[FileSelectPresentationFormat.AnchorName(anchor)]),
        CursorFrameDuration = document.CursorFrameDuration,
        HelmetFrameDuration = document.HelmetFrameDuration,
    };

    /// <summary>
    /// Each of <paramref name="keys"/>' entries of a document table that keys one entry by each one's installed key in
    /// <paramref name="names"/>.
    /// </summary>
    /// <exception cref="InvalidDataException">The table does not hold exactly one entry for each key.</exception>
    private static Dictionary<TKey, T> Keyed<TKey, T>(InstalledKeys<TKey> names, IReadOnlyList<TKey> keys, Dictionary<string, T>? byName, string what)
        where TKey : struct, Enum
    {
        if (byName is null || byName.Count != keys.Count)
            throw new InvalidDataException($"File select lists {byName?.Count ?? 0} {what}, not one for each of its {keys.Count}.");
        return keys.ToDictionary(key => key, key => byName.TryGetValue(names.Of(key), out T? entry) && entry is not null
            ? entry
            : throw new InvalidDataException($"File select lists no {what} entry for {key}."));
    }

    /// <summary>Each row's entry of a document list that holds one per row of a page, top to bottom (#2359).</summary>
    /// <exception cref="InvalidDataException">The list does not hold one entry per row.</exception>


    /// <summary>Named, compiled 32-by-32 tilemaps for the menu pages.</summary>
    internal readonly Dictionary<FileSelectPage, BackgroundTile[]> pages;
    /// <summary>The common backdrop tilemap.</summary>
    private readonly BackgroundTile[] background;
    /// <summary>Each slot-field patch.</summary>
    internal readonly Dictionary<FileSelectPatch, FileSelectCompiledPatch> patches;
    /// <summary>The installed digit glyphs, zero to nine.</summary>
    private readonly BackgroundTile[] digits;
    /// <summary>The installed slot-letter glyphs, one per save slot.</summary>
    private readonly IReadOnlyDictionary<SaveSlot, BackgroundTile> slotLetters;

    /// <summary>The installed tile of decimal digit <paramref name="digit"/>.</summary>
    internal BackgroundTile Digit(int digit) => (uint)digit < FileSelectPresentationDefinitions.DigitCount
        ? digits[digit]
        : throw new ArgumentOutOfRangeException(nameof(digit));

    /// <summary>The installed tile of save slot <paramref name="slot"/>'s letter.</summary>
    internal BackgroundTile SlotLetter(SaveSlot slot) => Ensure.Listed(slotLetters, slot);

    /// <summary>
    /// Every picture of file select the menus' sheet holds (#1467): the backdrop and each page, then each field picture
    /// the game places at a field's anchor.
    /// </summary>
    internal IEnumerable<ScreenPictureSubject> Subjects()
    {
        yield return ScreenPictureSubject.Page(FileSelectParts.BackgroundFrame, background, FileSelectPresentationFormat.PageColumns);
        foreach (FileSelectPage page in FileSelectPresentationFormat.Pages)
            yield return ScreenPictureSubject.Page(FileSelectParts.PageFrame(page), pages[page], FileSelectPresentationFormat.PageColumns);
        foreach (ScreenPictureSubject field in FieldSubjects())
            yield return field;
    }

    /// <summary>
    /// The field pictures, each placed at its anchor: each patch with its cells where they lie from the anchor, each digit,
    /// the energy tank filled and empty, and each slot letter.
    /// </summary>
    internal IEnumerable<ScreenPictureSubject> FieldSubjects()
    {
        Extent16<CharacterCells> cell = new(1, 1);
        foreach (FileSelectPatch name in FileSelectPresentationFormat.Patches)
        {
            FileSelectCompiledPatch patch = patches[name];
            FileSelectCompiledPatchCell[] cells = [.. Enumerable.Range(0, patch.Count).Select(patch.Cell)];
            int left = cells.Min(each => each.Offset.X), top = cells.Min(each => each.Offset.Y);
            int right = cells.Max(each => each.Offset.X), bottom = cells.Max(each => each.Offset.Y);
            var size = new Extent16<CharacterCells>(checked((ushort)(right - left + 1)), checked((ushort)(bottom - top + 1)));
            var tiles = new BackgroundTile?[size.X * size.Y];
            foreach (FileSelectCompiledPatchCell each in cells)
                tiles[(each.Offset.Y - top) * size.X + each.Offset.X - left] = each.Tile;
            yield return new ScreenPictureSubject(FileSelectParts.PatchFrame(name), new(checked((short)left), checked((short)top)), size, tiles);
        }
        for (int digit = 0; digit < FileSelectPresentationDefinitions.DigitCount; digit++)
            yield return ScreenPictureSubject.Block(FileSelectParts.DigitFrame(digit), default, cell, new[] { Digit(digit) });
        yield return ScreenPictureSubject.Block(FileSelectParts.TankFrame(filled: false), default, cell,
            new[] { FileSelectFieldTileDefinitions.EmptyTankTile });
        yield return ScreenPictureSubject.Block(FileSelectParts.TankFrame(filled: true), default, cell,
            new[] { FileSelectFieldTileDefinitions.FilledTankTile });
        foreach (SaveSlot slot in SaveSlots.All)
            yield return ScreenPictureSubject.Block(FileSelectParts.LetterFrame(slot), default, cell, new[] { SlotLetter(slot) });

        // The word OPTIONS (#4440), in the lettering the slots' letters are in: the menus' tiles hold that lettering's
        // alphabet in order from A, the first slot's letter.
        // The word HARD (#3038), in the same lettering: VARIA marks a file on hard with MODE:H in it.
        foreach ((string frame, string text) in Words)
        {
            BackgroundTile a = SlotLetter(SaveSlot.A);
            BackgroundTile[] word = [.. text.Select(letter => a with { Tile = a.Tile + (letter - 'A') })];
            yield return ScreenPictureSubject.Block(frame, default, new Extent16<CharacterCells>(checked((ushort)word.Length), 1), word);
        }
    }

    /// <summary>The words the Godot game's file select shows in the menus' lettering: OPTIONS, which names its options, and HARD, which marks a file on Hard.</summary>
    private static readonly (string Frame, string Text)[] Words =
        [(FileSelectParts.OptionsWordFrame, "OPTIONS"), (FileSelectParts.HardWordFrame, "HARD")];

    /// <summary>
    /// The name of every picture of file select the menus' sheet holds (#1467), in <see cref="Subjects"/> order: the names
    /// alone, which the game needs to check the installed sheet and which no installed document holds (#1638).
    /// </summary>
    internal static IEnumerable<string> SubjectNames()
    {
        yield return FileSelectParts.BackgroundFrame;
        foreach (FileSelectPage page in FileSelectPresentationFormat.Pages)
            yield return FileSelectParts.PageFrame(page);
        foreach (FileSelectPatch patch in FileSelectPresentationFormat.Patches)
            yield return FileSelectParts.PatchFrame(patch);
        for (int digit = 0; digit < FileSelectPresentationDefinitions.DigitCount; digit++)
            yield return FileSelectParts.DigitFrame(digit);
        yield return FileSelectParts.TankFrame(filled: false);
        yield return FileSelectParts.TankFrame(filled: true);
        foreach (SaveSlot slot in SaveSlots.All)
            yield return FileSelectParts.LetterFrame(slot);
        foreach ((string frame, _) in Words)
            yield return frame;
    }

    /// <summary>
    /// Reads and validates the installed layout document and the import-data artwork document, compiling the layout, the
    /// tilemaps, patches, glyphs and sprite compositions.
    /// </summary>
    /// <param name="layoutSource">Readable layout JSON stream, consumed to the end and left open.</param>
    /// <param name="artworkSource">Readable artwork JSON stream, consumed to the end and left open.</param>
    /// <returns>A presentation owning the parsed layout and compiled artwork, independent of the source streams.</returns>
    /// <exception cref="InvalidDataException">The JSON, schema versions, required names, artwork, anchors, durations, or patch placements are invalid.</exception>
    public static FileSelectSourcePresentation Load(Stream layoutSource, Stream artworkSource)
    {
        byte[] layoutBytes = ReadAll(layoutSource);
        byte[] artworkBytes = ReadAll(artworkSource);
        FileSelectLayoutDocument layout = ReadLayoutDocument(layoutBytes);
        FileSelectArtworkDocument document;
        try
        {
            document = JsonAssetDocument.Read<FileSelectArtworkDocument>(artworkBytes, ArtworkJson.Options);
        }
        catch (JsonException error)
        {
            throw new InvalidDataException("Invalid file-select artwork JSON.", error);
        }

        if (document.Version != FileSelectPresentationFormat.ArtworkVersion)
            throw new InvalidDataException(
                $"File-select artwork version must be {FileSelectPresentationFormat.ArtworkVersion}.");
        ValidateExactKeys(document.Pages,
            [FileSelectPresentationFormat.BackgroundPageName, .. FileSelectPresentationFormat.Pages.Select(FileSelectParts.PageName)],
            "file-select pages");
        ValidateExactKeys(document.Patches, FileSelectPresentationFormat.Patches.Select(FileSelectParts.PatchName),
            "file-select patches");
        ValidateExactKeys(document.Sprites, FileSelectPresentationFormat.SpriteNames,
            "file-select sprites");
        if (document.Digits is null || document.Digits.Length != FileSelectPresentationDefinitions.DigitCount)
            throw new InvalidDataException("File select requires ten digit cells.");
        if (document.SlotLetters is null || document.SlotLetters.Count != SaveSlots.All.Count)
            throw new InvalidDataException("File select requires one slot-letter cell for each save slot.");
        if ((uint)document.ObjectPalette > SpritePart.MaximumPalette)
            throw new InvalidDataException("File-select object palette must be 0..7.");

        var pages = FileSelectPresentationFormat.Pages.ToDictionary(page => page,
            page => CompilePage(document, FileSelectParts.PageName(page)));
        BackgroundTile[] background = CompilePage(document, FileSelectPresentationFormat.BackgroundPageName);
        var patches = new Dictionary<FileSelectPatch, FileSelectCompiledPatch>();
        foreach (FileSelectPatch kind in FileSelectPresentationFormat.Patches)
        {
            string name = FileSelectParts.PatchName(kind);
            FileSelectPatchDocument patch = document.Patches[name] ??
                throw new InvalidDataException($"File-select patch {name} is null.");
            if (patch.Cells is null || patch.Cells.Length == 0)
                throw new InvalidDataException($"File-select patch {name} is empty.");
            var claimed = new HashSet<Position16<CharacterCells>>();
            var compiled = new FileSelectCompiledPatchCell[patch.Cells.Length];
            for (int index = 0; index < compiled.Length; index++)
            {
                FileSelectPatchCellDocument cell = patch.Cells[index] ??
                    throw new InvalidDataException($"File-select patch {name} cell {index} is null.");
                if (cell.X < 0 || cell.Y < 0 ||
                    !claimed.Add(cell.Offset))
                    throw new InvalidDataException(
                        $"File-select patch {name} contains an invalid or duplicate coordinate.");
                compiled[index] = new(cell.Offset - Position16<CharacterCells>.Zero,
                    CompileCell(cell.Cell, $"file-select patch {name} cell {index}"));
            }
            patches.Add(kind, new(compiled));
        }

        BackgroundTile[] digits = document.Digits.Select((cell, index) =>
            CompileCell(cell, $"file-select digit {index}")).ToArray();
        Dictionary<SaveSlot, BackgroundTile> letters = Keyed(SaveSlotKeys.Installed, SaveSlots.All, document.SlotLetters, "slot letters").ToDictionary(
            entry => entry.Key, entry => CompileCell(entry.Value, $"file-select slot letter {entry.Key}"));
        var borderSprites = FileSelectPresentationFormat.Borders.ToDictionary(border => border,
            border => CompileSprite(document, FileSelectParts.BorderSpriteName(border)));
        Dictionary<MenuMissileFrame, SpriteComposition> cursorSprites = MenuMissileAnimationDefinitions.Roll.ToDictionary(frame => frame, frame =>
            CompileSprite(document, MenuMissileFrames.Name(frame)));
        Dictionary<FileSelectHelmetFrame, SpriteComposition> helmetSprites = FileSelectHelmetAnimation.Turn.ToDictionary(frame => frame, frame =>
            CompileSprite(document, FileSelectParts.HelmetSpriteName(frame)));

        ValidatePatchPlacements(layout, patches);
        return new(new FileSelectPresentation(Placements(layout)), document.ObjectPalette, new(pages, background, patches),
            new(digits, letters), new(borderSprites, cursorSprites, helmetSprites),
            Convert.ToHexString(SHA256.HashData(layoutBytes.Concat(artworkBytes).ToArray())));
    }

    /// <summary>
    /// Reads and validates the installed layout document alone: the slot fields, anchors and durations the game places its
    /// actors by (#1616, #1638).
    /// </summary>
    /// <param name="source">Readable layout JSON stream, consumed to the end and left open.</param>
    /// <exception cref="InvalidDataException">The JSON, schema version, required names, anchors or durations are invalid.</exception>
    public static FileSelectPresentation ReadLayout(Stream source) =>
        new(Placements(ReadLayoutDocument(ReadAll(source))));

    /// <summary>The whole of <paramref name="source"/>, from its current position.</summary>
    private static byte[] ReadAll(Stream source)
    {
        using var copy = new MemoryStream();
        source.CopyTo(copy);
        return copy.ToArray();
    }

    /// <summary>Parses and validates the layout document in <paramref name="bytes"/>.</summary>
    /// <exception cref="InvalidDataException">The JSON, schema version, required names, anchors or durations are invalid.</exception>
    private static FileSelectLayoutDocument ReadLayoutDocument(byte[] bytes)
    {
        FileSelectLayoutDocument document;
        try
        {
            document = JsonAssetDocument.Read<FileSelectLayoutDocument>(bytes, ArtworkJson.Options);
        }
        catch (JsonException error)
        {
            throw new InvalidDataException("Invalid file-select presentation JSON.", error);
        }

        if (document.Version != FileSelectPresentationFormat.Version)
            throw new InvalidDataException(
                $"File-select presentation version must be {FileSelectPresentationFormat.Version}.");
        ValidateExactKeys(document.BorderAnchors,
            FileSelectPresentationFormat.Borders.Select(FileSelectPresentationFormat.BorderName), "file-select borders");
        ValidateExactKeys(document.DynamicAnchors,
            FileSelectPresentationFormat.Anchors.Select(FileSelectPresentationFormat.AnchorName),
            "file-select dynamic anchors");
        if (document.MainSlots is null || document.MainSlots.Count != SaveSlots.All.Count ||
            document.DataSlots is null || document.DataSlots.Count != SaveSlots.All.Count)
            throw new InvalidDataException("File select requires three main and three data slot layouts.");
        ValidatePoints(document.MainCursorAnchors?.Values.ToArray(), FileSelectItemRows.MainWithData.Count, "main cursor");
        ValidatePoints(document.DataCursorAnchors?.Values.ToArray(), FileSelectItemRows.Data.Count, "data cursor");
        ValidatePoints(document.ConfirmationCursorAnchors?.Values.ToArray(), FileSelectItemRows.Confirmation.Count, "confirmation cursor");
        ValidatePoints(document.HelmetAnchors?.Values.ToArray(), SaveSlots.All.Count, "helmet");
        foreach (string name in FileSelectPresentationFormat.Borders.Select(FileSelectPresentationFormat.BorderName))
            ValidatePoint(document.BorderAnchors[name], $"{name} border");
        foreach (string name in FileSelectPresentationFormat.Anchors.Select(FileSelectPresentationFormat.AnchorName))
            ValidatePagePoint(document.DynamicAnchors[name], $"{name} dynamic anchor");
        if (document.CursorFrameDuration < 1 || document.HelmetFrameDuration < 1)
            throw new InvalidDataException("File-select actor durations must be at least one update.");
        foreach (FileSelectSlotFieldDocument slot in document.MainSlots.Values.Concat(document.DataSlots.Values))
            ValidateSlot(slot);
        return document;
    }

    /// <summary>Serializes an authored layout document to the output.</summary>
    /// <param name="output">Writable stream receiving UTF-8 JSON at its current position; left open.</param>
    /// <param name="document">Authored layout to serialize; its collections are not modified.</param>
    public static void Write(Stream output, FileSelectLayoutDocument document) =>
        output.Write(JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.AssetExtractionJson.Info<global::SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork.FileSelectLayoutDocument>(ArtworkJson.Options)));

    /// <summary>Serializes an authored artwork document to the output.</summary>
    /// <param name="output">Writable stream receiving UTF-8 JSON at its current position; left open.</param>
    /// <param name="document">Authored artwork to serialize; its collections are not modified.</param>
    public static void WriteArtwork(Stream output, FileSelectArtworkDocument document) =>
        output.Write(JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.AssetExtractionJson.Info<global::SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork.FileSelectArtworkDocument>(ArtworkJson.Options)));

    /// <summary>Rejects authored field patches or time digits that would escape the page.</summary>
    private static void ValidatePatchPlacements(
        FileSelectLayoutDocument document,
        Dictionary<FileSelectPatch, FileSelectCompiledPatch> patches)
    {
        foreach (FileSelectSlotFieldDocument slot in document.MainSlots.Values.Concat(document.DataSlots.Values))
        {
            ValidatePatch(slot.EnergyAnchor, patches[FileSelectPatch.Energy]);
            ValidatePatch(slot.NoDataAnchor, patches[FileSelectPatch.NoData]);
            const int glyph = FileSelectFieldDefinitions.GlyphWidthPixels;
            ValidatePatch(slot.TimeValueAnchor + new Offset16<PlanePixels>(FileSelectFieldDefinitions.ColonColumn * glyph, 0),
                patches[FileSelectPatch.TimeColon]);
            if (slot.TimeValueAnchor.X + TimeGlyphs * glyph > FileSelectPresentationFormat.PageWidthPixels)
                throw new InvalidDataException("File-select time field escapes its page.");
        }

        static void ValidatePatch(Position16<PlanePixels> anchor, FileSelectCompiledPatch patch)
        {
            for (int index = 0; index < patch.Count; index++)
            {
                Position16<PlanePixels> placed = anchor + patch.Cell(index).Offset.PixelOffset<PlanePixels>();
                if (placed.X >= FileSelectPresentationFormat.PageWidthPixels ||
                    placed.Y >= FileSelectPresentationFormat.PageHeightPixels)
                    throw new InvalidDataException("File-select patch placement escapes its page.");
            }
        }
    }
    /// <summary>Compiles the 1024-cell page the document names <paramref name="name"/>.</summary>
    private static BackgroundTile[] CompilePage(FileSelectArtworkDocument document, string name)
    {
        MapPresentationCell[] cells = document.Pages[name];
        if (cells is null || cells.Length != FileSelectPresentationFormat.CellCount)
            throw new InvalidDataException($"File-select page {name} requires 1024 cells.");
        return CompileCells(cells, $"file-select page {name}");
    }

    /// <summary>Compiles the sprite the document names <paramref name="name"/>.</summary>
    private static SpriteComposition CompileSprite(FileSelectArtworkDocument document, string name) =>
        MenuSpriteCompiler.Compile(document.Sprites[name], $"file-select {name}");

    /// <summary>Compiles each authored cell of <paramref name="owner"/> to the tile it places.</summary>
    private static BackgroundTile[] CompileCells(MapPresentationCell[] cells, string owner)
    {
        var tiles = new BackgroundTile[cells.Length];
        for (int index = 0; index < tiles.Length; index++)
            tiles[index] = CompileCell(cells[index], $"{owner} cell {index}");
        return tiles;
    }

    /// <summary>Validates an authored cell's tile coordinates and palette and places its tile.</summary>
    private static BackgroundTile CompileCell(MapPresentationCell cell, string owner) =>
        cell.Placement(FileSelectPresentationFormat.CharacterColumns, FileSelectPresentationFormat.CharacterRows, owner);

    /// <summary>Requires every save-slot field anchor to remain within a menu page.</summary>
    private static void ValidateSlot([NotNull] FileSelectSlotFieldDocument? slot)
    {
        if (slot is null)
            throw new InvalidDataException("File-select slot layout is null.");
        ValidatePagePoint(slot.EnergyAnchor, "slot energy");
        ValidatePagePoint(slot.HealthAnchor, "slot health");
        ValidatePagePoint(slot.NoDataAnchor, "slot no-data");
        ValidatePagePoint(slot.TimeValueAnchor, "slot time");
    }

    /// <summary>Requires an exact number of valid OAM pixel anchors for a menu layout.</summary>
    private static void ValidatePoints(Offset16<ScreenPixels>[]? points, int count, string owner)
    {
        if (points is null || points.Length != count)
            throw new InvalidDataException($"File-select {owner} requires {count} points.");
        foreach (Offset16<ScreenPixels> point in points)
            ValidatePoint(point, owner);
    }

    /// <summary>Restricts a sprite anchor to the sprite plane: X 0..511 and Y 0..255.</summary>
    private static void ValidatePoint(Offset16<ScreenPixels> point, string owner)
    {
        if (point.X < 0 || point.X > SpritePart.PlaneWidth - 1 ||
            (uint)point.Y > byte.MaxValue)
            throw new InvalidDataException(
                $"File-select {owner} requires X=0..511 and Y=0..255.");
    }

    /// <summary>The glyphs of a slot's HH:MM time: two hour digits, the colon and two minute digits.</summary>
    private const int TimeGlyphs = 5;

    /// <summary>Restricts a dynamic field anchor to a pixel of the page.</summary>
    private static void ValidatePagePoint(Position16<PlanePixels> point, string owner)
    {
        if (point.X >= FileSelectPresentationFormat.PageWidthPixels || point.Y >= FileSelectPresentationFormat.PageHeightPixels)
            throw new InvalidDataException(
                $"File-select {owner} requires a pixel inside the {FileSelectPresentationFormat.PageWidthPixels}x{FileSelectPresentationFormat.PageHeightPixels} page.");
    }

    /// <summary>Requires the authored dictionary to contain precisely the schema's named entries.</summary>
    private static void ValidateExactKeys<T>(Dictionary<string, T>? values,
        IEnumerable<string> expected, string owner)
    {
        int count = expected.Count();
        if (values is null || values.Count != count)
            throw new InvalidDataException($"{owner} requires exactly {count} entries.");
        foreach (string name in expected)
            if (!values.ContainsKey(name))
                throw new InvalidDataException($"{owner} is missing {name}.");
    }

    /// <summary>The compiled foreground menu pages, the common background page and the slot-field patches.</summary>
    /// <param name="Foreground">Each foreground page's tiles.</param>
    /// <param name="Background">The common BG2 background's tiles.</param>
    /// <param name="Patches">Each slot-field patch.</param>
    private sealed partial record FileSelectPages(Dictionary<FileSelectPage, BackgroundTile[]> Foreground, BackgroundTile[] Background,
        Dictionary<FileSelectPatch, FileSelectCompiledPatch> Patches);

    /// <summary>The compiled digit and slot-letter glyphs.</summary>
    /// <param name="Digits">The ten digit glyphs.</param>
    /// <param name="SlotLetters">The three slot-letter glyphs.</param>
    private sealed partial record FileSelectGlyphs(BackgroundTile[] Digits, IReadOnlyDictionary<SaveSlot, BackgroundTile> SlotLetters);

    /// <summary>The compiled bordered headings, cursor frames and helmet frames.</summary>
    /// <param name="Borders">Each bordered heading's composition.</param>
    /// <param name="Cursors">The missile cursor's composition of each of its pictures.</param>
    /// <param name="Helmets">The helmet's composition of each of its pictures.</param>
    private sealed partial record FileSelectSprites(
        Dictionary<FileSelectBorder, SpriteComposition> Borders,
        Dictionary<MenuMissileFrame, SpriteComposition> Cursors,
        Dictionary<FileSelectHelmetFrame, SpriteComposition> Helmets);
}
