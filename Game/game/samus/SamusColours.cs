using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Engine.Ui;

namespace Game;

/// <summary>
/// Samus's colours: the colouring her suit shows now, the colouring her beams show with what is laid over it, and
/// every colouring and glow her data gives her. Her pictures
/// are one set, in their sheet's own colours; each colouring, her suits' own among them, is a change of those colours
/// shown where she is drawn. Which colouring her suit shows is chosen by her, once an update, from what she is doing.
/// The colourings and the laying of them are the engine's (<see cref="Colourings"/>, <see cref="ColourLayers"/>); what
/// is hers is which layers there are and what her data names for each.
/// </summary>
/// <remarks>
/// <code>
/// {
///   "starting": "suit_starting_0",
///   "suits": { "power": "suit_power_0", "varia": "suit_varia_0", "gravity": "suit_gravity_0" },
///   "hurt": "hurt_hurt_0",
///   "drain_flash": { "power": "speed_booster_power_3" },
///   "glows": { "stored_shine_power": { "steps": [ { "shade": "stored_shine_power_0", "updates": 1 } ], "loops_from": 0 } },
///   "shades": { "suit_power_0": { "samus/body": { "5a5a00": "734200" } } }
/// }
/// </code>
/// "shades" names every colouring and lists, for the pictures of each place, the colours it changes, as any change of
/// colours is written (<see cref="ColourChange"/>). "glows" names every glow (<see cref="SamusGlow"/>). "starting" is
/// the colouring she is in before any is set, "suits" the colouring of each suit, "hurt" that of a hurt's flash, and
/// "drain_flash" the colouring she flashes in each suit while something drains her. "starting_beams" is the
/// colouring her beams' colours are in before any is set, and "beams" that of each set of beams she can have
/// switched on, named for them: "power", "wave", "spazer_ice_wave". Her pictures draw some of their colours from
/// her beams', so a colouring of the beams shows on her too, over her suit's; and a colouring laid over the beams'
/// shows over that, each effect's last colouring in the order they were laid. "death" lists the colourings of her
/// death, step by step: her suit's in each suit ("suits"), those of her body without the suit ("suitless"), which
/// show over everything else once one is shown, and those her beams' colours whiten through ("whiteout").
/// </remarks>
public sealed class SamusColours
{
    /// <summary>The name her colours are asked under on what shows her.</summary>
    private const string Source = "samus";

    /// <summary>The path of the data file they were read from, which an error in it is reported against.</summary>
    private readonly string _file;

    /// <summary>Her layers, from the lowest: her suit's colouring, her beams' over it, what is laid over her beams', and her body's without the suit over all.</summary>
    private const string SuitLayer = "suit", BeamsLayer = "beams", OverBeamsLayer = "over_beams", SuitlessLayer = "suitless";

    /// <summary>Every colouring, by name.</summary>
    private readonly Colourings _shades;

    /// <summary>What she shows of them, layer by layer.</summary>
    private readonly ColourLayers _layers;

    /// <summary>Every glow, by name.</summary>
    private readonly Dictionary<string, SamusGlow> _glows = new(StringComparer.Ordinal);

    /// <summary>The colouring of each suit, by the suit: "power", "varia" and "gravity".</summary>
    private readonly Dictionary<string, string> _suits = new(StringComparer.Ordinal);

    /// <summary>The bright colouring she flashes in while something drains her, by the suit.</summary>
    private readonly Dictionary<string, string> _drainFlash = new(StringComparer.Ordinal);

    /// <summary>The colouring of each set of beams she can have switched on, by the set's name.</summary>
    private readonly Dictionary<string, string> _beams = new(StringComparer.Ordinal);

    /// <summary>The colourings her suit goes through in her death, by the suit, step by step.</summary>
    private readonly Dictionary<string, string[]> _deathSuits = new(StringComparer.Ordinal);

    /// <summary>The colourings her body without the suit goes through in her death, step by step.</summary>
    private readonly string[] _deathSuitless;

    /// <summary>The colourings her beams' colours whiten through in her death, step by step.</summary>
    private readonly string[] _deathWhiteout;

    /// <summary>Her colours as the data writes them, every colouring anything names found among those it gives, in the starting ones.</summary>
    /// <param name="data">What the file holds.</param>
    /// <param name="file">The file's path, for errors.</param>
    private SamusColours(SamusColoursData data, string file)
    {
        _file = file;
        _shades = new Colourings(data.Shades, file);
        _layers = new ColourLayers(_shades, Source, SuitLayer, BeamsLayer, OverBeamsLayer, SuitlessLayer);
        foreach ((string name, SamusGlowData glow) in data.Glows)
        {
            SamusGlow read = SamusGlow.From(glow);
            foreach (ColouringStep step in read.Steps.Concat(read.PastEnd))
                Known(step.Colouring);
            _glows[name] = read;
        }

        foreach ((string suit, string shade) in data.Suits)
            _suits[suit] = Known(shade);
        foreach ((string suit, string shade) in data.DrainFlash)
            _drainFlash[suit] = Known(shade);
        foreach ((string beams, string shade) in data.Beams)
            _beams[beams] = Known(shade);
        SamusDeathColoursData death = data.Death;
        foreach ((string suit, List<string> steps) in death.Suits)
            _deathSuits[suit] = [.. steps.Select(Known)];
        _deathSuitless = [.. death.Suitless.Select(Known)];
        _deathWhiteout = [.. death.Whiteout.Select(Known)];
        Hurt = Known(data.Hurt);
        _layers.Show(SuitLayer, data.Starting);
        _layers.Show(BeamsLayer, data.StartingBeams);
    }

    /// <summary>Reads her colours from their data file, <paramref name="path"/>.</summary>
    /// <param name="content">Where the file is read from.</param>
    /// <param name="path">The file's path in the assets.</param>
    /// <exception cref="ContentException">The file cannot be read, or names a colouring it does not give.</exception>
    public static SamusColours Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        SamusColoursData data = content.Data<SamusColoursData>(path);
        return ContentLibrary.Made(path, () => new SamusColours(data, path));
    }

    /// <summary>The colouring her suit shows now, by name.</summary>
    public string Suit => _layers.Shown(SuitLayer) ?? throw new InvalidOperationException("Her suit shows no colouring.");

    /// <summary>The colouring her beams show now, by name.</summary>
    public string Beams => _layers.Shown(BeamsLayer) ?? throw new InvalidOperationException("Her beams show no colouring.");

    /// <summary>The colouring of a hurt's flash.</summary>
    public string Hurt { get; }

    /// <summary>The colouring of the beams named for those switched on: "power" for none, else "spazer", "plasma", "ice" and "wave" in that order with strokes between.</summary>
    /// <param name="beams">The set's name, as <see cref="Samus.BeamsSwitchedOn"/> gives it; one the data has not throws.</param>
    public string BeamsOf(string beams) => _beams.TryGetValue(beams, out string? shade)
        ? shade
        : throw new ContentException(_file, $"gives no colouring for the beams \"{beams}\"");

    /// <summary>Shows <paramref name="shade"/> as her beams' colours, in place of the colouring they showed and of whatever was laid over it.</summary>
    /// <param name="shade">The colouring's name; one the data has not throws.</param>
    public void ShowBeams(string shade)
    {
        _layers.Show(BeamsLayer, shade);
        _layers.Show(OverBeamsLayer, null);
    }

    /// <summary>Lays <paramref name="shade"/> over her beams' colours, in place of an earlier colouring of the same effect.</summary>
    /// <param name="shade">The colouring's name: its effect's, a stroke, and which step of the effect it is.</param>
    public void LayOverBeams(string shade)
    {
        _layers.Lay(OverBeamsLayer, EffectOf(Known(shade)), shade);
    }

    /// <summary>The effect a colouring is a step of: its name without the step's number at its end.</summary>
    /// <param name="shade">The colouring's name, "crystal_flash_body_2" say.</param>
    private static string EffectOf(string shade) => shade[..shade.LastIndexOf('_')];

    /// <summary>The colouring of the suit named: "power", "varia" or "gravity".</summary>
    /// <param name="suit">The suit, as <see cref="Samus.SuitWorn"/> gives it; one the data has not throws.</param>
    public string SuitOf(string suit) => _suits.TryGetValue(suit, out string? shade)
        ? shade
        : throw new ContentException(_file, $"gives no colouring for the suit \"{suit}\"");

    /// <summary>The colouring she flashes while something drains her, in the suit named.</summary>
    /// <param name="suit">"power", "varia" or "gravity"; one the data gives no flash throws.</param>
    public string DrainFlashOf(string suit) => _drainFlash.TryGetValue(suit, out string? shade)
        ? shade
        : throw new ContentException(_file, $"gives no colouring of a drain's flash for the suit \"{suit}\"");

    /// <summary>The glow of the name given.</summary>
    /// <param name="name">The glow's name in the data, with the suit's after it where it has one for each; one it has not throws.</param>
    public SamusGlow Glow(string name) => _glows.TryGetValue(name, out SamusGlow? glow)
        ? glow
        : throw new ContentException(_file, $"has no glow named \"{name}\"");

    /// <summary>The colouring her suit shows at a step of her death, in the suit named.</summary>
    /// <param name="suit">"power", "varia" or "gravity".</param>
    /// <param name="step">Which step, from 0; one past the last throws.</param>
    public string DeathSuitOf(string suit, int step) => _deathSuits.TryGetValue(suit, out string[]? steps)
        ? StepOf(steps, step, $"her death's colours in the {suit} suit")
        : throw new ContentException(_file, $"gives no colourings of her death for the suit \"{suit}\"");

    /// <summary>The colouring her body without the suit shows at a step of her death.</summary>
    /// <param name="step">Which step, from 0, the same as her suit's; one past the last throws.</param>
    public string DeathSuitlessAt(int step) => StepOf(_deathSuitless, step, "her death's colours without the suit");

    /// <summary>The colouring her beams' colours show at a step of her death's whiteout.</summary>
    /// <param name="step">Which step of the whiteout, from 0; one past the last throws.</param>
    public string DeathWhiteoutAt(int step) => StepOf(_deathWhiteout, step, "her death's whiteout");

    /// <summary>One of a list of colourings, or an error naming the list and the step it has not.</summary>
    /// <param name="steps">The colourings' names, in order.</param>
    /// <param name="step">Which of them, from 0.</param>
    /// <param name="what">What the list is of, for the error.</param>
    private string StepOf(string[] steps, int step, string what) => step >= 0 && step < steps.Length
        ? steps[step]
        : throw new ContentException(_file, $"has no step {step} of {what}");

    /// <summary>Shows <paramref name="shade"/> as the colours of her body without the suit, over everything else she shows.</summary>
    /// <param name="shade">The colouring's name; it stays until another takes its place.</param>
    public void ShowSuitless(string shade)
    {
        _layers.Show(SuitlessLayer, shade);
    }

    /// <summary>Shows <paramref name="shade"/> as her suit's colours, in place of the colouring it showed.</summary>
    /// <param name="shade">The colouring's name, a glow's or a flash's as well as a suit's own.</param>
    public void ShowSuit(string shade)
    {
        _layers.Show(SuitLayer, shade);
    }

    /// <summary>
    /// Shows her colours on <paramref name="visual"/>: the colours her colouring changes in the pictures of the places
    /// the visual is showing a picture from. It asks anew only when her colouring or those places have changed.
    /// </summary>
    /// <param name="visual">A visual that lasts as she does: her own picture's, her flare's or her grapple beam's.</param>
    public void ShowOn(ActorVisual visual)
    {
        _layers.ShowOn(visual);
    }

    /// <summary>
    /// Shows her colours, as they stand, on something of hers that is made and gone again, as a shot is as it is
    /// fired: the colours her colouring changes in the pictures of the places it shows a picture from. It is not
    /// kept track of; a shot in flight is shown them again as they change (<see cref="ShowOnShots"/>).
    /// </summary>
    /// <param name="thing">The shot, or what a shot left; one whose pictures she changes nothing of is let be.</param>
    public void ShowOnNew(Engine.Ui.IRecoloured thing)
    {
        _layers.ShowOnNew(thing);
    }

    /// <summary>
    /// Shows her colours, as they stand, on something that is not hers and that the cartridge draws in her beams' colours for
    /// a while, as a Bang's core is while it grows; or takes them back from it. It is not kept track of: it is shown them
    /// again for as long as it is to have them.
    /// </summary>
    /// <param name="thing">What draws the picture, of a place her colourings have colours for.</param>
    /// <param name="shown">Whether it is shown them; otherwise they are taken back.</param>
    public void ShowOnAnother(Engine.Ui.IRecoloured thing, bool shown)
    {
        ArgumentNullException.ThrowIfNull(thing);
        if (shown)
            _layers.ShowOnNew(thing);
        else
            thing.Recolour(Source, []);
    }

    /// <summary>
    /// Shows the colouring <paramref name="shade"/> alone on <paramref name="thing"/>, which is not her: the colours it
    /// changes in the pictures of the places the thing shows a picture from, as the pause screen shows her wireframe
    /// in her suit's colours.
    /// </summary>
    /// <param name="shade">The colouring's name, whatever she shows herself.</param>
    /// <param name="thing">What draws the picture.</param>
    public void ShowColouringOn(string shade, Engine.Ui.IRecoloured thing)
    {
        _layers.ShowAloneOn(shade, thing);
    }

    /// <summary>
    /// Shows her colours on her shots in flight, as the cartridge's shots take her beams' colours as they change
    /// while they fly (the hyper beam's cycle): on each of them once her colouring has changed since they were last
    /// shown it. A shot is shown her colours as it is fired too (<see cref="ShowOnNew"/>).
    /// </summary>
    /// <param name="shots">Every shot of hers in flight, gone through only where her colouring has changed.</param>
    public void ShowOnShots(IEnumerable<Engine.Ui.IRecoloured> shots)
    {
        _layers.ShowOnThose(shots);
    }

    /// <summary>
    /// The colour a colouring gives her, as a light of hers takes it: the mean of the colours it gives her, at full
    /// brightness (the speed booster's blue, the pseudo screw attack's yellow); null for a colouring that changes none of
    /// her colours (a pulse's step that shows her suit as it is).
    /// </summary>
    /// <param name="shade">The colouring's name, shown or not.</param>
    public Godot.Color? Tint(string shade) => _shades.Tint(shade);

    /// <summary>The name of a colouring her data has, or an error naming one it has not.</summary>
    /// <param name="shade">The name looked for, given back where it is found.</param>
    private string Known(string shade) => _shades.Known(shade);
}
