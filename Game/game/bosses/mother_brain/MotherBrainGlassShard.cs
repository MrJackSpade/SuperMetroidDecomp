using Engine.Mods;
using System.Numerics;
using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A shard thrown as a pane of Mother Brain's glass bursts. It flies up and falls back through everything, and is gone
/// once it has fallen out of the room's top screen. Each update it may shed a sparkle somewhere about it. It shows its looks
/// (#5311) the cue "mother_brain_glass_shard_thrown" where it is thrown, and a look may draw it in its place by its data file's
/// name.
/// </summary>
[ModOverridable]
public partial class MotherBrainGlassShard : ValuedProjectile<MotherBrainGlassShardValues>
{
    /// <summary>Its speed, which its fall adds to.</summary>
    private PixelVelocity _speed;

    /// <inheritdoc/>
    /// <remarks>Its own data file: a look draws it by <c>draw_mother_brain_glass_shard</c> (#5311).</remarks>
    protected override string LookFile => DataFile;

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        if (Values.SparkleSpread < 2 || !BitOperations.IsPow2(Values.SparkleSpread))
            throw new InvalidOperationException($"A shard of Mother Brain's glass has a sparkle spread of {Values.SparkleSpread}, which is not a power of two.");
        // It moves itself, so that it sheds its sparkles from where it has just moved to.
        _speed = Velocity;
        Velocity = PixelVelocity.Zero;
        room.Shows("mother_brain_glass_shard_thrown", Position);
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        Position += _speed.OverOneUpdate;
        if (Position.Y.Whole >= Values.Bottom)
        {
            Leave(room);
            return;
        }

        _speed = _speed.WithY(_speed.Y + Pixels.FromNumber(Values.Gravity));
        // One update in four it sheds a sparkle: when the sixth and eleventh binary digits of a fresh number are both clear.
        GameRandom random = room.Session.Random;
        RandomDraw roll = random.Draw();
        if (roll.Part(5, 1) != 0 || roll.Part(10, 1) != 0)
            return;

        // With no place free among what the room's enemies launch and leave there is no sparkle, and no number is
        // drawn for where it would have lain.
        if (!room.HasFreePlace)
            return;
        int bits = BitOperations.Log2((uint)Values.SparkleSpread);
        int across = random.Draw().Part(0, bits) - Values.SparkleCentre, down = random.Draw().Part(0, bits) - Values.SparkleCentre;
        // The sparkle holds one of those places while it plays, as the cartridge's does.
        room.Spawn(Effect.Of(FrameTimeline.Read(room.Content, Values.SparkleEffect), Position + PixelOffset.FromWhole(across, down), holdsPlace: true));
    }
}
