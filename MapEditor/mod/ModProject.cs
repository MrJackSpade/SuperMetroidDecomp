using System.Collections.Immutable;
using System.IO.Compression;
using Engine.Content;
using Engine.Core;
using Engine.Json;
using Engine.Values;
using Engine.World;
using Godot;

namespace MapEditor;

/// <summary>
/// All a mod being made has otherwise than it was opened: each room, layout and area's map that was changed or made, whole, and the
/// tiles it draws; its own text files that were changed or made; the pictures of its own it was given since, as a backdrop's PNG, by their
/// paths; and the files of its own that are deleted. It is one value that is never
/// changed in place, so that undoing is going back to the one before.
/// </summary>
internal sealed record ModState(
    ImmutableDictionary<string, JsonObject> Rooms, ImmutableDictionary<string, RoomLayout> Layouts, ImmutableDictionary<string, JsonObject> Areas,
    ImmutableDictionary<string, CustomTile> Tiles, ImmutableDictionary<string, string> Texts, ImmutableHashSet<string> Gone, ImmutableDictionary<string, byte[]> Pictures)
{
    /// <summary>A mod with nothing in it.</summary>
    public static ModState Nothing { get; } = new(ImmutableDictionary<string, JsonObject>.Empty, ImmutableDictionary<string, RoomLayout>.Empty,
        ImmutableDictionary<string, JsonObject>.Empty, ImmutableDictionary<string, CustomTile>.Empty, ImmutableDictionary<string, string>.Empty, ImmutableHashSet<string>.Empty,
        ImmutableDictionary<string, byte[]>.Empty);
}

/// <summary>
/// The mod being made: what it changes (<see cref="State"/>), laid over what it was opened with and the game's own files beneath, and
/// every change made to it, each of which can be undone. It is opened from a zip and saved to one, in the form the game installs a mod in.
/// </summary>
internal sealed class ModProject
{
    /// <summary>The most changes kept to be undone.</summary>
    private const int MostUndone = 200;

    /// <summary>The folder the mod's files as it was opened are kept in while it is worked on.</summary>
    private readonly string _folder;

    /// <summary>The changes before this one, the last the latest, and those undone.</summary>
    private readonly List<ModState> _past = [], _undone = [];

    /// <summary>The rooms and maps read from files so far, whole, by their paths.</summary>
    private readonly Dictionary<string, JsonObject> _read = new(StringComparer.Ordinal);

    /// <summary>The layouts read from files so far.</summary>
    private readonly Dictionary<string, RoomLayout> _layouts = new(StringComparer.Ordinal);

    /// <summary>The rooms the mod was opened with and the game's, by their files.</summary>
    private IReadOnlyList<string> _rooms = [];

    /// <summary>The areas the mod was opened with and the game's.</summary>
    private IReadOnlyList<string> _areas = [];

    /// <summary>What of the state is laid over the files beside the mod as it was opened (<see cref="LayMade"/>).</summary>
    private (ImmutableDictionary<string, string> Texts, ImmutableDictionary<string, CustomTile>? Tiles, ImmutableDictionary<string, byte[]> Pictures) _made =
        (ImmutableDictionary<string, string>.Empty, null, ImmutableDictionary<string, byte[]>.Empty);

    /// <summary>What glows in the game's rooms, read as a room's glow is first needed.</summary>
    private readonly Lazy<GlowPictures> _glows;

    /// <summary>The state as it was last saved or opened.</summary>
    private ModState _saved = ModState.Nothing;

    /// <summary>What the mod says of itself, as last saved or opened.</summary>
    private string _savedManifest = "";

    /// <summary>A mod with nothing in it yet.</summary>
    /// <param name="definition">The game.</param>
    /// <param name="folder">The folder it is worked on in, which is its alone.</param>
    /// <param name="content">The game's files with nothing laid over them, the project's own to lay the mod over.</param>
    public ModProject(GameDefinition definition, string folder, ContentLibrary content)
    {
        _folder = folder;
        Definition = definition;
        Content = content;
        Game = Content.WithNothingLaid();
        _gameRooms = [.. Game.Rooms];
        _glows = new(() => new GlowPictures(Game));
        _usual = new(() => new UsualSettings(this));
        Begin(null);
    }

    /// <summary>The game's own rooms.</summary>
    private readonly HashSet<string> _gameRooms;

    /// <summary>The game the mod is of.</summary>
    public GameDefinition Definition { get; }

    /// <summary>The game's own files.</summary>
    public ContentLibrary Game { get; }

    /// <summary>The game's files with the mod as it was opened laid over them.</summary>
    public ContentLibrary Content { get; }

    /// <summary>What the mod changes.</summary>
    public ModState State { get; private set; } = ModState.Nothing;

    /// <summary>What the mod says of itself.</summary>
    public ModManifestData Manifest { get; private set; } = new();

    /// <summary>The zip it was opened from or last saved to; null for one never saved.</summary>
    public string? File { get; private set; }

    /// <summary>Told that anything of the mod has changed.</summary>
    public event Action? Changed;

    /// <summary>What a new thing is told as it is put in a room.</summary>
    public UsualSettings Usual => _usual.Value;

    /// <summary>What <see cref="Usual"/> gives, read as the first thing is put in a room.</summary>
    private readonly Lazy<UsualSettings> _usual;

    /// <summary>What each setting of a thing takes, by the setting's name.</summary>
    public Func<string, IReadOnlyDictionary<string, SettingForm>> FormsOf { get; set; } = static _ => new Dictionary<string, SettingForm>();

    /// <summary>Whether it has changed since it was last saved.</summary>
    public bool IsUnsaved => State != _saved || Manifest.Serialize() != _savedManifest;

    /// <summary>Whether there is a change to undo, and one undone to do again.</summary>
    public (bool Undo, bool Redo) Can => (_past.Count > 0, _undone.Count > 0);

    /// <summary>Begins a new mod, or opens the one in a zip.</summary>
    /// <param name="zip">The mod's zip; null for a new one.</param>
    /// <exception cref="InvalidDataException">It is no mod's.</exception>
    public void Begin(string? zip)
    {
        string opening = _folder + ".opening";
        if (Directory.Exists(opening))
            Directory.Delete(opening, recursive: true);
        Directory.CreateDirectory(opening);
        ModManifestData manifest = new() { Id = "my_rooms", Name = Words.Of("new_mod_name"), Tags = ["rooms"] };
        var tiles = ImmutableDictionary<string, CustomTile>.Empty;
        if (zip is not null)
        {
            using (ZipArchive archive = ZipFile.OpenRead(zip))
                InstalledMods.Unpack(archive, opening);
            manifest = InstalledMods.ManifestOf(System.IO.File.ReadAllText(Path.Combine(opening, InstalledMods.ManifestFile)));
            tiles = TilesIn(opening).ToImmutableDictionary(tile => tile.Path, StringComparer.Ordinal);
        }

        // The mod open is put away only once the other is known to be one.
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
        Directory.Move(opening, _folder);
        Content.LayOver([]);
        Content.LayOver([_folder]);
        _rooms = Content.Rooms;
        _areas = Content.DataNamesIn("areas");
        _made = (ImmutableDictionary<string, string>.Empty, null, ImmutableDictionary<string, byte[]>.Empty);
        _past.Clear();
        _undone.Clear();
        _read.Clear();
        _layouts.Clear();
        (File, Manifest, State) = (zip, manifest, ModState.Nothing with { Tiles = tiles });
        (_saved, _savedManifest) = (State, Manifest.Serialize());
        Changed?.Invoke();
    }

    /// <summary>Makes a change, which undoing takes back whole.</summary>
    /// <param name="change">Makes the new state of the one now.</param>
    /// <param name="joins">Whether it goes on with the change before it, as each tile of one stroke of a brush does.</param>
    public void Edit(Func<ModState, ModState> change, bool joins = false)
    {
        ModState made = change(State);
        if (made == State)
            return;
        if (!joins)
        {
            _past.Add(State);
            if (_past.Count > MostUndone)
                _past.RemoveAt(0);
        }

        _undone.Clear();
        State = made;
        Changed?.Invoke();
    }

    /// <summary>Takes back the last change.</summary>
    public void Undo() => Step(_past, _undone);

    /// <summary>Makes again the change last taken back.</summary>
    public void Redo() => Step(_undone, _past);

    /// <summary>Goes to the last state of one list, the one now being put at the end of the other.</summary>
    private void Step(List<ModState> from, List<ModState> to)
    {
        if (from.Count == 0)
            return;
        to.Add(State);
        State = from[^1];
        from.RemoveAt(from.Count - 1);
        Changed?.Invoke();
    }

    /// <summary>Changes what the mod says of itself.</summary>
    public void Describe(Action<ModManifestData> change)
    {
        change(Manifest);
        Changed?.Invoke();
    }

    /// <summary>Every room there is, the game's and the mod's, by its file, in order.</summary>
    public IReadOnlyList<string> Rooms => [.. _rooms.Union(State.Rooms.Keys).Except(State.Gone).Order(StringComparer.Ordinal)];

    /// <summary>Every area there is, the game's and the mod's, in order.</summary>
    public IReadOnlyList<string> Areas => [.. _areas.Union(State.Areas.Keys.Select(path => Path.GetFileNameWithoutExtension(path))).Where(area => !State.Gone.Contains(AreaMap.FileOf(area))).Order(StringComparer.Ordinal)];

    /// <summary>What the mod as it was opened has at a path; null where it had no file there.</summary>
    public string? OpenedText(string path) => HasLaid(path) ? System.IO.File.ReadAllText(Path.Combine(_folder, path)) : null;

    /// <summary>The data files the mod as it was opened has straight in a folder, by their paths.</summary>
    public IEnumerable<string> OpenedIn(string folder) => Directory.Exists(Path.Combine(_folder, folder))
        ? Directory.EnumerateFiles(Path.Combine(_folder, folder), "*.json").Select(file => $"{folder}/{Path.GetFileName(file)}") : [];

    /// <summary>
    /// Lays what the mod has made since it was opened, its items and enemies with the tiles they are seen by, and the pictures of its own
    /// it was given, over the files the editor reads (<see cref="Content"/>), so that they are placed and seen as the game's are. It does
    /// nothing where they are laid as they are.
    /// </summary>
    public void LayMade()
    {
        var texts = State.Texts.Where(text => !text.Key.EndsWith(".luau", StringComparison.Ordinal)).ToImmutableDictionary(StringComparer.Ordinal);
        bool showsTiles = State.Tiles.Values.Any(tile => MadeThings.ShownBy(this, State, tile.Path).Any());
        if (texts.Count == _made.Texts.Count && texts.All(text => _made.Texts.GetValueOrDefault(text.Key) == text.Value) && ReferenceEquals(_made.Tiles, showsTiles ? State.Tiles : null)
            && ReferenceEquals(_made.Pictures, State.Pictures))
            return;
        _made = (texts, showsTiles ? State.Tiles : null, State.Pictures);
        var files = new SortedDictionary<string, byte[]>(StringComparer.Ordinal);
        foreach ((string path, string text) in State.Texts)
            files[path] = System.Text.Encoding.UTF8.GetBytes(text);
        if (showsTiles)
            PutTiles(files, []);
        PutPictures(files);
        Write(files, _folder + ".made");
        Content.LayOverChanged([_folder + ".made", _folder]);
    }

    /// <summary>The pictures the mod as it was opened names, by their paths.</summary>
    public IEnumerable<string> OpenedPictures => HasLaid(PictureNames.File)
        ? ((JsonObject?)((JsonObject)JsonValue.Parse(OpenedText(PictureNames.File)!))["pictures"])?.Members.Select(each => each.Key) ?? [] : [];

    /// <summary>Whether a room is the mod's own, which the game has none of.</summary>
    public bool IsNew(string room) => !_gameRooms.Contains(room);

    /// <summary>Whether the mod changes a room of the game's.</summary>
    public bool IsChanged(string room) => !IsNew(room) && (State.Rooms.ContainsKey(room) || HasLaid(room)
        || LayoutsOf(Room(room)).Any(layout => State.Layouts.ContainsKey(layout) || HasLaid(layout)));

    /// <summary>Whether the mod as it was opened holds a file.</summary>
    private bool HasLaid(string path) => System.IO.File.Exists(Path.Combine(_folder, path));

    /// <summary>A room's file as it is now.</summary>
    public JsonObject Room(string room) => State.Rooms.GetValueOrDefault(room) ?? Read(room);

    /// <summary>An area's map as it is now.</summary>
    public JsonObject Area(string path) => State.Areas.GetValueOrDefault(path) ?? Read(path);

    /// <summary>A layout as it is now.</summary>
    public RoomLayout Layout(string path)
    {
        if (State.Layouts.TryGetValue(path, out RoomLayout? changed))
            return changed;
        if (!_layouts.TryGetValue(path, out RoomLayout? read))
            _layouts[path] = read = RoomLayout.Read(TextOf(Content, path));
        return read;
    }

    /// <summary>The layouts a room is drawn with, that of each of its states and of its terrain, each once.</summary>
    public static IReadOnlyList<string> LayoutsOf(JsonObject room) =>
    [
        .. ((room["versions"] as JsonObject)?.Members.Select(state => (state.Value as JsonObject)?.Text("layout_file") ?? "") ?? [])
            .Concat(((room["things"] as JsonObject)?.Members ?? []).Select(thing => thing.Value as JsonObject).Where(thing => thing?.Text("kind") == "terrain").Select(thing => thing!.Text("layout_file")))
            .Where(path => path.Length > 0).Distinct(),
    ];

    /// <summary>What the game's own files give for a path, whole; null where they have none.</summary>
    public JsonObject? Beneath(string path) => _gameRooms.Contains(path) || Game.Own.TryGetData(path, out _) ? (JsonObject)JsonValue.Parse(TextOf(Game, path)) : null;

    /// <summary>A file read whole, once, what a mod takes away of its things left out.</summary>
    private JsonObject Read(string path)
    {
        if (_read.TryGetValue(path, out JsonObject? known))
            return known;
        var read = (JsonObject)JsonValue.Parse(TextOf(Content, path));
        if (read["things"] is JsonObject things)
            read = read.With("things", things.WithoutNulls());
        return _read[path] = read;
    }

    /// <summary>The text of a data file with all that is laid over it.</summary>
    private static string TextOf(ContentLibrary content, string path) => content.Read(path, static text => text);

    /// <summary>
    /// Every file of the mod as it is now, by its path in it: those it was opened with, and what is changed since, each data file saying
    /// only what it has otherwise than the game.
    /// </summary>
    public IReadOnlyDictionary<string, byte[]> Files()
    {
        var files = new SortedDictionary<string, byte[]>(StringComparer.Ordinal);
        CustomTile[] before = [.. TilesIn(_folder)];
        HashSet<string> ofTiles = [.. before.SelectMany(tile => tile.Pictures.SelectMany(picture => new[] { picture, FrontOf(picture) }).Append(tile.SaidBy))];
        foreach (string file in Directory.EnumerateFiles(_folder, "*", SearchOption.AllDirectories))
        {
            string path = Path.GetRelativePath(_folder, file).Replace('\\', '/');
            // A tile no longer in the mod goes from it with all of its pictures.
            if (!ofTiles.Contains(path) && !State.Gone.Contains(path))
                files[path] = System.IO.File.ReadAllBytes(file);
        }

        foreach ((string path, JsonObject room) in State.Rooms.Concat(State.Areas))
            Put(path, room + "\n");
        foreach ((string path, RoomLayout layout) in State.Layouts)
        {
            Put(path, layout.Write());
            foreach ((string glow, Image picture) in _glows.Value.For(path, layout, isNew: Beneath(path) is null))
                files[glow] = picture.SavePngToBuffer();
        }

        foreach ((string path, string text) in State.Texts)
            files[path] = System.Text.Encoding.UTF8.GetBytes(text);
        // The HUD's map of an area is a file of its own, with what the area's has.
        foreach (string path in files.Keys.Where(path => path.StartsWith("areas/", StringComparison.Ordinal) && path.EndsWith(".json", StringComparison.Ordinal)).ToArray())
            Put(AreaMap.HudFileOf(path), AreaMap.ForHud(this, path) + "\n");
        PutTiles(files, before);
        PutPictures(files);
        files[InstalledMods.ManifestFile] = System.Text.Encoding.UTF8.GetBytes(InstalledMods.Checked(Manifest).Serialize());
        return files;

        void Put(string path, string whole)
        {
            string text = Beneath(path) is { } beneath ? JsonLayers.Difference(whole, beneath.ToString()) : whole;
            if (text.Trim() == "{}")
                files.Remove(path);
            else
                files[path] = System.Text.Encoding.UTF8.GetBytes(text);
        }
    }

    /// <summary>The tiles a mod's folder says it draws.</summary>
    private static IEnumerable<CustomTile> TilesIn(string folder) => Directory.EnumerateFiles(folder, "*" + CustomTile.Ending, SearchOption.AllDirectories)
        .Select(said => CustomTile.Read(folder, Path.GetRelativePath(folder, said).Replace('\\', '/')));

    /// <summary>The part of a picture drawn in front, beside it.</summary>
    private static string FrontOf(string picture) => picture[..^".png".Length] + ContentLibrary.FrontEnding;

    /// <summary>Puts among a mod's files its tiles' pictures, what says each, and their names, by which the game turns them.</summary>
    /// <param name="files">The mod's files, which these are put among.</param>
    /// <param name="before">The tiles the mod was opened with.</param>
    private void PutTiles(SortedDictionary<string, byte[]> files, IReadOnlyList<CustomTile> before)
    {
        JsonObject list = files.TryGetValue(PictureNames.File, out byte[]? given) ? (JsonObject)JsonValue.Parse(System.Text.Encoding.UTF8.GetString(given)) : new JsonObject();
        JsonObject names = list["pictures"] as JsonObject ?? new JsonObject();
        foreach (string gone in before.SelectMany(tile => tile.Pictures))
            names = names.Without(gone).Without(FrontOf(gone));
        foreach (CustomTile tile in State.Tiles.Values.OrderBy(tile => tile.Path, StringComparer.Ordinal))
        {
            files[tile.SaidBy] = System.Text.Encoding.UTF8.GetBytes(tile.Said());
            for (int frame = 0; frame < tile.Frames.Length; frame++)
            {
                byte[] picture = tile.ImageOf(frame).SavePngToBuffer();
                foreach (string path in tile.InFront ? new[] { tile.PictureAt(frame), FrontOf(tile.PictureAt(frame)) } : [tile.PictureAt(frame)])
                {
                    files[path] = picture;
                    names = names.With(path, new JsonObject().Add("id", new JsonText(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(picture))[..16].ToLowerInvariant()))
                        .Add("turn", new JsonNumber(0)).Add("size", JsonEdit.List(Tile.Size, Tile.Size)));
                }
            }
        }

        if (names.Members.Count > 0)
            files[PictureNames.File] = System.Text.Encoding.UTF8.GetBytes(list.With("pictures", names) + "\n");
        else
            files.Remove(PictureNames.File);
    }

    /// <summary>Puts among a mod's files the pictures of its own it was given since it was opened, and their names, by which the game reads them.</summary>
    /// <param name="files">The mod's files, which these are put among.</param>
    private void PutPictures(SortedDictionary<string, byte[]> files)
    {
        if (State.Pictures.Count == 0)
            return;
        JsonObject list = files.TryGetValue(PictureNames.File, out byte[]? given) ? (JsonObject)JsonValue.Parse(System.Text.Encoding.UTF8.GetString(given)) : new JsonObject();
        JsonObject names = list["pictures"] as JsonObject ?? new JsonObject();
        foreach ((string path, byte[] picture) in State.Pictures.OrderBy(each => each.Key, StringComparer.Ordinal))
        {
            var image = new Image();
            if (image.LoadPngFromBuffer(picture) != Error.Ok)
                throw new InvalidDataException(Words.Of("not_a_png", path));
            files[path] = picture;
            names = names.With(path, new JsonObject().Add("id", new JsonText(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(picture))[..16].ToLowerInvariant()))
                .Add("turn", new JsonNumber(0)).Add("size", JsonEdit.List(image.GetWidth(), image.GetHeight())));
        }

        files[PictureNames.File] = System.Text.Encoding.UTF8.GetBytes(list.With("pictures", names) + "\n");
    }

    /// <summary>Writes the mod's files into a folder, in place of all it holds.</summary>
    public void WriteTo(string folder) => Write(Files(), folder);

    /// <summary>Writes files into a folder, in place of all it holds.</summary>
    private static void Write(IReadOnlyDictionary<string, byte[]> files, string folder)
    {
        if (Directory.Exists(folder))
            Directory.Delete(folder, recursive: true);
        Directory.CreateDirectory(folder);
        foreach ((string path, byte[] bytes) in files)
        {
            string file = Path.Combine(folder, path);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            System.IO.File.WriteAllBytes(file, bytes);
        }
    }

    /// <summary>
    /// What the game itself finds wrong with the mod: its files laid over the game's, the rooms joined into one world, and each room of the
    /// mod's built. Null where it plays.
    /// </summary>
    /// <param name="folder">A folder the mod is written to for it, which it is left in.</param>
    public string? WrongIn(string folder)
    {
        WriteTo(folder);
        ContentLibrary tried = Game.WithNothingLaid();
        try
        {
            tried.LayOver([folder]);
            WorldIndex.Of(Definition, tried);
            foreach (string room in Rooms.Where(room => IsNew(room) || IsChanged(room)))
            {
                Definition.CreateRoom(room, tried).Free();
                foreach (string layout in LayoutsOf(Room(room)))
                    TerrainLayout.Read(tried, layout);
                // A backdrop loads its picture only as its room is entered: one that is not there is found here, not then.
                if (Backdrops.WithoutPictures(this, tried, Room(room), LayoutsOf(Room(room)).Select(layout => TerrainLayout.Read(tried, layout).Graphics)).FirstOrDefault() is { Thing.Length: > 0 } without)
                    return Words.Of("backdrop_picture_missing", Words.Named(room), without.Picture);
            }

            return MadeThings.WrongIn(this, tried);
        }
        catch (ContentException wrong)
        {
            return wrong.Message;
        }
    }

    /// <summary>The ways into a room of the mod in a folder it was written to: its exits, and its places play may begin at.</summary>
    public IReadOnlyList<string> WaysInto(string room, string folder)
    {
        ContentLibrary tried = Game.WithNothingLaid();
        tried.LayOver([folder]);
        RoomOutline outline = Definition.OutlineOf(room, tried);
        return [.. outline.Exits.Select(exit => exit.Ref.Exit), .. outline.EntryPoints];
    }

    /// <summary>Saves the mod as a zip the game installs.</summary>
    /// <param name="zip">Where it is saved, in place of any file there.</param>
    public void SaveTo(string zip)
    {
        IReadOnlyDictionary<string, byte[]> files = Files();
        string writing = zip + ".writing";
        using (ZipArchive archive = new(System.IO.File.Create(writing), ZipArchiveMode.Create))
        {
            foreach ((string path, byte[] bytes) in files)
            {
                using Stream into = archive.CreateEntry(path).Open();
                into.Write(bytes);
            }
        }

        System.IO.File.Move(writing, zip, overwrite: true);
        (File, _saved, _savedManifest) = (zip, State, Manifest.Serialize());
        Changed?.Invoke();
    }
}
