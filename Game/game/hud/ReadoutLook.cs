using Engine.Ui;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Game.Data;
using Godot;

namespace Game;

/// <summary>What the weapon readout and the energy display are drawn with, as their data file gives it (<see cref="WeaponReadoutData"/>).</summary>
public sealed class ReadoutLook
{
    /// <summary>Their data file.</summary>
    public const string DataFile = "hud/readout.json";

    /// <summary>The game's content the pictures the data names are loaded from.</summary>
    private readonly ContentLibrary _content;

    /// <summary>A look of data already read and found to hold the glow maps of its ten figures.</summary>
    /// <param name="data">The pictures, letterings, places and colours it names.</param>
    /// <param name="content">The game's content those pictures and letterings are loaded from, any mods laid over it.</param>
    private ReadoutLook(WeaponReadoutData data, ContentLibrary content)
    {
        (Data, _content) = (data, content);
        (Figures, FiguresDark) = (LetterFont.Read(content, data.FigureLetters), LetterFont.Read(content, data.FigureLettersDark));
        (Auto, AutoDark) = (LetterFont.Read(content, data.Auto), LetterFont.Read(content, data.AutoDark));
    }

    /// <summary>The values of the data file.</summary>
    public WeaponReadoutData Data { get; }

    /// <summary>The lettering of the figures, each as wide as its cell.</summary>
    public LetterFont Figures { get; }

    /// <summary>The lettering of the dark edge under the figures.</summary>
    public LetterFont FiguresDark { get; }

    /// <summary>The lettering of AUTO.</summary>
    public LetterFont Auto { get; }

    /// <summary>The lettering of the dark edge under AUTO.</summary>
    public LetterFont AutoDark { get; }

    /// <summary>Reads the look <paramref name="content"/> holds.</summary>
    /// <param name="content">The game's content <see cref="DataFile"/> is read from, any mods laid over it; one whose file lists the glow maps of other than ten figures is an error.</param>
    public static ReadoutLook Read(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        WeaponReadoutData data = content.Data<WeaponReadoutData>(DataFile);
        foreach (List<string> glows in new[] { data.FigureGlows, data.FigureGlowsLarge })
        {
            if (glows.Count != 10)
                throw new ContentException(DataFile, $"lists the glow maps of {glows.Count} figures, where there are ten.");
        }

        return new ReadoutLook(data, content);
    }

    /// <summary>A picture of it, by its path.</summary>
    /// <param name="path">Where the picture lies in the assets tree, as the data names it.</param>
    public Texture2D Picture(string path) => _content.LoadTexture(path);

    /// <summary>The glow map of a picture of it, by the picture's path, for the picture drawn <paramref name="scale"/> times its size; none for a picture with none (#5157).</summary>
    /// <param name="path">Where the picture itself lies in the assets tree, beside which its glow maps do.</param>
    /// <param name="scale">How many times its size it is drawn, each size having a map of its own.</param>
    public Texture2D? GlowOf(string path, int scale) => _content.LoadMapOf(path, scale == 1 ? "glow" : $"glow_{scale}");

    /// <summary>The glow map of one of its figures, for the figure written <paramref name="scale"/> times its size.</summary>
    /// <param name="figure">The number it shows, 0 to 9.</param>
    /// <param name="scale">1, or 2 with WEAPON LARGE.</param>
    public Texture2D FigureGlow(int figure, int scale) => Picture((scale == 1 ? Data.FigureGlows : Data.FigureGlowsLarge)[figure]);

    /// <summary>The colour of the bar and the dot of <paramref name="item"/>; empty for her beam, whose colour is that of the first beam whose ability she has, as <paramref name="can"/> says.</summary>
    /// <param name="item">What it is of, by its name in her inventory; one the data does not know is an error.</param>
    /// <param name="can">Asked whether she has an ability, by its name; only her beam asks.</param>
    public Color ColourOf(string item, Func<string, bool> can) => new(item.Length == 0 ? BeamOf(can).Colour : Of(item).Colour);

    /// <summary>The picture of <paramref name="item"/>, lit or not; empty for her beam, which shows the first of its pictures whose ability she has, as <paramref name="can"/> says.</summary>
    /// <param name="item">What it is of, by its name in her inventory; one the data does not know is an error.</param>
    /// <param name="lit">Whether it is the brighter picture, shown as it is chosen and while it is in use.</param>
    /// <param name="can">Asked whether she has an ability, by its name; only her beam asks.</param>
    public Texture2D PictureOf(string item, bool lit, Func<string, bool> can) => Picture(PathOf(item, lit, can));

    /// <summary>The path of the picture of <paramref name="item"/> (<see cref="PictureOf"/>).</summary>
    /// <param name="item">What it is of, by its name in her inventory; empty for her beam.</param>
    /// <param name="lit">Whether it is the brighter picture, shown as it is chosen and while it is in use.</param>
    /// <param name="can">Asked whether she has an ability, by its name; only her beam asks.</param>
    public string PathOf(string item, bool lit, Func<string, bool> can)
    {
        if (item.Length > 0)
            return lit ? Of(item).LitPicture : Of(item).Picture;
        ReadoutBeamData beam = BeamOf(can);
        return lit ? beam.LitPicture : beam.Picture;
    }

    /// <summary>How the meter of <paramref name="item"/> shows it in use; none for an item whose meter shows nothing of its use.</summary>
    /// <param name="item">What is in use, by its name in her inventory; not her beam, whose meter is its charge.</param>
    public ReadoutMeterData? MeterOf(string item) => Of(item).Meter;

    /// <summary>How her beam is shown: as the first of the data's beams that asks for no ability or for one she has.</summary>
    /// <param name="can">Asked whether she has an ability, by its name, for each beam in the data's order.</param>
    private ReadoutBeamData BeamOf(Func<string, bool> can)
    {
        ArgumentNullException.ThrowIfNull(can);
        return Data.Beams.Find(beam => beam.Ability.Length == 0 || can(beam.Ability))
            ?? throw new ContentException(DataFile, "has no beam for one with none of its abilities.");
    }

    /// <summary>How the data shows an item: its pictures, its colour and its meter.</summary>
    /// <param name="item">Which, by its name in her inventory; one the data says nothing of is an error.</param>
    private ReadoutItemData Of(string item) =>
        Data.Items.TryGetValue(item, out ReadoutItemData? shown) ? shown : throw new ContentException(DataFile, $"does not say how \"{item}\" is shown.");
}
