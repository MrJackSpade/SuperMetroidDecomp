using Godot;

namespace Engine.World;

/// <summary>
/// The shapes a light can be cast in, made once and shared (the experiment of #3999): a soft round glow, and a cone
/// thrown forward from a point, as a lamp or a visor casts it. Each is white, its strength falling off smoothly to
/// nothing at its edge; a light gives it its colour.
/// </summary>
public static class LightPictures
{
    private static ImageTexture? _round;
    private static readonly Dictionary<float, ImageTexture> Cones = [];

    /// <summary>A round glow 256 pixels across, brightest at its middle.</summary>
    public static ImageTexture Round => _round ??= Make(256, 256, (x, y) =>
    {
        float apart = new Vector2(x - 127.5f, y - 127.5f).Length() / 128f;
        return Falloff(apart);
    });

    /// <summary>
    /// A cone 256 pixels long thrown rightward from the picture's middle, <paramref name="across"/> degrees wide,
    /// brightest along its middle and near its point; the picture's left half is empty. Its point is the middle, so a
    /// light casting it stands where the cone starts, and casts its shadows from there; a light turned turns it about
    /// its point. One is made for each width asked for, and kept.
    /// </summary>
    public static ImageTexture Cone(float across)
    {
        if (!Cones.TryGetValue(across, out ImageTexture? cone))
            Cones[across] = cone = Make(512, 512, (x, y) => ConeAt(x - 255.5f, y - 255.5f, Mathf.DegToRad(across / 2)));
        return cone;
    }

    /// <summary>A cone's strength at a place ahead of its point and across from its middle line, for a cone <paramref name="half"/> to each side.</summary>
    private static float ConeAt(float ahead, float aside, float half)
    {
        if (ahead <= 0)
            return 0;
        float along = new Vector2(ahead, aside).Length() / 256f;
        float across = Mathf.Abs(Mathf.Atan2(aside, ahead)) / half;
        return across >= 1 ? 0 : Falloff(along) * Falloff(across);
    }

    /// <summary>A strength from one at nothing apart to none at one apart, smooth at both ends.</summary>
    private static float Falloff(float apart) => apart >= 1 ? 0 : (1 - apart) * (1 - apart) * (1 + 2 * apart) * (1 - apart * 0.25f);

    private static ImageTexture Make(int width, int height, Func<int, int, float> strength)
    {
        var image = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float s = Math.Clamp(strength(x, y), 0f, 1f);
                image.SetPixel(x, y, new Color(s, s, s, s));
            }
        }

        return ImageTexture.CreateFromImage(image);
    }
}
