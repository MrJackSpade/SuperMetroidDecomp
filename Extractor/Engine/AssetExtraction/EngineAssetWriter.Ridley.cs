using System.Globalization;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Areas.Ceres.Artwork;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Bosses.Ridley;
using SuperMetroid.Core.Bosses.Ridley.Artwork;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Corpses;
using SuperMetroid.Core.Enemies.Drawing;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Ridley, in Norfair and aboard Ceres station, and its fire.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The scene of a piece of Ridley's fire, which both fights use: "fireball", "flare" or "flame".</summary>
    /// <param name="what">The piece, whose word ends the scene's name.</param>
    private static string RidleyFireScene(string what) => $"res://game/bosses/ridley/ridley_{what}.tscn";

    /// <summary>
    /// Where the acid of Ridley's room in Norfair goes as his reveal completes, up for the fight: the height in pixels down from
    /// the room's top, how many pixels it moves an update, and how many updates it waits first. The room's relay sends it, as he
    /// tells it; the room's own effect gives the acid no speed.
    /// </summary>
    internal static (int Height, double Speed, int Delay) RidleyLiquidRise =>
        (RidleyLiquidDefinitions.BattleHeight, (double)Math.Abs(RidleyLiquidDefinitions.RiseVelocity.Pixels), RidleyLiquidDefinitions.RiseDelay);

    /// <summary>Where the acid of Ridley's room in Norfair goes as his death roar ends, drained: as <see cref="RidleyLiquidRise"/>.</summary>
    internal static (int Height, double Speed, int Delay) RidleyLiquidDrain =>
        (RidleyLiquidDefinitions.DrainedHeight, (double)Math.Abs(RidleyLiquidDefinitions.DrainVelocity.Pixels), RidleyLiquidDefinitions.DrainDelay);

    /// <summary>
    /// The data file of the colours of Ridley's arena in Norfair, which its room's relay shows a step of on the word he tells
    /// it: hidden in black, and after it each step of its coming out of the dark.
    /// </summary>
    internal const string RidleyArenaFile = "rooms/norfair_ridley_arena.json";

    /// <summary>How many steps Ridley's arena in Norfair comes out of the dark by.</summary>
    internal static int RidleyArenaRevealSteps => RidleyFadeDefinitions.ArenaReveal.Images.Count();

    /// <summary>Writes Ridley's two fights and the fire they both use.</summary>
    private void WriteRidley()
    {
        var norfair = RidleyFight("bosses/ridley.json", EnemyDefinitionId.Ridley, onCeres: false);
        string fireball = WriteRidleyFire(norfair);
        RidleyFireballShot(norfair, fireball, AreaId.Norfair);
        WriteNorfairRidley(norfair);
        List<RidleyPieceData> breakup = WriteRidleyBreakup(norfair);
        RidleyDeath(norfair, breakup);
        norfair.Write();

        var ceres = RidleyFight("bosses/ceres_ridley.json", EnemyDefinitionId.RidleyCeres, onCeres: true);
        RidleyFireballShot(ceres, fireball, AreaId.Ceres);
        WriteCeresRidley(ceres);
        RidleyDeath(ceres, breakup);
        ceres.Write();
    }

    /// <summary>The shades his eyes' and his body's showing end on, which leave him in his own colours.</summary>
    private static string[] RidleyShownShades =>
        [RidleyShades.Fade(RidleyFadeDefinitions.EyeFade.End).Key, RidleyShades.Fade(RidleyFadeDefinitions.BodyFade.End).Key];

    /// <summary>
    /// The colours one of Ridley's fights shows on his one set of pictures, as one change: his arrival's colours, his
    /// own hidden in black, and <paramref name="laid"/> over those, in the order the old game lays them over every
    /// picture of his.
    /// </summary>
    /// <param name="ridley">His file, whose folder of pictures the change is of.</param>
    /// <param name="onCeres">Whether the fight is the one aboard Ceres, whose first colours are its own.</param>
    /// <param name="laid">The keys of the shades laid over, the last on top; none for his own colours hidden.</param>
    /// <exception cref="InvalidDataException">
    /// The change holds in one region of his pictures only, and his pictures have no map of regions; or, aboard Ceres,
    /// the Baby's shade, which the old game lays between his arrival's colours and his own hidden, changes his pictures.
    /// </exception>
    private ColourChangeData RidleyLook(EngineEnemy<RidleyValues> ridley, bool onCeres, params string[] laid)
    {
        const string family = AssetFamilyNames.EnemySheetDirectoryName;
        string sheet = _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(onCeres ? EnemyDefinitionId.RidleyCeres : EnemyDefinitionId.Ridley));
        var places = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [ridley.Folder] = [sheet] };
        string arrival = (onCeres ? RidleyShades.CeresStart : RidleyShades.NorfairStart).Key;
        string over = string.Join('+', laid.Prepend((onCeres ? RidleyShades.CeresHidden : RidleyShades.NorfairHidden).Key));
        string shade = $"{arrival}+{over}";
        ColourChangeData change = ShadeChange(shade, family, places);
        foreach (KeyValuePair<string, Dictionary<string, string>> place in change)
        {
            foreach (KeyValuePair<string, string> colour in place.Value)
            {
                if (colour.Key.Contains('/', StringComparison.Ordinal))
                    throw new InvalidDataException($"The shade {shade} changes the colour {colour.Key} of Ridley's pictures in one region of them only, and his pictures have no map of regions.");
            }
        }

        if (onCeres)
        {
            // The Godot Ridley does not follow the Baby's shade, which is sound only while it changes nothing of his.
            foreach (CeresBabyShade baby in Enum.GetValues<CeresBabyShade>())
            {
                if (!SameChange(ShadeChange($"{arrival}+{RidleyShades.Baby(baby).Key}+{over}", family, places), change))
                    throw new InvalidDataException($"The Baby's shade {baby} changes the colours of Ceres Ridley's own pictures under {shade}, and the Godot Ridley does not follow the Baby's shade.");
            }
        }

        return change;
    }

    /// <summary>Whether two changes of colours change the same colours of the same places to the same colours.</summary>
    /// <param name="one">Either change.</param>
    /// <param name="other">The change it is compared with, in whatever order its places and colours are kept.</param>
    private static bool SameChange(ColourChangeData one, ColourChangeData other) =>
        one.Count == other.Count && one.All(place => other.TryGetValue(place.Key, out Dictionary<string, string>? colours)
            && place.Value.Count == colours.Count
            && place.Value.All(colour => colours.TryGetValue(colour.Key, out string? to) && to == colour.Value));

    /// <summary>
    /// Ridley's showing himself as a fade of opacity: unseen, then his eyes alone a step at a time, then the rest of
    /// him. The owner has it so (#3273): the old game brings his colours up from black and moves him among its layers
    /// as it does; here he stands at one depth and is faded in, the same number of steps for his eyes and for the
    /// rest, each step as much more opaque as the last.
    /// </summary>
    /// <param name="unseen">The old game's change that hides him: it names every colour of his pictures.</param>
    /// <param name="firstOfBody">The old change for the first step of his body's showing: the colours it leaves alone are his eyes'.</param>
    /// <param name="shown">The old change for the last step: his own colours, where they are not his pictures'.</param>
    /// <param name="steps">How many steps each of the two fades takes.</param>
    /// <exception cref="InvalidDataException">The old changes are not of one place, or tell no eyes from the rest.</exception>
    private static RidleyColoursData RidleyFadeByOpacity(ColourChangeData unseen, ColourChangeData firstOfBody, ColourChangeData shown, int steps)
    {
        if (unseen.Count != 1 || firstOfBody.Count != 1 || shown.Count > 1)
            throw new InvalidDataException("Ridley's colours change in more places than his one set of pictures.");
        string place = unseen.First().Key;
        Dictionary<string, string> hidden = unseen[place], body = firstOfBody[place];
        Dictionary<string, string>? own = shown.Count == 1 ? shown[place] : null;
        List<string> every = [.. hidden.Select(colour => colour.Key)];
        var eyes = every.Where(colour => !body.ContainsKey(colour)).ToHashSet(StringComparer.Ordinal);
        if (eyes.Count == 0 || eyes.Count == every.Count)
            throw new InvalidDataException("The first step of Ridley's body showing itself does not tell his eyes' colours from the rest.");

        // A colour as he shows it once he is wholly seen, and that colour so many parts of the steps opaque.
        string Own(string colour) => own is not null && own.TryGetValue(colour, out string? changed) ? changed : colour;
        string Faded(string colour, int parts) => Own(colour) + ((int)Math.Round(255.0 * parts / steps)).ToString("x2", System.Globalization.CultureInfo.InvariantCulture);
        ColourChangeData Step(Func<string, string?> shownAs)
        {
            var change = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string colour in every)
            {
                if (shownAs(colour) is { } to)
                    change[colour] = to;
            }

            return new ColourChangeData(StringComparer.Ordinal) { [place] = change };
        }

        var eyeSteps = new List<ColourChangeData>();
        var bodySteps = new List<ColourChangeData>();
        for (int step = 0; step < steps; step++)
        {
            int parts = step + 1;
            eyeSteps.Add(Step(colour => Faded(colour, eyes.Contains(colour) ? parts : 0)));

            // The body's last step is his own colours, which his fight gives.
            if (step < steps - 1)
                bodySteps.Add(Step(colour => eyes.Contains(colour) ? (Own(colour) == colour ? null : Own(colour)) : Faded(colour, parts)));
        }

        return new RidleyColoursData { Hidden = Step(colour => Faded(colour, 0)), Eyes = eyeSteps, Body = bodySteps };
    }

    /// <summary>Begins the data file of one of Ridley's fights with what both fights share.</summary>
    /// <param name="file">The file's path in the tree.</param>
    /// <param name="id">The old enemy he is in that fight.</param>
    /// <param name="onCeres">Whether the fight is the one aboard Ceres rather than in Norfair.</param>
    private EngineEnemy<RidleyValues> RidleyFight(string file, EnemyDefinitionId id, bool onCeres)
    {
        var ridley = Enemy<RidleyValues>(file, id);

        static string? Cue(RidleyBodyCue cue) => cue switch
        {
            RidleyBodyCue.Move move => string.Create(CultureInfo.InvariantCulture, $"move:{(int)move.Displacement.X}:{(int)move.Displacement.Y}"),
            RidleyBodyCue.SetClawHeight claws => claws.Height switch
            {
                RidleyClawHeight.Standing => "claws:standing",
                RidleyClawHeight.LegsHalfExtended => "claws:half",
                RidleyClawHeight.LegsExtended => "claws:extended",
                _ => throw new InvalidDataException($"Ridley's claws hang at {claws.Height}, which this does not know."),
            },
            RidleyBodyCue.Flip flip => "flip:" + EngineNames.Side(flip.Facing),
            RidleyBodyCue.Signal signal => signal.Kind switch
            {
                RidleyBodyCueKind.MayCutFireballingShort => "cut_short",
                RidleyBodyCueKind.Roar => "roar",
                RidleyBodyCueKind.StopRoaring => "stop_roaring",
                RidleyBodyCueKind.FaceForward => "face_forward",
                RidleyBodyCueKind.AimFireball => "aim",
                RidleyBodyCueKind.SpawnFireballWithAfterburn => "fireball:afterburn",
                RidleyBodyCueKind.SpawnFireballWithoutAfterburn => "fireball:plain",
                RidleyBodyCueKind.LiftOff => "lift_off",
                _ => throw new InvalidDataException($"Ridley's animation raises {signal.Kind}, which this does not know."),
            },
            _ => throw new InvalidDataException($"Ridley's animation raises {cue}, which this does not know."),
        };

        void Body(string name, RidleyBodySegment segment) =>
            ridley.Timeline(name, RidleyAnimations.Segments, RidleyAnimations.StartingWith(segment), Cue);
        void Faced(string name, RidleyFacedAnimation animation)
        {
            Body(name + "_left", animation.FacingLeft);
            Body(name + "_right", animation.FacingRight);
        }

        Faced("standing", RidleyAnimations.Standing);
        Faced("opening_roar", RidleyAnimations.OpeningRoar);
        Faced("fireballing", RidleyAnimations.Fireballing);
        Faced("transition_to_flying", RidleyAnimations.TransitionToFlying);
        // The cartridge has it die in Norfair alone; the game lets it be killed aboard Ceres too (#5052).
        Faced("death_roar", RidleyAnimations.DeathRoar);
        if (onCeres)
        {
            Faced("ceres_lunge", RidleyAnimations.CeresLunge);
            Faced("retrieve_baby", RidleyAnimations.RetrieveBabyMetroid);
            Faced("fireballing_end", RidleyAnimations.FireballingEnd);
        }
        else
        {
            // Only in Norfair does it turn about: aboard Ceres it has no picture facing out of the screen.
            Body("turn_left_to_right", RidleyBodySegment.TurnFromLeftToRight);
            Body("turn_right_to_left", RidleyBodySegment.TurnFromRightToLeft);
        }

        // The parts of it that can be touched and shot, by the picture its body shows.
        List<Box> BoxesOf(EnemyFrameId frame)
        {
            var boxes = new List<Box>();
            foreach (RidleyCollisionComponent component in RidleyCollision.ComponentsAt(frame))
            {
                foreach (EnemyHitboxRectangle box in component.Hitboxes)
                {
                    // Each box is written as a shot meets it; Samus's touch meets it a pixel down and right of that.
                    boxes.Add(EngineEnemy.ShotRect(
                        (int)component.Offset.X + box.Left, (int)component.Offset.Y + box.Top,
                        (int)component.Offset.X + box.Right, (int)component.Offset.Y + box.Bottom));
                }
            }

            return boxes.Count is > 0 and <= RidleyBodyParts
                ? boxes
                : throw new InvalidDataException($"Ridley's frame {frame} has {boxes.Count} parts to touch and shoot, where the Godot Ridley has {RidleyBodyParts} colliders for them.");
        }

        var poses = new Dictionary<string, List<Box>>(StringComparer.Ordinal);
        foreach (EnemyFrameId frame in RidleyCollisionDefinitions.BodyFrames)
        {
            if (onCeres && frame == EnemyFrameId.RidleyBodyForward)
                continue;
            poses[ridley.Picture(frame)] = BoxesOf(frame);
        }

        // Until its first pose places them, its parts lie where its standing pose has them.
        List<Box> standing = BoxesOf(onCeres ? EnemyFrameId.RidleyBodyLeft : EnemyFrameId.RidleyBodyRight);
        for (int part = 0; part < RidleyBodyParts; part++)
        {
            Box box = standing[Math.Min(part, standing.Count - 1)];
            foreach (string name in new[] { $"Part{part + 1}", $"Part{part + 1}Touch" })
                ridley.Collider(name, box.Left, box.Top, box.Width, box.Height);
        }

        ridley.BodyColliders("Body")
            .Collider("TailTip", -RidleyTailDefinitions.TipArmourReach, -RidleyTailDefinitions.TipArmourReach, RidleyTailDefinitions.TipArmourReach * 2, RidleyTailDefinitions.TipArmourReach * 2)
            .Collider("TailJoint", -RidleyTailDefinitions.InnerJointArmourReach, -RidleyTailDefinitions.InnerJointArmourReach,
                RidleyTailDefinitions.InnerJointArmourReach * 2, RidleyTailDefinitions.InnerJointArmourReach * 2);

        // Its wings beat through their poses in turn from the pose its fight begins in; one path names both sides.
        IReadOnlyList<RidleyWingPose> beat = RidleySupplementalVisualDefinitions.WingBeat;
        RidleyWingPose firstPose = onCeres ? RidleyWingDefinitions.CeresFirstPose : RidleyWingDefinitions.NorfairFirstPose;
        int first = beat.ToList().IndexOf(firstPose);
        if (first < 0)
            throw new InvalidDataException("The pose Ridley's wings begin in is not one of their beat.");
        var wings = new List<string>();
        for (int pose = 0; pose < beat.Count; pose++)
        {
            RidleyWingPose shown = beat[(first + pose) % beat.Count];
            string left = ridley.Picture(shown.FacingLeft).Replace("_facing_left_", "_facing_{side}_", StringComparison.Ordinal);
            string right = ridley.Picture(shown.FacingRight).Replace("_facing_right_", "_facing_{side}_", StringComparison.Ordinal);
            if (left != right || !left.Contains("{side}", StringComparison.Ordinal))
                throw new InvalidDataException($"Ridley's wing pictures {left} and {right} are not one picture named for each side.");
            wings.Add(left);
        }

        IEnumerable<EnemyFrameId> links = RidleyTailDefinitions.ShaftLinks.Select(link => link.Frame).Prepend(RidleyTailDefinitions.BaseLink.Frame);
        TurnArcs<EnemyFrameId> tips = RidleySupplementalVisualDefinitions.TailTipFrames;

        // Its colours as it shows itself, each a change of the colours of its one set of pictures: the dark it waits
        // in, its eyes and then the rest of it coming out of that dark. The last step of its body's showing is its own
        // colours, which aboard Ceres it keeps and in Norfair the band of its health gives.
        IReadOnlyList<RidleyFadeImage> eyes = RidleyFadeDefinitions.EyeFade.Images, body = RidleyFadeDefinitions.BodyFade.Images;
        if (eyes.Count != body.Count)
            throw new InvalidDataException("Ridley's eyes and body come out of the dark in different numbers of steps, where the Godot Ridley has one number for both.");
        string eyesShown = RidleyShades.Fade(RidleyFadeDefinitions.EyeFade.End).Key;
        RidleyColoursData colours = RidleyFadeByOpacity(
            RidleyLook(ridley, onCeres),
            RidleyLook(ridley, onCeres, eyesShown, RidleyShades.Fade(body[0]).Key),
            RidleyLook(ridley, onCeres, eyesShown, RidleyShades.Fade(body[^1]).Key),
            eyes.Count);
        if (onCeres)
            colours.Own = RidleyLook(ridley, onCeres, RidleyShownShades);

        (Offset16<RoomPixels> least, Offset16<RoomPixels> greatest) = onCeres
            ? (CeresRidleyArenaDefinitions.MovementMinimum, CeresRidleyArenaDefinitions.MovementMaximum)
            : (NorfairRidleyArenaDefinitions.MovementMinimum, NorfairRidleyArenaDefinitions.MovementMaximum);
        ridley
            .With(v => v.RevealDelay = onCeres ? CeresRidleyFightDefinitions.RevealDelayUpdates : NorfairRidleyRevealDefinitions.RevealDelayUpdates)
            .With(v => v.FadeSteps = eyes.Count)
            .With(v => v.EyeFadeStepUpdates = RidleyEyeFadeDefinitions.ShadeUpdates)
            .With(v => v.EyeHoldUpdates = RidleyEyeFadeDefinitions.HoldUpdates)
            .With(v => v.BodyFadeStepUpdates = RidleyShadeDefinitions.BodyFadeShadeUpdates)
            .With(v => v.BeforeRoarUpdates = RidleyShadeDefinitions.BeforeRoarUpdates)
            .With(v => v.TailDamage = onCeres ? RidleyTailDefinitions.CeresTipDamage : RidleyTailDefinitions.NorfairTipDamage)
            .With(v => v.RoarSound = EngineNames.Sound(RidleySoundDefinitions.Roar))
            .With(v => v.WingPaces = [12, 14, 16, 18, 28, 32, 40, 48])
            .With(v => v.MostSpeed = Pixels.FromWhole(5))
            // Its claws, by how its legs hang.
            .With(v => v.ClawsBehind = 12)
            .With(v => v.ClawsDownStanding = 35)
            .With(v => v.ClawsDownHalf = 46)
            .With(v => v.ClawsDownExtended = 56)
            .With(v => v.WingBeatCount = 32)
            .With(v => v.FirstWingCount = 32)
            .With(v => v.TakeOffWingCount = 8)
            .With(v => v.FireballAfterburns = 3)
            .With(v => v.LiftOffVelocity = Pixels.FromNumber(-1.375))
            .With(v => v.Muzzle = At(25, -43))
            // The arc ahead of and below it its fireballs are aimed within, in 256ths of a turn from straight down
            // toward the right.
            .With(v => v.FireballSteepestLeft = 235)
            .With(v => v.FireballShallowestLeft = 176)
            .With(v => v.FireballBehindLeft = 64)
            .With(v => v.FireballSteepestRight = 21)
            .With(v => v.FireballShallowestRight = 80)
            .With(v => v.FireballBehindRight = 192)
            // Its flight toward a place.
            .With(v => v.GentlestPullDivisor = 16)
            .With(v => v.ReversalCheck = Pixels.FromNumber(0.03125))
            .With(v => v.SwoopSpeedGain = Pixels.FromNumber(0.125))
            .With(v => v.ArrivalReach = 8)
            .With(v => v.SwoopStartDivisor = 15)
            .With(v => v.DeathDivisor = 16)
            // Its tail's swaying and lashing.
            .With(v => v.TailWhipChance = 240)
            .With(v => v.TailWhipNearness = 128)
            .With(v => v.TailSlowSwayLeftOf = 112)
            .With(v => v.TailAimBelowSamus = 24)
            .With(v => v.TailMissileReach = 64)
            .With(v => v.TailRoot = At(32, 16))
            .With(v => v.Tail = RidleyTailMade())
            .With(v => v.TailTipReach = 14)
            .With(v => v.TailTipArmourReach = RidleyTailDefinitions.TipArmourReach)
            .With(v => v.TailJointArmourReach = RidleyTailDefinitions.InnerJointArmourReach)
            // The old game counts the angle as a part of a turn; the first picture's arc begins a little before straight down.
            .With(v => v.TailTipArcStart = (int)(sbyte)tips.Start.RawValue)
            .With(v => v.PoseBoxes = poses)
            .With(v => v.FlightBounds = new EdgesData { Left = (int)least.X, Top = (int)least.Y, Right = (int)greatest.X, Bottom = (int)greatest.Y })
            .With(v => v.WingPictures = wings)
            .With(v => v.TailPictures = [.. links.Select(link => ridley.Picture(link))])
            .With(v => v.TailTipPictures = [.. tips.InTurnOrder.Select(tip => ridley.Picture(tip))])
            .With(v => v.Colours = colours);
        return ridley;
    }

    /// <summary>His tail as it is made, the same in both fights: its links, its swings and its limits (#5858).</summary>
    private static RidleyTailData RidleyTailMade()
    {
        static RidleyTailLinkData Link(int rest, int longest, int angle) =>
            new() { Rest = Pixels.FromWhole(rest), Longest = Pixels.FromWhole(longest), Angle = angle };

        return new RidleyTailData
        {
            // The base, two pixels from the hip and pointing straight down; the five links of the shaft, each eight pixels
            // from the one before and a sixteenth of a turn further round, which stretch to 24, 24, 22, 22 and 18 pixels; the tip.
            Links =
            [
                Link(2, 2, 0),
                Link(8, 24, 16), Link(8, 24, 32), Link(8, 22, 48), Link(8, 22, 64), Link(8, 18, 80),
                Link(5, 5, 96),
            ],
            SlowSwing = 1,
            FastSwing = 2,
            WhipSwing = 8,
            StabSwing = 3,
            FirstStagger = 17,
            LashStretch = Pixels.FromWhole(12),
            Spacing = 16,
            ExtensionSpeed = Pixels.FromNumber(0.9375),
            SwayAhead = 16,
            SwayBehind = 64,
            // A lash aimed between these, in 256ths of a turn from straight down toward the right, would pass through his body.
            BodyArcStart = 24,
            BodyArcEnd = 232,
        };
    }

    /// <summary>How many colliders the Godot Ridley has for the parts of its body, each a pair: one shots meet and one that hurts.</summary>
    private const int RidleyBodyParts = 5;

    /// <summary>Gives one of Ridley's fights its fireball, which does the harm of the fight's area.</summary>
    /// <param name="ridley">The fight's file, which the fireball is added to.</param>
    /// <param name="timeline">The path of the fireball's timeline (<see cref="WriteRidleyFire"/>).</param>
    /// <param name="area">The area the fight is in, which chooses the damage.</param>
    private static void RidleyFireballShot(EngineEnemy<RidleyValues> ridley, string timeline, AreaId area) =>
        ridley.Shot("fireball", RoomEnemyProjectileKind.RidleyFireball, (_, shot, projectile) =>
        {
            shot.Damage = RidleyProjectileDamage.ForArea(area);
            shot.Scene = RidleyFireScene("fireball");
            shot.Speed = EngineNames.Distance(RidleyFireballDefinitions.FireballSpeed);
            projectile.Timeline = timeline;
            projectile.PictureOffset = EngineEnemy.NoOffset();
            // It moves itself, and meets terrain its own way.
            projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
        });

    /// <summary>
    /// Writes Ridley's fire, which both fights use, its pictures as the Ridley given draws them: the fireball's
    /// timeline, which is returned, and the flare a fireball leaves where it strikes and the flames a flare sends
    /// along the surface, each a shot of its own with its data.
    /// </summary>
    /// <param name="ridley">The file of the fight whose pictures the fire is drawn from.</param>
    private string WriteRidleyFire(EngineEnemy<RidleyValues> ridley)
    {
        static string? Cue(RidleyFireballCue cue) => cue switch
        {
            RidleyFireballCue.StopMoving => "stop",
            RidleyFireballCue.BeginFlight => "fly",
            RidleyFireballCue.SpawnHorizontalAfterburns or RidleyFireballCue.SpawnVerticalAfterburns => "flames",
            RidleyFireballCue.SpawnNextAfterburn => "next",
            RidleyFireballCue.Delete => "end",
            _ => throw new InvalidDataException($"Ridley's fire raises {cue}, which this does not know."),
        };
        // The old game draws his fireballs and every flame of them in the projectiles' shared colours, not their sheet's own.
        string Timeline(string name, RidleyFireballSegment segment) =>
            ridley.SpawnedTimeline(name, RidleyFireballAnimations.Segments, RidleyFireballAnimations.StartingAt[segment], Cue,
                SuperMetroid.Core.Enemies.Drawing.EnemyShades.ProjectileLook.Key);

        // A shot of its fire, as a file of its own: a flare's is launched by the fireball, and a flame's by the flare.
        string Shot(string name, RoomEnemyProjectileKind kind, string scene, string timeline)
        {
            EnemyProjectileDefinition old = EnemyProjectileDefinitionCatalog.Definitions[kind];
            string file = $"{ridley.Folder}/{name}_shot.json";
            _tree.WriteData(file, new ShotData
            {
                Damage = old.Damage,
                Scene = scene,
                Projectile = new ProjectileData
                {
                    // Something of no size still lies somewhere: one pixel.
                    Width = Math.Max(1, old.Radius.X * 2),
                    Height = Math.Max(1, old.Radius.Y * 2),
                    // It moves itself, and meets terrain its own way.
                    MeetingTerrain = ProjectileTerrain.PassesThrough,
                    MeetingTarget = old.Properties.HasFlag(EnemyProjectilePropertyFlags.PersistsOnContact) ? ProjectileTarget.PassesThroughAndRehits : ProjectileTarget.Ends,
                    MetByShot = old.Properties.HasFlag(EnemyProjectilePropertyFlags.BlocksShots) ? ProjectileMetBy.Destroyed : ProjectileMetBy.Ignored,
                    ViewMargin = -1,
                    Timeline = timeline,
                    PictureOffset = EngineEnemy.NoOffset(),
                },
            }.Serialize());
            return file;
        }

        EnemyProjectileDefinition across = EnemyProjectileDefinitionCatalog.Definitions[RoomEnemyProjectileKind.RidleyHorizontalAfterburn];
        if (across != EnemyProjectileDefinitionCatalog.Definitions[RoomEnemyProjectileKind.RidleyVerticalAfterburn])
            throw new InvalidDataException("Ridley's flames that run across and those that run up and down differ, where the Godot game has one flame for both.");
        PixelVelocity<RoomPixels> right = RidleyAfterburnDefinitions.Right, down = RidleyAfterburnDefinitions.Down;
        if (right.X != down.Y || right.X != -RidleyAfterburnDefinitions.Left.X || down.Y != -RidleyAfterburnDefinitions.Up.Y)
            throw new InvalidDataException("Ridley's flames race at different speeds each way, where the Godot game has one speed for all.");

        string flame = Shot("flame", RoomEnemyProjectileKind.RidleyHorizontalAfterburn, RidleyFireScene("flame"), Timeline("flame", RidleyFireballSegment.DirectionalAfterburn));
        string flareAcross = Shot("flare_across", RoomEnemyProjectileKind.RidleyAfterburnCenter, RidleyFireScene("flare"), Timeline("flare_across", RidleyFireballSegment.HorizontalCenter));
        string flareDown = Shot("flare_down", RoomEnemyProjectileKind.RidleyAfterburnCenter, RidleyFireScene("flare"), Timeline("flare_down", RidleyFireballSegment.VerticalCenter));
        string final = Timeline("flame_final", RidleyFireballSegment.AfterburnFinal);
        // The fireball, the flare and the flame, each a scene and a class of its own, read the one file.
        ridley.ProjectileData("bosses/ridley_fire.json", new RidleyFireballValues
            {
                FlareAcross = flareAcross,
                FlareDown = flareDown,
                Flame = flame,
                FinalTimeline = final,
                FlameSpeed = (int)right.X.Pixels,
            }.Serialize());

        return Timeline("fireball", RidleyFireballSegment.Fireball);
    }

    /// <summary>Gives one of Ridley's fights his death: the blasts over him and the pieces he breaks into, the same in both.</summary>
    /// <param name="ridley">The fight's file, which his death is added to.</param>
    /// <param name="breakup">The pieces, written once for both fights (<see cref="WriteRidleyBreakup"/>).</param>
    private void RidleyDeath(EngineEnemy<RidleyValues> ridley, List<RidleyPieceData> breakup) => ridley
        .With(v => v.ExplosionEffect = DustFile(DustExplosionAnimation.SmallExplosion))
        .With(v => v.PieceEndEffect = DeathFile(EnemyDeathExplosion.Small))
        // The blasts about him as he dies join only a queue holding at most two.
        .With(v => v.ExplosionSound = EngineNames.Sound(RidleySoundDefinitions.DeathExplosion, SoundRequestPriority.Low))
        .With(v => v.DeathRoarUpdates = 33)
        .With(v => v.DeathExplosionsUpdates = 161)
        .With(v => v.DeathExplosionEvery = 5)
        .With(v => v.PieceDrag = Pixels.FromNumber(0.015625))
        .With(v => v.DeathExplosions = EngineNames.List(DeathExplosionScatterDefinitions.Offsets.Select(at => new Point { X = (int)at.X, Y = (int)at.Y })))
        .With(v => v.Breakup = breakup);

    /// <summary>Writes the pieces Ridley breaks into, in the folder of <paramref name="ridley"/>'s pictures, and returns what his data says of them.</summary>
    /// <param name="ridley">The file of the fight whose folder the pieces' pictures go in.</param>
    private List<RidleyPieceData> WriteRidleyBreakup(EngineEnemy<RidleyValues> ridley)
    {
        const string family = AssetFamilyNames.EnemySheetDirectoryName;

        // The pieces it breaks into. Each is one picture, in the colours of a Ridley whose health is gone.
        string breakupFolder = ridley.Folder + "/breakup";
        EngineSheetPictures pieces = _sheets.CutShades(_tree, family, breakupFolder,
            _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.RidleyBreakupPiece)), RidleyShades.Health(RidleyHealthShadeDefinitions.LeastHurtFirst[^1]).Key);
        string Piece(string name, EnemyFrameId frame)
        {
            string file = $"{breakupFolder}/{name}.json";
            _tree.WriteData(file, new TimelineData
            {
                Steps = [new TimelineStepData { Picture = pieces.Of(EnemySheetDefinitions.FrameName(frame)), Updates = RidleyBreakupFrameDefinitions.PictureShowingUpdates }],
                LoopsTo = 0,
                Offset = new Point { X = pieces.OffsetX, Y = pieces.OffsetY },
            }.Serialize());
            return file;
        }

        // The links of the Godot Ridley's tail, from its base to its tip.
        RidleyExplosionPart[] tail =
        [
            RidleyExplosionPart.TailBase, RidleyExplosionPart.TailFirstShaftLink, RidleyExplosionPart.TailSecondShaftLink, RidleyExplosionPart.TailThirdShaftLink,
            RidleyExplosionPart.TailFourthShaftLink, RidleyExplosionPart.TailInnerJoint, RidleyExplosionPart.TailTip,
        ];
        IReadOnlyList<EnemyFrameId> tips = RidleySupplementalVisualDefinitions.TailTipFrames.InTurnOrder;
        for (int tip = 0; tip < tips.Count; tip++)
            Piece("tail_tip_" + tip.ToString(CultureInfo.InvariantCulture), tips[tip]);
        var breakup = new List<RidleyPieceData>();
        foreach (RidleyExplosionPart part in RidleyExplosionDefinitions.BreakupOrder)
        {
            string name = EngineSheets.FileName(part.ToString());
            var piece = new RidleyPieceData();
            int link = Array.IndexOf(tail, part);
            if (part == RidleyExplosionPart.TailTip)
            {
                piece.Effect = $"{breakupFolder}/tail_tip_{{tip}}.json";
                piece.Tail = link;
            }
            else if (link >= 0)
            {
                piece.Effect = Piece(name, RidleyExplosionDefinitions.TailFrames[part]);
                piece.Tail = link;
            }
            else
            {
                RidleyExplosionBodyPartDefinition placed = RidleyExplosionDefinitions.BodyParts[part];
                Piece(name + "_left", placed.FacingLeftFrame);
                Piece(name + "_right", placed.FacingRightFrame);
                piece.Effect = $"{breakupFolder}/{name}_{{side}}.json";
                piece.X = (int)placed.FacingLeftOffset.X;
                piece.Y = (int)placed.FacingLeftOffset.Y;
            }

            piece.Updates = RidleyExplosionDefinitions.LifetimeUpdates[part];
            breakup.Add(piece);
        }

        return breakup;
    }

    /// <summary>One leg of a swoop of Ridley's.</summary>
    /// <param name="updates">How many updates the leg lasts.</param>
    /// <param name="turn">How far his heading turns each update of it, in 256ths of a 256th of a turn.</param>
    /// <param name="heading">The heading he turns no further than in it, in the same, from straight down toward the right.</param>
    /// <returns>The leg, as his data has it.</returns>
    private static RidleySwoopLegData RidleySwoopLeg(int updates, int turn, int heading) => new() { Updates = updates, Turn = turn, Heading = heading };

    /// <summary>Gives Ridley's fight in Norfair what only it has: its health's bands and colours, its arena, and what it leaves as it dies.</summary>
    /// <param name="ridley">The Norfair fight's file, begun by <see cref="RidleyFight"/>.</param>
    private void WriteNorfairRidley(EngineEnemy<RidleyValues> ridley)
    {
        RidleyBandData Band(NorfairRidleyHealthBand band, int? below)
        {
            var written = new RidleyBandData();
            if (below is { } health)
                written.Below = health;
            written.HoverDivisor = band.HoverDivisor;
            written.GrabDivisor = band.GrabDivisor;
            // Its own colours, with the band's look of its health laid over them where the band has one.
            written.Colours = band.HealthShade is { } shade
                ? RidleyLook(ridley, onCeres: false, [.. RidleyShownShades, RidleyShades.Health(shade).Key])
                : RidleyLook(ridley, onCeres: false, RidleyShownShades);
            written.Pogo = EngineNames.List(EngineNames.Each(band.PogoLaunch).Select(pogo => new RidleyPogoData
            {
                Across = EngineNames.Distance(pogo.Velocity.X),
                Up = EngineNames.Distance(-pogo.Velocity.Y),
                RiseGain = EngineNames.Distance(pogo.UpwardAcceleration),
                FallGain = EngineNames.Distance(pogo.DownwardAcceleration),
            }));
            return written;
        }

        var bands = new List<RidleyBandData>();
        foreach (NorfairRidleyWoundBand wound in NorfairRidleyHealthBandDefinitions.WoundedLowestFirst)
            bands.Add(Band(wound.Band, wound.HealthBelow));
        bands.Add(Band(NorfairRidleyHealthBandDefinitions.Unhurt, null));

        static DigitFieldData Field(RandomSampleField field) => new() { From = field.Shift, Digits = field.Width };
        static RidleyAcrossData Across(int facingLeft, int turning, int facingRight) => new() { FacingLeft = facingLeft, Turning = turning, FacingRight = facingRight };
        // Its arena's colours: hidden in black as it arrives, and each step of its coming out of the dark laid over that.
        SortedDictionary<string, string> arena = RoomPlacesOf(EnemyDefinitionId.Ridley);
        string hiddenArena = RidleyShades.NorfairHidden.Key;
        var arenaColours = new RidleyArenaData
        {
            Hidden = ShadeChange(hiddenArena, arena),
            Reveal = EngineNames.List(RidleyFadeDefinitions.ArenaReveal.Images.Select(image => ShadeChange($"{hiddenArena}+{RidleyShades.Fade(image).Key}", arena))),
        };
        // He keeps them as his values give them; his room's relay shows them, a step on each word he tells it: the same
        // changes, written to a file of the room's own.
        ridley.With(v => v.ArenaColours = arenaColours);
        WriteToldColourSteps(RidleyArenaFile, [arenaColours.Hidden, .. arenaColours.Reveal]);
        ridley
            .With(v => v.ArenaRevealUpdates = NorfairRidleyRevealDefinitions.RevealStepCount * NorfairRidleyRevealDefinitions.RevealStepUpdates + NorfairRidleyRevealDefinitions.BeforeFirstStepUpdates)
            .With(v => v.ArenaRevealStepUpdates = NorfairRidleyRevealDefinitions.RevealStepUpdates)
            .With(v => v.WoundedHealth = NorfairRidleyMotionDefinitions.WoundedAttackHealth)
            .With(v => v.DeathLunges = RidleyLungeDefinitions.DeathLungeLimit)
            .With(v => v.ArenaEntry = At(64, 256))
            .With(v => v.DeathSpot = At(128, 328))
            .With(v => v.ArenaMapRows = 2)
            .With(v => v.TurnHeldUpdates = 1)
            .With(v => v.StartPlace = At(96, 394))
            // Hurt, it acts every other update, and its grip on Samus loosens.
            .With(v => v.HurtActsEvery = 2)
            .With(v => v.HurtLagMost = 8)
            .With(v => v.HurtLagEase = 4)
            .With(v => v.ArenaEntryDivisor = 2)
            // Its hovering after a lunge that missed.
            .With(v => v.HoverUpdates = 129)
            .With(v => v.HoverAcross = Across(192, 96, 96))
            .With(v => v.HoverHeight = 256)
            // Its swoop: where it starts, and its legs, each with how long it lasts, how far its heading turns an
            // update and the heading it turns to, in 256ths of a 256th of a turn, and the speed it moves toward.
            .With(v => v.SwoopStartAcross = Across(192, 64, 64))
            .With(v => v.SwoopStartHeight = 128)
            .With(v => v.SwoopDrop = RidleySwoopLeg(33, 32, 512))
            .With(v => v.SwoopDropSpeed = 4.5)
            .With(v => v.SwoopAcross = RidleySwoopLeg(21, 320, 64 * 256))
            .With(v => v.SwoopAcrossSpeed = 5)
            .With(v => v.SwoopTurnUp = RidleySwoopLeg(17, 512, 120 * 256))
            .With(v => v.SwoopTurnUpSpeed = 3)
            .With(v => v.SwoopClimb = RidleySwoopLeg(33, 1024, 120 * 256))
            .With(v => v.SwoopClimbSpeed = 3)
            .With(v => v.SwoopRecover = RidleySwoopLeg(33, 0, 128 * 256))
            .With(v => v.SwoopRecoverSpeed = 1.75)
            // Its sweeping from wall to wall as Samus spin jumps.
            .With(v => v.SweepTailSpacing = 11)
            .With(v => v.SweepTailExtension = Pixels.FromNumber(1.5))
            .With(v => v.SweepFirstUpdates = 33)
            .With(v => v.SweepUpdates = 129)
            .With(v => v.SweepBehindAcross = Across(192, 128, 64))
            .With(v => v.SweepAheadAcross = Across(64, 128, 192))
            .With(v => v.SweepLowest = 352)
            .With(v => v.SweepFireChance = 128)
            .With(v => v.SamusLowInRoom = 352)
            // Its bouncing on its tail.
            .With(v => v.PogoHeight = 288)
            .With(v => v.PogoSideAcross = Across(176, 128, 96))
            .With(v => v.PogoDivisor = 16)
            .With(v => v.PogoSettleUpdates = 33)
            .With(v => v.PogoUpdates = 129)
            .With(v => v.PogoSnatchReach = At(4, 4))
            .With(v => v.SnatchLift = Pixels.FromWhole(2))
            .With(v => v.PogoMostFall = Pixels.FromWhole(6))
            .With(v => v.PogoDustBelowTip = 12)
            .With(v => v.PogoShakeStrength = 2)
            .With(v => v.PogoShakeUpdates = 4)
            .With(v => v.BounceLinkLength = Pixels.FromWhole(12))
            .With(v => v.StabLinkLength = Pixels.FromWhole(10))
            .With(v => v.BouncesToFire = 2)
            .With(v => v.PogoAwayChance = 1365)
            .With(v => v.TailTipFloorReach = 16)
            .With(v => v.TailLinksProbed = 4)
            .With(v => v.TailLinkFloorReach = 18)
            // Its lunge to seize Samus, and its carrying her.
            .With(v => v.GrabPastSamus = 32)
            .With(v => v.GrabClawsDown = 35)
            .With(v => v.GrabAim = At(16, -4))
            .With(v => v.GrabClawReach = At(8, 12))
            .With(v => v.CarryUpdates = 33)
            .With(v => v.CarryRiseUpdates = 33)
            .With(v => v.CarryDivisor = 16)
            .With(v => v.CarryHeight = 256)
            .With(v => v.CarryHighAbove = 320)
            .With(v => v.CarryLift = 64)
            .With(v => v.CarryAcross = Across(64, 0, 208))
            .With(v => v.GripDrawIn = 4)
            .With(v => v.ReleaseTailSpacing = 8)
            .With(v => v.TailSpacing = 16)
            .With(v => v.TailExtension = Pixels.FromNumber(0.9375))
            .With(v => v.CarryReleaseUpdates = 65)
            .With(v => v.ReleaseAcross = Across(176, 0, 80))
            .With(v => v.ReleaseHeight = 224)
            // Its death.
            .With(v => v.DeathReversalBoost = Pixels.FromNumber(0.0625))
            .With(v => v.DeathSpotReach = 4)
            .With(v => v.PiecesFallUpdates = 33)
            .With(v => v.DeathStillUpdates = 257)
            // Of eight chances, how many are for which attack.
            .With(v => v.WoundedPogoChances = 4)
            .With(v => v.GrabChances = 6)
            .With(v => v.PogoChances = 4)
            .With(v => v.RoomMiddle = 128)
            // The corners it keeps to, out of a power bomb's way.
            .With(v => v.DodgeSplit = At(128, 256))
            .With(v => v.DodgeTopLeft = At(80, 192))
            .With(v => v.DodgeBottomRight = At(192, 384))
            .With(v => v.DustEffect = DustFile(DustExplosionAnimation.SmallDustCloud))
            .With(v => v.BounceSound = EngineNames.Sound(EnemySound.BigExplosion))
            .With(v => v.DeathDrops = NorfairRidleyArenaDefinitions.DeathDrops)
            // The window in which he meets Samus, from its margins left of and above the camera's corner.
            .With(v => v.TouchMarginAcross = RidleyCollisionDefinitions.InteractionWindowMargin.X)
            .With(v => v.TouchMarginDown = RidleyCollisionDefinitions.InteractionWindowMargin.Y)
            .With(v => v.TouchWindowWidth = RidleyCollisionDefinitions.InteractionWindowSize.X)
            .With(v => v.TouchWindowHeight = RidleyCollisionDefinitions.InteractionWindowSize.Y)
            .With(v => v.HealthBands = bands)
            .With(v => v.ScatteredDrops = Drops(ridley.Definition.Drops) ?? throw new InvalidDataException("Ridley scatters nothing when it is gone."))
            .With(v => v.DropScatter = new ScatterData
            {
                X = (int)NorfairRidleyArenaDefinitions.DeathDropCorner.X,
                Y = (int)NorfairRidleyArenaDefinitions.DeathDropCorner.Y,
                Across = Field(EnemyDropScatterDefinitions.NarrowArenaHorizontalScatter),
                Down = Field(EnemyDropScatterDefinitions.ArenaBandVerticalScatter),
            });
        if (Drops(RoomEnemyDefinitionCatalog.ById[EnemyDefinitionId.RidleyBreakupPiece].Drops) is { } pieceDrops)
            ridley.With(v => v.PieceDrops = pieceDrops);
        // It leaves nothing of its own as it goes: what it scatters is all.
        ridley.Data.Drops = null;
        ridley.Data.Death = null;
    }

    /// <summary>Gives Ridley's fight aboard Ceres what only it has: how it is driven off, and the capsule in its claws.</summary>
    /// <param name="ridley">The Ceres fight's file, begun by <see cref="RidleyFight"/>.</param>
    private void WriteCeresRidley(EngineEnemy<RidleyValues> ridley)
    {
        // The capsule. The old game draws it in the hurt flash's look on every update, never in the shades its colour
        // cues lay over Ridley's own, so it shows one set of pictures in one set of colours.
        string spawner = EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.RidleyCeres);
        string[] frames = [.. Enum.GetValues<CeresBabyPose>().Select(pose => EnemySheetDefinitions.EncounterFrameName(CeresBabyFrameDefinitions.ShownFrames.Of(pose)))];
        EngineSheetPictures capsule = _sheets.CutSpawnedShade(_tree, $"{ridley.Folder}_baby", spawner, frames, EnemyShades.HurtFlash.Key);

        TimelineData Baby(CeresBabySegment segment)
        {
            static string? Cue(CeresBabyCue cue) => cue switch
            {
                CeresBabyCue.ReactsToMotion => "reacts",
                CeresBabyCue.Cries => "cries",
                // Its colour cues change nothing the capsule is drawn in.
                CeresBabyCue.UpdateColors => null,
                _ => throw new InvalidDataException($"The capsule's animation raises {cue}, which this does not know."),
            };

            TimelineData timeline = EngineTimelines.Of(CeresBabyAnimations.Segments, CeresBabyAnimations.StartingWith(segment),
                pose => capsule.Of(EnemySheetDefinitions.EncounterFrameName(CeresBabyFrameDefinitions.ShownFrames.Of(pose))), Cue);
            // Its visual is one of Ridley's, whose pictures lie from another corner.
            timeline.Offset = At(capsule.OffsetX - ridley.Pictures.OffsetX, capsule.OffsetY - ridley.Pictures.OffsetY);
            return timeline;
        }

        // The bands of hits taken that lay a look of its health over its own colours. A band with no look leaves the
        // colours as they are, which, as hits only add up, is the last band's look reached below it.
        var bands = new List<RidleyBandData>();
        foreach (CeresRidleyHealthBand band in CeresRidleyHealthBandDefinitions.HighestFirst)
        {
            if (band.HealthShade is { } shade)
                bands.Add(new RidleyBandData { Hits = band.MinimumHits, Colours = RidleyLook(ridley, onCeres: true, [.. RidleyShownShades, RidleyShades.Health(shade).Key]) });
        }

        ridley.With(v => v.HealthBands = bands);

        ridley
            .Timeline("baby_idle", Baby(CeresRidleyBabyScene.SilentAnimation))
            .Timeline("baby_expressive", Baby(CeresRidleyBabyScene.MovingAnimation))
            .With(v => v.HitsToDriveOff = CeresRidleyFightDefinitions.HitsToDriveOff)
            // The game's own (#5394): three times the cartridge's, where play is not held to it.
            .With(v => v.OwnPlayHitsTimes = 3)
            .With(v => v.SamusLowEnergy = CeresRidleyFightDefinitions.SamusLowEnergy)
            .With(v => v.HoverPoint = At(192, 100))
            .With(v => v.RetreatPoint = At(192, -128))
            .With(v => v.StartPlace = At(186, 169))
            // The capsule: where it is held, how it is taken up again, and its fall.
            .With(v => v.BabyInArms = At(-16, 22))
            .With(v => v.BabyInFeet = At(14, 66))
            .With(v => v.RetrieveFrom = At(10, 56))
            .With(v => v.RetrieveReach = 8)
            .With(v => v.RetrieveVelocity = Pixels.FromWhole(-2))
            .With(v => v.RetrieveDivisor = 4)
            .With(v => v.BabyFallGain = Pixels.FromNumber(0.03125))
            .With(v => v.BabyFloor = 192)
            .With(v => v.FireCutShortUpdates = 9)
            .With(v => v.WallShakeSpeed = Pixels.FromNumber(2.5))
            .With(v => v.WallShakeStrength = 3)
            .With(v => v.WallShakeUpdates = 12)
            .With(v => v.CurlLeastSpacing = 8)
            // Its rise from the floor.
            .With(v => v.LiftOffGain = Pixels.FromNumber(0.0625))
            .With(v => v.LiftOffSlowsAbove = 112)
            .With(v => v.LiftOffSlowing = Pixels.FromNumber(0.078125))
            .With(v => v.LiftOffEndsAbove = 80)
            // Its hovering, and what chance picks after it: of sixteen, which lunge and which swoop.
            .With(v => v.CeresHoverDivisor = 16)
            .With(v => v.HoverWaitUpdates = 124)
            .With(v => v.LungeRollFrom = 4)
            .With(v => v.LungeRollBelow = 9)
            .With(v => v.SwoopRollFrom = 10)
            .With(v => v.SwoopRollBelow = 15)
            // Its breathing fire.
            .With(v => v.FireballWaitUpdates = 48)
            .With(v => v.FireballLeastSpeed = Pixels.FromNumber(0.5))
            .With(v => v.FireballHeight = 88)
            .With(v => v.FireballTooHigh = 80)
            .With(v => v.FireballTooLow = 128)
            .With(v => v.FireballUpdates = 225)
            .With(v => v.FireballDivisor = 16)
            // Its lunge.
            .With(v => v.LungeUpdates = 65)
            .With(v => v.LungeHighSamus = 132)
            .With(v => v.LungeHighest = 64)
            .With(v => v.LungeAboveSamus = 68)
            .With(v => v.LungeDivisor = 3)
            .With(v => v.LungeReach = 2)
            // Its swoop: where it starts, and its legs, each with how long it lasts, how far its heading turns an
            // update and the heading it turns to, in 256ths of a 256th of a turn.
            .With(v => v.SwoopStartPoint = At(192, 80))
            .With(v => v.SwoopBeginsAbove = 96)
            .With(v => v.CeresSwoopDive = RidleySwoopLeg(11, 32, -4 * 256))
            .With(v => v.CeresSwoopSweep = RidleySwoopLeg(37, 512, -64 * 256))
            .With(v => v.CeresSwoopClimb = RidleySwoopLeg(29, 512, -120 * 256))
            .With(v => v.CeresSwoopFinalClimb = RidleySwoopLeg(2, 768, -120 * 256))
            .With(v => v.CeresSwoopSpeed = Pixels.FromWhole(3))
            // Its leaving, and its making as if to.
            .With(v => v.FakeRetreatPoint = At(192, 128))
            .With(v => v.FakeRetreatAcross = 192)
            .With(v => v.RetreatDivisor = 15)
            .With(v => v.DropsBabyAbove = 32)
            .With(v => v.BeforeRetrievingUpdates = 22)
            .With(v => v.GoneAbove = -128)
            .With(v => v.GoneDelayUpdates = 65)
            .With(v => v.RetreatCeiling = 192)
            .With(v => v.RoarHoldUpdates = CeresRidleyFightDefinitions.RoarHoldUpdates)
            .With(v => v.HitFlashUpdates = CeresRidleyFightDefinitions.HurtFlash)
            .With(v => v.BabyCrySound = EngineNames.Sound(RoomSound.CeresBabyMetroidCry));
    }
}
