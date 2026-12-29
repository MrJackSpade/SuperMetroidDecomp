using Engine.Actors.Components;
using Engine.Shared;
using Game.Compatibility;

namespace Game.Enemies;

/// <summary>
/// Ridley's tail: a chain of seven links that hangs from him and swings (<see cref="ChainSwing"/>), reckoned as the
/// cartridge reckons a reach along an angle. Left to itself it sways between its limits; given a target it lashes out
/// to it; for the pogo it points straight down and stabs. What is Ridley's own is here: its links, what it is doing,
/// its limits by the way he faces, and a lash kept out of his body. Angles are in 256ths of a turn from straight
/// down, growing toward the right.
/// </summary>
public sealed class RidleyTail
{
    /// <summary>What the tail is doing.</summary>
    public enum Doing
    {
        /// <summary>Nothing: it hangs as it is.</summary>
        None,

        /// <summary>Swaying, and lashing out when it has cause.</summary>
        Neutral,

        /// <summary>Swinging round to point down, for the pogo.</summary>
        PogoSetup,

        /// <summary>Pointing down.</summary>
        PointingDown,

        /// <summary>Bouncing on its tip.</summary>
        Bouncing,

        /// <summary>Drawn up, ready to stab down.</summary>
        ReadyingStab,

        /// <summary>Stabbing down.</summary>
        Stabbing,
    }

    /// <summary>The swing each update of a slow sway, a fast sway, a lash and a stab.</summary>
    public const int SlowSwing = 1, FastSwing = 2, WhipSwing = 8, StabSwing = 3;

    private readonly ChainSwing _swing = new()
    {
        Reach = CartridgeAngles.ReachRoundedDown,
        FirstStagger = 17,
        LashStretch = Pixels.FromWhole(12),
        SwingStep = SlowSwing,
        JointSpacing = 16,
        ExtensionSpeed = Pixels.FromNumber(0.9375),
        Limits = (-16, 64),
    };

    /// <summary>A tail of the usual seven links.</summary>
    public RidleyTail()
    {
        _swing.Add(Pixels.FromWhole(2), Pixels.FromWhole(2), 0);
        (int Longest, int Angle)[] shaft = [(24, 16), (24, 32), (22, 48), (22, 64), (18, 80)];
        foreach ((int longest, int angle) in shaft)
            _swing.Add(Pixels.FromWhole(8), Pixels.FromWhole(longest), angle);
        _swing.Add(Pixels.FromWhole(5), Pixels.FromWhole(5), 96);
        Chain = new Chain(_swing.Joints.Count, _swing);
    }

    /// <summary>The chain its links are: what shows them and what stops shots at them is given to these.</summary>
    public Chain Chain { get; }

    /// <summary>The links as they swing, from the base to the tip.</summary>
    public IReadOnlyList<ChainSwing.Joint> Links => _swing.Joints;

    /// <summary>The link at its base.</summary>
    public ChainSwing.Joint Base => _swing.Base;

    /// <summary>The link at its tip.</summary>
    public ChainSwing.Joint Tip => _swing.Tip;

    /// <summary>What it is doing.</summary>
    public Doing Action { get; private set; }

    /// <summary>How far each link swings in an update.</summary>
    public int SwingStep
    {
        get => _swing.SwingStep;
        set => _swing.SwingStep = value;
    }

    /// <summary>How far a link swings before the next sets off: less makes a curlier tail.</summary>
    public int LinkSpacing
    {
        get => _swing.JointSpacing;
        set => _swing.JointSpacing = value;
    }

    /// <summary>How fast a link stretches out, in pixels an update.</summary>
    public Pixels ExtensionSpeed
    {
        get => _swing.ExtensionSpeed;
        set => _swing.ExtensionSpeed = value;
    }

    /// <summary>Whether it lashes out of its own accord when swaying.</summary>
    public bool WhipsWhenIdle { get; private set; }

    /// <summary>Whether it has been told to lash out when next it can.</summary>
    public bool WhipOrdered { get; private set; }

    /// <summary>Has it do something, as the one whose tail it is tells it.</summary>
    /// <param name="action">What it does.</param>
    public void Do(Doing action) => Action = action;

    /// <summary>Says whether it whips while it has nothing else to do.</summary>
    /// <param name="whips">Whether it does.</param>
    public void WhipWhenIdle(bool whips) => WhipsWhenIdle = whips;

    /// <summary>Orders a whip of it.</summary>
    public void OrderWhip() => WhipOrdered = true;

    /// <summary>Takes back a whip ordered of it.</summary>
    public void CancelWhip() => WhipOrdered = false;

    /// <summary>The angle a swing to the left is lashing out to; none when it is not.</summary>
    public int? LeftwardTarget
    {
        get => _swing.LeftwardTarget;
        set => _swing.LeftwardTarget = value;
    }

    /// <summary>The angle a swing to the right is lashing out to.</summary>
    public int? RightwardTarget
    {
        get => _swing.RightwardTarget;
        set => _swing.RightwardTarget = value;
    }

    /// <summary>Whether none of its links is in motion.</summary>
    public bool IsAtRest => _swing.IsAtRest;

    /// <summary>Whether all of its links are in motion.</summary>
    public bool IsAllMoving => _swing.IsAllMoving;

    /// <summary>Sets every link in motion at once, as when Ridley takes off.</summary>
    public void ActivateAll() => _swing.ActivateAll();

    /// <summary>Sets its limits for the way Ridley faces; turning counts as facing left.</summary>
    public void SetLimits(bool facingRight) => _swing.Limits = facingRight ? (-64, 16) : (-16, 64);

    /// <summary>Turns the tail over as Ridley turns about.</summary>
    public void Mirror() => _swing.Mirror();

    /// <summary>Swings every link for one update.</summary>
    public void SwingLinks() => _swing.Swing();

    /// <summary>
    /// Chains the links together from where the base is, and stretches and draws in those that are stretching. While
    /// Ridley turns about he is seen end on, and every link is at his own place across.
    /// </summary>
    public void Place(PixelPosition root, bool turning, int bodyX)
    {
        (_swing.Root, _swing.HeldAcross) = (root, turning ? bodyX : null);
        Chain.Place();
    }

    /// <summary>
    /// Aims a lash at a place. The angle is that of the place from the tail's base, in 256ths of a turn from straight
    /// down toward the right; it is kept out of Ridley's own body. A lash that would not carry the tail the way Ridley
    /// faces is not made.
    /// </summary>
    /// <param name="towardTarget">The angle to the place, from 0 to 255.</param>
    /// <param name="facingRight">Whether Ridley faces right, and so the lash goes toward the right.</param>
    /// <param name="turnsBeyond">How many whole turns the lash goes round beyond the way straight to the place; less than none for fewer.</param>
    public void AimWhip(int towardTarget, bool facingRight, int turnsBeyond)
    {
        bool throughBody = towardTarget is >= 24 and < 232;
        if (!facingRight)
        {
            int target = -Turns.PerTurn - turnsBeyond * Turns.PerTurn + (throughBody ? 232 : towardTarget);
            if (target >= Base.Angle)
                return;
            LeftwardTarget = target;
        }
        else
        {
            int target = turnsBeyond * Turns.PerTurn + (throughBody ? 24 : towardTarget);
            if (target < Base.Angle)
                return;
            RightwardTarget = target;
        }

        SwingStep = WhipSwing;
    }
}
