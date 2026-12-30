using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Its head: whether it can be met, what it is doing, its aim and its spitting.
/// </content>
public partial class Botwoon
{
    /// <summary>The updates left before its head follows its movement again after a volley.</summary>
    private Countdown _spitCooldown;

    // The way it aims its spit, as the cartridge counts an angle: none right, a quarter turn up.
    /// <summary>The angle to Samus its volley is spread about, taken as its head turns to her.</summary>
    private int _spitAngle;

    /// <summary>What <see cref="HeadIsTangible"/> tells of.</summary>
    private bool _headTangible;

    /// <summary>
    /// Whether its head meets shots and Samus. It starts hidden and out of reach; its head is put in reach or out of it
    /// as it moves outside the wall or inside it, put in reach as it stops to spit, and put out of reach by any hit that
    /// finds it at no health and as it lands dead. Dying, its head can so be hit again whenever it moves outside the wall,
    /// until the next hit, as on the cartridge. The segments of its body out of the wall meet shots all the same, the old
    /// game's segments being things of their own.
    /// </summary>
    protected virtual bool HeadIsTangible => _headTangible;

    /// <summary>
    /// The time he cannot be hit for is his head's, as the cartridge's is: it stands while his head is out of reach,
    /// hidden, inside the wall or dead, though the segments of his body out of the wall go on taking shots.
    /// </summary>
    protected override bool UnhittableTimeRuns => _headTangible;

    /// <summary>Switches its head's hurtbox on or off as its head meets shots or not.</summary>
    protected virtual void ShowHeadTangible() => GetNode<Collider>("Hurtbox").Enabled = HeadIsTangible;

    /// <summary>Puts its head out of reach after a hit or a touch that finds it at no health.</summary>
    protected virtual void PutHeadOutOfReachIfDead()
    {
        if (Health.Current != 0)
            return;
        _headTangible = false;
        ShowHeadTangible();
    }

    /// <summary>Moves what its head is doing on by one update.</summary>
    protected virtual void StepHead()
    {
        _head.Step();
    }

    /// <summary>It points the way it moves, hidden while inside the wall.</summary>
    private sealed class FollowingMovement : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            (int X, int Y) oldest = botwoon._headTrail[^1];
            int across = botwoon.Position.X.Whole - oldest.X, down = botwoon.Position.Y.Whole - oldest.Y;
            if (across != 0 || down != 0)
            {
                // Only its head goes behind everything inside the wall and in front of Samus out of it; its body
                // stays behind her.
                botwoon.SetHeadDepth(botwoon._insideHole ? RoomDepth.BehindRoom : RoomDepth.InFrontOfThings);
                botwoon._headTangible = !botwoon._insideHole;
                botwoon.Play(botwoon._insideHole ? "hidden" : $"moving_{botwoon.WayOf(across, down)}");
            }

            for (int index = botwoon._headTrail.Length - 1; index > 0; index--)
                botwoon._headTrail[index] = botwoon._headTrail[index - 1];
            botwoon._headTrail[0] = (botwoon.Position.X.Whole, botwoon.Position.Y.Whole);
            return botwoon._head.Current;
        }
    }

    /// <summary>It takes its aim at Samus and turns to her.</summary>
    private sealed class Aiming : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            botwoon.SetHeadDepth(RoomDepth.InFrontOfThings);
            int toSamusAcross = botwoon.Target.X.Whole - botwoon.Position.X.Whole, toSamusDown = botwoon.Target.Y.Whole - botwoon.Position.Y.Whole;
            botwoon._spitAngle = CartridgeAngles.AimAngle(toSamusAcross, toSamusDown);
            botwoon.Play($"spitting_{botwoon.WayOf(toSamusAcross, toSamusDown, nearest: true)}");
            botwoon._head.ChangeTo(new WaitingForSpitFrame());
            return botwoon._head.Current;
        }
    }

    /// <summary>It opens its mouth, until its timeline's cue lets the volley go.</summary>
    private sealed class WaitingForSpitFrame : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            return this;
        }
    }

    /// <summary>The cue has come, and it spits the volley on its next step.</summary>
    private sealed class SpitAimed : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            // A fan, as wide to either side of her as its values say, fired from her clockwise side round.
            int speed = botwoon.Values.Stages[botwoon._stage].SpitSpeed;
            for (int shot = 0; shot < botwoon.Values.SpitShots; shot++)
            {
                int angle = botwoon._spitAngle + (shot - botwoon.Values.SpitShotsToOneSide) * botwoon.Values.SpitAngleBetween;
                botwoon.Fire("spit", PixelPosition.FromWhole(botwoon.Position.X.Whole, botwoon.Position.Y.Whole), CartridgeAngles.VelocityAlong(angle, speed));
            }

            botwoon._spitCooldown = Countdown.Of(botwoon.Values.SpitCooldownUpdates);
            botwoon._head.ChangeTo(new Cooldown());
            return botwoon._head.Current;
        }
    }

    /// <summary>It has spat, and stays as it is for a while before it moves again.</summary>
    private sealed class Cooldown : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            if (Countdown.EndsOnStep(ref botwoon._spitCooldown))
                botwoon._head.ChangeTo(new FollowingMovement());
            return botwoon._head.Current;
        }
    }

    /// <summary>Puts its head in front of or behind the rest of what is drawn; its body keeps its own place.</summary>
    /// <param name="depth">The depth its head is drawn at, one of <see cref="RoomDepth"/>'s.</param>
    protected virtual void SetHeadDepth(int depth)
    {
        if (Visual is { } head)
        {
            head.ZAsRelative = false;
            head.ZIndex = depth;
        }
    }
}
