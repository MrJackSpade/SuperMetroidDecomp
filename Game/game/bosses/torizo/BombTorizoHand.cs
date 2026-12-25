using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The statue hand that holds an item out to Samus, on the cartridge the Bombs. Once <see cref="CrumblesWhen"/> holds it
/// crumbles away piece by piece, and when the last piece has gone Bomb Torizo wakes.
/// </summary>
/// <remarks>
/// Its data lists its "crumble": each step's "picture", how many "updates" it shows for, and the "fragment" thrown as
/// it begins, which may be empty; and its "fragments" by name, each with where it starts from the hand's place ("x",
/// "y") and the data file of its "shot". The hand's place is the top left of the block it fills. Its solid
/// colliders "Fingers" and "Palm" are what Samus can stand on until a step that shows no picture, the hand cleared
/// away, begins. They stand as part of the room, as the cartridge's hand is blocks of it: a move stopped by them is
/// stopped as by a wall, and reaches what lies beside them, the Bombs above the palm among it.
/// </remarks>
[ModOverridable]
public partial class BombTorizoHand : RoomObject
{
    /// <inheritdoc/>
    public override BombTorizoHandValues Values => (BombTorizoHandValues)base.Values;

    /// <inheritdoc/>
    protected override BombTorizoHandValues NewValues() => new();

    /// <summary>What has it crumble: that Samus has the Bombs, or in a randomizer game that she has taken what it holds (#5007).</summary>
    [Export]
    public virtual Condition? CrumblesWhen { get; set; }

    /// <summary>How far it has come toward crumbling away.</summary>
    protected internal enum Stage
    {
        /// <summary>Its first update in the room, on which it does nothing.</summary>
        Starting,

        /// <summary>Its second, after which it looks for what has it crumble.</summary>
        Arming,

        /// <summary>It holds out its item until what has it crumble is so.</summary>
        Resting,

        /// <summary>It crumbles, a step at a time.</summary>
        Crumbling,
    }

    /// <summary>One step of its crumbling.</summary>
    /// <param name="Picture">The picture it shows; empty once the hand is cleared away.</param>
    /// <param name="Updates">How many updates the step lasts.</param>
    /// <param name="Fragment">The name of the piece thrown as it begins; empty for none.</param>
    protected internal sealed record CrumbleStep(string Picture, int Updates, string Fragment);

    /// <summary>A piece that breaks off it.</summary>
    /// <param name="X">How far right of the hand's place it starts, in pixels.</param>
    /// <param name="Y">How far below the hand's place it starts, in pixels.</param>
    /// <param name="Shot">The data file of the shot it falls as.</param>
    protected internal sealed record Fragment(int X, int Y, string Shot);

    /// <summary>The steps of its crumbling, in order.</summary>
    private readonly List<CrumbleStep> _crumble = [];

    /// <summary>The pieces that break off it, by name.</summary>
    private readonly Dictionary<string, Fragment> _fragments = new(StringComparer.Ordinal);

    /// <summary>How far it has come toward crumbling away.</summary>
    private Stage _stage;

    /// <summary>The number in <see cref="_crumble"/> of the step it is at; -1 before the first.</summary>
    private int _step;

    /// <summary>How many more updates that lasts.</summary>
    private int _hold;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _crumble.Clear();
        _crumble.AddRange(Values.Crumble.Select(step => new CrumbleStep(step.Picture, step.Updates, step.Fragment)));
        if (_crumble.Count == 0)
            throw new InvalidDataException("The Bomb Torizo's hand must be given at least one step of its crumbling.");
        _fragments.Clear();
        foreach ((string name, BombTorizoFragmentData fragment) in Values.Fragments)
            _fragments[name] = new Fragment(fragment.X, fragment.Y, fragment.Shot);
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _stage = Stage.Starting;
        _step = -1;
        _hold = 0;
        ShowPicture(_crumble[0].Picture);
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        Condition crumbles = CrumblesWhen ?? throw new InvalidOperationException($"The Torizo's hand \"{Name}\" is not told when to crumble.");
        if (_stage == Stage.Resting && crumbles.IsTrue(Room))
        {
            foreach (Torizo torizo in Room.Enemies.OfType<Torizo>())
                torizo.ShowLook(Values.DebrisLook);
            _stage = Stage.Crumbling;
            _hold = 1;
        }

        if (_hold > 0 && --_hold > 0)
            return;

        switch (_stage)
        {
            case Stage.Starting:
                _stage = Stage.Arming;
                break;

            case Stage.Arming:
                _stage = Stage.Resting;
                break;

            case Stage.Resting:
                break;

            case Stage.Crumbling:
                if (++_step >= _crumble.Count)
                {
                    // The hand asks for the waking music as it goes; the Torizo asks for it again when it sees the hand gone.
                    Room.Session.Sounds.RequestMusic(Music.TorizoAwakening);
                    Room.Remove(this);
                    return;
                }

                CrumbleStep step = _crumble[_step];
                if (step.Fragment.Length > 0)
                    Throw(step.Fragment);

                // A step that shows nothing is the hand cleared away: what Samus stood on goes as it begins.
                if (step.Picture.Length == 0)
                {
                    foreach (Collider solid in GetChildren().OfType<Collider>())
                        solid.Enabled = false;
                }

                ShowPicture(step.Picture);
                _hold = step.Updates;
                return;

            default:
                throw new InvalidOperationException($"The Torizo's hand has no stage {_stage}.");
        }

        _hold = 1;
    }

    /// <summary>Breaks a piece off and lets it fall.</summary>
    /// <param name="name">The piece's name in its data; one its data does not have throws.</param>
    protected virtual void Throw(string name)
    {
        if (!_fragments.TryGetValue(name, out Fragment? fragment))
            throw new InvalidOperationException($"The Torizo's hand has no fragment named \"{name}\".");
        ShotType shot = ShotType.Read(Room.Content, fragment.Shot);
        PixelPosition at = Position + PixelOffset.FromWhole(fragment.X, fragment.Y);
        Room.Spawn(shot.Launch(at, new PixelVelocity(Pixels.Zero, Pixels.FromWhole(1)), HitSide.Enemies, this, this));
    }

    /// <summary>Shows a picture on every visual it has.</summary>
    /// <param name="picture">The picture's path in the assets tree; empty for nothing to be shown.</param>
    protected virtual void ShowPicture(string picture)
    {
        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>())
            visual.Show(picture);
    }
}
