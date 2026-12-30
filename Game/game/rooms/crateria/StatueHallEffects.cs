using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Rooms.Crateria;

/// <summary>
/// What the golden statue's hall leaves in its room: the light that gathers at the eyes of a guardian being let go, the
/// sparks it bursts into, the tails they leave and the splashes they make, the spirit that rises out of the room, and
/// the dust the sinking statue raises. The hall (<see cref="TourianStatueHall"/>) says when each begins and gives each
/// its update; how each then goes is here.
/// </summary>
/// <remarks>
/// Each is one of the enemies' shots on the cartridge, so each holds one of the room's places for what enemies launch,
/// and one the room has no place for is not made. The sparks and the dust are thrown by the game's random number.
/// </remarks>
internal sealed class StatueHallEffects
{
    /// <summary>The lights gathering at guardians' eyes: where each is, how many updates until it bursts, and the guardian's data, whose effects it bursts into.</summary>
    private readonly List<(PixelPosition At, int Left, StatueData Of)> _glows = [];

    /// <summary>The sparks in flight: each with how many updates it has flown, and the data of the guardian whose light it burst from.</summary>
    private readonly List<(Effect Spark, int Age, StatueData Of)> _sparks = [];

    /// <summary>How a spark flies: pulled down a sixteenth of a pixel faster each update, once it has moved.</summary>
    private static Flight SparkFlight => new(Pixels.FromNumber(0.0625));

    /// <summary>The tails sparks have left behind them, and how many updates each has been there, by which it drops.</summary>
    private readonly List<(Effect Tail, int Age)> _tails = [];

    /// <summary>The spirits rising out of the room.</summary>
    private readonly List<Effect> _souls = [];

    /// <summary>How a spirit flies: half a pixel faster upward each update, once it has moved, with no limit.</summary>
    private static Flight SoulFlight => new(-Pixels.FromNumber(0.5));

    /// <summary>
    /// What holds the place of each puff of the sinking statue's dust for as long as the dust is raised: on the
    /// cartridge each puff is one of the enemies' shots that throws itself again each round. Only those the room had a
    /// place for are here, and only they are raised.
    /// </summary>
    private readonly List<Effect> _dustHolds = [];

    /// <summary>How many more rounds of dust the sinking statue raises.</summary>
    private int _dustRoundsLeft;

    /// <summary>How many updates until the next round of dust.</summary>
    private int _dustWait;

    /// <summary>Where the sinking statue's dust is thrown from.</summary>
    private static PixelPosition DustAt => PixelPosition.FromWhole(128, 188);

    /// <summary>Forgets everything left in the room and the dust's count, as the hall begins.</summary>
    public void StartOver()
    {
        (_dustRoundsLeft, _dustWait) = (0, 0);
        _glows.Clear();
        _sparks.Clear();
        _tails.Clear();
        _souls.Clear();
        _dustHolds.Clear();
    }

    /// <summary>
    /// A light gathers at a guardian's eyes. It is the light that bursts, so one the room has no place for bursts into
    /// nothing.
    /// </summary>
    /// <param name="room">The hall the light is left in.</param>
    /// <param name="data">The hall's data, which says how long the light lasts before it bursts.</param>
    /// <param name="statue">The guardian's data, which names its effects.</param>
    /// <param name="eye">Where its eyes are in the room.</param>
    public void GatherLight(Room room, StatueHallData data, StatueData statue, PixelPosition eye)
    {
        if (Leave(room, statue.EyeGlow, eye) is not null)
            _glows.Add((eye, data.EyeGlowUpdates, statue));
    }

    /// <summary>A guardian's spirit leaves it, and begins to rise.</summary>
    /// <param name="room">The hall the spirit is left in.</param>
    /// <param name="statue">The guardian's data, which names its effects.</param>
    /// <param name="eye">Where its eyes are in the room.</param>
    public void ReleaseSpirit(Room room, StatueData statue, PixelPosition eye)
    {
        if (Carry(room, statue.Soul, eye, new PixelVelocity(Pixels.Zero, Pixels.FromWhole(-4)), SoulFlight) is { } soul)
            _souls.Add(soul);
    }

    /// <summary>Plays one update of the lights, sparks, tails and spirits the guardians have let out.</summary>
    /// <param name="room">The hall they are in, whose water the sparks splash in.</param>
    /// <param name="data">The hall's data, which names the sound of a light's bursting and says how many sparks it bursts into.</param>
    public void Step(Room room, StatueHallData data)
    {
        for (int index = _glows.Count - 1; index >= 0; index--)
        {
            (PixelPosition at, int left, StatueData of) = _glows[index];
            if (--left > 0)
            {
                _glows[index] = (at, left, of);
                continue;
            }

            // The light bursts: the room shakes, and its sparks fly up and out.
            _glows.RemoveAt(index);
            room.Sounds.Request(data.ReleaseSound, channel: "room");
            room.SustainShake(1, data.ShakeUpdates, ShakeWay.Down, ShakeReach.Tiles);
            for (int spark = 0; spark < data.Sparks; spark++)
            {
                // A spark the room has no place for is not made, and draws no number for its way.
                if (of.Particle.Length == 0 || !room.HasFreePlace)
                    continue;
                // Across a pixel and up four at the peak, each by the cartridge's sine in 256ths with nothing dropped.
                int angle = room.Random.Draw().Part(0, 6) - 32;
                var speed = new PixelVelocity(CartridgeAngles.From256ths(CartridgeAngles.SignedSine(angle)),
                    CartridgeAngles.From256ths(4 * CartridgeAngles.SignedSine(angle - Turns.PerTurn / 4)));
                if (Carry(room, of.Particle, at, speed, SparkFlight) is { } made)
                    _sparks.Add((made, 0, of));
            }
        }

        Pixels? surface = room.Liquid?.Surface;
        for (int index = _sparks.Count - 1; index >= 0; index--)
        {
            (Effect spark, int age, StatueData from) = _sparks[index];
            bool wasUnder = surface is { } before && spark.Position.Y >= before;
            spark.Fly();
            bool isUnder = surface is { } after && spark.Position.Y >= after;
            if (wasUnder != isUnder && surface is { } line)
                Leave(room, from.Splash, new PixelPosition(spark.Position.X, line - Pixels.FromWhole(4)));

            // Every twelfth update, half-way through its turn, a spark leaves a tail behind it.
            if (age % 12 == 6 && Leave(room, from.Tail, spark.Position) is { } tail)
                _tails.Add((tail, 0));
            if (spark.Position.Y.Whole >= 256)
            {
                room.Remove(spark);
                _sparks.RemoveAt(index);
                continue;
            }

            _sparks[index] = (spark, age + 1, from);
        }

        for (int index = _tails.Count - 1; index >= 0; index--)
        {
            (Effect tail, int age) = _tails[index];
            age++;
            int drop = age switch { 4 => 8, 8 => 4, 12 => 2, _ => 0 };
            tail.Position += PixelOffset.FromWhole(0, drop);
            if (age >= 16)
                _tails.RemoveAt(index);
            else
                _tails[index] = (tail, age);
        }

        for (int index = _souls.Count - 1; index >= 0; index--)
        {
            Effect soul = _souls[index];
            soul.Fly();
            if (soul.Position.Y.IsNegative)
            {
                room.Remove(soul);
                _souls.RemoveAt(index);
            }
        }
    }

    /// <summary>
    /// The statue begins to sink: the dust is to be raised as many rounds as the data says, the first on the dust's next
    /// update, and its puffs take their places once, for every round they are raised.
    /// </summary>
    /// <param name="room">The hall, whose places for what enemies launch the puffs take.</param>
    /// <param name="data">The hall's data, which says how many rounds and how many puffs.</param>
    public void BeginDust(Room room, StatueHallData data)
    {
        (_dustRoundsLeft, _dustWait) = (data.DustRounds, 0);
        for (int puff = 0; puff < data.DustPuffs; puff++)
        {
            Effect hold = Effect.HoldingPlace(DustAt);
            if (room.Spawn(hold))
                _dustHolds.Add(hold);
        }
    }

    /// <summary>
    /// Plays one update of the dust the sinking statue raises: so many puffs at a time, each thrown a chance distance
    /// from under the statue, and again as often as its data says, a puff's length apart. Only the puffs that hold a
    /// place are raised, and as the last round ends they give their places back.
    /// </summary>
    /// <param name="room">The hall the puffs are left in, whose game's random number throws them.</param>
    /// <param name="data">The hall's data, which names the dust's timeline and says how it is thrown.</param>
    public void StepDust(Room room, StatueHallData data)
    {
        if (_dustHolds.Count == 0 || --_dustWait > 0)
            return;
        if (_dustRoundsLeft == 0)
        {
            foreach (Effect hold in _dustHolds)
                room.Remove(hold);
            _dustHolds.Clear();
            return;
        }

        _dustRoundsLeft--;
        _dustWait = data.DustUpdates;
        DustScatterData scatter = data.DustScatter;
        FrameTimeline dust = FrameTimeline.Read(room.Content, data.Dust);
        for (int puff = 0; puff < _dustHolds.Count; puff++)
        {
            PixelOffset thrown = room.Random.Scatter(scatter.Width, scatter.Height, scatter.MiddleX, scatter.MiddleY);
            room.Spawn(Effect.Of(dust, DustAt + thrown));
        }
    }

    /// <summary>Leaves one of a guardian's effects in the room, where its data names one and the room has a place for it.</summary>
    /// <param name="room">The hall it is left in.</param>
    /// <param name="file">The data file of the effect's timeline; none where it is empty.</param>
    /// <param name="at">Where it is left.</param>
    /// <returns>The effect; null where the data names none or the room had no place for it.</returns>
    private static Effect? Leave(Room room, string file, PixelPosition at) =>
        // Each is one of the enemies' shots on the cartridge: it holds one of the room's places, and with none free it is
        // not made.
        file.Length == 0 ? null : EnemyEffects.LeaveWhereverSeen(room, file, at);

    /// <summary>
    /// Leaves one of a guardian's effects that flies, as <see cref="Leave"/> leaves one that stays: it holds one of the
    /// room's places and plays on wherever the view is, and it is moved only as the hall gives it its update
    /// (<see cref="Effect.Fly"/>).
    /// </summary>
    /// <param name="room">The hall it is left in.</param>
    /// <param name="file">The data file of the effect's timeline; none where it is empty.</param>
    /// <param name="at">Where it is left.</param>
    /// <param name="speed">The speed it sets off with.</param>
    /// <param name="flight">How it flies.</param>
    /// <returns>The effect; null where the data names none or the room had no place for it.</returns>
    private static Effect? Carry(Room room, string file, PixelPosition at, PixelVelocity speed, Flight flight)
    {
        if (file.Length == 0)
            return null;
        Effect effect = Effect.Carried(FrameTimeline.Read(room.Content, file), at, speed, flight, holdsPlace: true);
        return room.Spawn(effect) ? effect : null;
    }
}
