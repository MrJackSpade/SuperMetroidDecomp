using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;
namespace SuperMetroid.Core.Frontend.CeresCinematics;

/// <summary>One Ceres cinematic actor's motion, animation, colouring and starting speed; where it starts is extracted (#1615).</summary>
/// <param name="Animation">What the actor plays for as long as its scene keeps it.</param>
/// <param name="Colouring">Which of the cinematics' colourings its pictures are drawn in.</param>
/// <param name="InitialVelocity">The speed a rush starts at, in pixels an update, below zero toward the top-left; only the opening stars rush.</param>
/// <param name="HorizontalDelta">Pixels it drifts each update, right positive.</param>
/// <param name="DriftsRoundLoop">Whether it comes round the scenes' drift loop, rather than drifting away for good.</param>
internal readonly partial record struct CeresFlightActorDefinition(
    CeresAnimation Animation,
    CeresSpriteColouring Colouring,
    SignedEightEight InitialVelocity,
    SignedSixteenSixteen HorizontalDelta,
    bool DriftsRoundLoop);
