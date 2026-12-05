using Engine.Actors;
using Engine.World;
using Game.Assists;
using Godot;

namespace Game;

/// <summary>
/// Space pinching in about Samus as the Spacetime Beam gathers (#4623, the owner's design): like a power bomb's pull,
/// stronger and closer about her. While a warp gathers (<see cref="SpacetimeFold"/>) it builds over the gathering's
/// second at one size; while she charges the beam for the reset it builds over the charge, growing larger and stronger
/// as the charge fills. A child of hers that her scene has. Presentation alone: it reads her and the mode, and nothing
/// of play reads it.
/// </summary>
public partial class SpacetimePinch : Node2D
{
    /// <summary>How far the pinch reaches about her while a warp gathers, in pixels of the game.</summary>
    private const float GatheringReach = 44f;

    /// <summary>How far it reaches as a charge begins and as it is full.</summary>
    private const float ChargeReachLeast = 10f, ChargeReachMost = 64f;

    /// <summary>
    /// The picture pinched: within the reach each point shows what lay further out and turned about her, most at her
    /// middle, a violet light gathering there, and a white point at the heart as it nears its full strength.
    /// </summary>
    private const string PinchCode = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform sampler2D screen : hint_screen_texture, filter_linear;
        uniform float reach = 1.0;
        uniform float strength;
        varying vec2 local;
        void vertex() {
            local = VERTEX;
        }
        void fragment() {
            vec2 per = vec2(dFdx(SCREEN_UV.x) / dFdx(local.x), dFdy(SCREEN_UV.y) / dFdy(local.y));
            float r = length(local) / reach;
            if (r >= 1.0) {
                discard;
            }
            float fall = (1.0 - r) * (1.0 - r);
            vec2 from = local * (1.0 + strength * 2.2 * fall);
            float turn = strength * strength * 3.0 * fall;
            from = mat2(vec2(cos(turn), sin(turn)), vec2(-sin(turn), cos(turn))) * from;
            vec3 colour = texture(screen, SCREEN_UV + (from - local) * per).rgb;
            colour += vec3(0.6, 0.4, 1.0) * strength * strength * 0.55 * pow(1.0 - r, 3.0);
            colour = mix(colour, vec3(1.0, 0.95, 1.0), smoothstep(0.16 * strength, 0.0, r) * strength);
            COLOR = vec4(colour, 1.0);
        }
        """;

    private readonly BackBufferCopy _read = new()
    {
        Name = "ReadScreen", CopyMode = BackBufferCopy.CopyModeEnum.Viewport, ZAsRelative = false, ZIndex = RoomDepth.Overlay + 1, Visible = false,
    };

    private readonly ShaderMaterial _look = new() { Shader = new Shader { Code = PinchCode } };
    private readonly Node2D _area = new() { Name = "Area", ZAsRelative = false, ZIndex = RoomDepth.Overlay + 1, Visible = false };
    private float _reach;

    public SpacetimePinch()
    {
        AddChild(_read);
        _area.Material = _look;
        _area.Draw += () => _area.DrawRect(new Rect2(-_reach, -_reach, _reach * 2, _reach * 2), Colors.White);
        AddChild(_area);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        (float reach, float strength) = Gathering();
        bool shown = strength > 0;
        _read.Visible = shown;
        _area.Visible = shown;
        if (!shown)
            return;
        if (reach != _reach)
        {
            _reach = reach;
            _area.QueueRedraw();
        }

        _look.SetShaderParameter("reach", reach);
        _look.SetShaderParameter("strength", strength);
    }

    /// <summary>How far the pinch reaches and how strong it is now; nought strong for none.</summary>
    private (float Reach, float Strength) Gathering()
    {
        if (GetParent() is not Samus samus || samus.GetParent() is not Room room)
            return (0, 0);
        if (room.Session.Mode is SpacetimeFold fold)
            return (GatheringReach, Mathf.Pow(fold.Gathered, 1.5f));

        Inventory inventory = samus.Inventory;
        if (samus.Weapons.Selected is not { } weapon || !weapon.Charges(inventory) || !GlitchBeams.IsOn(inventory, GlitchBeams.Spacetime.Beams) || samus.Weapons.ChargedFor == 0)
            return (0, 0);
        float charged = Math.Min(1f, (float)samus.Weapons.ChargedFor / weapon.ChargeUpdates);
        return (Mathf.Lerp(ChargeReachLeast, ChargeReachMost, charged), 0.25f + 0.75f * charged * charged);
    }
}
