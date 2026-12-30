using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Bosses.Botwoon;
using SuperMetroid.Core.Bosses.Botwoon.Artwork;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.EffectActors;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Botwoon: its head and the segments of its body, its holes and paths, its spit, and the wall that falls with it.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The name of the set of Botwoon's pictures that shows it as hurt as one of its bands of health is.</summary>
    /// <param name="band">The band, whose key names the set.</param>
    private static string BotwoonHealthSet(BotwoonHealthBand band) => "_" + EngineSheets.FileName(band.Key);

    /// <summary>The data file of the crumbling of Botwoon's wall once it is dead, which its room's relay plays.</summary>
    internal const string BotwoonWallCrumbleFile = "rooms/maridia_botwoon_wall_crumble.json";

    /// <summary>Writes Botwoon and the patches of its wall.</summary>
    private void WriteBotwoon()
    {
        var botwoon = Enemy<BotwoonValues>("bosses/botwoon.json", EnemyDefinitionId.Botwoon);
        // The eight ways it points, clockwise from up, as the Godot Botwoon names them.
        CompassDirection[] ways =
        [
            CompassDirection.Up, CompassDirection.UpRight, CompassDirection.Right, CompassDirection.DownRight,
            CompassDirection.Down, CompassDirection.DownLeft, CompassDirection.Left, CompassDirection.UpLeft,
        ];
        static string Way(CompassDirection way) => EngineSheets.FileName(way.ToString());

        // Its wall: it crumbles a row at a time once its hold is over, and a room where it has been beaten begins
        // with it gone.
        var states = StatesHolding(EnemyDefinitionId.Botwoon);
        static (string Directory, string Frame, RoomBlockShape Shape) WallDrawn(RoomObjectDraw draw) => draw switch
        {
            RoomObjectFrameDraw<ShotBlockObjectDraws.BreakupDraw> breaking => (
                AssetFamilyNames.RoomObjectShotBlockVisualDirectoryName,
                $"{BlockArrangementKeys.Written.Of(breaking.Frame.Layout)}-{BlockBreakupStageKeys.Written.Of(breaking.Frame.Stage)}",
                ShotBlockObjectDraws.BreakupFamily.Shape(breaking.Frame)),
            RoomObjectFrameDraw<BotwoonWallDraw> wall => (
                AssetFamilyNames.RoomObjectBotwoonWallVisualDirectoryName, RoomObjectBotwoonWallFrames.VisualId(draw),
                BotwoonWallObjectDraws.Family.Shape(wall.Frame)),
            _ => throw new InvalidDataException("Botwoon's wall draws something that is not one of its own frames or a block breaking up."),
        };
        PatchSequenceData wallCrumble = TerrainChangeAt(states, "wall_crumbles", BotwoonWallMutationDefinitions.Block, BotwoonWallMutationDefinitions.Crumble, WallDrawn);
        // Its room's relay plays the crumbling from this file, on the word Botwoon tells it as its wall begins to fall. Botwoon's
        // own values hold the same change, by whose delay it counts to the update the first row goes.
        _tree.WriteData(BotwoonWallCrumbleFile, wallCrumble.Serialize());
        TerrainChangeAt(states, "wall_down", BotwoonWallMutationDefinitions.Block, BotwoonWallMutationDefinitions.Clear, WallDrawn, leaves: "wall_down");

        // Its head: a cue sizes it for the way it points, and its spitting gives the cue that lets the volley go.
        static string? HeadCue(BotwoonHeadCue cue) => cue switch
        {
            BotwoonHeadCue.ApplyFacingRadius radius => $"radius:{BotwoonAnimations.HeadRadius(radius.Facing).X}:{BotwoonAnimations.HeadRadius(radius.Facing).Y}",
            BotwoonHeadCue.Signal { Kind: BotwoonHeadCueKind.QueueSpitSound } => EngineNames.SoundCue(BotwoonSoundDefinitions.Spit),
            BotwoonHeadCue.Signal { Kind: BotwoonHeadCueKind.ReachSpitFrame } => "spit_frame",
            _ => throw new InvalidDataException($"Botwoon's head raises {cue}, which this does not know."),
        };
        string HeadPicture(BotwoonHeadFrame frame) => botwoon.Picture(BotwoonVisualDefinitions.HeadFrames.Of(frame));
        TimelineData Head(BotwoonHeadAnimationSegment segment) =>
            EngineTimelines.Of(BotwoonAnimations.HeadSegments, BotwoonAnimations.HeadStartingWith(segment), HeadPicture, HeadCue);
        botwoon.Timeline("hidden", Head(BotwoonHeadAnimationSegment.Hidden));
        foreach (CompassDirection way in ways)
        {
            botwoon.Timeline($"moving_{Way(way)}", Head(BotwoonHeadAnimationSegment.Moving(way)))
                .Timeline($"spitting_{Way(way)}", Head(BotwoonHeadAnimationSegment.Spitting(way)));
        }

        // The segments of its body and its tail, which the old game drew as things it launched, in each of its colours.
        static string? NoCue(NoAnimationCue cue) => null;
        var bodyLooks = new List<(string Name, IReadOnlyList<EnemyProjectileFrameId> Frames)>();
        foreach (CompassDirection way in ways)
        {
            foreach ((string part, BotwoonBodyAnimationSegment segment) in new[]
                     {
                         ("body", BotwoonBodyAnimationSegment.Link(way)), ("tail", BotwoonBodyAnimationSegment.TailCap(way)),
                     })
            {
                string name = $"{part}_{Way(way)}";
                Animation<BotwoonBodyAnimationSegment> look = BotwoonAnimations.BodyStartingWith(segment);
                botwoon.SpawnedLook(name, BotwoonAnimations.BodySegments, look, NoCue);
                (List<IAnimationBeat<EnemyProjectileFrameId, NoAnimationCue>> lead, List<IAnimationBeat<EnemyProjectileFrameId, NoAnimationCue>>? cycle) =
                    EngineTimelines.Played(BotwoonAnimations.BodySegments, look);
                bodyLooks.Add((name, [.. lead.Concat(cycle ?? []).Select(beat => beat.ShownFrame).OfType<EnemyProjectileFrameId>()]));
            }
        }

        foreach (BotwoonHealthBand band in BotwoonHealthBandDefinitions.InOrderShown)
        {
            string set = BotwoonHealthSet(band), shade = BotwoonShades.Health(band).Key;
            botwoon.ShadedSet(set, shade);
            foreach ((string name, IReadOnlyList<EnemyProjectileFrameId> frames) in bodyLooks)
                botwoon.ShadedSpawnedSet(set, name, frames, shade);
        }

        // Its spit flies through everything until it is out of view.
        botwoon.Shot("spit", RoomEnemyProjectileKind.BotwoonSpit, static (boss, _, projectile) =>
        {
            projectile.Timeline = boss.SpawnedTimeline("spit", BotwoonAnimations.SpitSegments, BotwoonAnimations.SpitFlight, NoCue);
            projectile.PictureOffset = EngineEnemy.NoOffset();
            projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
            EngineEnemy.GoneOutOfView(projectile);
        });

        // A segment of its body is one of its shots, as the old one was, of the old one's size and damage. It shows
        // nothing itself, Botwoon drawing his body, and moves nothing itself, Botwoon placing it: and when it meets
        // Samus and her shots is its own, by whether it is out of his wall, as the old one's was. A shot that meets
        // it is stopped, and it stays: Botwoon makes the old one an indestructible dud as it comes out of the wall.
        botwoon.Shot("segment", RoomEnemyProjectileKind.BotwoonBody, static (_, shot, projectile) =>
        {
            shot.Scene = "res://game/bosses/botwoon/botwoon_segment.tscn";
            projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
            projectile.MetByShot = ProjectileMetBy.Stops;
            projectile.DeliversHit = null;
        });
        botwoon.ProjectileData("bosses/botwoon_segment.json", new DudShotValues { DudSound = EngineNames.Sound(SamusSound.DudShot) }.Serialize());

        IReadOnlyList<BotwoonHoleDefinition> holes = BotwoonNavigationDefinitions.Holes;
        int HoleNumber(BotwoonHole hole) => holes.Select((definition, index) => (definition, index)).Single(listed => listed.definition.Hole == hole).index;
        botwoon.BodyColliders("Hurtbox")
            .With(v => v.OpeningDelay = BotwoonFightDefinitions.OpeningDelay)
            .With(v => v.FloorY = BotwoonFightDefinitions.FloorY)
            .With(v => v.PreFallWait = BotwoonDeathDefinitions.PreFallWaitUpdates)
            .With(v => v.WallUpdates = BotwoonDeathDefinitions.WallExplosionDuration)
            .With(v => v.WallDrops = BotwoonDeathDefinitions.WallDropCount)
            .With(v => v.WallX = BotwoonDeathDefinitions.LargeExplosionLeft)
            .With(v => v.FallStep = 192)
            .With(v => v.Segments = 13)
            .With(v => v.TrailLength = 256)
            .With(v => v.HeadTrailLength = 4)
            // How long each segment waits before it falls, by the place of the room's it holds.
            .With(v => v.SegmentFallWait = 160)
            .With(v => v.SegmentFallWaitLessPerPlace = 8)
            // Whole and out of its wall, three of a roll of eight send it on another path and the rest have it spit.
            .With(v => v.PathRollsOfEight = 3)
            // Its second stage is below half the health it began with, and its third below a quarter.
            .With(v => v.SecondStageBelowPart = 2)
            .With(v => v.ThirdStageBelowPart = 4)
            // Its volley: a fan of five, a sixteenth of a turn apart, and the wait after.
            .With(v => v.SpitShots = 5)
            .With(v => v.SpitShotsToOneSide = 2)
            .With(v => v.SpitAngleBetween = 16)
            .With(v => v.SpitCooldownUpdates = 48)
            // A hole's mouth: eight pixels each way about its middle.
            .With(v => v.HoleMouthReach = 4)
            .With(v => v.HoleMouthSize = 8)
            // What its wall drops lies before it, from the corner the cartridge adds its draw's digits to.
            .With(v => v.WallDropScatter = new ScatterData
            {
                X = 64,
                Y = 128,
                Across = new DigitFieldData
                {
                    From = EnemyDropScatterDefinitions.NarrowArenaHorizontalScatter.Shift,
                    Digits = EnemyDropScatterDefinitions.NarrowArenaHorizontalScatter.Width,
                },
                Down = new DigitFieldData
                {
                    From = EnemyDropScatterDefinitions.ArenaBandVerticalScatter.Shift,
                    Digits = EnemyDropScatterDefinitions.ArenaBandVerticalScatter.Width,
                },
            })
            // The explosions and the smoke that work down its falling wall: when they begin, how far above the
            // fall's count, how often, and how far chance spreads them.
            .With(v => v.WallBurstsFromUpdate = 64)
            .With(v => v.WallBurstsAbove = 8)
            .With(v => v.WallExplosionEvery = 13)
            .With(v => v.WallExplosionAcrossDigits = 5)
            .With(v => v.WallExplosionDownDigits = 5)
            .With(v => v.WallSmokeEvery = 5)
            .With(v => v.WallSmokePuffs = 2)
            .With(v => v.WallSmokeLeft = 8)
            .With(v => v.WallSmokeAcrossDigits = 6)
            .With(v => v.WallSmokeDownDigits = 5)
            // How fast it moves and spits, and how closely its body follows, by how hurt it is: whole, below half, below a quarter.
            .With(v => v.Stages =
            [
                new BotwoonStageData { Speed = 2, Spacing = 6, SpitSpeed = 2 },
                new BotwoonStageData { Speed = 3, Spacing = 4, SpitSpeed = 3 },
                new BotwoonStageData { Speed = 4, Spacing = 3, SpitSpeed = 4 },
            ])
            .With(v => v.ExplosionEffect = DustFile(DustExplosionAnimation.BigExplosion))
            .With(v => v.WallExplosionEffect = botwoon.SpawnedEffect("wall_explosion", RoomEffectActorKind.BigExplosion))
            .With(v => v.SmokeEffect = EffectFile(RoomEffectActorKind.SmokePuff))
            .With(v => v.ExplosionSound = EngineNames.Sound(BotwoonSoundDefinitions.Explosion))
            .With(v => v.Holes = EngineNames.List(holes.Select(hole => At(hole.Target.X, hole.Target.Y))))
            .With(v => v.Paths = EngineNames.List(BotwoonPathDefinitions.Paths.Select(path => new BotwoonPathData
            {
                From = HoleNumber(path.From),
                To = HoleNumber(path.To),
                InsideWall = path.Route == BotwoonPathRoute.InsideWall,
                // A step is the number of the way it goes, of the eight, clockwise from up.
                Steps = string.Concat(path.Steps.Select(step => Array.IndexOf(ways, StepWay(step)))),
            })))
            .With(v => v.HealthShades = EngineNames.List(BotwoonHealthBandDefinitions.InOrderShown.Select(band => new HealthShadeData
            {
                Below = band.HealthBelow,
                Shade = BotwoonHealthSet(band),
            })))
            .With(v => v.WallCrumble = wallCrumble)
            .PictureSets("{shade}")
            .Write();
    }

    /// <summary>The way one step of a path of Botwoon's goes.</summary>
    /// <param name="step">The step, one of the eight that move; any other throws.</param>
    private static CompassDirection StepWay(BotwoonPathStep step) => step switch
    {
        BotwoonPathStep.Up => CompassDirection.Up,
        BotwoonPathStep.UpRight => CompassDirection.UpRight,
        BotwoonPathStep.Right => CompassDirection.Right,
        BotwoonPathStep.DownRight => CompassDirection.DownRight,
        BotwoonPathStep.Down => CompassDirection.Down,
        BotwoonPathStep.DownLeft => CompassDirection.DownLeft,
        BotwoonPathStep.Left => CompassDirection.Left,
        BotwoonPathStep.UpLeft => CompassDirection.UpLeft,
        _ => throw new InvalidDataException($"A path of Botwoon's steps {step}, which this does not know."),
    };
}
