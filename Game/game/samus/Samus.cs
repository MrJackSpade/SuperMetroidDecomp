using Engine.Configuration;
using System.Collections.ObjectModel;
using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <summary>
/// This game's player: the engine's player controller plus what is hers. Her morph ball is the engine's low form,
/// which the morph ball switches on and the spring ball lets jump; wall jumping, crouching and the dash are the
/// engine's, switched on for her in her scene. Hers alone are her suits and reserve tanks,
/// the speed booster's boost and stored shine, and her own states. What she is armed with is the control schemes' (<see cref="Schemes.Armament"/>).
/// </summary>
[ModKind("samus")]
[ModOverridable]
public partial class Samus : Player, ICanBeSeized, IDrained, IGrapples, IHearsItemsSelected, ISpinJumps, IStandsAtRest, ITakesTheHyperBeam, ILendsBeamColours, ILooksByXray, IMovesAsAirborne, ISettlesForARide, IShoots, IShownByScenes, ITakesHitsRegardless, IWarnsOfLowEnergy, IWearsASprite, Engine.Core.ITakes<Assists.TesterAssists>, Engine.Core.ITakes<ElevatorJourney>, Engine.Core.ITakes<Compatibility.EscapeAndDrainCount>, Engine.Core.ITakes<Compatibility.LeftoverStridePace>, Engine.Core.ITakes<Schemes.SamusSchemes>
{
    /// <summary>The session's tester's assists, handed as this is made.</summary>
    internal Assists.TesterAssists _assists = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Assists.TesterAssists>.Take(Assists.TesterAssists service) => _assists = service;

    /// <summary>The session's elevator's journey, handed as this is made.</summary>
    internal ElevatorJourney _journey = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<ElevatorJourney>.Take(ElevatorJourney service) => _journey = service;

    /// <summary>The session's count the escape and the drain share, handed as this is made.</summary>
    internal Compatibility.EscapeAndDrainCount _drainCount = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Compatibility.EscapeAndDrainCount>.Take(Compatibility.EscapeAndDrainCount service) => _drainCount = service;

    /// <summary>The session's pace of a stride the cartridge left over, handed as this is made.</summary>
    internal Compatibility.LeftoverStridePace _stridePace = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Compatibility.LeftoverStridePace>.Take(Compatibility.LeftoverStridePace service) => _stridePace = service;

    /// <summary>The session's control schemes, handed as this is made.</summary>
    internal Schemes.SamusSchemes _schemes = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Schemes.SamusSchemes>.Take(Schemes.SamusSchemes service) => _schemes = service;

    /// <inheritdoc/>
    public override SamusValues Values => (SamusValues)base.Values;

    /// <inheritdoc/>
    protected override SamusValues NewValues() => new();

    /// <inheritdoc/>
    public override void _Ready()
    {
        base._Ready();
        if (!Godot.Engine.IsEditorHint())
        {
            AddChild(new VisorLight { Name = "VisorLight", Of = this }, forceReadableName: false, InternalMode.Back);
            AddChild(new BodyGlow { Name = "BodyGlow", Of = this }, forceReadableName: false, InternalMode.Back);
            _stepBubbles = new StepBubbles();
            AddChild(new Effects.ShotsInDepth { Name = "ShotsInDepth", Of = this }, forceReadableName: false, InternalMode.Back);
        }
    }

    /// <summary>The name of the form her body takes in a spin jump.</summary>
    public const string Spinning = "spinning";

    /// <summary>The name of the form her body takes swinging on the grapple beam.</summary>
    public const string Swinging = "swinging";

    /// <summary>The name of the form her body takes facing the screen: on an elevator, at a station, aboard her ship.</summary>
    public const string FacingForward = "facing_forward";

    /// <summary>
    /// What the cartridge's turn to face the screen where she stands does to her place, once she has the front view's
    /// form (taken with no feeling for room, as the cartridge sets the front pose outright): unless the body she had
    /// was the front view's already, she is lifted three pixels, whatever is above her, and the view takes her to have
    /// stood there. Her body keeps the shape it had until her next update, so it still says which she had. The states
    /// in which she turns so call it as they are entered.
    /// </summary>
    public virtual void TurnToFaceForward()
    {
        if (Body.Rect.Height / 2 == HalfHeightOf(FacingForward))
            return;
        Position += PixelOffset.FromWhole(0, -Values.FrontViewLift);
        Room.Camera.TakePlayerToHaveStoodAtY(Position.Y.Whole);
    }

    /// <summary>
    /// A station she stands in turns her to face the screen as the cartridge's save station does: the front pose set
    /// outright, her arm let go, and lifted as that turn lifts her (<see cref="TurnToFaceForward"/>).
    /// </summary>
    public override void TurnToFaceOut()
    {
        Aim = Aim.Forward;
        TakeFormOutright(FacingForward);
        TurnToFaceForward();
    }

    /// <summary>
    /// At rest on the ground in the front view's body, as a save station lets her go, she stands facing the screen as
    /// she is, until right or left turns her: the cartridge leaves her in the front pose.
    /// </summary>
    public override PlayerState StateAtRest() =>
        Form == FacingForward && IsOnGround ? StandingForwardState.Of(this, turns: false) : base.StateAtRest();

    /// <summary>How far a crash's echoes have turned about her, which one crash leaves for the next.</summary>
    public virtual CrashOrbitTravel OrbitTravel { get; } = new();

    /// <summary>What may make her body an attack, the screw attack, the boost and the like, by the kind of hit each is named for.</summary>
    private readonly Dictionary<string, BodyPower> _powers = new(StringComparer.Ordinal);

    /// <summary>Whether she was crouched or in the low form as the update began: one who is then neither, and ends it crouching down, has crouched down on it.</summary>
    private bool _lowFromStart;

    /// <summary>The name of the liquid's type her feet were in as her last update ended; null for the air.</summary>
    private string? _liquidLastEntered;

    /// <summary>Her aim as the update began, before its input was read: a jump from a crouch and a moonwalk's shot go by it.</summary>
    private Aim _aimAtUpdateStart;

    /// <summary>The jump from the ground she is in while it gathers itself; none once it has gathered.</summary>
    private JumpingState? _gatheringJump;

    /// <summary>
    /// Those that go by what happens to her: the controls, which find her as she comes into a room, and the achievements. She
    /// tells each of them and asks nothing of any.
    /// </summary>
    internal virtual List<ISamusFollower> Followers { get; } = [];

    /// <summary>Whether she is in a spin jump.</summary>
    public virtual bool IsSpinJumping => State is SpinJumpingState;

    /// <summary>Whether she spins in the air: in a spin jump, or off a wall.</summary>
    public virtual bool IsSpinningInTheAir => State is SpinJumpingState or WallJumpingState;

    /// <summary>Whether a change of the item selected sounds now: not while she spins in the air, looks through the scope or has the grapple's line out.</summary>
    public virtual bool HearsItemSelected => State is not (SpinJumpingState or WallJumpingState or XrayState) && Grapple is not { IsOut: true };

    /// <summary>
    /// Whether a claw that carries its catch off can take hold of her now: not while she spins, is on the grapple beam
    /// (swinging, held in place by it or against a wall by it), is thrown back by a hurt, or is seized already.
    /// </summary>
    public virtual bool CanBeCarriedOff =>
        State is not (SpinJumpingState or GrapplingState or GrappleLockedState or GrappleWallGrabState or DamageBoostState or GrabbedState);

    /// <summary>Whether she stands at rest: standing, facing a side or forward.</summary>
    public virtual bool StandsAtRest => State is StandingState or StandingForwardState;

    /// <summary>Whether she is in a spin jump that sounds as a space jump.</summary>
    public virtual bool IsSpaceJumping => State is SpinJumpingState { ShownSound: Sounds.SpaceJump };

    /// <summary>Shows her colours, as they stand, on something that is not hers, or takes them back from it.</summary>
    /// <param name="thing">What draws the picture.</param>
    /// <param name="shown">Whether it is shown them; otherwise they are taken back.</param>
    public virtual void ShowBeamColoursOn(Engine.Ui.IRecoloured thing, bool shown) => Colours.ShowOnAnother(thing, shown);


    /// <summary>What she holds still: what her state does, and what her X-ray scope suspends, through any state (<see cref="SamusXray.Suspends"/>).</summary>
    public override Engine.World.Stopped Stops => base.Stops | (Xray?.Suspends ?? Engine.World.Stopped.Nothing);

    /// <summary>
    /// After a message or the pause screen cut off every sound, asks again, as the cartridge does, for the speed
    /// booster's sound at full boost, a charge's that had begun to sound, the low-energy warning and the grapple's
    /// sound while it is out, in that order. A spin's sound is not asked for: the cartridge's test for a spin reads
    /// her facing in place of her movement and never passes.
    /// </summary>
    public override void ResumeSoundsAfterSilence()
    {
        if (IsBoosting)
            Room.Sounds.Request(Sounds.SpeedBoosterResumed, channel: "samus");
        if (ChargeIsSounding)
            Room.Sounds.Request(Sounds.ChargingResumed, channel: "weapons");
        if (Inventory.Amount(Amounts.Energy) <= Values.LowEnergy)
            Room.Sounds.Request(Sounds.LowEnergy, channel: "warning");
        if (Grapple is { IsOut: true })
            Room.Sounds.Request(Sounds.GrappleLatch, channel: "weapons");
    }

    /// <summary>The body power of the given name, or null when her data gives her none of that name.</summary>
    /// <param name="name">The power's name in her data, one of <see cref="HitKinds"/>.</param>
    /// <returns>The power; null for none.</returns>
    public virtual BodyPower? Power(string name) => _powers.GetValueOrDefault(name);

    /// <summary>
    /// The view follows her slowly as her state says, and also while her grapple's line swings her fast in a pose
    /// other than her swinging one, as the cartridge's swing asks it to whatever her pose (<c>$9B:BD95</c>).
    /// </summary>
    public override SlowFollowing? ViewFollowsSlowly =>
        base.ViewFollowsSlowly ?? (Grapple?.Swinging is { TurnsFast: true } ? GrapplingState.FastSwingView : null);

    /// <summary>Whether the enemies' shots are being tried against her, all of which land once the trying has begun.</summary>
    private bool _shotsLand;

    /// <summary>
    /// The cartridge looks once at whether she was lately hurt before it tries the enemies' shots against her, and
    /// tries none while her body is a weapon: speed boosting, shinesparking, screw attacking or spinning charged, the
    /// pseudo screw among them: any damage at all that her touch deals.
    /// </summary>
    protected internal override bool BeginEnemyShots()
    {
        if (!base.BeginEnemyShots() || IsInvincible || BodyPowers.Any(power => power.IsActive))
            return false;
        _shotsLand = true;
        return true;
    }

    /// <inheritdoc/>
    protected internal override void EndEnemyShots() => _shotsLand = false;

    /// <summary>Every shot that overlaps her on one update lands: the first does not make her shrug off the rest.</summary>
    /// <param name="hit">The hit, by whose side and kinds the engine's own rule goes where neither of hers says it lands.</param>
    protected override bool ShrugsOff(Hit hit) => !_shotsLand && !_landsRegardless && base.ShrugsOff(hit);

    /// <summary>Whether the hit being taken lands on her safe or not, for as long as <see cref="TakeHitRegardless"/> takes it.</summary>
    private bool _landsRegardless;

    /// <summary>
    /// Lands a hit on her whether or not a hit a moment ago has made her safe: the few things of the cartridge that
    /// test for her themselves and do not ask, as Mother Brain's rings. She is hurt, safe afresh and knocked back as
    /// by any hit.
    /// </summary>
    /// <param name="hit">The hit, which her hurtbox takes as it takes any.</param>
    /// <returns>What came of it.</returns>
    public virtual HitResult TakeHitRegardless(Hit hit)
    {
        _landsRegardless = true;
        HitResult result = TakeHit(hit, Hurtbox);
        _landsRegardless = false;
        return result;
    }

    /// <summary>
    /// A shot of her own that has been turned on her lands as the cartridge has it ($A0:9785). None does while a shot
    /// she fired a moment ago still holds her bombs off, nor while her body is a weapon. The first that lies on her
    /// lands whether or not a hit a moment ago has made her safe, and is gone on its next update. It takes what its
    /// damage comes to after her suit, but for exactly <see cref="SamusValues.UnfeltDamage"/>, which takes nothing; either way she
    /// is made safe and knocked back, and always to her right: the cartridge works out the side from a place in its
    /// memory that is not the shot's.
    /// </summary>
    /// <param name="shots">The shots that meet her this update.</param>
    protected internal override void MeetOwnShots(IReadOnlyList<Projectile> shots)
    {
        ArgumentNullException.ThrowIfNull(shots);
        if (_bombsHeldOff.IsRunning || BodyPowers.Any(power => power.IsActive) || OwnShotOn(shots) is not { } shot)
            return;
        shot.GoLeavingNothing();
        Hit hit = shot.Hit with { At = Position };
        if (DamageFrom(hit) == Values.UnfeltDamage)
            hit = hit with { Damage = 0 };
        TakeHitRegardless(hit);
    }

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);

        _powers.Clear();
        foreach ((string name, BodyPowerData power) in Values.BodyPowers ?? [])
        {
            // An enemy her body harms makes no cry: the blow has a sound of its own (OnBodyPowerLanded). And it
            // flashes for its own count of updates, without the eight a weapon's hit adds, which its data counts in.
            var made = new BodyPower(name, power.Damage, [.. power.Kinds.Select(kind => new HitKind(kind))])
            {
                Quiet = true,
                FlashFewer = Values.WeaponFlashUpdates,
            };
            _powers[name] = made;
            AddBodyPower(made);
        }

        _grappleOrigins = AimedPlaces.From(Values.GrappleOrigins);

        _shotHeights.Clear();
        foreach ((string look, int height) in Values.ShotHeights ?? [])
            _shotHeights[look] = height;

        if (Values.Grapple is { } grapple)
            Grapple?.ReadValues(grapple);

        _flarePlaces = AimedPlaces.None;
        _flareTurningPlaces.Clear();
        if (Values.ChargeFlare is { } flare)
        {
            _flarePlaces = AimedPlaces.From(flare.Places);
            _grappleFlarePlaces = AimedPlaces.From(flare.GrapplePlaces);
            foreach ((string held, Point place) in flare.TurningPlaces)
                _flareTurningPlaces[held] = new Vector2I(place.X, place.Y);
            Flare?.ReadValues(flare);
        }

        if (Values.ArmCannon is { } armCannon)
            Visual?.ReadArmCannon(armCannon);
        if (Values.BallRoll is { } ballRoll)
            Visual?.ReadBallRoll(ballRoll);
        SuitLight.ReadValues(Values.SuitLight);

        BombSpreadThrows = [.. Values.BombSpreadThrows.Select(throws => new Vector2((float)throws.X.ToNumber(), (float)throws.Y.ToNumber()))];

        // Her weapons are read with her values, and again with them as what is laid over the assets changes, as a mod's
        // option is switched (#4859).
        WeaponStats[] weapons = [.. Values.WeaponFiles.Values.Select(file => WeaponStats.Read(content, file))];
        if (Weapons.All.Count == 0)
        {
            foreach (WeaponStats weapon in weapons)
                Weapons.Add(weapon);
        }
        else
        {
            Weapons.ReadAgain(weapons);
        }
    }

    /// <inheritdoc/>
    protected override void OnReady()
    {
        _woreVaria = Inventory.Owns(Equipment.VariaSuit);
        _woreGravity = Inventory.Owns(Equipment.GravitySuit);
        ReadColours();
    }

    /// <inheritdoc/>
    protected override void OnEnteredRoom(Room room)
    {
        Visual?.Bind(room.Content);

        // Her shinespark is shown by a look that gives draw_shinespark, where one does.
        room.JoinDrawn(DrawnShinespark.Name, this, static samus => samus._drawnShinespark = new DrawnShinespark(samus));

        // A door's load of the room loads her suit's colours ($91:DEE6): what quicksand left on her goes.
        _boostColoursLeft = false;

        // A scope's beam stranded open does not come with her; what it suspended stays suspended.
        Xray?.LeaveRoom();

        // Her shots do not come with her into a room, and the count her crash's echoes left goes with them, as do
        // the hold a shot put on her bombs and the wait the last shot left before the next: the cartridge ends that
        // wait with the rest of her shots' record as the room is loaded.
        OrbitTravel.Clear();
        _bombsHeldOff = Countdown.Over;
        Weapons.SetWait(0);
        (_blastEnded, _flashBomb) = (null, null);

        // A room with no liquid forgets the medium she was last in; one with a liquid keeps it, as the cartridge does.
        if (!room.GetChildren().OfType<Liquid>().Any())
            _liquidLastEntered = null;
    }

    /// <summary>Her shinespark, as a thing a look shows in the game's place; none where no look gives the function that draws it.</summary>
    private DrawnShinespark? _drawnShinespark;

    /// <summary>Whether her shinespark is shown as the game shows it, her suit glowing and echoes behind her, not left to a look that shows it in its place.</summary>
    private bool _showsOwnShinespark = true;

    /// <summary>Whether her echoes are shown: not in a shinespark a look shows in the game's place.</summary>
    internal virtual bool ShowsEchoes => _showsOwnShinespark || State is not ShinesparkState;

    /// <summary>
    /// Her shinespark as a thing a look draws in the game's place (#5311): the looks that give <c>draw_shinespark</c> are asked
    /// to draw it each frame shown in every room she is in, in a shinespark or not, so that what one leaves goes on after it,
    /// handed it as a look sees it (<see cref="SeenShinespark"/>). Where the last of them asks (<c>draw_base()</c>) her suit
    /// glows, gives off its light and leaves echoes as the cartridge's do, and otherwise it keeps its own colours. The
    /// shinespark itself, its sounds and its timing stay the game's.
    /// </summary>
    /// <param name="samus">Samus, whose shinespark it is, and who shows it herself where a look asks.</param>
    private sealed class DrawnShinespark(Samus samus) : Engine.Looks.IDrawnByLook
    {
        /// <summary>The name a look draws it by, after <c>draw_</c>.</summary>
        public const string Name = "shinespark";

        /// <summary>The shinespark as a look sees it, made the first time one asks; null before.</summary>
        private SeenShinespark? _seen;

        /// <summary>The name a look draws it by, <see cref="Name"/>.</summary>
        public string LookName => Name;

        /// <summary>The shinespark as a look sees it, a <see cref="SeenShinespark"/>.</summary>
        public object Seen => _seen ??= new SeenShinespark(samus);

        /// <summary>Has her show her shinespark herself, or leave it to the look, from the next update her colours are chosen on.</summary>
        /// <param name="shown">Whether she shows it, as the last look asked by <c>draw_base()</c>.</param>
        public void ShowOwn(bool shown) => samus._showsOwnShinespark = shown;
    }

    /// <summary>
    /// The medium she was in as her last update ended: that of the liquid her feet were then in, whatever her suit
    /// makes of it, or air. The cartridge remembers it as her animation runs, and her space jump reads it.
    /// </summary>
    public virtual PlayerMedium MediumLastEntered => MediumsInForce.First(medium => medium.MediumName == (_liquidLastEntered ?? PlayerMedium.Air));

    /// <summary>
    /// Out of water in a spin or a wall jump, without the gravity suit, her spin's sound is asked for again, after the
    /// splash's own, as the cartridge asks as she leaves.
    /// </summary>
    /// <param name="liquid">The liquid whose surface she crossed.</param>
    /// <param name="entered">Whether she went into it, or came out.</param>
    protected override void OnSplashed(Liquid liquid, bool entered)
    {
        if (!entered && liquid.Type.Name == Game.Data.Liquids.Water && !Inventory.Can(Abilities.FreeInLiquid)
            && MovedAs is SpinJumpingState or WallJumpingState)
        {
            Room.Sounds.Request(Sounds.SpinJumpResumed, channel: "samus");
        }
    }

    /// <summary>The update, by the room's count, of her last move up or down, and her body and place up and down as it began.</summary>
    private (long Update, PixelRect Body, Pixels Y) _moveDownBegan = (-1, default, default);

    /// <summary>
    /// Her body as the cartridge's blocks find it as her move up or down meets them: as the first of this update's began, before
    /// whatever it and the change of pose a landing makes do to her, as the cartridge reads her place and her half-height as of
    /// then ($90:E6B0, $90:EC22); as it is on an update she makes none.
    /// </summary>
    internal virtual PixelRect BodyAsMoveDownBegan => _moveDownBegan.Update == Room.UpdateNumber ? _moveDownBegan.Body : BodyRect;

    /// <summary>Where she was up and down as the first move up or down of this update began (<see cref="BodyAsMoveDownBegan"/>).</summary>
    internal virtual Pixels YAsMoveDownBegan => _moveDownBegan.Update == Room.UpdateNumber ? _moveDownBegan.Y : Position.Y;

    /// <inheritdoc/>
    public override MoveResult MoveDownBy(Pixels distance, bool clearsWay = false)
    {
        if (_moveDownBegan.Update != Room.UpdateNumber)
            _moveDownBegan = (Room.UpdateNumber, BodyRect, Position.Y);
        return base.MoveDownBy(distance, clearsWay);
    }

    /// <summary>
    /// Her landing leaves its dust and makes its sound, a harder one from a fast fall, on her feet or as a ball. A
    /// landing that is not a hard one and came down at a whole number of pixels an update, none included, does neither.
    /// </summary>
    protected override void OnLanded()
    {
        // Come down aiming straight down she is in the plain landing, which aims level from this update on. So she
        // is come down out of a damage boost, in which she cannot shoot, whatever she aimed at before she was hurt.
        if (State is DamageBoostState || (Aim == Aim.Down && State is JumpingState or FallingState))
            Aim = Aim.Forward;

        // Come down out of a spin or a wall jump, the spin's sound is stopped by the landing itself, whatever the
        // landing: the screw attack's by its own stop where she spun as one. The cartridge asks this as she lands
        // (`$91:F046`), besides the stop it asks once she has been shown out of the spin; a scene's showing of her
        // asks neither.
        if (State is SpinJumpingState or WallJumpingState && !IsShownByScene)
        {
            bool screw = State is SpinJumpingState { ShownSound: Sounds.ScrewAttack };
            Room.Sounds.Request(screw ? Sounds.ScrewAttackStop : Sounds.SpinJumpStop, channel: "samus");
        }

        bool hard = LandedAtLeast(Values.HardLandingSpeed);
        if (!hard && LandingSpeed.Fraction == 0)
            return;
        base.OnLanded();
        Room.Sounds.Request(hard ? Sounds.HardLand : Sounds.Land, channel: "samus");
    }

    /// <summary>
    /// A landing out of a spin or a wall jump takes a spin's landing to settle. One come down in a stance that aims
    /// straight up settles without a landing's first picture: the cartridge starts a standing pose that aims up,
    /// taken up out of another pose that aims up, on its second picture. The stance is the one she held as she came
    /// down, whatever the update's input then asks.
    /// </summary>
    /// <param name="from">What she came down in, by whose stance the aim she held is known.</param>
    /// <returns>How many updates each picture of the settling lasts, in order.</returns>
    public override IReadOnlyList<int> SettlingPicturesAfter(PlayerState from)
    {
        if (from is SpinJumpingState or WallJumpingState)
            return Values.SpinLandingPictures;
        IReadOnlyList<int> landing = base.SettlingPicturesAfter(from);
        Aim held = from switch
        {
            JumpingState jump => jump.Stance.Aim,
            FallingState { Stance: { } fall } => fall.Aim,
            _ => Aim,
        };
        return held == Aim.Up ? [.. landing.Skip(1)] : landing;
    }

    /// <summary>
    /// With her feet under a liquid that does not hinder her, as with the gravity suit, a picture that follows another
    /// is held no longer at all, while the first picture of a change begun there is held as out of any liquid: the
    /// cartridge gives a pose it begins her slowing for its delay, and takes the delay away on every update she
    /// stands in such a liquid. Where her feet are is where they are as the picture is asked for, after the update's
    /// move, as the engine's own rule has it.
    /// </summary>
    /// <param name="asChangeBegins">Whether it is the first picture of a change begun now, and not one that follows another.</param>
    /// <param name="inForm">The form a change of posture begins to take, at whose feet the liquid is asked after; null for any other picture.</param>
    /// <returns>How many updates longer the picture is held.</returns>
    public override int PictureHold(bool asChangeBegins, string? inForm = null) =>
        !asChangeBegins && FeetAreInLiquid && MediumAt(Feet).MediumName == PlayerMedium.Air ? 0 : base.PictureHold(asChangeBegins, inForm);

    /// <summary>
    /// A missile or a super missile of hers that explodes, on a wall or on an enemy, cuts a longer wait between her
    /// shots to twenty updates, and leaves a shorter one, as the cartridge's missile does as it becomes its explosion.
    /// </summary>
    /// <param name="shot">The shot of hers that ended, told by the kinds of its hit.</param>
    public override void OnShotEnded(Projectile shot)
    {
        if (shot.Hit.CarriesAny([new HitKind(HitKinds.Missile), new HitKind(HitKinds.SuperMissile)]))
            Weapons.WaitAtMost(Values.MissileImpactWait);
    }

    /// <summary>What was fired takes its places among her shots, and does to her what it does (<see cref="Fired"/>).</summary>
    /// <param name="weapon">What was fired; a bomb holds nothing off.</param>
    /// <param name="shots">What the firing launched, which her shots' places and her rules may still change.</param>
    protected internal override void OnFired(WeaponStats weapon, IReadOnlyList<Projectile> shots)
    {
        StartFromShotPlaces(weapon, shots);
        Fired(weapon.Name, shots);
    }

    /// <summary>
    /// Whether what she is doing is one of the cartridge's movements of the air, which is not whether anything lies
    /// under her: a jump, a spin, a fall, a wall jump, the flight out of a swing on the grapple beam, and the ball off
    /// the ground. Thrown by a bomb she is as she was thrown (<see cref="BombJumpingState.MovesAsAirborne"/>). Thrown
    /// back by a hurt or boosted by one, turning about in the air, changing her posture, on the grapple beam, or in
    /// any of her special moves she is not, wherever she is. What chooses by her movement and not by her place, as
    /// Mother Brain chooses her attacks, asks this.
    /// </summary>
    public virtual bool MovesAsAirborne => State switch
    {
        JumpingState or SpinJumpingState or FallingState or WallJumpingState or GrappleReleasedState => true,
        CrawlingState crawling => crawling.IsAirborne,
        BombJumpingState thrown => thrown.MovesAsAirborne,
        _ => false,
    };

    /// <summary>
    /// Whether this update's input, which asked <paramref name="asked"/> of the state she is in, asks her for a
    /// pose other than the one she is in: another state, the same one aiming another way, or a taller form her
    /// crouch had no room for, which is asked for all the same. Input that asks for nothing asks for none.
    /// </summary>
    /// <param name="asked">What the input asked for; null for nothing, her own state where it goes on.</param>
    /// <returns>Whether it does.</returns>
    public virtual bool AsksAnotherPose(PlayerState? asked) =>
        asked is not null && (!ReferenceEquals(asked, State) || Aim != _aimAtUpdateStart || asked is CrouchingState { RefusedTaller: true });

    /// <summary>
    /// How far, in whole pixels, the view takes her to have moved at most on an update something that holds her has
    /// placed her: a Yapping Maw, Draygon, or the grapple's line as it swings her, takes hold of her or stops her at an angle.
    /// </summary>
    public const int PlacedViewCap = 12;

    /// <summary>
    /// Has the view take her to have moved no more than <see cref="PlacedViewCap"/> each way on this update, once
    /// something has put her where she now is: the view follows the placement by that much and its one pixel more.
    /// </summary>
    public virtual void CapViewAfterPlacing()
    {
        Room.Camera.CapFollowUpOrDown(Position.Y, PlacedViewCap);
        Room.Camera.CapFollowAcross(Position.X, PlacedViewCap);
    }

    /// <summary>
    /// Holds the view to following her by <see cref="PlacedViewCap"/> and its one pixel more, each way, once a Yapping
    /// Maw or Draygon has placed her, as the cartridge's cap for those two does: where she stands that far or further
    /// from where the view takes her to have stood, she is taken to have stood that far off, on the side she moved
    /// toward, past her and not behind her. Only the distance reaches the view, which goes the way she went; the
    /// side decides which of the two parts of a pixel is taken from the other. A view that has tracked nothing since
    /// it was placed is left as it is.
    /// </summary>
    public virtual void CapViewAsHeld()
    {
        Camera view = Room.Camera;
        if (view.PlayerTakenToHaveStoodAt is not { } stood)
            return;
        int down = Position.Y.Whole - stood.Y, across = Position.X.Whole - stood.X;
        if (Math.Abs(down) >= PlacedViewCap)
            view.TakePlayerToHaveStoodAtY(Position.Y.Whole + Math.Sign(down) * PlacedViewCap);
        if (Math.Abs(across) >= PlacedViewCap)
            view.TakePlayerToHaveStoodAtX(Position.X.Whole + Math.Sign(across) * PlacedViewCap);
    }

    /// <summary>Launches her in a shinespark at once, whatever she is doing, with no shine stored needed and no windup: she first moves in it on her next update. A shine she has stored is spent. The way she faces is left as it is.</summary>
    /// <param name="across">The way she flies across: 1 right, -1 left, 0 neither.</param>
    /// <param name="down">The way she flies up or down: -1 up, 0 neither.</param>
    public virtual void LaunchShinespark(int across, int down) => ChangeState(ShinesparkState.Of(this, across, down));

    /// <summary>
    /// Where what holds the first of her shots' places stands, a shot or what a shot left there, and the room's corner
    /// when nothing holds it. The cartridge's Metroids, struck by a shot or a bomb, are pushed away from here, and
    /// not from what struck them.
    /// </summary>
    public virtual PixelPosition FirstShotStands => ShotPlaces.StandsIn(ShotsPool, 0) ?? PixelPosition.FromWhole(0, 0);

    /// <summary>
    /// Where what holds the highest of her shots' places that holds anything stands; null when none does. The
    /// cartridge's pirates watch that one alone, and look no lower when it is far off: a walking pirate counts a shot
    /// and what a shot left, a ninja only a shot still flying (<paramref name="flyingOnly"/>).
    /// </summary>
    /// <param name="flyingOnly">Whether a place held only by what a shot left behind it is passed over.</param>
    /// <returns>The place; null for none.</returns>
    public virtual PixelPosition? HighestShotStands(bool flyingOnly)
    {
        string pool = ShotsPool;
        for (int place = Weapons.PlacesIn(pool) - 1; place >= 0; place--)
        {
            if (ShotPlaces.StandsIn(pool, place, flyingOnly) is { } stands)
                return stands;
        }

        return null;
    }

    /// <summary>Empties one of her shots' places, counted from nought: what holds it is gone with no ending of its own.</summary>
    /// <param name="place">The place, from 0.</param>
    public virtual void ClearShotPlace(int place) => ShotPlaces.ClearPlace(ShotsPool, place, Room);

    /// <summary>
    /// A count of hers taken past nothing runs on as the cartridge's does, which keeps it in a signed word: down to
    /// the least such a word holds, and past that it comes round to the most. The Crystal Flash takes so.
    /// </summary>
    public Samus() => Inventory.OneFewerPastNothing = static left => left == short.MinValue ? short.MaxValue : left - 1;

    /// <summary>Her shots are kept in the cartridge's numbered places (<see cref="Compatibility.CartridgeShotPlaces"/>).</summary>
    protected override ShotPools MakeShotPools() => new Compatibility.CartridgeShotPlaces();

    /// <summary>The numbered places her shots hold.</summary>
    public virtual Compatibility.CartridgeShotPlaces ShotPlaces => (Compatibility.CartridgeShotPlaces)Weapons.Pools;

    /// <summary>The pool her beams, missiles and super missiles share their places in.</summary>
    protected virtual string ShotsPool => Weapons.All.First(weapon => weapon.Name == Arsenal.Beam).Pool;

    /// <summary>
    /// The view also leads the other way for as long as a knockback she has left still has time to run: through the
    /// first of a damage boost, and through whatever she left the boost for. Once that time is up it leads the way
    /// she faces, which in a boost is the way it carries her. Walking backwards it leads the way she faces, not the
    /// way she goes. Facing out of the screen she faces neither way, and the view leads as it does for anyone not
    /// facing left: to the right.
    /// </summary>
    public override Facing ViewFacing =>
        SamusLooks.FacesOut(this) ? Facing.Right
        : State is DamageBoostState { KnockbackRuns: true } || _knockbackCarried.IsRunning ? Facing.Opposite()
        : base.ViewFacing;

    /// <summary>Whether she is in a jump's or a fall's pose: jumping, falling, or thrown upright by a bomb, which keeps her jump's pose.</summary>
    protected virtual bool InAJumpsPose => State is JumpingState or FallingState or BombJumpingState { Pose: BombJumpingState.ThrowPose.Jump };

    /// <summary>
    /// Sets her aim: the angle actions aim diagonally, and aiming up straight up on the ground; crouched, the way she
    /// faces held (with no new press of up) aims level, for it stands her up; up aims up, or diagonally up
    /// while she steers, except in a crouch, where it does not aim; down aims down in the air, or diagonally down while she steers. On the ground down aims only
    /// with a direction. Running with a direction held, she aims level or diagonally and never straight up; running,
    /// she aims level on the update a fresh press of down crouches her, a direction held or not. In a jump
    /// or a fall up and down win over the angle actions, and standing still up does; elsewhere the angle actions win.
    /// In a jump or a fall an aim straight down stays, with nothing held or only the jump, until something else is asked.
    /// </summary>
    public override void AimFromInput()
    {
        bool up = Input.IsHeld(GameAction.Up), down = Input.IsHeld(GameAction.Down);
        bool angleUp = Input.IsHeld(Actions.AngleUp), angleDown = Input.IsHeld(Actions.AngleDown), aimUp = Input.IsHeld(Actions.AimUp);
        bool steering = Intent != 0;
        bool grounded = IsOnGround;

        // In a jump, with nothing held at all, her aim stays while she moves across: the cartridge takes a pose for no input
        // only for a jump at a standstill ($91:81A9, $91:8304).
        if (State is JumpingState && !Input.AnyHeld && Velocity.X != default)
            return;

        // In the air an aim straight down stays until something else is asked: a direction, another aim, or the attack.
        bool staysDown = !grounded && Aim == Aim.Down && InAJumpsPose
            && !up && !angleUp && !angleDown && !aimUp && !steering && !IsShotHeld(Input);
        if (staysDown)
            return;
        if (State is RunningState && Values.CanCrouch && Values.CrouchWhileRunning && Input.WasPressed(GameAction.Down))
            // A fresh press of down crouches her out of the run with her arm level, whatever else is held, a direction
            // or none: down aims her diagonally only once it has been held into the run.
            Aim = Aim.Forward;
        else if (State is RunningState && steering)
            Aim = angleUp || aimUp ? Aim.DiagonalUp : angleDown ? Aim.DiagonalDown : up ? Aim.DiagonalUp : down ? Aim.DiagonalDown : Aim.Forward;
        else if (InAJumpsPose)
            // In a jump or a fall up and down are tested before the angle actions. Aiming up is diagonally up there, though up
            // aims straight up: the cartridge, whose aiming up is both angle actions held, tests the angle-up one first.
            Aim = up ? (steering ? Aim.DiagonalUp : Aim.Up) : down ? (steering ? Aim.DiagonalDown : Aim.Down)
                : angleUp || aimUp ? Aim.DiagonalUp : angleDown ? Aim.DiagonalDown : Aim.Forward;
        else if (aimUp)
            // On the ground she aims straight up; in the air as in a jump.
            Aim = grounded ? Aim.Up : Aim.DiagonalUp;
        else if (State is CrouchingState && !Input.WasPressed(GameAction.Up) && Input.IsHeld(ActionAhead))
            // Crouched, the way she faces held stands her up with her arm level, whatever angle or down is held with it.
            Aim = Aim.Forward;
        else if (up && !steering && State is StandingState or RunningState)
            // Standing, up alone is tested before either angle action.
            Aim = Aim.Up;
        else if (angleUp)
            Aim = Aim.DiagonalUp;
        else if (angleDown)
            Aim = Aim.DiagonalDown;
        else if (up && State is not CrouchingState)
            // Crouched, up alone stands her up with her arm level; she aims up once she has stood.
            Aim = steering ? Aim.DiagonalUp : Aim.Up;
        else if (down && steering)
            // Standing, running and crouching never aim straight down, on the ground or for the update one of them
            // is in the air: only a jump or a fall does, and those have settled their aim above.
            Aim = Aim.DiagonalDown;
        else
            Aim = Aim.Forward;
    }

    /// <summary>Up, down, her two angle actions and aiming up aim.</summary>
    public override bool AimIsHeld => base.AimIsHeld || IsAngleHeld(Input);

    /// <summary>Whether <paramref name="input"/> asks for an aim that is not one of the directions: either angle, or up.</summary>
    /// <param name="input">What she is told on an update.</param>
    /// <returns>Whether it does.</returns>
    protected internal virtual bool IsAngleHeld(GameInput input) => input.IsHeld(Actions.AngleUp) || input.IsHeld(Actions.AngleDown) || input.IsHeld(Actions.AimUp);

    /// <summary>The poses she runs in. Each is the same run; changing from one to another is what moves her a pixel on.</summary>
    protected internal enum RunPose
    {
        /// <summary>Running with her arm at her side.</summary>
        Plain,

        /// <summary>Running with her arm held out, having fired.</summary>
        Firing,

        /// <summary>Running aiming diagonally up.</summary>
        AimedUp,

        /// <summary>Running aiming straight up, as a game whose runs may aim so has her (Redux's poses $0D and $0E).</summary>
        AimedStraightUp,

        /// <summary>Running aiming diagonally down.</summary>
        AimedDown,
    }

    /// <summary>The pose she last ran in.</summary>
    private RunPose _runPose;

    /// <summary>
    /// The pose she runs in next: as she aims; else with her arm out once she has fired, for as long as she runs on
    /// without aiming; a run just begun has not fired yet.
    /// </summary>
    /// <param name="alreadyRunning">Whether she was running on the update before.</param>
    /// <returns>The pose.</returns>
    protected virtual RunPose NextRunPose(bool alreadyRunning) => Aim switch
    {
        Aim.Up => RunPose.AimedStraightUp,
        Aim.DiagonalUp => RunPose.AimedUp,
        Aim.DiagonalDown => RunPose.AimedDown,
        _ => alreadyRunning && (_runPose == RunPose.Firing || IsShotHeld(Input)) ? RunPose.Firing : RunPose.Plain,
    };

    /// <summary>
    /// The side her pose is on as the cartridge has it, which is what its enemies read when they ask which way she
    /// faces. It is the way she looks in every pose but a moonwalk's, whose side is the way she walks: walking
    /// backwards to the left she looks right, and to an enemy that hides from her gaze she faces left.
    /// </summary>
    public override Facing PoseFacing => State is MoonwalkingState ? Facing.Opposite() : Facing;

    /// <inheritdoc/>
    protected override void Leaving(PlayerState from, PlayerState to)
    {
        // Knocked back out of a moonwalk she is turned to face the way she walked: the cartridge's moonwalk pose
        // faces that way (PoseFacing), and its knockback takes the pose's side. The knockback itself goes the way the
        // hit sent it.
        if (from is MoonwalkingState && to is KnockedBackState)
            Facing = Facing.Opposite();

        // A turn in the air that ends of itself into a jump's pose hands a fresh press of the attack to the next update's
        // firing too, as a jump's pose taken up asked for does (Entering): the cartridge's change of pose out of the turn
        // keeps the press for its next shot however the turn ended ($91:F5E6, $0B5E).
        if (from is AirTurningState && to is JumpingState && IsShotPressed(Input))
            _shotHanded = true;
    }

    /// <summary>
    /// As the cartridge does, a run about to be taken up in a pose she is not already running in first moves her one
    /// pixel on, the way she was headed: as a run starts, as her running pose changes (her arm coming out or her aim
    /// changing), and on each update she runs on with nothing asked of her. A wall in that pixel stops the run and she
    /// stands against it.
    /// </summary>
    /// <param name="from">What she is in as the update's input is answered.</param>
    /// <param name="to">What she is to be in; the same where it goes on.</param>
    /// <param name="unasked">Whether the input asked nothing of <paramref name="from"/>.</param>
    /// <returns>
    /// What she is in after all: a shinespark where a jump spends a stored shine, a stop at a wall, the crouch she had
    /// no room to jump from, or <paramref name="to"/>.
    /// </returns>
    protected override PlayerState Entering(PlayerState from, PlayerState to, bool unasked)
    {
        // Standing up from a crouch, the cartridge's change of pose tests the ground a little below her feet, among the
        // blocks she stands on, as the standing pose: on an elevator's blocks that is a stand at its door, an update
        // before her first move upright makes one. The test is made for a stand-up refused for want of room too.
        if (from is CrouchingState && (to is StandingState or ChangingPostureState { Then: StandingState } || (!unasked && StandUpRefused(to))))
            NoteElevatorStand(new PixelRect(BodyRect.Left, BodyRect.Bottom, BodyRect.Width, 1));

        // A jump from a crouch with her arm level starts lifted off the ground, as the cartridge has it: by the lift,
        // once the taller body of the jump has been fitted. Her arm is as it was before this update's input, as the
        // old pose she jumped from was.
        if (from is CrouchingState && to is JumpingState)
        {
            // The jump's taller body is fitted first, her feet where they were; with no room for it she stays crouched.
            if (!TrySetForm(FormOr(Jumping)))
                return from;

            // Then she is lifted as she is, whatever is above her: a plain change of where she is, which the view
            // follows as it follows a move.
            if (_aimAtUpdateStart == Aim.Forward)
                Position += PixelOffset.FromWhole(0, -Values.CrouchJumpLift);
        }

        // A crouched turn made aiming, up or on a slant, is given up on an update with nothing held: every one of
        // the cartridge's aimed crouched turns, to the left and to the right alike, names the plain crouch facing
        // left as the pose it falls back to. A crouched turn made with her arm level goes on.
        if (unasked && ReferenceEquals(from, to) && from is TurningState { Crouched: true } && Aim != Aim.Forward)
        {
            (Facing, Aim) = (Facing.Left, Aim.Forward);
            return CrouchingState.Of(this);
        }

        // A fresh press of the attack on the update a jump's pose is taken up, or changed, hands the shot to the
        // next update's firing. A flight off a swing already shown in a jump's pose takes none up as it becomes the jump.
        bool takesUpPose = !ReferenceEquals(from, to) && from is not GrappleReleasedState { Look: "jumping" };
        if (to is JumpingState handing && IsShotPressed(Input) && (takesUpPose || handing.TookUpStance))
            _shotHanded = true;

        // Every turn out of a moonwalk hands a shot to the next update's firing, whatever is pressed, to leave the way
        // the moonwalk aimed: the way she faced and her aim as this update began, as the moonwalk's pose had them.
        // The turn the jump makes of it fires that shot from heights of its own.
        if (from is MoonwalkingState moonwalk && to is TurningState turn)
        {
            (_shotHanded, _wayHanded) = (true, (Facing, _aimAtUpdateStart));
            _moonwalkJumpTurn = ReferenceEquals(moonwalk.JumpTurn, turn) ? turn : null;
        }

        if (to is JumpingState jump)
        {
            if (ReferenceEquals(from, to))
            {
                // A stance taken up within a jump spends the shine, and the windup starts lifted.
                if (jump.TookUpStance && SpendsShine(jump.Stance))
                    return ShinesparkState.Of(this, lifted: true);
            }
            else if (jump.FromGround)
            {
                Aim = FirstJumpAim(from);
                _gatheringJump = jump;
            }
            else if (from is SpinJumpingState or WallJumpingState or DamageBoostState or AirTurningState && SpendsShine(jump.Stance) &&
                CanTakeForm(FormOr(Jumping), aroundMiddle: true))
            {
                // Straightened out of a spin or a wall jump where the taller body fits, let go of a damage boost, or
                // come out of a turn in the air aiming up.
                return ShinesparkState.Of(this, lifted: false);
            }
        }

        if (to is not RunningState)
            return to;
        bool alreadyRunning = from is RunningState;

        // A run taken up afresh starts its stride again.
        if (!alreadyRunning && Values.RunStrideUpdates.Length > 0)
            BeginStridePicture(0, Values.RunStrideUpdates[0] + PictureHold(asChangeBegins: true));

        // A run that goes on with nothing asked of it stays in the pose it has: fire held with no way held brings no
        // arm out, so that fire held with a way afterwards still does, and steps her on for it. A run taken up out of
        // a moonwalk begins in the plain running pose, aiming level, whatever aim is held: the moonwalk's poses give
        // way to that one alone, and the aim held is taken up, with its step, on the update after.
        bool fromMoonwalk = from is MoonwalkingState;
        if (fromMoonwalk)
            Aim = Aim.Forward;
        RunPose pose = fromMoonwalk ? RunPose.Plain : alreadyRunning && unasked ? _runPose : NextRunPose(alreadyRunning);
        bool stepsOn = !alreadyRunning || unasked || pose != _runPose;
        _runPose = pose;
        if (!stepsOn)
            return to;
        Facing headed = from is MoonwalkingState ? Facing.Opposite() : Facing;

        // Stopped by a wall or by something solid, the run does not begin: she is left in the wall-stop pose, aiming
        // as she was. The step is a move of her own across, made after the update's move by the body that move left
        // her: sloped ground ahead of it takes its share of the pixel, as of any move, and her body being a weapon
        // breaks what it can ahead of it. It is not put on a slope's surface afterwards, as the cartridge's is not.
        PixelPosition stood = Position;
        MoveResult step = MoveBodyAcross(OverSlopes(headed.Toward(Pixels.FromWhole(1))), BodyMoves with { Slopes = SlopeTreatment.IgnoreMiddleHeld }, clearsWay: true);
        if (!step.Blocked)
            return to;

        // Something solid found ahead, an enemy frozen or solid, stops the run without moving her across at all: the
        // cartridge only feels for it. What lying exactly against it does to her place down stays done. Terrain's
        // stop leaves her brought up against it.
        if (!step.BlockedByTerrain)
            Position = Position with { X = stood.X };
        return from is WallStoppedState ? from : WallStoppedState.Of(this);
    }

    /// <summary>
    /// The aim of the first pose of a jump from the ground, as the cartridge chooses it on the press: from standing,
    /// up with up held, else diagonally up with the angle-up action or aiming up held, else diagonally down with the angle-down
    /// action held, else level; from anything else, level.
    /// </summary>
    /// <param name="from">What she jumps from.</param>
    /// <returns>The aim.</returns>
    protected virtual Aim FirstJumpAim(PlayerState from)
    {
        if (from is not StandingState)
            return Aim.Forward;
        return Input.IsHeld(GameAction.Up) ? Aim.Up
            : Input.IsHeld(Actions.AngleUp) || Input.IsHeld(Actions.AimUp) ? Aim.DiagonalUp
            : Input.IsHeld(Actions.AngleDown) ? Aim.DiagonalDown
            : Aim.Forward;
    }

    /// <summary>A wall she runs into leaves her in the wall-stop pose, whose input is asked in its own order.</summary>
    protected internal override PlayerState StoppedByWall() => WallStoppedState.Of(this);

    /// <summary>
    /// She has run into a wall once she moves in the wall-stop pose, from the update after the wall stopped her, and only
    /// while she pushes on: holding the way she faces, or moving across by anything. The cartridge's block is touched by a
    /// move into it, which holding the way makes each frame, and a move of nothing touches nothing ($94:971E), so she who
    /// stands against it at rest runs into nothing.
    /// </summary>
    public override bool MovedAgainstWall => MovedAs is WallStoppedState
        && (TriedToMoveAcross || Input.IsHeld(Facing == Facing.Right ? GameAction.Right : GameAction.Left));

    /// <inheritdoc/>
    public override bool IsSeenDoing(string doing) => doing switch
    {
        PlayerDoings.Running => State is RunningState,
        PlayerDoings.Rolling => State is CrawlingState { IsAirborne: false },
        PlayerDoings.SpinJumping => State is SpinJumpingState,
        PlayerDoings.Boosting => IsBoosting,
        PlayerDoings.Shinesparking => State is ShinesparkState { IsWindingUp: false, IsCrashing: false },
        PlayerDoings.ShowingShinespark => _showsOwnShinespark && IsSeenDoing(PlayerDoings.Shinesparking),
        PlayerDoings.ScrewAttacking => Power(HitKinds.ScrewAttack) is { IsActive: true },
        PlayerDoings.CrystalFlashing => State is CrystalFlashState { Look: "crystal_flash" },
        _ => throw new ArgumentException($"\"{doing}\" is nothing a look may ask Samus is doing.", nameof(doing)),
    };

    /// <inheritdoc/>
    public override Engine.Actors.Components.ActorVisual? ChargeShown => Flare?.GlowInFront;

    /// <inheritdoc/>
    public override IEnumerable<Engine.Actors.Components.ActorVisual> Visuals =>
        new Node?[] { Visual, Flare }.OfType<Node>().SelectMany(part => part.GetChildren()).OfType<Engine.Actors.Components.ActorVisual>();

    /// <summary>
    /// The jump a gathering gives way to spends a stored shine as it is taken up, and the windup starts lifted. It is
    /// the stance she is then taking up that says so, as the cartridge's change of pose does: a gathering that the
    /// way ahead cut short gives way to a jump steered ahead, which spends none.
    /// </summary>
    /// <param name="jump">The jump that has gathered, by the stance asked of it.</param>
    /// <returns>The shinespark it becomes; null where the jump goes on.</returns>
    protected override PlayerState? JumpGathered(JumpingState jump)
    {
        _gatheringJump = null;
        return SpendsShine(jump.StanceAsked) ? ShinesparkState.Of(this, lifted: true) : null;
    }

    /// <summary>
    /// The count of the updates of a hurt: none while she is not hurt. A knockback starts it at one, and so does energy
    /// found lost after she is shown while there is none; a flying shinespark holds it, and its windup and its crash
    /// end it.
    /// </summary>
    private int _hurt;

    /// <summary>A flying shinespark holds a hurt at its own count: none is heard while it flies, nor colours her.</summary>
    public virtual void HoldHurtForSpark() => _hurt = Values.SparkHurtCount;

    /// <summary>A shinespark's windup and its crash end a hurt.</summary>
    public virtual void EndHurt() => _hurt = 0;

    /// <summary>
    /// Counts a hurt on, once an update, just before her colours are chosen, and says the count it stood at, which her
    /// colours read for its flash (none with no hurt): on its count of the sound she is heard to be hurt; the count it
    /// reaches for recovery asks again for the sound the hurt cut short; and it ends on reaching its last. While a
    /// suit is being put on it is not counted, as nothing but the suit colours her.
    /// </summary>
    /// <returns>The count it stood at.</returns>
    protected virtual int CountHurt()
    {
        if (_hurt == 0 || State is CollectingSuitState)
            return 0;
        int before = _hurt;

        // Pinned in a beam, thrown back, her hurt is not heard: it is still counted and colours her. Nor is it heard
        // while a scene shows her, as the opening's flashbacks do.
        if (before == Values.HurtSoundCount && !IsShownByScene && State is not DrainedState { Posed: DrainedState.Pose.Pinned })
            Room.Sounds.Request(Sounds.SamusHurt, channel: "samus");
        int after = ++_hurt;
        if (after == Values.HurtRecoveryCount)
            RecoverSoundAfterHurt();
        if (after >= Values.HurtEndCount)
            _hurt = 0;
        return before;
    }

    /// <summary>
    /// Asks again, at the priority that gives way late, for the sound a hurt cut short: her spin's while she spins, or
    /// else arms the charge's sound to be asked for again where a charge has begun to sound and the attack is held;
    /// with her grapple beam out, the grapple's own sound and nothing else. A wall jump asks for neither: which of the
    /// spin's sounds is its own is not kept.
    /// </summary>
    protected virtual void RecoverSoundAfterHurt()
    {
        if (Grapple is { IsOut: true })
        {
            Room.Sounds.Request(Sounds.GrappleLatch, channel: "weapons", priority: SoundPriority.High);
            return;
        }

        if (SpinSound is { } spinSound)
            Room.Sounds.Request(spinSound, channel: "samus", priority: SoundPriority.High);
        else if (ChargeIsSounding && IsShotHeld(Input))
            _chargingSoundArmed = true;
    }

    /// <summary>Whether the spring ball was switched on in the last update she played: what a pause's end compares with.</summary>
    private bool _springBallWasOn;

    /// <summary>
    /// What follows, as a pause ends, from what was switched on or off on its pages. Her beams show the colours of
    /// those now switched on. With the speed booster switched on, a run that has its momentum and no boost begun
    /// begins one; with it switched off her boost and her run's momentum end and her echoes are gone at once. With
    /// the spring ball switched either way, the ball is taken to be on the ground where it is.
    /// </summary>
    public virtual void ReconcileAfterPause()
    {
        ShowBeamColours();
        ShowSuitColours();
        RestartWallJumpSpin();

        // The spring ball switched on or off puts the ball in its pose of the ground where it is, in the air too,
        // with its speed left as it was: so a ball in the air may then jump as from the ground.
        if (State is CrawlingState ball && Inventory.Can(Abilities.JumpInBall) != _springBallWasOn)
            ball.TakeAsOnGround();
        if (Inventory.Can(Abilities.SpeedBoost))
        {
            if (HasMomentum && _boostStage < 0)
                OnMomentumBegan();
            return;
        }

        // Her run's speed stays until her next move looks at it, as the cartridge's does. The place her screw attack's
        // glow and the speed booster's share starts over as well, as play resumes ($91:E633).
        EndBoost();
        EndMomentum();
        (_cyclePlace, _speedGlowLeft) = (0, 1);
        Visual?.ClearEchoes();
    }

    /// <inheritdoc/>
    protected override void BeforeMoving()
    {
        // Her shots have been fired: the record of her moves that they inherit from starts over before she moves.
        ForgetMovesShotsTake();

        // Each update's movement says anew which of her body's powers are at work; they stay so for what touches her
        // afterwards, the enemies of the next update among it. The speed booster's breaks the blocks in her way for
        // as long as she is boosting, whatever her movement: the cartridge's blocks go by the boost's count.
        foreach (BodyPower power in BodyPowers)
            (power.IsActive, power.ClearsWay) = (false, false);
        if (IsBoosting && State is not ShinesparkState && Power(HitKinds.SpeedBoost) is { } boost)
            boost.ClearsWay = true;
        StrikeInWallJump();
    }

    /// <summary>
    /// Clears the record of her moves that a shot takes its share of her speed from, as the cartridge does once her
    /// shots have been fired and have moved, before the enemies act ($90:EB05). It is cleared as she comes to move;
    /// what becomes a shot of hers on an enemy's turn before that, turned another way, has it cleared first, and so
    /// takes nothing of her movement (#5651). Not while her reserves refill her or she is dying: the cartridge clears
    /// it only where it handles her firing, which it does not then (it does under the X-ray scope), so what her last
    /// moves recorded is still there for the first shot afterwards.
    /// </summary>
    protected virtual void ForgetMovesShotsTake()
    {
        if (State is not (RefillingFromReservesState or DyingState))
            _shotInheritance.Clear();
    }

    /// <summary>
    /// A shot of hers that is turned takes nothing of her movement and sets off from a whole pixel, as the cartridge's
    /// does ($90:BE00, #5651): a missile and a bomb's burst take her movement of the next update, when they set off.
    /// </summary>
    /// <param name="shot">The shot turned.</param>
    protected internal override void OnShotTurned(Projectile shot)
    {
        ArgumentNullException.ThrowIfNull(shot);
        ForgetMovesShotsTake();
        shot.Position = PixelPosition.FromWhole(shot.Position.X.Whole, shot.Position.Y.Whole);
    }

    /// <summary>
    /// The speed booster's power makes her body an attack on what touches it on an update whose movement steps her
    /// dash, from the update after she reaches full boost: running, in the air, turning, as a ball on the ground.
    /// Movement that steps no dash, a change of posture, standing, a crouch, a knockback, leaves her body no attack
    /// though the boost's count stands at full: the cartridge's enemies go by what her last movement left. It takes the
    /// place of what her spin made her body: the cartridge keeps one kind of blow for her body, and the boost's is set as
    /// the dash is stepped, after the spin set a screw attack's or a charged spin's ($90:981E, $90:A501, $90:A509), so a
    /// boost at full touches enemies as the boost and spends no charge.
    /// </summary>
    protected override void OnDashStepped()
    {
        if (!IsBoosting || Power(HitKinds.SpeedBoost) is not { } boost)
            return;
        boost.IsActive = true;
        foreach (string spin in (string[])[HitKinds.ScrewAttack, HitKinds.ChargedSpin])
        {
            if (Power(spin) is { } spun)
                spun.IsActive = false;
        }
    }

    /// <inheritdoc/>
    protected override void BeforeState()
    {

        // The tester's assists keep her ammunition from being found at none within her update.
        _assists.LendAmmo(Room.Session);

        // The scope's beam takes its step before anything of her input: whoever has hold of her, it goes on.
        Xray?.StepBeam(this);
        _springBallWasOn = Inventory.Can(Abilities.JumpInBall);
        _bombsHeldOff = _bombsHeldOff.Stepped();
        // A shot handed over by the last update's change of pose is this update's to fire, or is lost.
        (_shotHandedNow, _shotHanded) = (_shotHanded, false);
        (_wayHandedNow, _wayHanded) = (_wayHanded, null);
        StartCrystalFlashIfOffered();

        // A windup or a bomb's throw going on beneath her pose is hers only while her own input poses her: put out of her own control, as
        // the scope and a knockback put her, or thrown by a bomb, she is moved as those move her, as the cartridge's
        // movement of theirs takes its place.
        if (MovedInsteadBy is WindupBeneathAPose or BombThrowBeneathAPose && (!State.InControl || State is BombJumpingState))
            MovedInsteadBy = null;
        _ranFromStart = State is RunningState;
        _rolledFromStart = Decides(PlayerDecisions.RollingBuildsDash) && State is CrawlingState { IsAirborne: false } && MayJumpWhileCrawling;
        _lowFromStart = Form is Crouching or Crawling;
        _spunAtStart = State is SpinJumpingState or WallJumpingState;
        _aimAtUpdateStart = Aim;
        TakeItemCommands();

        // The suits she owns as her turn begins are what an item collected this update is told from. A beam that
        // became hers otherwise than by an item, as the hyper beam does, shows its colours now.
        (_woreVaria, _woreGravity) = (Inventory.Owns(Equipment.VariaSuit), Inventory.Owns(Equipment.GravitySuit));
        ShowNewBeamColours();
    }

    /// <summary>Shows the colours of the beams she has switched on, if she owns a beam she did not when this last looked.</summary>
    protected virtual void ShowNewBeamColours()
    {
        int beams = BeamsOwned;
        if (beams > _beamsOwned)
            ShowBeamColours();
        _beamsOwned = beams;
    }

    /// <summary>
    /// What this update's input asks of the state she is in. A bomb's throw going on beneath her pose is told when that is
    /// another pose, which ends it.
    /// </summary>
    protected override PlayerState? ChooseState(PlayerState current)
    {
        PlayerState? chosen = ChooseOwnState(current);
        if (MovedInsteadBy is not BombThrowBeneathAPose thrown || IsInputLockedFromState)
            return chosen;
        PlayerState? asked = chosen ?? current.Asked(this);
        if (AsksAnotherPose(asked))
            thrown.EndByInput();
        return asked;
    }

    /// <summary>What this update's input asks of the state she is in where she answers it in a way of her own; null to leave the asking to the state.</summary>
    /// <param name="current">The state she is in.</param>
    /// <returns>The state asked for; null for none of her own.</returns>
    protected virtual PlayerState? ChooseOwnState(PlayerState current)
    {
        GameInput input = Input;

        // Crouched or stopped by a wall while her scope holds time still about her own control (X-Mode), her input is
        // the scope's turn alone, as the cartridge's frozen time gives those poses' input to the scope's turning
        // ($91:FCAF) and not to their lists: the way behind her held turns her in the scope, under its beam, and
        // nothing else is answered, so a crouch is locked.
        if (current is CrouchingState or WallStoppedState && Xray is { HoldsTime: true })
            return input.IsHeld(ActionBehind) ? XrayState.Of(this, underOpenBeam: true) : current;
        // The command to roll up, or out, in a state the cartridge never rolls her up in (#5255): into the ball out of standing,
        // a run, a turn, a moonwalk or a stop at a wall, where she may crawl; out of it, to a crouch. A scheme gives it at a press
        // of MORPH, and a mod's rule where it has one. In a crouch, in the air and out of a wall jump it is carried out where the cartridge
        // rolls her up at a press of down. Locked from her input, she is not asked for it.
        if (input.WasPressed(GameAction.Crawl) && !IsInputLockedFromState)
        {
            if (current is CrawlingState)
                return LeaveLowForm();
            if (MayCrawl && current is StandingState or RunningState or TurningState or MoonwalkingState or WallStoppedState)
                return TakeLowForm();
        }

        switch (current)
        {
            case StandingState or RunningState or CrouchingState:
                if (JumpPressed)
                {
                    // A jump from a run is a spin; from standing or a crouch it is a plain jump, whatever is held. A
                    // press of down in the same update crouches her instead.
                    if (current is RunningState && !(Values.CanCrouch && Values.CrouchWhileRunning && input.WasPressed(GameAction.Down)))
                        return SpinJumpingState.Of(this);
                    return null;
                }

                // On the update her landing's own end falls, that end outranks what is asked of her stance: the
                // moonwalk and the aim straight up wait an update, as a run and a turn do. A press of down crouches her
                // before the moonwalk is tried, as the cartridge's list has it: the standing state crouches her.
                bool crouchAsked = Values.CanCrouch && input.WasPressed(GameAction.Down);
                if (current is StandingState { LandingEndsNow: false } && !crouchAsked && input.IsHeld(Commands.Moonwalk))
                {
                    // The moonwalk is taken up aiming as asked, angle-down tested first whichever way she faces.
                    Aim = MoonwalkAim(angleDownFirst: true);
                    return MoonwalkingState.Of(this);
                }

                // Standing and aiming up, a direction the way she faces does not start a run; a press of down still crouches
                // her first.
                if (current is StandingState { LandingEndsNow: false } && !crouchAsked && input.IsHeld(Actions.AimUp) &&
                    Intent != 0 && Intent > 0 == (Facing == Facing.Right))
                {
                    AimFromInput();
                    return current;
                }

                // Crouched and aiming up, the way she faces held does not stand her up: the cartridge's list for the crouch
                // tries aiming up before it tries a direction. What is pressed afresh is tried first, as the crouch tries it: up,
                // the way behind her, and down.
                if (current is CrouchingState && input.IsHeld(Actions.AimUp) &&
                    Intent != 0 && Intent > 0 == (Facing == Facing.Right) && !input.WasPressed(GameAction.Up) && !input.WasPressed(GameAction.Down) &&
                    !input.WasPressed(ActionBehind))
                {
                    AimFromInput();
                    return current;
                }

                if (ScopeStarts(input))
                    return TakeUpScope();
                if (GrappleAsked(input) && Grapple is { } grapple)
                    grapple.Fire(this);

                // Settling from a landing she keeps the aim she came down in while nothing is asked of her that the
                // landing answers: the standing state, asked, would lower it.
                return KeepsLandingAim(current) ? current : null;

            case WallStoppedState:
                // Stopped against a wall she may still look through the scope or fire the grapple.
                if (ScopeStarts(input))
                    return TakeUpScope();
                if (GrappleAsked(input) && Grapple is { } againstWall)
                    againstWall.Fire(this);
                return null;

            case TurningState { Crouched: false } turn:
                // A turn holding a shot handed out of a moonwalk takes a fresh press of the attack, with the grapple
                // beam selected, as a firing of it, which the turn's pose, aiming nowhere, gives up at once.
                if (HandedWay is not null && GrappleAskedAfresh(input) && Grapple is { } fromTurn)
                    fromTurn.FireAimingNowhere(this);

                // A turn becomes a spin jump while the jump and the way she now faces are held; a turn begun aiming
                // needs the jump pressed afresh. One that takes no jump, begun aiming diagonally up, becomes no spin.
                if (!turn.TakesJump)
                    return null;
                bool towardFacing = Intent != 0 && Intent > 0 == (Facing == Facing.Right);
                bool jumps = Aim == Aim.Forward ? input.IsHeld(GameAction.Jump) : JumpPressed;
                return towardFacing && jumps ? SpinJumpingState.Of(this) : null;

            case WallJumpingState:
                // The first of these that holds, as the cartridge has it: a press of down curls her up; the direction
                // behind her turns the wall jump into a spin that way; the angle-up action makes it a jump aiming
                // diagonally up, the angle-down action one aiming diagonally down, the attack one with her arm held
                // out level; the jump held keeps it; anything else lets it go into a spin.
                if (input.WasPressed(GameAction.Crawl) && MayCrawl)
                    return TakeLowForm();
                if (input.IsHeld(ActionBehind))
                    return SpinJumpingState.Of(this, SpinJumpingState.Start.Turning);
                if (input.IsHeld(Actions.AngleUp) || input.IsHeld(Actions.AimUp))
                    return JumpingState.Of(this, new AirStance(Aim.DiagonalUp));
                if (input.IsHeld(Actions.AngleDown))
                    return JumpingState.Of(this, new AirStance(Aim.DiagonalDown));
                if (IsShotHeld(input))
                    return JumpingState.Of(this, new AirStance(Aim.Forward, AirArm.Out));
                return input.IsHeld(GameAction.Jump) ? current : SpinJumpingState.Of(this, SpinJumpingState.Start.AfterWallJump);

            case JumpingState { GatheringListens: true } when Facing == Facing.Left && input.IsHeld(GameAction.Right) && !Decides(PlayerDecisions.JumpGathersUnheard):
                // The cartridge's left-facing list for a jump's first pose alone turns her on Right held without the
                // jump too; the right-facing one has no such rule for Left.
                return AirTurningState.Of(this, fromJump: true);

            case JumpingState or FallingState or SpinJumpingState:
                // The command to roll up curls her into the ball in the air, where she may crawl: given at a
                // press of MORPH, at a mod's rule, and at down pressed again while she aims straight down, her aim then the one the
                // last update left her with, for she aims once her state is chosen.
                if (input.WasPressed(GameAction.Crawl) && MayCrawl)
                    return TakeLowForm();

                // VARIA's respin (#3028): a fresh press of jump in a plain jump or a fall spins her, unless she aims
                // down with down held, which keeps the aim.
                if (current is not SpinJumpingState && JumpPressed && !(Aim == Aim.Down && input.IsHeld(GameAction.Down)) &&
                    Game.Settings.CartridgePlay.Allows(Room.Session, Respin))
                    return SpinJumpingState.Of(this, SpinJumpingState.Start.Respin);
                // A spin jump fires no line: the press turns it into an aimed jump, and the line fires on the next
                // update, from the jump's pose, as the cartridge's spin, out of reach of the line, does.
                if (current is not SpinJumpingState && GrappleAsked(input) && Grapple is { } inAir)
                    inAir.Fire(this);
                return null;

            case GrappleReleasedState:
                // A line fired out of the flight a swing let her go into ends the flight there: she is in an
                // ordinary jump from this update and moves as one, as the cartridge hands her movement back to her
                // pose as the line is fired. In a jump's pose she aims as her input asks first, as the cartridge changes
                // her pose before it fires the line, which goes the way that pose aims.
                if (GrappleAsked(input) && Grapple is { } fromFlight)
                {
                    if (current is GrappleReleasedState { Look: "jumping" })
                        AimFromInput();
                    fromFlight.Fire(this);

                    // The jump's body is hers outright, as the flight would have given it her: the jump fits nothing.
                    TakeFormOutright(FormOr(Jumping), atOnce: true);
                    return JumpingState.Of(this, keepsSpeed: true, keepsSteering: true);
                }

                return null;

            case KnockedBackState:
                // Holding the jump and the direction behind her in a knockback carries her off that way in a damage
                // boost. The ball is never in this state: it is thrown as it is, and has no boost. Locked from her
                // input, as a bomb's throw the knockback cut short leaves her, she is not asked for it.
                bool behind = input.IsHeld(ActionBehind);
                // The throw she leaves still has this update of its own to run.
                if (behind && input.IsHeld(GameAction.Jump) && !IsInputLockedFromState)
                    return DamageBoostState.Of(this, Facing.Opposite(), Math.Max(0, (Thrown?.UpdatesLeft ?? 0) - 1));
                return null;

            default:
                return null;
        }
    }

    /// <summary>
    /// Whether she keeps, on this update, the aim she landed in: she is settling from a landing she came down aiming up
    /// or diagonally in, and nothing is held that the landing's pose answers (no direction, no aim, no fresh jump and
    /// no fresh press of down; the attack alone is nothing to it), as the cartridge's aimed landings keep their aim
    /// until they end in the aimed stand. On the update the landing's own end falls the standing state asks nothing of
    /// her aim itself.
    /// </summary>
    /// <param name="current">What she is doing; only a stand still settling keeps an aim so.</param>
    /// <returns>Whether she does.</returns>
    protected virtual bool KeepsLandingAim(PlayerState current)
    {
        if (current is not StandingState { IsSettling: true, LandingEndsNow: false } || Aim is not (Aim.Up or Aim.DiagonalUp or Aim.DiagonalDown))
            return false;
        GameInput input = Input;
        return Intent == 0 && !JumpPressed && !input.WasPressed(GameAction.Down) &&
            !input.IsHeld(GameAction.Up) && !IsAngleHeld(input);
    }

    /// <summary>
    /// Her body's blow on an enemy asks for the contact's sound, only when no sound of the enemies' waits, on every
    /// blow that harms. A charged spin's touch on an enemy spends its charge whether or not it harmed. The safety a
    /// hurt left her is ended by the enemies' own turns while her body is an attack, not here. A blow that harms
    /// ends the time of a knockback of her own, as the cartridge's does: one that waits never begins, and one under
    /// way, hers still or handed back to her pose, moves her on this update and is finished on her next.
    /// </summary>
    /// <param name="power">What made her body the attack that landed.</param>
    /// <param name="target">What it landed on; anything but an enemy is let be.</param>
    /// <param name="result">What came of the blow: harm, a kill, or nothing at all.</param>
    protected override void OnBodyPowerLanded(BodyPower power, IHittable target, HitResult result)
    {
        if (target is not Enemy || result == HitResult.Ignored)
            return;
        if (power.Name == HitKinds.ChargedSpin)
        {
            Weapons.DropCharge();
            _hyperShotCounts = false;
        }
        if (result is not (HitResult.Hurt or HitResult.Destroyed))
            return;
        foreach (ISamusFollower follower in Followers)
            follower.StruckWithBody(power.Name, (Enemy)target, result);
        Room.Sounds.Request(Sounds.EnemyContactKill, channel: "enemies", priority: SoundPriority.WhenIdle);

        // An enemy is struck in its own turn, before she moves on this update: the knockback has this update's
        // movement and the next one's, on which it ends. What she carries of one has this update's count still to
        // come unless it was counted already.
        const int ThisUpdateAndTheNext = 2;
        EndKnockbackWithin(ThisUpdateAndTheNext);
        if (State is DamageBoostState boost)
            boost.EndKnockbackWithin(ThisUpdateAndTheNext);
        else if (_knockbackCarried.Remaining > (_knockbackCountedThisUpdate ? 1 : ThisUpdateAndTheNext))
            _knockbackCarried = Countdown.Of(_knockbackCountedThisUpdate ? 1 : ThisUpdateAndTheNext);
    }

    /// <summary>
    /// As a grip seizes her, as Draygon's claws do, the count her struggles are counted on is cleared, as the
    /// cartridge's grab clears the word it shares with a crystal flash's drain.
    /// </summary>
    /// <inheritdoc/>
    protected override void OnSeized(Grip grip) => _drainCount.ClearStruggles();

    /// <summary>Held, she can still aim and fire (<see cref="GrabbedState"/>).</summary>
    /// <inheritdoc/>
    protected internal override PlayerState SeizedIn(Grip grip) => GrabbedState.Of(this);

    /// <summary>Her struggles are counted on the count the cartridge keeps with a crystal flash's drain.</summary>
    protected override IStruggleCount StruggleCount => _drainCount;

    /// <summary>
    /// A knockback beginning starts a hurt from its first count, whatever count one had reached. It begins as her
    /// movement ends, before a hurt is counted, so it is counted on once on this same update, as the cartridge's is:
    /// its knockback is set up before it draws her, and the hurt's count moves on as she is drawn.
    /// </summary>
    /// <remarks>
    /// The knockback ends her body's being an attack at once, as the cartridge's knockback setup cancels her screw
    /// attack's, shinespark's or boost's contact before it moves her: what touches her before her next movement finds
    /// her body no attack, and so leaves the safety the hit gave her alone.
    /// </remarks>
    protected override void OnThrown()
    {
        _hurt = 1;
        foreach (BodyPower power in BodyPowers)
            power.IsActive = false;
    }

    /// <summary>The engine's gravity, except that her fall stops gaining speed once its whole pixels reach the limit, as the original's does.</summary>
    /// <param name="speed">Her speed down before gravity, less than nothing as she rises.</param>
    /// <param name="medium">What she moves in, whose gravity and fall's limit are used.</param>
    /// <returns>Her speed down after an update of it.</returns>
    protected override Pixels AfterGravity(Pixels speed, PlayerMedium medium)
    {
        if (!speed.IsNegative && speed.Whole == medium.FallSpeedLimit.Whole)
            return speed;
        return speed + medium.Gravity;
    }

    /// <summary>
    /// A jump's launch speed, raised by her dash while the speed booster is switched on. As in the original, half the
    /// dash's whole pixels, an odd one dropped, are added to the jump's whole pixels, and the dash's fraction to the
    /// jump's fraction, with nothing carried from the one sum to the other.
    /// </summary>
    /// <param name="offWall">Whether she jumps off a wall, and not off the ground.</param>
    /// <param name="form">The form she jumps in, by whose jump speed she is launched.</param>
    /// <returns>The speed up, in pixels an update.</returns>
    public override Pixels LaunchSpeed(bool offWall, string form)
    {
        Pixels speed = base.LaunchSpeed(offWall, form);
        return Inventory.Can(Abilities.SpeedBoost) ? RaisedByDash(speed, offWall) : speed;
    }

    /// <summary>A jump's launch speed raised by her dash (<see cref="LaunchSpeed"/>).</summary>
    /// <param name="speed">The jump's own speed up.</param>
    /// <param name="offWall">Whether she jumps off a wall, and not off the ground.</param>
    /// <returns>The speed up, in pixels an update.</returns>
    protected virtual Pixels RaisedByDash(Pixels speed, bool offWall)
    {
        return Pixels.FromParts(speed.Whole + DashSpeed.Whole / 2, (speed.Fraction + DashSpeed.Fraction) % Pixels.FractionsPerPixel);
    }

    /// <summary>The record of her moves on this update, which a shot fired takes its share of her speed from.</summary>
    private readonly ShotInheritance _shotInheritance = new();

    /// <summary>
    /// Whether she is told to fire the grapple's line: pressed afresh on this update or kept from the one before, as the
    /// cartridge's line, out of reach of the pose a press found her in, as a turn's, fires on the next update if her
    /// pose then lets it. A line out takes no second press.
    /// </summary>
    /// <param name="input">What she is told on this update.</param>
    /// <returns>Whether she is.</returns>
    protected virtual bool GrappleAsked(GameInput input) => GrappleAskedAfresh(input) || (input.WasPressed(Actions.UseGrapple) && input.WasPressed(Commands.ShotKept));

    /// <summary>Whether she is told to fire the grapple's line by a press of this update.</summary>
    /// <param name="input">What she is told on this update.</param>
    /// <returns>Whether she is.</returns>
    protected internal virtual bool GrappleAskedAfresh(GameInput input) =>
        input.WasPressed(Actions.UseGrapple) && !input.WasPressed(Commands.ShotKept) && !input.WasPressed(Commands.ShotHanded);

    /// <summary>Whether a shot has been handed by a change of pose on this update for the next one's firing, and whether the last one's handed one to this.</summary>
    private bool _shotHanded, _shotHandedNow;

    /// <summary>
    /// The way a shot handed out of a moonwalk's turn leaves, the moonwalk's facing and aim, handed this update and
    /// handed by the last; none for a jump's, which leaves the way she aims.
    /// </summary>
    private (Facing Facing, Aim Aim)? _wayHanded, _wayHandedNow;

    /// <summary>The last turn a moonwalk made with the jump, which has a look of its own and its shots' heights with it.</summary>
    private TurningState? _moonwalkJumpTurn;

    /// <summary>Whether <paramref name="state"/> is the turn a moonwalk made with the jump.</summary>
    /// <param name="state">What she is in, or was: only that very turn is, not another like it.</param>
    /// <returns>Whether it is.</returns>
    public virtual bool IsMoonwalkJumpTurn(PlayerState state) => state is TurningState && ReferenceEquals(state, _moonwalkJumpTurn);

    /// <summary>The way the shot handed to the turn she is in leaves; none when she is in no such turn.</summary>
    protected virtual (Facing Facing, Aim Aim)? HandedWay => State is TurningState ? _wayHandedNow : null;

    /// <summary>
    /// A turn out of a moonwalk fires the shot handed to it, though a turn cannot attack, as the cartridge's turning
    /// pose runs the beam's input while it holds one.
    /// </summary>
    protected override bool AttacksNow => (base.AttacksNow || HandedWay is not null) && !HoldsOwnMovement;

    /// <summary>A shot handed out of a moonwalk's turn leaves the way the moonwalk aimed, not the way she now faces.</summary>
    public override (int Across, int Down) AimDirection
    {
        get
        {
            if (HandedWay is not { } way)
                return base.AimDirection;
            int forward = way.Facing == Facing.Right ? 1 : -1;
            return way.Aim switch
            {
                Aim.Forward => (forward, 0),
                Aim.DiagonalUp => (forward, -1),
                Aim.DiagonalDown => (forward, 1),
                _ => throw new InvalidOperationException($"A moonwalk does not aim {way.Aim}."),
            };
        }
    }

    /// <inheritdoc/>
    protected override void OnBodyMoved(bool across, Pixels asked, Pixels moved) => _shotInheritance.Record(across, asked, moved);

    /// <summary>A shot of hers inherits of her movement what the cartridge's does, whichever way it is fired.</summary>
    /// <param name="weapon">What is fired; every one of hers inherits alike.</param>
    /// <param name="own">The speed the shot has of itself.</param>
    /// <param name="across">The way it is fired across: -1 for left, 1 for right, 0 for neither.</param>
    /// <param name="down">The way it is fired down: -1 for up, 1 for down, 0 for neither.</param>
    /// <returns>The speed it leaves at, across and down.</returns>
    public override PixelVelocity ShotVelocity(WeaponStats weapon, PixelVelocity own, int across, int down)
    {
        Pixels along = across != 0 ? own.X.Abs() : own.Y.Abs();
        return _shotInheritance.Launch(across, down, along, Room.Camera.Speed.Y);
    }

    /// <summary>
    /// Her step down was stopped over <paramref name="under"/>, the row of pixels beneath her feet: when what stopped
    /// it first is the blocks an elevator rests on, she has stood at its door, which the elevator hears of on its
    /// next turn. Her blocks are tried from the left on an even update and from the right on an odd one.
    /// </summary>
    /// <param name="under">That row, a pixel tall and as wide as her body, in the room's pixels.</param>
    public virtual void NoteElevatorStand(PixelRect under)
    {
        bool fromLeft = Room.Clock.Updates % 2 == 0;
        if (Room.Objects.OfType<IStoodAtItsDoor>().Any(elevator => elevator.IsStoodOn(under, fromLeft)))
            _journey.NoteStand();
    }

    /// <summary>
    /// Whether a crouch the input asked to carry on, <paramref name="to"/>, is a stand-up refused for want of room: a
    /// fresh press of up, or the way she faces held, asks a crouch to stand.
    /// </summary>
    /// <param name="to">What the input leaves her in; anything but a crouch was not refused so.</param>
    /// <returns>Whether it is.</returns>
    protected virtual bool StandUpRefused(PlayerState to) =>
        to is CrouchingState && !CanTakeForm(Standing) &&
        (Input.WasPressed(GameAction.Up) || Input.IsHeld(ActionAhead));

    /// <inheritdoc/>
    /// <remarks>
    /// Lava ends a run the speed booster has begun to boost, and the dash with it, whatever suit she wears: the
    /// cartridge's liquid step does so after her movement and before her pose changes, so a fall the run met is taken
    /// up with no dash to carry her on. A shinespark's speed across is her dash, and goes with it, wound up or flying:
    /// in lava the spark creeps on by what gravity adds each update.
    /// </remarks>
    protected override void OnMovementSettled()
    {
        if (_boostStage >= 0 && Room.Liquid is { } liquid && liquid.Type.Name == Game.Data.Liquids.Lava && FeetAreInLiquid)
            LoseMomentum();
    }

    /// <inheritdoc/>
    protected override void AfterState()
    {
        // Let go out of another's hands, she answers the bomb's throw that waited for her, as her movement next does.
        if (_bombThrowWaiting is { } waiting && !State.InAnothersHands)
        {
            _bombThrowWaiting = null;
            BombJump(waiting);
        }

        // Her struggle against a grip is tried once she has moved, whatever she does in it: free, she stands.
        StruggleInGrip();

        // A refill from the reserves leaves her pose as it was: what it covers is what the scope asks after.
        PlayerState posed = State is RefillingFromReservesState && Covered is { } beneath ? beneath : State;
        (_atRestForScopeBefore, _atRestForScope) =
            (_atRestForScope, posed is StandingState or RunningState or CrouchingState or WallStoppedState or XrayState { IsTurning: false });

        // Having moved upright and settled, on the ground, she stands on whatever is under her feet.
        if (MovedAs is StandingState { MovedSettling: false } && IsOnGround)
            NoteElevatorStand(new PixelRect(BodyRect.Left, BodyRect.Bottom, BodyRect.Width, 1));

        // Her breath: with her feet in water, and on the update they leave it for the air, a bubble may rise. It is
        // part of her animation, with the liquid she last entered, which the cartridge does not run while a station or
        // a suit's pickup holds her: she neither moves nor animates there. The wait a bubble holds the next off for
        // goes on, as the bubble does.
        if (State is not (UsingStationState or CollectingSuitState))
        {
            bool feetInLiquid = Room.Liquid is not null && FeetAreInLiquid;
            if (feetInLiquid ? Room.Liquid!.Type.Name == Game.Data.Liquids.Water : _liquidLastEntered == Game.Data.Liquids.Water)
                Breathe();
            _liquidLastEntered = Room.Liquid is { } around && FeetAreInLiquid ? around.Type.Name : null;
        }

        _bubbleWait = _bubbleWait.Stepped();
        // The stride of the run she was in as the update began moves on, on the update she leaves the run too: the
        // cartridge plays the pose she is in before it takes up the next, so a stride that ends as she jumps is
        // counted, and the boost's stage with it. Her footsteps are heard by the stride as the update before left it:
        // the cartridge asks for them as she moves ($90:A3E5), before her pictures move on ($90:8000).
        if (_ranFromStart)
        {
            StepFootsteps();
            StepStride();
        }

        if (_rolledFromStart)
            StepRoll();

        // Crouching down at full boost stores a shine, out of whatever she crouches from: a run, or standing, a
        // moonwalk or a stop at a wall with a boost that was kept, as the one Draygon seizes her with is. The boost
        // is asked about once a run's last stride has been counted, as the cartridge asks as it takes up the crouch,
        // after the run's own update: the stride that ends as she crouches can be the one that brings the boost to
        // its full stage. Coming to a crouch any other way, as out of the low form or a turn, stores none.
        if (!_lowFromStart && IsBoosting && State is ChangingPostureState { Then: CrouchingState } or CrouchingState)
            StoreShine();

        NoteLowEnergy();
        Grapple?.Step(this);
        Flare?.Step(this);
        StrikeWithCharge();
        _assists.TakeAmmoBack(Room.Session);
        // The time of a knockback she carries is counted on every update, but its last update waits for one on which
        // its end is looked for.
        bool looksForEnd = LooksForKnockbackEnd;
        _refillEndedThisUpdate = false;
        if (_knockbackCountedThisUpdate)
        {
            _knockbackCountedThisUpdate = false;
        }
        else if (_knockbackCarried.IsRunning && (looksForEnd || _knockbackCarried.Remaining > 1))
        {
            _knockbackCarried = _knockbackCarried.Stepped();
            if (_knockbackCarried.IsOver)
            {
                // The knockback's end keeps her feet where the body she began this update with had them, when the
                // form she has taken since is of another height: the cartridge aligns her by the pose she was in
                // an update before, whatever is there, so a turn in the air that ends in the short body of an aim
                // down moves her down by what the body lost. The view takes her to have stood that much lower too.
                int kept = Body.Rect.Height / 2 - HalfHeight;
                if (kept != 0)
                {
                    Position += PixelOffset.FromWhole(0, kept);
                    Room.Camera.ShiftWherePlayerStoodDown(kept);
                }

                FallFromRest();
            }
        }

        // A wall jump begun on this update kicks up its dust, once its body has been taken.
        if (State is WallJumpingState && !ReferenceEquals(State, _wallJumpSeen))
            KickUpWallJumpDust();

        // Her wall jump, her stored shine and a hurt are counted on, and then what colours her is chosen, just before she is shown.
        CountWallJump();
        CountStoredShine();
        int hurt = CountHurt();
        StepColours(hurt);
        _crystalFlashColouring = _crystalFlashColouring switch
        {
            CrystalFlashColouring.EndingNext => CrystalFlashColouring.Ending,
            CrystalFlashColouring.Ending => CrystalFlashColouring.None,
            _ => _crystalFlashColouring,
        };
        KeepRunningArm();
        Colours.ShowOnShots(Arsenal.All.SelectMany(Weapons.LiveOf));
        Visual?.Show(this);
        SuitLight.Show(this);
        _stepBubbles?.Show(this);

        // Once she is dying the cartridge no longer shows her the usual way, so nothing is looked at after she is shown,
        // and a spin or a boost her death ends asks for no stop.
        if (State is not DyingState)
        {
            bool shotHeld = IsShotHeld(Input);
            LookAfterShown(shotHeld);
            StopEndedSounds(shotHeld);
        }
    }

    /// <summary>
    /// Turns the low-energy warning off and stops what sounds on its channel, as a save station that fills her does as
    /// it begins (<see cref="SaveRefill"/>): while her energy is still low the warning starts again on her next update.
    /// </summary>
    public virtual void SilenceLowEnergyWarning()
    {
        ForgetLowEnergy();
        Room.Sounds.Request(Sounds.RoomStop, channel: "warning");
    }

    /// <summary>Starts the warning as her energy falls low and stops it as her energy recovers. The warning goes on by itself in between.</summary>
    /// <inheritdoc/>
    protected override void OnLowEnergyChanged(bool low) => Room.Sounds.Request(low ? Sounds.LowEnergy : Sounds.RoomStop, channel: "warning");
}
