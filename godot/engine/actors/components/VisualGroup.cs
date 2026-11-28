using Godot;

namespace Engine.Actors.Components;

/// <summary>
/// A group of an actor's visuals drawn as one picture (Godot's <see cref="CanvasGroup"/>), for what is done to the
/// picture they make together and not to each of them: its opacity, which is the group's own (its self-modulate), so
/// that one visual lying over another covers it; its rows moved across, line of the screen by line; and its being
/// shown in blocks. An actor of several visuals that is seen through, drawn out or broken up as a whole stands them
/// in one, and <see cref="Enemy"/> looks in it for its visuals.
/// </summary>
/// <remarks>
/// The rows and the blocks are of the screen, as a console's layer has them: a block is so many pixels each way,
/// counted from the screen's top-left corner; every line of a block shows the row of the picture that lies on the
/// block's top line, each line moved across by that line's own shift; and across, every pixel of a line takes the
/// colour of the pixel at the left edge of its block. A row moved off the screen is gone from it: nothing comes
/// round. The group's margins in its scene must reach as far as its rows are moved, since what it draws is cut to
/// its own picture and those margins.
/// </remarks>
[Tool]
public partial class VisualGroup : CanvasGroup
{
    private const string Code = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_nearest;
        uniform sampler2D shifts : repeat_disable, filter_nearest;
        uniform int block = 1;

        void fragment() {
            vec2 here = floor(FRAGCOORD.xy);
            float size = float(max(block, 1));
            vec2 corner = here - mod(here, vec2(size));
            float shift = texelFetch(shifts, ivec2(0, int(here.y)), 0).r;
            vec2 from = vec2(corner.x - shift, corner.y);
            vec2 screen = 1.0 / SCREEN_PIXEL_SIZE;
            vec4 shown = vec4(0.0);
            if (from.x >= 0.0 && from.x < screen.x && from.y >= 0.0 && from.y < screen.y) {
                shown = textureLod(screen_texture, (from + vec2(0.5)) * SCREEN_PIXEL_SIZE, 0.0);
            }
            if (shown.a > 0.0001) {
                shown.rgb /= shown.a;
            }
            COLOR *= shown;
        }
        """;

    private Func<int, int>? _rowShift;
    private int _blockWidth = 1;
    private ShaderMaterial? _material;
    private Image? _shiftImage;
    private ImageTexture? _shiftTexture;

    /// <summary>
    /// Shows the picture with its rows moved across by whole pixels: <paramref name="acrossAtLine"/> gives, for a
    /// line of the screen, how far what lies on it is moved, to the right when positive. Null shows it as it lies.
    /// </summary>
    public void ShiftRows(Func<int, int>? acrossAtLine)
    {
        _rowShift = acrossAtLine;
        Apply();
    }

    /// <summary>Shows the picture in blocks of the screen <paramref name="width"/> pixels each way; one shows it as it is.</summary>
    public void ShowInBlocks(int width)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        _blockWidth = width;
        Apply();
    }

    /// <summary>Hands the shader the rows' shifts and the blocks' size, or takes the shader away when neither is asked.</summary>
    private void Apply()
    {
        if (_rowShift is null && _blockWidth == 1)
        {
            if (ReferenceEquals(Material, _material))
                Material = null;
            return;
        }

        // Out of the scene tree nothing is drawn, and there is no screen to count the lines of.
        if (!IsInsideTree())
            return;
        int lines = (int)GetViewportRect().Size.Y;
        if (_shiftImage is null || _shiftImage.GetHeight() != lines)
        {
            _shiftImage = Image.CreateEmpty(1, lines, false, Image.Format.Rf);
            _shiftTexture = ImageTexture.CreateFromImage(_shiftImage);
        }

        for (int line = 0; line < lines; line++)
            _shiftImage.SetPixel(0, line, new Color(_rowShift?.Invoke(line) ?? 0, 0, 0));
        _shiftTexture!.Update(_shiftImage);
        _material ??= new ShaderMaterial { Shader = new Shader { Code = Code } };
        _material.SetShaderParameter("shifts", _shiftTexture);
        _material.SetShaderParameter("block", _blockWidth);
        if (!ReferenceEquals(Material, _material))
            Material = _material;
    }
}
