using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.EyeDoor;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The eye that guards an eye door, the growth round its door, what it spits and what it sweats.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The scene of the eye's spit, which is a projectile of a class of its own.</summary>
    private const string EyeDoorSpitScene = "res://game/enemies/eye_door/eye_door_spit.tscn";

    /// <summary>The scene of a drop of the eye's sweat.</summary>
    private const string EyeDoorSweatScene = "res://game/enemies/eye_door/eye_door_sweat.tscn";

    /// <summary>
    /// Writes the eye of an eye door. The old game made it of the room's own blocks, so its pictures are written for
    /// every set of graphics a room with one is drawn with. The eye is one sprite and the growth round its door another,
    /// each drawn as it faces left, which the Godot game mirrors for one that faces right (#5573).
    /// </summary>
    /// <exception cref="InvalidDataException">The old game's eye that faces right is not the one that faces left mirrored.</exception>
    private void WriteEyeDoorEye()
    {
        const string directory = AssetFamilyNames.RoomObjectEyeDoorVisualDirectoryName;
        const string file = "enemies/eye_door_eye.json";
        string folder = file[..file.LastIndexOf('.')];
        PlacedSets placed = SetsPlacing("the eye of an eye door", static setup => setup is EyeDoorEyeSetup);
        const int block = EngineRoomObjects.Block;
        (int left, int top, int columns, int rows) = RoomObjects.Bounds(directory, RoomObjectEyeDoorFrames.VisualId(EyeDoorDraws.Of(EyeDoorOrientation.Left, EyeDoorObjectFrame.ClosedEye)));
        if (rows != 1 + EyeDoorDefinitions.EyeExtensionRows)
            throw new InvalidDataException("The eye door's eye is not drawn as tall as the old game makes it.");

        // The Godot game mirrors what faces left to face right: the old game's own drawing of that must be the same.
        void RequireMirrored(string facingLeft, string facingRight)
        {
            foreach (string graphicsSet in placed.Rooms.Keys)
            {
                if (!RoomObjects.DrawsTurned(graphicsSet, directory, facingRight, facingLeft, PictureTurn.FlipX))
                    throw new InvalidDataException($"The eye door's {facingRight} is not its {facingLeft} mirrored in the graphics {graphicsSet}.");
            }
        }

        // The frame of one of the old game's draws as it faces left, which the one that faces right is mirrored, or is itself.
        string FacingLeft(Func<EyeDoorOrientation, RoomObjectDraw> draw)
        {
            string facingLeft = RoomObjectEyeDoorFrames.VisualId(draw(EyeDoorOrientation.Left)), facingRight = RoomObjectEyeDoorFrames.VisualId(draw(EyeDoorOrientation.Right));
            if (facingLeft != facingRight)
                RequireMirrored(facingLeft, facingRight);
            return facingLeft;
        }

        static string WithoutSide(string frame) => frame.StartsWith("left-", StringComparison.Ordinal)
            ? frame["left-".Length..]
            : throw new InvalidDataException($"The eye door's frame {frame} is not named for the side it faces.");

        // The closed blue cap it flashes to as it goes. The eye draws it itself, over the door behind it, as the old
        // eye draws it over the door's own blocks: a cap opened meanwhile does not show between the flashes. A cap is drawn
        // as it faces left, as the eye is, and is mirrored with it.
        string BlueCapPicture()
        {
            if (EyeDoorDraws.BlueCapFacing(EyeDoorOrientation.Left) != ColoredDoorOrientation.Left || EyeDoorDraws.BlueCapFacing(EyeDoorOrientation.Right) != ColoredDoorOrientation.Right)
                throw new InvalidDataException("An eye door flashes to a blue cap that faces another way than it.");
            (int capLeft, int capTop, _, _) = RoomObjects.Bounds(AssetFamilyNames.RoomObjectBlueDoorVisualDirectoryName, "left-closed");
            if ((capLeft, capTop) != (left, top))
                throw new InvalidDataException("The blue cap the eye door flashes to does not start where the eye's pictures do.");
            return CapPicture("blue", new DoorCapShown(DoorCapLook.ClosedSolid, DoorCapShownPaint.Blue));
        }

        // The eye's own frames, and the blue cap it flashes to.
        string EyePicture(EyeDoorObjectFrame frame)
        {
            if (frame == EyeDoorObjectFrame.BlueCap)
                return BlueCapPicture();
            string shown = FacingLeft(side => EyeDoorDraws.Of(side, frame));
            return RoomObjects.Picture(directory, shown, folder, name: WithoutSide(shown), placed: placed);
        }

        // Whether a shot can land on the eye while it shows a frame: only where the old game makes its block one that shots trigger.
        static bool LidUp(EyeDoorObjectFrame frame)
        {
            if (frame == EyeDoorObjectFrame.BlueCap)
                return false;
            bool? up = null;
            foreach (EyeDoorOrientation side in new[] { EyeDoorOrientation.Left, EyeDoorOrientation.Right })
            {
                if (!RoomObjectDrawIdentity.TryFrame(EyeDoorDraws.Of(side, frame), out EyeDoorDraws.Draw draw))
                    throw new InvalidDataException($"The eye door's frame {frame} is not one of its own draws.");
                bool shootable = EyeDoorObjectDrawDefinitions.Collisions[draw].Contains(EyeDoorDefinitions.EyeCollision);
                if (up is not null && up != shootable)
                    throw new InvalidDataException($"The eye door's frame {frame} can be shot from one side and not the other.");
                up = shootable;
            }

            return up!.Value;
        }

        static string? Cue(EyeDoorAction action) => action switch
        {
            EyeDoorAction.Shoot => "shoot",
            EyeDoorAction.SpawnTwoSmoke => "smoke",
            EyeDoorAction.SpawnSweat => "sweat",
            _ => throw new InvalidDataException($"The eye door's animation raises {action}, which this does not know."),
        };

        // As it goes, the old eye has moved to the block above, the door's topmost, and draws from there.
        int destroyedRise = Offset16<RoomBlocks>.OneUp.Y * EngineRoomObjects.Block;

        // One of the eye's sequences: each frame's picture, whether its lid is up, and "done" as it runs out. The door
        // cleared is one drawing for both sides and is shown the same way on both: for an eye that faces right, which is
        // mirrored, it is turned over beforehand.
        TimelineData Sequence(Animation<EyeDoorSegment> animation, int rise = 0, EyeDoorOrientation facing = EyeDoorOrientation.Left)
        {
            (List<IAnimationBeat<EyeDoorObjectFrame, EyeDoorAction>> lead, List<IAnimationBeat<EyeDoorObjectFrame, EyeDoorAction>>? cycle) =
                EngineTimelines.Played(EyeDoorSequenceDefinitions.Segments, animation);
            if (cycle is not null)
                throw new InvalidDataException("One of the eye door's sequences never ends.");
            var steps = new List<TimelineStepData>();
            bool? lidUp = null;
            var pending = new List<string>();
            string shown = "";
            foreach (IAnimationBeat<EyeDoorObjectFrame, EyeDoorAction> beat in lead)
            {
                switch (beat)
                {
                    case AnimationBeat<EyeDoorObjectFrame, EyeDoorAction>.Event raised:
                        if (Cue(raised.Raised) is { } heard)
                            pending.Add(heard);
                        break;
                    case AnimationBeat<EyeDoorObjectFrame, EyeDoorAction>.Frame frame:
                        var cues = new List<string>();
                        bool up = LidUp(frame.Shown);
                        if (lidUp != up)
                            cues.Add(up ? "open" : "shut");
                        lidUp = up;
                        foreach (string raised in pending)
                            cues.Add(raised);
                        pending.Clear();
                        shown = EyePicture(frame.Shown);
                        var step = new TimelineStepData { Picture = shown, Updates = frame.Duration };
                        if (cues.Count > 0)
                            step.Cues = cues;
                        if (rise != 0 && shown.Length > 0)
                            step.Offset = At(0, rise);
                        if (frame.Shown == EyeDoorObjectFrame.OpeningClear && facing == EyeDoorOrientation.Right)
                            step.Turn = (int)PictureTurn.FlipX;
                        steps.Add(step);
                        break;
                    default:
                        throw new InvalidDataException($"The eye door's sequence has a beat this does not know: {beat.GetType().Name}.");
                }
            }

            if (pending.Count > 0)
                throw new InvalidDataException("One of the eye door's sequences raises something after its last frame.");
            // The step it never rests on: reaching it is the sequence running out, and the eye begins its next at once.
            steps.Add(new TimelineStepData { Picture = shown, Updates = 1, Cues = ["done"] });
            return new TimelineData { Steps = steps };
        }

        // The growth round the door, one sprite: its middle part lies on the block above the eye and its bottom part on the
        // one below, with nothing where the eye is.
        string GrowthPicture(EyeDoorPartPose pose)
        {
            string middle = FacingLeft(side => EyeDoorDraws.Of(new EyeDoorPart(EyeDoorBodyPart.Middle, side), pose));
            string bottom = FacingLeft(side => EyeDoorDraws.Of(new EyeDoorPart(EyeDoorBodyPart.Bottom, side), pose));
            string name = WithoutSide(middle).Replace("middle-", "growth-", StringComparison.Ordinal);
            return RoomObjects.Column(directory, [(middle, 0), (bottom, 1 + rows)], folder, name, 1 + rows + 1, placed);
        }

        TimelineData PartTimeline(Animation<EyeDoorPartSegment> animation) =>
            EngineTimelines.Of(EyeDoorSequenceDefinitions.PartSegments, animation, GrowthPicture, static (NoAnimationCue _) => null);

        DustExplosionPlacement scattered = EyeDoorEffectDefinitions.ScatteredSmokePlacement, centred = EyeDoorEffectDefinitions.CenteredSmokePlacement;
        if (centred.XScatter.Width != 0 || centred.YScatter.Width != 0)
            throw new InvalidDataException("The puff of the eye door's destruction is scattered, which the Godot eye's is not.");
        static FinePoint Speed(PixelVelocity<RoomPixels> speed) => new() { X = EngineNames.Distance(speed.X), Y = EngineNames.Distance(speed.Y) };
        static DigitFieldData Field(RandomSampleField field) => new() { From = field.Shift, Digits = field.Width };
        var smoke = new ScatterData
        {
            X = EyeDoorEffectDefinitions.SmokeCentre.X + scattered.Base.X,
            Y = EyeDoorEffectDefinitions.SmokeCentre.Y + scattered.Base.Y,
            Across = Field(scattered.XScatter),
            Down = Field(scattered.YScatter),
        };

        // What it spits forms, takes aim and flies; it bursts on terrain, and a shot destroys it.
        static string? SpitCue(EyeDoorProjectileCue cue) => cue.Kind switch
        {
            EyeDoorProjectileCueKind.AimAtSamus => "aim",
            EyeDoorProjectileCueKind.StartFlight => "fly",
            EyeDoorProjectileCueKind.StopMoving => "stop",
            EyeDoorProjectileCueKind.Delete => "end",
            _ => throw new InvalidDataException($"The eye door's spit raises {cue.Kind}, which this does not know."),
        };

        // Left as an effect, or played as a shot one's end, it only stops and takes itself away, which it does by ending.
        static string? EffectCue(EyeDoorProjectileCue cue) => cue.Kind is EyeDoorProjectileCueKind.StopMoving or EyeDoorProjectileCueKind.Delete
            ? null
            : throw new InvalidDataException($"An effect of the eye door raises {cue.Kind}, which this does not know.");

        string Shared<TSegment>(string timelineFile, UnpausedAnimationSegments<TSegment, EnemyProjectileFrameId, EyeDoorProjectileCue> segments, Animation<TSegment> animation,
            Func<EyeDoorProjectileCue, string?> cue, int rise = 0)
            where TSegment : struct
        {
            (List<IAnimationBeat<EnemyProjectileFrameId, EyeDoorProjectileCue>> lead, List<IAnimationBeat<EnemyProjectileFrameId, EyeDoorProjectileCue>>? cycle) =
                EngineTimelines.Played(segments, animation);
            TimelineData timeline = SharedTimeline(timelineFile, lead, cycle, EnemySheetDefinitions.ProjectileFrameName, cue);
            timeline.Offset!.Y = timeline.Offset!.Y + rise;
            _tree.WriteData(timelineFile, timeline.Serialize());
            return timelineFile;
        }

        const string spitFile = "enemies/eye_door_spit.json";
        string spitFolder = spitFile[..spitFile.LastIndexOf('.')];
        string fired = Shared($"{spitFolder}/fired.json", EyeDoorProjectileAnimations.Segments, EyeDoorProjectileAnimations.StartingAt[EyeDoorProjectileSegment.Fired], SpitCue);
        string burst = Shared($"{spitFolder}/burst.json", EyeDoorProjectileAnimations.Segments, EyeDoorProjectileAnimations.StartingAt[EyeDoorProjectileSegment.Impact], SpitCue);
        string shot = Shared($"{spitFolder}/shot.json", EyeDoorProjectileAnimations.Segments, EyeDoorProjectileAnimations.StartingAt[EyeDoorProjectileSegment.Shot], EffectCue);
        _tree.WriteData(spitFile, new EyeDoorSpitValues { BurstTimeline = burst }.Serialize());

        EnemyProjectileDefinition spit = EnemyProjectileDefinitionCatalog.Definitions[RoomEnemyProjectileKind.EyeDoorProjectile];
        EnemyProjectileDefinition sweat = EnemyProjectileDefinitionCatalog.Definitions[RoomEnemyProjectileKind.EyeDoorSweat];
        // Its sweat falls, and where it meets the floor it leaves a puff a little above.
        string falling = Shared($"{folder}/sweat.json", EyeDoorSweatAnimations.Segments, EyeDoorSweatAnimations.StartingAt[EyeDoorSweatSegment.Falling], SpitCue);
        string splash = Shared($"{folder}/sweat_splash.json", EyeDoorSweatAnimations.Segments, EyeDoorSweatAnimations.StartingAt[EyeDoorSweatSegment.HitFloor], EffectCue,
            -EyeDoorEffectDefinitions.SweatSplashRise);

        static ProjectileData Projectile(EnemyProjectileDefinition old, string timeline) => new()
        {
            // Something of no size still lies somewhere: one pixel.
            Width = Math.Max(1, old.Radius.X * 2),
            Height = Math.Max(1, old.Radius.Y * 2),
            MeetingTarget = old.Properties.HasFlag(EnemyProjectilePropertyFlags.PersistsOnContact) ? ProjectileTarget.PassesThroughAndRehits : ProjectileTarget.Ends,
            MetByShot = old.Properties.HasFlag(EnemyProjectilePropertyFlags.BlocksShots) ? ProjectileMetBy.Destroyed : ProjectileMetBy.Ignored,
            ViewMargin = -1,
            Timeline = timeline,
            PictureOffset = EngineEnemy.NoOffset(),
        };

        ProjectileData spitProjectile = Projectile(spit, fired);
        // It moves itself, and meets terrain its own way.
        spitProjectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
        spitProjectile.Standing = EngineEnemy.StandingOf(spit);
        // A shot one stops where it is in a cloud of fire, harming to the touch while that plays; touching Samus it is
        // only taken away.
        spitProjectile.ShotTimeline = shot;
        // Its sweat moves itself too: a wall only stops its way across, and it ends, with its splash, only where it
        // comes down onto terrain. Ending on Samus it leaves nothing.
        ProjectileData sweatProjectile = Projectile(sweat, falling);
        sweatProjectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
        sweatProjectile.Standing = EngineEnemy.StandingOf(sweat);
        _tree.WriteData("enemies/eye_door_sweat.json", new EyeDoorSweatValues
        {
            Gravity = EngineNames.Number(EyeDoorEffectDefinitions.SweatGravity),
            SplashEffect = splash,
        }.Serialize());

        if (EyeDoorEffectDefinitions.LeftSweatLaunch.Y != EyeDoorEffectDefinitions.RightSweatLaunch.Y)
            throw new InvalidDataException("The eye door's sweat falls at one speed to the left and another to the right.");
        _tree.WriteData(file, new EyeDoorEyeValues
        {
            HitsToDestroy = EyeDoorSequenceDefinitions.HitThreshold,
            HitSound = EngineNames.Sound(EyeDoorSequenceDefinitions.HitSound),
            DudSound = EngineNames.Sound(EyeDoorDefinitions.RejectedShotSound),
            SpitSound = EngineNames.Sound(EyeDoorDefinitions.ProjectileSound),
            SmokeEffect = DustFile(EyeDoorEffectDefinitions.ScatteredSmokeAnimation),
            PuffEffect = DustFile(EyeDoorEffectDefinitions.CenteredSmokeAnimation),
            // Its visuals stand on the middle of its door, which they are mirrored about.
            PictureOffset = At(left * block - columns * block / 2, top * block),
            WakeReach = At(EyeDoorSequenceDefinitions.WakeReach.X, EyeDoorSequenceDefinitions.WakeReach.Y),
            InFrontReach = At(EyeDoorSequenceDefinitions.InFrontReach.X, EyeDoorSequenceDefinitions.InFrontReach.Y),
            PulseReach = At(EyeDoorSequenceDefinitions.PulseReach.X, EyeDoorSequenceDefinitions.PulseReach.Y),
            SpitFrom = new EyeDoorSidesData
            {
                Left = At(EyeDoorEffectDefinitions.LeftShotOrigin.X, EyeDoorEffectDefinitions.LeftShotOrigin.Y),
                Right = At(EyeDoorEffectDefinitions.RightShotOrigin.X, EyeDoorEffectDefinitions.RightShotOrigin.Y),
            },
            // Its sweat leaves from the same place whichever way it faces.
            SweatFrom = At(EyeDoorEffectDefinitions.SweatOrigin.X, EyeDoorEffectDefinitions.SweatOrigin.Y),
            SweatLaunch = new EyeDoorLaunchData
            {
                Left = Speed(EyeDoorEffectDefinitions.LeftSweatLaunch),
                Right = Speed(EyeDoorEffectDefinitions.RightSweatLaunch),
            },
            Smoke = smoke,
            PuffAt = At(EyeDoorEffectDefinitions.SmokeCentre.X + centred.Base.X, EyeDoorEffectDefinitions.SmokeCentre.Y + centred.Base.Y),
            Shots = new(StringComparer.Ordinal)
            {
                ["spit"] = new ShotData { Damage = spit.Damage, Scene = EyeDoorSpitScene, Projectile = spitProjectile },
                ["sweat"] = new ShotData { Damage = sweat.Damage, Scene = EyeDoorSweatScene, Projectile = sweatProjectile },
            },
            Colliders = new(StringComparer.Ordinal)
            {
                ["Hurtbox"] = EngineEnemy.Box(left * block, top * block, columns * block, rows * block),
            },
            Timelines = new(StringComparer.Ordinal)
            {
                ["closed"] = Sequence(EyeDoorSequenceDefinitions.Closed),
                ["opening"] = Sequence(EyeDoorSequenceDefinitions.Opening),
                ["watching"] = Sequence(EyeDoorSequenceDefinitions.Watching),
                ["blinking"] = Sequence(EyeDoorSequenceDefinitions.Blinking),
                ["flinching"] = Sequence(EyeDoorSequenceDefinitions.Flinching),
                ["destroyed_left"] = Sequence(EyeDoorSequenceDefinitions.Destroyed, destroyedRise),
                ["destroyed_right"] = Sequence(EyeDoorSequenceDefinitions.Destroyed, destroyedRise, EyeDoorOrientation.Right),
                ["part_still"] = PartTimeline(EyeDoorSequenceDefinitions.Still),
                ["part_pulse_left"] = PartTimeline(EyeDoorSequenceDefinitions.Pulse[EyeDoorOrientation.Left]),
                ["part_pulse_right"] = PartTimeline(EyeDoorSequenceDefinitions.Pulse[EyeDoorOrientation.Right]),
            },
        }.Serialize());
    }
}
