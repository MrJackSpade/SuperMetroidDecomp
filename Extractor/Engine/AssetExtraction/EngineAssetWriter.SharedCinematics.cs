using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.CeresCinematics;
using SuperMetroid.Core.Frontend.Intro;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The pictures several of the cinematics show: each is written once, in a folder that is no one scene's, by the scene
/// that is written first, the opening (<see cref="WriteIntro"/>), and the scenes written after it are given its name.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The folder of the pictures several of the cinematics show.</summary>
    private const string SharedCinematicsFolder = "cinematics/shared";

    /// <summary>The gunship in flight, seen from the front and from the rear, as the opening is written (<see cref="WriteIntro"/>); null before.</summary>
    private (string Front, string Rear)? _gunshipInFlight;

    /// <summary>
    /// The pictures of the gunship in flight that the opening wrote, by their paths in the tree: from the front, as Ceres's
    /// blast shows her too, and from the rear, as the flight down to Zebes does (#5568).
    /// </summary>
    /// <exception cref="InvalidOperationException">The opening is not written yet.</exception>
    private (string Front, string Rear) GunshipInFlightTheOpeningWrote =>
        _gunshipInFlight ?? throw new InvalidOperationException("A scene that shows the gunship in flight is written before the opening, which writes her pictures.");

    /// <summary>The timelines of what is seen in space, by the animation each plays, as the opening is written (<see cref="WriteIntro"/>); null before.</summary>
    private Dictionary<CeresAnimation, TimelineData>? _thingsInSpace;

    /// <summary>
    /// The timelines the opening wrote of what is seen in space, by the animation each plays: the stars, the large and the
    /// small asteroids and the vortex, which are seen about the station as it is destroyed too (#5567).
    /// </summary>
    /// <exception cref="InvalidOperationException">The opening is not written yet.</exception>
    private Dictionary<CeresAnimation, TimelineData> ThingsInSpaceTheOpeningWrote =>
        _thingsInSpace ?? throw new InvalidOperationException("A scene set in space is written before the opening, which writes the pictures of what is seen there.");

    /// <summary>Writes the pictures of what is seen in space, each once, and gives the timelines that show them, by the animation each plays.</summary>
    private Dictionary<CeresAnimation, TimelineData> ThingsInSpace()
    {
        // The vortex's two drawings, its sparks bright and faint, are drawn apart: they differ in more than their sparks' colours.
        static string Name(CinematicSpritePose pose) => pose switch
        {
            CinematicSpritePose.FlightStars => "stars",
            CinematicSpritePose.LargeAsteroid => "large_asteroids",
            CinematicSpritePose.SmallAsteroid => "small_asteroids",
            CinematicSpritePose.VortexBrightSparks => "vortex_bright_sparks",
            CinematicSpritePose.VortexFaintSparks => "vortex_faint_sparks",
            _ => throw new InvalidDataException($"Something seen in space shows {pose}, which this does not know."),
        };

        CeresFlightActorDefinition[] things =
        [
            CeresFlightActorDefinitions.FrontStars, CeresFlightActorDefinitions.LargeAsteroids,
            CeresFlightActorDefinitions.SmallAsteroids, CeresFlightActorDefinitions.MovingVortex,
        ];
        return things.ToDictionary(thing => thing.Animation, thing => CeresTimelines(
            [thing.Animation], thing.Colouring, SpriteSheetId.CeresFlightSprites, SharedCinematicsFolder, fileName: Name)[0]);
    }
}
