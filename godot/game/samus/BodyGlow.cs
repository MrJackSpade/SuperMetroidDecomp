using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game;

/// <summary>
/// The light Samus's body gives off while it glows with the speed booster or a pseudo screw attack (the experiment of
/// #3999): a light from her middle in the colour her colouring gives her then (<see cref="SamusColours.Tint"/>), the
/// booster's blue or the pseudo screw attack's pulse, so it changes with her colouring update by update. It casts the
/// terrain's shadows and shows in the room's air about her, a glow round her. Presentation alone: nothing of play reads it.
/// </summary>
public partial class BodyGlow : Node2D
{
    /// <summary>How strongly her body's light falls about her.</summary>
    private const float Strength = 1.5f;

    /// <summary>The Samus whose body it is.</summary>
    internal Samus? Of { get; set; }

    private readonly PointLight2D _light = new()
    {
        Name = "Light", Texture = LightPictures.Round, TextureScale = 0.7f, Energy = Strength, Height = 40, Enabled = false,
        ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf13, ShadowFilterSmooth = 4, ShadowItemCullMask = 1 | BlocksLight.Mask,
    };

    public BodyGlow()
    {
        AirLight.ShowIn(_light);
        AddChild(_light);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        // Out of a room, unseen, or not glowing, she gives off nothing.
        // A step of her glow that shows her suit as it is gives off nothing: the pulse's light comes and goes with it.
        if (Of is not { } samus || samus.GetParent() is not Room room || !samus.Visible || samus.BodyGlowShade is not { } shade
            || samus.Colours.Tint(shade) is not { } tint)
        {
            _light.Enabled = false;
            return;
        }

        _light.Color = tint;
        _light.Enabled = true;
        Engine.Shared.PixelRect body = samus.BodyRect;
        GlobalPosition = room.ToGlobal(new Vector2(body.Left + body.Width / 2f, body.Top + body.Height / 2f));
    }
}
