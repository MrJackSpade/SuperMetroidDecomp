using System.Collections.Generic;
using Engine.Actors;
using Engine.Actors.Components;
using Godot;

namespace Game;

/// <summary>
/// The small bubbles that rise from the ground where Samus steps as she runs under water (the owner's, #4411: "when
/// samus is running on the floor under water I want a very subtle effect of small bubbles rising from the ground where
/// she steps"): each time a foot of her stride comes down on the floor, with her feet in water, a few tiny bubbles
/// rise slowly from its toe and fade. Where the foot comes down is read from the picture she shows, the lowest of its
/// pixels the furthest the way she runs. Presentation alone: nothing of play reads it.
/// </summary>
public partial class StepBubbles : Node2D
{
    /// <summary>The pictures of her stride, counted from nought, on which a foot comes down ahead of her.</summary>
    private static readonly int[] Footfalls = [3, 8];

    /// <summary>How many bursts may be rising at once: each footfall takes the next, the oldest given up first.</summary>
    private const int Bursts = 4;

    /// <summary>The liquid bubbles rise from.</summary>
    private const string Water = "water";

    /// <summary>A bubble: a ring three pixels across, a little clearer at its middle.</summary>
    private static readonly Texture2D Bubble = MakeBubble();

    private readonly CpuParticles2D[] _bursts = new CpuParticles2D[Bursts];
    private int _next;

    /// <summary>The picture of her stride she showed at her last update; none while she was not running.</summary>
    private int? _stride;

    /// <summary>Where on each picture a foot comes down, in its own pixels; worked out once a picture.</summary>
    private readonly Dictionary<(Texture2D Picture, bool Right), Vector2I> _toes = [];

    public StepBubbles()
    {
        for (int index = 0; index < Bursts; index++)
        {
            _bursts[index] = new CpuParticles2D
            {
                Name = $"Burst{index}", Emitting = false, OneShot = true, Amount = 3, Lifetime = 0.9, Explosiveness = 0.6f,
                LocalCoords = false, Texture = Bubble, TextureFilter = TextureFilterEnum.Nearest,
                EmissionShape = CpuParticles2D.EmissionShapeEnum.Rectangle, EmissionRectExtents = new Vector2(3, 0),
                Direction = new Vector2(0, -1), Spread = 25, Gravity = new Vector2(0, -20), InitialVelocityMin = 6, InitialVelocityMax = 14,
                DampingMin = 4, DampingMax = 8, ScaleAmountMin = 1, ScaleAmountMax = 1,
                ColorRamp = new Gradient { Colors = [new Color(0.85f, 0.95f, 1f, 0.55f), new Color(0.85f, 0.95f, 1f, 0f)] },
            };
            AddChild(_bursts[index]);
        }
    }

    /// <summary>Lets bubbles rise from where a foot of hers has just come down, if it came down under water. Called as she is shown each update.</summary>
    public void Show(Samus samus)
    {
        int? was = _stride;
        _stride = samus.State is RunningState ? samus.StridePicture : null;
        if (_stride is not { } stride || stride == was || System.Array.IndexOf(Footfalls, stride) < 0)
            return;
        if (!samus.IsOnGround || !samus.FeetAreInLiquid || samus.Room.Liquid is not { } liquid || liquid.Type.Name != Water)
            return;
        if (samus.GetNodeOrNull<ActorVisual>("Visual/Picture") is not { ShownPicture: { } picture } shown || !shown.IsVisibleInTree())
            return;

        Vector2I toe = ToeOf(picture, samus.Facing == Engine.Shared.Facing.Right != shown.ShownMirrored);
        // The middle of the toe's pixel, as the picture is drawn: mirrored, its pixels run the other way about her.
        Vector2 at = new(shown.ShownOffset.X + toe.X + 0.5f, shown.ShownOffset.Y + toe.Y + 0.5f);
        if (shown.ShownMirrored)
            at.X = -at.X;
        CpuParticles2D burst = _bursts[_next];
        _next = (_next + 1) % Bursts;
        burst.GlobalPosition = shown.ToGlobal(at);
        burst.Restart();
    }

    /// <summary>The lowest of a picture's pixels the furthest ahead, ahead being rightwards where <paramref name="right"/>: where its foot comes down.</summary>
    private Vector2I ToeOf(Texture2D picture, bool right)
    {
        if (_toes.TryGetValue((picture, right), out Vector2I known))
            return known;
        Image image = (picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture).GetImage();
        if (image.IsCompressed())
            image.Decompress();
        for (int y = image.GetHeight() - 1; y >= 0; y--)
        {
            for (int step = 0; step < image.GetWidth(); step++)
            {
                int x = right ? image.GetWidth() - 1 - step : step;
                if (image.GetPixel(x, y).A >= 0.5f)
                    return _toes[(picture, right)] = new Vector2I(x, y);
            }
        }

        throw new System.InvalidOperationException("A picture of her stride shows nothing, and has no foot to let bubbles rise from.");
    }

    /// <summary>The picture of one bubble.</summary>
    private static ImageTexture MakeBubble()
    {
        Image image = Image.CreateEmpty(3, 3, false, Image.Format.Rgba8);
        var rim = new Color(1, 1, 1, 1);
        foreach ((int x, int y) in new[] { (1, 0), (0, 1), (2, 1), (1, 2) })
            image.SetPixel(x, y, rim);
        image.SetPixel(1, 1, new Color(1, 1, 1, 0.3f));
        return ImageTexture.CreateFromImage(image);
    }
}
