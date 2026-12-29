using System.Text.RegularExpressions;
using Engine.Content;
using Engine.Json;
using Engine.World;
using Godot;

namespace MapEditor;

/// <summary>
/// The pictures behind rooms (#5839). A backdrop's picture is an image of its own, named by its path: any of the game's, or a PNG of
/// the mod's, whatever the room is drawn with. One a room names that is not there is wrong, and is told of, as the game would fail at it
/// as the room is entered.
/// </summary>
internal static partial class Backdrops
{
    /// <summary>The folder the game's backdrops are in, and a mod's own.</summary>
    public const string Folder = "backdrops";

    /// <summary>The kinds of thing that are a picture behind the room, by what a room's file calls each (<see cref="Backdrop"/>).</summary>
    private static readonly Dictionary<string, bool> Kinds = new(StringComparer.Ordinal);

    /// <summary>The game's own backdrop pictures, read the first time they are asked for.</summary>
    private static IReadOnlyList<string>? _games;

    /// <summary>Whether a thing of a room is a picture behind it: a backdrop, a sky's bands, a turning floor.</summary>
    /// <param name="project">The mod, whose game's kinds of thing are asked.</param>
    /// <param name="thing">The thing as its room's file says it.</param>
    public static bool IsBackdrop(ModProject project, JsonObject thing)
    {
        string kind = thing.Text("kind");
        if (kind.Length == 0)
            return false;
        if (Kinds.TryGetValue(kind, out bool known))
            return known;
        // A kind the game has not is no picture behind a room: the room it is in is wrong for that, and told of where it is built.
        if (project.Definition.AllPlacedKinds.FirstOrDefault(each => each.Name == kind) is not { } placed)
            return false;
        Node made = placed.Make();
        Kinds[kind] = known = made is Backdrop;
        made.Free();
        return known;
    }

    /// <summary>The pictures a backdrop may be given, the mod's own first, then the game's, each by its path, in order.</summary>
    /// <param name="project">The mod.</param>
    public static IReadOnlyList<string> PicturesOf(ModProject project)
    {
        // The list of the game's pictures is the assets' own, beside them, which no data file is read as.
        _games ??= [.. ((JsonObject)((JsonObject)JsonValue.Parse(System.IO.File.ReadAllText(Path.Combine(Game.DiskAssets.ProjectFolder, PictureNames.File))))["pictures"]!).Members
            .Select(each => each.Key).Where(IsPlainBackdrop).Order(StringComparer.Ordinal)];
        return [.. project.State.Pictures.Keys.Order(StringComparer.Ordinal), .. project.OpenedPictures.Where(IsPlainBackdrop).Except(project.State.Pictures.Keys), .. _games];
    }

    /// <summary>A backdrop picture's name to show: its folder, then its own name, in words.</summary>
    public static string Called(string picture)
    {
        string[] parts = picture.Split('/');
        return parts.Length >= 3 ? $"{Words.Named(parts[^2])} · {Words.Named(Path.GetFileNameWithoutExtension(parts[^1]))}" : picture;
    }

    /// <summary>
    /// Whether a path is a backdrop's picture itself, and not one the game makes of one beside it: the part drawn in front, its regions,
    /// its glow.
    /// </summary>
    private static bool IsPlainBackdrop(string path) => path.StartsWith(Folder + "/", StringComparison.Ordinal) && path.EndsWith(".png", StringComparison.Ordinal)
        && Path.GetFileName(path).Count(letter => letter == '.') == 1;

    /// <summary>
    /// The backdrops of a room whose pictures the files hold none of, each by its name in the room and the picture it names: as the game
    /// finds them as the room is entered, a picture named with its graphics left to the room in every graphics its versions are drawn with.
    /// </summary>
    /// <param name="project">The mod, whose game's kinds of thing are asked.</param>
    /// <param name="content">The files the pictures are looked for in.</param>
    /// <param name="file">The room's file.</param>
    /// <param name="graphics">The graphics each of its versions is drawn with.</param>
    public static IEnumerable<(string Thing, string Picture)> WithoutPictures(ModProject project, ContentLibrary content, JsonObject file, IEnumerable<string> graphics)
    {
        string[] drawnWith = [.. graphics.Distinct()];
        foreach ((string name, JsonValue value) in file.ThingsOf().Members)
        {
            if (value is not JsonObject thing || !IsBackdrop(project, thing) || thing.Text("picture") is not { Length: > 0 } picture)
                continue;
            bool goesByGraphics = picture.Contains(ContentLibrary.GraphicsPlaceholder, StringComparison.Ordinal);
            if (goesByGraphics ? drawnWith.Any(each => !Holds(content.DrawnWith(each), picture)) : !Holds(content, picture))
                yield return (name, picture);
        }
    }

    /// <summary>Whether files hold a picture.</summary>
    private static bool Holds(ContentLibrary content, string picture)
    {
        try
        {
            return content.Has(picture);
        }
        catch (ContentException)
        {
            // The room's graphics name no colouring the picture asks for: it is not there for them, which is what is asked.
            return false;
        }
    }

    /// <summary>
    /// The state with a PNG of the mod's own as a backdrop's picture: the picture kept among the mod's, under a name none of its pictures
    /// has, and the room's thing given it.
    /// </summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="thing">The backdrop's name in the room.</param>
    /// <param name="file">The PNG's file.</param>
    /// <exception cref="InvalidDataException">The file is no PNG.</exception>
    public static ModState WithOwnPicture(ModProject project, ModState state, string room, string thing, string file)
    {
        byte[] bytes = System.IO.File.ReadAllBytes(file);
        var image = new Image();
        if (image.LoadPngFromBuffer(bytes) != Error.Ok)
            throw new InvalidDataException(Words.Of("not_a_png", Path.GetFileName(file)));
        HashSet<string> taken = [.. PicturesOf(project)];
        string wanted = NotAName().Replace(Path.GetFileNameWithoutExtension(file).ToLowerInvariant(), "_").Trim('_');
        string name = JsonEdit.Free(wanted.Length > 0 ? wanted : "backdrop", each => taken.Contains(PathOf(project, each)));
        string picture = PathOf(project, name);
        state = state with { Pictures = state.Pictures.SetItem(picture, bytes) };
        return state.EditRoom(project, room, json => json.EditThing(thing, each => each.With("picture", new JsonText(picture))));
    }

    /// <summary>Where a backdrop picture of the mod's own of a name is.</summary>
    private static string PathOf(ModProject project, string name) => $"{Folder}/{project.Manifest.Id}/{name}.png";

    /// <summary>What is not a letter, a digit or an underscore, of which a picture's name has none.</summary>
    [GeneratedRegex("[^a-z0-9_]+")]
    private static partial Regex NotAName();
}
