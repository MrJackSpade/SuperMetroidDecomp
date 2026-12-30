using System.Globalization;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Bosses.Draygon;
using SuperMetroid.Core.Bosses.Draygon.Artwork;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Earthquakes;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.EffectActors;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Samus;
using SuperMetroid.Core.Samus.Abilities;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Draygon, its goop, and the cannons in the walls of its chamber.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The scene of a gob of Draygon's goop, which is a projectile of a class of its own.</summary>
    private const string DraygonGoopScene = "res://game/bosses/draygon/draygon_goop.tscn";

    /// <summary>The scene of a wall cannon's shot, which is a projectile of a class of its own.</summary>
    private const string DraygonCannonShotScene = "res://game/bosses/draygon/draygon_cannon_shot.tscn";

    /// <summary>What stands in the names of the pictures of Draygon's body for the band of its health.</summary>
    private const string DraygonHealthPlaceholder = "{health}";

    /// <summary>
    /// Writes Draygon: its body's and parts' timelines, where it can be hit facing each way, its brood, its sounds,
    /// its goop, and its wall cannons with their shot.
    /// </summary>
    private void WriteDraygon()
    {
        const string file = "bosses/draygon.json";
        string folder = file[..file.LastIndexOf('.')];
        BossBody body = CutBossBody("Draygon", folder);
        var draygon = BossWithBody<DraygonValues>(file, EnemyDefinitionId.DraygonBody, body, EnemyFrameId.DraygonBodyFacingLeftJawShut);
        (int X, int Y) origin = body.Anchor(EnemyFrameId.DraygonBodyFacingLeftJawShut);

        // What it leaves about it, each drawn as its own chamber draws it.
        var effects = new Dictionary<RoomEffectActorKind, string>();
        string Effect(RoomEffectActorKind kind)
        {
            if (!effects.TryGetValue(kind, out string? written))
                effects[kind] = written = draygon.SpawnedEffect(EngineSheets.FileName(kind.ToString()), kind);
            return written;
        }

        string? Cue(DraygonCue cue) => cue switch
        {
            // The Godot Draygon starts its parts itself.
            DraygonCue.StartPartAnimations => null,
            // Its eye follows Samus from here, looking out to the side named, which the eye's blink names as left
            // whichever way Draygon faces.
            DraygonCue.TrackWithEye track => "track_eye:" + (track.Facing == HorizontalDirection.Right ? "right" : "left"),
            DraygonCue.ShiftBodyPicture shift => string.Create(CultureInfo.InvariantCulture, $"shift:{(int)shift.Shift.X}:{(int)shift.Shift.Y}"),
            DraygonCue.QueueSound sound => EngineNames.SoundCue(sound.Sound)
                ?? throw new InvalidDataException($"Draygon's animation asks for the sound {sound.Sound}, which has no name."),
            DraygonCue.SpawnDyingEffect dying => "dying_effect:" + Effect(dying.Kind),
            DraygonCue.ParalyseTailAndArms => "paralyse",
            DraygonCue.SetBodyIntangible => "intangible",
            DraygonCue.ReleaseSamus => "release",
            DraygonCue.TailWhipHit => "whip_hit",
            DraygonCue.SpawnGoop => "goop",
            _ => throw new InvalidDataException($"Draygon's animation raises {cue}, which this does not know."),
        };

        // Its body and its eye are of its body's sheet; a dying Draygon's limp arm is a picture of its whole body.
        void OfBody(string name, Animation<DraygonSegment> animation) =>
            draygon.Timeline(name, BossBodyTimeline(body, DraygonAnimations.Segments, animation, origin, Cue));

        // Its tail and its arms are sheets of their own, each with its own corner, measured from the body's.
        EngineSheetPictures tail = EnemyPictures(folder + "_tail", EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.DraygonTail));
        EngineSheetPictures arms = EnemyPictures(folder + "_arms", EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.DraygonArms));
        void OfPart(string name, EngineSheetPictures pictures, Animation<DraygonSegment> animation)
        {
            TimelineData timeline = EngineTimelines.Of(DraygonAnimations.Segments, animation, frame => PictureOf(pictures, frame), Cue);
            if ((pictures.OffsetX, pictures.OffsetY) != origin)
                timeline.Offset = new() { X = pictures.OffsetX - origin.X, Y = pictures.OffsetY - origin.Y };
            draygon.Timeline(name, timeline);
        }

        static Animation<DraygonSegment> Starting(DraygonSegment segment) => DraygonAnimations.StartingWith(segment);

        OfBody("body_left", Starting(DraygonSegment.BodyFacingLeftIdle));
        OfBody("body_right", Starting(DraygonSegment.BodyFacingRightIdle));
        OfBody("fire_goop_left", Starting(DraygonSegment.BodyFacingLeftFireGoop));
        OfBody("fire_goop_right", Starting(DraygonSegment.BodyFacingRightFireGoop));
        OfBody("roar_left", Starting(DraygonSegment.BodyFacingLeftRoar));
        OfBody("roar_right", Starting(DraygonSegment.BodyFacingRightRoar));
        OfBody("dying_left", Starting(DraygonSegment.BodyFacingLeftDying));
        OfBody("dying_right", Starting(DraygonSegment.BodyFacingRightDying));
        // At rest it shows nothing new: the Godot Draygon stays as it was shown.
        if (Starting(DraygonSegment.Rest).Phases.Count != 0)
            throw new InvalidDataException("Draygon's rest shows something, which the Godot Draygon's does not.");
        draygon.Timeline("rest", NothingShown());

        OfBody("eye_idle_left", Starting(DraygonSegment.EyeFacingLeftIdle));
        OfBody("eye_idle_right", Starting(DraygonSegment.EyeFacingRightIdle));
        OfBody("eye_left_looking_up", Starting(DraygonSegment.EyeFacingLeftLookingUp));
        OfBody("eye_left_looking_down", Starting(DraygonSegment.EyeFacingLeftLookingDown));
        OfBody("eye_left_looking_left", Starting(DraygonSegment.EyeFacingLeftLookingLeft));
        OfBody("eye_left_looking_right", Starting(DraygonSegment.EyeFacingLeftLookingRight));
        OfBody("eye_right_looking_up", Starting(DraygonSegment.EyeFacingRightLookingUp));
        OfBody("eye_right_looking_down", Starting(DraygonSegment.EyeFacingRightLookingDown));
        OfBody("eye_right_looking_left", Starting(DraygonSegment.EyeFacingRightLookingLeft));
        OfBody("eye_right_looking_right", Starting(DraygonSegment.EyeFacingRightLookingRight));
        OfBody("eye_dying_left", Starting(DraygonSegment.EyeFacingLeftDying));
        OfBody("eye_dying_right", Starting(DraygonSegment.EyeFacingRightDying));
        OfBody("eye_dead_left", Starting(DraygonSegment.EyeFacingLeftDead));
        OfBody("eye_dead_right", Starting(DraygonSegment.EyeFacingRightDead));

        OfPart("tail_left", tail, Starting(DraygonSegment.TailFacingLeftIdle));
        OfPart("tail_right", tail, Starting(DraygonSegment.TailFacingRightIdle));
        // Its tail's feint as the fight opens, which the cartridge plays only facing left, before it swings idly.
        OfPart("tail_fake_whip_left", tail, Starting(DraygonSegment.TailFacingLeftInitialFakeWhip));
        OfPart("tail_whip_left", tail, Starting(DraygonSegment.TailFacingLeftWhip));
        OfPart("tail_whip_right", tail, Starting(DraygonSegment.TailFacingRightWhip));
        OfPart("tail_final_whips_left", tail, DraygonAnimations.TailFacingLeftFinalWhips);
        OfPart("tail_final_whips_right", tail, DraygonAnimations.TailFacingRightFinalWhips);
        OfPart("arms_left", arms, Starting(DraygonSegment.ArmsFacingLeftIdle));
        OfPart("arms_right", arms, Starting(DraygonSegment.ArmsFacingRightIdle));
        OfPart("arms_reach_left", arms, Starting(DraygonSegment.ArmsFacingLeftNearSwoopApex));
        OfPart("arms_reach_right", arms, Starting(DraygonSegment.ArmsFacingRightNearSwoopApex));
        OfPart("arms_grab_left", arms, Starting(DraygonSegment.ArmsFacingLeftGrab));
        OfPart("arms_grab_right", arms, Starting(DraygonSegment.ArmsFacingRightGrab));

        // Where it can be hit, facing each way: its belly, which shots hurt and which does not hurt to touch, and the
        // three parts of its shell, which stop shots and hurt to touch.
        Dictionary<string, Box> Boxes(EnemyCollisionHitbox[] boxes, bool sized)
        {
            if (boxes.Length != 4 || !ReferenceEquals(boxes[0].Touch, EnemyReaction.Ignore) || !ReferenceEquals(boxes[0].Shot, DraygonReactions.Shot)
                || boxes.Skip(1).Any(shell => !ReferenceEquals(shell.Touch, DraygonReactions.Touch) || !shell.Shot.IsDud))
                throw new InvalidDataException("Draygon is not a belly that shots hurt and three parts of a shell that stop them, as the Godot Draygon is.");
            var placed = new Dictionary<string, Box>(StringComparer.Ordinal);
            // The old probe meets a shot and Samus's touch on different edges of a box, a pixel apart: a hurtbox is
            // written for the one and a hitbox for the other.
            void Place(string name, EnemyCollisionHitbox box, bool touch)
            {
                Box rect = touch ? EngineEnemy.TouchRect(box) : EngineEnemy.ShotRect(box);
                if (sized)
                {
                    draygon.Collider(
                        name, rect.Left, rect.Top, rect.Width, rect.Height);
                }

                placed[name] = rect;
            }

            // The belly is met by her touch too, before the shell, as the old game tries a frame's boxes in order and
            // the first she touches decides: it harms her not at all.
            Place("Belly", boxes[0], touch: false);
            Place("BellyTouch", boxes[0], touch: true);
            for (int shell = 1; shell < boxes.Length; shell++)
            {
                Place($"Shell{shell}", boxes[shell], touch: false);
                Place($"Shell{shell}Touch", boxes[shell], touch: true);
            }

            return placed;
        }

        // Its pictures of each band of its health, as that band colours them.
        const string family = AssetFamilyNames.BossBodySheetDirectoryName;
        string sheet = _sheets.SheetNamed(family, BossBodySheetPrefix + body.Boss);
        IReadOnlyList<DraygonHealthBand> bands = DraygonHealthBandDefinitions.HighestFirst;
        for (int band = 0; band < bands.Count; band++)
            _sheets.CutShade(_tree, family, folder + "_health_" + band.ToString(CultureInfo.InvariantCulture), sheet, DraygonShades.Health(bands[band]).Key);

        // His hurt flash, shown on the updates the engine's flash shows: his tail and his arms in his sprites' white laid
        // over his opening's colours, and his body and eye in his body's white, whichever band of his health they are in.
        draygon.With(v => v.HurtColours = ShadeChange(DraygonShades.Intro.Key + "+" + DraygonShades.SpriteWhite.Key, AssetFamilyNames.EnemySheetDirectoryName,
            new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
            {
                [folder + "_tail"] = [_sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.DraygonTail))],
                [folder + "_arms"] = [_sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.DraygonArms))],
            }));
        for (int band = 0; band < bands.Count; band++)
        {
            draygon.FlashShaded(folder + "_health_" + band.ToString(CultureInfo.InvariantCulture), family, sheet,
                DraygonShades.Health(bands[band]).Key, DraygonShades.BodyWhite.Key);
        }

        static DigitFieldData Field(RandomSampleField field) => new() { From = field.Shift, Digits = field.Width };

        // Its brood: those that dance before the fight, and those that bury it. The Godot Draygon counts a heading
        // from the right through down, and one of the brood drifts back along the heading the old game counts up
        // from the right.
        string BroodEffect(RoomEffectActorKind kind) => kind is RoomEffectActorKind.EvirFacingLeft or RoomEffectActorKind.EvirFacingRight
            ? Effect(kind)
            : throw new InvalidDataException($"One of Draygon's brood is drawn as {kind}, which is not one of its brood.");
        var buriers = new List<DraygonBurierData>();
        foreach (DraygonBurialEvirDefinition evir in DraygonBurialEvirDefinitions.InSpawnOrder)
        {
            buriers.Add(new DraygonBurierData
            {
                X = (int)evir.Start.X,
                Y = (int)evir.Start.Y,
                Heading = (TrigonometryAngle.HalfTurn - evir.Heading).RawValue,
                Effect = BroodEffect(evir.Kind),
            });
        }

        // Its cannons' turns, in the order a number drawn picks them.
        var turns = new List<DraygonCannonTurnData>();
        foreach (DraygonTurretTurn turn in EngineNames.Each(DraygonCannonData.FiringCannon))
        {
            if (turn is DraygonTurretTurn.FiresFrom fires)
            {
                Position16<RoomPixels> from = DraygonCannonData.FiringOrigins[fires.Cannon];
                turns.Add(new DraygonCannonTurnData { Cannon = fires.Cannon.ToString(), X = (int)from.X, Y = (int)from.Y });
            }
            else
            {
                turns.Add(new DraygonCannonTurnData { Cannon = "", X = 0, Y = 0 });
            }
        }

        Dictionary<string, Box> left = Boxes(DraygonCollisionDefinitions.FacingLeftBodyHitboxes, sized: true);
        Dictionary<string, Box> right = Boxes(DraygonCollisionDefinitions.FacingRightBodyHitboxes, sized: false);
        draygon
            .With(v => v.SwimLineY = DraygonArenaDefinitions.SwimLineY)
            .With(v => v.RightSideDistance = DraygonArenaDefinitions.RightSideResetDistance)
            .With(v => v.IntroUpdates = DraygonArenaDefinitions.IntroUpdates)
            .With(v => v.IntroDanceUpdates = DraygonIntroDanceDefinitions.DurationFrames)
            .With(v => v.SwoopQuickening = EngineNames.Number(DraygonSwoopDefinitions.InitialAcceleration))
            .With(v => v.SwoopQuickeningPerHit = EngineNames.Number(DraygonSwoopDefinitions.ShotAccelerationStep))
            .With(v => v.SwoopQuickeningLimit = EngineNames.Number(DraygonSwoopDefinitions.AccelerationLimit))
            .With(v => v.GoopRange = DraygonArenaDefinitions.GoopTailRange)
            .With(v => v.GoopsPerPass = DraygonArenaDefinitions.GoopsPerPass)
            .With(v => v.ChaseSpeed = DraygonGrabDefinitions.ChaseSpeed)
            .With(v => v.EscapePresses = SamusDraygonHoldDefinitions.EscapePresses)
            .With(v => v.GrappleShockDamage = DraygonArenaDefinitions.GrappleShockDamage)
            // The Godot game counts the strength of a shake from one, the lightest.
            .With(v => v.WhipShakeStrength = (int)EarthquakeStrength.Strong - (int)EarthquakeStrength.Light + 1)
            .With(v => v.DeathDrops = DraygonArenaDefinitions.DeathDropCount)
            // The rest of its fight's numbers, as the cartridge's code for it has them. Its cannons' turn and its
            // breath, by the clock and by its own updates.
            .With(v => v.CannonEvery = 64)
            .With(v => v.BreathEvery = 128)
            .With(v => v.BreathOffset = At(-16, -16))
            .With(v => v.EyeBubbleEvery = 128)
            .With(v => v.EyeOffset = At(24, -32))
            .With(v => v.MouthOffset = At(32, -16))
            // Its pass of goop: where a goop leaves it, its swimming and bobbing, and where it is put after.
            .With(v => v.GoopFromRight = At(24, -16))
            .With(v => v.GoopFromLeft = At(-28, -16))
            .With(v => v.LeftSideX = -80)
            .With(v => v.SwimSpeed = 1)
            .With(v => v.BobReach = 32)
            .With(v => v.BobTurn = 1)
            .With(v => v.AfterGoopRightX = 592)
            .With(v => v.AfterGoopLeftX = -80)
            .With(v => v.AfterGoopY = -80)
            .With(v => v.ArmsReachAt = 26)
            // Its grab, its carry to the middle, and the spiral it winds her up through.
            .With(v => v.ClawAcross = 8)
            .With(v => v.GrabNearness = 8)
            .With(v => v.HeldBelow = 40)
            .With(v => v.SpiralMiddle = At(256, 384))
            .With(v => v.CarryNearness = 2)
            // Three quarters of a turn, and eight steps of an angle an update.
            .With(v => v.SpiralStartAngle = 3 * 256 / 4)
            .With(v => v.SpiralStartTurn = 8 * 256)
            .With(v => v.SpiralTurnSlowing = 1)
            .With(v => v.SpiralWidening = 0.125)
            .With(v => v.SpiralWidest = 160)
            .With(v => v.SpiralFlatness = 4)
            .With(v => v.SpiralRise = 0.25)
            .With(v => v.SpiralTop = 64)
            .With(v => v.SpiralFoamEvery = 8)
            .With(v => v.TailWhipUpdates = 64)
            .With(v => v.FlyUpSpeed = 4)
            .With(v => v.GrappleShockEvery = 8)
            .With(v => v.WhipShakeUpdates = 32)
            .With(v => v.WhipDustOffset = At(0, 16))
            // Its brood's wait, and its death: its drift to where it lies, its burial, its sinking and its smoke.
            .With(v => v.DancersStartX = 16)
            .With(v => v.DyingFoamEvery = 16)
            .With(v => v.RestingPlace = At(256, 480))
            .With(v => v.RestingNearness = 4)
            .With(v => v.DyingDriftSpeed = 1)
            .With(v => v.BurialBroodSpeed = 1)
            .With(v => v.BurialUpdates = 416)
            .With(v => v.SinkSpeed = 1)
            .With(v => v.SunkY = 576)
            .With(v => v.SmokeEvery = 8)
            .With(v => v.SmokeCorner = At(192, 400))
            .With(v => v.DancerEffect = BroodEffect(RoomEffectActorKind.EvirFacingLeft))
            .With(v => v.FoamEffect = Effect(RoomEffectActorKind.DraygonFoam))
            .With(v => v.BubbleEffect = Effect(RoomEffectActorKind.DraygonBreathBubbles))
            .With(v => v.EyeBubbleEffect = DustFile(DraygonEyeEffects.DustVariant))
            .With(v => v.DustEffect = Effect(RoomEffectActorKind.BigDustCloud))
            .With(v => v.SmokeEffect = Effect(RoomEffectActorKind.BigDustCloud))
            .With(v => v.FacingColliders = new DraygonFacingCollidersData { Left = left, Right = right })
            .With(v => v.HealthBands = EngineNames.List(bands.Select(band => band.MinimumHealth)))
            .With(v => v.IntroDance = EngineNames.List(DraygonIntroDanceDefinitions.TracedPath.Select(step => new Point { X = (int)step.X, Y = (int)step.Y })))
            .With(v => v.IntroDancerDelays = EngineNames.List(DraygonIntroDanceDefinitions.DancerStartDelays))
            .With(v => v.BurialBrood = buriers)
            .With(v => v.CannonChoice = Field(DraygonRandomDefinitions.TurretChoice))
            .With(v => v.CannonTurns = turns)
            .With(v => v.ScatteredDrops = Drops(draygon.Definition.Drops) ?? throw new InvalidDataException("Draygon scatters nothing when it is gone."))
            .With(v => v.DropScatter = new ScatterData
            {
                X = (int)DraygonArenaDefinitions.DeathDropOrigin.X,
                Y = (int)DraygonArenaDefinitions.DeathDropOrigin.Y,
                Across = Field(EnemyDropScatterDefinitions.WideArenaHorizontalScatter),
                Down = Field(EnemyDropScatterDefinitions.ArenaBandVerticalScatter),
            })
            // What its dying leaves lies as far either way of it as the scatter reaches.
            .With(v => v.DyingScatter = new ScatterData
            {
                X = -DraygonArenaDefinitions.DyingScatterReach,
                Y = -DraygonArenaDefinitions.DyingScatterReach,
                Across = Field(DraygonRandomDefinitions.DyingScatterX),
                Down = Field(DraygonRandomDefinitions.DyingScatterY),
            })
            .PictureSets(DraygonHealthPlaceholder);
        // It leaves nothing of its own as it goes: what it scatters is all.
        draygon.Data.Drops = null;
        draygon.Data.Death = null;

        // Its goop. A gob flies, sticks to Samus, and a shot bursts it, which may leave something.
        static string? GoopCue(DraygonProjectileCue cue) => cue switch
        {
            // The Godot gob sticks by itself, and what a burst one leaves is in its shot: it leaves it and is gone
            // as its burst's last picture has shown its time, which is the update the old game's burst takes it
            // away on. A step for that would hold it an update longer.
            DraygonProjectileCue.StickToSamus or DraygonProjectileCue.SpawnDrops or DraygonProjectileCue.Delete => null,
            DraygonProjectileCue.Fire => "fire",
            _ => throw new InvalidDataException($"Something Draygon launches raises {cue}, which this does not know."),
        };
        string Launched(string name, DraygonProjectileSegment segment) =>
            draygon.SpawnedTimeline(name, DraygonProjectileAnimations.Segments, DraygonProjectileAnimations.StartingAt[segment], GoopCue);

        string goop = Launched("goop", DraygonProjectileSegment.Goop);
        draygon.ProjectileData("bosses/draygon_goop.json", new DraygonGoopValues
            {
                ReachAcross = (int)DraygonArenaDefinitions.GoopTouchReach.X,
                ReachDown = (int)DraygonArenaDefinitions.GoopTouchReach.Y,
                // One more than this would slow her past the old game's limit, and does not stick.
                MostStuck = DraygonArenaDefinitions.GoopSlowdownLimit - 1,
                StuckUpdates = DraygonArenaDefinitions.GoopAttachedLifetime,
                StackTop = DraygonArenaDefinitions.GoopStackTop,
                StackSpacing = DraygonArenaDefinitions.GoopStackSpacing,
                ChamberSize = DraygonArenaDefinitions.ArenaSize,
                StuckTimeline = Launched("goop_stuck", DraygonProjectileSegment.GoopTouch),
            }.Serialize());
        draygon.Shot("goop", RoomEnemyProjectileKind.DraygonGoop, (_, shot, projectile) =>
            {
                shot.Scene = DraygonGoopScene;
                shot.Speed = Pixels.FromWhole(DraygonProjectileSpeeds.Goop);
                projectile.Timeline = goop;
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                // A shot one stops where it is and bursts, harming to the touch while it does; touching Samus it is
                // only taken away.
                projectile.ShotTimeline = Launched("goop_burst", DraygonProjectileSegment.GoopShot);
                // What a burst gob leaves, as its burst ends, is what the old game lists for Draygon's eye.
                if (Drops(RoomEnemyDefinitionCatalog.ById[EnemyDefinitionId.DraygonEye].Drops) is { } drops)
                    projectile.Drops = drops;
            });

        // The shot of its wall cannons gathers at the muzzle, and flies at the cue.
        EnemyProjectileDefinition turret = EnemyProjectileDefinitionCatalog.Definitions[RoomEnemyProjectileKind.DraygonWallTurret];
        var cannonShot = new ShotData
        {
            Damage = turret.Damage,
            Scene = DraygonCannonShotScene,
            Speed = Pixels.FromWhole(DraygonProjectileSpeeds.WallTurret),
            Projectile = new ProjectileData
            {
                // Something of no size still lies somewhere: one pixel.
                Width = Math.Max(1, turret.Radius.X * 2),
                Height = Math.Max(1, turret.Radius.Y * 2),
                MeetingTerrain = ProjectileTerrain.PassesThrough,
                MeetingTarget = turret.Properties.HasFlag(EnemyProjectilePropertyFlags.PersistsOnContact) ? ProjectileTarget.PassesThroughAndRehits : ProjectileTarget.Ends,
                MetByShot = turret.Properties.HasFlag(EnemyProjectilePropertyFlags.BlocksShots) ? ProjectileMetBy.Destroyed : ProjectileMetBy.Ignored,
                Standing = EngineEnemy.StandingOf(turret),
                // It is taken away once out of the chamber, wherever the view is, which its own data says.
                ViewMargin = -1,
                Timeline = Launched("cannon_shot", DraygonProjectileSegment.WallTurretBloom),
                PictureOffset = EngineEnemy.NoOffset(),
                // One that touches her is gone with nothing left. Her shots pass through it, so the burst the old
                // game names for one they meet never shows.
            },
        };
        draygon.ProjectileData("bosses/draygon_cannon_shot.json", new DraygonCannonShotValues { ChamberSize = DraygonArenaDefinitions.ArenaSize }.Serialize());
        draygon.Write();
        WriteDraygonCannon(cannonShot);
        WriteDraygonCannonPatches();
    }

    /// <summary>
    /// The patch of the room's terrain that makes the two blocks of a cannon of Draygon's chamber spikes once it is
    /// broken, by the name its room gives.
    /// </summary>
    /// <param name="cannon">Which of the chamber's cannons is broken.</param>
    private static string DraygonCannonBrokenPatch(DraygonWallCannon cannon) => $"draygon_cannon_{EngineSheets.FileName(cannon.ToString())}_broken";

    /// <summary>
    /// Gives every state of a room with a cannon of Draygon's chamber the patch each of its cannons applies as it
    /// breaks: its block and the one below become the destroyed cannon's spikes, as the old cannon writes their
    /// collision and behaviour, and the two blocks its cap reaches into are open. What is seen there is the cannon's to
    /// show, by its housing (<see cref="WriteDraygonCannonHousings"/>).
    /// </summary>
    private void WriteDraygonCannonPatches()
    {
        DraygonCannonTerrain broken = DraygonCannonDefinitions.DestroyedCannon;
        foreach ((RoomDefinition room, RoomStateSettings state, List<(DraygonWallCannonSetup Cannon, Position16<RoomBlocks> Block)> cannons) in DraygonCannonRooms())
        {
            foreach ((DraygonWallCannonSetup cannon, Position16<RoomBlocks> block) in cannons)
            {
                var cells = new List<EngineLayouts.PatchCell>();
                for (int down = 0; down < DraygonCannonRows; down++)
                {
                    cells.Add(new EngineLayouts.PatchCell(0, down, broken.Type, null, BlockMirroring.None, broken.Behavior, ShownByAThing: true));
                    cells.Add(new EngineLayouts.PatchCell(CapAcross(cannon.Orientation), down, RoomCollisionType.Air, null, BlockMirroring.None));
                }

                Layouts.Patch(room, state, DraygonCannonBrokenPatch(cannon.Cannon), block, cells);
            }
        }
    }

    /// <summary>How many blocks tall a cannon of Draygon's chamber is, one above the other.</summary>
    private const int DraygonCannonRows = 2;

    /// <summary>
    /// How many blocks across and down the housing of a cannon of Draygon's chamber is: the cannon and the wall it is set
    /// in, from the blocks its cap reaches into to the room's edge, and from the row over the cannon to the row under it.
    /// </summary>
    private const int DraygonHousingBlocks = 4;

    /// <summary>How far across from a cannon of Draygon's chamber the block its cap reaches into lies: on the side it faces.</summary>
    /// <param name="way">The way the cannon faces.</param>
    private static int CapAcross(DraygonCannonOrientation way) => way == DraygonCannonOrientation.Left ? -1 : 1;

    /// <summary>
    /// The blocks the housing of a cannon of Draygon's chamber is drawn in, by how far each lies from the upper of the
    /// cannon's two, and whether it is the wall about the cannon or the cannon itself with its cap. What the room shows in
    /// the two corners over and under the cap is not the housing's: moss hangs from the ceiling in one.
    /// </summary>
    /// <param name="way">The way the cannon faces.</param>
    internal static IEnumerable<(Offset16<RoomBlocks> At, bool OfWall)> DraygonHousingCells(DraygonCannonOrientation way)
    {
        for (int down = -1; down < DraygonHousingBlocks - 1; down++)
        {
            bool beside = down is >= 0 and < DraygonCannonRows;
            for (int behind = beside ? -1 : 0; behind < DraygonHousingBlocks - 1; behind++)
                yield return (new(-behind * CapAcross(way), down), !beside || behind > 0);
        }
    }

    /// <summary>Every state of a room with cannons of Draygon's chamber, with each cannon and the upper of its two blocks.</summary>
    /// <exception cref="InvalidDataException">No room has one.</exception>
    private static List<(RoomDefinition Room, RoomStateSettings State, List<(DraygonWallCannonSetup Cannon, Position16<RoomBlocks> Block)> Cannons)> DraygonCannonRooms()
    {
        var rooms = new List<(RoomDefinition, RoomStateSettings, List<(DraygonWallCannonSetup, Position16<RoomBlocks>)>)>();
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States())
        {
            var cannons = new List<(DraygonWallCannonSetup, Position16<RoomBlocks>)>();
            foreach (RoomObjectPlacement placement in state.ObjectPopulation.Placements.Span)
            {
                if (placement.Setup is DraygonWallCannonSetup cannon)
                    cannons.Add((cannon, placement.Block));
            }

            if (cannons.Count > 0)
                rooms.Add((room, state, cannons));
        }

        return rooms.Count > 0 ? rooms : throw new InvalidDataException("No room has a cannon of Draygon's chamber.");
    }

    /// <summary>
    /// What the two blocks of a broken cannon of Draygon's chamber show, the upper first: what the room's cannon that is
    /// broken from the start shows, mirrored for the other wall.
    /// </summary>
    /// <param name="room">The cannons' room.</param>
    /// <param name="state">Its state, whose level is read.</param>
    /// <param name="cannons">The room's cannons.</param>
    /// <param name="way">The way the cannon asked about faces.</param>
    /// <exception cref="InvalidDataException">No one cannon of the room is broken from the start, or it shows no block.</exception>
    private RoomBlockAppearance[] BrokenDraygonCannonLook(
        RoomDefinition room, RoomStateSettings state, List<(DraygonWallCannonSetup Cannon, Position16<RoomBlocks> Block)> cannons, DraygonCannonOrientation way)
    {
        (DraygonWallCannonSetup shownBroken, Position16<RoomBlocks> brokenAt) = cannons.SingleOrDefault(one => one.Cannon.Start == DraygonCannonStart.Destroyed);
        if (shownBroken is null)
            throw new InvalidDataException($"The room {room.Name} has no cannon of Draygon's chamber broken from the start, to show how a broken one looks.");
        var look = new RoomBlockAppearance[DraygonCannonRows];
        for (int down = 0; down < look.Length; down++)
        {
            RoomBlockAppearance shown = Layouts.ShownAt(room, state, brokenAt.X, brokenAt.Y + down);
            if (shown.Shows != RoomBlockShown.Block)
                throw new InvalidDataException($"The broken cannon of Draygon's chamber in {room.Name} does not show a block of its graphics.");
            look[down] = way == shownBroken.Orientation ? shown : shown.WithMirroring(shown.Mirroring ^ BlockMirroring.Horizontal);
        }

        return look;
    }

    /// <summary>
    /// Writes the housing of the cannons of Draygon's chamber, whole and broken, as one picture for each wall, laid from
    /// the room's own blocks, and gives the timelines that show it where it lies from the cannon (#5549). A wall's two
    /// cannons show one housing, and are held to it. The two walls' are not each other mirrored: the row under the cannon
    /// is another piece of wall on each. The old cannon left what its blocks showed as it broke, so its domed cap stayed on
    /// the wall; here it goes (the owner's, 2026-12-03, #4413): broken, the cannon's two blocks are drawn as the room's
    /// cannon that is broken from the start is, mirrored for the other wall, and nothing where its cap was.
    /// </summary>
    /// <param name="timelines">The cannon's timelines, which the housing's are added to.</param>
    /// <param name="folder">The folder of the asset tree the cannon's pictures go under.</param>
    /// <exception cref="InvalidDataException">Two cannons of a wall stand in housings that are not the same.</exception>
    private void WriteDraygonCannonHousings(Dictionary<string, TimelineData> timelines, string folder)
    {
        var housings = new SortedDictionary<string, (string GraphicsSet, Dictionary<Offset16<RoomBlocks>, RoomBlockAppearance> Cells)>(StringComparer.Ordinal);
        foreach ((RoomDefinition room, RoomStateSettings state, List<(DraygonWallCannonSetup Cannon, Position16<RoomBlocks> Block)> cannons) in DraygonCannonRooms())
        {
            string graphicsSet = Layouts.TilesetOf(room, state);
            void Housing(string name, Dictionary<Offset16<RoomBlocks>, RoomBlockAppearance> cells)
            {
                if (!housings.TryAdd(name, (graphicsSet, cells))
                    && (housings[name].GraphicsSet != graphicsSet || housings[name].Cells.Count != cells.Count || housings[name].Cells.Except(cells).Any()))
                    throw new InvalidDataException($"Two cannons of Draygon's chamber in {room.Name} do not stand in the same {name}.");
            }

            foreach ((DraygonWallCannonSetup cannon, Position16<RoomBlocks> block) in cannons)
            {
                string side = cannon.Orientation.ToString().ToLowerInvariant();

                // The wall about the cannon, and the cannon itself with its cap, by how far each block lies from it.
                var wall = new Dictionary<Offset16<RoomBlocks>, RoomBlockAppearance>();
                var whole = new Dictionary<Offset16<RoomBlocks>, RoomBlockAppearance>();
                foreach ((Offset16<RoomBlocks> at, bool ofWall) in DraygonHousingCells(cannon.Orientation))
                    (ofWall ? wall : whole).Add(at, Layouts.ShownAt(room, state, block.X + at.X, block.Y + at.Y));

                if (cannon.Start != DraygonCannonStart.Destroyed)
                    Housing($"housing_{side}", new(wall.Concat(whole)));
                RoomBlockAppearance[] look = BrokenDraygonCannonLook(room, state, cannons, cannon.Orientation);
                Housing($"broken_housing_{side}", new(wall.Concat(look.Select((shown, down) => KeyValuePair.Create(new Offset16<RoomBlocks>(0, down), shown)))));
            }
        }

        foreach ((string name, (string graphicsSet, Dictionary<Offset16<RoomBlocks>, RoomBlockAppearance> cells)) in housings)
        {
            // A broken one has no cap, and its picture is as large as the whole one's all the same.
            int left = name.EndsWith("_left", StringComparison.Ordinal) ? -1 : 2 - DraygonHousingBlocks;
            timelines[name] = new TimelineData
            {
                Steps = [new TimelineStepData { Picture = RoomObjects.LevelPicture(graphicsSet, cells, (left, -1, DraygonHousingBlocks, DraygonHousingBlocks), folder, name), Updates = 1 }],
                Offset = At(left * EngineRoomObjects.Block, -EngineRoomObjects.Block),
            };
        }
    }

    /// <summary>
    /// Writes a cannon of Draygon's chamber. The old game made it of the room's own blocks, so its pictures are
    /// written for every set of graphics, but for its housing's, which is its own room's. Its shield, the shield's flash and
    /// its sparks are each one picture, drawn as it faces left, which the Godot game turns over for one that faces right
    /// (#5549). Whole, only missiles harm it: as many as the old game counts, or one super
    /// missile. Broken, it is the old game's spikes: it hurts to touch, and drains whoever's grapple beam holds it.
    /// </summary>
    /// <param name="shot">What the cannons fire, put in their data file.</param>
    /// <exception cref="InvalidDataException">The old game's cannon that faces right is not the one that faces left mirrored, or is not what the Godot cannon is given.</exception>
    private void WriteDraygonCannon(ShotData shot)
    {
        const string directory = AssetFamilyNames.RoomObjectDraygonCannonVisualDirectoryName;
        const string file = "bosses/draygon_cannon.json";
        string folder = file[..file.LastIndexOf('.')];
        const string leftSide = "left-", rightSide = "right-";

        // One of its pictures, by the one that faces left: what faces right must be that one mirrored in every set of graphics.
        string Picture(DraygonCannonDraw draw)
        {
            string frame = DraygonCannonDrawKeys.Written.Of(draw), facingLeft = frame;
            if (frame.StartsWith(rightSide, StringComparison.Ordinal))
            {
                facingLeft = leftSide + frame[rightSide.Length..];
                foreach (string graphicsSet in Layouts.GraphicsSets)
                {
                    if (!RoomObjects.DrawsTurned(graphicsSet, directory, frame, facingLeft, PictureTurn.FlipX))
                        throw new InvalidDataException($"The Draygon cannon's {frame} is not its {facingLeft} mirrored in the graphics {graphicsSet}.");
                }
            }
            else if (!frame.StartsWith(leftSide, StringComparison.Ordinal))
            {
                throw new InvalidDataException($"The Draygon cannon's frame {frame} is not named for the side it faces.");
            }

            return RoomObjects.Picture(directory, facingLeft, folder, name: facingLeft[leftSide.Length..]);
        }

        // One of its animations; one that stops says so as it does, for the cannon to put its shield back.
        TimelineData Timeline(Animation<DraygonCannonSegment> animation)
        {
            TimelineData timeline = EngineTimelines.Of(DraygonCannonAnimationDefinitions.Segments, animation, Picture, static (NoAnimationCue _) => null);
            if (animation.End is AnimationEnd.Stop)
            {
                List<TimelineStepData> steps = timeline.Steps;
                steps.Add(new TimelineStepData { Picture = steps[^1].Picture, Updates = 1, Cues = ["shield"] });
            }

            return timeline;
        }

        // Where the corner of its pictures lies from its block, facing each way, and the blocks of it that are solid.
        Point Corner(DraygonCannonDraw shield)
        {
            (int column, int row, int _, int _) = RoomObjects.Bounds(directory, DraygonCannonDrawKeys.Written.Of(shield));
            return new() { X = column * EngineRoomObjects.Block, Y = row * EngineRoomObjects.Block };
        }

        (int Left, int Top, int Width, int Height) Core(DraygonCannonDraw draw)
        {
            var solid = DraygonCannonObjectDrawDefinitions.Shapes[draw].Cells.Where(cell => cell.Collision != RoomCollisionType.Air).ToList();
            int left = solid.Min(cell => (int)cell.Cell.X), top = solid.Min(cell => (int)cell.Cell.Y);
            return (left * EngineRoomObjects.Block, top * EngineRoomObjects.Block,
                (solid.Max(cell => (int)cell.Cell.X) - left + 1) * EngineRoomObjects.Block, (solid.Max(cell => (int)cell.Cell.Y) - top + 1) * EngineRoomObjects.Block);
        }

        (int Left, int Top, int Width, int Height) core = Core(DraygonCannonDraw.RightShield);
        if (Enum.GetValues<DraygonCannonDraw>().Any(draw => Core(draw) != core))
            throw new InvalidDataException("A cannon of Draygon's chamber is not solid in the same blocks whichever way it faces and whatever it shows.");

        // A missile's hit, whole, as many times as the old game counts breaks it; a super missile's is as many at once.
        if (SamusProjectileDamageDefinitions.StartingDamage[SamusProjectileKind.Missile] is not SamusProjectileStartingDamage.Own missile)
            throw new InvalidDataException("A missile's damage is not its own, which a cannon's health is counted in.");
        static ReactionData Reaction(ReactionDamage damage, params string[] kinds) => new() { Kinds = [.. kinds], Damage = damage };
        ReactionDamage none = new(0, 1);
        List<ReactionData> reactions = [
            Reaction(none, "beam"), Reaction(none, "bomb"), Reaction(none, "power_bomb"), Reaction(none, "speed_boost"),
            Reaction(none, "shinespark"), Reaction(none, "screw_attack"), Reaction(none, "charged_spin"), Reaction(none, "grapple"),
            Reaction(ReactionDamage.Full, "missile"), Reaction(new ReactionDamage(DraygonCannonDefinitions.HitsToDestroy, 1), "super_missile")];

        EnergyAmount drain = SpikeHazardDefinitions.GrappledTurretSpikeDamage;
        if (drain.FractionParts != 0)
            throw new InvalidDataException("A broken cannon drains a part of a unit of energy, which this does not write.");
        if (DraygonCannonDefinitions.DestroyedCannon.Behavior.Spike is not { } spike
            || !SpikeHazardDefinitions.DamagingSpikeBlocks.TryGetValue(spike, out SpikeBlockBehavior harm) || harm != SpikeBlockBehavior.Light)
            throw new InvalidDataException("A broken cannon is not a light spike, whose harm the Godot cannon is given.");

        var timelines = new Dictionary<string, TimelineData>(StringComparer.Ordinal);
        var cannon = new DraygonCannonValues
        {
            MaxHealth = DraygonCannonDefinitions.HitsToDestroy * missile.Value,
            GrappleDrain = drain.WholeEnergy * 100,
            Reactions = reactions.ToDictionary(reaction => string.Join("_", reaction.Kinds), StringComparer.Ordinal),
            PictureOffsets = new DraygonCannonOffsetsData { Left = Corner(DraygonCannonDraw.LeftShield), Right = Corner(DraygonCannonDraw.RightShield) },
            Shots = new(StringComparer.Ordinal) { ["shot"] = shot },
            // Its two blocks are drawn whole in front of everything, its shield, the shield's flash and its sparks alike
            // (each picture's part in front is the whole of it): so a missile's burst at it lies behind the flash that
            // shows the hit.
            InFrontOfTiles = true,
            Colliders = new(StringComparer.Ordinal)
            {
                ["Solid"] = EngineEnemy.Box(core.Left, core.Top, core.Width, core.Height),
                ["Hurtbox"] = EngineEnemy.Box(core.Left, core.Top, core.Width, core.Height),
            },
            Timelines = timelines,
        };
        DraygonCannonLook facesLeft = DraygonCannonAnimationDefinitions.Looks[DraygonCannonOrientation.Left];
        DraygonCannonLook facesRight = DraygonCannonAnimationDefinitions.Looks[DraygonCannonOrientation.Right];
        foreach ((string name, Animation<DraygonCannonSegment> toLeft, Animation<DraygonCannonSegment> toRight) in new[]
                 {
                     ("shield", facesLeft.Shield, facesRight.Shield), ("hit_flash", facesLeft.HitFlash, facesRight.HitFlash),
                     ("sparks", facesLeft.Sparks, facesRight.Sparks),
                 })
        {
            TimelineData timeline = Timeline(toLeft);
            if (Timeline(toRight).Serialize() != timeline.Serialize())
                throw new InvalidDataException($"The {name} of a Draygon cannon that faces right does not play as that of one that faces left.");
            timelines[name] = timeline;
        }

        WriteDraygonCannonHousings(timelines, folder);

        _tree.WriteData(file, cannon.Serialize());
    }
}
