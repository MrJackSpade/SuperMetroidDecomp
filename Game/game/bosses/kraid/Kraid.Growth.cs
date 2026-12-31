using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Its growth to its full height through the ceiling.
/// </content>
public partial class Kraid
{
    /// <summary>The pieces of the ceiling it breaks as it grows, in order.</summary>
    private readonly List<Crumble> _ceilingRocks = [];

    /// <summary>The number in <see cref="_ceilingRocks"/> of the piece of ceiling that breaks next.</summary>
    private int _nextCeilingRock;

    /// <summary>Its rising to its full height through the ceiling.</summary>
    protected virtual void StepGrowth()
    {
        _growth.Step();
    }

    /// <summary>What is told of its growing is told, so that the view may follow it up.</summary>
    private sealed class ReleaseCamera : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid.Tell(kraid.ToldWhenGrown, kraid.GrownMessage);
            kraid.EjectionLimitY = kraid.Values.GrownEjectionLimitY;
            kraid._growth.ChangeTo(new BreakCeiling());
            return kraid._growth.Current;
        }
    }

    /// <summary>It rises, rocks falling from the ceiling as it breaks through.</summary>
    private sealed class BreakCeiling : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            if (kraid.Updates % kraid.Values.GrowthRockEvery == 0)
                kraid.ThrowRisingRock();
            kraid.Position = PixelPosition.FromWhole(kraid.Position.X.Whole + (kraid.Position.Y.Whole % 4 >= 2 ? -1 : 1), kraid.Position.Y.Whole - kraid.Values.GrowthPixels);
            if (kraid.Position.Y.Whole % kraid.Values.CeilingRockEveryPixels == 0 && kraid._nextCeilingRock < kraid._ceilingRocks.Count)
            {
                // It says which piece breaks, by its number; what it tells crumbles that piece and then the filled pieces that
                // break with it, in their order.
                int number = kraid._nextCeilingRock++;
                kraid.DropCeilingRock(kraid._ceilingRocks[number].RockX);
                kraid.Tell(kraid.ToldOfRoom, $"ceiling_rock_{number}");
            }

            if (kraid.Position.Y.Whole < kraid.GrownY)
                kraid._growth.ChangeTo(new BringInFront());
            return kraid._growth.Current;
        }
    }

    /// <summary>Its body is drawn in front of Samus, and its arm is met again.</summary>
    private sealed class BringInFront : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            // Its grown body comes in front of Samus and of what is launched, still behind the room's front tiles.
            kraid.SetPartDepth("Visual", RoomDepth.OverLaunched);
            kraid._armHarmless = false;
            // Its arm meets shots again where its pose has it.
            if (kraid.ArmPoses.Current.Length > 0)
                kraid.TakeArmPose(kraid.ArmPoses.Current);
            kraid._growth.ChangeTo(new SettleParts());
            return kraid._growth.Current;
        }
    }

    /// <summary>Its feet come to stand as they do between walks.</summary>
    private sealed class SettleParts : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid.PlayPart("Foot", "foot_neutral");
            kraid._growth.ChangeTo(new ShowBackdrop());
            return kraid._growth.Current;
        }
    }

    /// <summary>The fade of its room's backdrop is made ready.</summary>
    private sealed class ShowBackdrop : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            // His room is drawn anew before its backdrop fades, which starts the fades' shared count over.
            kraid.FadeCount.Restart();
            kraid._backdropStep = 0;
            kraid._growth.ChangeTo(new FadeBackdrop());
            return kraid._growth.Current;
        }
    }

    /// <summary>Its room's backdrop fades into its colours, after which it fights on.</summary>
    private sealed class FadeBackdrop : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            if (!kraid.StepBackdropFade(kraid._growingBackdrop))
                return kraid._growth.Current;
            kraid._stage.ChangeTo(new Fighting());
            kraid._fight.ChangeTo(new SecondThinking());
            kraid.HasGrown = true;
            kraid.LintsPlaced++;
            kraid._thinking = kraid.ThinkingUpdates();
            kraid.PlayPart("Head", "head_roar", restart: true);
            kraid._headOver = true;
            kraid._walkTarget = kraid.SecondPhaseStartX;
            kraid._foot.ChangeTo(new WalkToStart());
            kraid.PlayPart("Foot", "foot_walking_backward", restart: true);
            return kraid._growth.Current;
        }
    }

    /// <summary>With an eighth of its health gone it stops what it is doing and rises to its full height.</summary>
    /// <returns>True where it began to rise.</returns>
    protected virtual bool TryBeginGrowth()
    {
        if (Health.Current >= _initialHealth / Values.HealthParts * Values.GrowsBelowParts || _stage.Current is not Fighting)
            return false;
        _fight.ChangeTo(new HeadBeforeGrowth());
        _wait = Values.GrowthWaitUpdates;

        // Its head goes on to the end of its roar by the picture its timeline comes to next: the picture it shows is held as
        // long as the step of the roar's closing half with that next picture, and the roar goes on from the step after; with
        // none of them next, it is held as long as the mouth stays open, and the roar closes from there. The cartridge's growth
        // picks the entry of the roar's list by the picture of the entry after the one showing ($A7:C022). Its mouth is the held
        // step's from then, while the picture is still the one it showed: the cartridge's head box is the entry's before its
        // list's place ($A7:B19C), which is the one picked.
        FrameTimeline roar = Timelines.Get("head_roar");
        int open = 0;
        while (open < roar.Steps.Count - 1 && !roar.Steps[open].Cues.Contains("mouth:open"))
            open++;
        string? next = PartNextPicture("Head");
        int held = roar.Steps.Count - 1;
        while (held > open && roar.Steps[held].Picture != next)
            held--;
        FollowPartAfterHolding("Head", "head_roar", roar.Steps[held].Updates, held + 1);
        if (roar.Steps[held].Cues.FirstOrDefault(cue => cue.StartsWith("mouth:", StringComparison.Ordinal)) is { } mouth)
            ShowMouth(mouth["mouth:".Length..], roar.Steps[held].Updates);
        _headOver = false;
        Room.Shake(Values.GrowthShakeStrength, Values.GrowthShakeUpdates, ShakeWay.Down, ShakeReach.Tiles);
        PlayPart("Foot", "foot_initial", restart: true);
        _foot.ChangeTo(new Resting());
        PlayPart("Arm", "arm_normal", restart: true);
        _armHarmless = true;
        ShowShields();
        HasBegunGrowing = true;
        Room.Happens(Data.StoryMoments.KraidGrows, Name, DataFile);
        return true;
    }

    /// <summary>Lets a rock fall from the ceiling.</summary>
    /// <param name="x">How far across the room it falls, in pixels.</param>
    protected virtual void DropCeilingRock(int x)
    {
        Pixels fall = Pixels.FromNumber(Values.CeilingRockFall + Random.Last.Part(0, 6) / 256.0);
        Fire("ceiling_rock", PixelPosition.FromWhole(x, Values.CeilingRockY), new PixelVelocity(Pixels.Zero, fall));
    }
}
