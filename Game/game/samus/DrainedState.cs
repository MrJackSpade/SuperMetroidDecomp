using Engine.Actors;
using Engine.Actors.Components;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Game.Data;

namespace Game;

/// <summary>
/// Drained of her strength, as Mother Brain's beam and the giant Metroid leave her. Whatever drains her says how she
/// is: pinned in the beam, fallen to her knees, stood up, or frozen as she takes in the hyper beam. On her knees she
/// tries to rise when Up is pressed: able to, she gets to her feet and is her own again; unable, she sinks back.
/// She cannot move or fire until she is.
/// </summary>
/// <remarks>
/// Her looks are "drained_pinned", "drained", "drained_struggling", "drained_getting_up", "drained_released",
/// "drained_standing" and "drained_frozen". Rising, being released and struggling last as long as their timelines.
/// </remarks>
[ModOverridable]
public partial class DrainedState : PlayerState, IPlayerLook
{
    /// <summary>The updates of her collapse still to come as she is let fall (<see cref="Samus.LetFallDrained"/>), through which she is held still.</summary>
    private int _collapseLeft;

    /// <summary>
    /// How many counts her landing on her knees holds for, the update she lands on counting the first: Up is taken only
    /// once they have run out, as the cartridge's drained crouch takes it only from its held kneel, after its landing.
    /// </summary>
    private const int LandingCounts = 8;

    /// <summary>The counts of her landing still to run, once she has landed on her knees; none before she has.</summary>
    private int _landingLeft;

    /// <summary>How she is.</summary>
    public enum Pose
    {
        /// <summary>Held in a beam, thrown back.</summary>
        Pinned,

        /// <summary>On her knees.</summary>
        Kneeling,

        /// <summary>Trying to rise, and failing.</summary>
        Struggling,

        /// <summary>Getting to her feet, after which she is her own again.</summary>
        GettingUp,

        /// <summary>On her feet, still drained.</summary>
        Standing,

        /// <summary>Held still as she takes in the hyper beam.</summary>
        Frozen,

        /// <summary>Released by what drained her: she shows the release, then gets to her feet and is her own again.</summary>
        Released,
    }

    /// <summary>What plays the pose that passes by itself, struggling, getting up or released; null while she is in none.</summary>
    private TimelinePlayer? _passing;

    /// <summary>How many more updates the colour of her glow is held.</summary>
    private int _glowWait;

    /// <summary>A drained Samus in the given pose.</summary>
    /// <param name="pose">How she starts.</param>
    /// <param name="canStand">Whether she has the strength to get up when Up is pressed.</param>
    /// <param name="movesAs">
    /// What she was doing, where the drain only sets her look over it, as the giant Metroid's does: it goes on moving
    /// her beneath the drained look, at the speeds she had and by what she presses, as the cartridge's drained pose,
    /// set without its movement, leaves her moving by the movement of the pose before. When that movement puts her in
    /// a state of its own, a wall jump's, she is in it and the drain is over. With none, she is taken from rest and
    /// moved as the drained are.
    /// </param>
    /// <param name="collapseLeft">
    /// How many updates her collapse holds her still, let fall on her knees: from then she falls by herself, whatever else is
    /// moving her, as the cartridge's collapse hands her her fall with its cue. None for one not let fall.
    /// </param>
    public DrainedState(Pose pose, bool canStand, PlayerState? movesAs = null, int collapseLeft = 0)
    {
        _collapseLeft = collapseLeft;
        Posed = pose;
        CanStand = canStand;
        _movesAs = movesAs;
    }

    /// <summary>What she was doing, which goes on moving her beneath the drained look; none where the drain moves her itself.</summary>
    private readonly PlayerState? _movesAs;

    /// <summary>How she is.</summary>
    public virtual Pose Posed { get; private set; }

    /// <summary>Whether she has the strength to get up when Up is pressed.</summary>
    public virtual bool CanStand { get; private set; }

    /// <summary>Whether she glows with every colour in turn.</summary>
    public virtual bool Glows { get; private set; }

    /// <summary>How many updates each colour of her glow is held.</summary>
    public virtual int GlowHold { get; private set; } = 1;

    /// <summary>Has her glow, each colour held for an update.</summary>
    public virtual void BeginGlow() => (Glows, GlowHold) = (true, 1);

    /// <summary>Has each colour of her glow held an update longer, up to a most.</summary>
    /// <param name="most">The most updates a colour is held.</param>
    public virtual void SlowGlow(int most) => GlowHold = Math.Min(GlowHold + 1, most);

    /// <summary>Ends her glow.</summary>
    public virtual void EndGlow() => Glows = false;

    /// <summary>Which colour of her glow shows.</summary>
    public virtual int GlowStep { get; private set; }

    /// <summary>The look the player is shown in, by its name.</summary>
    public virtual string Look => Posed switch
    {
        Pose.Pinned => "drained_pinned",
        Pose.Kneeling => "drained",
        Pose.Struggling => "drained_struggling",
        Pose.GettingUp => "drained_getting_up",
        Pose.Released => "drained_released",
        Pose.Standing => "drained_standing",
        Pose.Frozen => "drained_frozen",
        _ => throw new InvalidOperationException($"A drained Samus has no pose {Posed}."),
    };

    /// <inheritdoc/>
    public override bool CanAttack => false;

    /// <summary>
    /// She is not her own while drained; where what she was doing goes on moving her, she is as much in control as that
    /// leaves her, as the cartridge's control goes by the movement of the pose before the drained one.
    /// </summary>
    public override bool InControl => _movesAs?.InControl ?? false;

    /// <summary>
    /// Pinned in the beam she cannot ask for the pause; let go of it she can, drained as she is: the cartridge
    /// refuses the pause only while her input is locked, as the beam locks it.
    /// </summary>
    public override bool LetsPause => Posed != Pose.Pinned;

    /// <summary>Pinned in a beam she is in its hands; on her knees or trying to rise she is in her own.</summary>
    public override bool InAnothersHands => Posed == Pose.Pinned;

    /// <summary>
    /// A knockback waits while she is in this state, as the cartridge refuses it here and tries again each update of its
    /// time; where what she was doing goes on moving her, it is that movement's to hold off or not, as the cartridge's
    /// knockback goes by the movement of the pose before the drained one.
    /// </summary>
    public override bool HoldsOffInterruptions => _movesAs?.HoldsOffInterruptions ?? true;

    /// <summary>Puts her in a pose.</summary>
    /// <param name="pose">The pose; one that passes by itself begins its timeline from the start.</param>
    public virtual void Put(Pose pose)
    {
        Posed = pose;
        _passing = null;
    }

    /// <summary>
    /// Lets her go from the beam that pinned her: her move on this update is her own, that of the knockback whose pose
    /// the cartridge pins her in, ended (<see cref="KnockedBackState.MoveOnceOver"/>), and she leaves this state for it.
    /// </summary>
    /// <exception cref="InvalidOperationException">She is not pinned.</exception>
    public virtual void Release()
    {
        if (Posed != Pose.Pinned)
            throw new InvalidOperationException($"A drained Samus {Posed} is let go from no beam.");
        _released = true;
    }

    /// <summary>Whether the beam that pinned her has let her go (<see cref="Release"/>).</summary>
    private bool _released;

    /// <inheritdoc/>
    public override void Enter(Player owner)
    {
        owner.TrySetForm(Player.Standing);

        // What goes on moving her beneath the drained look keeps her speeds and her momentum as they were.
        if (_movesAs is not null)
            return;

        // Let fall, her own speed and her speed down end, and the speed of a run she was carried by is kept, as the
        // cartridge's letting fall clears the first two and not the run's extra speed: a spark it takes her out of
        // leaves her its speed across.
        if (_collapseLeft > 0)
        {
            owner.ComeToRest();
            owner.Velocity = PixelVelocity.Zero;
            return;
        }

        owner.StopAcross();
        // Her charge is kept as it stands, as the cartridge keeps it: the drain only takes her control.
        owner.LoseMomentum();
        owner.Velocity = PixelVelocity.Zero;
        if (Posed == Pose.Pinned)
            owner.Facing = Facing.Left;
    }

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        // Let go over a crystal flash the beam held off, the flash goes on.
        if (_released && owner.Covered is not null)
        {
            owner.Release();
            return null;
        }

        if (_released)
            return SetDown(owner);
        if (Glows && --_glowWait <= 0)
        {
            _glowWait = Math.Max(1, GlowHold);
            GlowStep++;
        }

        // A pose that passes lasts as long as its timeline.
        if (Posed is Pose.Struggling or Pose.GettingUp or Pose.Released)
        {
            _passing ??= new TimelinePlayer(((Samus)owner).Timelines.Get(PassingTimeline(owner)));
            _passing.Step();
            if (_passing.IsOver)
            {
                if (Posed is Pose.GettingUp or Pose.Released)
                    return owner.StateAtRest();
                Put(Pose.Kneeling);
            }
        }
        else if (_landingLeft > 0 && --_landingLeft > 0)
        {
            // Her landing is still playing: Up does not get her up.
        }
        else if (Posed == Pose.Kneeling && owner.Input.WasPressed(GameAction.Up) && owner.IsOnGround)
        {
            Put(CanStand ? Pose.GettingUp : Pose.Struggling);
        }

        // What she was doing goes on moving her, until it puts her in a state of its own.
        if (_movesAs is { } beneath && _collapseLeft == 0 && Posed is not (Pose.Pinned or Pose.Frozen))
            return beneath.Move(owner);

        owner.Velocity = owner.Velocity.WithX(Pixels.Zero);
        if (_collapseLeft > 0 || Posed is Pose.Pinned or Pose.Frozen)
        {
            if (_collapseLeft > 0)
                _collapseLeft--;
            owner.Velocity = PixelVelocity.Zero;
            return null;
        }

        // Landed, she is pressed onto the ground once more, and then has no speed down: the cartridge's drained fall
        // gives her back to her ordinary movement on the ground, which a crystal flash then finds her at rest in.
        bool wasOnGround = owner.IsOnGround;
        owner.MoveDown();
        if (wasOnGround && owner.IsOnGround)
            owner.Velocity = owner.Velocity.WithY(Pixels.Zero);
        else
            owner.Fall();

        // Landing on her knees, she plays her landing first; its first count is this update's.
        if (Posed == Pose.Kneeling && !wasOnGround && owner.IsOnGround)
            _landingLeft = LandingCounts - 1;
        return null;
    }

    /// <summary>The name of the timeline of the passing pose she is in, as her picture chooses it.</summary>
    /// <param name="owner">Samus, whose timeline for the way she faces comes before one for either way.</param>
    /// <returns>The timeline's name.</returns>
    protected virtual string PassingTimeline(Player owner)
    {
        var samus = (Samus)owner;
        string facing = owner.Facing.Word();
        string[] candidates = [$"{Look}_{facing}", Look];
        return candidates.FirstOrDefault(samus.Timelines.Has)
            ?? throw new InvalidOperationException($"Samus's data has no timeline for the look \"{Look}\".");
    }
}
