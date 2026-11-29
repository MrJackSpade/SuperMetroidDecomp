using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Rain on the surface of Zebes, as falling drops (the experiment of #3999, in place of the cartridge's tiled rain
/// picture): two sheets of streaks driven a little sideways by the wind, a nearer one fast and bright and a further
/// one slower and fainter, falling across whatever the display shows. The drops fall in the room, so they keep their
/// own way as the view moves, and they are lit by the room's lights like anything else in it. Presentation alone:
/// nothing of play reads it, and it draws no random number.
/// </summary>
public partial class ParticleRain : RoomEffect
{
    /// <summary>How far above the display the drops start, and how far past its sides, in pixels.</summary>
    private const int Above = 48, Aside = 64;

    private readonly CpuParticles2D _near = Sheet("Near", amount: 420, speed: 640, length: 14, colour: new Color(0.8f, 0.86f, 1f, 0.7f));
    private readonly CpuParticles2D _far = Sheet("Far", amount: 300, speed: 430, length: 9, colour: new Color(0.7f, 0.76f, 0.92f, 0.38f));
    private Room? _room;

    /// <summary>One sheet of drops.</summary>
    private static CpuParticles2D Sheet(string name, int amount, float speed, int length, Color colour)
    {
        var streak = Image.CreateEmpty(1, length, false, Image.Format.Rgba8);
        for (int y = 0; y < length; y++)
        {
            float s = (y + 1f) / length;
            streak.SetPixel(0, y, new Color(1, 1, 1, s * s));
        }

        return new CpuParticles2D
        {
            Name = name,
            Amount = amount,
            Lifetime = 1.0,
            Preprocess = 1.0,
            LocalCoords = false,
            Texture = ImageTexture.CreateFromImage(streak),
            EmissionShape = CpuParticles2D.EmissionShapeEnum.Rectangle,
            Direction = new Vector2(0.16f, 1f),
            Spread = 2,
            Gravity = Vector2.Zero,
            InitialVelocityMin = speed * 0.9f,
            InitialVelocityMax = speed * 1.1f,
            ParticleFlagAlignY = true,
            Color = colour,
            ZIndex = RoomDepth.Overlay,
            ZAsRelative = false,
        };
    }

    /// <inheritdoc/>
    protected override void OnSetup(Room room)
    {
        _room = room;
        if (_near.GetParent() is null)
        {
            AddChild(_far);
            AddChild(_near);
        }
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_room is not { } room)
            return;
        PixelRect shown = room.Session.Shown.RectOf(room.Session.Camera);
        var extents = new Vector2(shown.Width / 2f + Aside, 4);
        var from = new Vector2(shown.Left + shown.Width / 2f, shown.Top - Above);
        foreach (CpuParticles2D sheet in new[] { _near, _far })
        {
            sheet.Position = from;
            sheet.EmissionRectExtents = extents;
            sheet.Emitting = IsActive;
            sheet.Lifetime = (shown.Height + 2 * Above) / (sheet.InitialVelocityMin * 0.95f);
        }
    }
}
