using Engine.Content;
using Godot;

namespace MapEditor;

/// <summary>What each tile looks like, as the game shows it in a set of graphics, or as the mod draws it.</summary>
internal sealed class TilePictures(ModProject project)
{
    /// <summary>The game's pictures made so far, by the picture, its turn and the graphics.</summary>
    private readonly Dictionary<(string Picture, int Turn, string Graphics), Image> _images = [];

    /// <summary>The mod's own made so far, each good for as long as the tile is as it was.</summary>
    private readonly Dictionary<(string Picture, int Turn), (CustomTile Of, Image Image)> _own = [];

    /// <summary>The textures made so far of stamps, as the palette shows them.</summary>
    private readonly Dictionary<Image, ImageTexture> _textures = [];

    /// <summary>A tile's picture, turned as the tile is; null for one that shows nothing.</summary>
    /// <param name="tile">The tile.</param>
    /// <param name="graphics">The set of graphics it is seen in.</param>
    /// <param name="besides">Tiles drawn by another mod, which this one has not.</param>
    public Image? Of(Tile tile, string graphics, IEnumerable<CustomTile>? besides = null)
    {
        string picture = tile.Picture;
        if (picture.Length == 0)
            return null;
        if (project.State.Tiles.Values.Concat(besides ?? []).FirstOrDefault(own => own.Pictures.Contains(picture)) is { } made)
        {
            if (_own.TryGetValue((picture, tile.Turn), out var kept) && kept.Of == made)
                return kept.Image;
            Image drawn = made.ImageOf(made.Pictures.ToList().IndexOf(picture));
            PictureTurns.Turn(drawn, (PictureTurn)tile.Turn);
            _own[(picture, tile.Turn)] = (made, drawn);
            return drawn;
        }

        if (_images.TryGetValue((picture, tile.Turn, graphics), out Image? known))
            return known;
        ContentLibrary content = graphics.Length > 0 ? project.Content.DrawnWith(graphics) : project.Content;
        // A picture kept by the library is every reader's: what is turned is a copy.
        var image = (Image)content.TileSurfaces(picture).Picture.Duplicate();
        PictureTurns.Turn(image, (PictureTurn)tile.Turn);
        return _images[(picture, tile.Turn, graphics)] = image;
    }

    /// <summary>The pictures of a stamp's tiles together.</summary>
    /// <inheritdoc cref="Of(Tile, string, IEnumerable{CustomTile})"/>
    public Image Of(Stamp stamp, string graphics, IEnumerable<CustomTile>? besides = null)
    {
        Image whole = Image.CreateEmpty(stamp.Columns * Tile.Size, stamp.Rows * Tile.Size, false, Image.Format.Rgba8);
        foreach ((Vector2I at, Tile tile) in stamp.Tiles)
        {
            if (Of(tile, graphics, besides) is { } picture)
                whole.BlitRect(picture, new Rect2I(0, 0, Tile.Size, Tile.Size), at * Tile.Size);
        }

        return whole;
    }

    /// <summary>An image as a texture, made once.</summary>
    public ImageTexture TextureOf(Image image)
    {
        if (!_textures.TryGetValue(image, out ImageTexture? texture))
            _textures[image] = texture = ImageTexture.CreateFromImage(image);
        return texture;
    }

    /// <summary>Forgets every picture, as another mod is opened.</summary>
    public void Forget()
    {
        _images.Clear();
        _own.Clear();
        _textures.Clear();
    }
}
