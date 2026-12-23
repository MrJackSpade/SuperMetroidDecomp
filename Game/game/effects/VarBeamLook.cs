using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Game.Effects;

/// <summary>
/// The look of the VAR Beam's shots, Spazer with Plasma switched on together (#4624, the owner's design): black, their
/// brightest colours white, a palette of their own. A child of the shot's scene; it has each picture the shot shows
/// recoloured, each of its colours swapped for black or white, as every other change of a picture's colours is made
/// (<see cref="Engine.Ui.Recolouring"/>), and switches the shot's shine off, which would show the picture's own colours
/// over the look. <see cref="ShotsInDepth"/> leaves its shots' pictures to show, in this look, rather than drawing them
/// in depth, where black cannot show. Presentation alone; nothing of play reads it.
/// </summary>
/// <remarks>
/// It is one of the game's own looks (#5311), made through the room's looks as its shot is and driven by them as a mod's
/// look is, settling once a frame shown: a mod's look takes its place by <c>load_var_beam</c>, handed the shot as a look sees
/// it, and calls <c>draw_base()</c> to have it made too.
/// </remarks>
public partial class VarBeamLook : Node, Engine.Looks.IDrawnLook
{
    /// <summary>The name a look takes its place by, after <c>load_</c>.</summary>
    public const string LookName = "var_beam";

    /// <summary>The name its change of colours is kept under.</summary>
    private const string Source = "var_beam";

    /// <summary>How bright, in its brightest channel, a colour must be to be shown white.</summary>
    private const float Highlight = 0.8f;

    /// <summary>Each picture's colours swapped for black or white, worked out once a picture.</summary>
    private static readonly PerPicture<IReadOnlyList<ColourSwap>> SwapsByPicture = new();

    /// <summary>The picture last recoloured.</summary>
    private Texture2D? _recoloured;

    /// <summary>It is made through the looks of <paramref name="room"/> as <paramref name="shot"/>, its shot, is launched there: the game's own made, it joins them.</summary>
    /// <param name="shot">The shot whose scene it is in, handed to a look that would take its place.</param>
    /// <param name="room">The room the shot is launched in.</param>
    /// <exception cref="Rebirth.Scripting.ModCodeException">A look's code failed.</exception>
    internal void Launched(VarBeamShot shot, Engine.World.Room room) =>
        room.LoadLook(LookName, (Look: this, Shot: shot, Room: room), static of => new Engine.Looks.SeenShot(of.Shot), static of => of.Look.Join(of.Room));

    /// <summary>The room whose looks it has joined, as the game's own was made; none while it has joined none.</summary>
    private Engine.World.Room? _room;

    /// <summary>It joins the looks of <paramref name="room"/>, as the game's own is made.</summary>
    /// <param name="room">The room its shot was launched in.</param>
    private void Join(Engine.World.Room room)
    {
        _room = room;
        room.JoinLook(this);
    }

    /// <summary>It leaves the room's looks as it goes out of the room with its shot.</summary>
    public override void _ExitTree()
    {
        _room?.LeaveLook(this);
        _room = null;
    }

    /// <inheritdoc/>
    public int Rank => Engine.Looks.ILook.GamesOwn;

    /// <summary>It is shown whatever the display: the VAR Beam's shots are always black and white.</summary>
    public bool IsShown => true;

    /// <summary>It gives no function in the place of another's.</summary>
    /// <param name="name">The function's name, as a mod's look would give it.</param>
    public Engine.Looks.LookFunction? Gives(string name) => null;

    /// <summary>A frame is about to be shown: what it shows is settled after.</summary>
    /// <param name="frame">The frame about to be shown, not used.</param>
    public void DrawLook(in Engine.Looks.LookFrame frame)
    {
    }

    /// <summary>The shot's picture is recoloured, and its shine switched off, where they changed since the frame before.</summary>
    /// <param name="shown">Whether it is shown; where it is not, the picture is left as it stands.</param>
    public void SettleLook(bool shown)
    {
        // The shot's picture is made as the shot is launched, beside this node, and changes as its timeline plays.
        if (!shown || GetParent().GetNodeOrNull<ActorVisual>("Visual") is not { ShownPicture: { } picture } visual || ReferenceEquals(picture, _recoloured))
            return;
        if (_recoloured is null && GetParent().GetNodeOrNull<SurfaceEmission>("Shine") is { } shine)
            shine.Visible = false;
        _recoloured = picture;
        if (!SwapsByPicture.TryGetValue(picture, out IReadOnlyList<ColourSwap>? swaps))
            SwapsByPicture[picture] = swaps = SwapsOf(picture);
        visual.Recolour(Source, swaps);
    }

    /// <summary>Every colour <paramref name="shown"/> has, swapped for white if it is a highlight and for black if not.</summary>
    /// <param name="shown">The picture the shot shows; its wholly see-through pixels are passed over.</param>
    private static IReadOnlyList<ColourSwap> SwapsOf(Texture2D shown)
    {
        Image image = ContentLibrary.PixelsOf(shown);
        var colours = new HashSet<Color>();
        for (int y = 0; y < image.GetHeight(); y++)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                Color pixel = image.GetPixel(x, y);
                if (pixel.A > 0)
                    colours.Add(new Color(pixel.R, pixel.G, pixel.B));
            }
        }

        return [.. colours.Select(colour => new ColourSwap(colour, Math.Max(colour.R, Math.Max(colour.G, colour.B)) >= Highlight ? Colors.White : Colors.Black))];
    }
}
