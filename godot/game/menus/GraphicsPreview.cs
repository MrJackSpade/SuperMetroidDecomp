using Engine.Actors;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Godot;

namespace Game.Menus;

/// <summary>
/// The picture of the game the options menu's Graphics page shows beside its rows at home (#4293): the Landing Site,
/// Samus standing on her gunship, kept beneath the menu from when it is come to. It plays from its first update, which
/// gives everything in it its picture, until she has come down onto the ship, and nothing takes a turn after, so it is
/// a still picture of the game; but it
/// is drawn as the looks are now set, so each row of the page changes it as the row is changed, and the darkness moves
/// in it as the slider moves. Nothing it asks to be heard is heard, its room's music among them, as for a
/// demonstration: the menu's music plays on. The HUD is not shown: the picture is of the room. As the display changes
/// size the room is shown again over the whole of it, once the game's picture has been fitted to the window.
/// </summary>
public partial class GraphicsPreview : PlayingMode
{
    /// <summary>
    /// The room shown, where Samus is set down above her gunship, and the view's top-left corner: the gunship in the
    /// middle of what a wide display shows right of the page's rows.
    /// </summary>
    private const string Scene = "res://game/rooms/crateria/landing_site.tscn";
    private const int SamusX = 1152, SamusY = 1088, ViewX = 884, ViewY = 1024;

    /// <summary>The preview, Samus on her gunship facing the menu's rows.</summary>
    public GraphicsPreview() : base(Scene, new RoomEntry("", PixelVelocity.Zero, Facing.Left)
    {
        At = PixelPosition.FromWhole(SamusX, SamusY),
        ViewAt = (ViewX, ViewY),
    })
    {
    }

    /// <summary>
    /// Sets the room up and plays it until Samus has come down onto the ship, with every sound it asks for turned
    /// away, the HUD hidden and the screen lit.
    /// </summary>
    protected override void Enter()
    {
        CartridgeSounds sounds = CartridgeSounds.Of(Session);
        sounds.DemoPlaying = true;
        try
        {
            base.Enter();
            do
            {
                GameMode after = base.Step(Engine.Input.GameInput.None);
                if (!ReferenceEquals(after, this))
                    throw new InvalidOperationException($"The Graphics page's preview led to {after.GetType().Name}, and is to stay a picture of play.");
            }
            while (Session.Player.State is FallingState);
        }
        finally
        {
            sounds.DemoPlaying = false;
        }

        if (Hud is { } hud)
            hud.Visible = false;
        Session.Darkness.Show(0);
    }

    /// <summary>In the game, it follows its window's changes of size, and is shown again once its picture is fitted to it.</summary>
    public override void _EnterTree()
    {
        base._EnterTree();
        _window = GetWindow();
        _window.SizeChanged += ShowAgainOnceFitted;
        ShowAgainOnceFitted();
    }

    /// <summary>The window it is shown in, whose changes of size it follows while it is in the game.</summary>
    private Window? _window;

    /// <summary>Shows the room again once this frame's work, the fitting of the game's picture to the window among it, is done.</summary>
    private void ShowAgainOnceFitted() => Callable.From(ShowAgain).CallDeferred();

    private void ShowAgain()
    {
        if (IsInsideTree() && HasTakenControl)
            Room.ShowNow();
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        if (_window is { } window)
            window.SizeChanged -= ShowAgainOnceFitted;
        _window = null;
        base._ExitTree();
    }

    /// <summary>It is never in control: the menu it lies beneath is, from first to last.</summary>
    public override GameMode Step(Engine.Input.GameInput input) =>
        throw new InvalidOperationException("The Graphics page's preview is a picture beneath the options menu and is never played.");
}
