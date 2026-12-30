using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Bosses.Phantoon;
using SuperMetroid.Core.Bosses.Phantoon.Artwork;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Phantoon and its flames.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The scene of one of Phantoon's flames.</summary>
    private const string PhantoonFlameScene = "res://game/bosses/phantoon/phantoon_flame.tscn";

    /// <summary>
    /// The data file of its room's colours at each step of the ship's power coming back once it is gone, which its room's
    /// relay shows a step of on the word Phantoon tells it.
    /// </summary>
    internal const string PhantoonPowerFile = "rooms/wrecked_ship_phantoon_power.json";

    /// <summary>How many steps the ship's power comes back over Phantoon's room by.</summary>
    internal static int PhantoonPowerSteps => PhantoonColorDefinitions.PowerOnSteps;

    /// <summary>The data files of the door of Phantoon's room being drawn for the fight and as it was again, which its room's relay plays.</summary>
    internal const string PhantoonDoorClosesFile = "rooms/wrecked_ship_phantoon_door_closes.json", PhantoonDoorOpensFile = "rooms/wrecked_ship_phantoon_door_opens.json";

    /// <summary>Writes Phantoon: its body's and parts' timelines, where it can be hit, its path, its rains, its sounds, its flames and its door's changes.</summary>
    private void WritePhantoon()
    {
        // His door's changes, which his room's relay plays on the words he tells it: the top block of its column is
        // held solid from his turn (PhantoonDoorObjects), and the door is drawn, for the fight or as it was, on the
        // change's first update, as the room's objects take theirs.
        _tree.WriteData(PhantoonDoorClosesFile, new PatchSequenceData { Steps = [new PatchStepData { Reverts = FightDoorHeldPatch, Patch = FightDoorPatch }] }.Serialize());
        _tree.WriteData(PhantoonDoorOpensFile, new PatchSequenceData { Steps = [new PatchStepData { Reverts = FightDoorPatch }] }.Serialize());
        const string file = "bosses/phantoon.json";
        BossBody body = CutBossBody("Phantoon", file[..file.LastIndexOf('.')]);
        var phantoon = BossWithBody<PhantoonValues>(file, EnemyDefinitionId.PhantoonBody, body, EnemyFrameId.PhantoonBody);
        (int X, int Y) origin = body.Anchor(EnemyFrameId.PhantoonBody);

        // The ship's power coming back over its room once it is gone: the room's own pictures at each step of
        // the way to their powered colours, the last of which stays. Its room's relay shows them, a step on each word
        // Phantoon tells it: the same changes, written to a file of the room's own.
        var powerOn = EngineNames.List(Enumerable.Range(1, PhantoonPowerSteps).Select(step => ChangePartWay(
            ShadeChange(PhantoonShades.Powered.Key, RoomPlacesOf(EnemyDefinitionId.PhantoonBody)),
            new SuperMetroid.Core.Assets.FadeLevel(step, PhantoonColorDefinitions.PowerOnSteps))));
        WriteToldColourSteps(PhantoonPowerFile, powerOn);

        static string? Cue(PhantoonPartCue cue) => cue switch
        {
            PhantoonPartCue.PlayMaterializationSound => "appear_sound",
            PhantoonPartCue.BeginEyeTracking => "begin_tracking",
            PhantoonPartCue.PickNewPattern => "pick_pattern",
            PhantoonPartCue.SpawnCasualFlame => "flame",
            _ => throw new InvalidDataException($"Phantoon's animation raises {cue}, which this does not know."),
        };

        void Part(string name, PhantoonPartSegment segment) =>
            phantoon.Timeline(name, BossBodyTimeline(body, PhantoonAnimations.Segments, PhantoonAnimations.StartingWith(segment), origin, Cue));

        Part("body", PhantoonPartSegment.Body);
        Part("eye_open", PhantoonPartSegment.EyeOpen);
        Part("eye_close", PhantoonPartSegment.EyeClose);
        Part("eye_close_and_pick", PhantoonPartSegment.EyeCloseAndPickNewPattern);
        Part("eyeball_centred", PhantoonPartSegment.EyeballCentered);
        Part("mouth_idle", PhantoonPartSegment.MouthInitial);
        Part("mouth_spawn_flame", PhantoonPartSegment.MouthSpawnFlame);
        Part("tentacles", PhantoonPartSegment.Tentacles);
        foreach (KeyValuePair<CompassDirection, PhantoonPartSegment> gaze in PhantoonPatternDefinitions.EyeGazeAnimations)
            Part("eye_looking_" + EngineSheets.FileName(gaze.Key.ToString()), gaze.Value);

        // Where it can be touched and shot: its body, its eye and its three tentacles, each from its place. The old
        // probe meets a shot and Samus's touch on different edges of a box, a pixel apart, so each is written twice.
        void Sized(string name, Box rect) => phantoon.Collider(
            name, rect.Left, rect.Top, rect.Width, rect.Height);
        void Area(string name, EnemyCollisionHitbox box)
        {
            Sized(name, EngineEnemy.ShotRect(box));
            Sized(name == "EyeHurt" ? "EyeTouch" : name + "Touch", EngineEnemy.TouchRect(box));
        }

        Area("Body", PhantoonCollisionDefinitions.Body);
        Area("EyeHurt", PhantoonCollisionDefinitions.Eye);
        Area("LeftTentacle", PhantoonCollisionDefinitions.LeftTentacle);
        Area("RightTentacle", PhantoonCollisionDefinitions.RightTentacle);
        Area("CentreTentacle", PhantoonCollisionDefinitions.CenterTentacle);

        // The point at its middle, which alone takes shots on the update its body turns solid: a box of no size in
        // the old game, which a shot meets as it meets any box's left and top edge.
        Sized("Centre", EngineEnemy.ShotRect(
            PhantoonSolidifyingCentre.Centre.X, PhantoonSolidifyingCentre.Centre.Y, PhantoonSolidifyingCentre.Centre.X, PhantoonSolidifyingCentre.Centre.Y));

        // Its path: a digit a step, as on a number pad, which is how the Godot Phantoon reads it.
        (char Digit, int X, int Y)[] pad = [('1', -1, 1), ('2', 0, 1), ('3', 1, 1), ('4', -1, 0), ('6', 1, 0), ('7', -1, -1), ('8', 0, -1), ('9', 1, -1)];
        if (PhantoonPathDefinitions.Steps.Count != pad.Length
            || pad.Any(key => !PhantoonPathDefinitions.Steps.TryGetValue(key.Digit, out Offset16<RoomPixels> step) || step.X != key.X || step.Y != key.Y))
            throw new InvalidDataException("Phantoon's path is not written a digit a step as on a number pad.");

        // Its rains, in the order a number rolled picks them; the first rain falls from the first or the third.
        IReadOnlyList<PhantoonRainPattern> rains = [.. EngineNames.Each(PhantoonRainPatternDefinitions.LaterRain)];
        if (rains.Count != 8 || rains[0] != PhantoonRainPatternDefinitions.FirstRainFromLeftHalf || rains[2] != PhantoonRainPatternDefinitions.FirstRainFromRightHalf)
            throw new InvalidDataException("Phantoon's rains are not eight, with its first rain's two places first and third, as the Godot Phantoon takes them.");

        const string family = AssetFamilyNames.BossBodySheetDirectoryName;
        string sheet = _sheets.SheetNamed(family, BossBodySheetPrefix + body.Boss);
        // Its pictures of each band of its health, as that band colours them.
        IReadOnlyList<PhantoonHealthBand> bands = PhantoonHealthBandDefinitions.HighestFirst;
        for (int band = 0; band < bands.Count; band++)
        {
            _sheets.CutShade(_tree, family, file[..file.LastIndexOf('.')] + "_health_" + band.ToString(System.Globalization.CultureInfo.InvariantCulture), sheet,
                PhantoonShades.Body(PhantoonBodyLook.Health(bands[band])).Key);
        }

        static DigitFieldData Field(RandomSampleField field) => new() { From = field.Shift, Digits = field.Width };

        if (PhantoonSoundDefinitions.StartingFlame != PhantoonSoundDefinitions.CasualFlame)
            throw new InvalidDataException("Phantoon's opening flames and the flames of its mouth sound different, where the Godot Phantoon has one sound for both.");
        static PhantoonExplosionData Explosion(int x, int y, bool big, int wait) => new() { X = x, Y = y, Big = big, Wait = wait };

        phantoon
            .With(v => v.FadeSteps = PhantoonColorDefinitions.BodyFadeSteps)
            .With(v => v.RainFadeSteps = 1)
            .With(v => v.FadeEvery = 2)
            .With(v => v.FlameCentreDown = 16)
            .With(v => v.MouthDown = 32)
            // Its opening ring of flames, and its first coming into sight.
            .With(v => v.FirstFlameWait = 120)
            .With(v => v.RingFlames = 8)
            .With(v => v.RingFlameEvery = 30)
            .With(v => v.RingHangUpdates = 240)
            .With(v => v.BeforeFirstRoundUpdates = 30)
            // The flames that spiral out from it as its eye opens, the first up and to the left.
            .With(v => v.SpiralFlames = 8)
            .With(v => v.SpiralFirstAngle = 224)
            .With(v => v.BeforeSwoopUpdates = 60)
            .With(v => v.RoundWaitUpdates = 60)
            .With(v => v.HurtWindowUpdates = 16)
            // Its drifting in its figure of eight: easing in, surging and settling.
            .With(v => v.DriftEasing = Pixels.FromWhole(3).Share(1, 128))
            .With(v => v.DriftSurge = Pixels.FromWhole(1).Share(1, 16))
            .With(v => v.DriftSurgesAt = 2)
            .With(v => v.DriftSettlesAt = 7)
            .With(v => v.DriftMostForward = 7)
            .With(v => v.DriftMostBackward = -6)
            .With(v => v.BurstPauseUpdates = 180)
            // Its swoop: pulled after a spot that sweeps the room, and toward a height above Samus.
            .With(v => v.SwoopStartAcross = Pixels.FromWhole(4))
            .With(v => v.SwoopStartDown = Pixels.FromWhole(4))
            .With(v => v.SwoopUpdates = 360)
            .With(v => v.SwoopAboveTarget = 48)
            .With(v => v.SwoopSpotStep = 2)
            .With(v => v.SwoopSpotMost = 256)
            .With(v => v.SwoopMostLeft = Pixels.FromNumber(-2047.0 / 256))
            .With(v => v.SwoopMostRight = Pixels.FromWhole(8))
            .With(v => v.SwoopGainAcross = Pixels.FromNumber(0.125))
            .With(v => v.SwoopMostUp = Pixels.FromNumber(-1535.0 / 256))
            .With(v => v.SwoopMostDown = Pixels.FromWhole(6))
            .With(v => v.SwoopGainDown = Pixels.FromNumber(0.25))
            .With(v => v.SwoopBounds = new EdgesData { Left = -64, Top = 64, Right = 448, Bottom = 216 })
            .With(v => v.LookLevelWithin = 32)
            .With(v => v.LookAboveWithin = 32)
            // Its being out of sight, and where it comes back.
            .With(v => v.HiddenUpdates = 120)
            .With(v => v.HiddenBeforeRageUpdates = 120)
            .With(v => v.AppearsRight = new PhantoonRainData { PathPlace = 136, X = 208, Y = 96 })
            .With(v => v.AppearsLeft = new PhantoonRainData { PathPlace = 399, X = 48, Y = 96 })
            // Its rains of flames.
            .With(v => v.RainWindowUpdates = 90)
            .With(v => v.RainLeft = PhantoonFlameSpawnDefinitions.RainXs[0])
            .With(v => v.RainColumnWidth = PhantoonFlameSpawnDefinitions.RainXs[1] - PhantoonFlameSpawnDefinitions.RainXs[0])
            .With(v => v.RainColumns = PhantoonFlameSpawnDefinitions.RainXs.Count)
            .With(v => v.RainFlames = 8)
            .With(v => v.RainHeight = 40)
            .With(v => v.RainHangStep = 8)
            // Its rage.
            .With(v => v.RagePlace = At(128, 32))
            .With(v => v.BeforeRageUpdates = 4)
            .With(v => v.RageWaves = 8)
            .With(v => v.RageWaveUpdates = 128)
            .With(v => v.RageFlamesEven = 7)
            .With(v => v.RageFlamesOdd = 8)
            .With(v => v.RageEvenFirstAngle = 112)
            .With(v => v.RageFlameApart = 16)
            .With(v => v.RageFlameTurn = 2)
            // Its death.
            .With(v => v.FatalSwoopHeight = 112)
            .With(v => v.FatalSwoopEndsFrom = 96)
            .With(v => v.FatalSwoopEndsBelow = 160)
            .With(v => v.DyingFadeCount = 10)
            .With(v => v.BeforeExplosionsUpdates = 15)
            .With(v => v.RepeatedExplosionsFrom = 5)
            .With(v => v.ExplosionPasses = 3)
            // Its wavering as it first appears, and the wavering's dying away: twelve pixels of it, a quarter of a
            // pixel an update, and the update that finds it gone.
            .With(v => v.WaverUpdates = 120)
            .With(v => v.WaverSettlingUpdates = 12 * 4 + 1)
            // Its body's wave, as the cartridge moves the lines of the layer its body is drawn on.
            .With(v => v.WaveTurn = 8)
            .With(v => v.AppearingWaveLines = 64)
            .With(v => v.DyingWaveLines = 128)
            .With(v => v.AppearingWaveQuarters = 12 * 4)
            .With(v => v.DyingWaveGrowth = 4)
            .With(v => v.DyingWaveQuarters = 240 * 4)
            .With(v => v.DissolveSizes = 16)
            .With(v => v.DissolveEvery = 16)
            .With(v => v.PowerWaitUpdates = 61)
            .With(v => v.PowerStepEvery = 4)
            .With(v => v.VulnerableWindows = [60, 30, 15, 30, 60, 30, 15, 60])
            .With(v => v.EyeClosedWaits = [720, 60, 360, 720, 360, 60, 360, 720])
            .With(v => v.RainHidingWaits = [60, 120, 30, 60, 30, 60, 30, 30])
            .With(v => v.FlameBursts = [[32, 32, 32, 32, 32], [16, 16, 16], [48, 48, 48, 48, 48, 48, 48], [32, 16, 32, 64, 32, 64, 16]])
            // The explosions of its death: where from its middle, whether big, and the wait after.
            .With(v => v.DeathExplosions =
            [
                Explosion(0, 0, true, 16), Explosion(32, -32, true, 16), Explosion(-32, 32, true, 16), Explosion(-32, -32, true, 16), Explosion(32, 32, true, 32),
                Explosion(-32, -8, true, 8), Explosion(0, 0, false, 8), Explosion(32, -8, true, 8), Explosion(0, 0, false, 8), Explosion(0, 24, false, 8),
                Explosion(0, 48, true, 8), Explosion(-24, 24, false, 8), Explosion(24, 24, false, 8),
            ])
            .With(v => v.RoundDamage = PhantoonPatternDefinitions.RoundDamageThreshold)
            .With(v => v.DeathDrops = PhantoonArenaDefinitions.DeathDropCount)
            // Where the cartridge puts his body as what is left of him is cleared away, by its whole pixels: read off
            // the 13% movie's trace, as the old code does not keep it.
            .With(v => v.ClearedPlace = At(384, 128))
            .With(v => v.BigExplosionEffect = DustFile(DustExplosionAnimation.BigExplosion))
            .With(v => v.SmallExplosionEffect = DustFile(DustExplosionAnimation.SmallExplosion))
            .With(v => v.FlameSound = EngineNames.Sound(PhantoonSoundDefinitions.CasualFlame))
            .With(v => v.SpiralSound = EngineNames.Sound(PhantoonSoundDefinitions.FlameSpiral))
            .With(v => v.ShotCry = EngineNames.Sound(PhantoonSoundDefinitions.ShotCry))
            .With(v => v.DyingCry = EngineNames.Sound(PhantoonSoundDefinitions.DyingCry))
            .With(v => v.RageSound = EngineNames.Sound(PhantoonRageDefinitions.WaveSound))
            .With(v => v.BigExplosionSound = EngineNames.Sound(PhantoonSoundDefinitions.DeathExplosionSounds[DustExplosionAnimation.BigExplosion]))
            .With(v => v.SmallExplosionSound = EngineNames.Sound(PhantoonSoundDefinitions.DeathExplosionSound))
            .With(v => v.Path = PhantoonPathDefinitions.Directions)
            .With(v => v.RainPatterns = EngineNames.List(rains.Select(rain => new PhantoonRainData
            {
                PathPlace = rain.PathPlace,
                X = (int)rain.BodyPosition.X,
                Y = (int)rain.BodyPosition.Y,
            })))
            .With(v => v.AppearSounds = [.. PhantoonSoundDefinitions.MaterializationSounds.Select(sound => EngineNames.SoundOrStop(sound))])
            // Its colours change as it is worn down: its pictures are kept once for each band of its health.
            .With(v => v.HealthBands = EngineNames.List(bands.Select(band => band.MinimumHealth)))
            .PictureSets("{health}")
            .With(v => v.ScatteredDrops = Drops(phantoon.Definition.Drops) ?? throw new InvalidDataException("Phantoon scatters nothing when it is gone."))

            // The ship's power coming back over its room once it is gone, which it keeps as its values give it; its
            // room's relay shows it.
            .With(v => v.PowerOn = powerOn)
            .With(v => v.DropScatter = new ScatterData
            {
                X = (int)PhantoonArenaDefinitions.DeathDropOrigin.X,
                Y = (int)PhantoonArenaDefinitions.DeathDropOrigin.Y,
                Across = Field(EnemyDropScatterDefinitions.NarrowArenaHorizontalScatter),
                Down = Field(EnemyDropScatterDefinitions.ArenaBandVerticalScatter),
            });
        // It leaves nothing of its own as it goes: what it scatters is all.
        phantoon.Data.Drops = null;
        phantoon.Data.Death = null;

        // Its flames. Each is a projectile of a class of its own, which Phantoon tells what to do.
        static string? FlameCue(PhantoonFlameCue cue) => cue switch
        {
            PhantoonFlameCue.Delete => "end",
            // What a flame put out leaves is in its shot.
            PhantoonFlameCue.SpawnDrop => null,
            _ => throw new InvalidDataException($"A flame of Phantoon's raises {cue}, which this does not know."),
        };
        string Flame(string name, PhantoonFlameSegment segment) =>
            phantoon.SpawnedTimeline(name, PhantoonFlameAnimations.Segments, PhantoonFlameAnimations.StartingWith(segment), FlameCue);

        // A dropped flame that hits the ground shows its splash and rests on it: the old game's list holds that one
        // picture until the flame's own routine sets it leaping. The Godot timeline rests on it too and never ends,
        // for a flame whose timeline ended would be gone with it.
        string Landing()
        {
            Animation<PhantoonFlameSegment> hitGround = PhantoonFlameAnimations.StartingWith(PhantoonFlameSegment.CasualHitGround);
            (List<IAnimationBeat<EnemyProjectileFrameId, PhantoonFlameCue>> shown, List<IAnimationBeat<EnemyProjectileFrameId, PhantoonFlameCue>>? round) =
                EngineTimelines.Played(PhantoonFlameAnimations.Segments, hitGround);
            if (hitGround.End != AnimationEnd.Holds || round is not null || shown.Count != 1 || shown[0].ShownFrame is not { } splash)
                throw new InvalidDataException("A dropped flame of Phantoon's that hits the ground does not hold one picture, as the Godot flame's landing does.");
            return phantoon.SpawnedPicture("flame_landing", splash);
        }

        string burning = Flame("flame_burning", PhantoonFlameSegment.Burning);
        phantoon.ProjectileData("bosses/phantoon_flame.json", new PhantoonFlameValues
            {
                Gravity = EngineNames.Number(PhantoonFlameMotionDefinitions.FlameGravity),
                RingRadius = PhantoonFlameMotionDefinitions.IntroCircleRadius,
                RingHoldUpdates = PhantoonFlameMotionDefinitions.IntroCircleHoldUpdates,
                LandingDrop = PhantoonArenaDefinitions.FlameLandingDrop,
                // The old game keeps the pause in a flame's own state, which starts it at its whole length.
                LandingPause = new PhantoonCasualFlameState().LandingPause.UpdatesLeft,
                LeapSpeed = (int)-PhantoonArenaDefinitions.CasualRiseSpeed.Pixels,
                DriftSpeed = EngineNames.Number(PhantoonArenaDefinitions.CasualDriftSpeed),
                Bounces = 3,
                RingTurn = 1,
                SpiralTurn = 2,
                SpiralSpeed = 2,
                RageSpeed = 4,
                FallingTimeline = Flame("flame_falling", PhantoonFlameSegment.CasualFallingKindling),
                LandingTimeline = Landing(),
                BurningTimeline = burning,
                RestingTimeline = Flame("flame_resting", PhantoonFlameSegment.CasualResting),
                RainImpactTimeline = Flame("flame_rain_impact", PhantoonFlameSegment.RainImpact),
                RainSound = EngineNames.Sound(PhantoonFlameMotionDefinitions.RainFallSound),
            }.Serialize());
        // The Godot flame leaps a pixel slower at each of its two bounces after the first.
        if (PhantoonArenaDefinitions.CasualFirstBounceSpeed != PhantoonArenaDefinitions.CasualRiseSpeed + SignedEightEight.FromPixels(1)
            || PhantoonArenaDefinitions.CasualLaterBounceSpeed != PhantoonArenaDefinitions.CasualRiseSpeed + SignedEightEight.FromPixels(2))
            throw new InvalidDataException("A flame of Phantoon's does not bounce a pixel slower each time, as the Godot flame does.");

        // A flame Samus's shot puts out dies down where it is, still a flame to the touch, and may leave something once
        // it has died down.
        (List<IAnimationBeat<EnemyProjectileFrameId, PhantoonFlameCue>> dying, List<IAnimationBeat<EnemyProjectileFrameId, PhantoonFlameCue>>? dyingCycle) =
            EngineTimelines.Played(PhantoonFlameAnimations.Segments, PhantoonFlameAnimations.StartingWith(PhantoonFlameSegment.Dying));
        string putOut = phantoon.SpawnedTimelineAt($"{phantoon.Folder}/flame_put_out.json", dying, dyingCycle, EnemySheetDefinitions.ProjectileFrameName,
            static (PhantoonFlameCue _) => null);
        phantoon.Shot("flame", RoomEnemyProjectileKind.PhantoonDestroyableFlame, (_, shot, projectile) =>
            {
                shot.Scene = PhantoonFlameScene;
                projectile.Timeline = burning;
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                projectile.ShotTimeline = putOut;
                if (Drops(EnemyDrops.Rolling(PhantoonFlameSpawnDefinitions.ShotFlameDropChances)) is { } drops)
                    projectile.Drops = drops;
            })
            .Shot("starting_flame", RoomEnemyProjectileKind.PhantoonStartingFlame, (flames, shot, projectile) =>
            {
                shot.Scene = PhantoonFlameScene;
                projectile.Timeline = flames.SpawnedTimeline("flame_starting", PhantoonFlameAnimations.Segments,
                    PhantoonFlameAnimations.StartingWith(PhantoonFlameSegment.StartingFlame), FlameCue);
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
            })
            .Write();
    }
}
