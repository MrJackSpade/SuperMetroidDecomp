using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The giant Metroid of Tourian. When Samus comes into its room the room closes behind her. It falls on a
/// Sidehopper and drains it, then turns on her: it hovers, then chases, clamps on and drains her nearly to
/// nothing, slowing her as it does. Then it knows her. It lets go, hovers at her shoulders, stays near her a
/// while as she gets up, and flies off. Shots and a spinning Samus only push it about.
/// </summary>
/// <remarks>
/// Its timelines are "normal", "latched_on", "finish_draining" and "remorse", whose cue "maybe_cry" starts it again
/// as often as not and otherwise sounds its cry. A picture's path holds "{shade}" where the name of a set of its
/// pictures goes: there is a set for each beat of its membrane, named with an underscore and the beat's number from
/// nought. Its data names the terrain patches that close and open its room.
/// </remarks>
[ModOverridable]
public partial class BabyMetroid : Enemy
{
    /// <inheritdoc/>
    public override BabyMetroidValues Values => (BabyMetroidValues)base.Values;

    /// <inheritdoc/>
    protected override BabyMetroidValues NewValues() => new();

    /// <summary>A plasma beam stops on it, as the cartridge's does: it is one of the few a beam does not pass through.</summary>
    /// <param name="hit">The hit a shot delivers.</param>
    /// <param name="part">The part of it the shot met, not used.</param>
    public override bool Stops(Hit hit, Collider part) => hit.Carries(new HitKind(Game.Data.HitKinds.Beam));

    /// <summary>The Sidehopper it feeds on.</summary>
    [Export]
    public virtual NodePath Victim { get; set; } = new();

    /// <summary>What is told "close" as its room closes and "open" as it opens again.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldOfRoom { get; set; } = [];

    /// <summary>The music of its attack, by name.</summary>
    [Export]
    public virtual string AttackMusic { get; set; } = "";

    /// <summary>The music once it has let Samus go, by name.</summary>
    [Export]
    public virtual string AfterwardMusic { get; set; } = "";

    /// <summary>
    /// How far across the room its arena starts, in pixels; it wakes once the view's left edge is at or left of this,
    /// and puts the view's left edge there as it does.
    /// </summary>
    [Export]
    public virtual int ArenaLeft { get; set; } = 512;

    /// <summary>The steps of its scene, in order but for the last two, which come before it exits.</summary>
    protected internal enum Doing
    {
        /// <summary>
        /// It has fed already: brought in with the view lying before the room's left edge, as it is when Samus comes
        /// back through the left door after its scene, it takes itself and its prey out of the room on its first
        /// update, as the cartridge sets it up dormant and unseen and deletes the Sidehopper it fed on.
        /// </summary>
        Dormant,

        /// <summary>It waits for the view to come to its arena, then closes the room.</summary>
        WaitForView,

        /// <summary>The wait before it comes in is set.</summary>
        BeginEntranceDelay,

        /// <summary>It waits, and its attack's music is asked for as it ends.</summary>
        EntranceDelay,

        /// <summary>It flies in to a place above the Sidehopper.</summary>
        FlyToSidehopper,

        /// <summary>It flies after the Sidehopper until it is over it.</summary>
        ChaseSidehopper,

        /// <summary>It closes the last of the way and clamps on.</summary>
        AttachToSidehopper,

        /// <summary>It drains the Sidehopper, shaking.</summary>
        DrainSidehopper,

        /// <summary>Done, it has the Sidehopper turn to a husk.</summary>
        ActivateSidehopperCorpse,

        /// <summary>It rises, and the room opens again.</summary>
        RiseAfterFeeding,

        /// <summary>It hovers about Samus, growing surer of her.</summary>
        HoverNearSamus,

        /// <summary>It chases her, and clamps on once it reaches her.</summary>
        ChaseSamus,

        /// <summary>Clamped on, it has her begin to flash.</summary>
        BeginDrainingSamus,

        /// <summary>It drains her until she has almost no energy.</summary>
        DrainSamus,

        /// <summary>The pause after it lets go is set.</summary>
        BeginPostDrainPause,

        /// <summary>It stays where it let her go.</summary>
        PostDrainPause,

        /// <summary>It rises above her.</summary>
        RiseAfterDrainingSamus,

        /// <summary>It flies to her left shoulder for a while, and then to her right.</summary>
        FlyBesideSamus,

        /// <summary>It cries, about to leave.</summary>
        BeginExit,

        /// <summary>It flies off past the room's left edge, and is gone.</summary>
        Exit,

        /// <summary>It stays over her as she lies, and as this ends she gets up.</summary>
        HoldSamusBeforeRelease,

        /// <summary>It stays by her once she is free, until it has been over her long enough or she sends it off.</summary>
        ReleasedFollow,
    }

    /// <summary>Where it shakes to from what it is clamped on, each for two updates, round and round.</summary>
    private static readonly PixelOffset[] ShakeOffsets = [PixelOffset.FromWhole(0, 0), PixelOffset.FromWhole(-1, 1), PixelOffset.FromWhole(0, -1), PixelOffset.FromWhole(1, 1)];

    /// <summary>Where its middle is from its prey's as it clamps on.</summary>
    private static readonly PixelOffset OnItsPrey = PixelOffset.FromWhole(0, -32);

    /// <summary>What more turns it about, in pixels an update, when it is out of view and flying away across.</summary>
    private static readonly Pixels Kick = Pixels.FromWhole(4);

    /// <summary>The step of its scene it is at.</summary>
    private Doing _doing;

    /// <summary>How many more updates the step lasts, for those that last a set time.</summary>
    private int _timer;

    /// <summary>Whether Samus's touch and her shots do anything to it.</summary>
    private bool _reactsToSamus;

    /// <summary>Whether its membrane's beats have it cry: from its waking until it has drained her.</summary>
    private bool _cries;

    /// <summary>Whether it is clamped on something and draining it, its membrane beating the faster.</summary>
    private bool _feeding;

    /// <summary>How many more updates until its membrane's next beat.</summary>
    private int _pulseWait;

    /// <summary>The number of the beat its membrane shows, from nought.</summary>
    private int _pulseBeat;

    /// <summary>How many more times the beat it cries on comes round before it cries.</summary>
    private int _criesWait;

    /// <summary>How sure of Samus it has grown: more for each update it is right over her, less for each it is not.</summary>
    private int _lock;

    /// <summary>How many more updates it makes for the place it follows itself, and not for high over it.</summary>
    private int _hover;

    /// <summary>Whether it flies at her left shoulder, or her right.</summary>
    private bool _besideLeft;

    /// <summary>How many more updates it drains the Sidehopper.</summary>
    private int _sidehopperDrain;

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        if (!_reactsToSamus)
            return HitResult.Absorbed;
        StopFollowing();
        // Whatever hit it, a bomb as much as a shot, it is knocked away from what holds the first of Samus's shots'
        // places, and from the room's corner when nothing holds it; harder the more the hit would have hurt.
        double strength = Math.Min(hit.Damage / 32.0, 15 / 16.0);
        PushAwayFrom(((IShoots)Room.Player).FirstShotStands, Pixels.FromNumber(strength));
        return HitResult.Absorbed;
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        if (!_reactsToSamus)
            return;
        Player samus = Room.Player;
        StopFollowing();
        if (samus.State is SpinJumpingState && samus.Position.X.Whole >= ArenaLeft)
        {
            PushAwayFrom(samus.Position, Pixels.FromNumber(0.25));
            return;
        }

        if (_doing == Doing.ChaseSamus)
        {
            if (!CloseOn(samus.Position + OnItsPrey))
                return;
            Play("latched_on", restart: true);
            (_feeding, _reactsToSamus) = (true, false);
            Velocity = PixelVelocity.Zero;
            _doing = Doing.BeginDrainingSamus;
        }
        else if (_doing == Doing.HoverNearSamus)
        {
            _doing = Doing.ChaseSamus;
        }
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        Velocity = PixelVelocity.Zero;
        Doing first = Room.Session.Camera.View.Left < 0 ? Doing.Dormant : Doing.WaitForView;
        (_doing, _reactsToSamus, _cries, _feeding) = (first, false, false, false);
        (_pulseWait, _pulseBeat, _criesWait, _lock, _hover) = (1, 0, Values.BeatsACry, 0, 0);
        Play("normal");
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue != "maybe_cry")
            throw new InvalidOperationException($"The giant Metroid's timeline \"{Playing}\" gives the cue \"{cue}\", which it does not know.");
        if (Random.Last.Part(15, 1) == 0)
            Play("remorse", restart: true);
        else
            Sound(Values.RemorseCrySound);
    }

    /// <inheritdoc/>
    protected override string PictureOf(TimelineStep step) => step.Picture.Replace("{shade}", $"_{_pulseBeat}", StringComparison.Ordinal);

    /// <inheritdoc/>
    protected override void Behave()
    {
        Player samus = Room.Player;
        while (Step(samus))
        {
        }

        if (IsDead)
            return;
        Position += Velocity.OverOneUpdate;
        StepMembrane();
    }

    /// <summary>Plays one step of what it is doing. Returns whether the next step is to be played at once.</summary>
    /// <param name="samus">Samus, whom it turns on.</param>
    /// <returns>True where the next step is played on this update too.</returns>
    [ModName("step_doing")]
    protected virtual bool Step(Player samus)
    {
        PixelOffset shake = ShakeOffsets[Updates / 2 % 4];
        switch (_doing)
        {
            case Doing.Dormant:
                Prey().GoAsFedOn();
                Vanish();
                return false;

            case Doing.WaitForView:
                if (Room.Session.Camera.View.Left > ArenaLeft)
                    return false;
                // The old one writes the view's left edge to its arena's edge as it wakes, keeping its fraction.
                Room.Session.Camera.MoveLeftEdgeTo(ArenaLeft);
                TellRoom("close");
                Room.Terrain.ApplyPatch(Values.WallsUpPatch);
                (_doing, _cries) = (Doing.BeginEntranceDelay, true);
                return false;

            case Doing.BeginEntranceDelay:
                (_doing, _timer) = (Doing.EntranceDelay, 465);
                return true;

            case Doing.EntranceDelay:
                if (--_timer > 0)
                    return false;
                if (AttackMusic.Length > 0)
                    Room.Session.Sounds.RequestMusic(AttackMusic);
                _doing = Doing.FlyToSidehopper;
                return true;

            case Doing.FlyToSidehopper:
                var rendezvous = PixelPosition.FromWhole(584, 74);
                FlyToward(rendezvous, 1);
                if (IsOver(rendezvous, 1, 1))
                    _doing = Doing.ChaseSidehopper;
                return false;

            case Doing.ChaseSidehopper:
                DeadSidehopper prey = Prey();
                FlyToward(prey.Position + OnItsPrey, 1);
                PixelRect preyBody = BodyOf(prey);
                if (IsOver(prey.Position, preyBody.Width / 2, preyBody.Height / 2))
                    _doing = Doing.AttachToSidehopper;
                return false;

            case Doing.AttachToSidehopper:
                PixelPosition latch = Prey().Position + OnItsPrey;
                if (!CloseOn(latch))
                    return false;
                Velocity = PixelVelocity.Zero;
                StandOver(latch);
                Play("latched_on", restart: true);
                (_doing, _feeding, _reactsToSamus, _sidehopperDrain) = (Doing.DrainSidehopper, true, false, 320);
                return false;

            case Doing.DrainSidehopper:
                StandOver(Prey().Position + shake + OnItsPrey);
                if (--_sidehopperDrain > 0)
                    return false;
                _doing = Doing.ActivateSidehopperCorpse;
                Play("finish_draining", restart: true);
                _feeding = false;
                return false;

            case Doing.ActivateSidehopperCorpse:
                Prey().BeginDraining();
                (_doing, _timer) = (Doing.RiseAfterFeeding, 193);
                return true;

            case Doing.RiseAfterFeeding:
                FlyToward(PixelPosition.FromWhole(Position.X.Whole, 104), 16);
                if (--_timer > 0)
                    return false;
                (_doing, _reactsToSamus) = (Doing.HoverNearSamus, true);
                TellRoom("open");
                Room.Terrain.ApplyPatch(Values.WallsDownPatch);
                return false;

            case Doing.HoverNearSamus:
                BuildLock(samus, 8);
                if (_lock >= 256 || samus.Position.X.Whole < ArenaLeft)
                {
                    _doing = Doing.ChaseSamus;
                    return false;
                }

                FlyToward(HoverTarget(samus.Position), 6);
                return false;

            case Doing.ChaseSamus:
                FlyToward(samus.Position + OnItsPrey, 1);
                return false;

            case Doing.BeginDrainingSamus:
                // Clamped on, it has her flash for as long as it drains her.
                ((IDrained)samus).SetDrainFlash(true);
                ((IDrained)samus).ScopeWithheld = true;
                _doing = Doing.DrainSamus;
                return true;

            case Doing.DrainSamus:
                DrainSamus(samus, shake);
                return false;

            case Doing.BeginPostDrainPause:
                (_doing, _timer) = (Doing.PostDrainPause, 121);
                return true;

            case Doing.PostDrainPause:
                if (--_timer > 0)
                    return false;
                (_doing, _timer) = (Doing.RiseAfterDrainingSamus, 193);
                return true;

            case Doing.RiseAfterDrainingSamus:
                FlyToward(PixelPosition.FromWhole(samus.Position.X.Whole, 104), 16);
                if (--_timer > 0)
                    return false;
                Sound(Values.FlyAwayCrySound);
                (_doing, _besideLeft, _timer) = (Doing.FlyBesideSamus, true, 89);
                Play("latched_on", restart: true);
                return true;

            case Doing.FlyBesideSamus:
                FlyToward(_besideLeft
                    ? PixelPosition.FromWhole(samus.Position.X.Whole - 64, 100)
                    : PixelPosition.FromWhole(samus.Position.X.Whole + 96, 104), 16);
                if (--_timer > 0)
                    return false;
                if (_besideLeft)
                {
                    (_besideLeft, _timer) = (false, 89);
                    return true;
                }

                (_doing, _timer) = (Doing.HoldSamusBeforeRelease, 257);
                Play("remorse", restart: true);
                return false;

            case Doing.BeginExit:
                Sound(Values.RemorseCrySound);
                _doing = Doing.Exit;
                return true;

            case Doing.Exit:
                var exit = PixelPosition.FromWhole(-128, 64);
                FlyToward(exit, 16);
                if (!IsOver(exit, 8, 8))
                    return false;
                Vanish();
                return false;

            case Doing.HoldSamusBeforeRelease:
                if (--_timer <= 0)
                {
                    // She is released, as from the rainbow beam: she shows the release's place in the crouch she lies
                    // in, gets to her feet and is her own again.
                    if (samus.State is DrainedState drained)
                        drained.Put(DrainedState.Pose.Released);
                    (_reactsToSamus, _doing) = (true, Doing.ReleasedFollow);
                }

                FollowSamus(samus);
                return false;

            case Doing.ReleasedFollow:
                if (FollowSamus(samus))
                    _doing = Doing.BeginExit;
                return false;

            default:
                throw new InvalidOperationException($"The giant Metroid has no step {_doing}.");
        }
    }

    /// <summary>Clamped on Samus it takes her energy every update, slowing her and her fall, until she has almost none.</summary>
    /// <param name="samus">Its prey, who loses four energy an update, or two with what protects from draining.</param>
    /// <param name="shake">Where it shakes to on this update, from where it holds on to her.</param>
    protected virtual void DrainSamus(Player samus, PixelOffset shake)
    {
        Inventory inventory = samus.Inventory;
        int energy = inventory.Amount(Inventory.Energy);
        if (energy < 2)
        {
            samus.SpeedHalvings = 0;
            _doing = Doing.BeginPostDrainPause;
            Velocity = PixelVelocity.Zero;
            Play("finish_draining", restart: true);
            (_feeding, _cries) = (false, false);

            // Her flash ends, and as she is let fall her suit's colours show.
            var drained = (IDrained)samus;
            drained.SetDrainFlash(false);
            drained.ScopeWithheld = false;
            drained.LetFallDrained(canStand: false);
            Room.Session.Sounds.RequestMusic(AfterwardMusic);
            Room.Happens(StoryMoments.BabyMetroidLetGo, Name, DataFile);
            return;
        }

        samus.Weapons.WaitAtLeast(8);
        samus.SpeedHalvings = 2;
        // Rising or falling, a speed of four pixels or more an update is cut to two, and for that update it sits a
        // pixel to the right.
        // The cut goes by the cartridge's reading of her speed, which reads one worn past rest, at the top of a rise or
        // in a moonfall, as below four. The pixel to the right goes by the speed's whole pixels as a plain count, which
        // such a speed, held at the top of its range, is far above.
        bool right = Game.Compatibility.CartridgeSpeedReadings.WholeAsCount(samus.HeldSpeedUpOrDown) >= 4;
        if (samus.MovesUpOrDownAtLeast(4))
        {
            Pixels speed = samus.Velocity.Y.Abs();
            samus.Velocity = samus.Velocity.WithY(samus.Velocity.Y.IsNegative ? -speed.WithWhole(2) : speed.WithWhole(2));
        }

        StandOver(samus.Position + shake + PixelOffset.FromWhole(right ? 1 : 0, -20));
        int taken = inventory.Can(Abilities.DrainProtection) ? 2 : 4;
        inventory.Lose(Inventory.Energy, taken >= energy ? energy - 1 : taken);
    }

    /// <summary>
    /// Stays by Samus once it has let her go. Returns whether it is time to leave: it has kept right over her long
    /// enough, or she has gone far to the left.
    /// </summary>
    /// <param name="samus">Samus, whom it hovers 18 pixels above the middle of.</param>
    /// <returns>True once it is time to leave.</returns>
    protected virtual bool FollowSamus(Player samus)
    {
        BuildLock(samus, 2);
        Velocity = GradualFlight.Toward(Position, Velocity, HoverTarget(samus.Position + PixelOffset.FromWhole(0, -18)), 8, Kick, Room.Session.Camera.View);
        return _lock >= 1024 || samus.Position.X.Whole < 128;
    }

    /// <summary>It grows surer of her the longer it is right over her, and less sure when it is not.</summary>
    /// <param name="samus">Samus, by how far across she is; how high she is does not matter.</param>
    /// <param name="reach">How far across from her, in pixels, no longer counts as right over her.</param>
    protected virtual void BuildLock(Player samus, int reach) =>
        _lock = Math.Abs(Position.X.Whole - samus.Position.X.Whole) < reach ? _lock + 2 : Math.Max(0, _lock - 1);

    /// <summary>Where it hovers: usually high over the place, and now and then, for a moment, at the place itself.</summary>
    /// <param name="followed">The place it follows: Samus's, or just above her.</param>
    /// <returns>The place it makes for.</returns>
    protected virtual PixelPosition HoverTarget(PixelPosition followed)
    {
        if (_hover > 0)
        {
            _hover--;
            return followed;
        }

        if ((Random.Last.Number & 0xFFF) >= 4064)
            _hover = 32;
        return new PixelPosition(followed.X, Pixels.FromWhole(80));
    }

    /// <summary>Once it has let Samus go, anything she does to it sends it on its way.</summary>
    protected virtual void StopFollowing()
    {
        if (_doing == Doing.ReleasedFollow)
            _doing = Doing.BeginExit;
    }

    /// <summary>Its membrane beats, slowly or fast; every few beats it cries.</summary>
    protected virtual void StepMembrane()
    {
        // The membrane waits while a fade's count runs, as through a door's fade, when its turns go on.
        if (Room.Session.Service<SharedFadeCount>().IsPastStart)
            return;
        if (--_pulseWait > 0)
            return;
        _pulseWait = _feeding ? Values.FeedingPulseUpdates : Values.CalmPulseUpdates;
        _pulseBeat = (_pulseBeat + 1) % Values.PulseBeats;
        if (_pulseBeat != Values.CryBeat || !_cries || --_criesWait > 0)
            return;
        _criesWait = Values.BeatsACry;
        Sound(_feeding ? Values.FeedingCrySound : Values.CrySound);
    }

    /// <summary>The Sidehopper it feeds on.</summary>
    /// <returns>The Sidehopper; a room without it is an error.</returns>
    protected virtual DeadSidehopper Prey() =>
        GetNodeOrNull(Victim) as DeadSidehopper
        ?? throw new InvalidOperationException($"The giant Metroid \"{Name}\" names no Sidehopper to feed on.");

    /// <summary>The rectangle of an enemy's body, about its place.</summary>
    /// <param name="enemy">The enemy; one with no body collider throws.</param>
    /// <returns>The rectangle, in the room's pixels.</returns>
    protected virtual PixelRect BodyOf(Enemy enemy) =>
        enemy.GetChildren().OfType<Collider>().FirstOrDefault(part => part.Role == ColliderRole.Body)?.Rect
        ?? throw new InvalidOperationException($"The enemy \"{enemy.Name}\" has no body collider.");

    /// <summary>Tells whatever listens that its room closes or opens.</summary>
    /// <param name="what">What they are told: "close" or "open".</param>
    protected virtual void TellRoom(string what)
    {
        this.Tell(ToldOfRoom, what);
    }

    /// <summary>Draws it toward a place.</summary>
    /// <param name="target">Where in the room it is drawn: its prey, Samus, a place beside her, or its way out.</param>
    /// <param name="divisor">How gently it is drawn: 1 the hardest, 16 the gentlest.</param>
    protected virtual void FlyToward(PixelPosition target, int divisor) =>
        Velocity = GradualFlight.Toward(Position, Velocity, target, divisor, Kick, Room.Session.Camera.View);

    /// <summary>Whether it is over something at <paramref name="place"/> reaching that far from its middle.</summary>
    /// <param name="place">The middle of the thing.</param>
    /// <param name="reachAcross">How far the thing reaches either side of it, in pixels.</param>
    /// <param name="reachDown">How far it reaches above and below it, in pixels.</param>
    /// <returns>True while it is over it.</returns>
    protected virtual bool IsOver(PixelPosition place, int reachAcross, int reachDown)
    {
        PixelRect body = BodyOf(this);
        return Math.Abs(place.X.Whole - Position.X.Whole) < body.Width / 2 + reachAcross + 1
            && Math.Abs(place.Y.Whole - Position.Y.Whole) < body.Height / 2 + reachDown + 1;
    }

    /// <summary>
    /// Knocks it away from something at <paramref name="source"/>. As on the cartridge: the grapple's angle to it between
    /// whole pixels, clockwise from up, taken backward, and the speed in 256ths of a pixel along that angle's sine across
    /// and along its sine a quarter turn on down.
    /// </summary>
    /// <param name="source">Where the thing is.</param>
    /// <param name="speed">The speed it is given, on top of its own.</param>
    protected virtual void PushAwayFrom(PixelPosition source, Pixels speed)
    {
        int away = Turns.Wrap(-CartridgeAngles.AngleClockwiseFromUp(source.X.Whole - Position.X.Whole, source.Y.Whole - Position.Y.Whole));
        int speedIn256ths = speed.Whole * 256 + speed.Fraction / 256;
        Velocity = new PixelVelocity(
            Velocity.X + CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(speedIn256ths, away)),
            Velocity.Y + CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(speedIn256ths, away + Turns.PerTurn / 4)));
    }

    /// <summary>
    /// Puts it at the whole pixels of <paramref name="spot"/>, keeping the parts of a pixel it has, as the cartridge
    /// sets the place it holds on to: what it holds is followed only to the whole pixel.
    /// </summary>
    /// <param name="spot">The place, whose parts of a pixel are not used.</param>
    protected virtual void StandOver(PixelPosition spot) =>
        Position = new PixelPosition(Position.X.WithWhole(spot.X.Whole), Position.Y.WithWhole(spot.Y.Whole));

    /// <summary>
    /// Closes the last of the way to a place, gaining speed toward it and stopping dead as it gets there. Returns
    /// whether it is there, across and down.
    /// </summary>
    /// <param name="target">The place, gone by in whole pixels.</param>
    /// <returns>True once it is there.</returns>
    protected virtual bool CloseOn(PixelPosition target)
    {
        (bool thereAcross, Pixels across) = Close(Position.X.Whole, target.X.Whole, Velocity.X);
        (bool thereDown, Pixels down) = Close(Position.Y.Whole, target.Y.Whole, Velocity.Y);
        Velocity = new PixelVelocity(across, down);
        return thereAcross && thereDown;

        static (bool There, Pixels Speed) Close(int at, int target, Pixels speed)
        {
            Pixels gain = Pixels.FromWhole(2), most = Pixels.FromWhole(5);
            int apart = at - target;
            if (apart == 0)
                return (true, speed);
            Pixels next = apart >= 0 ? (speed - gain < -most ? -most : speed - gain) : (speed + gain > most ? most : speed + gain);
            int then = at + next.Whole - target;
            bool crossed = apart >= 0 ? then <= 0 : then >= 0;
            return (crossed, crossed ? Pixels.Zero : next);
        }
    }
}
