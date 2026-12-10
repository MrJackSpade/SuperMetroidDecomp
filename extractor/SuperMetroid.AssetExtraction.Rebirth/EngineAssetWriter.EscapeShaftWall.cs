using System.Text.Json.Nodes;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.OldTourianWall;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Engine;

public sealed partial class EngineAssetWriter
{
    /// <summary>The data file of the blast the old Tourian shaft's wall leaves as it gives way in the escape.</summary>
    internal const string EscapeShaftWallBlastFile = "rooms/escape_shaft_wall_blast.json";

    /// <summary>
    /// Writes the blast the old Tourian shaft's wall leaves as it gives way in the escape: one of the enemies' shots
    /// that plays out where it is, by the old explosion's own animation, which stops it, throws it by chance, sounds,
    /// shows its pictures and ends it.
    /// </summary>
    private void WriteEscapeShaftWallBlast()
    {
        string timelineFile = EscapeShaftWallBlastFile[..EscapeShaftWallBlastFile.LastIndexOf('.')] + "_timeline.json";
        (List<IAnimationBeat<EnemyProjectileFrameId, OldTourianWallExplosionCue>> lead, List<IAnimationBeat<EnemyProjectileFrameId, OldTourianWallExplosionCue>>? cycle) =
            EngineTimelines.Played(OldTourianWallExplosionAnimations.AllSegments, OldTourianWallExplosionAnimations.AllAnimations[OldTourianWallExplosionSegment.Start]);
        EnemyProjectileScatter scatter = OldTourianEscapeShaftWallExplosionAnimationDefinitions.Scatter;
        string Cue(OldTourianWallExplosionCue cue) => cue switch
        {
            OldTourianWallExplosionCue.StopMoving => "stop",
            OldTourianWallExplosionCue.Scatter => $"scatter:{scatter.Span.X}:{scatter.Span.Y}:{scatter.Center.X}:{scatter.Center.Y}",
            OldTourianWallExplosionCue.ExplosionSound => "sound:" + EngineNames.Sound(
                OldTourianEscapeShaftWallExplosionAnimationDefinitions.ExplosionSound, OldTourianEscapeShaftWallExplosionAnimationDefinitions.ExplosionSoundPriority),
            OldTourianWallExplosionCue.Delete => "end",
            _ => throw new InvalidDataException($"The escape shaft's wall's blast raises {cue}, which this does not know."),
        };
        _tree.WriteData(timelineFile, SharedTimeline(timelineFile, lead, cycle, EnemySheetDefinitions.ProjectileFrameName, Cue));

        EnemyProjectileDefinition old = EnemyProjectileDefinitionCatalog.Definitions[RoomEnemyProjectileKind.OldTourianEscapeShaftFakeWallExplosion];
        var projectile = new JsonObject
        {
            // Something of no size still lies somewhere: one pixel.
            ["width"] = Math.Max(1, old.Radius.X * 2),
            ["height"] = Math.Max(1, old.Radius.Y * 2),
            ["meeting_target"] = old.Properties.HasFlag(EnemyProjectilePropertyFlags.PersistsOnContact) ? "passes_through_and_rehits" : "ends",
            ["met_by_shot"] = old.Properties.HasFlag(EnemyProjectilePropertyFlags.BlocksShots) ? "destroyed" : "ignored",
            ["view_margin"] = -1,
            ["standing"] = EngineEnemy.StandingOf(old),
            ["timeline"] = timelineFile,
            ["picture_offset"] = EngineEnemy.NoOffset(),
            ["meeting_terrain"] = "passes_through",
        };
        if (old.Properties.HasFlag(EnemyProjectilePropertyFlags.HarmlessToSamus))
            projectile["delivers_hit"] = false;
        _tree.WriteData(EscapeShaftWallBlastFile, new JsonObject
        {
            ["damage"] = old.Damage,
            ["projectile"] = projectile,
            ["scene"] = "res://game/rooms/crateria/escape_shaft_wall_blast.tscn",
        });
    }
}
