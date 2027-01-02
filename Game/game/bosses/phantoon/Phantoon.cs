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
public partial class Phantoon : Boss, Rooms.IShownAtRest, IFliesIntoRage
{
    /// <inheritdoc/>
    public override PhantoonValues Values => (PhantoonValues)base.Values;

    /// <inheritdoc/>
    protected override PhantoonValues NewValues() => new();

    /// <summary>
    /// What draws the room's door for the fight and as it was again. It is told "close" once his first flames are all
    /// lit, and holds the top block of the door's column solid at once and draws the door shut as the room's objects
    /// take their turn, unless that is done or begun already; and "open" as what is left of him is cleared away, and
    /// draws the door as it was at that turn, if it is drawn shut. It puts the door's cap out of sight on "close" too,
    /// in whose place the door is drawn shut, and shows it again on "open": the cap still stands there through the
    /// fight, sealed, and is what stops Samus and her shots.
    /// </summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldOfDoor { get; set; } = [];

    /// <summary>
    /// What changes its room for it. Once it is gone it is told "power_" and a step's number, counted from none, as the
    /// ship's power comes back over the room a step at a time: the room's own pictures are shown in that step's colours.
    /// </summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldOfRoom { get; set; } = [];

    /// <summary>How wide its room is, in pixels: a single screen.</summary>
    private const int Screen = 256;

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

    /// <summary>How many waves of flame its rage has thrown.</summary>
    private int _rageWaves;

    /// <summary>Whether its opening ring of flames has been told to close in on it.</summary>
    public virtual bool StartingFlamesClose => _phase.Current is StartingFlamesOrbit;

    /// <summary>The middle of the circles its flames turn in.</summary>
    public virtual PixelPosition FlameCentre => PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole + Values.FlameCentreDown);

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _waveLines = Values.AppearingWaveLines;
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
        _powerWords = [.. Enumerable.Range(0, Values.PowerOn.Count).Select(step => $"power_{step}")];
        if (_powerOn.Count == 0)
            throw new InvalidDataException("Phantoon must be given at least one step of the ship's power coming back.");
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        _wait = Values.FirstFlameWait;
        Play("body");
        PlayPart("Eye", "eye_close");
        PlayPart("Mouth", "mouth_idle");
        PlayPart("Tentacles", "tentacles");
        ShowWhole(0);
        SetHurtAreas(eye: false, body: false, touch: false);
        (Centre.Enabled, _turningSolid) = (false, false);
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

    /// <summary>Counts its wait down by one update, and returns whether that ended it.</summary>
    /// <returns>True on the update the wait ends.</returns>
    protected virtual bool Ends()
    {
        if (_wait <= 0)
            return false;
        return --_wait == 0;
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
                var falling = (PhantoonFlame)Fire("flame", PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole + Values.MouthDown), PixelVelocity.Zero);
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
