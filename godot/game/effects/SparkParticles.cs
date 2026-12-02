using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// The Wrecked Ship's sparks' falling motes (the experiment of #3999): the spark's own picture shows and glows (its scene's
/// glow), and while it shows a crackle, motes of its electricity drop from it, white at first and fading through its
/// green as they fall, and the room about it is lit green in quick flickers; a falling spark trails them as it falls.
/// As many leave as the crackle is large. With the effects drawn otherwise than by their pictures switched off
/// (<see cref="Look.InDepth"/>) no motes fall. Presentation alone: nothing of play reads it.
/// </summary>
public partial class SparkParticles : Node2D
{
    /// <summary>The visual whose crackle the motes fall from.</summary>
    [Export]
    public NodePath Visual { get; set; } = "../Visual";

    /// <summary>How many motes leave a large crackle in its life, and a small one, or a falling spark.</summary>
    private const int LargeAmount = 90, SmallAmount = 40;

    /// <summary>How strongly its light flickers on the room at most.</summary>
    private const float LightStrength = 1.8f;

    private readonly CpuParticles2D _motes = new()
    {
        Name = "Motes", Amount = LargeAmount, Lifetime = 1.1, Emitting = false, LocalCoords = false, Direction = Vector2.Down, Spread = 50,
        InitialVelocityMin = 5, InitialVelocityMax = 25, Gravity = new Vector2(0, 220),
        ScaleAmountMin = 0.8f, ScaleAmountMax = 1.6f, EmissionShape = CpuParticles2D.EmissionShapeEnum.Sphere, EmissionSphereRadius = 3,
        LightMask = 0,
    };

    private readonly PointLight2D _light = new() { Name = "Light", Texture = LightPictures.Round, Height = 40, TextureScale = 0.35f, Enabled = false };
    private readonly RandomNumberGenerator _random = new();

    public SparkParticles()
    {
        // Each mote a speck of the spark's light: white, fading through its bright green and its dark green and out.
        var fade = new Gradient();
        fade.SetColor(0, Colors.White);
        fade.AddPoint(0.3f, Color.Color8(0x00, 0xff, 0x73));
        fade.SetColor(fade.GetPointCount() - 1, Color.Color8(0x00, 0x63, 0x29, 0));
        _motes.ColorRamp = fade;
        _motes.Texture = Mote;
        _motes.Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add, LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
        _light.Color = Color.Color8(0x00, 0xff, 0x73);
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

        // With these effects switched off, no motes fall.
        if (!room.Session.Light.Shows(Look.InDepth))
        {
            _motes.Emitting = false;
            _light.Enabled = false;
            return;
        }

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
