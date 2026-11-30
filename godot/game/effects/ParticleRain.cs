using Engine.Collision;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Rain on the surface of Zebes, as falling drops (the experiment of #3999, in place of the cartridge's tiled rain
/// picture): streaks in two sheets, a nearer one fast and bright and a further one slower and fainter, driven a little
/// sideways by the wind, falling through the room across whatever the display shows. A drop that comes down onto
/// solid ground stops there and splashes: a few droplets thrown up and out that fall back. The drops are lit by the
/// room's lights like anything else in it. Where they start is chosen by a generator of the effect's own, never the
/// game's random number. Presentation alone: nothing of play reads it.
/// </summary>
public partial class ParticleRain : RoomEffect
{
    /// <summary>One falling drop: where its tip is, how fast it falls, and whether it is of the nearer sheet.</summary>
    private struct Drop
    {
        public Vector2 At;
        public float Speed;
        public bool Near;
    }

    /// <summary>One droplet of a splash: where it is, how it moves, and how long it has left.</summary>
    private struct Droplet
    {
        public Vector2 At;
        public Vector2 Moving;
        public float Left;
    }

    /// <summary>How many drops of each sheet fall at once.</summary>
    private const int NearDrops = 340, FarDrops = 240;

    /// <summary>How far the wind carries a drop across for each pixel it falls.</summary>
    private const float Wind = 0.16f;

    /// <summary>How fast each sheet falls, in pixels a second, and how long its streaks are.</summary>
    private const float NearSpeed = 560, FarSpeed = 380, NearLength = 12, FarLength = 7;

    /// <summary>How far above the display and past its sides the drops start, in pixels.</summary>
    private const int Above = 40, Aside = 48;

    /// <summary>How droplets fall back, in pixels a second each second, and how long one lasts at most, in seconds.</summary>
    private const float DropletFall = 420, DropletLife = 0.32f;

    private static readonly Color NearColour = new(0.8f, 0.86f, 1f, 0.75f);
    private static readonly Color FarColour = new(0.7f, 0.76f, 0.92f, 0.4f);

    private readonly Random _chance = new();
    private readonly Drop[] _drops = new Drop[NearDrops + FarDrops];
    private readonly List<Droplet> _droplets = [];
    private Room? _room;
    private bool _started;

    /// <inheritdoc/>
    protected override void OnSetup(Room room)
    {
        _room = room;
        _started = false;
        _droplets.Clear();
        ZIndex = RoomDepth.Overlay;
        ZAsRelative = false;
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_room is not { } room)
            return;
        PixelRect shown = room.Session.Shown.RectOf(room.Session.Camera);
        float seconds = (float)delta;
        if (!_started)
        {
            // The first drops are spread down the whole display, as though it had been raining all along.
            for (int i = 0; i < _drops.Length; i++)
                _drops[i] = NewDrop(shown, i < NearDrops, anywhere: true);
            _started = true;
        }

        for (int i = 0; i < _drops.Length; i++)
        {
            ref Drop drop = ref _drops[i];
            Vector2 next = drop.At + new Vector2(Wind, 1) * (drop.Speed * seconds);
            // A drop that starts within solid ground (above the display, in a ceiling of rock) is not rain anyone sees:
            // it starts again, unseen. One that comes down onto ground splashes there.
            if (IsSolidAt(room, drop.At))
            {
                drop = NewDrop(shown, drop.Near, anywhere: false);
                continue;
            }

            if (IsActive && HitsGround(room, drop.At, next) is { } ground)
            {
                Splash(ground, drop.Near);
                drop = NewDrop(shown, drop.Near, anywhere: false);
                continue;
            }

            drop.At = next;
            if (drop.At.Y > shown.Top + shown.Height + Above || drop.At.X > shown.Left + shown.Width + Aside || drop.At.X < shown.Left - Aside)
                drop = NewDrop(shown, drop.Near, anywhere: false);
        }

        for (int i = _droplets.Count - 1; i >= 0; i--)
        {
            Droplet droplet = _droplets[i];
            droplet.Left -= seconds;
            droplet.Moving += new Vector2(0, DropletFall * seconds);
            droplet.At += droplet.Moving * seconds;
            if (droplet.Left <= 0)
                _droplets.RemoveAt(i);
            else
                _droplets[i] = droplet;
        }

        QueueRedraw();
    }

    /// <summary>Whether a place in the room is in solid ground; outside the room nothing is.</summary>
    private static bool IsSolidAt(Room room, Vector2 at)
    {
        Terrain terrain = room.Terrain;
        int x = (int)Math.Floor(at.X), y = (int)Math.Floor(at.Y);
        return x >= 0 && y >= 0 && x < terrain.WidthInPixels && y < terrain.HeightInPixels
            && terrain.IsSolidIn(new PixelRect(x, y, 1, 1), SlopeTreatment.Climb);
    }

    /// <summary>
    /// Where a drop going from <paramref name="from"/> to <paramref name="to"/> first comes onto solid ground, a pixel
    /// at a time down its way; none where it meets none, or is outside the room.
    /// </summary>
    private static Vector2? HitsGround(Room room, Vector2 from, Vector2 to)
    {
        int steps = Math.Max(1, (int)Math.Ceiling(to.Y - from.Y));
        for (int step = 1; step <= steps; step++)
        {
            Vector2 at = from.Lerp(to, (float)step / steps);
            if (IsSolidAt(room, at))
                return new Vector2(at.X, (float)Math.Floor(at.Y));
        }

        return null;
    }

    /// <summary>A splash where a drop came down: a few droplets thrown up and out, the nearer sheet's more and higher.</summary>
    private void Splash(Vector2 at, bool near)
    {
        int count = near ? 4 : 2;
        float strength = near ? 1f : 0.6f;
        for (int i = 0; i < count; i++)
        {
            float across = ((float)_chance.NextDouble() * 2 - 1) * 70 * strength;
            float up = -(60 + (float)_chance.NextDouble() * 90) * strength;
            _droplets.Add(new Droplet
            {
                At = at + new Vector2(0, -1),
                Moving = new Vector2(across + Wind * 120, up),
                Left = DropletLife * (0.5f + (float)_chance.NextDouble() * 0.5f),
            });
        }
    }

    /// <summary>A new drop: above the display, or anywhere down it at the start.</summary>
    private Drop NewDrop(PixelRect shown, bool near, bool anywhere)
    {
        float x = shown.Left - Aside - (shown.Height + Above) * Wind + (float)_chance.NextDouble() * (shown.Width + 2 * Aside + (shown.Height + Above) * Wind);
        float y = anywhere
            ? shown.Top - Above + (float)_chance.NextDouble() * (shown.Height + Above)
            : shown.Top - Above - (float)_chance.NextDouble() * Above * 2;
        float speed = (near ? NearSpeed : FarSpeed) * (0.9f + (float)_chance.NextDouble() * 0.2f);
        return new Drop { At = new Vector2(x, y), Speed = speed, Near = near };
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (!IsActive || !_started)
            return;
        var at = new Vector2(Position.X, Position.Y);
        foreach (Drop drop in _drops)
        {
            float length = drop.Near ? NearLength : FarLength;
            Vector2 tip = drop.At - at;
            DrawLine(tip - new Vector2(Wind, 1).Normalized() * length, tip, drop.Near ? NearColour : FarColour, 1f);
        }

        foreach (Droplet droplet in _droplets)
        {
            float fade = Math.Clamp(droplet.Left / DropletLife * 1.6f, 0f, 1f);
            DrawRect(new Rect2(droplet.At - at - new Vector2(0.5f, 0.5f), new Vector2(1, 1)), NearColour with { A = NearColour.A * fade });
        }
    }
}
