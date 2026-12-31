using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// What its legs do: the lunge and the retreat, and its walks to and fro.
/// </content>
public partial class Kraid
{
    /// <summary>A walk it may take from where it stands.</summary>
    /// <param name="Weight">How likely it is, as a share of all the weights of the walks from there.</param>
    /// <param name="To">How far across the room it ends, in pixels.</param>
    /// <param name="Updates">How many updates it thinks once there.</param>
    protected internal sealed record Walk(int Weight, int To, int Updates);

    /// <summary>Where its foot's pieces are for each of its foot's pictures; null until its values are read.</summary>
    private ColliderPoses? _footPoses;

    /// <summary>How far its foot is moved from its usual place, in pixels, as its timeline's last "place:" had it.</summary>
    private Vector2I _footPlace;

    /// <summary>The walks it may take next from each place it may stand, by how far across the room that is, in pixels.</summary>
    private readonly Dictionary<int, List<Walk>> _walks = [];

    /// <summary>How many more updates its legs stand before a lunge, a retreat or its first walk.</summary>
    private int _footWait;

    /// <summary>How many more updates its legs stand between walks.</summary>
    private int _footThink;

    /// <summary>Whether its foot's timeline has come to the end of a stride, where it may stop or start another.</summary>
    private bool _walkEnd;

    /// <summary>How far across the room its walk ends, in pixels.</summary>
    private int _walkTarget;

    /// <summary>Whether a part is one of the pieces of its foot, which stop shots.</summary>
    /// <param name="part">Any collider of its own, told by its name.</param>
    /// <returns>True for a piece of its foot.</returns>
    protected virtual bool IsFootShield(Collider part) => part.Name.ToString().StartsWith(FootShield, StringComparison.Ordinal);

    /// <summary>The name of the pieces of its foot, before their number.</summary>
    private const string FootShield = "FootShield";

    /// <summary>
    /// Where it stood before its foot moved it on this update: what its arm and its spikes go by, as the cartridge's take their
    /// turns before its foot's, which moves it.
    /// </summary>
    public virtual PixelPosition PlaceBeforeStride { get; private set; }

    /// <summary>What its legs are doing: lunging and backing off at first, and walking to and fro once it has grown.</summary>
    protected virtual void StepFoot()
    {
        PlaceBeforeStride = Position;
        _foot.Step();
    }

    /// <summary>Nothing: it rises, grows or sinks.</summary>
    private sealed class Resting : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            return kraid._foot.Current;
        }
    }

    /// <summary>At half its height, it stands until it is time to lunge.</summary>
    private sealed class FootDoingFirstThinking : State<Kraid>
    {
        /// <inheritdoc/>
        public override string Name => "FirstThinking";

        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            if (!kraid.TryBeginGrowth() && --kraid._footWait <= 0)
                kraid._foot.ChangeTo(new PrepareLunge());
            return kraid._foot.Current;
        }
    }

    /// <summary>It is about to lunge, once the swing of its arm is past its pause.</summary>
    private sealed class PrepareLunge : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            // It lunges only once the swing of its arm has reached its pause.
            if (kraid.TryBeginGrowth() || kraid._swing == Swing.BeforePause)
                return kraid._foot.Current;
            kraid.PlayPart("Arm", "arm_dying_or_preparing_to_lunge", restart: true);
            kraid.PlayPart("Foot", "foot_lunge_forward", restart: true);
            kraid._foot.ChangeTo(new Lunge());
            return kraid._foot.Current;
        }
    }

    /// <summary>It lunges to the left, a stride at a time.</summary>
    private sealed class Lunge : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            int x = kraid.Position.X.Whole;
            if (kraid.TryBeginGrowth())
                return kraid._foot.Current;
            if (x < kraid.LungeReachX)
                kraid.SetX(x = kraid.LungeReachX);
            if (!kraid._walkEnd)
                return kraid._foot.Current;
            if (x == kraid.LungeReachX)
            {
                kraid._footWait = kraid.Values.LungeHoldUpdates;
                kraid._foot.ChangeTo(new WaitBeforeRetreat());
                kraid.PlayPart("Foot", "foot_neutral", restart: true);
            }
            else
            {
                kraid.PlayPart("Foot", "foot_lunge_forward", restart: true);
            }

            return kraid._foot.Current;
        }
    }

    /// <summary>It has reached as far as it lunges, and stands for an update.</summary>
    private sealed class WaitBeforeRetreat : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            if (--kraid._footWait > 0)
                return kraid._foot.Current;
            kraid._foot.ChangeTo(new Retreat());
            kraid.PlayPart("Foot", "foot_walking_backward", restart: true);
            return kraid._foot.Current;
        }
    }

    /// <summary>It backs off to where it rose.</summary>
    private sealed class Retreat : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            int x = kraid.Position.X.Whole;
            if (kraid.TryBeginGrowth())
                return kraid._foot.Current;
            if (x >= kraid.RiseStart.X)
                kraid.SetX(x = kraid.RiseStart.X);
            if (!kraid._walkEnd)
                return kraid._foot.Current;
            if (x == kraid.RiseStart.X)
            {
                kraid.PlayPart("Arm", "arm_normal", restart: true);
                kraid.PlayPart("Foot", "foot_neutral", restart: true);
                kraid._footWait = kraid.Values.LungeDelayUpdates;
                kraid._foot.ChangeTo(new FootDoingFirstThinking());
            }
            else
            {
                kraid.PlayPart("Foot", "foot_walking_backward", restart: true);
            }

            return kraid._foot.Current;
        }
    }

    /// <summary>Grown, it backs to where its walks begin.</summary>
    private sealed class WalkToStart : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            int x = kraid.Position.X.Whole;
            if (kraid._walkTarget != x)
            {
                if (kraid._walkTarget >= x)
                    return kraid._foot.Current;
                kraid.SetX(kraid._walkTarget);
            }

            if (!kraid._walkEnd)
                return kraid._foot.Current;
            kraid._footWait = kraid.Values.WalkStartWaitUpdates;
            kraid._foot.ChangeTo(new WaitBeforeSecond());
            kraid.PlayPart("Foot", "foot_neutral", restart: true);
            return kraid._foot.Current;
        }
    }

    /// <summary>It stands there before its first walk.</summary>
    private sealed class WaitBeforeSecond : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            if (--kraid._footWait <= 0)
                kraid._foot.ChangeTo(new SecondBegin());
            return kraid._foot.Current;
        }
    }

    /// <summary>It sets off on the first walk, which is always the same.</summary>
    private sealed class SecondBegin : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            int x = kraid.Position.X.Whole;
            kraid.WalkTo(kraid.Values.FirstWalkTo, kraid.Values.FirstWalkThinkUpdates, x);
            return kraid._foot.Current;
        }
    }

    /// <summary>It stands where a walk has taken it, and then picks the next by chance.</summary>
    private sealed class FootDoingSecondThinking : State<Kraid>
    {
        /// <inheritdoc/>
        public override string Name => "SecondThinking";

        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            int x = kraid.Position.X.Whole;
            if (kraid._footThink > 0 && --kraid._footThink > 0)
                return kraid._foot.Current;
            Walk choice = kraid.ChooseWalk(x);
            kraid.WalkTo(choice.To, choice.Updates, x);
            return kraid._foot.Current;
        }
    }

    /// <summary>It walks to the right, backward.</summary>
    private sealed class WalkingRight : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            int x = kraid.Position.X.Whole;
            if (kraid._walkTarget != x)
            {
                if (kraid._walkTarget >= x)
                    return kraid._foot.Current;
                kraid.SetX(kraid._walkTarget);
            }

            if (kraid._walkEnd)
            {
                kraid._foot.ChangeTo(new FootDoingSecondThinking());
                kraid.PlayPart("Foot", "foot_neutral", restart: true);
            }

            return kraid._foot.Current;
        }
    }

    /// <summary>It walks to the left, forward.</summary>
    private sealed class WalkingLeft : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            int x = kraid.Position.X.Whole;
            if (kraid._walkTarget < x)
            {
                if (kraid._walkEnd)
                    kraid.PlayPart("Foot", "foot_walking_forward", restart: true);
                return kraid._foot.Current;
            }

            kraid.SetX(kraid._walkTarget);
            if (kraid._walkEnd)
            {
                kraid._foot.ChangeTo(new FootDoingSecondThinking());
                kraid.PlayPart("Foot", "foot_neutral", restart: true);
            }

            return kraid._foot.Current;
        }
    }

    /// <summary>Sets it walking toward a place, to think for a while once it is there.</summary>
    /// <param name="target">How far across the room it walks to, in pixels.</param>
    /// <param name="thinkUpdates">How many updates it stands there before its next walk.</param>
    /// <param name="from">How far across the room it stands, in pixels, which says which way it walks.</param>
    protected virtual void WalkTo(int target, int thinkUpdates, int from)
    {
        _walkTarget = target;
        _footThink = thinkUpdates;
        bool right = target >= from;
        _foot.ChangeTo(right ? new WalkingRight() : new WalkingLeft());
        PlayPart("Foot", right ? "foot_walking_backward" : "foot_walking_forward", restart: true);
    }

    /// <summary>Picks where it walks next from where it stands, by chance and by the weights its data gives.</summary>
    /// <param name="from">How far across the room it stands, in pixels; where its data gives no walks from there, those from the place its values name are taken.</param>
    /// <returns>The walk: where to, and how it goes there.</returns>
    protected virtual Walk ChooseWalk(int from)
    {
        if (!_walks.TryGetValue(from, out List<Walk>? choices) && !_walks.TryGetValue(Values.WalksElsewhereFrom, out choices))
            throw new InvalidOperationException($"Kraid's data gives it nowhere to walk to from {from}.");
        // The roll of eight is the third through fifth digits of the number last drawn.
        int roll = Random.Last.Part(2, 3) % choices.Sum(choice => choice.Weight);
        foreach (Walk choice in choices)
        {
            if (roll < choice.Weight)
                return choice;
            roll -= choice.Weight;
        }

        throw new InvalidOperationException("Kraid's walks have weights that do not add up.");
    }

    /// <summary>Its foot's poses.</summary>
    protected virtual ColliderPoses FootPoses => _footPoses ?? throw new InvalidOperationException("Kraid's data has not been read.");
}
