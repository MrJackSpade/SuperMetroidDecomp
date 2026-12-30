using Engine.Content;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The word REBIRTH under the title's logo: the project's own lettering, not the cartridge's, drawn in the logo's own
/// colours so that the logo's steps of colours fade it as they fade the logo. It answers for the logo's picture, which
/// is how a change of colours written for the logo is shown on it.
/// </summary>
public sealed partial class RebirthLettering : Sprite2D, IRecoloured
{
    /// <summary>The lettering's picture in the assets tree, in the colours the logo's picture has them: the project's own art.</summary>
    private const string Lettering = "menus/rebirth.png";

    /// <summary>Where its top-left corner lies from the logo's: it overlaps the foot of METROID's depth, drawn over it.</summary>
    public static readonly Vector2I FromLogo = new(20, 59);

    /// <summary>The path of the logo's picture, which a change of colours written for it is known by.</summary>
    private string _logoPicture = "";

    /// <summary>What shows the changes of colours on the lettering; null until the first.</summary>
    private Recolouring? _recolouring;

    /// <summary>The lettering for the logo whose picture is <paramref name="logoPicture"/>, its top-left corner at <paramref name="logoCorner"/>; unseen until its turn.</summary>
    /// <param name="content">Where the lettering's picture is read from.</param>
    /// <param name="logoPicture">Where that picture lies in the assets tree.</param>
    /// <param name="logoCorner">In the pixels of what both are added to.</param>
    public static RebirthLettering Of(ContentLibrary content, string logoPicture, Vector2I logoCorner)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrEmpty(logoPicture);
        return new RebirthLettering
        {
            _logoPicture = logoPicture,
            Name = "Rebirth",
            Texture = content.LoadPicture(Lettering),
            Centered = false,
            Position = logoCorner + FromLogo,
            Visible = false,
        };
    }

    /// <inheritdoc/>
    public void Recolour(string source, IReadOnlyList<ColourSwap> swaps) => (_recolouring ??= new Recolouring(this)).Recolour(source, swaps);

    /// <inheritdoc/>
    public bool ShowsPicturesIn(string place) => Recolouring.LiesIn(_logoPicture, place);
}
