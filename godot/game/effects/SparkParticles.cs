using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// The Wrecked Ship's sparks as particles (the experiment of #3999), in place of their pictures, which are made clear and
/// go on being read by everything of play as before: while the spark's picture shows a crackle, hot motes of electricity
/// spit out of it every way, white at first and burning down through yellow to orange as they fly, falling a little,
/// and the room about it is lit in quick flickers; a falling spark trails them as it falls. As many leave as the
/// crackle is large. It is one of the effects drawn otherwise than by their pictures (<see cref="Look.InDepth"/>): with
/// those switched off the spark's own pictures show. Presentation alone: nothing of play reads it.
/// </summary>
public partial class SparkParticles : Node2D
{
    /// <summary>The visual whose pictures it stands in for.</summary>
    [Export]
    public NodePath Visual { get; set; } = "../Visual";

    /// <summary>How many motes leave a large crackle in its life, and a small one, or a falling spark.</summary>
    private const int LargeAmount = 36, SmallAmount = 14;

    /// <summary>How strongly its light flickers on the room at most.</summary>
    private const float LightStrength = 1.8f;

    private readonly CpuParticles2D _motes = new()
    {
        Name = "Motes", Amount = LargeAmount, Lifetime = 0.35, Emitting = false, LocalCoords = false, Spread = 180,
        InitialVelocityMin = 30, InitialVelocityMax = 110, Gravity = new Vector2(0, 160), DampingMin = 40, DampingMax = 90,
        ScaleAmountMin = 0.8f, ScaleAmountMax = 1.6f, EmissionShape = CpuParticles2D.EmissionShapeEnum.Sphere, EmissionSphereRadius = 3,
        LightMask = 0,
    };

    private readonly PointLight2D _light = new() { Name = "Light", Texture = LightPictures.Round, Height = 40, TextureScale = 0.35f, Enabled = false };
    private readonly RandomNumberGenerator _random = new();

    public SparkParticles()
    {
        // Each mote a speck of light, white-hot, burning down to orange and out.
        var burn = new Gradient();
        burn.SetColor(0, new Color(1f, 1f, 0.95f, 1f));
        burn.AddPoint(0.35f, new Color(1f, 0.92f, 0.35f, 1f));
        burn.SetColor(burn.GetPointCount() - 1, new Color(1f, 0.45f, 0.1f, 0f));
        _motes.ColorRamp = burn;
        _motes.Texture = Mote;
        _motes.Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add, LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
        _light.Color = new Color(1f, 0.9f, 0.55f);
        AirLight.ShowIn(_light);
        AddChild(_motes);
        AddChild(_light);
        _random.Randomize();
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (GetNodeOrNull<ActorVisual>(Visual) is not { } visual || FindRoom() is not { } room)
            return;

        // With these effects switched off, the spark's own pictures show, and no motes.
        if (!room.Session.Light.Shows(Look.InDepth))
        {
            visual.Modulate = Colors.White;
            _motes.Emitting = false;
            _light.Enabled = false;
            return;
        }

        visual.Modulate = new Color(1, 1, 1, 0);
        bool crackles = visual.IsVisibleInTree() && visual.ShownPicture is not null;
        _motes.Emitting = crackles;
        _light.Enabled = crackles;
        if (!crackles)
            return;
        _motes.Amount = Path.GetFileNameWithoutExtension(visual.Picture).Contains("_large_", StringComparison.Ordinal) ? LargeAmount : SmallAmount;
        Vector2 middle = visual.Position + visual.ShownMiddle;
        _motes.Position = middle;
        _light.Position = middle;
        // It flickers as electricity does.
        _light.Energy = LightStrength * _random.RandfRange(0.25f, 1f);
        // Shining unshaded, the world's dark is undone for it.
        _motes.SelfModulate = room.Session.Light.Shining;
    }

    /// <summary>The room it is in: the nearest above it.</summary>
    private Room? FindRoom()
    {
        for (Node? node = GetParent(); node is not null; node = node.GetParent())
        {
            if (node is Room room)
                return room;
        }

        return null;
    }

    /// <summary>A mote's picture: a soft round speck, made once.</summary>
    private static readonly ImageTexture Mote = MakeMote();

    private static ImageTexture MakeMote()
    {
        const int Size = 4;
        var image = Image.CreateEmpty(Size, Size, false, Image.Format.Rgba8);
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                float apart = new Vector2(x + 0.5f - Size / 2f, y + 0.5f - Size / 2f).Length() / (Size / 2f);
                float strength = apart >= 1 ? 0 : 1 - apart * apart;
                image.SetPixel(x, y, new Color(1, 1, 1, strength));
            }
        }

        return ImageTexture.CreateFromImage(image);
    }
}
