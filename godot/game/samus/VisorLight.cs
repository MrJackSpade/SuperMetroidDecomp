using Engine.Shared;
using Engine.World;
using Godot;

namespace Game;

/// <summary>
/// The light Samus's visor gives off (the experiment of #3999). The light is inside her helmet and comes out through
/// its glass: a long, bright cone thrown the way she looks, which is the way she aims (ahead, up, down or slanting),
/// strong enough to see by, a glint on the glass itself, and almost nothing thrown back against her; facing the
/// screen, a soft glow about the glass. All but the glint cast the terrain's shadows. It stands at her helmet, worked
/// out from her body's box as it is now: near its top, a little toward the way she faces. Presentation alone: nothing
/// of play reads it.
/// </summary>
public partial class VisorLight : Node2D
{
    /// <summary>The visor's colour.</summary>
    private static readonly Color Visor = new(0.55f, 1f, 0.7f);

    /// <summary>How far below the top of her body, and how far toward the way she faces, her visor is, in pixels.</summary>
    private const int Below = 4, Toward = 3;

    /// <summary>The Samus whose visor it is.</summary>
    internal Samus? Of { get; set; }

    private readonly PointLight2D _point = new()
    {
        Name = "Glint", Texture = LightPictures.Round, TextureScale = 0.035f, Color = Visor, Energy = 1.2f, Height = 8,
    };

    private readonly PointLight2D _beam = new()
    {
        Name = "Beam", TextureScale = 1.7f, Color = Visor, Energy = 1.8f, Height = 160,
        // Its shadows' edges are softened, so the skin of rock it lights fades into the dark.
        ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf13, ShadowFilterSmooth = 4,
    };

    private readonly PointLight2D _back = new()
    {
        Name = "Back", TextureScale = 0.3f, Color = Visor, Energy = 0.06f, Height = 160,
        ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf13, ShadowFilterSmooth = 4,
    };

    private readonly PointLight2D _front = new()
    {
        Name = "Front", Texture = LightPictures.Round, TextureScale = 0.3f, Color = Visor, Energy = 0.7f, Height = 160, Enabled = false,
        ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf13, ShadowFilterSmooth = 4,
    };

    public VisorLight()
    {
        // Her light, unlike a shot's, also falls on the room's back wall (its backdrop), and casts the terrain's
        // shadows on it.
        foreach (PointLight2D lamp in new[] { _beam, _back, _front })
        {
            lamp.RangeItemCullMask = 1 | Backdrop.FarLightMask;
            lamp.ShadowItemCullMask = 1 | Backdrop.FarLightMask;
        }

        _beam.Texture = LightPictures.Cone;
        _back.Texture = LightPictures.Cone;
        AddChild(_front);
        AddChild(_point);
        AddChild(_beam);
        AddChild(_back);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        // Out of a room she has no body to work her helmet out from, and gives off nothing.
        if (Of is not { } samus || samus.GetParent() is not Room room)
        {
            Visible = false;
            return;
        }

        Visible = samus.Visible;
        PixelRect body = samus.BodyRect;
        int facing = samus.ViewFacing == Facing.Left ? -1 : 1;
        var visor = new Vector2(body.Left + body.Width / 2f + facing * Toward, body.Top + Below);
        GlobalPosition = room.ToGlobal(visor);
        // Each cone's light stands at the visor, with the cone's picture for the way it is thrown. Facing the screen,
        // she throws her light out toward whoever looks on, not across the room: a soft glow about the glass instead.
        bool facesScreen = samus.Form == Samus.FacingForward;
        _beam.Enabled = !facesScreen;
        _back.Enabled = !facesScreen;
        _front.Enabled = facesScreen;
        // The cone turns to the way she looks: the way she aims, ahead of the way she faces, up, down or slanting.
        int down = samus.Aim switch
        {
            Aim.Up or Aim.DiagonalUp => -1,
            Aim.Down or Aim.DiagonalDown => 1,
            _ => 0,
        };
        int across = samus.Aim is Aim.Up or Aim.Down ? 0 : facing;
        float looking = new Vector2(across, down).Angle();
        _beam.Rotation = looking;
        _back.Rotation = looking + Mathf.Pi;
    }
}
