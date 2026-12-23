using Engine.Looks;
using Engine.Mods;

namespace Game.Effects;

/// <summary>
/// The dust falling from one of the pictures of an enemy crumbling to dust (<see cref="DustCrumble"/>), as the look that takes
/// its place (#5311) sees it: the piece it falls from, and nothing to change.
/// </summary>
/// <param name="piece">The picture of the game's crumbling it falls from, which is gone once the crumbling is.</param>
/// <param name="x">How far across the room the middle of the foot of what is drawn of the picture is.</param>
/// <param name="y">How far down the room the picture's foot is.</param>
/// <param name="wide">How far either side of its middle the dust falls from.</param>
/// <param name="rows">How many rows of pixels the picture has.</param>
/// <param name="from">The update of the look clock the picture begins to crumble on (<see cref="Engine.Core.GameSession.PlayedUpdates"/>).</param>
[ModKind("seen_crumble_dust", ForLooks = true)]
public sealed partial class SeenCrumbleDust(Godot.Node2D piece, double x, double y, double wide, int rows, long from) : IViewOf
{
    /// <summary>The piece, once asked for.</summary>
    private CrumblePiece? _piece;

    /// <inheritdoc/>
    public Godot.GodotObject Seen => piece;

    /// <summary>
    /// The picture it falls from, as it comes apart: where the foot of what is drawn of it is, how far either side its dust falls
    /// from, and until when it crumbles, worked out the first time it is asked.
    /// </summary>
    [ForMods]
    private CrumblePiece Piece => _piece ??= new(x, y, wide, DustCrumble.EndOf(rows, from));
}

/// <summary>One of the pictures of an enemy crumbling to dust (<see cref="DustCrumble"/>), as it comes apart, as a look of its dust sees it (<see cref="SeenCrumbleDust"/>).</summary>
/// <param name="X">How far across the room the middle of the foot of what is drawn of it is.</param>
/// <param name="Y">How far down the room its foot is: four fifths of the way down the picture, where its dust falls from.</param>
/// <param name="Wide">How far either side of its middle its dust falls from: a share of the picture's width.</param>
/// <param name="Ends">The update of the look clock on which the last of it comes apart; it crumbles on every update before it.</param>
[ModRecord("crumble_piece")]
public sealed record CrumblePiece(double X, double Y, double Wide, long Ends);
