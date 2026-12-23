using Engine.Actors.Components;
using Godot;

namespace Game.Effects;

/// <summary>
/// The Chainsaw's shot spinning like a thrown shuriken (#4621, the owner's ask; the Godot game's own look): it turns
/// the shot's picture about the picture's own middle, a whole turn every <see cref="TurnSeconds"/> seconds. A child of
/// the shot's scene; presentation alone, nothing of play reads it.
/// </summary>
/// <remarks>
/// It is one of the game's own looks (#5311), made through the room's looks as its shot is and driven by them as a mod's
/// look is: turned by the look clock and settled once a frame shown. A mod's look takes its place by
/// <c>load_chainsaw_spin</c>, handed the shot as a look sees it, and calls <c>draw_base()</c> to have it made too.
/// </remarks>
public partial class ChainsawSpin : Node, Engine.Looks.ISteppedLook, Engine.Looks.IDrawnLook
{
    /// <summary>The name a look takes its place by, after <c>load_</c>.</summary>
    public const string LookName = "chainsaw_spin";

    /// <summary>How long one whole turn takes, in seconds.</summary>
    private const float TurnSeconds = 0.25f;

    /// <summary>How far the picture is to be turned now, in radians, less than one whole turn.</summary>
    private float _turned;

    /// <summary>How far the picture was last turned; none before it is first turned.</summary>
    private float? _turnedShown;

    /// <summary>It is made through the looks of <paramref name="room"/> as <paramref name="shot"/>, its shot, is launched there: the game's own made, it joins them.</summary>
    /// <param name="shot">The shot whose scene it is in, handed to a look that would take its place.</param>
    /// <param name="room">The room the shot is launched in.</param>
    /// <exception cref="Rebirth.Scripting.ModCodeException">A look's code failed.</exception>
    internal void Launched(ChainsawShot shot, Engine.World.Room room) =>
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

    /// <summary>It is shown whatever the display.</summary>
    public bool IsShown => true;

    /// <summary>It gives no function in the place of another's.</summary>
    /// <param name="name">The function's name, as a mod's look would give it.</param>
    public Engine.Looks.LookFunction? Gives(string name) => null;

    /// <summary>An update of the look clock: the shot turns on by it.</summary>
    /// <param name="terrain">The room's terrain, not used.</param>
    public void Step(Engine.World.Terrain terrain) =>
        _turned = Mathf.Wrap(_turned + Engine.Core.GameSession.LookClockStep * Mathf.Tau / TurnSeconds, 0f, Mathf.Tau);

    /// <summary>A frame is about to be shown: what it shows is settled after.</summary>
    /// <param name="frame">The frame about to be shown, not used.</param>
    public void DrawLook(in Engine.Looks.LookFrame frame)
    {
    }

    /// <summary>The shot's picture is turned as far as it has turned, where that changed since the frame before.</summary>
    /// <param name="shown">Whether it is shown; where it is not, the picture is left as it stands.</param>
    public void SettleLook(bool shown)
    {
        // The shot's picture is made as the shot is launched, beside this node.
        if (!shown || _turnedShown == _turned || GetParent().GetNodeOrNull<ActorVisual>("Visual") is not { } picture)
            return;
        _turnedShown = _turned;

        // Turned about its middle: the picture's origin goes round that middle as the picture turns.
        Vector2 middle = picture.ShownMiddle;
        picture.Rotation = _turned;
        picture.Position = middle - middle.Rotated(_turned);
    }
}
