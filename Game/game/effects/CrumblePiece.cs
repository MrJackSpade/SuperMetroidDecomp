using Engine.Looks;
using Engine.Mods;

namespace Game.Effects;

/// <summary>One of the pictures of an enemy crumbling to dust (<see cref="DustCrumble"/>), as it comes apart, as a look of its dust sees it (<see cref="SeenCrumbleDust"/>).</summary>
/// <param name="X">How far across the room the middle of the foot of what is drawn of it is.</param>
/// <param name="Y">How far down the room its foot is: four fifths of the way down the picture, where its dust falls from.</param>
/// <param name="Wide">How far either side of its middle its dust falls from: a share of the picture's width.</param>
/// <param name="Ends">The update of the look clock on which the last of it comes apart; it crumbles on every update before it.</param>
[ModRecord("crumble_piece")]
public sealed record CrumblePiece(double X, double Y, double Wide, long Ends);
