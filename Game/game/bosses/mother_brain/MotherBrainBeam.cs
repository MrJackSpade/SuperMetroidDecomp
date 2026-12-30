using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Mother Brain's great beam as it is drawn (#4711): a ray from her mouth in the colour of the rainbow it is at, laid
/// over what lies behind it as a deep tint the room shows through. It is a light itself: nothing lights it, and it
/// throws its own light on the room along its length, in its own colour. Presentation alone: nothing of play reads
/// it.
/// </summary>
public partial class MotherBrainBeam : Polygon2D
{
    /// <summary>How far along the beam from her mouth its lamps stand, in pixels.</summary>
    private float[] _lampsAt = [];

    /// <summary>How strong each of its lamps is, at the full share of light given.</summary>
    private float _lampEnergy;

    /// <summary>
    /// How much of what lies behind it its colour covers: a colour added onto the room was paled by the room's own grey,
    /// and the owner wanted it deeper ("MORE SATURATION", 2026-12-07), but the room still shows through it.
    /// </summary>
    private float _covers;

    /// <summary>The narrowest a lamp's light is spread, in pixels across, where the beam is no wider than a line.</summary>
    private float _narrowestLamp;

    /// <summary>How far past the beam's own width its light is thrown, as a share of that width.</summary>
    private float _throw;

    /// <summary>The lamps that throw its light on the room, one for each place of <see cref="_lampsAt"/>, made as it is given its numbers.</summary>
    private PointLight2D[] _lamps = [];

    /// <summary>Hides it until it is first shown, and has nothing light it.</summary>
    public override void _Ready()
    {
        Visible = false;
        Material = new CanvasItemMaterial
        {
            LightMode = CanvasItemMaterial.LightModeEnum.Unshaded,
        };
    }

    /// <summary>
    /// Takes its numbers of Mother Brain's values, as she reads them, and makes its lamps, off: it has no data file of
    /// its own. Nothing shows it or stops it before then.
    /// </summary>
    /// <param name="values">Her values, which say where its lamps stand, how strong and how wide they are, and how much it covers.</param>
    public void Take(MotherBrainValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        (_lampsAt, _lampEnergy, _covers, _narrowestLamp, _throw) =
            (values.BeamLampsAt, values.BeamLampEnergy, values.BeamCovers, values.BeamNarrowestLamp, values.BeamLightThrow);
        _lamps = new PointLight2D[_lampsAt.Length];
        for (int at = 0; at < _lamps.Length; at++)
        {
            var lamp = new PointLight2D { Name = $"Lamp{at}", Texture = LightPictures.Round, Enabled = false };
            GlowLight.Throw(lamp);
            AddChild(lamp);
            _lamps[at] = lamp;
        }
    }

    /// <summary>
    /// Shows it as the ray from <paramref name="mouth"/> between its edges' far ends <paramref name="left"/> and
    /// <paramref name="right"/>, in <paramref name="colour"/>, with the room's light as <paramref name="light"/> has it.
    /// </summary>
    /// <param name="mouth">Where the beam leaves her, from her body's place, in pixels.</param>
    /// <param name="left">The far end of one of its edges, from her body's place, in pixels.</param>
    /// <param name="right">The far end of its other edge.</param>
    /// <param name="colour">The colour of the beam and of its light; how clear it is makes no difference.</param>
    /// <param name="light">The world's light, which says how much of a light's strength is given.</param>
    public void Show(Vector2 mouth, Vector2 left, Vector2 right, Color colour, WorldLight light)
    {
        ArgumentNullException.ThrowIfNull(light);
        Visible = true;
        Polygon = [mouth, left, right];
        Color = colour with { A = _covers };
        Vector2 far = (left + right) / 2;
        float reach = (far - mouth).Length();
        Vector2 along = (far - mouth) / reach;
        float widening = (right - left).Length() / reach;
        for (int at = 0; at < _lamps.Length; at++)
        {
            PointLight2D lamp = _lamps[at];
            lamp.Position = mouth + along * _lampsAt[at];
            float across = Math.Max(widening * _lampsAt[at], _narrowestLamp) * _throw;
            lamp.TextureScale = across / LightPictures.Round.GetWidth();
            lamp.Color = colour;
            lamp.Energy = _lampEnergy * light.Given;
            lamp.Enabled = true;
        }
    }

    /// <summary>Shows nothing of it: the beam has stopped, and its light with it.</summary>
    public void Stop()
    {
        Visible = false;
        foreach (PointLight2D lamp in _lamps)
            lamp.Enabled = false;
    }
}
