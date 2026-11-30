using Engine.Actors.Components;
using Godot;

namespace Game.Effects;

/// <summary>
/// A vent's steam as a jet of particles (the experiment of #3999), in place of the vent's own pictures, which are made
/// clear and go on being read by everything of play as before. While the vent's timeline shows its jet (a picture whose
/// name says "jet": bursting, lengthening, full) puffs stream out of the vent the way its pictures point, fast at first
/// and slowing, swelling and thinning as they go and rising a little, and drift on and fade once it stops. The way is
/// read from the picture's name ("up", "down", "left" or "right"). It gives off no light and takes none: steam is seen
/// by the light it scatters, drawn pale and see-through over what lies behind it. Presentation alone: nothing of play
/// reads it.
/// </summary>
public partial class SteamJet : Node2D
{
    /// <summary>The visual whose pictures are the vent's.</summary>
    [Export]
    public NodePath Visual { get; set; } = "../Visual";

    /// <summary>How fast a puff leaves the vent, in pixels a second, at its slowest and fastest.</summary>
    private const float SlowestOut = 70, FastestOut = 130;

    /// <summary>A soft puff, made once: a small round glow.</summary>
    private static readonly ImageTexture Puff = MakePuff();

    private ActorVisual? _of;

    private readonly CpuParticles2D _jet = new()
    {
        Name = "Jet", Amount = 90, Lifetime = 1.1, Emitting = false, LocalCoords = false, Spread = 9,
        InitialVelocityMin = SlowestOut, InitialVelocityMax = FastestOut, DampingMin = 70, DampingMax = 110,
        Gravity = new Vector2(0, -14), ScaleAmountMin = 1.4f, ScaleAmountMax = 2.2f, Texture = Puff,
        LightMask = 0,
    };

    public SteamJet()
    {
        // Each puff swells as it goes, and thins to nothing.
        var swell = new Curve { MaxValue = 2 };
        swell.AddPoint(new Vector2(0, 0.4f));
        swell.AddPoint(new Vector2(1, 1.8f));
        _jet.ScaleAmountCurve = swell;
        var thinning = new Gradient();
        thinning.SetColor(0, new Color(0.92f, 0.95f, 1f, 0.5f));
        thinning.SetColor(1, new Color(0.92f, 0.95f, 1f, 0f));
        _jet.ColorRamp = thinning;
        _jet.Material = new CanvasItemMaterial { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
        AddChild(_jet);
    }

    /// <inheritdoc/>
    public override void _Ready() => _of = GetNode<ActorVisual>(Visual);

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_of is not { } visual)
            return;
        visual.Modulate = new Color(1, 1, 1, 0);
        string picture = visual.IsVisibleInTree() && visual.ShownPicture is not null ? Path.GetFileNameWithoutExtension(visual.Picture) : "";
        _jet.Emitting = picture.Contains("_jet", StringComparison.Ordinal);
        if (picture.Length == 0)
            return;
        _jet.Direction = picture.Contains("_left", StringComparison.Ordinal) ? Vector2.Left
            : picture.Contains("_up", StringComparison.Ordinal) ? Vector2.Up
            : picture.Contains("_down", StringComparison.Ordinal) ? Vector2.Down
            : picture.Contains("_right", StringComparison.Ordinal) ? Vector2.Right
            : throw new InvalidOperationException($"The steam's picture \"{visual.Picture}\" names no way its jet points.");
    }

    private static ImageTexture MakePuff()
    {
        const int Size = 12;
        var image = Image.CreateEmpty(Size, Size, false, Image.Format.Rgba8);
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                float apart = new Vector2(x + 0.5f - Size / 2f, y + 0.5f - Size / 2f).Length() / (Size / 2f);
                float strength = apart >= 1 ? 0 : (1 - apart) * (1 - apart);
                image.SetPixel(x, y, new Color(1, 1, 1, strength));
            }
        }

        return ImageTexture.CreateFromImage(image);
    }
}
