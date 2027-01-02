using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Objects;

/// <summary>
/// The blocked way to Ceres's elevator. It stands shut until the station's self-destruct has begun; then it is
/// blown apart, blast after blast, and once it is gone the shaft is free to tilt and the elevator to take Samus.
/// While it is whole, and again once it is gone, it keeps the elevator's platform and the room's glow flickering.
/// </summary>
/// <remarks>
/// Its data names its picture, "blocked"; its blasts' effects, "explosion" and "smoke"; its "explosion_sound"; and
/// the steps of the room's "glow", in order, each a change of colours, place by place, shown on the room's terrain,
/// the floor and the floor's parts. The floor it is given has a part named "Platform".
/// </remarks>
[ModOverridable]
public partial class CeresElevatorDoor : RoomObject, Rooms.IShownAtRest
{
    /// <inheritdoc/>
    public override CeresElevatorDoorValues Values => (CeresElevatorDoorValues)base.Values;

    /// <inheritdoc/>
    protected override CeresElevatorDoorValues NewValues() => new();

    /// <summary>The shaft's picture, whose platform and glow it keeps flickering.</summary>
    [Export]
    public virtual NodePath Floor { get; set; } = new();

    /// <summary>The platform's two pictures.</summary>
    [Export]
    public virtual Godot.Collections.Array<string> PlatformPictures { get; set; } = [];

    /// <summary>How many updates it takes to blow apart, and how many pass between blasts.</summary>
    private const int ExplodingUpdates = 49, BlastInterval = 5;

    /// <summary>How many updates each step of the room's glow is held.</summary>
    private const int GlowStepUpdates = 8;

    /// <summary>The steps of the room's glow, in order.</summary>
    private ColourChange[] _glow = [];

    /// <summary>The glow going round its steps, by its own count of updates; none before it is in a room.</summary>
    private ColourSteps? _round;

    /// <summary>Where its blasts go off, from where it stands, in turn.</summary>
    private static readonly PixelOffset[] Blasts =
    [
        PixelOffset.FromWhole(2, 12), PixelOffset.FromWhole(-2, 22), PixelOffset.FromWhole(0, 4), PixelOffset.FromWhole(-4, -8),
    ];

    /// <summary>What has become of it so far, each stage of it a state of its own.</summary>
    private readonly StateMachine<CeresElevatorDoor> _phase;

    /// <summary>Makes it, in the first of its stages.</summary>
    public CeresElevatorDoor()
    {
        _phase = new StateMachine<CeresElevatorDoor>(this, new Intact());
    }

    /// <summary>How many updates it has played, by which the platform's picture and the glow's step are chosen.</summary>
    private int _age;

    /// <summary>How many updates of its blowing apart are left.</summary>
    private int _left;

    /// <summary>How many updates there are until its next blast.</summary>
    private int _blastIn;

    /// <summary>Which of <see cref="Blasts"/> the next blast goes off at.</summary>
    private int _blast;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _glow = [.. Values.Glow.Select(ColourChange.From)];
        if (_glow.Length == 0)
            throw new InvalidDataException("The Ceres elevator door must be given at least one step of the room's glow.");
    }

    /// <summary>What it shows as its room is entered: its picture blocking the way.</summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>The picture, on each of its visuals.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        return [.. GetChildren().OfType<ActorVisual>().Select(visual => Rooms.RestPicture.Of(content, visual, new TimelineStep(Values.BlockedPicture, 1, [])))];
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _age = 0;
        _phase.ChangeTo(new Intact());
        _round = ColourSteps.Round(_glow, GlowStepUpdates, Name);
        Show(Values.BlockedPicture);
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        _phase.Step();

        _age++;
    }

    /// <summary>It stands shut, until the station's self-destruct has begun.</summary>
    private sealed class Intact : State<CeresElevatorDoor>
    {
        /// <inheritdoc/>
        public override State<CeresElevatorDoor> Step(CeresElevatorDoor door)
        {
            door.Flicker();
            if (door.Room.Progress.Has(StoryEvents.CeresSelfDestructStarted))
            {
                (door._left, door._blastIn, door._blast) = (ExplodingUpdates, 1, 0);
                door._phase.ChangeTo(new Exploding());
            }
            return door._phase.Current;
        }
    }

    /// <summary>It is being blown apart, blast after blast.</summary>
    private sealed class Exploding : State<CeresElevatorDoor>
    {
        /// <inheritdoc/>
        public override State<CeresElevatorDoor> Step(CeresElevatorDoor door)
        {
            if (--door._left == 0)
            {
                door.Show("");
                door._phase.ChangeTo(new Destroyed());
                door.Room.Progress.Record(StoryEvents.CeresElevatorDoorDestroyed);
                return door._phase.Current;
            }

            if (--door._blastIn > 0)
                return door._phase.Current;
            door._blastIn = BlastInterval;
            PixelPosition at = door.Position + Blasts[door._blast];
            door._blast = (door._blast + 1) % Blasts.Length;
            // The blast is one of the enemies' shots on the cartridge: it holds one of the room's places while it
            // plays, and is not made with none free, though it is heard all the same.
            string effect = door.Room.Random.Draw().Part(14, 2) == 0 ? door.Values.SmokeEffect : door.Values.ExplosionEffect;
            if (effect.Length > 0)
                Compatibility.EnemyEffects.Leave(door.Room, effect, at);
            if (door.Values.ExplosionSound.Length > 0)
                door.Room.Sounds.Request(door.Values.ExplosionSound, channel: "objects", from: door);
            return door._phase.Current;
        }
    }

    /// <summary>It is gone, and only keeps the platform and the glow flickering.</summary>
    private sealed class Destroyed : State<CeresElevatorDoor>
    {
        /// <inheritdoc/>
        public override State<CeresElevatorDoor> Step(CeresElevatorDoor door)
        {
            door.Flicker();
            return door._phase.Current;
        }
    }

    /// <summary>Shows the platform and the glow as they are this update.</summary>
    protected virtual void Flicker()
    {
        TurningFloor floor = GetNode(Floor) as TurningFloor
            ?? throw new InvalidOperationException($"The elevator door \"{Name}\" is to light \"{Floor}\", but that is no turning floor.");
        if (PlatformPictures.Count > 0)
            floor.ShowPart("Platform", PlatformPictures[_age / 2 % PlatformPictures.Count]);

        // The glow is a change of the room's colours, laid over its terrain and its floor with what is shown on it.
        ColourSteps round = _round ?? throw new InvalidOperationException($"The elevator door \"{Name}\" is in no room.");
        if (!round.GoTo(_age))
            return;
        IEnumerable<IRecoloured> shown = floor.FindChildren("*", owned: false).OfType<IRecoloured>().Prepend(floor).Prepend(Room.Terrain);
        foreach (IRecoloured target in shown)
            round.Now.ShowOn(target, Name);
    }

    /// <summary>Shows a picture on every visual it has.</summary>
    /// <param name="picture">Where the picture lies in the assets tree; empty for none, once it is gone.</param>
    protected virtual void Show(string picture)
    {
        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>())
            visual.Show(picture);
    }
}
