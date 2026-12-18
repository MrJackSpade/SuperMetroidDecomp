using Engine.Content;
using Godot;

namespace Engine.World;

/// <summary>
/// The pictures of a room's tiles packed into a few large textures, so that the room is drawn in a few draw calls
/// rather than one for each tile: every picture the room shows, as each tile shows it, and the part of it drawn in front
/// of the room's things. Each page is one texture as a picture of the game is (<see cref="ContentLibrary.LoadTexture"/>):
/// the pictures, the maps of how their surfaces face, and their maps of regions, laid out alike. A picture is packed the
/// first time it is asked for; a room packs what it will show as it is loaded, and a picture asked for later (a block
/// as it breaks) is packed then, its page sent to the graphics card again once, before the next frame is drawn.
/// </summary>
/// <remarks>
/// Each picture lies in a cell of its own, with a border of one pixel of its own edge pixels around it, so that a
/// tile drawn at a place between pixels never reads its neighbour's. Whatever reads past a picture's edge on purpose
/// finds where its cell lies (<see cref="Cell"/>, <see cref="Inset"/>) rather than reading the border.
/// </remarks>
public sealed class TileAtlas
{
    /// <summary>The pixels across a page, and down it.</summary>
    private const int PageSize = 512;

    /// <summary>The pixels of border about each picture.</summary>
    public const int Inset = 1;

    private readonly ContentLibrary _content;
    private readonly int _pictureSize;
    private readonly int _cellsAcross;
    private readonly List<Page> _pages = [];
    private readonly Dictionary<string, (Page Page, Rect2 Region)> _placed = new(StringComparer.Ordinal);
    private bool _sending;

    /// <summary>An atlas of pictures <paramref name="pictureSize"/> pixels square, read from <paramref name="content"/>.</summary>
    public TileAtlas(ContentLibrary content, int pictureSize)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pictureSize);
        _content = content;
        _pictureSize = pictureSize;
        Cell = pictureSize + 2 * Inset;
        _cellsAcross = PageSize / Cell;
        if (_cellsAcross == 0)
            throw new ArgumentOutOfRangeException(nameof(pictureSize), $"Pictures {pictureSize} pixels square do not fit a page of {PageSize}.");
    }

    /// <summary>The pixels across each picture's cell, its border included: the cells lie in a grid of them from each page's corner.</summary>
    public int Cell { get; }

    /// <summary>
    /// The page the picture at <paramref name="path"/> lies on, as a texture to draw with, and the part of it the
    /// picture is; packed now if it never was.
    /// </summary>
    /// <exception cref="ContentException">The picture is not the atlas's size.</exception>
    public (Texture2D Page, Rect2 Region) Get(string path)
    {
        if (_placed.TryGetValue(path, out (Page Page, Rect2 Region) known))
            return (known.Page.Texture, known.Region);
        ContentLibrary.PictureSurfaces surfaces = _content.TileSurfaces(path);
        if (surfaces.Picture.GetWidth() != _pictureSize || surfaces.Picture.GetHeight() != _pictureSize)
            throw new ContentException(path, $"is {surfaces.Picture.GetWidth()} by {surfaces.Picture.GetHeight()}, not a tile's {_pictureSize} square.");

        if (_pages.Count == 0 || _pages[^1].Used == _cellsAcross * _cellsAcross)
            _pages.Add(new Page());
        Page page = _pages[^1];
        int cell = page.Used++;
        var at = new Vector2I(cell % _cellsAcross * Cell, cell / _cellsAcross * Cell);
        Put(page.Picture, surfaces.Picture, at);
        Put(page.Surface, surfaces.Surface, at);
        if (surfaces.Regions is { } regions)
            Put(page.Regions, regions, at);
        page.Changed = true;
        Send();

        var region = new Rect2(at.X + Inset, at.Y + Inset, _pictureSize, _pictureSize);
        _placed[path] = (page, region);
        return (page.Texture, region);
    }

    /// <summary>Packs every picture of <paramref name="paths"/> not yet packed.</summary>
    public void Pack(IEnumerable<string> paths)
    {
        ArgumentNullException.ThrowIfNull(paths);
        foreach (string path in paths)
            Get(path);
    }

    /// <summary>
    /// Puts <paramref name="picture"/>, four bytes a pixel as every picture of a tile is read
    /// (<see cref="ContentLibrary.TileSurfaces"/>), on <paramref name="page"/> at <paramref name="at"/>, its cell's border
    /// its own edge pixels.
    /// </summary>
    private void Put(Image page, Image picture, Vector2I at)
    {
        int size = _pictureSize, last = size - 1;
        var inside = new Vector2I(at.X + Inset, at.Y + Inset);
        page.BlitRect(picture, new Rect2I(0, 0, size, size), inside);
        page.BlitRect(picture, new Rect2I(0, 0, size, 1), new Vector2I(inside.X, at.Y));
        page.BlitRect(picture, new Rect2I(0, last, size, 1), new Vector2I(inside.X, inside.Y + size));
        page.BlitRect(picture, new Rect2I(0, 0, 1, size), new Vector2I(at.X, inside.Y));
        page.BlitRect(picture, new Rect2I(last, 0, 1, size), new Vector2I(inside.X + size, inside.Y));
        page.SetPixel(at.X, at.Y, picture.GetPixel(0, 0));
        page.SetPixel(inside.X + size, at.Y, picture.GetPixel(last, 0));
        page.SetPixel(at.X, inside.Y + size, picture.GetPixel(0, last));
        page.SetPixel(inside.X + size, inside.Y + size, picture.GetPixel(last, last));
    }

    /// <summary>Has the pages changed since they were last sent sent to the graphics card before the next frame is drawn, once.</summary>
    private void Send()
    {
        if (_sending)
            return;
        _sending = true;
        RenderingServer.FramePreDraw += SendChanged;
    }

    /// <summary>Sends every page changed since it was last sent to the graphics card.</summary>
    private void SendChanged()
    {
        RenderingServer.FramePreDraw -= SendChanged;
        _sending = false;
        foreach (Page page in _pages)
        {
            if (!page.Changed)
                continue;
            page.Changed = false;
            page.PictureTexture.Update(page.Picture);
            page.SurfaceTexture.Update(page.Surface);
            page.RegionsTexture.Update(page.Regions);
        }
    }

    /// <summary>One page: its three images, the textures made of them, and how many of its cells are taken.</summary>
    private sealed class Page
    {
        public Page()
        {
            Picture = Image.CreateEmpty(PageSize, PageSize, false, Image.Format.Rgba8);
            Surface = Image.CreateEmpty(PageSize, PageSize, false, Image.Format.Rgba8);
            Regions = Image.CreateEmpty(PageSize, PageSize, false, Image.Format.Rgba8);
            // A picture without a map of regions lies all in the first, which a map shows as white.
            Regions.Fill(Colors.White);
            PictureTexture = ImageTexture.CreateFromImage(Picture);
            SurfaceTexture = ImageTexture.CreateFromImage(Surface);
            RegionsTexture = ImageTexture.CreateFromImage(Regions);
            Texture = new CanvasTexture
            {
                DiffuseTexture = PictureTexture,
                NormalTexture = SurfaceTexture,
                SpecularTexture = RegionsTexture,
                SpecularColor = Colors.Black,
            };
        }

        public Image Picture { get; }

        public Image Surface { get; }

        public Image Regions { get; }

        public ImageTexture PictureTexture { get; }

        public ImageTexture SurfaceTexture { get; }

        public ImageTexture RegionsTexture { get; }

        public CanvasTexture Texture { get; }

        public int Used { get; set; }

        public bool Changed { get; set; }
    }
}
