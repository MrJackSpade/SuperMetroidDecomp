using Engine.Ui;
using Engine.Core;
using Godot;

namespace Game;

/// <summary>
/// The corners of Samus's visor, under the messages' band (<see cref="VisorBand"/>): the room darkens toward them. It covers the
/// display only where the room is darkened, about the clear middle.
/// </summary>
public partial class VisorCorners : Node2D
{
    /// <summary>The shader that draws black, as solid at each place as the visor is dark there, times how strongly it is shown.</summary>
    private const string Code = """
shader_type canvas_item;
render_mode unshaded;
uniform float strength = 1.0;
""" + VisorOptics.Shared + """
void fragment() { COLOR = vec4(0.0, 0.0, 0.0, corners(SCREEN_UV) * strength); }
""";

    /// <summary>How far from the middle the clear of it reaches, across and down, as shares of the display: where <see cref="VisorOptics.Shared"/>'s corners begin.</summary>
    private const float ClearAcross = 0.25f, ClearDown = 0.25f / 0.8f;

    /// <summary>How many four-sided pieces the ring about the clear middle is drawn in.</summary>
    private const int Sides = 24;

    /// <summary>The material of <see cref="Code"/>, which holds how strongly the corners are shown.</summary>
    private readonly ShaderMaterial _look = new() { Shader = KeptShaders.Of(Code) };

    /// <summary>How large the display was when the ring was last drawn, which is drawn again only as that changes.</summary>
    private Vector2 _display;

    /// <summary>The corners, not yet shown.</summary>
    public VisorCorners() => (Name, Material) = ("Corners", _look);

    /// <summary>Shows them over the whole display, as dark as <paramref name="strength"/> of them.</summary>
    /// <param name="strength">The share of their full darkness, from 0, when nothing is darkened, to 1.</param>
    public void Show(float strength)
    {
        _look.SetShaderParameter("strength", strength);
        Vector2 display = GetViewportRect().Size;
        if (display == _display)
            return;
        _display = display;
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        // In the display's own pixels, wherever it is laid: a ring of four-sided pieces from the clear middle out past the edge.
        DrawSetTransformMatrix(GetGlobalTransformWithCanvas().AffineInverse());
        Vector2 middle = _display / 2;
        // A piece's inner side cuts the corner of the clear middle, so it is drawn that much further in.
        float inner = MathF.Cos(MathF.PI / Sides);
        for (int side = 0; side < Sides; side++)
        {
            Vector2 from = Vector2.FromAngle(side * Mathf.Tau / Sides), to = Vector2.FromAngle((side + 1) * Mathf.Tau / Sides);
            var clear = new Vector2(ClearAcross, ClearDown) * _display * inner;
            DrawPrimitive([middle + from * clear, middle + from * _display, middle + to * _display, middle + to * clear], [Colors.White], []);
        }
    }
}
