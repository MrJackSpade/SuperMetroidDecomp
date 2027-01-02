using Engine.Actors;
using Game.Data;

namespace Game;

/// <summary>How Samus dies: the look she keeps, what ends as she goes, and the colours her death shows her in.</summary>
/// <content>
/// Samus's part in her death, which <see cref="DeathMode"/> plays: the look she keeps until her death takes up its
/// own pose, what is settled of her after its last pass of play, and her death's colours.
/// </content>
public partial class Samus
{
    /// <summary>Whether she was in a spin jump as her energy ran out.</summary>
    private bool _diedSpinning;

    /// <summary>
    /// The look she shows while dying: the one she had as her energy ran out, whose pictures go on while play goes
    /// on beneath her death, until her death takes up its own pose.
    /// </summary>
    public virtual string DeathLook { get; private set; } = "standing";

    /// <summary>She begins to die out of the state <paramref name="from"/>, whose look she keeps.</summary>
    /// <param name="from">What she was doing as her energy ran out; a spin's sound is stopped later for it.</param>
    protected override void OnDying(PlayerState from)
    {
        DeathLook = SamusLooks.Of(this, from);
        _diedSpinning = from is SpinJumpingState;
    }

    /// <summary>
    /// Her death's last pass of play is done, which the controls are told of: a hurt's flicker ends, and a knockback that
    /// carried her through that pass carries her no further.
    /// </summary>
    public virtual void SettleForDeath()
    {
        foreach (ISamusFollower follower in Followers)
            follower.SettledForDeath();
        BeInvincibleFor(0);
        EndThrow();
        (State as DyingState)?.EndMovement();
    }

    /// <summary>Her death takes up its pose, which she shows from now. A spin she died in has its sound stopped.</summary>
    public virtual void BeginDeathPose()
    {
        DeathLook = "dying";
        if (_diedSpinning)
            Room.Sounds.Request(Sounds.SpinJumpStop, channel: "samus");
    }

    /// <summary>Shows a step of her death's colours: her suit's, in the suit she wears, and those of her body without it.</summary>
    /// <param name="step">Which step, by its place in her death's colours, from 0.</param>
    public virtual void ShowDeathColours(int step)
    {
        Colours.ShowSuit(Colours.DeathSuitOf(SuitWorn, step));
        Colours.ShowSuitless(Colours.DeathSuitlessAt(step));
    }

    /// <summary>Shows a step of her death's whiteout in her beams' colours, which whiten with everything about her.</summary>
    /// <param name="step">Which step, by its place in the whiteout, the same as the cover's about her.</param>
    public virtual void ShowDeathWhiteout(int step) => Colours.ShowBeams(Colours.DeathWhiteoutAt(step));
}
