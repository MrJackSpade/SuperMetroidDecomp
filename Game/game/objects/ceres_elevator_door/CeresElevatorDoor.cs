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
public partial class CeresElevatorDoor : RoomObject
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

    /// <summary>What becomes of it, in order.</summary>
    protected internal enum Phase
    {
        /// <summary>It stands shut, until the station's self-destruct has begun.</summary>
        Intact,

        /// <summary>It is being blown apart, blast after blast.</summary>
        Exploding,

        /// <summary>It is gone, and only keeps the platform and the glow flickering.</summary>
        Destroyed,
    }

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

    /// <summary>What has become of it so far.</summary>
    private Phase _phase;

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

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        (_phase, _age) = (Phase.Intact, 0);
        _round = ColourSteps.Round(_glow, GlowStepUpdates, Name);
        Show(Values.BlockedPicture);
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        switch (_phase)
        {
            case Phase.Intact:
                Flicker();
                if (Room.Session.Progress.Has(StoryEvents.CeresSelfDestructStarted))
                    (_phase, _left, _blastIn, _blast) = (Phase.Exploding, ExplodingUpdates, 1, 0);
                break;

            case Phase.Exploding:
                if (--_left == 0)
                {
                    Show("");
                    _phase = Phase.Destroyed;
                    Room.Session.Progress.Record(StoryEvents.CeresElevatorDoorDestroyed);
                    break;
                }

                if (--_blastIn > 0)
                    break;
                _blastIn = BlastInterval;
                PixelPosition at = Position + Blasts[_blast];
                _blast = (_blast + 1) % Blasts.Length;
                // The blast is one of the enemies' shots on the cartridge: it holds one of the room's places while it
                // plays, and is not made with none free, though it is heard all the same.
                string effect = Room.Session.Random.Draw().Part(14, 2) == 0 ? Values.SmokeEffect : Values.ExplosionEffect;
                if (effect.Length > 0)
                    Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, effect), at, holdsPlace: true, staysWithin: Compatibility.EnemyView.Extent));
                if (Values.ExplosionSound.Length > 0)
                    Room.Session.Sounds.Request(Values.ExplosionSound, channel: "objects", from: this);
                break;

            case Phase.Destroyed:
                Flicker();
                break;

            default:
                throw new InvalidOperationException($"The elevator door has no phase {_phase}.");
        }

        _age++;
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
