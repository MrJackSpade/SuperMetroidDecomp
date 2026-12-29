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
/// Phantoon: the ghost that haunts the Wrecked Ship. It fades in among a ring of flames, then drifts in a figure of
/// eight dropping flames, unseen to shots, until it opens its eye; only then can it be hurt. Hurt, it turns solid and
/// swoops at Samus; left alone, it shuts its eye and comes back with a rain of flames. A Super Missile in the eye
/// enrages it into throwing rings of flame from the top of the room. Dead, it bursts and fades, and the ship's power
/// comes back.
/// </summary>
/// <remarks>
/// Its body plays "body". The visual "Eye" plays "eye_open", whose cue "begin_tracking" opens it to harm;
/// "eye_close"; "eye_close_and_pick", whose cue "pick_pattern" chooses what it does next; "eyeball_centred"; and
/// "eye_looking_" with one of the eight ways. The visual "Mouth" plays "mouth_idle" and "mouth_spawn_flame", whose
/// cue "flame" drops a flame; "Tentacles" plays "tentacles". The cue "appear_sound" asks for the next of its
/// "appear_sounds" in turn. Its colliders whose names begin "Eye" are its eye; "Centre" is the one pixel at its
/// middle, which alone takes shots on the update between the cue "begin_tracking" and its eye opening to harm, and
/// spends them; the rest are its body and its three
/// tentacles, each a hurtbox for shots and a hitbox for its touch. Its data gives its figure of eight under "path",
/// a digit a step as on a number pad; the places its rains fall from under "rain_patterns"; under "health_bands" the
/// least health of each band of its health, highest first: the names of its pictures may hold "{health}", which
/// stands for "_health_" and which band its health is in, from nothing up, its pictures being kept once for each;
/// "scattered_drops", the table of what it scatters when it is gone, and "drop_scatter", where: a corner of the room
/// ("x", "y") and, across and down, how many binary digits of a number drawn are added and from which digit up. Its
/// shots are "flame" and "starting_flame". All its places are in the room's own pixels: its room is a single
/// screen.
/// </remarks>
[ModOverridable]
public partial class Phantoon : Boss
{
    /// <inheritdoc/>
    public override PhantoonValues Values => (PhantoonValues)base.Values;

    /// <inheritdoc/>
    protected override PhantoonValues NewValues() => new();

    /// <summary>
    /// What is put out of sight for as long as the fight lasts: the cap of the room's door, in whose place the door is
    /// drawn shut behind what stands in the room, by a thing the room shows while its patch "fight_door" is applied, from
    /// the time its first flames are all lit until it is dead. The cap still stands there, sealed, and is what stops
    /// Samus and her shots.
    /// </summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> HiddenInFight { get; set; } = [];

    /// <summary>The patch of the room's terrain that is applied while the door is drawn as it is for the fight.</summary>
    private const string FightDoorPatch = "fight_door";

    /// <summary>The patch that holds the top block of the door's column solid, from his turn until the door changes.</summary>
    private string _doorHeldPatch = "";

    /// <summary>The door's changes, each played by the room as its objects take their turn: drawn for the fight, and as it was again.</summary>
    private PatchSequence? _doorCloses, _doorOpens;

    /// <summary>How wide its room is, in pixels: a single screen.</summary>
    private const int Screen = 256;

    /// <summary>How many steps it takes to come back into view over its rain of flames.</summary>
    private const int RainFadeSteps = 1;

    /// <summary>
    /// How long it wavers as it first appears, in updates, and how long the wavering then takes to die away: twelve
    /// pixels of it, a quarter of a pixel an update, and the update that finds it gone.
    /// </summary>
    private const int WaverUpdates = 120, WaverSettlingUpdates = 12 * 4 + 1;

    /// <summary>
    /// Its body's wave, as the cartridge moves the lines of the layer its body is drawn on: a sine down the screen
    /// whose angle turns so many 256ths of a turn an update, one whole wave every so many lines as it appears and
    /// every so many as it dies, as wide at its widest as it appears (in quarters of a pixel) and growing by so many
    /// quarters an update to so many as it dies; a line moved off the screen is gone from it.
    /// </summary>
    private const int WaveTurn = 8, AppearingWaveLines = 64, DyingWaveLines = 128, AppearingWaveQuarters = 12 * 4,
        DyingWaveGrowth = 4, DyingWaveQuarters = 240 * 4;

    /// <summary>The wave asked for, which the next update only sets up: the lines one whole wave takes. Null when none waits.</summary>
    private int? _waveAsked;

    /// <summary>Whether a wave has been set up and not ended, the lines one whole wave of it takes, and its angle.</summary>
    private bool _waving;

    /// <summary>How many lines of the screen one whole wave takes, and the wave's angle at the first of them, in 256ths of a turn, which goes on turning.</summary>
    private int _waveLines = AppearingWaveLines, _waveAngle;

    /// <summary>How wide the wave is to be, in quarters of a pixel: what the next update's wave is made with.</summary>
    private int _waveQuarters;

    /// <summary>The wave as it was last made: its angle at the screen's first line and its width in quarters of a pixel.</summary>
    private (int Angle, int Quarters) _waveShown;

    /// <summary>
    /// One update of the wave, before anything else of his update, as the cartridge runs it with the room's effects:
    /// a wave asked for is only set up, its angle a step short of nought; one set up turns its angle and is made
    /// anew with the width his last update left it. His body is then shown by it.
    /// </summary>
    protected virtual void StepWave()
    {
        if (_waveAsked is { } lines)
        {
            (_waveAsked, _waving, _waveLines, _waveAngle) = (null, true, lines, -1);
        }
        else if (_waving)
        {
            _waveAngle += WaveTurn;
            _waveShown = (_waveAngle, _waveQuarters);
        }

        // A wave of no width is him as he lies. The wave is of the whole picture his parts make together, as the
        // cartridge moves the lines of the layer he is drawn on, whatever of him lies on them; a row it carries off
        // the screen is gone from it.
        Whole.ShiftRows(_waving && _waveShown.Quarters > 0 ? WaveShiftAt : null);
    }

    /// <summary>The group his visuals are drawn in as one picture, which is faded, drawn out and broken up as a whole.</summary>
    protected virtual VisualGroup Whole => GetNode<VisualGroup>(PartsGroup);

    /// <summary>
    /// How far the wave moves the row of his body on a line of the screen: the cartridge's sine at the wave's angle
    /// turned on by the line's share of a whole wave, times the wave's width, what is less than a pixel dropped. The
    /// cartridge moves the layer's view, so the row moves the other way.
    /// </summary>
    /// <param name="line">The line of the screen, counted from its top.</param>
    /// <returns>How far right the row moves, in pixels; left, where less than nothing.</returns>
    protected virtual int WaveShiftAt(int line)
    {
        int angle = _waveShown.Angle + (int)Math.Floor(line * (double)Turns.PerTurn / _waveLines);
        return -(Game.Compatibility.CartridgeAngles.SignedSine(angle) * _waveShown.Quarters / (256 * 4));
    }

    /// <summary>
    /// Dead, its body breaks up into ever larger blocks before it fades: so many sizes of block, the next on every so
    /// manieth update of the clock.
    /// </summary>
    private const int DissolveSizes = 16, DissolveEvery = 16;

    /// <summary>How long after its body is gone the ship's power begins to come back, in updates, and on every how manieth update of the clock it takes a step.</summary>
    private const int PowerWaitUpdates = 61, PowerStepEvery = 4;

    /// <summary>The name the room's colours are changed under as the ship's power comes back.</summary>
    private const string PowerSource = "PhantoonPower";

    /// <summary>How many updates its eye tracks Samus, open to harm, chance picking one of the eight.</summary>
    private static readonly int[] VulnerableWindows = [60, 30, 15, 30, 60, 30, 15, 60];

    /// <summary>How many updates its eye stays shut as it drifts, chance picking one of the eight, and the clock one of the first four for its first round.</summary>
    private static readonly int[] EyeClosedWaits = [720, 60, 360, 720, 360, 60, 360, 720];

    /// <summary>How many updates it stays out of sight before a rain of flames, chance picking one of the eight.</summary>
    private static readonly int[] RainHidingWaits = [60, 120, 30, 60, 30, 60, 30, 30];

    /// <summary>The bursts of flames it may drop as it drifts, each the updates before each of its flames, chance picking one of the four.</summary>
    private static readonly int[][] FlameBursts = [[32, 32, 32, 32, 32], [16, 16, 16], [48, 48, 48, 48, 48, 48, 48], [32, 16, 32, 64, 32, 64, 16]];

    // The explosions of its death: where from its middle, whether big, and the wait after; the first five come once.
    /// <summary>The explosions of its death, in order; those after the first five go round three times.</summary>
    private static readonly (int X, int Y, bool Big, int Wait)[] DeathExplosions =
    [
        (0, 0, true, 16), (32, -32, true, 16), (-32, 32, true, 16), (-32, -32, true, 16), (32, 32, true, 32),
        (-32, -8, true, 8), (0, 0, false, 8), (32, -8, true, 8), (0, 0, false, 8), (0, 24, false, 8), (0, 48, true, 8), (-24, 24, false, 8), (24, 24, false, 8),
    ];

    /// <summary>The steps of its figure of eight, a pixel or none each way, taken round and round.</summary>
    private readonly List<(int X, int Y)> _path = [];

    /// <summary>The eight places it may hang a rain of flames from: where it then is in the room, and the place in <see cref="_path"/> it drifts on from.</summary>
    private readonly List<(int Place, int X, int Y)> _rainPatterns = [];

    /// <summary>The sounds of its coming into sight, by name, heard in turn over and over.</summary>
    private readonly List<string> _appearSounds = [];
    /// <summary>The set of its pictures, by number, that each band of its health shows.</summary>
    private readonly HealthBands<int> _healthBands = new();

    /// <summary>What it scatters when it is gone.</summary>
    private DropTable _scatteredDrops = DropTable.Nothing;
    /// <summary>Where about it its drops are scattered.</summary>
    private Scatter _dropScatter;

    /// <summary>How many times it has been heard coming into sight.</summary>
    private int _appearances;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Phantoon> _phase;

    /// <summary>Makes it, in the first of its stages.</summary>
    public Phantoon()
    {
        _phase = new StateMachine<Phantoon>(this, new SpawnStartingFlames());
    }

    /// <summary>How many more updates it goes on with that, where it has a length.</summary>
    private int _wait;

    /// <summary>How many more updates its eye stays shut as it drifts.</summary>
    private int _eyeClosedWait;

    /// <summary>The harm done it since its eye last opened: with enough of it, it breaks off.</summary>
    private int _roundDamage;

    /// <summary>Whether it was hurt while its eye was open, and so swoops once that is over.</summary>
    private bool _swoopAfterWindow;

    /// <summary>Whether its eye, once shut, is followed by a rain of flames in place of another drift.</summary>
    private bool _nextIsRain;

    /// <summary>Whether it has been killed, after which nothing of it can be met.</summary>
    private bool _dying;

    /// <summary>Whether its eye opens to harm on its next turn, its middle alone being met until then.</summary>
    private bool _turningSolid;

    /// <summary>The number in <see cref="_path"/> of the step it takes next.</summary>
    private int _pathPlace;

    /// <summary>Whether it takes its figure of eight backward.</summary>
    private bool _pathBackward;

    /// <summary>How many steps of its figure of eight it takes an update, the whole of them alone taken; less than nothing going backward.</summary>
    private Pixels _pathSpeed;

    /// <summary>How its drifting stands: 0 easing in, 1 surging, 2 settling.</summary>
    private int _pathStage;

    /// <summary>The burst of flames it is dropping, one of <see cref="FlameBursts"/>; empty before its first.</summary>
    private int[] _burst = [];

    /// <summary>The number in the burst of the flame that falls next; -1 before its first burst.</summary>
    private int _burstAt = -1;

    /// <summary>How many more updates until that flame falls, or another burst is picked.</summary>
    private int _burstWait;

    /// <summary>The count his fades share, and whether the last fade has finished and waits to be let run again.</summary>
    private int _fade;

    /// <summary>Whether the last fade has finished, so that nothing fades until it is let run again (<see cref="ResumeFade"/>).</summary>
    private bool _fadeDone;

    /// <summary>
    /// The fade he shows: toward being seen or not, and from how solid he was as it began over the steps of the count
    /// it had left. Null once a fade has finished or he has been shown at a set strength.
    /// </summary>
    private (bool Appearing, VisualFade Fade)? _shownFade;

    /// <summary>How many flames of the opening ring are lit.</summary>
    private int _startingFlame;

    /// <summary>How many waves of flame its rage has thrown.</summary>
    private int _rageWaves;

    /// <summary>How far across the room the spot is that its swoop is pulled after, in pixels, sweeping to and fro.</summary>
    private int _swoopTargetX;

    /// <summary>Whether that spot is on its way back to the left.</summary>
    private bool _swoopTargetReturning;

    /// <summary>How many of its dying fades are done, out of sight and back into it counted apart.</summary>
    private int _fadeCycles;

    /// <summary>The number in <see cref="DeathExplosions"/> of the explosion that comes next.</summary>
    private int _explosion;

    /// <summary>How many times its explosions have been gone through to the last.</summary>
    private int _explosionPasses;

    /// <summary>The size of the blocks its dead body has broken up into, from one.</summary>
    private int _dissolve;

    /// <summary>The room's own colours at each step of the ship's power coming back, the last of which stays, and how many steps have been taken.</summary>
    private readonly List<Engine.Ui.ColourChange> _powerOn = [];

    /// <summary>How many steps of the ship's power coming back have been taken.</summary>
    private int _powerStep;

    /// <summary>Where his body is put, by its whole pixels, as what is left of him is cleared away ("cleared_place").</summary>
    private Vector2I _clearedPlace;

    /// <summary>Whether its opening ring of flames has been told to close in on it.</summary>
    public virtual bool StartingFlamesClose => _phase.Current is StartingFlamesOrbit;

    /// <summary>The middle of the circles its flames turn in.</summary>
    public virtual PixelPosition FlameCentre => PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole + 16);

    /// <summary>
    /// He can be reached only from when he begins to track Samus, or has come into view over his rain, until his eye
    /// shuts or he is killed: a swoop between keeps him there. Otherwise nothing can hit him, and the time a hit left
    /// him unhittable for stands still.
    /// </summary>
    /// <param name="side">The side the hit comes from.</param>
    public override bool IsHitBy(HitSide side) =>
        _phase.Current is (EyeTracks or BecomeSolidAndSwoop or Swooping or TrackDuringRain) && base.IsHitBy(side);

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _path.Clear();
        foreach (char step in Values.Path)
        {
            _path.Add(step switch
            {
                '1' => (-1, 1), '2' => (0, 1), '3' => (1, 1), '4' => (-1, 0), '6' => (1, 0), '7' => (-1, -1), '8' => (0, -1), '9' => (1, -1),
                _ => throw new InvalidDataException($"Phantoon's path has a step '{step}' that no way on a number pad stands for."),
            });
        }

        _clearedPlace = new Vector2I(Values.ClearedPlace.X, Values.ClearedPlace.Y);
        PhantoonDoorData door = Values.FightDoor;
        _doorHeldPatch = door.Held;
        (_doorCloses, _doorOpens) = (PatchSequence.From(door.Closes), PatchSequence.From(door.Opens));
        _rainPatterns.Clear();
        _rainPatterns.AddRange(Values.RainPatterns.Select(pattern => (pattern.PathPlace, pattern.X, pattern.Y)));
        if (_path.Count == 0 || _rainPatterns.Count != 8)
            throw new InvalidDataException("Phantoon must be given a path and eight rain patterns.");
        _appearSounds.Clear();
        _appearSounds.AddRange(Values.AppearSounds);
        _healthBands.Clear();
        foreach (int least in Values.HealthBands)
            _healthBands.Add(least, _healthBands.Count);
        if (_appearSounds.Count == 0 || _healthBands.Count == 0)
            throw new InvalidDataException("Phantoon must be given at least one sound of its appearing and one band of its health.");
        _scatteredDrops = DropTable.From(Values.ScatteredDrops);
        ScatterData scatter = Values.DropScatter;
        _dropScatter = Scatter.From(scatter);
        _powerOn.Clear();
        _powerOn.AddRange(Values.PowerOn.Select(Engine.Ui.ColourChange.From));
        if (_powerOn.Count == 0)
            throw new InvalidDataException("Phantoon must be given at least one step of the ship's power coming back.");
    }

    /// <summary>Which band of its health it is in, from nothing up: it changes colour as it is worn down.</summary>
    protected virtual int HealthBand => _healthBands.At(Health.Current);

    /// <summary>One of its pictures, in the colours of the health it has left.</summary>
    /// <param name="picture">The picture's path, which may hold "{health}".</param>
    /// <returns>The picture's path in those colours.</returns>
    protected virtual string Coloured(string picture) =>
        picture.Replace("{health}", "_health_" + HealthBand.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);

    /// <inheritdoc/>
    protected override string PictureOf(TimelineStep step) => Coloured(step.Picture);

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        _wait = 120;
        Play("body");
        PlayPart("Eye", "eye_close");
        PlayPart("Mouth", "mouth_idle");
        PlayPart("Tentacles", "tentacles");
        ShowWhole(0);
        SetHurtAreas(eye: false, body: false, touch: false);
        (Centre.Enabled, _turningSolid) = (false, false);
    }

    /// <summary>The one pixel at its middle.</summary>
    protected virtual Collider Centre => GetNode<Collider>("Centre");

    /// <inheritdoc/>
    public override Engine.World.HitResult TakeHit(Hit hit, Collider part)
    {
        if (part != Centre)
            return base.TakeHit(hit, part);

        // A shot that meets the pixel at its middle is spent, leaving nothing, and nothing of it is hit; a super
        // missile shakes the room there as on any enemy. The Plasma Beam goes on through it unspent, and bombs and
        // their blasts never reach any of it.
        bool fliesOn = hit.Carries(new HitKind(HitKinds.Plasma)) || hit.Carries(new HitKind(HitKinds.Bomb))
            || hit.Carries(new HitKind(HitKinds.PowerBomb));
        return fliesOn ? Engine.World.HitResult.Ignored : Engine.World.HitResult.Dud;
    }

    /// <inheritdoc/>
    protected override Reaction ReactionTo(Hit hit, Collider part)
    {
        Reaction reaction = base.ReactionTo(hit, part);
        // Bombs and their blasts never reach it.
        bool bomb = hit.Carries(new HitKind(HitKinds.Bomb)) || hit.Carries(new HitKind(HitKinds.PowerBomb));
        return bomb ? reaction with { DamageTimes = 0 } : reaction;
    }

    /// <summary>
    /// His hurt flash is the whole of him shown white, parts and all, for two updates of every four, and not his
    /// body brightened: the cartridge writes one set of colours for all of him.
    /// </summary>
    protected override bool ShowsHurtFlash => false;

    /// <summary>A hurt holds his behaviour off; how he is shown goes on.</summary>
    protected override void WhileHurt() => ShowWhole();

    /// <summary>
    /// Shows the whole of him as he now is. While his hurt flash shows he is white. His parts take the colours of
    /// the health he has left as his body does, on the update it changes. And he is seen through, his colours added
    /// to the room's, but for the two windows in which he is solid: his swoop, and his turn in a flame rain.
    /// </summary>
    protected virtual void ShowWhole()
    {
        Whole.ShowInOneColour(base.ShowsHurtFlash ? Colors.White : null);
        Whole.ShowAdded(_phase.Current is not (Swooping or FadeInDuringRain or TrackDuringRain));
        ShowParts();
    }

    /// <inheritdoc/>
    protected override void OnHurt(Hit hit, Collider part) => AnswerShot(hit, DamageOf(base.ReactionTo(hit, part), hit));

    /// <summary>
    /// A shot that harms him not at all, as a shinespark's echo does, is answered as one that hurts is while he is
    /// hurt already, with no damage: the cartridge's answer to a shot runs whenever he is hurt as the shot meets him.
    /// </summary>
    /// <param name="hit">The hit that did no harm; one of no place, as a power bomb's, is not answered.</param>
    /// <param name="part">The part of him it met, which makes no difference.</param>
    protected override void OnAbsorbed(Hit hit, Collider part)
    {
        if (IsHurt && hit.At is not null)
            AnswerShot(hit, 0);
    }

    /// <summary>His answer to a shot that meets him hurt, with the damage it did.</summary>
    /// <param name="hit">The shot's hit, whose kinds tell the super missile that enrages him.</param>
    /// <param name="damage">The harm it did him; none for one that did not hurt.</param>
    protected virtual void AnswerShot(Hit hit, int damage)
    {
        Sound(Values.ShotCry);
        bool window = _phase.Current is EyeTracks or TrackDuringRain;
        bool swooping = _phase.Current is Swooping;
        if (!window && !swooping)
            return;
        if (damage >= Values.RoundDamage && hit.Carries(new HitKind(HitKinds.SuperMissile)))
        {
            CloseAfterDamage();
            _phase.ChangeTo(new FadeOutBeforeRage());
            return;
        }

        _roundDamage += damage;
        if (_roundDamage >= Values.RoundDamage)
        {
            if (swooping)
                _wait = 1;
            else
            {
                CloseAfterDamage();
                _phase.ChangeTo(new FadeOutWhileSwooping());
            }

            return;
        }

        if (!window)
            return;
        Random.Draw();
        if (!_swoopAfterWindow)
        {
            _swoopAfterWindow = true;
            _wait = Math.Min(_wait, 16);
        }
    }

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        Sound(Values.ShotCry);
        _dying = true;
        _phase.ChangeTo(_phase.Current is Swooping or FadeOutWhileSwooping ? new FatalSwoop() : new DyingFades());
        _pathBackward = false;
        ResumeFade();
        SetHurtAreas(eye: false, body: false, touch: false);
        return false;
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        StepWave();
        ShowWhole();
        if (_turningSolid)
        {
            // Its eye opens to harm one update after it began to track Samus: until then only its middle is there.
            (Centre.Enabled, _turningSolid) = (false, false);
            SetHurtAreas(eye: true, body: false, touch: true);
        }

        _phase.Step();
    }

    /// <summary>It waits for its eye's timeline, whose cue says what comes next.</summary>
    private sealed class WaitingOnEye : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>Out of sight, it lights the eight flames of its opening ring one after another.</summary>
    private sealed class SpawnStartingFlames : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            // Eight flames, one every half second, an eighth of a turn apart.
            var first = (PhantoonFlame)phantoon.Fire("starting_flame", phantoon.FlameCentre, PixelVelocity.Zero);
            first.OrbitAtStart(phantoon, phantoon._startingFlame * (Turns.PerTurn / 8));
            phantoon.Sound(phantoon.Values.FlameSound);
            phantoon._wait = 30;
            if (++phantoon._startingFlame < 8)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._roundDamage = 0;
            phantoon._phase.ChangeTo(new WaitBeforeStartingFlames());
            phantoon.SetFightDoor(true);
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>The ring is lit, and hangs for a while.</summary>
    private sealed class WaitBeforeStartingFlames : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (phantoon.Ends())
            {
                phantoon._wait = 240;
                phantoon._phase.ChangeTo(new StartingFlamesOrbit());
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>The ring turns and closes in.</summary>
    private sealed class StartingFlamesOrbit : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._phase.ChangeTo(new FadeInAtStart());
            phantoon._wait = WaverUpdates + WaverSettlingUpdates;

            // Its body wavers as it comes: a wave at its widest from the first, set up on the next update.
            (phantoon._waveQuarters, phantoon._waveAsked) = (AppearingWaveQuarters, AppearingWaveLines);
            phantoon.ResumeFade();
            phantoon.AskFightMusic();
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It fades into sight for the first time, wavering, as the fight's music begins.</summary>
    private sealed class FadeInAtStart : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            phantoon.FadeIn(clock, phantoon.Values.FadeSteps);

            // The wave keeps its width while it wavers, and then loses a quarter of a pixel an update: the update
            // that ends the wavering leaves it whole, and the last but one of the settling leaves none.
            phantoon._waveQuarters = Math.Clamp(phantoon._wait - 2, 0, AppearingWaveQuarters);
            if (phantoon.Ends())
            {
                phantoon._phase.ChangeTo(new PickFirstPattern());
                phantoon._wait = 30;
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It stands a moment, and then chance picks which way round its figure of eight goes.</summary>
    private sealed class PickFirstPattern : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._eyeClosedWait = EyeClosedWaits[(int)(clock / 2 % 4)];
            phantoon._phase.ChangeTo(new FigureEight());
            phantoon._pathStage = 0;
            if (phantoon.Random.Draw().Part(0, 1) == 1)
            {
                phantoon._pathSpeed = Pixels.Zero;
                phantoon._pathBackward = true;
                phantoon._pathPlace = phantoon._path.Count - 1;
            }
            else
            {
                phantoon._pathSpeed = Pixels.FromWhole(1);
                phantoon._pathBackward = false;
                phantoon._pathPlace = 0;
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It drifts in its figure of eight with its eye shut, dropping flames.</summary>
    private sealed class FigureEight : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            phantoon.StepFigureEight();
            phantoon.StepFlameBursts();
            if (--phantoon._eyeClosedWait > 0)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._phase.ChangeTo(new WaitingOnEye());
            phantoon.PlayPart("Eye", "eye_open");
            phantoon._nextIsRain = false;
            for (int flame = 0; flame < 8; flame++)
                ((PhantoonFlame)phantoon.Fire("flame", phantoon.FlameCentre, PixelVelocity.Zero)).Spiral(phantoon, 224 - flame * (Turns.PerTurn / 8));
            phantoon.Sound(phantoon.Values.SpiralSound);
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>Its eye is open and follows Samus, and can be hurt.</summary>
    private sealed class EyeTracks : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (phantoon.Ends())
            {
                phantoon._roundDamage = 0;
                if (!phantoon._swoopAfterWindow)
                {
                    phantoon._phase.ChangeTo(new WaitingOnEye());
                    phantoon.SetHurtAreas(eye: false, body: false, touch: false);
                    phantoon.PlayPart("Eye", "eye_close_and_pick");
                    phantoon._nextIsRain = true;
                    phantoon.StepOwnParts();
                    return phantoon._phase.Current;
                }

                phantoon._swoopAfterWindow = false;
                phantoon._wait = 60;
                phantoon._phase.ChangeTo(new BecomeSolidAndSwoop());
            }

            phantoon.LookAtSamus();
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It turns solid to swoop at Samus.</summary>
    private sealed class BecomeSolidAndSwoop : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            phantoon.LookAtSamus();
            phantoon.BeginSwoop();
            phantoon.ShowWhole(1);
            phantoon.SetHurtAreas(eye: true, body: true, touch: true);
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It swoops, solid, its eye open to harm.</summary>
    private sealed class Swooping : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            phantoon.LookAtSamus();
            phantoon.Swoop(phantoon.Target.Y.Whole - 48);
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._phase.ChangeTo(new FadeOutWhileSwooping());
            phantoon.SetHurtAreas(eye: false, body: false, touch: false);
            phantoon.PlayPart("Eye", "eye_close");
            phantoon.ResumeFade();
            phantoon._roundDamage = 0;
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It fades from sight, its swoop carrying it on, its eye shut.</summary>
    private sealed class FadeOutWhileSwooping : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            phantoon.Swoop(phantoon.Target.Y.Whole - 48);
            if (phantoon.FadeOut(clock))
            {
                phantoon._phase.ChangeTo(new HiddenWait());
                phantoon._wait = 120;
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It is out of sight for a while.</summary>
    private sealed class HiddenWait : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (phantoon.Ends())
                phantoon._phase.ChangeTo(new PickNextAppearance());
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>Chance picks where it next comes into sight.</summary>
    private sealed class PickNextAppearance : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            bool right = phantoon.Random.Draw().Part(0, 1) == 1;
            phantoon._pathPlace = right ? 136 : 399;
            // Only his whole pixels are set: the part of a pixel he had each way stays his.
            phantoon.Position = new PixelPosition(phantoon.Position.X.WithWhole(right ? 208 : 48), phantoon.Position.Y.WithWhole(96));
            phantoon._pathBackward = false;
            phantoon._pathSpeed = Pixels.FromWhole(1);
            phantoon._nextIsRain = false;
            phantoon.SecondRoundSettings(clock);
            phantoon._phase.ChangeTo(new FadeInBeforeFigureEight());
            phantoon.ResumeFade();
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It fades into sight there, to drift again.</summary>
    private sealed class FadeInBeforeFigureEight : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            if (phantoon.FadeIn(clock, phantoon.Values.FadeSteps))
                phantoon._phase.ChangeTo(new FigureEight());
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>A rain of flames hangs over the room, and its eye opens for harm.</summary>
    private sealed class BecomeSolidAfterRain : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            phantoon.ResumeFade();
            phantoon.SetHurtAreas(eye: true, body: true, touch: false);
            phantoon.PlayPart("Eye", "eyeball_centred");
            phantoon._phase.ChangeTo(new FadeInDuringRain());
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It comes into sight beneath the rain, all but at once.</summary>
    private sealed class FadeInDuringRain : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            if (!phantoon.FadeIn(clock, RainFadeSteps))
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon.SetHurtAreas(eye: true, body: true, touch: true);
            phantoon._phase.ChangeTo(new TrackDuringRain());
            phantoon._wait = 90;
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It hangs still in sight beneath the rain, its eye open to harm.</summary>
    private sealed class TrackDuringRain : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._roundDamage = 0;
            if (phantoon._swoopAfterWindow)
            {
                phantoon._swoopAfterWindow = false;
                phantoon._nextIsRain = true;
                phantoon.BeginSwoop();
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }

            phantoon._phase.ChangeTo(new FadeOutDuringRain());
            phantoon.ResumeFade();
            phantoon.SetHurtAreas(eye: false, body: false, touch: false);
            phantoon.PlayPart("Eye", "eye_close");
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It was not hurt, and fades from sight for another rain.</summary>
    private sealed class FadeOutDuringRain : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            if (phantoon.FadeOut(clock))
            {
                phantoon._phase.ChangeTo(new SpawnRain());
                phantoon._wait = RainHidingWaits[phantoon.Random.Draw().Part(0, 3)];
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It is out of sight, and then hangs a rain of flames where chance has it.</summary>
    private sealed class SpawnRain : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            (int place, int x, int y) = phantoon._rainPatterns[phantoon.Random.Draw().Part(0, 3)];
            phantoon._pathPlace = place;
            // Only his whole pixels are set, as where he next appears is: the part of a pixel he had stays his.
            phantoon.Position = new PixelPosition(phantoon.Position.X.WithWhole(x), phantoon.Position.Y.WithWhole(y));
            phantoon._pathBackward = false;
            phantoon._phase.ChangeTo(new BecomeSolidAfterRain());
            phantoon.Rain(x);
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It fades from sight as it drifts on, until its first rain hangs.</summary>
    private sealed class FadeOutBeforeFirstRain : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            phantoon.FadeOut(clock);
            phantoon.StepFigureEight();
            phantoon.StepFlameBursts();
            if (--phantoon._eyeClosedWait > 0)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._swoopAfterWindow = false;
            phantoon._phase.ChangeTo(new BecomeSolidAfterRain());
            // The first rain hangs as if it were in the middle when it is in the left half of the room, and as if at
            // the right otherwise; it stays where its drifting has brought it.
            (_, int rainX, _) = phantoon._rainPatterns[phantoon.Position.X.Whole < Screen / 2 ? 0 : 2];
            phantoon.Rain(rainX);
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>A Super Missile has enraged it, and it fades from sight.</summary>
    private sealed class FadeOutBeforeRage : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            if (phantoon.FadeOut(clock))
            {
                phantoon._phase.ChangeTo(new HiddenBeforeRage());
                phantoon._wait = 120;
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It is out of sight before its rage.</summary>
    private sealed class HiddenBeforeRage : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._phase.ChangeTo(new FadeInForRage());
            // Only his whole pixels are set: the part of a pixel he had stays his.
            phantoon.Position = new PixelPosition(phantoon.Position.X.WithWhole(Screen / 2), phantoon.Position.Y.WithWhole(32));
            phantoon.ResumeFade();
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It fades into sight at the top of the room.</summary>
    private sealed class FadeInForRage : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            if (phantoon.FadeIn(clock, phantoon.Values.FadeSteps))
            {
                phantoon._phase.ChangeTo(new Enraged());
                phantoon._wait = 4;
                phantoon.ResumeFade();
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It throws eight waves of flame from there.</summary>
    private sealed class Enraged : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            // Waves of flame fan out from it, turning one way and then the other.
            bool odd = phantoon._rageWaves % 2 == 1;
            for (int flame = 0; flame < (odd ? 8 : 7); flame++)
            {
                int angle = odd ? Turns.PerTurn / 2 + flame * 16 : 112 - flame * 16;
                ((PhantoonFlame)phantoon.Fire("flame", PixelPosition.FromWhole(phantoon.Position.X.Whole, phantoon.Position.Y.Whole + 32), PixelVelocity.Zero)).Rage(phantoon, angle, odd ? -2 : 2);
            }

            phantoon.Sound(phantoon.Values.RageSound);
            if (++phantoon._rageWaves < 8)
            {
                phantoon._wait = 128;
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }

            phantoon.PlayPart("Eye", "eye_close");
            phantoon._rageWaves = 0;
            phantoon._phase.ChangeTo(new FadeOutAfterRage());
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>Its rage is over, and it fades from sight.</summary>
    private sealed class FadeOutAfterRage : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            if (phantoon.FadeOut(clock))
            {
                phantoon._phase.ChangeTo(new HiddenWait());
                phantoon._wait = 120;
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>Killed in a swoop, it swoops on until it is near the middle of the room.</summary>
    private sealed class FatalSwoop : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            phantoon.LookAtSamus();
            phantoon.Swoop(112);
            if (phantoon.Position.X.Whole is >= 96 and < 160)
                phantoon._phase.ChangeTo(new DyingFades());
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>Dying, it fades from sight and back five times.</summary>
    private sealed class DyingFades : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            bool done = phantoon._fadeCycles % 2 == 1 ? phantoon.FadeIn(clock, phantoon.Values.FadeSteps) : phantoon.FadeOut(clock);
            if (!done)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon.ResumeFade();
            if (++phantoon._fadeCycles < 10)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon.ShowWhole(1);
            phantoon._phase.ChangeTo(new DyingExplosions());
            phantoon._wait = 15;
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It bursts, one explosion after another.</summary>
    private sealed class DyingExplosions : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            (int offsetX, int offsetY, bool big, int next) = DeathExplosions[phantoon._explosion];
            phantoon._wait = next;
            // Each explosion is one of the enemies' shots on the cartridge: it holds one of the room's places while
            // it plays, and is not made with none free.
            string effect = big ? phantoon.Values.BigExplosionEffect : phantoon.Values.SmallExplosionEffect;
            if (effect.Length > 0)
                Compatibility.EnemyEffects.Leave(phantoon.Room, effect, PixelPosition.FromWhole(phantoon.Position.X.Whole + offsetX, phantoon.Position.Y.Whole + offsetY));
            phantoon.Sound(big ? phantoon.Values.BigExplosionSound : phantoon.Values.SmallExplosionSound);
            if (++phantoon._explosion < DeathExplosions.Length)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._explosion = 5;
            if (++phantoon._explosionPasses < 3)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._phase.ChangeTo(new BeginDissolve());
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>Its eye goes, it cries out, and it begins to break up.</summary>
    private sealed class BeginDissolve : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            // An update of its own, as on the cartridge: its parts go, it cries out, and its body begins to break up.
            phantoon._dissolve = 1;
            phantoon._phase.ChangeTo(new Dissolving());

            // Its body wavers as it goes: a longer wave that starts flat and grows a pixel an update.
            (phantoon._waveQuarters, phantoon._waveAsked) = (0, DyingWaveLines);
            phantoon.Whole.ShowInBlocks(phantoon._dissolve);

            // His eye goes; his mouth and tentacles stay, and are drawn out with his body until he is gone, as
            // the cartridge's body layer shows the whole of him.
            phantoon.PartVisual("Eye")?.SetShown(false);
            phantoon.Sound(phantoon.Values.DyingCry);
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It breaks up into larger and larger blocks, wavering.</summary>
    private sealed class Dissolving : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            phantoon._waveQuarters = Math.Min(phantoon._waveQuarters + DyingWaveGrowth, DyingWaveQuarters);

            // The blocks grow a size on each update the clock gives them, and on the one that finds them at their
            // largest its body begins to fade.
            if (clock % DissolveEvery != 0)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            if (phantoon._dissolve < DissolveSizes)
            {
                // Its body is shown in blocks of the size it has reached.
                phantoon._dissolve++;
                phantoon.Whole.ShowInBlocks(phantoon._dissolve);
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }

            phantoon._phase.ChangeTo(new DyingFadeOut());
            phantoon.ResumeFade();
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>What is left of it fades away.</summary>
    private sealed class DyingFadeOut : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            phantoon._waveQuarters = Math.Min(phantoon._waveQuarters + DyingWaveGrowth, DyingWaveQuarters);
            if (phantoon.FadeOut(clock))
                phantoon._phase.ChangeTo(new AlmostDead());
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>What is left of it is put out of the way.</summary>
    private sealed class AlmostDead : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            // An update of its own, on which what is left of it is cleared away and the wait for the power begins.
            // His body is put out of the way as the cartridge puts it, its parts of a pixel kept.
            phantoon.Position = new PixelPosition(phantoon.Position.X.WithWhole(phantoon._clearedPlace.X), phantoon.Position.Y.WithWhole(phantoon._clearedPlace.Y));
            (phantoon._waving, phantoon._waveAsked) = (false, null);
            phantoon.Whole.ShiftRows(null);
            phantoon.Whole.ShowInBlocks(1);
            phantoon._phase.ChangeTo(new Dead());
            phantoon._wait = PowerWaitUpdates;
            phantoon._powerStep = 0;
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>The ship's power comes back, after which it scatters its drops and is gone.</summary>
    private sealed class Dead : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            // The wait runs out on its last update, which is the first the power may take a step on. The power
            // comes back over the room a step on each update the clock gives it: the first moves nothing, each
            // of the next an equal part of the way, the last is shown once more, and on the step after that the
            // room keeps its powered colours and everything else of its going is done.
            if (phantoon._wait > 0 && --phantoon._wait > 0)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            if (clock % PowerStepEvery != 0)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            if (phantoon._powerStep <= phantoon._powerOn.Count + 1)
            {
                int part = Math.Min(phantoon._powerStep, phantoon._powerOn.Count);
                if (part > 0)
                    phantoon.Room.Recolour(PowerSource, phantoon._powerOn[part - 1]);
                phantoon._powerStep++;
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }

            phantoon.DropScattered(phantoon._scatteredDrops, phantoon.Values.DeathDrops, phantoon._dropScatter, PixelPosition.Origin);

            phantoon.AskVictoryMusic();
            phantoon.SetFightDoor(false);
            phantoon.Die();
            return phantoon._phase.Current;
        }
    }

    /// <summary>Counts its wait down by one update, and returns whether that ended it.</summary>
    /// <returns>True on the update the wait ends.</returns>
    protected virtual bool Ends()
    {
        if (_wait <= 0)
            return false;
        return --_wait == 0;
    }

    /// <summary>
    /// Draws the room's door for the fight and puts its cap out of sight, or draws the door as it was and shows the
    /// cap again. The door changes as the room's objects take their turn on this update, not in his own: until then,
    /// through Samus's move and the enemies' shots, the top block of its column is solid and the rest is as it was.
    /// </summary>
    /// <param name="walled">Whether the door is drawn shut for the fight, or as it was.</param>
    protected virtual void SetFightDoor(bool walled)
    {
        bool stands = Room.Terrain.IsPatchApplied(FightDoorPatch);
        if (walled && !stands && !Room.Terrain.IsPatchApplied(_doorHeldPatch))
        {
            Room.Terrain.ApplyPatch(_doorHeldPatch);
            Room.Play(_doorCloses!.FromStart());
        }
        else if (!walled && stands)
        {
            Room.Play(_doorOpens!.FromStart());
        }

        foreach (NodePath path in HiddenInFight)
        {
            (GetNode(path) as CanvasItem
                ?? throw new InvalidOperationException($"Phantoon \"{Name}\" is to hide \"{path}\" while it fights, which is nothing that is drawn."))
                .Visible = !walled;
        }
    }

    /// <summary>Shuts its eye after it has taken enough; whoever asked sends it off by its way out.</summary>
    protected virtual void CloseAfterDamage()
    {
        _swoopAfterWindow = false;
        _roundDamage = 0;
        SetHurtAreas(eye: false, body: false, touch: false);
        PlayPart("Eye", "eye_close");
        ResumeFade();
    }

    /// <summary>
    /// Begins to track Samus, for a time picked by chance. Its eye opens to harm on its next turn; on the update
    /// between, as on the cartridge, the one pixel at its middle is all of it a shot can meet.
    /// </summary>
    protected virtual void BeginTracking()
    {
        _swoopAfterWindow = false;
        (Centre.Enabled, _turningSolid) = (true, true);
        _wait = VulnerableWindows[Random.Draw().Part(0, 3)];
        _phase.ChangeTo(new EyeTracks());
        PlayPart("Eye", "eyeball_centred");
    }

    /// <summary>Sets up its next round: how long its eye stays shut, and which way round its figure of eight goes.</summary>
    /// <param name="clock">The session's count of updates: on an odd one it goes backward.</param>
    protected virtual void SecondRoundSettings(long clock)
    {
        _wait = 60;
        _eyeClosedWait = EyeClosedWaits[Random.Draw().Part(0, 3)];
        _pathStage = 0;
        if (clock % 2 == 1)
        {
            if (!_pathBackward)
                _pathPlace = (_pathPlace + _path.Count - 1) % _path.Count;
            _pathSpeed = Pixels.Zero;
            _pathBackward = true;
        }
        else
        {
            if (_pathBackward)
                _pathPlace = (_pathPlace + 1) % _path.Count;
            _pathSpeed = Pixels.FromWhole(1);
            _pathBackward = false;
        }
    }

    /// <summary>Moves it one update along its figure of eight: easing in, surging, and settling, over and over.</summary>
    protected virtual void StepFigureEight()
    {
        Pixels slow = Pixels.FromWhole(3).Share(1, 128), fast = Pixels.FromWhole(1).Share(1, 16);
        int sign = _pathBackward ? -1 : 1;
        if (_pathStage == 0)
        {
            _pathSpeed += slow * sign;
            if (_pathSpeed.Whole * sign >= 2)
            {
                _pathSpeed = Pixels.FromWhole(_pathBackward ? 0 : 1);
                _pathStage = 1;
            }
        }
        else if (_pathStage == 1)
        {
            _pathSpeed += fast * sign;
            if (_pathSpeed.Whole * sign >= 7)
            {
                _pathSpeed = Pixels.FromWhole(_pathBackward ? -6 : 7);
                _pathStage = 2;
            }
        }
        else
        {
            _pathSpeed -= fast * sign;
            if (_pathBackward ? _pathSpeed.Whole >= 0 : _pathSpeed.Whole <= 0)
            {
                _pathSpeed = Pixels.FromWhole(_pathBackward ? 0 : 1);
                _pathStage = 0;
            }
        }

        // Only whole places are taken, and only along the way it is going.
        for (int step = _pathBackward ? -_pathSpeed.Whole : _pathSpeed.Whole; step > 0; step--)
        {
            (int x, int y) = _path[_pathPlace];
            if (_pathBackward)
            {
                Position -= PixelOffset.FromWhole(x, y);
                _pathPlace = (_pathPlace + _path.Count - 1) % _path.Count;
            }
            else
            {
                Position += PixelOffset.FromWhole(x, y);
                _pathPlace = (_pathPlace + 1) % _path.Count;
            }
        }
    }

    /// <summary>Moves on the bursts of flames it drops as it drifts: a burst picked by chance, then a long pause.</summary>
    protected virtual void StepFlameBursts()
    {
        if (--_burstWait > 0)
            return;
        if (_burstAt >= 0 && _burstAt < _burst.Length)
        {
            _burstAt++;
            _burstWait = _burstAt < _burst.Length ? _burst[_burstAt] : 180;

            // Its mouth opens afresh for each flame of the burst: the cartridge starts the mouth's list over each
            // time, and it is the list's end that lets the flame fall.
            PlayPart("Mouth", "mouth_spawn_flame", restart: true);
            return;
        }

        _burst = FlameBursts[Random.Draw().Part(0, 2)];
        _burstAt = 0;
        _burstWait = _burst[0];
    }

    /// <summary>Lets eight flames hang in a row across the room, to fall one after another, for it at <paramref name="across"/>.</summary>
    /// <param name="across">How far across the room it is taken to be, in pixels, which says the column that falls first.</param>
    protected virtual void Rain(int across)
    {
        // The row starts one column on from the column it is over, and wraps round.
        int column = (across - 48) / 20 + 1;
        for (int flame = 0; flame < 8; flame++)
        {
            int x = 48 + 20 * ((column + flame) % 9);
            ((PhantoonFlame)Fire("flame", PixelPosition.FromWhole(x, 40), PixelVelocity.Zero)).Rain(8 * (flame + 1));
        }
    }

    /// <summary>Starts a swoop.</summary>
    protected virtual void BeginSwoop()
    {
        Velocity = new PixelVelocity(Pixels.FromWhole(4), Pixels.FromWhole(4));
        _swoopTargetX = 0;
        _swoopTargetReturning = false;
        _phase.ChangeTo(new Swooping());
        _wait = 360;
    }

    /// <summary>Moves it one update of a swoop: pulled back and forth across the room after a spot that sweeps it, and toward a height.</summary>
    /// <param name="targetY">The height in the room it is pulled toward, in pixels.</param>
    protected virtual void Swoop(int targetY)
    {
        if (_swoopTargetReturning)
        {
            _swoopTargetX -= 2;
            if (_swoopTargetX == 0)
                _swoopTargetReturning = false;
        }
        else
        {
            _swoopTargetX += 2;
            if (_swoopTargetX >= 256)
                _swoopTargetReturning = true;
        }

        Pixels across = Velocity.X, down = Velocity.Y;
        if (_swoopTargetX < Position.X.Whole)
        {
            if (across >= Pixels.FromNumber(-2047.0 / 256))
                across -= Pixels.FromNumber(0.125);
        }
        else if (across < Pixels.FromWhole(8))
        {
            across += Pixels.FromNumber(0.125);
        }

        if (targetY < Position.Y.Whole)
        {
            if (down >= Pixels.FromNumber(-1535.0 / 256))
                down -= Pixels.FromNumber(0.25);
        }
        else if (down < Pixels.FromWhole(6))
        {
            down += Pixels.FromNumber(0.25);
        }

        Velocity = new PixelVelocity(across, down);
        Position += new PixelOffset(across, down);
        Position = new PixelPosition(
            Position.X.Whole < -64 ? Position.X.WithWhole(-64) : Position.X.Whole >= 448 ? Position.X.WithWhole(448) : Position.X,
            Position.Y.Whole < 64 ? Position.Y.WithWhole(64) : Position.Y.Whole >= 216 ? Position.Y.WithWhole(216) : Position.Y);
    }

    /// <summary>Turns its eye to Samus: straight across or up and down when she is nearly level or nearly above, and slantwise otherwise.</summary>
    protected virtual void LookAtSamus()
    {
        PixelOffset to = Target - Position;
        int across = to.X.Whole, down = to.Y.Whole;
        string way = Math.Abs(down) < 32 ? (across < 0 ? "left" : "right")
            : Math.Abs(across) < 32 ? (down < 0 ? "up" : "down")
            : $"{(down < 0 ? "up" : "down")}_{(across < 0 ? "left" : "right")}";
        PlayPart("Eye", $"eye_looking_{way}");
    }

    /// <summary>
    /// Lets the fade run again. Its count is not started over: as on the cartridge, his fades share one count that
    /// only a fade running to its end starts over, so a fade broken off leaves the next to go on from where it stopped.
    /// </summary>
    protected virtual void ResumeFade() => _fadeDone = false;

    /// <summary>Takes a step of fading in over <paramref name="steps"/> on the updates it fades on, and returns whether the fade is over.</summary>
    /// <param name="clock">The session's count of updates: a fade moves on the even ones.</param>
    /// <param name="steps">How many steps the whole fade takes.</param>
    /// <returns>True once it is wholly in sight.</returns>
    protected virtual bool FadeIn(long clock, int steps) => Fade(clock, steps, appearing: true);

    /// <summary>Takes a step of fading out on the updates it fades on, and returns whether the fade is over.</summary>
    /// <param name="clock">The session's count of updates: a fade moves on the even ones.</param>
    /// <returns>True once it is wholly out of sight.</returns>
    protected virtual bool FadeOut(long clock) => Fade(clock, Values.FadeSteps, appearing: false);

    /// <summary>
    /// Takes a step of a fade. A fade's count runs from nothing to one past its length, the first step moving nothing
    /// and the last reaching its end, and the step after finishes it and starts the count over. A fade that goes on
    /// from a count left by one broken off starts from how solid he is and gets there over the steps it has left.
    /// </summary>
    /// <param name="clock">The session's count of updates: a fade moves on the even ones.</param>
    /// <param name="steps">How many steps the whole fade takes.</param>
    /// <param name="appearing">Whether he fades into sight, or from it.</param>
    /// <returns>Whether the fade is over, as it stays until it is let run again.</returns>
    protected virtual bool Fade(long clock, int steps, bool appearing)
    {
        if (_fadeDone)
            return true;
        if (clock % 2 != 0)
            return false;
        if (_fade > steps + 1)
        {
            // He is left as the fade he was showing ran to, which a fade begun past its end never showed.
            if (_shownFade is { } ended)
                SetVisible(ended.Appearing ? 1 : 0);
            (_fade, _fadeDone, _shownFade) = (0, true, null);
            return true;
        }

        // A fade the other way starts from how solid he is; one the same way goes on as it was.
        if (_shownFade is not { } running || running.Appearing != appearing)
            _shownFade = running = (appearing, new VisualFade(Whole.Solid, appearing ? 1 : 0, Math.Max(_fade, 1), steps));
        SetVisible(running.Fade.LevelAt(_fade));
        _fade++;
        return false;
    }

    /// <summary>Shows him as solid as <paramref name="alpha"/> at once; a fade after it starts from there.</summary>
    /// <param name="alpha">How solid, from 0 unseen to 1.</param>
    [ModName("show_whole_faded")]
    protected virtual void ShowWhole(float alpha)
    {
        _shownFade = null;
        SetVisible(alpha);
    }

    /// <summary>The group its visuals are drawn in as one picture.</summary>
    private const string PartsGroup = "Parts";

    /// <summary>The visual of the part named <paramref name="part"/>, if its scene has one: its parts are drawn in a group.</summary>
    protected override ActorVisual? PartVisual(string part) => GetNodeOrNull<ActorVisual>($"{PartsGroup}/{part}");

    /// <summary>Each part takes the colours of the health he has left, as his body does.</summary>
    protected override void ShowPartOn(ActorVisual visual, string part, TimelineStep step) => visual.Show(step with { Picture = Coloured(step.Picture) });

    /// <summary>
    /// Shows it as solid as <paramref name="alpha"/>, parts and all: the opacity is of the whole picture its parts
    /// make together, so its eye covers its body where it lies over it, as on the cartridge.
    /// </summary>
    /// <param name="alpha">How solid it is, from 0, not seen, to 1, wholly solid.</param>
    protected virtual void SetVisible(float alpha) => Whole.ShowSolid(alpha);

    /// <summary>Says which of it shots can land on, and whether its touch hurts.</summary>
    /// <param name="eye">Whether its eye is there to be met.</param>
    /// <param name="body">Whether its body and tentacles are.</param>
    /// <param name="touch">Whether what is there hurts Samus as she touches it.</param>
    protected virtual void SetHurtAreas(bool eye, bool body, bool touch)
    {
        foreach (Collider collider in Engine.World.EntityNode.CollidersOf(this))
        {
            if (collider == Centre)
                continue;

            // Each part of it is there to be shot when that part is, and hurts by touch only when its touch does.
            bool there = collider.Name.ToString().StartsWith("Eye", StringComparison.Ordinal) ? eye : body;
            collider.Enabled = there && !_dying && (collider.Role != ColliderRole.Hitbox || touch);
        }
    }

    /// <summary>
    /// Moves its parts' timelines on, and acts on their cues. Each part shows the step of the timeline that was moved
    /// on, as soon as its cues are done: one a cue began on another timeline shows that one from its next step.
    /// </summary>
    protected virtual void StepOwnParts()
    {
        foreach (string part in PartsPlaying.ToList())
        {
            if (AdvancePart(part) is { } step)
                ShowPart(part, step);
        }
    }

    /// <summary>Acts on a cue of one of its parts.</summary>
    protected override void OnPartCue(string part, string cue)
    {
        switch (cue)
        {
            case "begin_tracking":
                BeginTracking();
                break;
            case "pick_pattern":
                SecondRoundSettings(Room.Clock.Updates);
                _phase.ChangeTo(_nextIsRain ? new FadeOutBeforeFirstRain() : new FigureEight());
                if (_nextIsRain)
                    ResumeFade();
                break;
            case "flame":
                // A flame with no place free in the room is not made, and does not fall; it is heard all the same.
                var falling = (PhantoonFlame)Fire("flame", PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole + 32), PixelVelocity.Zero);
                if (falling.GetParent() == Room)
                    falling.Fall();
                Sound(Values.FlameSound);
                break;
            case "appear_sound":
                Sound(_appearSounds[_appearances++ % _appearSounds.Count]);
                break;
            default:
                throw new InvalidOperationException($"Phantoon's part \"{part}\" gives the cue \"{cue}\", which it does not know.");
        }
    }
}
