using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Bomb Torizo, which sits holding the Bombs until its hand crumbles. A shot only strikes it, and a bomb is nothing to
/// it, while it sits, flashes or is in a part of its timeline shots do not break into.
/// </summary>
[ModOverridable]
public partial class BombTorizo : Torizo
{
    /// <summary>The colouring it shows between the white of its hurt flash.</summary>
    private const string NormalColouring = "normal";

    /// <summary>
    /// A shot it does not take only strikes it, as the cartridge marks it without an impact: a plasma beam flies on.
    /// A bomb then is nothing to it.
    /// </summary>
    /// <param name="hit">The hit.</param>
    /// <param name="bomb">Whether it is a bomb's.</param>
    /// <param name="shot">Whether it is a shot's.</param>
    /// <returns>What the hit comes to; null for one it takes as any enemy does.</returns>
    protected override HitResult? TakesAnotherWay(Hit hit, bool bomb, bool shot)
    {
        if (shot && (IsSitting || IsFlashing || IsLocked))
            return HitResult.Touched;
        if (bomb && (IsFlashing || IsSitting || IsLocked))
            return HitResult.Ignored;
        return null;
    }

    /// <summary>Enters one of the stages that are its alone, of sitting until its hand crumbles and of its fight, or one any Torizo has.</summary>
    /// <param name="stage">The stage's name, as the timeline's cue has it.</param>
    protected override void EnterStage(string stage)
    {
        switch (stage)
        {
            case "wait_for_hand":
                _stage.ChangeTo(new WaitForHand());
                break;

            case "active":
                _stage.ChangeTo(new Active());
                break;

            default:
                base.EnterStage(stage);
                break;
        }
    }

    /// <summary>It sits, solid, until the hand that holds its item has crumbled away.</summary>
    private sealed class WaitForHand : State<Torizo>
    {
        /// <inheritdoc/>
        public override State<Torizo> Step(Torizo torizo)
        {
            var bomb = (BombTorizo)torizo;
            if (bomb.Solid is { } solid)
                solid.Enabled = true;
            if (!bomb.Hand.IsEmpty && bomb.GetNodeOrNull(bomb.Hand) is { } held)
            {
                ICrumblingHand hand = held as ICrumblingHand
                    ?? throw new InvalidOperationException($"The Torizo \"{bomb.Name}\" waits on \"{bomb.Hand}\", which is no hand that crumbles.");
                if (hand.LookForItsStatue is { } look)
                    bomb.ShowLook(look);
                if (!bomb.Room.IsLeaving(hand))
                    return bomb._stage.Current;
            }

            if (bomb.AwakeningMusic.Length > 0)
                bomb.Room.Sounds.RequestMusic(bomb.AwakeningMusic);
            if (bomb.Solid is { } body)
                body.Enabled = false;
            bomb.Play(bomb.Values.AwakeningTimeline, restart: true);
            return bomb._stage.Current;
        }
    }

    /// <summary>It fights, losing its gut and then its face as its health runs down.</summary>
    private sealed class Active : State<Torizo>
    {
        /// <inheritdoc/>
        public override State<Torizo> Step(Torizo torizo)
        {
            var bomb = (BombTorizo)torizo;
            bomb.MaybeDrool();
            if (bomb._breakage == Breakage.Whole && bomb.Health.Current < bomb.Values.GutHealth)
            {
                bomb._leftOffAt = bomb.MarkTimeline();
                bomb.Play("bomb_torizo_gut_blowing_up", restart: true);
                return bomb._stage.Current;
            }

            if (bomb._breakage != Breakage.GutAndFaceBlownUp && bomb.Health.Current < bomb.Values.FaceHealth)
            {
                bomb.Play("bomb_torizo_face_blowing_up", restart: true);
                return bomb._stage.Current;
            }

            bomb.MoveBody();
            return bomb._stage.Current;
        }
    }

    /// <summary>
    /// Acts on the cues that are its alone: its swipe, its gut and its face blowing up and what it goes on with after
    /// each, and the drool of its walk.
    /// </summary>
    /// <param name="cue">The cue, its name and what follows it.</param>
    protected override void OnOwnCue(Cue cue)
    {
        switch (cue[0])
        {
            case "turn":
                Play(FacesRight ? cue[1] : cue[2], restart: true);
                break;

            case "resume_interrupted":
                ResumeTimeline(_leftOffAt);
                break;

            case "swipe":
                int across = cue.Whole(1), down = cue.Whole(2);
                Fire("swipe", Position + PixelOffset.FromWhole(FacesRight ? -across : across, down), PixelVelocity.Zero);
                break;

            case "explosions":
                PixelOffset site = cue[1] switch
                {
                    "gut" => PixelOffset.FromWhole(FacesRight ? Values.GutExplosionSite.X : -Values.GutExplosionSite.X, Values.GutExplosionSite.Y),
                    "face" => PixelOffset.FromWhole(FacesRight ? Values.FaceExplosionSite.X : -Values.FaceExplosionSite.X, Values.FaceExplosionSite.Y),
                    _ => throw new InvalidOperationException($"A Torizo has nothing called \"{cue[1]}\" to blow up."),
                };
                for (int explosion = 0; explosion < Values.LowHealthExplosions; explosion++)
                    Fire("low_health_explosion", Position + site, PixelVelocity.Zero);
                FlashFor(Values.LowHealthExplosionFlash);
                break;

            case "blow_up_gut":
                if (_breakage == Breakage.Whole)
                    _breakage = Breakage.GutBlownUp;
                for (int piece = 0; piece < Values.GutPieces; piece++)
                    SpewDrool();
                break;

            case "face_blown_up":
                _breakage = Breakage.GutAndFaceBlownUp;
                break;

            case "drool":
                if (Health.Current < Values.GutHealth)
                    Drool();
                break;

            default:
                base.OnOwnCue(cue);
                break;
        }
    }

    /// <summary>
    /// Whether what its walk would break off for is called for now: to swipe at a Samus close behind it, which is its
    /// alone, or what any Torizo breaks off for.
    /// </summary>
    protected override bool ConditionHolds(string condition)
    {
        int distance = Math.Abs(Room.Player.Position.X.Whole - Position.X.Whole);
        switch (condition)
        {
            case "swipe":
                return distance < Values.CloseBehind && !FacesAwayFromSamus();

            default:
                return base.ConditionHolds(condition);
        }
    }

    /// <summary>It jumps back from a Samus close in front of it.</summary>
    /// <param name="distance">How far across she is from it, in pixels.</param>
    /// <returns>True where it does.</returns>
    protected override bool JumpsBack(int distance) => distance < Values.CloseInFront && FacesSamus();

    /// <summary>Between the white of its hurt flash it shows its normal colouring.</summary>
    /// <returns>The change of colours.</returns>
    protected override ColourChange ColouringBetweenFlashes() => Colouring(NormalColouring);
}
