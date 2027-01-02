using Engine.Actors;
using Engine.Collision;
using Engine.Configuration;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Game.Data;

namespace Game;

/// <summary>
/// A spin jump: the somersault a jump from a run is. It keeps its speed across only while its top speed caps it,
/// while she is reversing, or while the way she faces is held; a dash still carries her whatever is held. It can jump
/// off walls, jumps again in mid-air with the space jump, and hurts what it touches with the screw attack, or with a
/// fully charged beam. Aiming or firing straightens her out of it into a jump; steering the other way turns the spin.
/// </summary>
/// <remarks>
/// What the input asks of a spin is the first of these that holds, as the cartridge has it: the attack pressed afresh
/// straightens her out with her arm held out level, whatever else is held, unless the control scheme has her shoot as she is
/// asked to aim (<see cref="Commands.ShootAsAimed"/>); the attack held with up, with down, with
/// the angle-up action or with the angle-down action straightens her out aiming up, down, diagonally up or diagonally
/// down; the jump and the way she faces held keep the spin; up, the angle-up action, the angle-down action or down
/// straightens her out aiming so; the way she faces keeps the spin; the other way turns it.
/// </remarks>
[ModOverridable]
public partial class SpinJumpingState : PlayerState, IPlayerLook
{
    /// <inheritdoc/>
    public override bool MayLandStill(Player owner) => true;

    /// <summary>The name of the move values a spin jump is steered by.</summary>
    public const string Moves = "spin_jumping";

    /// <summary>A knockback that goes on carrying her in a spin carries her by the spin's own move values.</summary>
    public override string? MovesWhenThrown => Moves;

    /// <summary>The name, in each medium's speeds, of the least falling speed at which the space jump works.</summary>
    public const string SpaceJumpLeastFall = "space_jump_least_fall";

    /// <summary>The name, in each medium's speeds, of the falling speed at and above which the space jump no longer works.</summary>
    public const string SpaceJumpMostFall = "space_jump_most_fall";

    /// <summary>How a spin begins.</summary>
    public enum Start
    {
        /// <summary>From the ground: she is launched.</summary>
        FromGround,

        /// <summary>Out of a wall jump whose jump was let go: she keeps rising as she was.</summary>
        AfterWallJump,

        /// <summary>Out of a wall jump by steering the other way: she turns as the spin begins.</summary>
        Turning,

        /// <summary>
        /// Out of a plain jump or a fall, by a fresh press of jump (VARIA's respin, #3028): she spins on the path she
        /// was on, with no jump of her own.
        /// </summary>
        Respin,

        /// <summary>
        /// With no jump begun: she is left adrift in the spin's smaller body, as a moonwalk's turn made with the jump
        /// held leaves her when it runs out.
        /// </summary>
        Adrift,
    }

    /// <summary>How the spin begins, which its entering goes by.</summary>
    private readonly Start _start;

    /// <summary>Whether the spin has settled enough to look for a wall to jump from: see <see cref="Unasked"/>.</summary>
    private bool _looksForWalls;

    /// <summary>The updates left in which the spin is ready to jump off a wall.</summary>
    private PictureCount _ready;

    /// <summary>Whether this update's input asked the spin to turn.</summary>
    private bool _turnAsked;

    /// <summary>
    /// The picture of the spin she shows: its first is nothing, and a turn's come round from one. Not counted while
    /// the spin shows it is ready for a wall.
    /// </summary>
    private int _picture;

    /// <summary>The updates left of that picture; nothing while the spin's pictures are not counted.</summary>
    /// <remarks>
    /// Counted here and not by a <see cref="PictureCount"/>, which ends after its last picture and does not say which it
    /// is at: a turn's pictures come round again for as long as she spins, play reads which one is shown
    /// (<see cref="CountedPicture"/>), and the picture the spin starts on is no part of the turn.
    /// </remarks>
    private int _pictureLeft;

    /// <summary>How many updates that picture lasts in all.</summary>
    private int _pictureLasts = 1;

    /// <summary>
    /// The picture of the spin she shows, as play counts it, held as long as her pictures are held where she is: so a
    /// spin in water turns as slowly as the cartridge's (#4501). Null while the spin's pictures are not counted.
    /// </summary>
    internal virtual int? CountedPicture => _pictureLeft > 0 ? _picture : null;

    /// <summary>The step of <paramref name="timeline"/> that shows the picture play counts, where the timeline may draw each in several (<see cref="FrameTimeline.StepAt"/>).</summary>
    /// <param name="timeline">The spin's timeline, while its pictures are counted.</param>
    /// <returns>The step, from 0.</returns>
    internal virtual int CountedStepOf(FrameTimeline timeline) => timeline.StepAt(_picture, _pictureLasts - _pictureLeft, _pictureLasts);

    /// <summary>A spin jump from the ground.</summary>
    public SpinJumpingState()
    {
    }

    /// <summary>A spin that begins as <paramref name="start"/> says.</summary>
    /// <param name="start">What she comes into the spin out of.</param>
    public SpinJumpingState(Start start) => _start = start;

    /// <summary>The kind of spin she is in, by its look: the screw attack's, the space jump's or the plain one.</summary>
    private string _spin = "spin_jumping";

    /// <summary>Whether this update is one on which the spin is ready to jump off a wall it has found.</summary>
    private bool _showsReady;

    /// <summary>
    /// The look of the spin she is in, or of that spin braced against a wall on the updates it is ready to jump off
    /// one: the picture a wall jump is waited for in.
    /// </summary>
    public virtual string Look => _showsReady ? _spin + "_wall_ready" : _spin;

    /// <summary>
    /// The sound of the spin she shows, asked for again as a door's passage ends: chosen by her look alone, never the
    /// underwater one, as the cartridge picks it from her pose.
    /// </summary>
    public virtual string ShownSound => _spin switch
    {
        "screw_attacking" => Sounds.ScrewAttack,
        "space_jumping" => Sounds.SpaceJump,
        _ => Sounds.SpinJump,
    };

    /// <summary>
    /// The spin's smaller body, about her middle. A spin a moonwalk's turn runs out into is hers with that body at
    /// once, as the cartridge sets the spin pose's size as the turn's end takes it up.
    /// </summary>
    /// <param name="owner">Samus, whose spinning form is asked for.</param>
    public override FormAsked? EntersIn(Player owner) =>
        new FormAsked(owner.FormOr(Samus.Spinning), AroundMiddle: true, AtOnce: _start == Start.Adrift);

    /// <inheritdoc/>
    public override void Enter(Player owner)
    {
        _spin = ((Samus)owner).SpinLook();
        bool screw = _spin == "screw_attacking", space = _spin == "space_jumping";
        BeginPictures((Samus)owner, asChangeBegins: true);
        switch (_start)
        {
            case Start.FromGround:
                owner.Rise(owner.LaunchSpeed(offWall: false, owner.FormOr(Samus.Spinning)));
                AskForSpinSound(owner);
                break;

            case Start.AfterWallJump:
                BeginTurnPictures((Samus)owner);
                // Only the space jump's and the screw attack's spins keep what the wall jump gave her across.
                if (!screw && !space)
                    owner.StopAcross();
                else if (!screw)
                    owner.Room.Sounds.Request(Sounds.SpaceJump, channel: "samus");
                _looksForWalls = true;
                break;

            case Start.Turning:
                Turn(owner);
                break;

            case Start.Respin:
                AskForSpinSound(owner);
                break;

            case Start.Adrift:
                // The cartridge takes up the spin's pose here without starting a jump: she has no way up or down.
                owner.Drift();
                AskForSpinSound(owner);
                break;

            default:
                throw new InvalidOperationException($"Undefined start {_start} of a spin jump.");
        }
    }

    /// <summary>
    /// Straightens her out into a jump in <paramref name="stance"/>. The jump names the form of its stance, which is
    /// fitted before the jump is entered: with room for it she straightens out; stopped one way with no room the
    /// other she spins on as she was, as the cartridge leaves a spin that cannot grow into the pose asked for; and
    /// with no room above or below she is put in the crouch, as the cartridge puts her.
    /// </summary>
    /// <param name="stance">How she is to aim and hold her arm in the jump.</param>
    /// <param name="owner">Samus, or the player.</param>
    /// <returns>The jump.</returns>
    protected virtual PlayerState Straightened(Player owner, AirStance stance) => JumpingState.Of(owner, stance);

    /// <summary>
    /// Whether a shot held, and not pressed afresh, with a way to aim held straightens her aiming that way, before a jump
    /// held with the way ahead spins her on: the cartridge's lists of a spin's poses hold those entries ($91:A46E). A game
    /// whose lists hold none says no, and the shot held then changes nothing of the spin.
    /// </summary>
    /// <param name="owner">Samus, spinning.</param>
    /// <returns>Whether it does.</returns>
    protected virtual bool HeldShotAims(Player owner) => true;

    /// <summary>
    /// Whether up with the up angle straightens her aiming up, and the down angle aiming diagonally down, before a jump held
    /// with the way ahead spins her on. The cartridge's lists of a spin's poses take the spin first ($91:A46E); a game whose
    /// lists take those first says yes.
    /// </summary>
    /// <param name="owner">Samus, spinning.</param>
    /// <returns>Whether they do.</returns>
    protected virtual bool AnglesComeBeforeSpinning(Player owner) => false;

    /// <inheritdoc/>
    public override PlayerState? Asked(Player owner)
    {
        GameInput input = owner.Input;
        bool attack = owner.IsShotHeld(input), up = input.IsHeld(GameAction.Up), down = input.IsHeld(GameAction.Down);
        bool angleUp = input.IsHeld(Actions.AngleUp) || input.IsHeld(Actions.AimUp), angleDown = input.IsHeld(Actions.AngleDown);
        bool forward = input.IsHeld(owner.ActionAhead);
        bool backward = input.IsHeld(owner.ActionBehind);
        _turnAsked = false;

        // Straightened out, she is in a jump once this update is done.
        if (owner.IsShotPressed(input))
        {
            Aim asked = up ? (forward || backward ? Aim.DiagonalUp : Aim.Up) : down ? (forward || backward ? Aim.DiagonalDown : Aim.Down)
                : angleUp ? Aim.DiagonalUp : angleDown ? Aim.DiagonalDown : Aim.Forward;
            return Straightened(owner, asked != Aim.Forward && input.WasPressed(Commands.ShootAsAimed) ? new AirStance(asked) : new AirStance(Aim.Forward, AirArm.Out));
        }

        if (attack && HeldShotAims(owner))
        {
            if (up)
                return Straightened(owner, new AirStance(Aim.Up));
            if (down)
                return Straightened(owner, new AirStance(Aim.Down));
            if (angleUp)
                return Straightened(owner, new AirStance(Aim.DiagonalUp));
            if (angleDown)
                return Straightened(owner, new AirStance(Aim.DiagonalDown));
        }
        if (AnglesComeBeforeSpinning(owner))
        {
            if (up && angleUp)
                return Straightened(owner, new AirStance(Aim.Up));
            if (angleDown)
                return Straightened(owner, new AirStance(Aim.DiagonalDown));
        }
        if (forward && input.IsHeld(GameAction.Jump))
            return Spinning(owner);
        if (up)
            return Straightened(owner, new AirStance(Aim.Up));
        if (angleUp)
            return Straightened(owner, new AirStance(Aim.DiagonalUp));
        if (angleDown)
            return Straightened(owner, new AirStance(Aim.DiagonalDown));
        if (down)
            return Straightened(owner, new AirStance(Aim.Down));
        if (forward)
            return Spinning(owner);
        if (!backward)
        {
            owner.Aim = Aim.Forward;
            return null;
        }

        _turnAsked = true;
        return Spinning(owner);
    }

    /// <summary>She spins on, her arm at rest.</summary>
    /// <param name="owner">Samus, whose aim is made level.</param>
    /// <returns>The spin.</returns>
    protected virtual SpinJumpingState Spinning(Player owner)
    {
        owner.Aim = Aim.Forward;
        return this;
    }

    /// <summary>The spin turns once she has moved.</summary>
    /// <param name="owner">Samus, turned about where this update's input asked it.</param>
    /// <returns>Null: she is in the spin still.</returns>
    public override PlayerState? CarriedOn(Player owner)
    {
        if (_turnAsked)
            Turn(owner);
        return null;
    }

    /// <summary>
    /// With nothing asked, the spin goes on as it is. A spin looks for a wall to jump from only once it has done so,
    /// or turned, or come out of a wall jump, or met a ceiling as it rose: one held steadily from the ground does not.
    /// </summary>
    /// <param name="owner">Samus, whose aim is made level.</param>
    /// <returns>Null: she is in the spin still.</returns>
    public override PlayerState? Unasked(Player owner)
    {
        owner.Aim = Aim.Forward;
        _looksForWalls = true;
        return null;
    }

    /// <summary>
    /// Turns the spin: the dash is added into her speed, her momentum ends unless a rule keeps it
    /// (<see cref="Samus.EndMomentumTurningInSpin"/>), and she reverses. The spin's pictures come round from the first
    /// of its turn again, as the cartridge's do with the change of pose ($91:F634), so a spin that was ready to jump
    /// off a wall no longer is until it finds one again.
    /// </summary>
    /// <param name="owner">Samus, faced the other way and reversing the speed she has.</param>
    protected virtual void Turn(Player owner)
    {
        owner.TurnAround();
        ((Samus)owner).EndMomentumTurningInSpin();
        _looksForWalls = true;
        (_ready, _showsReady) = (PictureCount.Over, false);

        // The cartridge chooses the spin again as it turns, but leaves it what it is wholly under a liquid that hinders her.
        if (!owner.IsWhollyInLiquid)
            _spin = ((Samus)owner).SpinLook();
        BeginTurnPictures((Samus)owner);
        if (_spin == "space_jumping")
            owner.Room.Sounds.Request(Sounds.SpaceJump, channel: "samus");
    }

    /// <summary>Whether a liquid keeps the spin from jumping again and from hurting anything: one that hinders her, wholly over her.</summary>
    /// <param name="owner">Samus, spinning.</param>
    /// <returns>Whether it does.</returns>
    protected virtual bool IsSwamped(Player owner) => owner.IsWhollyInLiquid;

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        var samus = (Samus)owner;

        bool swamped = IsSwamped(owner);
        CountPicture(samus, swamped);
        if (!swamped)
        {
            TrySpaceJump(owner);
            if (owner.Inventory.Can(Abilities.ScrewAttack) && samus.Power(HitKinds.ScrewAttack) is { } screw)
                screw.IsActive = true;
            else if (samus.ChargeReachesSpin && samus.Power(HitKinds.ChargedSpin) is { } charged)
                charged.IsActive = true;
        }

        owner.StepDash(building: false);
        CutShort(owner);

        // The spin keeps her own speed across only while its top speed capped it, while she reverses, or while the way
        // she faces is held; kept, it no longer needs steering.
        bool capped = owner.SteerInAir(owner.Moves(Moves));
        bool forward = owner.Input.IsHeld(owner.ActionAhead);
        if (!capped && owner.Steering != Steering.Reversing && !forward)
            owner.ComeToRest();
        else if (owner.Steering == Steering.Steered)
            owner.Steering = Steering.Unsteered;
        owner.MoveAcross();

        switch (JumpsOffWall(owner))
        {
            case OffWall.Launched:
                // The wall jump takes the place of this update's rise or fall.
                owner.Room.Sounds.Request(Sounds.Land, channel: "samus");
                return WallJumpingState.Of(owner);
            case OffWall.NoRoom:
                // With no room above or below for the wall jump's taller body she is put in the crouch, as the
                // cartridge's fitting answers: the state is asked for and its fitting crouches her, with no launch.
                return WallJumpingState.Of(owner);
        }

        // Her rise stopped by a ceiling, the cartridge takes her pose up afresh though it is the pose she is in, and
        // the pose she had before it is then a spin's: from her next update the spin looks for walls.
        PlayerState? met = AirStance.FallAndLand(owner, this);
        if (ReferenceEquals(met, this))
            _looksForWalls = true;
        return met;
    }

    /// <summary>
    /// Whether she jumps off a wall this update. A wall within reach on the side away from the direction held makes
    /// the spin ready from the next update, for as long as its ready picture lasts; ready, a fresh press of the jump
    /// with the wall still there jumps off it. With the touch controls shown, a fresh press of the jump as she spins
    /// toward a wall within reach jumps off it at once, turned from it, with no press of the way away to ready the spin
    /// (#4853): too hard on a touch screen. The way away is then held for her a while (#4854). Not while play is held
    /// to the cartridge's.
    /// </summary>
    /// <param name="owner">Samus, once this update has moved her across.</param>
    /// <returns>Whether she does, or takes the crouch for want of room.</returns>
    protected virtual OffWall JumpsOffWall(Player owner)
    {
        var samus = (Samus)owner;
        bool ready = _ready.IsRunning;
        _showsReady = ready;
        _ready = _ready.Stepped(samus);

        // Its ready picture over, the spin shows its first picture again from the next update, as the cartridge's
        // ready frame starts the animation over.
        if (ready && _ready.IsOver)
            BeginPictures(samus, asChangeBegins: false);

        // With the touch controls, toward a wall: launched at once, turned from it, whether or not the spin looks for
        // walls, as one held steadily toward the wall from the ground does not, and on a touch screen the stick is.
        if (WallJumpIsAsked(owner)
            && FeelForWall(owner, owner.Facing) is ({ } toward, var ahead) && toward < samus.Values.WallJumpReach)
        {
            OffWall turned = Launch(owner, ahead);
            if (turned != OffWall.No)
            {
                owner.TurnAround();
                samus.HoldAwayFromWall();
            }

            return turned;
        }

        if (!_looksForWalls || AwayFromHeld(owner) is not { } away || FeelForWall(owner, away) is not ({ } gap, var enemy))
            return OffWall.No;

        // Ready, a fresh press of the jump launches her if the wall is nearer than her reach; something solid found
        // at her reach's very end is felt but not jumped from.
        if (ready)
            return !owner.JumpPressed || gap >= samus.Values.WallJumpReach ? OffWall.No : Launch(owner, enemy);

        _ready = PictureCount.Begin(samus, samus.Values.WallJumpReadyPictures, asChangeBegins: false);
        _pictureLeft = 0;
        return OffWall.No;
    }

    /// <summary>
    /// Launches her off the wall, as far as her body lets her: the wall jump's taller body is fitted as the cartridge fits
    /// it, so that with room she launches, blocked above and below, where the fitting answers with the crouch, she takes
    /// the crouch, and blocked otherwise she spins on. An enemy she launches from, solid or frozen, is shaken for a while
    /// where it is shown.
    /// </summary>
    /// <param name="owner">Samus, whose body is only tried here, not changed.</param>
    /// <param name="from">The enemy that is the wall; null for terrain or anything else.</param>
    /// <returns>Whether she is launched, or takes the crouch for want of room.</returns>
    protected virtual OffWall Launch(Player owner, Enemy? from)
    {
        string body = owner.FormOr(Player.Jumping);
        string? answered = owner.FormAnsweredFor(body, aroundMiddle: true);
        if (answered is null)
            return OffWall.No;
        if (answered != body)
            return OffWall.NoRoom;
        from?.ShakeFor(((Samus)owner).Values.WallJumpShakeUpdates);
        return OffWall.Launched;
    }

    /// <summary>
    /// Whether she is told to jump off the wall she spins toward (<see cref="Actions.WallJump"/>, #4853): pressed, or held on an update
    /// on which her own kept jump counts, as in a spin begun out of a turn with the jump already held.
    /// </summary>
    /// <param name="owner">Samus, by what she is told.</param>
    /// <returns>Whether it is so.</returns>
    protected virtual bool WallJumpIsAsked(Player owner) => owner.Input.WasPressed(Actions.WallJump) || (owner.JumpIsKept && owner.Input.IsHeld(Actions.WallJump));

    /// <summary>Shows the spin's first picture, held as long as her pictures are held as it begins.</summary>
    /// <param name="samus">Samus, by how long her pictures are held where she is.</param>
    /// <param name="asChangeBegins">Whether the spin begins with it, and does not come back to it from being ready for a wall.</param>
    protected virtual void BeginPictures(Samus samus, bool asChangeBegins) =>
        (_picture, _pictureLeft) = (0, samus.Values.SpinStartUpdates + samus.PictureHold(asChangeBegins));

    /// <summary>
    /// Shows the first picture of the spin's turn, as a spin taken up out of a wall jump or turned does: the cartridge
    /// takes a spin's pose up out of either at its second picture ($91:F634).
    /// </summary>
    /// <param name="samus">Samus, by how long her pictures are held where she is.</param>
    protected virtual void BeginTurnPictures(Samus samus) =>
        BeginPicture(1, TurnPictures(samus)[0] + samus.PictureHold(asChangeBegins: true));

    /// <summary>Takes the spin to a picture, to last so many updates.</summary>
    /// <param name="picture">Which picture of the spin.</param>
    /// <param name="updates">How many updates it lasts.</param>
    protected virtual void BeginPicture(int picture, int updates) => (_picture, _pictureLeft, _pictureLasts) = (picture, updates, Math.Max(updates, 1));

    /// <summary>How many updates each picture of a turn of the spin she is in is held, in order.</summary>
    /// <param name="samus">Samus, whose values give them for each kind of spin.</param>
    /// <returns>How many updates each picture is held.</returns>
    protected virtual int[] TurnPictures(Samus samus) => _spin switch
    {
        "screw_attacking" => samus.Values.ScrewAttackTurnPictures,
        "space_jumping" => samus.Values.SpaceJumpTurnPictures,
        _ => samus.Values.SpinTurnPictures,
    };

    /// <summary>
    /// Counts the picture she shows on by an update, where the cartridge's movement reads it: on the last update of
    /// one of the pictures that ask for it, a spin wholly under a liquid that hinders her asks for the underwater
    /// spin's sound. A picture whose time is up gives way to the next of its turn, and the last of a turn to the
    /// turn's first again, held as long as her pictures are held on this update.
    /// </summary>
    /// <param name="samus">Samus, whose values name the pictures that sound under water.</param>
    /// <param name="swamped">Whether she is wholly under a liquid that hinders her.</param>
    protected virtual void CountPicture(Samus samus, bool swamped)
    {
        if (_pictureLeft <= 0)
            return;
        if (swamped && _pictureLeft == 1 && samus.Values.UnderwaterSpinSoundPictures.Contains(_picture))
            samus.Room.Sounds.Request(Sounds.UnderwaterSpinJump, channel: "samus");
        if (--_pictureLeft > 0)
            return;
        int[] turn = TurnPictures(samus);
        int next = _picture >= turn.Length ? 1 : _picture + 1;
        BeginPicture(next, turn[next - 1] + samus.PictureHold(asChangeBegins: false));
    }

    /// <summary>What a fresh press of the jump at a wall comes to.</summary>
    protected internal enum OffWall
    {
        /// <summary>Nothing: she spins on.</summary>
        No,

        /// <summary>She jumps off the wall.</summary>
        Launched,

        /// <summary>The wall jump's body has no room above or below: she is put in the crouch.</summary>
        NoRoom,
    }

    /// <summary>The side away from the direction held, which the cartridge feels for a wall on: right when left is held, and otherwise left when right is; none with neither.</summary>
    /// <param name="owner">Samus, by the directions she holds, whichever way she faces.</param>
    /// <returns>The side; null for none.</returns>
    protected virtual Facing? AwayFromHeld(Player owner) =>
        owner.Input.IsHeld(GameAction.Left) ? Facing.Right : owner.Input.IsHeld(GameAction.Right) ? Facing.Left : null;

    /// <summary>
    /// Feels for a wall as the cartridge does: by trying a move of her reach to <paramref name="side"/>. Returns the
    /// whole pixels between her and what would stop that move, or null when nothing would. The trying
    /// leaves her where she is but for her part of a pixel: terrain that would stop her leaves it across as a stop
    /// against it would, and a solid she lies exactly against takes it away up and down. It is tried as her move across
    /// is made, as the cartridge's is: a block her body power breaks, as the screw attack does a bomb block, is broken
    /// by it and stops nothing.
    /// </summary>
    /// <param name="owner">Samus, whose part of a pixel the trying may change.</param>
    /// <param name="side">The side felt on.</param>
    /// <returns>The pixels between, null for no wall; and the enemy that is the wall, null for terrain, anything else, or none.</returns>
    protected virtual (int? Gap, Enemy? Enemy) FeelForWall(Player owner, Facing side)
    {
        (MoveResult tried, PixelPosition rest) = owner.TryBodyAcross(side.Toward(Pixels.FromWhole(((Samus)owner).Values.WallJumpReach)), owner.BodyMoves, clearsWay: true);
        if (!tried.Blocked)
            return (null, null);
        var enemy = tried.BlockedBy?.CollisionOwner as Enemy;
        if (tried.BlockedByTerrain)
            owner.Position = owner.Position with { X = owner.Position.X.WithFraction(rest.X.Fraction) };
        else
            owner.Position = owner.Position with { Y = owner.Position.Y.WithFraction(rest.Y.Fraction) };
        return (Math.Abs(tried.Moved.Whole), enemy);
    }

    /// <summary>
    /// Jumps again in mid-air when the space jump is on: on a fresh press of jump while she is falling, not rising and
    /// not adrift, and only while her falling speed is within the window of the medium she was last in, unless the
    /// infinite Space Jump takes the window away (#3030, VARIA's patch of the branch at $90:A493). The jump sets the spin
    /// up again, as a turn does, and so asks for the Space Jump's sound when hers is the Space Jump's spin; the Screw
    /// Attack's looping sound, and a plain spin's, go on from where they are, as the cartridge's setting up of a spin
    /// from a spin asks for no other ($91:F624).
    /// </summary>
    /// <param name="owner">Samus, sent up afresh at a jump's launch speed where she jumps.</param>
    protected virtual void TrySpaceJump(Player owner)
    {
        if (!owner.Inventory.Can(Abilities.SpaceJump) || !owner.JumpPressed || owner.IsRising || owner.IsAdrift)
            return;
        Pixels falling = owner.Velocity.Y;
        // The least speed is the medium's she was in as her last update ended, as the cartridge remembers it.
        bool inWindow = falling >= ((Samus)owner).MediumLastEntered.Speed(SpaceJumpLeastFall) && falling < owner.Medium.Speed(SpaceJumpMostFall);
        if (!inWindow && !Game.Settings.CartridgePlay.Allows(owner.Room.Session, ((Samus)owner).InfiniteSpaceJump))
            return;
        owner.Rise(owner.LaunchSpeed(offWall: false, owner.Form));
        if (_spin == "space_jumping")
            owner.Room.Sounds.Request(Sounds.SpaceJump, channel: "samus");
    }

    /// <summary>
    /// Asks for the sound of the spin she is in. Wholly under a liquid that hinders her a spin begins, turns and
    /// jumps again in silence: the cartridge's choice of spin leaves there before it asks for any sound. The plain
    /// spin's is not asked for while a scene is showing her, as the cartridge's cinematics leave it out.
    /// </summary>
    /// <param name="owner">Samus, by the liquid she is in and what is switched on.</param>
    protected virtual void AskForSpinSound(Player owner)
    {
        if (owner.IsWhollyInLiquid)
            return;
        string sound = SpinSound(owner);
        if (sound == Sounds.SpinJump && ((Samus)owner).IsShownByScene)
            return;
        owner.Room.Sounds.Request(sound, channel: "samus");
    }

    /// <summary>The sound of the spin she is in, out of a liquid.</summary>
    /// <param name="owner">Samus, by whether the screw attack or the space jump is switched on.</param>
    /// <returns>The sound's name.</returns>
    protected virtual string SpinSound(Player owner) =>
        owner.Inventory.Can(Abilities.ScrewAttack) ? Sounds.ScrewAttack
        : owner.Inventory.Can(Abilities.SpaceJump) ? Sounds.SpaceJump
        : Sounds.SpinJump;

    /// <summary>Left and right held together are read as the way ahead: the spin keeps its way.</summary>
    /// <param name="owner">Samus, by the way she faces.</param>
    /// <returns>-1 for left, 1 for right.</returns>
    public override int ReadsBothAcross(Player owner) => Forward(owner);
}
