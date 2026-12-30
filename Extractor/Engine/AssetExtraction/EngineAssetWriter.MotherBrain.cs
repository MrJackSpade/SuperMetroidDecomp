using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.Core.Bosses.Ridley;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Enemies.SpacePirates;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;
using SoundRequestPriority = SuperMetroid.Core.Compatibility.SoundRequestPriority;
using B = SuperMetroid.Core.Bosses.MotherBrain.MotherBrainBodySegment;
using H = SuperMetroid.Core.Bosses.MotherBrain.MotherBrainHeadSegment;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Mother Brain: her body, her brain and her neck, what she spits, breathes and fires, the pipes of her tank, and
/// what her fight and her death do to her room. Then the giant Metroid that comes to Samus's aid.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The name of the timeline her brain plays for one of the old game's animations of it.</summary>
    /// <param name="segment">The segment the old animation starts at.</param>
    private static string MotherBrainHeadName(H segment) => segment switch
    {
        // The Godot Mother Brain knows her last form's volley at Samus by this name.
        H.AttackingSamusFourOnionRingsPhase3 => EngineSheets.FileName(nameof(H.FourOnionRingsPhase3)),
        _ => EngineSheets.FileName(segment.ToString()),
    };

    /// <summary>What the way out of her room that her death blows open is called: a still thing, placed in the room and shown while the change that opens it is applied.</summary>
    private const string MotherBrainEscapeDoor = "mother_brain_escape_door";

    /// <summary>
    /// The tubes about her tank that fall as they stood: each a still thing until it lets go, and then the same picture falling, with
    /// the frame the old game draws it falling by (#5547). The others are drawn otherwise standing than falling.
    /// </summary>
    private static readonly Dictionary<MotherBrainTubePiece, (string Thing, EnemyFrameId Frame)> TubesFallingAsTheyStood = new()
    {
        [MotherBrainTubePiece.BottomMiddleLeft] = (EngineLayouts.MotherBrainTubeLeft, EnemyFrameId.MotherBrainTubeStraightLeft),
        [MotherBrainTubePiece.BottomMiddleRight] = (EngineLayouts.MotherBrainTubeRight, EnemyFrameId.MotherBrainTubeStraightRight),
    };

    /// <summary>
    /// Where one of the effects her fight lays on her room's acid has it go: the height, in pixels down from the
    /// room's top, how far it moves an update, and how many updates it waits first.
    /// </summary>
    /// <param name="effect">The effect, whose speed's sign is dropped as the height says which way it goes.</param>
    /// <exception cref="InvalidDataException">The effect gives the acid nowhere to go, or no speed.</exception>
    private static LiquidMotionData AcidMotion(SuperMetroid.Core.Fx.RoomEffectDefinition effect)
    {
        if (effect.LiquidTargetLevel is not int height || effect.LiquidLevelSpeed.Pixels == 0)
            throw new InvalidDataException("An effect of Mother Brain's fight gives her room's acid nowhere to go, or no speed.");
        return new LiquidMotionData { Height = height, Speed = Pixels.FromNumber((double)Math.Abs(effect.LiquidLevelSpeed.Pixels)), Delay = effect.LiquidMoveDelay };
    }

    /// <summary>The patch that opens her way out, by name.</summary>
    internal const string MotherBrainEscapeDoorPatch = "escape_door";

    /// <summary>The patches that shut the wall behind Samus as Mother Brain seems to die, in the order they are laid, by name.</summary>
    internal static IReadOnlyList<string> MotherBrainSealedWallPatches() =>
        [.. Enumerable.Range(1, MotherBrainFightDefinitions.SealedWall.Count).Select(wall => $"sealed_wall_{wall}")];

    /// <summary>The patch that clears the ceiling over her tank as her room begins to flash, by name.</summary>
    internal const string MotherBrainCeilingPatch = "ceiling_clear";

    /// <summary>Where her room's acid rises to as she is set up, how fast and after how long.</summary>
    internal static LiquidMotionData MotherBrainAcidRise() => AcidMotion(MotherBrainRoomFxDefinitions.AcidRises);

    /// <summary>Where her room's acid drains to as her false death starts the room's flash, how fast and after how long.</summary>
    internal static LiquidMotionData MotherBrainAcidDrain() => AcidMotion(MotherBrainRoomFxDefinitions.AcidDrains);

    /// <summary>The patches that clear where each pipe of her tank stood, in the order the pipes let go, by name.</summary>
    internal static IReadOnlyList<string> MotherBrainTubeGonePatches() =>
        [.. Enumerable.Range(1, MotherBrainTubeCollapseDefinitions.Drops.Count).Select(pipe => $"tube_gone_{pipe}")];

    /// <summary>The patches that have the wall behind her show through, a row each, in the order the rows show, by name.</summary>
    internal static IReadOnlyList<string> MotherBrainMuralPatches() =>
        [.. MotherBrainMuralRow.All.Select((_, row) => $"mural_row_{row + 1}")];

    /// <summary>
    /// The data file of her room's colours as her false death has it flash, which her room's relay shows a step of on the word
    /// she tells it: each image of the flash in turn, and after the last the steady grey the room keeps once her brain has landed.
    /// </summary>
    internal const string MotherBrainRoomFlashFile = "rooms/tourian_mother_brain_room_flash.json";

    /// <summary>
    /// The data file of her room's colours as its lights go out and come back, which her room's relay shows a step of on the
    /// word it is told: the lights out, and after it each step of their coming back.
    /// </summary>
    internal const string MotherBrainRoomLightsFile = "rooms/tourian_mother_brain_room_lights.json";

    /// <summary>How many images her room's flash goes round.</summary>
    internal static int MotherBrainRoomFlashImages => MotherBrainRoomFlashImage.All.Count();

    /// <summary>How many steps her room's lights come back by.</summary>
    internal static int MotherBrainLightsBackSteps => MotherBrainFadeDefinitions.RecoveryLights.Images.Count();

    /// <summary>Writes Mother Brain, everything of hers, and the giant Metroid of her fight.</summary>
    private void WriteMotherBrain()
    {
        List<(RoomDefinition Room, RoomStateSettings State)> states = StatesHolding(EnemyDefinitionId.MotherBrainBody);
        WriteMotherBrainTurret();
        WriteMotherBrainGlass(states);
        WriteMotherBrainHerself(states);
        WriteMotherBrainBaby();
    }

    /// <summary>Writes Mother Brain's own data file, the files of what she launches, and the patches of her room.</summary>
    /// <param name="states">Every state of the rooms she is in, whose layouts are given the patches.</param>
    private void WriteMotherBrainHerself(IReadOnlyList<(RoomDefinition Room, RoomStateSettings State)> states)
    {
        const string file = "bosses/mother_brain.json", folder = "bosses/mother_brain";
        const string scenes = "res://game/bosses/mother_brain/";
        const string family = AssetFamilyNames.EnemySheetDirectoryName;

        // A frame of her body is her far leg, which the extracted sheet keeps apart, the rest of the old game's
        // sprites over it, and the frame of her body's sheet of the same name over both. She is hurt as her head is,
        // which is the part of her that can be.
        string standing = EnemySheetDefinitions.FrameName(EnemyFrameId.MotherBrainBodyStanding);
        string farLegOfStanding = MotherBrainBodyVisualDefinitions.SecondPictureName(EnemyFrameId.MotherBrainBodyStanding);
        if (!farLegOfStanding.EndsWith(standing, StringComparison.Ordinal) || farLegOfStanding.Length == standing.Length)
            throw new InvalidDataException($"Mother Brain's far leg is kept as {farLegOfStanding}, which is not her frame's name with something before it.");
        // Her body's pictures are a folder of their own, so a change of colours of her body is of them alone.
        EngineSheetPictures pictures = _sheets.CutWithBossBodyAndBehind(_tree, $"{folder}/body", "MotherBrain",
            farLegOfStanding[..^standing.Length], _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.MotherBrainBody)));
        var mother = new EngineEnemy<MotherBrainValues>(_tree, _sheets, file, EnemyDefinitionId.MotherBrainHead, pictures, EngineEnemy.NoPlaces);
        string headSheet = _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.MotherBrainHead));
        EngineSheetPictures head = _sheets.Cut(_tree, family, $"{folder}/head", headSheet);
        Point HeadOffset() => new() { X = head.OffsetX - pictures.OffsetX, Y = head.OffsetY - pictures.OffsetY };

        // Her head, alone of her, shows the cartridge's one flash shade as she is hurt; the rest of her keeps its colours.
        mother.With(v => v.HurtColours = ShadeChange(SuperMetroid.Core.Enemies.Drawing.EnemyShades.HurtFlash.Key, family,
            new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [$"{folder}/head"] = [headSheet] }));
        mother.With(v => v.Colours = MotherBrainColours(folder, headSheet));

        // ---- Her body ----
        static string? BodyCue(MotherBrainBodyCue cue) => cue switch
        {
            MotherBrainBodyCue.SetPose pose => "pose:" + pose.Pose switch
            {
                MotherBrainBodyPose.Standing => "standing",
                MotherBrainBodyPose.Walking => "walking",
                MotherBrainBodyPose.CrouchingTransition => "crouching",
                MotherBrainBodyPose.Crouched => "crouched",
                MotherBrainBodyPose.DeathBeam => "death_beam",
                MotherBrainBodyPose.LeaningDown => "leaning",
                _ => throw new InvalidDataException($"Mother Brain's body takes the pose {pose.Pose}, which this does not know."),
            },
            MotherBrainBodyCue.Move move => $"move:{move.Offset.X}:{move.Offset.Y}",
            MotherBrainBodyCue.StepAndMove step => $"step:{step.Offset.X}:{step.Offset.Y}",
            MotherBrainBodyCue.SpawnHandDust dust => $"hand_dust:{dust.Offset.X}:{dust.Offset.Y}:{DustFile(dust.Dust)}",
            MotherBrainBodyCue.Signal { Kind: MotherBrainBodyCueKind.FireHandBeam } => "fire_hand_beam",
            MotherBrainBodyCue.Signal { Kind: MotherBrainBodyCueKind.AdvanceHandBeamPhase } => "hand_beam_done",
            _ => throw new InvalidDataException($"Mother Brain's body raises {cue}, which this does not know."),
        };
        foreach ((B segment, Animation<B> animation) in MotherBrainAnimations.BodyStartingAt)
        {
            mother.Timeline(EngineSheets.FileName(segment.ToString()),
                WithShapeCues(EngineTimelines.Of(MotherBrainAnimations.BodySegments, animation, mother.Picture, BodyCue)));
        }

        // Where a shot meets her body, for each picture of it: the old game's rectangles of her legs, her trunk and
        // what is above it, each set where that picture has it.
        var shapes = new Dictionary<string, ColliderPoseData>(StringComparer.Ordinal);
        foreach ((EnemyFrameId frame, EnemyCollisionComponent[] components) in MotherBrainCollisionDefinitions.FrameComponents)
        {
            if (frame == EnemyFrameId.MotherBrainBrainHitArea)
                continue;
            string[][] parts = [["RightLeg"], ["Trunk", "Chest"], ["NeckPart", "Arm"], ["LeftLeg"]];
            if (components.Length != parts.Length)
                throw new InvalidDataException($"Mother Brain's body in {frame} is {components.Length} parts, where this knows {parts.Length}.");
            var colliders = new Dictionary<string, Box>(StringComparer.Ordinal);
            for (int part = 0; part < parts.Length; part++)
            {
                EnemyCollisionComponent component = components[part];
                if (component.Hitboxes.Count != parts[part].Length)
                    throw new InvalidDataException($"A part of Mother Brain's body in {frame} is {component.Hitboxes.Count} rectangles, where this knows {parts[part].Length}.");
                for (int box = 0; box < parts[part].Length; box++)
                {
                    EnemyCollisionHitbox hitbox = component.Hitboxes[box];
                    // These take shots alone (her touch goes by her own rule), so each is written as a shot meets it.
                    colliders[parts[part][box]] = EngineEnemy.ShotRect(component.Offset.X + hitbox.Left, component.Offset.Y + hitbox.Top,
                        component.Offset.X + hitbox.Right, component.Offset.Y + hitbox.Bottom);
                }
            }

            shapes[EngineEnemy.PoseName(frame)] = new ColliderPoseData { Colliders = colliders };
        }

        // ---- Her brain and her neck ----
        static string? HeadCue(MotherBrainHeadCue cue) => cue switch
        {
            MotherBrainHeadCue.PlaySound sound => EngineNames.SoundCue(sound.Effect),
            MotherBrainHeadCue.SpawnBomb bomb => $"bomb:{bomb.Afterburns}",
            MotherBrainHeadCue.Signal { Kind: var kind } => kind switch
            {
                MotherBrainHeadCueKind.ShakeBrain => "shake",
                MotherBrainHeadCueKind.SpawnDrool => "drool",
                MotherBrainHeadCueKind.SpawnBigPurpleBreath => "big_breath",
                MotherBrainHeadCueKind.DisableNeckMovement => "neck:off",
                MotherBrainHeadCueKind.EnableNeckMovement => "neck:on",
                MotherBrainHeadCueKind.AimOnionRingsAtSamus => "aim_rings",
                MotherBrainHeadCueKind.AimOnionRingsAtBabyMetroid => "aim_rings_at_baby",
                MotherBrainHeadCueKind.SpawnOnionRing => "ring",
                MotherBrainHeadCueKind.SpawnLaser => "laser",
                MotherBrainHeadCueKind.CountBabyMetroidAttack => "count_baby_attack",
                MotherBrainHeadCueKind.ResetBabyMetroidAttacks => "reset_baby_attacks",
                MotherBrainHeadCueKind.QueueBabyMetroidAttackSound => "baby_attack_sound",
                MotherBrainHeadCueKind.PrepareRainbowBeamCharge => "charge",
                MotherBrainHeadCueKind.SpawnRainbowBeamChargeParticle => "charge_particle",
                MotherBrainHeadCueKind.MaybeHoldNeutralPhase2 => "maybe_hold:" + MotherBrainHeadName(H.NeutralPhase2Hold),
                MotherBrainHeadCueKind.MaybeHoldNeutralPhase3 => "maybe_hold_late:" + MotherBrainHeadName(H.NeutralPhase3Hold),
                MotherBrainHeadCueKind.MaybeDroolAgain => "maybe_drool:" + MotherBrainHeadName(H.DyingDroolBurst),
                _ => throw new InvalidDataException($"Mother Brain's brain raises {kind}, which this does not know."),
            },
            _ => throw new InvalidDataException($"Mother Brain's brain raises {cue}, which this does not know."),
        };
        string HeadPicture(EnemyFrameId frame) => head.Of(EnemySheetDefinitions.FrameName(frame));
        foreach ((H segment, Animation<H> animation) in MotherBrainAnimations.HeadStartingAt)
        {
            TimelineData timeline = EngineTimelines.Of(MotherBrainAnimations.HeadSegments, animation, HeadPicture, HeadCue);
            timeline.Offset = HeadOffset();
            mother.Timeline(MotherBrainHeadName(segment), timeline);
        }

        TimelineData neck = EngineTimelines.Of<EnemyFrameId, NoAnimationCue>(
            [new AnimationBeat<EnemyFrameId, NoAnimationCue>.HeldFrame(MotherBrainVisualDefinitions.NeckJointFrame)], null, HeadPicture, static _ => null);
        neck.Offset = HeadOffset();
        mother.Timeline("neck", neck);

        // ---- What she launches ----
        // A ring grows as it forms: each step gives it its size, twice the old game's reach each way.
        static string? RingCue(MotherBrainEffectCue cue) => cue is MotherBrainEffectCue.SetRadius { Radius: var radius }
            ? $"size:{radius.X * 2}:{radius.Y * 2}"
            : throw new InvalidDataException($"A ring of Mother Brain's raises {cue}, which this does not know.");
        static string? NoEffectCue(MotherBrainEffectCue cue) =>
            throw new InvalidDataException($"Something of Mother Brain's raises {cue}, which this does not know.");
        static string? BreathCue(MotherBrainEffectCue cue) => cue is MotherBrainEffectCue.Signal
        {
            Kind: MotherBrainEffectCueKind.StopMoving or MotherBrainEffectCueKind.EndSmallPurpleBreath or MotherBrainEffectCueKind.Delete,
        }
            // A breath is an effect left where it was; it neither moves nor needs taking away, and the Godot
            // Mother Brain watches for her little breath's end herself.
            ? null
            : throw new InvalidDataException($"A breath of Mother Brain's raises {cue}, which this does not know.");
        static string? HangingCue(MotherBrainEffectCue cue) => cue switch
        {
            MotherBrainEffectCue.Signal { Kind: MotherBrainEffectCueKind.ReleaseDrool } => "fall",
            MotherBrainEffectCue.Signal { Kind: MotherBrainEffectCueKind.DropDrool } => "drop",
            // Its splash is where it landed already.
            MotherBrainEffectCue.Signal { Kind: MotherBrainEffectCueKind.StopMoving } => null,
            MotherBrainEffectCue.Signal { Kind: MotherBrainEffectCueKind.Delete } => "end",
            _ => throw new InvalidDataException($"Something that hangs from Mother Brain raises {cue}, which this does not know."),
        };
        IReadOnlyDictionary<MotherBrainEffectSegment, Animation<MotherBrainEffectSegment>> effects = MotherBrainEffectAnimations.StartingAt;
        string Effect(string name, MotherBrainEffectSegment segment, Func<MotherBrainEffectCue, string?> cue, bool rests = false) =>
            mother.SpawnedTimelineFrom(mother.Spawner, name, MotherBrainEffectAnimations.Segments, effects[segment], cue, rests);
        string explosionSound = EngineNames.SoundOrStop(MotherBrainSoundDefinitions.Explosion.SoundEffect);
        // The burst of a ring or a bomb joins only a queue holding at most two.
        string burstSound = EngineNames.Sound(MotherBrainSoundDefinitions.Explosion);

        // Her rings sit at her mouth, then fly straight; one bursts on Samus and where it leaves the fighting floor.
        mother.Shot("ring", RoomEnemyProjectileKind.MotherBrainOnionRing, (_, shot, projectile) =>
        {
            shot.Speed = EngineNames.Distance(MotherBrainOnionRingDefinitions.Speed);
            shot.Scene = scenes + "mother_brain_ring.tscn";
            projectile.Timeline = Effect("ring", MotherBrainEffectSegment.OnionRing, RingCue, rests: true);
            projectile.PictureOffset = EngineEnemy.NoOffset();
            // The old ring is harmless to the common touch because Mother Brain's own code makes it hurt.
            projectile.DeliversHit = null;
            projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
            projectile.MeetingTarget = ProjectileTarget.Ends;
            projectile.EndingEffect = DustFile(DustExplosionAnimation.SmallExplosion);
            // The old ring is deleted before its explosion is made, which is one more of the things the enemies launch.
            projectile.EndingEffectHoldsPlace = true;
            // It is the old dust and explosions' kind, gone on its first update outside the view the enemies count.
            projectile.EndingEffectStaysWithin = EnemyView.Extent;
            projectile.EndingSound = burstSound;
        });
        mother.ProjectileData("bosses/mother_brain_ring.json", new MotherBrainRingValues
            {
                MouthUpdates = MotherBrainOnionRingDefinitions.MouthWaitUpdates,
                Top = MotherBrainOnionRingDefinitions.ArenaTopY,
                Floor = MotherBrainOnionRingDefinitions.ArenaFloorY,
                ViewRight = MotherBrainOnionRingDefinitions.ScreenRightEdgeX,
                // The shake of one that bursts at the edge of the fighting floor.
                BurstShakeStrength = 2,
                BurstShakeUpdates = 10,
            }.Serialize());

        // The fire a bomb leaves: the middle of it, from which flames race away both ways along the floor.
        static string? FireCue(RidleyFireballCue cue) => cue switch
        {
            RidleyFireballCue.StopMoving => "stop",
            RidleyFireballCue.SpawnHorizontalAfterburns => "flames",
            RidleyFireballCue.Delete => "end",
            _ => throw new InvalidDataException($"The fire a bomb of Mother Brain's leaves raises {cue}, which this does not know."),
        };
        mother.Shot("bomb_flare", RoomEnemyProjectileKind.RidleyAfterburnCenter, (owner, shot, projectile) =>
        {
            shot.Scene = "res://game/bosses/ridley/ridley_flare.tscn";
            // The shot is written to a file named for it; its timeline has a name of its own.
            projectile.Timeline = owner.SpawnedTimeline("bomb_fire", RidleyFireballAnimations.Segments,
                RidleyFireballAnimations.StartingAt[RidleyFireballSegment.HorizontalCenter], FireCue);
            projectile.PictureOffset = EngineEnemy.NoOffset();
            projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
        });
        string flare = mother.ShotFile("bomb_flare");

        // Her bombs bounce along the floor, and Samus's shots pass them by; only the burst of one of Samus's bombs destroys
        // one, which it looks for itself, and then it may leave what her head would.
        mother.Shot("bomb", RoomEnemyProjectileKind.MotherBrainBomb, (_, shot, projectile) =>
        {
            shot.Scene = scenes + "mother_brain_bomb.tscn";
            projectile.Timeline = Effect("bomb", MotherBrainEffectSegment.Bomb, NoEffectCue);
            projectile.PictureOffset = EngineEnemy.NoOffset();
            projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
            if (Drops(RoomEnemyDefinitionCatalog.ById[EnemyDefinitionId.MotherBrainHead].Drops) is { } drops)
                projectile.Drops = drops;
        });
        mother.ProjectileData("bosses/mother_brain_bomb.json", new MotherBrainBombValues
            {
                // The old game gives each flame of the fire the harm of Ridley's fire in the room's area, which is hers.
                Flare = flare,
                FlameDamage = RidleyProjectileDamage.ForArea(SuperMetroid.Core.Progression.AreaId.Tourian),
                DustEffect = DustFile(DustExplosionAnimation.SmallDustCloud),
                ExplosionEffect = DustFile(DustExplosionAnimation.SmallExplosion),
                ExplosionSound = burstSound,
                Floor = MotherBrainBombBounceDefinitions.FloorY,
                RightWall = MotherBrainBombBounceDefinitions.RightWallX,
                FallAcceleration = Pixels.FromNumber(7 / 256.0),
                FallDrag = Pixels.FromNumber(1 / 128.0),
                BounceRise = Pixels.FromWhole(-2),
                BounceSpeed = Pixels.FromNumber(7 / 16.0),
                BounceGravities =
                [
                    Pixels.FromNumber(1 / 16.0), Pixels.FromNumber(1 / 8.0), Pixels.FromNumber(1 / 4.0), Pixels.FromNumber(7 / 16.0),
                    Pixels.FromNumber(11 / 16.0), Pixels.FromNumber(15 / 16.0), Pixels.FromNumber(19 / 16.0), Pixels.FromNumber(23 / 16.0),
                ],
            }.Serialize());

        // The laser from her eye is a Space Pirate's, and hurts as much as she does.
        mother.Shot("laser", RoomEnemyProjectileKind.PirateMotherBrainLaser, (owner, shot, projectile) =>
        {
            PirateLaser(owner, shot, projectile);
            // The Godot Mother Brain sounds it herself.
            shot.Sound = null;
            shot.Speed = Pixels.FromWhole(SpacePirateMotionDefinitions.WalkingFastLaserStep);
        });

        // Her drool hangs from her mouth, lets go, falls and splashes; the sparks of the beam she gathers hang at
        // her head until they are spent.
        string hanging = Effect("drool", MotherBrainEffectSegment.Drool, HangingCue, rests: true);
        string splash = Effect("drool_splash", MotherBrainEffectSegment.DroolHitFloor, HangingCue);
        foreach ((string name, RoomEnemyProjectileKind kind) in new[]
                 {
                     ("drool", RoomEnemyProjectileKind.MotherBrainDrool), ("dying_drool", RoomEnemyProjectileKind.MotherBrainDyingDrool),
                 })
        {
            mother.Shot(name, kind, (_, shot, projectile) =>
            {
                shot.Scene = $"{scenes}mother_brain_{name}.tscn";
                projectile.Timeline = hanging;
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
            });
        }

        mother.Shot("charge_particle", RoomEnemyProjectileKind.MotherBrainRainbowBeamCharging, (_, shot, projectile) =>
        {
            shot.Scene = scenes + "mother_brain_charge_particle.tscn";
            projectile.Timeline = Effect("charge_particle", MotherBrainEffectSegment.RainbowBeamCharging, HangingCue);
            projectile.PictureOffset = EngineEnemy.NoOffset();
            projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
        });
        foreach (string hangs in new[] { "bosses/mother_brain_drool.json", "bosses/mother_brain_dying_drool.json", "bosses/mother_brain_charge_particle.json" })
        {
            mother.ProjectileData(hangs, new MotherBrainDroolValues
                {
                    Floor = MotherBrainFightDefinitions.DroolFloorY,
                    ReleaseDrop = MotherBrainFightDefinitions.DroolReleaseDrop,
                    SplashRise = MotherBrainFightDefinitions.DroolSplashRise,
                    SplashTimeline = splash,
                    Gravity = Pixels.FromNumber(3 / 64.0),
                }.Serialize());
        }

        // The beam from her hand: the glow at her hand and every piece of the beam lays down the next piece, three
        // times over, as its timeline goes.
        static string? HandBeamCue(MotherBrainHandBeamCue cue) => cue switch
        {
            MotherBrainHandBeamCue.SpawnNextBeam => "piece",
            MotherBrainHandBeamCue.Delete => "end",
            _ => throw new InvalidDataException($"The beam from Mother Brain's hand raises {cue}, which this does not know."),
        };
        string handBeam = mother.SpawnedTimeline("hand_beam", MotherBrainHandBeamAnimations.Segments,
            MotherBrainHandBeamAnimations.StartingAt[MotherBrainHandBeamSegment.Stage], HandBeamCue);
        foreach ((string name, RoomEnemyProjectileKind kind) in new[]
                 {
                     ("hand_beam_charge", RoomEnemyProjectileKind.MotherBrainHandBeamCharging), ("hand_beam", RoomEnemyProjectileKind.MotherBrainHandBeamFired),
                 })
        {
            mother.Shot(name, kind, (_, shot, projectile) =>
            {
                shot.Speed = EngineNames.Distance(MotherBrainHandBeamDefinitions.Speed);
                shot.Scene = scenes + "mother_brain_hand_beam.tscn";
                projectile.Timeline = handBeam;
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
            });
        }

        // ---- What her fight and her death do to her room ----
        const string fakeDeath = AssetFamilyNames.RoomObjectMotherBrainFakeDeathVisualDirectoryName;
        static (string Frame, RoomBlockShape Shape) Drawn(RoomObjectDraw draw) => draw switch
        {
            RoomObjectFrameDraw<MotherBrainFakeDeathDraw> change => (
                MotherBrainFakeDeathDrawKeys.Written.Of(change.Frame), MotherBrainFakeDeathObjectDrawDefinitions.Shapes[change.Frame]),
            RoomObjectFrameDraw<MotherBrainFakeDeathDraws.MuralRowDraw> row => (
                $"mural-row-{row.Frame.Row + 1}",
                row.Frame.Shape == MotherBrainMuralRowShape.Border
                    ? MotherBrainFakeDeathObjectDrawDefinitions.MuralBorderRow
                    : MotherBrainFakeDeathObjectDrawDefinitions.MuralInteriorRow),
            _ => throw new InvalidDataException("Mother Brain's room is changed by something that is not one of her own frames."),
        };
        // A pipe that falls clears its cells, and what is left of her tank and the pipes that stood there are gone with them.
        string Gone(int index, MotherBrainTubeDrop drop)
        {
            string patch = Change(MotherBrainTubeGonePatches()[index], drop.Clears);
            foreach ((RoomDefinition room, RoomStateSettings state) in states)
                Layouts.HideFixturesUnder(room, state, patch, [MotherBrainTankRim, EngineLayouts.MotherBrainTubeLeft, EngineLayouts.MotherBrainTubeRight]);
            return patch;
        }

        string Change(string name, RoomObjectSpawnRequest<MotherBrainRoomMutation> change, string? fixture = null)
        {
            TerrainChangeAt(states, name, change.Block, MotherBrainRoomMutationDefinitions.Changes[change.RoomObject], fakeDeath, Drawn, leaves: name, fixture: fixture);
            return name;
        }

        var sealedWall = new List<string>();
        IReadOnlyList<string> sealedWallNames = MotherBrainSealedWallPatches();
        for (int wall = 0; wall < MotherBrainFightDefinitions.SealedWall.Count; wall++)
            sealedWall.Add(Change(sealedWallNames[wall], MotherBrainFightDefinitions.SealedWall[wall]));
        string ceiling = Change(MotherBrainCeilingPatch, MotherBrainTubeCollapseDefinitions.CeilingBlock);
        var mural = new List<string>();
        foreach (MotherBrainMuralRow row in MotherBrainMuralRow.All)
        {
            string name = MotherBrainMuralPatches()[mural.Count];
            TerrainChangeAt(states, name, row.Block, row.Reveal, fakeDeath, Drawn, leaves: name);
            mural.Add(name);
        }

        string escapeDoor = Change(MotherBrainEscapeDoorPatch, new(MotherBrainDeathDefinitions.EscapeDoorBlock, MotherBrainRoomMutation.EscapeDoor), MotherBrainEscapeDoor);

        WriteObjectiveBarriers(states);

        // The pipes of her tank, which fall in turn: those that stand about it are the old game's falling pieces, and
        // those that hang above it the old game's thrown things. Two of the first show the picture they stood as, and none is cut for them.
        string tubeSheet = _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.MotherBrainTubes));
        IReadOnlyCollection<string> tubeFrames = _sheets.FramesOf(family, tubeSheet);
        EngineSheetPictures tubes = _sheets.CutNamed(_tree, family, $"{folder}/tubes", tubeSheet,
            tubeFrames.Except(TubesFallingAsTheyStood.Values.Select(tube => EnemySheetDefinitions.FrameName(tube.Frame)), StringComparer.Ordinal),
            shade: null, EngineSheets.FileName, regionMaps: true, roomFor: tubeFrames);
        string Piece(MotherBrainTubePiece piece)
        {
            string path = $"{folder}/tube_{EngineSheets.FileName(piece.ToString())}.json";
            Func<EnemyFrameId, string> pictureOf = frame => tubes.Of(EnemySheetDefinitions.FrameName(frame));
            var offset = new Point { X = tubes.OffsetX, Y = tubes.OffsetY };
            if (TubesFallingAsTheyStood.TryGetValue(piece, out (string Thing, EnemyFrameId Frame) stood))
            {
                (string picture, offset) = ShownAsItStands(stood.Thing, states[0].State, family, tubeSheet, EnemySheetDefinitions.FrameName(stood.Frame));
                pictureOf = frame => frame == stood.Frame ? picture
                    : throw new InvalidDataException($"The tube {piece} of Mother Brain's tank falls as {frame}, not as {stood.Frame}.");
            }

            TimelineData timeline = EngineTimelines.Of(MotherBrainTubeAnimations.Segments, MotherBrainTubeAnimations.StartingAt[piece],
                pictureOf, static (NoAnimationCue _) => null);
            timeline.Offset = offset;
            _tree.WriteData(path, timeline.Serialize());
            return path;
        }

        var drops = new List<TubeDropData>();
        for (int index = 0; index < MotherBrainTubeCollapseDefinitions.Drops.Count; index++)
        {
            MotherBrainTubeDrop drop = MotherBrainTubeCollapseDefinitions.Drops[index];
            var listed = new TubeDropData
            {
                Patch = Gone(index, drop),
                Wait = drop is MotherBrainFollowedTubeDrop followed ? followed.WaitAfterUpdates : 0,
            };
            switch (drop)
            {
                case MotherBrainTopTubeDrop top:
                {
                    // A pipe from the top is one of her shots: it falls itself through everything to its floor, ends
                    // there in smoke that holds a place, and its touch knocks Samus back for the damage its kind gives.
                    string name = $"tube_{EngineSheets.FileName(top.Segment.ToString())}";
                    string timeline = mother.SpawnedTimeline(name, MotherBrainTopTubeAnimations.Segments,
                        MotherBrainTopTubeAnimations.StartingAt[top.Segment], static (NoAnimationCue _) => null);
                    mother.Shot(name, top.Kind, (_, shot, projectile) =>
                    {
                        shot.Scene = "res://game/bosses/mother_brain/mother_brain_ceiling_pipe.tscn";
                        projectile.Timeline = timeline;
                        projectile.PictureOffset = EngineEnemy.NoOffset();
                        projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                        projectile.EndingEffect = DustFile(DustExplosionAnimation.Smoke);
                        projectile.EndingEffectHoldsPlace = true;
                        projectile.EndingEffectStaysWithin = EnemyView.Extent;
                    });
                    listed.Shot = name;
                    (listed.X, listed.Y) = (top.Start.X, top.Start.Y);
                    break;
                }

                case MotherBrainBottomTubeDrop bottom:
                    Fallen(listed, bottom.Piece);
                    break;
                case MotherBrainMainTubeDrop:
                    Fallen(listed, MotherBrainTubePiece.Main);
                    listed.Main = true;
                    break;
                default:
                    throw new InvalidDataException("A pipe of Mother Brain's tank falls in a way this does not know.");
            }

            drops.Add(listed);
        }

        mother.ProjectileData("bosses/mother_brain_ceiling_pipe.json", new MotherBrainCeilingPipeValues
            {
                Gravity = EngineNames.Number(MotherBrainTubeCollapseDefinitions.TubeGravity),
                Floor = MotherBrainTubeCollapseDefinitions.CeilingTubeFloorY,
            }.Serialize());

        void Fallen(TubeDropData listed, MotherBrainTubePiece piece)
        {
            Position16<RoomPixels> at = MotherBrainFallingTubePopulationDefinitions.Positions[piece];
            MotherBrainFallingTubeDefinition body = MotherBrainFallingTubePopulationDefinitions.Bodies[piece];
            listed.Effect = Piece(piece);
            (listed.X, listed.Y) = (at.X, at.Y);
            listed.Floor = body.Floor;

            // A pipe that falls as one of her enemies is solid to Samus as it falls, by its radius.
            (listed.HalfWidth, listed.HalfHeight) = (body.Radius.X, body.Radius.Y);
            if (body.FallWaitUpdates is { } wait)
                listed.Delay = wait;
        }

        static List<Point> Places(IEnumerable<Position16<RoomPixels>> places) =>
            EngineNames.List(places.Select(place => new Point { X = place.X, Y = place.Y }));
        static List<Point> Offsets(IEnumerable<Offset16<RoomPixels>> places) =>
            EngineNames.List(places.Select(place => new Point { X = place.X, Y = place.Y }));
        static List<EdgesData> Rects(IReadOnlyList<EnemyHitboxRectangle> rects) => EngineNames.List(rects.Select(rect => new EdgesData
        {
            Left = rect.Left, Top = rect.Top, Right = rect.Right, Bottom = rect.Bottom,
        }));

        EnemyCollisionHitbox brain = MotherBrainCollisionDefinitions.BrainHitboxes.Single();
        static MotherBrainStaggerData Stagger(string speed, int neckTurn, int pause, bool forward, bool beamRunsOut = false) =>
            new() { Speed = speed, NeckTurn = neckTurn, Pause = pause, Forward = forward, BeamRunsOut = beamRunsOut };

        // Her room's flash as her false death starts: its colours at each image, each shown so many updates and over
        // again, until her brain lands and the room keeps its steady grey. The changes are of her room's own pictures.
        var roomFlash = new MotherBrainFlashData
        {
            Images = EngineNames.List(MotherBrainRoomFlashImage.All.Select(
                image => ShadeChange(MotherBrainShades.Flash(image).Key, RoomPlacesOf(EnemyDefinitionId.MotherBrainBody)))),
            ImageUpdates = MotherBrainRoomFlashDefinitions.FlashImageTicks,
            Grey = ShadeChange(MotherBrainShades.FinalRoom.Key, RoomPlacesOf(EnemyDefinitionId.MotherBrainBody)),
        };
        // Her room's lights: out as the giant Metroid is struck its last, and each step of their coming back,
        // the last of which stays. The changes are of her room's own pictures, its blocks and what lies behind.
        var roomLights = new MotherBrainLightsData
        {
            Out = ShadeChange(MotherBrainShades.LightsOut.Key, RoomPlacesOf(EnemyDefinitionId.MotherBrainBody)),
            Back = EngineNames.List(MotherBrainFadeDefinitions.RecoveryLights.Images.Select(
                image => ShadeChange(MotherBrainShades.Fade(image).Key, RoomPlacesOf(EnemyDefinitionId.MotherBrainBody)))),
        };
        // Her room's relay shows them, a step on each word it is told: the same changes, written to the room's own files.
        WriteToldColourSteps(MotherBrainRoomFlashFile, [.. roomFlash.Images, roomFlash.Grey]);
        WriteToldColourSteps(MotherBrainRoomLightsFile, [roomLights.Out, .. roomLights.Back]);

        mother.BodyColliders("Body")
            // Her brain's hurtbox, written as a shot meets the old box: a pixel more at its left and top.
            .Collider("Brain", brain.Left - 1, brain.Top - 1, brain.Right - brain.Left + 1, brain.Bottom - brain.Top + 1)
            .With(v => v.FirstPhaseHealth = MotherBrainFightDefinitions.FirstPhaseHealth)
            .With(v => v.SecondPhaseHealth = MotherBrainFightDefinitions.SecondPhaseHealth)
            .With(v => v.ThirdPhaseHealth = MotherBrainFightDefinitions.ThirdPhaseHealth)
            .With(v => v.FullStrengthHealth = MotherBrainFightDefinitions.FullStrengthHealth)
            .With(v => v.HurtSound = EngineNames.Sound(EnemySound.ShotMotherBrain))
            .With(v => v.ExplosionSound = explosionSound)
            .With(v => v.DustEffect = DustFile(DustExplosionAnimation.SmallDustCloud))
            .With(v => v.BigDustEffect = DustFile(DustExplosionAnimation.ShortBigDustCloud))
            .With(v => v.ExplosionEffect = DustFile(DustExplosionAnimation.SmallExplosion))
            .With(v => v.SmokeEffect = DustFile(DustExplosionAnimation.Smoke))
            .With(v => v.BigExplosionEffect = DustFile(DustExplosionAnimation.BigExplosion))
            .With(v => v.FakeDeathGreyStepUpdates = MotherBrainWaitDefinitions.FakeDeathGreyStepUpdates)
            .With(v => v.FromGreyStepUpdates = MotherBrainWaitDefinitions.FromGreyStepUpdates)
            .With(v => v.DrainedGreyStepUpdates = MotherBrainFightDefinitions.GreyStepUpdates)
            .With(v => v.AscentDustSound = EngineNames.Sound(MotherBrainSoundDefinitions.AscentDust))
            .With(v => v.HandBeamSound = EngineNames.Sound(MotherBrainSoundDefinitions.HandBeam))
            .With(v => v.LaserSound = EngineNames.Sound(EnemySoundEffectDefinitions.PirateMotherBrainLaserSound))
            .With(v => v.ChargeSound = EngineNames.Sound(MotherBrainSoundDefinitions.RainbowBeamCharge))
            .With(v => v.ChargeStopSound = EngineNames.SoundOrStop(EnemySoundStop.Any))
            .With(v => v.RainbowBeamSound = EngineNames.Sound(MotherBrainSoundDefinitions.StartRainbowDrain))
            .With(v => v.RainbowBeamStopSound = EngineNames.SoundOrStop(MotherBrainSoundDefinitions.StopRainbowDrain))
            .With(v => v.AttackCrySound = EngineNames.Sound(MotherBrainSoundDefinitions.AttackCry))
            .With(v => v.SmallBreathEffect = Effect("breath_small", MotherBrainEffectSegment.PurpleBreathSmall, BreathCue))
            .With(v => v.BigBreathEffect = Effect("breath_big", MotherBrainEffectSegment.PurpleBreathBig, BreathCue))
            .With(v => v.SamusStandsEnergy = MotherBrainLateFightDefinitions.SamusStandsInBeamHealth)
            .With(v => v.FinishOffEnergy = MotherBrainLateFightDefinitions.FinishOffSamusHealth)
            // Her neck: where its joints lie along it, and how fast it turns, in 256ths of a step of angle an update.
            .With(v => v.NeckLowerLengths = [2, 10, 20])
            .With(v => v.NeckUpperLengths = [10, 20])
            .With(v => v.DroolMouthPoints = [At(14, 18), At(8, 23), At(10, 19), At(11, 25), At(12, 18), At(6, 20)])
            .With(v => v.NeckSteady = 256)
            .With(v => v.MouthFromHead = At(10, 16))
            .With(v => v.NeckSlow = 64)
            .With(v => v.NeckRising = 80)
            .With(v => v.NeckQuick = 512)
            .With(v => v.NeckFast = 1280)
            .With(v => v.NeckTakenAback = 1792)
            .With(v => v.NeckRecoil = 2304)
            .With(v => v.NeckDyingDrool = 128)
            .With(v => v.NeckBobbing = 128)
            .With(v => v.MostBrainSwitches = 16)
            // The stages of her stagger as the Metroid drains her: each speed forward and then back, slower and slower.
            .With(v => v.Staggers =
            [
                Stagger("really_fast", 1280, 16, forward: true), Stagger("really_fast", 1280, 16, forward: false),
                Stagger("medium", 512, 32, forward: true), Stagger("medium", 512, 32, forward: false),
                Stagger("slow", 192, 48, forward: true), Stagger("slow", 192, 48, forward: false),
                Stagger("really_slow", 64, 64, forward: true, beamRunsOut: true), Stagger("really_slow", 64, 64, forward: false),
            ])
            // Where Samus is thrown to and held by the great beam, and how narrow and wide the beam gets.
            .With(v => v.BeamWallX = 235)
            .With(v => v.BeamCeiling = 48)
            .With(v => v.BeamFloor = 192)
            .With(v => v.BeamMiddleY = 124)
            .With(v => v.BeamNarrowest = 4)
            .With(v => v.BeamWidest = 24)
            .With(v => v.BeamWidening = 3)
            .With(v => v.TopTubeDustBelow = 8)
            .With(v => v.TubeSmokeAcross = [-8, 2, -4, 6])
            .With(v => v.HyperBeamCost = 266)
            .With(v => v.CorpseRows = 48)
            .With(v => v.CorpseDustEffect = DustFile(DustExplosionAnimation.CorpseDustCloud))
            // The dust of her rotting corpse joins only a queue holding at most two.
            .With(v => v.CorpseDustSound = EngineNames.Sound(EnemySound.LiquidDamage, SoundRequestPriority.Low))
            .With(v => v.DoorFragmentEffect = Effect("door_fragment", MotherBrainEffectSegment.EscapeDoorParticle, NoEffectCue))
            .With(v => v.Shapes = shapes)
            .With(v => v.Contacts = new(StringComparer.Ordinal)
            {
                ["body"] = Rects(MotherBrainContactHitboxDefinitions.Parts[MotherBrainContactPart.Body]),
                ["brain"] = Rects(MotherBrainContactHitboxDefinitions.Parts[MotherBrainContactPart.Brain]),
                ["neck"] = Rects(MotherBrainContactHitboxDefinitions.Parts[MotherBrainContactPart.Neck]),
            })
            .With(v => v.TubeDrops = drops)
            .With(v => v.FakeDeathBlastEvery = 9)
            .With(v => v.FakeDeathExplosions = Places(MotherBrainTubeCollapseDefinitions.FakeDeathExplosionPositions))
            .With(v => v.AscentDust = Places(MotherBrainAscentDustDefinitions.DustPositions))
            .With(v => v.SealedWallDust = Places(MotherBrainFightDefinitions.SealedWallDust))
            .With(v => v.SealedWallPatches = sealedWall)
            .With(v => v.MuralPatches = mural)
            .With(v => v.CeilingPatch = ceiling)
            .With(v => v.BeamBlastEvery = 9)
            .With(v => v.RainbowExplosions = Offsets(MotherBrainBeamDefinitions.ExplosionOffsets))
            .With(v => v.DeathExplosions = EngineNames.List(MotherBrainDeathExplosionDefinitions.Groups.Select(group => Offsets(group.Mixed))))
            .With(v => v.EscapeDoorDust = Places(MotherBrainDeathDefinitions.EscapeDoorDustPositions))
            .With(v => v.EscapeDoorFragments = EngineNames.List(MotherBrainDoorFragmentDefinitions.Fragments.Select(piece => new DoorFragmentData
            {
                Down = piece.Offset.Y,
                Rise = EngineNames.Distance(piece.Velocity.Y),
            })))
            // The way out opens at the terrain's own turn of the update she blows it up on, after Samus's move: the
            // cartridge's escape door is a room object her step asks for.
            .With(v => v.EscapeDoorChange = new() { Steps = [new() { Patch = escapeDoor }] })

            // Her room's acid: up as her body is set up, and drained as her false death starts the room's flash. Her
            // fight gives it where to go, how fast and after how long; her room's own effect only has it at rest.
            .With(v => v.Liquid = new()
            {
                Rise = MotherBrainAcidRise(),
                Drain = MotherBrainAcidDrain(),
            })

            // Her room's flash and its lights, which she keeps as her values give them; her room's relay shows them.
            .With(v => v.RoomFlash = roomFlash)
            .With(v => v.RoomLights = roomLights)
            // The amounts of her fight: its places, waits, speeds and chances, each as the cartridge has it.
            .With(v => v.ShotWalkCost = 256)
            .With(v => v.FootfallShakeStrength = 1)
            .With(v => v.FootfallShakeUpdates = 4)
            .With(v => v.FakeDeathSamusX = 236)
            .With(v => v.HeadFromNeck = At(0, -21))
            .With(v => v.BreathFromHead = At(6, 16))
            .With(v => v.NeckLowerBobLowest = 40)
            .With(v => v.NeckLowerBobHighest = 144)
            .With(v => v.NeckLowerLowered = 48)
            .With(v => v.NeckLowerRaised = 144)
            .With(v => v.NeckBobCeiling = 60)
            .With(v => v.NeckUpperLead = 8)
            .With(v => v.NeckUpperBobLowest = 32)
            .With(v => v.NeckUpperLowered = 32)
            .With(v => v.HeadLevelBelow = 4)
            .With(v => v.ShoulderFromBody = At(32, -50))
            .With(v => v.PushTurnsBackAbove = 192)
            .With(v => v.BodyFrontAcross = 24)
            .With(v => v.StretchUpdates = 257)
            .With(v => v.StretchBobUpdates = 65)
            .With(v => v.LaserFiredUpdates = 17)
            .With(v => v.AttackRestUpdates = 64)
            .With(v => v.BombThrownUpdates = 45)
            .With(v => v.LaserAimUpdates = 5)
            .With(v => v.FullStrengthAttackChance = 4096)
            .With(v => v.WornPaceChance = 8192)
            .With(v => v.WornAttackChance = 40960)
            .With(v => v.WalkCreditStart = 1)
            .With(v => v.BackWallX = 48)
            .With(v => v.PaceCredit = 6)
            .With(v => v.WalkCreditForStep = 256)
            .With(v => v.PaceStepChance = 4032)
            .With(v => v.WalkCreditAfterStep = 128)
            .With(v => v.FrontWallX = 128)
            .With(v => v.AirborneRingsChance = 128)
            .With(v => v.BombChance = 128)
            .With(v => v.LevelWithin = 32)
            .With(v => v.LevelNeutralChance = 16)
            .With(v => v.LevelRingsChance = 32)
            .With(v => v.LevelLaserChance = 208)
            .With(v => v.EvenChoiceSpan = 64)
            .With(v => v.BombBackOffChance = 65408)
            .With(v => v.BombShortBackOffChance = 24576)
            .With(v => v.BombShortBackOffX = 96)
            .With(v => v.BombLongBackOffX = 64)
            .With(v => v.BackOfRoomX = 40)
            .With(v => v.HandFromBody = At(64, -48))
            .With(v => v.HandBeamTop = 34)
            .With(v => v.HandBeamFloor = 206)
            .With(v => v.HandBeamLeft = 2)
            .With(v => v.HandBeamRight = 238)
            .With(v => v.HandBeamBurstShakeStrength = 2)
            .With(v => v.HandBeamBurstShakeUpdates = 10)
            .With(v => v.BrainShakeUpdates = 50)
            .With(v => v.EyeFromHead = At(16, 4))
            .With(v => v.BombFromHead = At(12, 16))
            .With(v => v.BombThrowAcross = Pixels.FromNumber(7 / 8.0))
            .With(v => v.BombThrowDown = Pixels.FromWhole(1))
            .With(v => v.HoldLookChance = 15)
            .With(v => v.LateHoldLookChance = 3776)
            .With(v => v.DroolAgainChance = 4064)
            .With(v => v.RingAimLowest = 16)
            .With(v => v.RingAimHighest = 72)
            .With(v => v.RingAimBehind = 192)
            .With(v => v.SealedPauseUpdates = 65)
            .With(v => v.LockedPauseUpdates = 33)
            .With(v => v.MusicPauseUpdates = 13)
            .With(v => v.UnlockedPauseUpdates = 9)
            .With(v => v.FakeDeathSmokeChance = 16384)
            .With(v => v.TubeGravity = EngineNames.Distance(MotherBrainTubeCollapseDefinitions.TubeGravity))
            .With(v => v.MainTubeHiddenBelow = 244)
            .With(v => v.BrainAboveMainTube = 56)
            .With(v => v.BrainFloor = 196)
            .With(v => v.TubeSmokeEvery = 9)
            .With(v => v.TubeSmokeY = 208)
            .With(v => v.BrainLandsShakeStrength = 3)
            .With(v => v.BrainLandsShakeUpdates = 32)
            .With(v => v.LandedLowerNeck = 72)
            .With(v => v.LandedUpperNeck = 80)
            .With(v => v.MuralRowsAnUpdate = 2)
            .With(v => v.SuspenseUpdates = 129)
            .With(v => v.BeforeHeadShowsUpdates = 33)
            .With(v => v.HeadShownUpdates = 12)
            .With(v => v.BeforeRisingUpdates = 257)
            .With(v => v.RisingShakeStrength = 1)
            .With(v => v.RisingShakeUpdates = 256)
            .With(v => v.RiseEvery = 4)
            .With(v => v.RiseStep = 2)
            .With(v => v.RisenPauseUpdates = 24)
            .With(v => v.MostBabyAttacksCounted = 12)
            .With(v => v.SilentBabyAttack = 11)
            .With(v => v.BeamBobUpdates = 257)
            .With(v => v.BeamChargeUpdates = 257)
            .With(v => v.BeamWeaponsWait = 8)
            .With(v => v.BeamAimUpdates = 17)
            .With(v => v.PinnedShakeStrength = 3)
            .With(v => v.PinnedShakeUpdates = 8)
            .With(v => v.BeamDrainUpdates = 300)
            .With(v => v.BeamDrainShakeStrength = 3)
            .With(v => v.BeamDrainShakeUpdates = 299)
            .With(v => v.BeamDrift = Pixels.FromNumber(1 / 4.0))
            .With(v => v.BeamLetGoAcross = Pixels.FromWhole(-1))
            .With(v => v.AfterBeamUpdates = 129)
            .With(v => v.FinishOffStep = 16)
            .With(v => v.BeamPush = Pixels.FromWhole(16))
            .With(v => v.BeamDrain = 2)
            .With(v => v.BeamDrainProtected = 1)
            .With(v => v.BeamMissilesEvery = 4)
            .With(v => v.BeamFallDrag = Pixels.FromNumber(1 / 128.0))
            .With(v => v.BeamFallGravity = Pixels.FromNumber(3 / 32.0))
            .With(v => v.BeamMouthFromHead = At(14, 5))
            .With(v => v.BeamLength = 512)
            .With(v => v.BeamColours = 12)
            // The great beam as the Godot game draws it, a light of its own (#4711).
            .With(v => v.BeamLampsAt = [40f, 110f, 190f])
            .With(v => v.BeamLampEnergy = 2.4f)
            .With(v => v.BeamCovers = 0.7f)
            .With(v => v.BeamNarrowestLamp = 24f)
            .With(v => v.BeamLightThrow = 6f)
            .With(v => v.DeathBurstingUpdates = 129)
            .With(v => v.DeathStumbleX = 96)
            .With(v => v.HeadHangsUpdates = 33)
            .With(v => v.DeathFadeStepUpdates = MotherBrainLateFightDefinitions.BodyFadeStepUpdates)
            .With(v => v.LastBurstsUpdates = 17)
            .With(v => v.BrainFallGravity = Pixels.FromNumber(1 / 8.0))
            .With(v => v.BrainDropsShakeStrength = 1)
            .With(v => v.BrainDropsShakeUpdates = 20)
            .With(v => v.BrainSettlesUpdates = 6)
            .With(v => v.BrainLiesUpdates = 33)
            .With(v => v.CorpseTipsUpdates = 257)
            .With(v => v.EscapeMusicPauseUpdates = 21)
            .With(v => v.MixedBurstEvery = 9)
            .With(v => v.BurstEvery = 17)
            .With(v => v.EarlyBurstPlaces = 2)
            .With(v => v.BurstBlastChance = 2)
            .With(v => v.BurstSmokeChance = 7)
            .With(v => v.CorpseDustFromHead = At(-16, 16))
            .With(v => v.CorpseDustSoundEvery = 8)
            .With(v => v.TakenAbackUpdates = 49)
            .With(v => v.SlumpedUpdates = 65)
            .With(v => v.StaggerForwardX = 72)
            .With(v => v.BeforeAlarmUpdates = 7)
            .With(v => v.AlarmStartUpdates = 2)
            .With(v => v.AlarmShakeStrength = 2)
            .With(v => v.EscapeDoorBurstUpdates = 33)
            .With(v => v.EscapeDoorBurstEvery = 5)
            .With(v => v.EscapeDoorSmokeChance = 16384)
            .With(v => v.FragmentDrag = Pixels.FromNumber(1 / 16.0))
            .With(v => v.FragmentGravity = Pixels.FromNumber(1 / 8.0))
            .With(v => v.FragmentDustAbove = 4)
            .With(v => v.FragmentSpeedAcross = 5)
            .With(v => v.FragmentFlightUpdates = 33)
            .With(v => v.AdmireUpdates = 17)
            .With(v => v.LastStretchUpdates = 257)
            .With(v => v.BeforeBabyUpdates = 4)
            .With(v => v.LastBeamChargeUpdates = 257)
            .With(v => v.ToyRings = 4)
            .With(v => v.ToyEnergyMargin = 20)
            .With(v => v.ToyWatchChance = 4000)
            .With(v => v.PostureEvery = 32)
            .With(v => v.ToyBombChance = 4080)
            .With(v => v.PostureKeptChance = 192)
            .With(v => v.LastFormPauseUpdates = 33)
            .With(v => v.LastFormRetreat = 14)
            .With(v => v.LastFormAttackChance = 32768)
            .With(v => v.LastFormBombChance = 128)
            .With(v => v.LastFormRestUpdates = 65)
            .With(v => v.LastFormCredit = 32)
            .With(v => v.LastFormAdvance = 1)
            .With(v => v.WalkCreditAfterRetreat = 64)
            .With(v => v.RecoilRecoveryUpdates = 17)
            .With(v => v.RecoilUpdates = 12)
            .With(v => v.LifelessUpdates = 769)
            .With(v => v.BeforeColoursReturnUpdates = 225)
            .With(v => v.WakingUpdates = 17)
            .With(v => v.WakeStretchUpdates = 129)
            .With(v => v.BabyApproachX = 80)
            .With(v => v.BabyAttackChance = 32768)
            .With(v => v.BabyAttackRestUpdates = 65)
            .With(v => v.LastBabyAttackX = 64)
            .With(v => v.StumbleBack = 1)
            .Write();
    }

    /// <summary>
    /// Mother Brain's colours as her fight changes them, each a change of the colours of her pictures: those of her
    /// brain and neck, under <paramref name="folder"/>'s "head", and those of her body, under its "body", whose
    /// pictures are her body drawn as the room's background with the legs the cartridge draws as sprites over it.
    /// Each shade the cartridge loads into the rows of her sprites alone changes only what the sprites' sheets draw;
    /// one it loads into her body as well changes what her body's sheet draws too. Each writes every colour it sets,
    /// even as pictured, as her fight lays them one over another.
    /// </summary>
    /// <param name="folder">The folder of the tree both sets of her pictures are in.</param>
    /// <param name="headSheet">The sheet her brain and neck were cut from.</param>
    /// <exception cref="InvalidDataException">A shade changes a colour of one region of her body, whose pictures have no map of regions.</exception>
    private MotherBrainColoursData MotherBrainColours(string folder, string headSheet)
    {
        const string sprites = AssetFamilyNames.EnemySheetDirectoryName, bodyLayer = AssetFamilyNames.BossBodySheetDirectoryName;
        string head = $"{folder}/head", body = $"{folder}/body";
        IReadOnlyList<(string Family, string Sheet)> headSheets = [(sprites, headSheet)],
            bodySprites = [(sprites, _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.MotherBrainBody)))],
            bodySheets = [.. bodySprites, (bodyLayer, _sheets.SheetNamed(bodyLayer, "BossBody.MotherBrain"))];
        // Her body's pictures lay its sprites and the room's layer it is drawn in together; a shade the old game shows in
        // the sprites' colours alone leaves the layer's as they are.
        var ofSprites = new Dictionary<string, (IReadOnlyList<(string Family, string Sheet)> Laid, IReadOnlyList<(string Family, string Sheet)> Shaded)>(StringComparer.Ordinal)
        {
            [head] = (headSheets, headSheets),
            [body] = (bodySheets, bodySprites),
        };
        var ofAll = new Dictionary<string, (IReadOnlyList<(string Family, string Sheet)> Laid, IReadOnlyList<(string Family, string Sheet)> Shaded)>(StringComparer.Ordinal)
        {
            [head] = (headSheets, headSheets),
            [body] = (bodySheets, bodySheets),
        };

        ColourChangeData Colours(SuperMetroid.Core.Assets.PictureShade shade,
            IReadOnlyDictionary<string, (IReadOnlyList<(string Family, string Sheet)> Laid, IReadOnlyList<(string Family, string Sheet)> Shaded)> places) =>
            LaidTogetherShadeChange(shade.Key, places, keepsUnchanged: true);

        List<ColourChangeData> Fade(MotherBrainFade fade,
            IReadOnlyDictionary<string, (IReadOnlyList<(string Family, string Sheet)> Laid, IReadOnlyList<(string Family, string Sheet)> Shaded)> places) =>
            EngineNames.List(fade.Images.Select(image => Colours(MotherBrainShades.Fade(image), places)));

        return new MotherBrainColoursData
        {
            PhaseTwo = Colours(MotherBrainShades.PhaseTwo, ofSprites),
            FakeDeathToGrey = Fade(MotherBrainFadeDefinitions.FakeDeathToGrey, ofSprites),
            FakeDeathFromGrey = Fade(MotherBrainFadeDefinitions.FakeDeathFromGrey, ofSprites),
            Rainbow = EngineNames.List(MotherBrainRainbowImage.All.Select(image => Colours(MotherBrainShades.Rainbow(image), ofAll))),
            DrainedRainbow = MotherBrainRainbowImage.Drained.Step,
            Restored = Colours(MotherBrainShades.Restored, ofAll),
            ToGrey = Fade(MotherBrainFadeDefinitions.DrainToGrey, ofAll),
            FromGrey = Fade(MotherBrainFadeDefinitions.RevivalFromGrey, ofAll),
            Health = EngineNames.List(MotherBrainHealthBandDefinitions.HighestFirst.Select(band => new MotherBrainHealthColoursData
            {
                Least = band.MinimumHealth,
                Colours = Colours(MotherBrainShades.Health(band), ofAll),
            })),
            Death = Fade(MotherBrainFadeDefinitions.DeathBody, ofAll),
            Corpse = Fade(MotherBrainFadeDefinitions.CorpseFade, ofSprites),
        };
    }

    /// <summary>
    /// Gives every step of one of the timelines of Mother Brain's body that shows a picture the cue that puts the
    /// rectangles of her body where that picture has them, ahead of the step's other cues.
    /// </summary>
    /// <param name="timeline">The timeline, changed in place and given back.</param>
    private static TimelineData WithShapeCues(TimelineData timeline)
    {
        foreach (TimelineStepData step in timeline.Steps)
        {
            string picture = step.Picture ?? "";
            if (picture.Length == 0)
                continue;
            string name = picture[(picture.LastIndexOf('/') + 1)..picture.LastIndexOf('.')];
            step.Cues = Prepended("shape:" + name, step.Cues);
        }

        return timeline;
    }

    /// <summary>Writes the giant Metroid that comes to Samus's aid against Mother Brain.</summary>
    private void WriteMotherBrainBaby()
    {
        var baby = Enemy<MotherBrainBabyValues>("bosses/mother_brain_baby.json", EnemyDefinitionId.BabyMetroidCutscene);
        string Picture(BabyMetroidFrame frame) => baby.Picture(BabyMetroidVisualDefinitions.ShownFrames.Of(frame));
        foreach ((MotherBrainBabySegment segment, Animation<MotherBrainBabySegment> animation) in MotherBrainBabyAnimations.StartingAt)
        {
            baby.Timeline(EngineSheets.FileName(segment.ToString()),
                EngineTimelines.Of(MotherBrainBabyAnimations.Segments, animation, Picture, static (NoAnimationCue _) => null));
        }

        // It is as big, for what Mother Brain's rings and Samus meet, as the old one's own measure of it.
        int across = BabyMetroidCutsceneState.XHitboxRadius, down = BabyMetroidCutsceneState.YHitboxRadius;
        static MotherBrainBabyLegData Leg(int x, int y, Pixels kick) => new() { X = x, Y = y, Kick = kick };

        baby.Collider("Body", -across, -down, across * 2, down * 2)
            .Collider("Hurtbox", -across, -down, across * 2, down * 2)
            // The way it takes to Samus: each place, and what turns it about when it strays out of view on the way.
            .With(v => v.Route =
            [
                Leg(160, 120, Pixels.FromNumber(1 / 16.0)), Leg(304, 122, Pixels.FromNumber(1 / 16.0)),
                Leg(192, 64, Pixels.FromNumber(1 / 16.0)), Leg(192, 112, Pixels.FromNumber(1 / 16.0)),
                Leg(224, 128, Pixels.FromNumber(1 / 16.0)), Leg(205, 144, Pixels.FromNumber(1 / 32.0)),
                Leg(204, 160, Pixels.FromNumber(1 / 32.0)), Leg(203, 176, Pixels.FromNumber(1 / 32.0)),
            ])
            .With(v => v.ReleaseDust = [At(-16, -8), At(0, -16), At(16, -8)])
            .With(v => v.DeathBlastEvery = 5)
            .With(v => v.DeathScatter =
            [
                At(-20, 20), At(16, -30), At(30, -3), At(14, -13), At(-2, 18),
                At(-2, -32), At(-31, 8), At(-4, -10), At(19, 19), At(-24, -24),
            ])
            .With(v => v.OnHerHead = At(0, -24))
            .With(v => v.OnSamus = At(0, -20))
            .With(v => v.GentleKick = Pixels.FromNumber(1 / 16.0))
            .With(v => v.HardKick = Pixels.FromWhole(4))
            .With(v => v.Reach = 36)
            .With(v => v.CrySound = EngineNames.Sound(BabyMetroidSoundDefinitions.DrainCry))
            .With(v => v.RemorseCrySound = EngineNames.Sound(BabyMetroidSoundDefinitions.RemorseCry))
            .With(v => v.DeathSound = EngineNames.Sound(RoomSound.BabyMetroidDeath))
            .With(v => v.HealSound = EngineNames.Sound(RoomSound.IncrementalEnergy))
            .With(v => v.ExplosionSound = EngineNames.Sound(MotherBrainSoundDefinitions.Explosion))
            .With(v => v.DustEffect = DustFile(DustExplosionAnimation.SmallDustCloud))
            .With(v => v.ExplosionEffect = DustFile(DustExplosionAnimation.SmallExplosion))
            .With(v => v.ShieldingHealth = BabyMetroidCutsceneDefinitions.ArrivalHealth)
            // Its colours as it arrives, and each step of its fade to black over them, each setting every colour it
            // sets, even as pictured, as the fade is laid over the arrival's.
            .With(v => v.Colours = new()
            {
                Arrived = ShadeChange(MotherBrainShades.BabyArrives.Key, AssetFamilyNames.EnemySheetDirectoryName, baby.Places, keepsUnchanged: true),
                Fade = EngineNames.List(MotherBrainFadeDefinitions.BabyFade.Images.Select(image => ShadeChange(
                    MotherBrainShades.Fade(image).Key, AssetFamilyNames.EnemySheetDirectoryName, baby.Places, keepsUnchanged: true))),
            })
            // The amounts of what it does: its places, waits, speeds and chances, each as the cartridge has it.
            .With(v => v.ArrivalWaitUpdates = 249)
            .With(v => v.RingShakeUpdates = 16)
            .With(v => v.RingFlashUpdates = 16)
            .With(v => v.FadesBelow = 128)
            .With(v => v.FadeStepUpdates = BabyMetroidCutsceneDefinitions.FadeToBlackStepUpdates)
            .With(v => v.DrawnGently = 16)
            .With(v => v.NearEnough = 4)
            .With(v => v.StareLeftOfSamus = 4)
            .With(v => v.StareY = 96)
            .With(v => v.RightEdge = At(272, 64))
            .With(v => v.ChargeStart = At(305, 160))
            .With(v => v.ChargeHealth = 79)
            .With(v => v.ChargeAim = At(290, 128))
            .With(v => v.ChargeAimDraw = 6)
            .With(v => v.ChargeAtHead = At(0, -32))
            .With(v => v.ChargeDraw = 4)
            .With(v => v.FatalBlowUpdates = 17)
            .With(v => v.FatalBlowLift = Pixels.FromNumber(1 / 256.0))
            .With(v => v.BeforeThemeUpdates = 57)
            .With(v => v.BeforeSamusHeldUpdates = 13)
            .With(v => v.SinkDrag = Pixels.FromNumber(1 / 8.0))
            .With(v => v.SinkGravity = Pixels.FromNumber(1 / 128.0))
            .With(v => v.AfterFadeUpdates = 132)
            .With(v => v.GlowUpdates = 177)
            .With(v => v.SwoopSpeedStep = Pixels.FromNumber(1 / 8.0))
            .With(v => v.SwoopHeading = 216)
            .With(v => v.SwoopSpeed = Pixels.FromWhole(10))
            .With(v => v.CurveUpdates = 11)
            .With(v => v.CurveTurn = 384)
            .With(v => v.CurveHeading = 176)
            .With(v => v.CurveSpeed = Pixels.FromWhole(10))
            .With(v => v.FaceUpdates = 10)
            .With(v => v.FaceTurn = 1536)
            .With(v => v.FaceHeading = 130)
            .With(v => v.FaceSpeed = Pixels.FromWhole(14))
            .With(v => v.OnHeadNearEnough = 8)
            .With(v => v.HeadClosingGain = Pixels.FromWhole(2))
            .With(v => v.HoldsOnUpdates = 65)
            .With(v => v.LetGoUpdates = 33)
            .With(v => v.RemorseCryChance = 4000)
            .With(v => v.HealSoundFromEnergy = 81)
            .With(v => v.HealSoundEvery = 8)
            .With(v => v.HealEachUpdate = 1)
            .With(v => v.LastHealth = 320)
            .With(v => v.GlowWhenWithin = 16)
            .With(v => v.GlowSlowing = 3)
            .With(v => v.GlowSlowest = 10)
            .Write();
    }
}
