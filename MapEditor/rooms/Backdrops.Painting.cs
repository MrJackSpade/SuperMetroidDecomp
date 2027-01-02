using Engine.Content;
using Engine.Json;
using Godot;

namespace MapEditor;

/// <content>
/// Painting a backdrop tile by tile (#5965): the room's second layer is its backdrop, a picture of its own, and a tile painted on it is
/// the tile's picture laid into that picture at the tile's place. A picture of the game's is copied to one of the mod's own the first
/// time it is painted, which the backdrop is given.
/// </content>
internal static partial class Backdrops
{
    /// <summary>
    /// The mod with tiles' pictures laid into a backdrop's picture, each in place of the pixels under it, or those pixels cleared: where
    /// the backdrop lies in the room, and for one that repeats where it lies again.
    /// </summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="thing">The backdrop, by its name in the room.</param>
    /// <param name="lies">How it lies in the room.</param>
    /// <param name="graphics">The graphics the room is drawn with, which a picture named by its graphics is read in.</param>
    /// <param name="painted">Each place in the room, in pixels, and the picture laid there; null to clear as much as a tile.</param>
    /// <exception cref="InvalidDataException">The backdrop's picture is not there.</exception>
    public static ModState Painted(ModProject project, ModState state, string room, string thing, Behind lies, string graphics, IEnumerable<(Vector2I At, Image? Picture)> painted)
    {
        string picture = project.Room(room).ThingOf(thing)?.Text("picture").Replace(ContentLibrary.GraphicsPlaceholder, graphics, StringComparison.Ordinal) ?? "";
        Image image = PictureOf(project, state, picture);
        Vector2I size = image.GetSize();
        bool changed = false;
        foreach ((Vector2I place, Image? laid) in painted)
        {
            Vector2I at = place - lies.At;
            if (lies.Repeats)
                at = new Vector2I(((at.X % size.X) + size.X) % size.X, ((at.Y % size.Y) + size.Y) % size.Y);
            if (!new Rect2I(Vector2I.Zero, size).Intersects(new Rect2I(at, Tile.Size, Tile.Size)))
                continue;
            if (laid is null)
                image.FillRect(new Rect2I(at, Tile.Size, Tile.Size), Colors.Transparent);
            else
                image.BlitRect(laid, new Rect2I(Vector2I.Zero, laid.GetSize()), at);
            changed = true;
        }

        if (!changed)
            return state;
        byte[] bytes = image.SavePngToBuffer();
        if (state.Pictures.ContainsKey(picture))
            return state with { Pictures = state.Pictures.SetItem(picture, bytes) };
        HashSet<string> taken = [.. PicturesOf(project)];
        string name = JsonEdit.Free(NotAName().Replace(Path.GetFileNameWithoutExtension(picture).ToLowerInvariant(), "_").Trim('_') is { Length: > 0 } wanted ? wanted : "backdrop",
            each => taken.Contains(PathOf(project, each)));
        string own = PathOf(project, name);
        state = state with { Pictures = state.Pictures.SetItem(own, bytes) };
        return state.EditRoom(project, room, json => json.EditThing(thing, each => each.With("picture", new JsonText(own))));
    }

    /// <summary>The pixels of a square of a backdrop's picture, as much as the tiles given, where the backdrop lies in the room: what is copied of it.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="thing">The backdrop, by its name in the room.</param>
    /// <param name="lies">How it lies in the room.</param>
    /// <param name="graphics">The graphics the room is drawn with.</param>
    /// <param name="tiles">The tiles of the room the square is of.</param>
    public static Image Cut(ModProject project, string room, string thing, Behind lies, string graphics, Rect2I tiles)
    {
        string picture = project.Room(room).ThingOf(thing)?.Text("picture").Replace(ContentLibrary.GraphicsPlaceholder, graphics, StringComparison.Ordinal) ?? "";
        Image image = PictureOf(project, project.State, picture);
        Vector2I size = image.GetSize();
        Image cut = Image.CreateEmpty(tiles.Size.X * Tile.Size, tiles.Size.Y * Tile.Size, false, Image.Format.Rgba8);
        foreach (Vector2I place in Stamp.Places(new Rect2I(tiles.Position * Tile.Size, tiles.Size * Tile.Size)))
        {
            Vector2I at = place - lies.At;
            if (lies.Repeats)
                at = new Vector2I(((at.X % size.X) + size.X) % size.X, ((at.Y % size.Y) + size.Y) % size.Y);
            if (new Rect2I(Vector2I.Zero, size).HasPoint(at))
                cut.SetPixelv(place - tiles.Position * Tile.Size, image.GetPixelv(at));
        }

        return cut;
    }

    /// <summary>A backdrop's picture as its pixels: the mod's own as it is now, or the game's.</summary>
    /// <exception cref="InvalidDataException">The picture is not there.</exception>
    private static Image PictureOf(ModProject project, ModState state, string picture)
    {
        var image = new Image();
        if (state.Pictures.TryGetValue(picture, out byte[]? bytes))
        {
            if (image.LoadPngFromBuffer(bytes) != Error.Ok)
                throw new InvalidDataException(Words.Of("not_a_png", picture));
        }
        else if (project.Content.Has(picture))
            image = project.Content.ReadPicture(picture);
        else
            throw new InvalidDataException(Words.Of("backdrop_picture_missing", Words.Named(picture), picture));
        if (image.GetFormat() != Image.Format.Rgba8)
            image.Convert(Image.Format.Rgba8);
        return image;
    }
}
