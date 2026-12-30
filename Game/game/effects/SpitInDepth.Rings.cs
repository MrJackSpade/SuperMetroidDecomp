using Engine.World.Effects;
using Engine.Content;
using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// The rings: a rinka's ring of fire and Mother Brain's blue ring.
/// </content>
public sealed partial class SpitInDepth
{
    /// <summary>The yellow a rinka's ring is drawn toward from its picture's own middle colour, six tenths of the way, while it is not recoloured.</summary>
    private static readonly Color RinkaYellow = new(1f, 0.85f, 0.2f);

    /// <summary>A rinka: its ring of fire alone, as large as its picture, turning slowly. How bright its light is.</summary>
    /// <param name="shown">The rinka's picture now, whose width the ring is made as wide as.</param>
    /// <param name="colours">The colours it is shown in.</param>
    /// <param name="recoloured">Whether they are not its picture's own, as of one frozen or flashing: it is then made no yellower.</param>
    /// <param name="flicker">How strong it flickers for this frame, about 1.</param>
    private float ShowRing(Texture2D shown, Colours colours, bool recoloured, float flicker)
    {
        _flame.Visible = false;
        _core.Visible = false;
        _shell.Visible = false;
        float size = ExtentOf(shown).X / RingAcross;
        _ring.Visible = true;
        _ring.Scale = new Vector3(size, size, size);
        _ring.Rotation = new Vector3(Mathf.Pi / 2 + 0.35f * Mathf.Sin(_age * 2.1f), 0.35f * Mathf.Cos(_age * 1.7f), 0);
        // Yellower than its picture's own fire (the owner's, 2026-12-01), but in the colours it is shown in while they
        // are changed, frozen or flashing from a hit (#4710).
        Tint(_ring, Shown(recoloured ? colours.Mid : colours.Mid.Lerp(RinkaYellow, 0.6f), flicker) with { A = 0.9f });
        // A ring and nothing in its middle: no soft glow over it, which filled the hole (the owner's: a "cheerio").
        _halo.Scale = Vector3.Zero;
        return 0.8f;
    }

    /// <summary>
    /// Mother Brain's blue ring: a thin hoop as large as its picture, white-hot along its middle, its edge boiling,
    /// tilting as it flies and shimmering, nothing in its middle. How bright its light is.
    /// </summary>
    /// <param name="shown">The blue ring's picture now, whose width the hoop is made as wide as.</param>
    /// <param name="colours">The colours it is shown in.</param>
    /// <param name="flicker">How strong it flickers for this frame, about 1.</param>
    private float ShowBlueRing(Texture2D shown, Colours colours, float flicker)
    {
        _flame.Visible = false;
        _core.Visible = false;
        _shell.Visible = false;
        float size = ExtentOf(shown).X / RingAcross;
        _ring.Visible = true;
        _ring.Scale = new Vector3(size, size, size);
        _ring.Rotation = new Vector3(Mathf.Pi / 2 + 0.45f * Mathf.Sin(_age * 3.1f), 0.3f * Mathf.Cos(_age * 2.3f), _age * 0.8f);
        Tint(_ring, Shown(colours.Mid, 0.75f * flicker) with { A = 0.85f });
        _glint.Visible = true;
        Tint(_glint, Shown(colours.Hot.Lerp(Colors.White, 0.6f), 0.7f * flicker) with { A = 0.9f });
        // A hoop and nothing in its middle: no soft glow over it to fill the hole.
        _halo.Scale = Vector3.Zero;
        return 0.6f + 0.04f * ExtentOf(shown).X;
    }

    /// <summary>How wide the ring's torus stands at its own size, in game pixels: its outer radius twice.</summary>
    private const float RingAcross = 11.2f;
}
