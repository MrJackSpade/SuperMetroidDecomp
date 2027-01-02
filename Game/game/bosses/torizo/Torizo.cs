using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Torizo: a Chozo statue that comes to life, of which there are two, each a class of its own that says what is
/// its alone (<see cref="BombTorizo"/>, <see cref="GoldenTorizo"/>). Bomb Torizo sits holding the Bombs until its hand crumbles; Golden
/// Torizo drops from above when Samus walks under it. Both walk at her, turning when she gets behind them, and from
/// their timelines spew orbs, throw sonic booms and jump back when she comes close. Bomb Torizo swipes at her when
/// she is behind it, and loses its gut and then its face as its health runs down. Golden Torizo dodges missiles,
/// catches super missiles and throws them back, sits on her when she rolls behind it, leaps at her when she keeps
/// jumping, fires beams from its eyes, staggers when stunned, and near death lets eggs out of its chest.
/// </summary>
/// <remarks>
/// <para>Its timelines run it. Their cues, with parts after colons, are: "stage:" and a stage's name; "motion:" and
/// "still", "walking", "standing" or "leaping"; "stepped:" with the way it faces and the foot that leads; "walk:"
/// with the pixels it moves ahead, less than nothing for left; "shift:" with pixels across and down; "play:" and a
/// timeline; "turn:" with the timeline for when it faces right and the one for left; "land_in:" and the timeline it
/// lands with; "landed:" with the timelines for a faceless one and for a golden one, either of which may be empty;
/// "attack:" with the timelines for spewing and for sonic booms; "way_out:" and "jump_back", "sit" or "leap";
/// "interrupt:" with "swipe", "stagger", "eye_beam" or "eggs" and a timeline, which the engine's enemy acts on, asking
/// it whether the first holds; "look:" and a look; "fade:" and the
/// name of a colouring; "swipe:" with the hand's place when it faces left; "explosions:" and "gut" or "face"; "box:" with
/// the left, top, width and height of the part of it that can be shot, from its place (her touch meets the same
/// part a pixel down and right of that, as the cartridge meets the two), and 1 if that
/// part is one of its sitting and standing-up poses or 0 if not, or "box:off" for none at all; and by themselves
/// "advance_fade", "show", "hide", "lock", "unlock", "resume_walk",
/// "resume_interrupted", "blow_up_gut", "face_blown_up", "death_explosion", "finish_death", "landing_dust", "drool",
/// "turning_around", "rising", "dropping", "start_fight", "orbs", "sonic_boom", "egg", "chest_held_open",
/// "super_missile", "clear_caught", "eye_beam", "eye_beam_flames:on", "eye_beam_flames:off" and "unstun".</para>
/// <para>The names of its pictures may hold "{look}", which stands for the look its body has; a step with no
/// picture leaves it as it was shown. Its colours are changes of the colours of its pictures
/// (<see cref="ColourChange"/>): its data lists its "colourings" by name, for a golden one "health_colourings", each
/// with the least "health" it is for and its "colours", highest first; "glowing_bellies", the colours its belly's glow
/// changes as each colouring a fade runs toward shows them, by that colouring's name; and "belly_glow", the "steps" of
/// its belly's glow, each with its "updates" and "colours", and the step it "loops_to". "scattered_drops" is the table of what it scatters when it is gone, and "drop_scatter"
/// where: a corner of the room ("x", "y") and, across and down, how many binary digits of a number drawn are added
/// and from which digit up. "fight_body", where given, is the body it has from the start of the fight. Its shots are
/// "orb", "sonic_boom", "initial_drool", "drool_0" to "drool_2", "swipe", "low_health_explosion", "death_explosion",
/// "landing_dust_left" and "landing_dust_right", and for a golden one "egg", "super_missile" and "eye_beam".</para>
/// </remarks>
[ModOverridable]
public abstract partial class Torizo : Boss, Engine.Core.ITakes<SharedFadeCount>, Rooms.IShownAtRest
{
    /// <summary>The session's count of steps the gradual fades share, handed as this is made.</summary>
    private SharedFadeCount _fadeCount = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<SharedFadeCount>.Take(SharedFadeCount service) => _fadeCount = service;

    /// <inheritdoc/>
    public override TorizoValues Values => (TorizoValues)base.Values;

    /// <inheritdoc/>
    protected override TorizoValues NewValues() => new();

    /// <summary>
    /// The hand that holds its item (<see cref="ICrumblingHand"/>): it sits until the hand has crumbled away, and takes
    /// the look the hand asks of it as the hand goes. Empty for one that waits on none.
    /// </summary>
    [Export]
    public virtual NodePath Hand { get; set; } = new();

    /// <summary>The music as it wakes, by name.</summary>
    [Export]
    public virtual string AwakeningMusic { get; set; } = "";

    /// <summary>The golden one wakes when Samus is right of here and below it, in the room's pixels.</summary>
    [Export]
    public virtual Vector2I WakeCorner { get; set; }

    /// <summary>How far down the room the golden one comes to rest, in pixels.</summary>
    [Export]
    public virtual int FloorY { get; set; }

    /// <summary>How much of Bomb Torizo has blown up; a dying Torizo of either kind counts as having lost both.</summary>
    protected internal enum Breakage
    {
        /// <summary>Nothing of it has: it still has the health that keeps its gut in.</summary>
        Whole,

        /// <summary>Its gut has, its health having fallen below what its values set for it; its face is whole.</summary>
        GutBlownUp,

        /// <summary>Its gut and its face: it walks and turns about by its faceless timelines.</summary>
        GutAndFaceBlownUp,
    }

    /// <summary>The eggs it has laid, those gone left in until it next looks whether any are left.</summary>
    private protected readonly List<Projectile> _eggs = [];

    /// <summary>What it does of itself each update, each stage of it a state of its own.</summary>
    private protected readonly StateMachine<Torizo> _stage;

    /// <summary>How its body moves while it fights, each stage of it a state of its own.</summary>
    private readonly StateMachine<Torizo> _motion;

    /// <summary>Makes it, in the first of its stages.</summary>
    public Torizo()
    {
        _bellyGlow = new StateMachine<Torizo>(this, new Unlit());
        _stage = new StateMachine<Torizo>(this, new Falling());
        _motion = new StateMachine<Torizo>(this, new Still());
    }

    /// <summary>How much of it has blown up.</summary>
    private protected Breakage _breakage;

    /// <summary>Whether it is turning about, facing out of the screen, until its next step.</summary>
    private bool _turning;

    /// <summary>Whether its health is gone and it blows apart.</summary>
    private bool _dying;

    /// <summary>The look its body has, put into its pictures' names.</summary>
    private string _look = "";

    /// <summary>Where its timeline was as its gut blew up, for it to go on from.</summary>
    private protected TimelineMark _leftOffAt;

    /// <summary>The last picture its timeline gave, which it goes on showing through steps with none; it may hold "{look}".</summary>
    private string _shown = "";

    /// <summary>What it scatters when it is gone.</summary>
    private DropTable _scatteredDrops = DropTable.Nothing;
    /// <summary>Where about it its drops are scattered.</summary>
    private Scatter _dropScatter;

    /// <summary>The body it moves by from the start of its fight, from its place; null for one that keeps the body its scene gives it.</summary>
    private PixelRect? _fightBody;

    /// <summary>Whether the flames its eye beams leave on the floor are let burn at the moment.</summary>
    public virtual bool EyeBeamFlames { get; protected set; }

    /// <summary>The foot that leads in the step it is in, its right or its left.</summary>
    protected virtual Facing LeadingFoot { get; private set; } = Facing.Left;

    /// <summary>Whether its timeline is in a part that shots do not break into.</summary>
    protected virtual bool IsLocked { get; private set; }

    /// <summary>Whether it is in one of its poses of sitting or standing up, in which it takes shots another way.</summary>
    protected virtual bool IsSitting { get; private set; }

    /// <summary>Whether it has caught a super missile that its timeline is not yet done with: another shot stuns it meanwhile.</summary>
    protected virtual bool HasCaught { get; set; }

    /// <summary>Whether a shot has stunned it, so that it staggers when its walk next allows.</summary>
    protected virtual bool IsStunned { get; set; }

    /// <summary>How many steps it has taken since it last leapt, sat or opened its chest: with enough of them a golden one jumps back wherever Samus is.</summary>
    protected virtual int Decisions { get; set; }

    /// <summary>Gives its body a look.</summary>
    /// <param name="look">The look's name, which stands in its pictures' names from its next picture on.</param>
    [ModName("take_look")]
    public virtual void ShowLook(string look) => _look = look;

    /// <summary>
    /// What it shows sitting, as a picture of its room shows it: the first picture its start shows, or where that shows none
    /// (Bomb Torizo's, whose statue is seen only once its hand begins to crumble), the first its awakening shows, in its
    /// first look, facing left as it starts.
    /// </summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>The picture.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        TimelineStep sitting = new[] { Values.StartTimeline, Values.AwakeningTimeline }.SelectMany(name => Timelines.Get(name).Steps)
            .First(step => step.Picture.Length > 0);
        return [Rooms.RestPicture.Of(content, GetNode<ActorVisual>("Visual"), sitting with { Picture = sitting.Picture.Replace("{look}", Values.StartLook, StringComparison.Ordinal) })];
    }

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _groundReach = Values.StandingGroundReach;
        _colourings.Clear();
        foreach ((string name, ColourChangeData colours) in Values.Colourings)
            _colourings[name] = ColourChange.From(colours);
        _glowingBellies.Clear();
        foreach ((string name, ColourChangeData colours) in Values.GlowingBellies)
            _glowingBellies[name] = ColourChange.From(colours);
        ColourStepsData glow = Values.BellyGlow;
        _bellyGlowSteps.Clear();
        _bellyGlowSteps.AddRange(glow.Steps.Select(step => (step.Updates, ColourChange.From(step.Colours))));
        _bellyGlowLoopsTo = glow.LoopsTo ?? throw new InvalidDataException("A Torizo's belly glow must give the step it loops to.");
        _scatteredDrops = DropTable.From(Values.ScatteredDrops);
        ScatterData scatter = Values.DropScatter;
        _dropScatter = Scatter.From(scatter);
        _fightBody = Values.FightBody is { } body ? new PixelRect(body.Left, body.Top, body.Width, body.Height) : null;
    }

    /// <inheritdoc/>
    /// <remarks>Its fight lights its belly as it stands upright from its seat ("start_fight").</remarks>
    public override bool HasRisenToFight => _bellyGlow.Current is not Unlit;

    /// <summary>It shows no flash of every enemy's: its own white colouring is its flash (<see cref="WhileHurt"/>).</summary>
    protected override bool ShowsHurtFlash => false;

    /// <inheritdoc/>
    protected override string PictureOf(TimelineStep step)
    {
        // A step with no picture is a wait: it leaves the Torizo as it was shown.
        if (step.Picture.Length > 0)
            _shown = step.Picture;
        return _shown.Replace("{look}", _look, StringComparison.Ordinal);
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        Facing = Facing.Left;
        _look = Values.StartLook;
        _shown = "";
        SetBox(null, sitting: false);
        _bellyGlow.ChangeTo(new Unlit());
        _fadeGoal = Values.StartColouring;
        ShowColouring(Colouring(Values.StartColouring));
        _motion.ChangeTo(new Still());
        Velocity = PixelVelocity.Zero;
        FallAtRest();
        if (Solid is { } solid)
            solid.Enabled = false;
        Play(Values.StartTimeline, restart: true);
        // Its colours are seen from its first picture.
        ShowColours();
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        StepBellyGlow();
        ShowColours();
        WatchSamus(Room.Player);
        _stage.Step();
    }

    /// <summary>What it keeps of what Samus does, each update before its stage; nothing, but for the golden one.</summary>
    /// <param name="samus">Samus.</param>
    protected virtual void WatchSamus(Player samus)
    {
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        Cue parts = Cue.Of(cue);
        Player samus = Room.Player;
        switch (parts[0])
        {
            case "stage":
                EnterStage(parts[1]);
                break;

            case "motion":
                _motion.ChangeTo(parts[1] switch
                {
                    "still" => new Still(),
                    "walking" => new Walking(),
                    "standing" => new StandingStage(),
                    "leaping" => new Leaping(),
                    _ => throw new InvalidOperationException($"A Torizo has no motion \"{parts[1]}\"."),
                });
                break;

            case "stepped":
                Facing = SideNamed(parts[1]);
                LeadingFoot = SideNamed(parts[2]);
                _turning = false;
                Decisions++;
                break;

            case "walk":
                int stride = parts.Whole(1);
                _groundReach = Math.Min(Math.Abs(stride) + 1, Values.FarthestGroundReach);
                if (MoveAcrossBy(Pixels.FromWhole(stride)).Blocked)
                {
                    // A wall turns it about at once.
                    _turnTowardSamus = null;
                    Play(TurnAbout(), restart: true);
                    break;
                }

                SettleOnSlope();
                if (FacesAwayFromSamus())
                    _turnTowardSamus ??= Countdown.Of(Values.TurnDelay);
                break;

            case "shift":
                Position += PixelOffset.FromWhole(
                    parts.Whole(1),
                    parts.Whole(2));
                break;

            case "play":
                Play(parts[1], restart: true);
                break;

            case "land_in":
                _landing = parts[1];
                break;

            case "landed":
                // A faceless one and a golden one each walk on their own way from a landing; the others carry on.
                if (_breakage == Breakage.GutAndFaceBlownUp)
                    Play(parts[1], restart: true);
                else
                    WalkOnFromLanding(parts[2]);
                break;

            case "attack":
                bool first = samus.Inventory.Amount(Amounts.Missiles) < Values.FirstAttackMissiles ||
                    ((Room.Clock.Updates + (samus.Position.X.Whole + 1) / 2) & 8) != 0;
                Play(first ? parts[1] : parts[2], restart: true);
                break;

            case "way_out":
                Branch(parts[1], samus);
                break;

            case "look":
                _look = parts[1];
                break;

            case "fade":
                FadeToward(parts[1]);
                break;

            case "advance_fade":
                StepFade();
                break;

            case "show":
                Visual?.SetShown(true);
                break;

            case "hide":
                Visual?.SetShown(false);
                break;

            case "lock":
                IsLocked = true;
                break;

            case "unlock":
                IsLocked = false;
                break;

            case "box":
                if (parts[1] == "off")
                {
                    SetBox(null, sitting: false);
                    break;
                }

                SetBox(
                    new PixelRect(
                        parts.Whole(1), parts.Whole(2),
                        parts.Whole(3), parts.Whole(4)),
                    sitting: parts[5] == "1");
                break;

            case "resume_walk":
                ResumeInterrupted();
                break;

            case "death_explosion":
                Fire("death_explosion", Position, PixelVelocity.Zero);
                FlashFor(Values.DeathExplosionFlash);
                break;

            case "finish_death":
                FinishDeath();
                break;

            case "landing_dust":
                Fire("landing_dust_right", Position + PixelOffset.FromWhole(Values.LandingDustOffset.X, Values.LandingDustOffset.Y), PixelVelocity.Zero);
                Fire("landing_dust_left", Position + PixelOffset.FromWhole(-Values.LandingDustOffset.X, Values.LandingDustOffset.Y), PixelVelocity.Zero);
                break;

            case "turning_around":
                _turning = true;
                break;

            case "rising":
                // Once it is past the top of its leap it shows itself falling.
                if (!Velocity.Y.IsNegative)
                    Play(_landing, restart: true);
                break;

            case "start_fight":
                // The fight lights its belly's glow, whose first step shows on the next update.
                if (_bellyGlow.Current is Unlit)
                    _bellyGlow.ChangeTo(new Lit());
                if (_fightBody is { } fightBody && Body is { } body)
                    body.Rect = fightBody;
                AskFightMusic();
                break;

            case "orbs":
                for (int orb = 0; orb < Values.OrbsPerBurst; orb++)
                    SpewOrb("orb", PixelOffset.FromWhole(Values.OrbFrom.X, Values.OrbFrom.Y), Pixels.FromNumber(Values.OrbSpeedAcross), Pixels.FromNumber(Values.OrbSpeedUp));
                break;

            case "sonic_boom":
                // With no place free in the room there is no boom, and no number is drawn for its height.
                if (!Room.HasFreePlace)
                    break;
                PixelOffset from = Random.Draw().Part(0, 1) == 1
                    ? PixelOffset.FromWhole(Values.SonicBoomFromHigh.X, Values.SonicBoomFromHigh.Y)
                    : PixelOffset.FromWhole(Values.SonicBoomFromLow.X, Values.SonicBoomFromLow.Y);
                Fire("sonic_boom", Position + Ahead(from), new PixelVelocity(Facing.Toward(Shot("sonic_boom").Speed), Pixels.Zero));
                break;

            default:
                OnOwnCue(parts);
                break;
        }
    }

    /// <summary>Enters the stage a timeline names: one of those any Torizo has. Each kind answers its own.</summary>
    /// <param name="stage">The stage's name, as the timeline's cue has it.</param>
    /// <exception cref="InvalidOperationException">It has no stage of that name.</exception>
    protected virtual void EnterStage(string stage) =>
        _stage.ChangeTo(stage switch
        {
            "idle" => new Idle(),
            "falling" => new Falling(),
            _ => throw new InvalidOperationException($"A Torizo has no stage \"{stage}\"."),
        });

    /// <summary>Called for a cue that is not one both Torizos share.</summary>
    /// <param name="cue">The cue, its name and what follows it.</param>
    /// <exception cref="InvalidOperationException">It does not know the cue.</exception>
    protected virtual void OnOwnCue(Cue cue) =>
        throw new InvalidOperationException($"A Torizo's timeline \"{Playing}\" gives it the cue \"{cue.Text}\", which it does not know.");

    /// <summary>Takes one of the ways out of its walk that a timeline offers, if Samus is where that way calls for.</summary>
    /// <param name="which">The way out: "jump_back", "sit" or "leap".</param>
    /// <param name="samus">The player, asked where they are and what they are doing.</param>
    protected virtual void Branch(string which, Player samus)
    {
        int distance = Math.Abs(samus.Position.X.Whole - Position.X.Whole);
        string foot = LeadingFoot.Word();
        switch (which)
        {
            case "jump_back":
                if (!JumpsBack(distance))
                    return;
                break;

            default:
                throw new InvalidOperationException($"A Torizo has no way out of its walk called \"{which}\".");
        }

        // It jumps back, to land on the foot it leads with.
        Leap(Facing.Opposite().Toward(Pixels.FromWhole(Values.JumpBackSpeedAcross)), Pixels.FromNumber(Values.JumpBackFall), $"facing_{Side}_jumping_backward_to_{foot}_foot");
    }

    /// <summary>Whether it jumps back now, Samus being <paramref name="distance"/> from it across.</summary>
    /// <param name="distance">How far across she is from it, in pixels.</param>
    /// <returns>True where it does.</returns>
    protected abstract bool JumpsBack(int distance);

    /// <summary>Walks on from a landing its own way, whole; nothing, but for the golden one.</summary>
    /// <param name="golden">The timeline a golden one walks on by.</param>
    protected virtual void WalkOnFromLanding(string golden)
    {
    }

    /// <summary>
    /// Whether what its walk would break off for is called for now: its walk's timelines ask as they reach an
    /// "interrupt:" cue, and the engine's enemy breaks the walk off and picks it up again afterwards. Each kind answers
    /// its own; the two share none.
    /// </summary>
    /// <exception cref="InvalidOperationException">It has nothing of that name to break off for.</exception>
    protected override bool ConditionHolds(string condition) =>
        throw new InvalidOperationException($"A Torizo has nothing called \"{condition}\" to break off its walk for.");

    /// <summary>Starts its death: it blows apart where it stands.</summary>
    protected virtual void BeginDeath()
    {
        if (_dying)
            return;
        _dying = true;
        _stage.ChangeTo(new Idle());
        _breakage = Breakage.GutAndFaceBlownUp;
        Play("dying", restart: true);
    }

    /// <summary>Ends its death: it scatters what it drops and is gone.</summary>
    protected virtual void FinishDeath()
    {
        DropScattered(_scatteredDrops, Values.DeathDrops, _dropScatter, PixelPosition.Origin);

        AskVictoryMusic();
        Die();
    }

    /// <summary>
    /// Hurt, it does nothing of its own but drool as it does at low health, by the same chance, and show its own
    /// flash: white on each update its flash has an odd number of updates left, and on the others Bomb Torizo its
    /// normal colouring and the golden one the colouring of its health.
    /// </summary>
    protected override void WhileHurt()
    {
        StepBellyGlow();
        MaybeDrool();
        ShowColouring(HurtFlashLeft % 2 == 1 ? Colouring(WhiteColouring) : ColouringBetweenFlashes());
    }
}
