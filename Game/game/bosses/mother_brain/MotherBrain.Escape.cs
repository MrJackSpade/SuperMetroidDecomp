using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// The escape's beginning: the alarm, the warning written out, and the way out blown open.
/// </content>
public partial class MotherBrain
{
    /// <summary>One of the pieces thrown from the way out as it is blown open.</summary>
    /// <param name="Down">How far below the way out's place it starts, in pixels.</param>
    /// <param name="Rise">The speed down it starts with; up, where less than nothing.</param>
    protected internal sealed record DoorFragment(int Down, Pixels Rise);

    /// <summary>A piece of the way out in flight.</summary>
    /// <param name="sprite">The effect that shows it, made to be carried: it flies slower across and faster down each update.</param>
    /// <param name="updates">How many updates it flies.</param>
    protected internal sealed class FlyingFragment(Effect sprite, int updates)
    {
        /// <summary>The effect that shows it, whose place is where it is.</summary>
        public Effect Sprite { get; } = sprite;

        /// <summary>How many more updates it flies.</summary>
        public int Left { get; set; } = updates;
    }

    /// <summary>Where the dust and blasts go off at the way out, in the room, taken in turn.</summary>
    private readonly List<PixelPosition> _escapeDoorDust = [];

    /// <summary>The pieces the way out is blown into, all thrown at once.</summary>
    private readonly List<DoorFragment> _doorFragments = [];

    /// <summary>The pieces of the way out in flight now.</summary>
    private readonly List<FlyingFragment> _flyingFragments = [];

    /// <summary>The change to the terrain that opens the way out; null until her values are read.</summary>
    private PatchSequence? _escapeDoorChange;

    /// <summary>The number in <see cref="_escapeDoorDust"/> of the place the way out next bursts at.</summary>
    private int _nextDoorDust;

    /// <summary>Whether she has been told that the escape's warning is written out.</summary>
    private bool _escapeTextDone;

    /// <summary>A pause, the escape's music being loaded.</summary>
    private sealed class PauseBeforeEscape : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            motherBrain.HeadPosition = PixelPosition.FromWhole(0, 0);
            motherBrain.PhaseTimer = motherBrain.Values.BeforeAlarmUpdates;
            motherBrain._death.ChangeTo(new HoldBeforeEscape());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>Another short pause.</summary>
    private sealed class HoldBeforeEscape : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            motherBrain.PhaseTimer = motherBrain.Values.AlarmStartUpdates;
            motherBrain._death.ChangeTo(new StartEscape());
            motherBrain._again = true;
            return motherBrain._death.Current;
        }
    }

    /// <summary>The alarm begins: the music plays, the room shakes and what writes the warning out is told to.</summary>
    private sealed class StartEscape : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            if (motherBrain.EscapeMusic.Length > 0)
                motherBrain.Room.Sounds.RequestMusic(motherBrain.EscapeMusic);
            motherBrain.Room.ChangeShake(motherBrain.Values.AlarmShakeStrength, ShakeWay.Both, ShakeReach.Tiles);
            motherBrain.Room.RunShakeOn();
            motherBrain._escapeTextDone = false;
            motherBrain.Tell(motherBrain.ToldWhenEscapeBegins, "start");

            motherBrain._death.ChangeTo(new TypeOutEscapeText());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>The warning is written out.</summary>
    private sealed class TypeOutEscapeText : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.KeepShaking();
            // She waits until she is told the warning has been written out, or until what writes it has done.
            if (!motherBrain._escapeTextDone && motherBrain.ToldWhenEscapeBegins.Any(path => motherBrain.GetNode(path) is RoomSequence { IsRunning: true }))
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            // The door's dust goes on from the wait her last bursts left.
            motherBrain.PhaseTimer = motherBrain.Values.EscapeDoorBurstUpdates;
            motherBrain._death.ChangeTo(new EscapeDoorBursts());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>Dust and blasts go off at the way out, at the end of which the escape begins.</summary>
    private sealed class EscapeDoorBursts : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            Player samus = motherBrain.Room.Player;
            motherBrain.KeepShaking();
            motherBrain.BurstAtEscapeDoor();
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            if (((IDrained)samus).IsDrained)
                samus.Release();
            // What she tells records the escape as started.
            motherBrain.Tell(motherBrain.ToldOfRoom, "escape_begins");
            Escape.BeginLaid(motherBrain.Room.Session);
            motherBrain.RecordWon();
            motherBrain._escape.Begin(Escape.ZebesTimeOf(motherBrain.Room.Session));
            motherBrain._death.ChangeTo(new BlowUpEscapeDoor());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>The way out is blown open.</summary>
    private sealed class BlowUpEscapeDoor : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.KeepShaking();
            var flight = new Flight(motherBrain.Values.FragmentGravity, Drag: motherBrain.Values.FragmentDrag);
            foreach (DoorFragment piece in motherBrain._doorFragments)
            {
                if (motherBrain.Values.DoorFragmentEffect.Length == 0)
                    continue;
                PixelPosition at = PixelPosition.FromWhole(motherBrain.EscapeDoorPlace.X, motherBrain.EscapeDoorPlace.Y + piece.Down);

                // A piece slows and falls before it moves, so it is left with its speed already changed once. It holds
                // one of the room's places, and with none free it is not made.
                var thrown = new PixelVelocity(Pixels.FromWhole(motherBrain.Values.FragmentSpeedAcross), piece.Rise);
                Effect fragment = Effect.Carried(FrameTimeline.Read(motherBrain.Room.Content, motherBrain.Values.DoorFragmentEffect), at,
                    flight.After(thrown), flight, holdsPlace: true);
                if (motherBrain.Room.Spawn(fragment, from: motherBrain))
                    motherBrain._flyingFragments.Add(new FlyingFragment(fragment, motherBrain.Values.FragmentFlightUpdates));
            }

            // What she tells opens the door at the terrain's own turn, after Samus has moved, as the cartridge's escape
            // door is a room object her step asks for.
            motherBrain.Tell(motherBrain.ToldOfRoom, "way_out_opens");
            motherBrain._death.ChangeTo(new KeepEarthquakeGoing());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>All is done but the shaking, which she keeps going while Samus is in the room.</summary>
    private sealed class KeepEarthquakeGoing : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.KeepShaking();
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>
    /// The room does not stop shaking once the alarm has started: whenever something has given its shake a length
    /// and that has run out, it shakes on again with no length, with whatever look the room's shake has by then.
    /// </summary>
    protected virtual void KeepShaking()
    {
        if (Room.ShakeStrength == 0)
            Room.RunShakeOn();
    }

    /// <summary>Dust and blasts go off at the way out, at its places in turn.</summary>
    protected virtual void BurstAtEscapeDoor()
    {
        if (--_burstWait > 0 || _escapeDoorDust.Count == 0)
            return;
        _burstWait = Values.EscapeDoorBurstEvery;
        PixelPosition at = _escapeDoorDust[_nextDoorDust];
        _nextDoorDust = (_nextDoorDust + 1) % _escapeDoorDust.Count;
        Leave((Random.Draw().Number & 0xFFFF) < Values.EscapeDoorSmokeChance ? Values.SmokeEffect : Values.ExplosionEffect, at);
        Sound(Values.ExplosionSound, SoundPriority.Low);
    }

    /// <summary>The pieces of the way out fly into the room, slowing and falling, and end in dust.</summary>
    protected virtual void StepFlyingFragments()
    {
        foreach (FlyingFragment piece in _flyingFragments.ToList())
        {
            piece.Sprite.Fly();
            if (--piece.Left > 0)
                continue;
            // The piece is gone before its dust is left, which may so take the place it held.
            Room.Remove(piece.Sprite);
            _flyingFragments.Remove(piece);
            Leave(Values.DustEffect, piece.Sprite.Position - PixelOffset.FromWhole(0, Values.FragmentDustAbove));
        }
    }
}
