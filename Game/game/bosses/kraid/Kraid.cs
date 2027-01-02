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

/// <summary>
/// Kraid. It rises out of the floor in a hail of rocks, and at first shows only its upper half: it thinks, roars
/// and spits rocks, lunges forward and backs off, and swings its arm. Shots at its body do nothing but make its eye
/// glow and its mouth open; only what goes into the open mouth hurts. With an eighth of its health gone it rises to
/// its full height through the ceiling, and from then on walks to and fro, fires the spikes from its belly, which
/// can be ridden, and flicks its nails across the room. Dead, it sinks back into the floor, the platforms crumbling
/// after it.
/// </summary>
/// <remarks>
/// <para>Its body plays "body". Its visual "Head" plays "head_roar", "head_eye_glow" and "head_death", whose cues
/// "mouth:" and "closed", "opening", "wider" or "open" say how far its mouth is open. "Arm" plays "arm_normal",
/// "arm_slow", "arm_rising_or_sinking" and "arm_dying_or_preparing_to_lunge", with the cues "swing_begins",
/// "reaches_pause" and "slow_check". "Foot" plays "foot_initial", "foot_neutral", "foot_walking_forward",
/// "foot_lunge_forward" and "foot_walking_backward", with the cues "step_left", "step_right", "raise_body",
/// "lower_body", "walk_end", "walk_on" and "place:" with where the foot is drawn from its usual place. Any of them may
/// give "sound:" and a sound.</para>
/// <para>Its hurtbox "Mouth" is the only place it can be hurt; "HeadShell" and "Body1" through "Body6" are the rest of
/// it, which turn shots away; its hitboxes "Arm1" through "Arm10" hurt to touch and knock Samus back, and its hurtboxes "ArmShield1" through
/// "ArmShield10", in the same places, stop shots, which leave their explosion there; its hurtboxes "FootShield1" and
/// "FootShield2" stop shots and leave nothing. Its data gives
/// "head_poses", where "Mouth", "HeadShell" and the body's pieces are for each way its mouth is open, "arm_poses",
/// where the arm's pieces are for each of the arm's pictures, taken on the arm timelines' cue "pose:" and a name
/// (<see cref="ColliderPoses"/>), and "foot_poses", where the foot's pieces are for each of the foot's pictures, taken
/// on the foot timelines' cue "pose:" and moved as the "place:" before it moves the foot; "body_edge", the left edge of its body from its place for each height at or above
/// "from"; "ceiling_rocks" and "sink_crumbles", each with where a rock falls and the "crumble" of the terrain there,
/// a ceiling rock's "also" listing the crumbles of the pieces filled into its ceiling's gap that break with it (#4390),
/// and "death_spikes", the crumbling of the spikes as it dies (<see cref="PatchSequence"/>): it chooses which rock
/// falls and which piece crumbles by these lists, and keeps the changes and plays none of them: what it tells of its
/// room (<see cref="ToldOfRoom"/>) plays the room's own file of each; "walks", for each place
/// it may stand the places it may walk to next, each with a "weight", a "to" and how many "updates" it then thinks;
/// "spit", where its rocks leave it from, how fast they rise and the eight speeds across that chance picks from;
/// "health_shades", most health first, the changes of the colours of its body and head ("body") and of its parts
/// ("parts") it shows at each least "health" (<see cref="ColourChange"/>), and the colours of its "eyes" there;
/// "scattered_drops", the table of what it scatters when it has sunk (it leaves nothing of its own as it goes, as the
/// cartridge's beaten Kraid draws no drop past those: what it scatters is all, #4626);
/// "mouth_hit_colours", the same two changes for the flash of a hit in the mouth; "death_colours", the change of its body's
/// and head's colours as it dies; "eye_colours", the colours each of those changes but the last shows its eyes in
/// ("pictured"), which its eyes' colours are shown in place of, its eyes' colours in the flash of a hit ("hurt"), and
/// the "steps" a channel of a colour moves through as its eyes glow and dim, darkest first; and "hurt_flash", the
/// "wait" and then the steps, each so many "updates" and "hurt" or not, of the flash a hit in the mouth sets off. Each
/// colour is six hexadecimal digits, red, green and blue. It has one set of pictures, its room's own colours, and its
/// parts' change is shown on its arm, its foot, and the spikes and nails of its room. Its shots are "spit_rock",
/// "rising_rock", "rising_rock_small" and "ceiling_rock". All its places are in the room's own pixels.</para>
/// </remarks>
[ModOverridable]
public partial class Kraid : Boss, Engine.Core.ITakes<Compatibility.SharedFadeCount>, Rooms.IShownAtRest, IGrowsToFight
{
    /// <summary>The session's count of steps the gradual fades share, handed as this is made.</summary>
    private Compatibility.SharedFadeCount _fadeCount = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Compatibility.SharedFadeCount>.Take(Compatibility.SharedFadeCount service) => _fadeCount = service;

    /// <inheritdoc/>
    public override KraidValues Values => (KraidValues)base.Values;

    /// <inheritdoc/>
    protected override KraidValues NewValues() => new();

    /// <summary>The things told when it grows to its full height, so that the view may follow it up.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldWhenGrown { get; set; } = [];

    /// <summary>What they are told.</summary>
    [Export]
    public virtual string GrownMessage { get; set; } = "";

    /// <summary>
    /// What keeps Samus in the view for it. It is told "set_up" as its room is set up, where it is not sunk already: its
    /// fight keeps her where a boss's does. It is told "sunk" once it has sunk out of sight, dead: the room is given back
    /// its own place for her.
    /// </summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldWhenSunk { get; set; } = [];

    /// <summary>
    /// What changes its room for it. It is told "dying" on the update of the shot that kills it: the spikes of the
    /// floor start to crumble. It is told "ceiling_rock_" and a rock's number, counted from none in the order they
    /// break, as that rock breaks its piece of the ceiling: the piece crumbles, and the filled pieces that break with
    /// it. It is told "sink_crumble_" and a number, counted from none in the order its data lists them, as it sinks to
    /// the height of that piece of the platforms: the piece crumbles.
    /// It is told "backdrop_", the name of a fade of its room's backdrop ("growing", "dying",
    /// "dying_before_grown", "sunk"), "_" and a step's number, counted from none, as that fade takes each step: the
    /// room is shown in that step's colours.
    /// </summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldOfRoom { get; set; } = [];

    /// <summary>Where it waits under the floor, in the room's pixels.</summary>
    [Export]
    public virtual Vector2I RiseStart { get; set; }

    /// <summary>How far down the room it has risen to at first.</summary>
    [Export]
    public virtual int RisenY { get; set; }

    /// <summary>How far down the room it stands at its full height.</summary>
    [Export]
    public virtual int GrownY { get; set; }

    /// <summary>How far down the room it has sunk away.</summary>
    [Export]
    public virtual int SunkY { get; set; }

    /// <summary>
    /// Whether it is what is left of it in a room where it has been beaten: sunk already and never seen, it takes
    /// the last steps of its sinking over each time the room is entered: the wait, the steps of the room's last fade
    /// by the count every fade shares, and its victory's music asked for. The fade shows nothing, the room having
    /// those colours already; but a door's fade in, sharing the count, lasts the longer for it.
    /// </summary>
    [Export]
    public virtual bool Sunk { get; set; }

    /// <summary>How far across the room its lunge carries it.</summary>
    [Export]
    public virtual int LungeReachX { get; set; }

    /// <summary>How far across the room it starts its second walk from.</summary>
    [Export]
    public virtual int SecondPhaseStartX { get; set; }

    /// <summary>A crumble of its room's terrain: the height it falls at, where its rock falls, the change, and the changes that go with it.</summary>
    /// <param name="At">How far down the room it has sunk, in pixels, as this falls; nothing for a piece of the ceiling, which fall one after another.</param>
    /// <param name="RockX">How far across the room the rock falls, in pixels.</param>
    /// <param name="Change">The change to the terrain there.</param>
    /// <param name="Also">The changes to the pieces filled into the ceiling's gap that break with it; empty for one that has none.</param>
    protected internal sealed record Crumble(int At, int RockX, PatchSequence Change, IReadOnlyList<PatchSequence> Also);

    /// <summary>The part of its fight it is in, each stage of it a state of its own.</summary>
    private readonly StateMachine<Kraid> _stage;

    /// <summary>The step of its rise it is at, each stage of it a state of its own.</summary>
    private readonly StateMachine<Kraid> _rise;

    /// <summary>Makes it, in the first of its stages.</summary>
    public Kraid()
    {
        _stage = new StateMachine<Kraid>(this, new Rising());
        _foot = new StateMachine<Kraid>(this, new Resting());
        _sinking = new StateMachine<Kraid>(this, new HideBody());
        _death = new StateMachine<Kraid>(this, new FadeOut());
        _growth = new StateMachine<Kraid>(this, new ReleaseCamera());
        _fight = new StateMachine<Kraid>(this, new FirstThinking());
        _rise = new StateMachine<Kraid>(this, new Wait());
    }

    /// <summary>What its head is doing in the fight, each stage of it a state of its own.</summary>
    private readonly StateMachine<Kraid> _fight;

    /// <summary>The step of its growth it is at, each stage of it a state of its own.</summary>
    private readonly StateMachine<Kraid> _growth;

    /// <summary>The step of its death it is at, each stage of it a state of its own.</summary>
    private readonly StateMachine<Kraid> _death;

    /// <summary>The step it is at once sunk, each stage of it a state of its own.</summary>
    private readonly StateMachine<Kraid> _sinking;

    /// <summary>What its legs are doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Kraid> _foot;

    /// <summary>The updates left of the wait its stage is in: before and through its rise, before its eye glows, before it grows and once it has sunk.</summary>
    private int _wait;

    /// <summary>Whether the hit being taken did it no harm and left its own sign of that where the shot was.</summary>
    private bool _leftDud;

    /// <summary>The health it began its fight with, by eighths of which it grows and its arm slows.</summary>
    private int _initialHealth;

    /// <summary>Whether it stands at its full height and its spikes and nails are in play.</summary>
    public virtual bool HasGrown { get; private set; }

    /// <summary>Whether it is dying or gone: its spikes and nails go with it.</summary>
    public virtual bool IsFinished => _stage.Current is Dying or SunkStage;

    /// <summary>The count that moves on each time its spikes are set back at their heights; they follow it.</summary>
    public virtual int LintsPlaced { get; private set; }

    /// <summary>Whether it has begun to rise to its full height: its spikes are out of sight from then until each next comes out.</summary>
    public virtual bool HasBegunGrowing { get; private set; }

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        EjectionLimitY = Values.SunkEjectionLimitY;
        _headPoses = ColliderPoses.From(Values.HeadPoses, this);
        _armPoses = ColliderPoses.From(Values.ArmPoses, this);
        _footPoses = ColliderPoses.From(Values.FootPoses, this);
        KraidEyeColoursData eyeColours = Values.EyeColours;
        _channelSteps.Clear();
        _channelSteps.AddRange(eyeColours.Steps);
        if (_channelSteps.Count < 2)
            throw new InvalidDataException("Kraid's eye colours must give the steps of a channel of colour, at least the darkest and the brightest.");
        _picturedEyes = ReadEyes(eyeColours.Pictured, "pictured");
        _hurtEyes = ReadEyes(eyeColours.Hurt, "hurt");
        _healthShades.Clear();
        foreach (var band in Values.HealthShades)
            _healthShades.Add(band.Health, (ColourChange.From(band.Body), ColourChange.From(band.Parts), ReadEyes(band.Eyes, "eyes")));
        if (_healthShades.Count == 0)
            throw new InvalidDataException("Kraid must be given at least one of his health shades.");
        KraidHurtColoursData hurt = Values.MouthHitColours;
        (_hurtBody, _hurtParts) = (ColourChange.From(hurt.Body), ColourChange.From(hurt.Parts));
        _deathColours = ColourChange.From(Values.DeathColours);
        _scatteredDrops = DropTable.From(Values.ScatteredDrops);
        KraidBackdropFadesData fades = Values.BackdropFades;
        foreach ((List<ColourChange> fade, List<ColourChangeData> given, string name) in new[]
            {
                (_growingBackdrop, fades.Growing, "growing"), (_dyingBackdrop, fades.Dying, "dying"),
                (_dyingUngrownBackdrop, fades.DyingBeforeGrown, "dying_before_grown"), (_sunkBackdrop, fades.Sunk, "sunk"),
            })
        {
            fade.Clear();
            fade.AddRange(given.Select(ColourChange.From));
            if (fade.Count == 0)
                throw new InvalidDataException($"Kraid must be given at least one step of his backdrop's fade \"{name}\".");
        }

        static string[] Words(string fade, int steps) => [.. Enumerable.Range(0, steps).Select(step => $"backdrop_{fade}_{step}")];
        _growingWords = Words("growing", fades.Growing.Count);
        _dyingWords = Words("dying", fades.Dying.Count);
        _dyingUngrownWords = Words("dying_before_grown", fades.DyingBeforeGrown.Count);
        _sunkWords = Words("sunk", fades.Sunk.Count);

        if (_hurtEyes.Length != _picturedEyes.Length || _healthShades.All.Any(band => band.Eyes.Length != _picturedEyes.Length))
            throw new InvalidDataException("Kraid must be given the colours of each of his eyes, as many as his pictures have, wherever his eyes' colours are given.");
        KraidHurtFlashData flash = Values.HurtFlash;
        _hurtFlashWait = flash.Wait;
        _hurtFlash.Clear();
        _hurtFlash.AddRange(flash.Steps.Select(step => (step.Hurt, step.Updates)));
        KraidSpitData spit = Values.Spit;
        _spitFrom = PixelOffset.FromWhole(spit.X, spit.Y);
        _spitRise = spit.Rise;
        _spitSpeeds.Clear();
        _spitSpeeds.AddRange(spit.Speeds);
        if (_spitSpeeds.Count != 8)
            throw new InvalidDataException("Kraid's spit must give the eight speeds its roll of eight picks from.");
        _deathSpikes = PatchSequence.From(Values.DeathSpikes);
        _bodyEdge.Clear();
        _bodyEdge.AddRange(Values.BodyEdge.Select(row => (row.From, row.Left)));
        if (_bodyEdge.Count == 0)
            throw new InvalidDataException("Kraid must be given at least one row of his body's edge.");
        _ceilingRocks.Clear();
        _ceilingRocks.AddRange(Values.CeilingRocks.Select(rock => new Crumble(0, rock.X, PatchSequence.From(rock.Crumble),
            [.. (rock.Also ?? []).Select(PatchSequence.From)])));
        _sinkCrumbles.Clear();
        _sinkCrumbles.AddRange(Values.SinkCrumbles.Select(step => new Crumble(step.Y, step.X, PatchSequence.From(step.Crumble), [])));
        _walks.Clear();
        foreach (KraidWalksData row in Values.Walks)
            _walks[row.From] = [.. row.To.Select(walk => new Walk(walk.Weight, walk.To, walk.Updates))];
    }

    /// <inheritdoc/>
    /// <remarks>Its body is out of reach of shots while it rises and once it sinks; its arm while it is harmless or finished.</remarks>
    public override bool IsHitBy(HitSide side) =>
        _stage.Current is not SunkStage && !(_stage.Current is Dying && _death.Current is Sink) && base.IsHitBy(side);

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        // A power bomb is not met by its arm or its foot.
        if ((IsArmShield(part) || IsFootShield(part)) && hit.Carries(new HitKind(HitKinds.PowerBomb)))
            return HitResult.Ignored;
        // Its foot is only struck by every other shot, which is gone with nothing left of it or of the foot, as the
        // cartridge marks it without an impact; a plasma beam flies on.
        if (IsFootShield(part))
            return HitResult.Touched;
        // Its body below its head's shell meets a shot by the shot's middle height alone: a shot whose top lies above the
        // bottom of the shell is tried by its head only, and one wholly below by whether its right edge is past the body's
        // left edge at its middle height, as the cartridge tries its body ($A7:B1C3, $A7:B238).
        if (part.Name.ToString().StartsWith("Body", StringComparison.Ordinal) && hit.Area is { } area &&
            GetNodeOrNull<Collider>("HeadShell") is { Enabled: true } shell &&
            (area.Top < shell.RoomRect.Bottom || LeftEdgeAt(area.Top + area.Height / 2) >= area.Right))
            return HitResult.Ignored;
        // A beam that is not charged goes through its open mouth as if the mouth were not there.
        if (part.Name == "Mouth" && !hit.Carries(new HitKind(HitKinds.Charged)) &&
            hit.CarriesAny([new HitKind(HitKinds.Beam), new HitKind(HitKinds.Ice), new HitKind(HitKinds.Wave), new HitKind(HitKinds.Spazer), new HitKind(HitKinds.Plasma)]))
            return HitResult.Ignored;
        _leftDud = false;
        HitResult result = base.TakeHit(hit, part);
        if (part.Name == "Mouth" && result is HitResult.Hurt or HitResult.Destroyed)
            MarkMouthHit();

        // A shot that does it no harm leaves only what it shows for that: nothing of the shot's own.
        return result == HitResult.Absorbed && _leftDud ? HitResult.Dud : result;
    }

    /// <summary>
    /// Whatever its mouth takes ends there, a charged plasma beam's shot too, as the cartridge's mouth spends every shot
    /// that reaches it.
    /// </summary>
    /// <param name="hit">The shot's hit, which makes no difference.</param>
    /// <param name="part">Its collider the shot met; its mouth alone stops every shot.</param>
    public override bool Stops(Hit hit, Collider part) => part.Name == "Mouth";

    /// <inheritdoc/>
    protected override Reaction ReactionTo(Hit hit, Collider part)
    {
        // No hit leaves it unhittable: the cartridge gives its body such a time, but its body heeds Samus only once it
        // has sunk, so the time never runs, and neither its mouth nor its arm waits on it.
        Reaction reaction = base.ReactionTo(hit, part) with { UnhittableUpdates = 0 };
        // Its arm is only struck by what does it no harm, as the cartridge marks a shot there without an impact: a
        // plasma beam flies on.
        return part.Name == "Mouth"
            ? reaction
            : reaction.TakingNothing() with { Touches = IsArmShield(part) };
    }

    /// <inheritdoc/>
    protected override void OnAbsorbed(Hit hit, Collider part)
    {
        _leftDud = hit.At is not null;
        if (part.Name == "Mouth")
        {
            // A shot in its mouth that does no harm leaves the dud's own effect, not its body's explosion.
            if (Values.MouthDudEffect.Length > 0 && hit.At is { } dudAt)
                LeaveEffect(Values.MouthDudEffect, dudAt);
            Sound(Values.DudSound, SoundPriority.Low);
            MarkMouthHit();
            return;
        }

        // A shot at its arm or its body does no harm and leaves its explosion; one at its body also makes its eye glow
        // and its mouth open, and a charged one, three times over.
        // The explosion is one of the enemies' shots on the cartridge: it holds one of the room's places while it plays,
        // and is not made with none free.
        string dud = hit.CarriesAny([new HitKind(HitKinds.SuperMissile), new HitKind(HitKinds.PowerBomb)]) ? Values.BigDudEffect : Values.DudEffect;
        if (dud.Length > 0 && hit.At is { } shotAt)
            Compatibility.EnemyEffects.Leave(Room, dud, shotAt);
        Sound(Values.DudSound);
        if (IsArmShield(part) || _stage.Current is not Fighting || _fight.Current is not FirstThinking)
            return;
        _fight.ChangeTo(new BeginEyeGlow());
        if (hit.Carries(new HitKind(HitKinds.Charged)))
            _mouthReopens = Values.ChargedShotMouthOpenings;
    }

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        if (_stage.Current is Fighting or Growing)
        {
            // Its death is set going by the killing shot itself, on this very update: its arm and head take up
            // their dying, and what it tells starts the spikes of the floor crumbling. Its hurt then holds it still like any other,
            // and the room starts to fade once that is over.
            _stage.ChangeTo(new Dying());
            _death.ChangeTo(new FadeOut());
            (_mouthReopens, _mouthReopenMarked) = (0, false);
            ShowShields();
            PlayPart("Arm", "arm_dying_or_preparing_to_lunge", restart: true);
            PlayPart("Head", "head_death", restart: true);
            this.Tell(ToldOfRoom, "dying");
            _backdropStep = 0;
        }

        return false;
    }

    /// <summary>He shows his hurt by his own colours alone, not by the flash every enemy shares.</summary>
    protected override bool ShowsHurtFlash => false;

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        // Only the pieces of its arm touch; its body pushes Samus out of itself by its own rule, and its foot does nothing.
        if (IsFinished || _armHarmless || IsFootShield(part))
            return;

        // Its arm knocks Samus back, and sets off the lowest spike.
        ShiftPlayer(PixelOffset.FromWhole(Values.SamusKnock.X, Values.SamusKnock.Y));
        foreach (IKraidPart ofHis in GroupMembers.OfType<IKraidPart>().ToList())
            ofHis.ArmTouched();
        base.Touch(part);
    }

    /// <summary>
    /// What it shows, as a picture of its room shows it: not as the room is entered, when it waits hidden under the floor, but
    /// as it fights once it has risen: its body, its head, its arm and its foot, each at the first picture of what it plays
    /// as it rises, where it stands risen. Sunk, as a room where it has been beaten has it, it shows nothing.
    /// </summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>Its body and its parts, its body beneath them.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        if (Sunk)
            return [];
        ReadDefinition(content);
        if (GetNodeOrNull<ActorVisual>("Arm") is { } arm)
            arm.Position = new Vector2(Values.ArmPlace.X, Values.ArmPlace.Y);
        if (GetNodeOrNull<ActorVisual>("Foot") is { } foot)
            foot.Position = new Vector2(Values.FootPlace.X, Values.FootPlace.Y);
        Vector2I risen = new Vector2I(RiseStart.X, RisenY) - (Vector2I)((Node2D)this).Position.Round();
        return [.. new[] { ("Visual", "body"), ("Foot", "foot_initial"), ("Arm", "arm_rising_or_sinking"), ("Head", "head_roar") }
            .Where(part => GetNodeOrNull<ActorVisual>(part.Item1) is not null)
            .Select(part => Rooms.RestPicture.Of(content, GetNode<ActorVisual>(part.Item1), Timelines.Get(part.Item2).Steps[0]))
            .Select(shown => shown with { At = shown.At + risen })];
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        if (Sunk)
        {
            foreach (string part in new[] { "Visual", "Arm", "Foot", "Head" })
                GetNodeOrNull<ActorVisual>(part)?.SetShown(false);
            _armPoses?.TakeNone();
            _footPoses?.TakeNone();
            _headPoses?.TakeNone();
            _stage.ChangeTo(new SunkStage());
            _sinking.ChangeTo(new HideBody());
            return;
        }

        // Its fight keeps Samus where a boss's does in the view, from its setup until it has sunk: what it tells keeps her there.
        this.Tell(ToldWhenSunk, "set_up");
        _initialHealth = Health.Current;
        Position = PixelPosition.FromWhole(RiseStart.X, RiseStart.Y);
        _stage.ChangeTo(new Rising());
        _rise.ChangeTo(new Wait());
        _wait = Values.RiseWaitUpdates;

        // Its setup only gives the room the look of its rise's shake; the rise runs it later, with whatever look the
        // room's shake has by then: a super missile against a wall in between changes how the rise shakes.
        Room.ChangeShake(Values.RiseShakeStrength, ShakeWay.Both, ShakeReach.Tiles);
        // Its body, and its head with it, are hidden until its body first shows. Small, its body lies behind the room's
        // tiles, the spikes among them, and its head lies with its body until it first shows a pose.
        Visual?.SetShown(false);
        GetNodeOrNull<ActorVisual>("Head")?.SetShown(false);
        SetPartDepth("Visual", RoomDepth.BehindRoom);
        SetPartDepth("Head", RoomDepth.BehindRoom);
        Play("body");
        PlayPart("Arm", "arm_rising_or_sinking");
        PlayPart("Foot", "foot_initial");
        PlayPart("Head", "head_roar");
        _headOver = true;
        _foot.ChangeTo(new Resting());
        _armPoses?.TakeNone();
        _footPoses?.TakeNone();
        ShowMouth("closed", 0);
        // Its mouth and body let every shot through while it rises.
        _headPoses?.TakeNone();
        // It starts in the colours of its band, its eyes with them.
        _flashShowsHurt = false;
        (_bodyColours, _partColours) = (BandShade().Body, BandShade().Parts);
        _eyes = [.. BandShade().Eyes];
        if (GetNodeOrNull<ActorVisual>("Arm") is { } arm)
            arm.Position = new Vector2(Values.ArmPlace.X, Values.ArmPlace.Y);
        if (GetNodeOrNull<ActorVisual>("Foot") is { } foot)
            foot.Position = new Vector2(Values.FootPlace.X, Values.FootPlace.Y);
        ShowColours();
    }

    /// <summary>
    /// A hurt leaves it the rest of the turn the shot lands on: the cartridge's Kraid tries the shots at its mouth as the first
    /// thing it does ($A7:AC21, $A7:AFAA), and goes on with its turn, its head's pictures with it, before the hurt holds it.
    /// Not a killing shot's, whose dying is begun by the shot here: the cartridge's turn only finds it dead, and its dying
    /// goes on once the hurt is over.
    /// </summary>
    protected override bool HurtSparesTheTurnItLandsOn => _stage.Current is not Dying;

    /// <summary>
    /// Held by a hurt, its foot and its arm go on as ever: the cartridge's are enemies of their own, which no hurt of Kraid's
    /// holds, and the foot's turn asks after Kraid's health on every update ($A7:B960, $A7:C005).
    /// </summary>
    protected override void WhileHurt()
    {
        if (_stage.Current is Rising or Fighting or Growing or Dying)
            StepLimbs();
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        PlaceBeforeStride = Position;
        Player samus = Room.Player;
        StepColours();
        if (_stage.Current is Fighting or Growing)
            PushSamusOut(samus);

        _stage.Step();
    }

    /// <summary>It rises out of the floor to show its upper half (<see cref="Rise"/>).</summary>
    private sealed class Rising : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            Player samus = kraid.Room.Player;
            kraid.StepRise(samus);
            kraid.StepLimbs();
            return kraid._stage.Current;
        }
    }

    /// <summary>It fights, at half its height or, once <see cref="HasGrown"/>, at the whole of it (<see cref="Fight"/>).</summary>
    private sealed class Fighting : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid.StepFight();
            kraid.StepLimbs();
            return kraid._stage.Current;
        }
    }

    /// <summary>It rises to its full height through the ceiling (<see cref="Growth"/>).</summary>
    private sealed class Growing : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid.StepGrowth();
            kraid.StepLimbs();
            return kraid._stage.Current;
        }
    }

    /// <summary>It dies and sinks (<see cref="Death"/>).</summary>
    private sealed class Dying : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid.StepDeath();
            kraid.StepLimbs();
            return kraid._stage.Current;
        }
    }

    /// <summary>It has sunk, and the room comes back out of the dark (<see cref="Sinking"/>).</summary>
    private sealed class SunkStage : State<Kraid>
    {
        /// <inheritdoc/>
        public override string Name => "Sunk";

        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid.StepSunk();
            return kraid._stage.Current;
        }
    }

    /// <summary>
    /// Its arm and its foot, after the step of every stage but its last: the arm's pictures first, as the cartridge's arm takes
    /// its turn before its foot's, whose turn may set the arm a timeline that it then first steps on the next update.
    /// </summary>
    protected virtual void StepLimbs()
    {
        if (IsDead)
            return;
        // Its arm holds still while its mouth has openings yet to come.
        if (_mouthReopens == 0)
            StepOwnPart("Arm");
        StepFoot();
        StepOwnPart("Foot");

        // Its arm stands where it stood before the stride, its pieces and its picture with it.
        _armLag = new Vector2I(PlaceBeforeStride.X.Whole - Position.X.Whole, PlaceBeforeStride.Y.Whole - Position.Y.Whole);
        if (ArmPoses.Current.Length > 0)
            TakeArmPose(ArmPoses.Current);
        if (GetNodeOrNull<ActorVisual>("Arm") is { } arm)
            arm.Position = new Vector2(Values.ArmPlace.X + _armLag.X, Values.ArmPlace.Y + _armLag.Y);
    }

    /// <summary>
    /// Puts the pieces of its arm where a pose of it has them, from where it stood before its stride, and keeps those that
    /// meet shots off while its arm lets shots through.
    /// </summary>
    /// <param name="pose">The pose's name.</param>
    protected virtual void TakeArmPose(string pose)
    {
        ArmPoses.Take(pose, _armLag);
        ShowShields();
    }

    /// <summary>
    /// Switches off the pieces of its arm that shots meet while its arm lets them through, and the pieces of its foot
    /// once it is dying.
    /// </summary>
    protected virtual void ShowShields()
    {
        foreach (Collider shield in EntityNode.CollidersOf(this))
        {
            if ((IsArmShield(shield) && !ArmTakesShots) || (IsFootShield(shield) && IsFinished))
                shield.Enabled = false;
        }
    }

    /// <summary>Moves it to a place across the room.</summary>
    /// <param name="x">How far across, in whole pixels; no part of a pixel is kept.</param>
    protected virtual void SetX(int x) => Position = new PixelPosition(Pixels.FromWhole(x), Position.Y);

    /// <summary>
    /// Sets the depth in the room one of its visuals is drawn at, its body ("Visual") or a part, whatever depth it has
    /// as a whole: each takes its own as the fight goes.
    /// </summary>
    /// <param name="part">The name of the visual.</param>
    /// <param name="depth">The depth, one of <see cref="RoomDepth"/>'s.</param>
    protected virtual void SetPartDepth(string part, int depth)
    {
        if (GetNodeOrNull<ActorVisual>(part) is { } visual)
        {
            visual.ZAsRelative = false;
            visual.ZIndex = depth;
        }
    }

    /// <summary>Starts one of its parts on a timeline.</summary>
    protected override void OnPartPlayed(string part, string timeline)
    {
        // Its arm slowed by its own cue is settled where the cue is acted on.
        if (_armSlowedNow)
            return;
        // Its arm and foot are in front of every tile of the room, but behind the room's front tiles while it rises or
        // sinks. Its head, from the first pose its fight shows on, is in front of Samus and of what is launched and
        // behind the room's front tiles for good, so the ledge hides it as it grows and the floor as it sinks.
        if (part == "Arm")
            SetPartDepth(part, timeline == "arm_rising_or_sinking" ? RoomDepth.Things : RoomDepth.InFrontOfRoom);
        else if (part == "Foot")
            SetPartDepth(part, timeline == "foot_initial" ? RoomDepth.Things : RoomDepth.InFrontOfRoom);
        else if (part == "Head" && _stage.Current is not Rising)
            SetPartDepth(part, RoomDepth.OverLaunched);
        ShowPart(part);
        if (part == "Head")
            _headOver = false;
        if (part == "Foot")
            _walkEnd = false;
        if (part == "Arm")
            _swing = timeline == "arm_normal" ? Swing.BeforePause : Swing.Away;
    }

    /// <summary>
    /// Moves one of its parts' timelines on, acts on its cues, and shows it. An arm its own cue has slowed shows its
    /// slow swing from its next step, and none of the cues left of the step it was on come.
    /// </summary>
    /// <param name="part">The part's name.</param>
    protected virtual void StepOwnPart(string part)
    {
        _armSlowedNow = false;
        AdvancePart(part);
        if (!_armSlowedNow)
            ShowPart(part);
        _armSlowedNow = false;
    }

    /// <summary>Acts on a cue of one of its parts.</summary>
    protected override void OnPartCue(string part, string cue)
    {
        Cue parts = Cue.Of(cue);
        switch (parts[0])
        {
            case "mouth":
                // Held for the length of the step the cue belongs to, which the player may already have passed.
                ShowMouth(parts[1], (PartShown(part) ?? throw new InvalidOperationException($"Kraid's part \"{part}\" plays nothing.")).Updates);
                break;
            case "pose":
                // The pieces of its foot move with where the foot is drawn.
                if (part == "Foot")
                    FootPoses.Take(parts[1], _footPlace);
                else
                    TakeArmPose(parts[1]);
                ShowShields();
                break;
            case "swing_begins":
                _swing = Swing.BeforePause;
                break;
            case "reaches_pause":
                _swing = Swing.PastPause;
                break;
            case "slow_check":
                // Below half its health the swing of its arm slows.
                if (Health.Current < _initialHealth / Values.HealthParts * Values.ArmSlowsBelowParts && _swing != Swing.Away)
                {
                    _armSlowedNow = true;
                    DropPartCuesLeft();
                    PlayPart(part, "arm_slow", restart: true);
                    _swing = Swing.Away;
                    return;
                }

                break;
            case "step_left":
                Position -= PixelOffset.FromWhole(Values.StridePixels, 0);
                break;
            case "step_right":
                Position += PixelOffset.FromWhole(Values.StridePixels, 0);
                break;
            case "raise_body":
                Position -= PixelOffset.FromWhole(0, Values.BodyLiftPixels);
                break;
            case "lower_body":
                Position += PixelOffset.FromWhole(0, Values.BodyLiftPixels);
                Room.Shake(Values.FootfallShakeStrength, Values.FootfallShakeUpdates, ShakeWay.Down, ShakeReach.Tiles);
                break;
            case "walk_end":
                _walkEnd = true;
                break;
            case "walk_on":
                _walkEnd = false;
                break;
            case "place":
                _footPlace = new Vector2I(parts.Whole(1), parts.Whole(2));
                if (GetNodeOrNull<ActorVisual>(part) is { } placed)
                    placed.Position = new Vector2(Values.FootPlace.X + _footPlace.X, Values.FootPlace.Y + _footPlace.Y);
                break;
            default:
                throw new InvalidOperationException($"Kraid's timeline \"{PartPlaying(part)}\" gives the cue \"{cue}\", which it does not know.");
        }
    }
}
