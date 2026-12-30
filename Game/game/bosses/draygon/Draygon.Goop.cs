using Engine.Actors;
using Engine.Actors.Components;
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
/// Its passes along the swim line, spitting goop.
/// </content>
public partial class Draygon
{
    /// <summary>The swoop it sets up once the pass of goop under way has left the chamber.</summary>
    private bool _swoopsRightAfterGoop;

    /// <summary>How many spits are left in this pass of goop, counted down before each: as it comes to none the spitting is over in its place.</summary>
    private int _goopsLeft;

    /// <summary>How far its bobbing about the swim line has turned, as an angle.</summary>
    private int _goopAngle;

    /// <summary>It is put beyond the chamber's side on the swim line, for a pass of goop.</summary>
    private sealed class GoopSetup : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            draygon.PutAt(draygon._pass == Facing.Right ? draygon.Values.LeftSideX : draygon._leftStart.X.Whole + draygon.Values.RightSideDistance, draygon.Values.SwimLineY);
            draygon._acrossSpeed = draygon._pass.Toward(Pixels.FromWhole(draygon.Values.SwimSpeed));
            draygon._goopAngle = 0;
            draygon._phase.ChangeTo(new GoopApproach());
            draygon.Face(draygon._pass);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It swims in until Samus is near enough to spit at.</summary>
    private sealed class GoopApproach : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            if (Math.Abs(draygon.Position.X.Whole - samus.Position.X.Whole) < draygon.Values.GoopRange)
            {
                draygon._phase.ChangeTo(new GoopSpit());
                draygon._goopsLeft = draygon.Values.GoopsPerPass;
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon.SwimAlong();
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It swims on, spitting goop now and then.</summary>
    private sealed class GoopSpit : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            if (samus.SpeedHalvings != 0)
            {
                draygon._phase.ChangeTo(new TryGrab());
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            if (draygon.Random.Last.Part(0, 4) == 0)
            {
                if (--draygon._goopsLeft <= 0)
                {
                    draygon.EndGoopSpitting();
                    draygon.ShowAfterStage();
                    return draygon._phase.Current;
                }

                draygon.Play(draygon._pass == Facing.Right ? "fire_goop_right" : "fire_goop_left", restart: true);
            }

            draygon.SwimAlong();
            if (draygon.HasLeftArena())
                draygon.EndGoopSpitting();
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It has done spitting and swims on out of the chamber.</summary>
    private sealed class GoopRecovery : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            if (draygon._pass == Facing.Left && samus.SpeedHalvings != 0)
            {
                draygon._phase.ChangeTo(new TryGrab());
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon.SwimAlong();
            if (!draygon.HasLeftArena())
            {
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }
            draygon._phase.ChangeTo(draygon._swoopsRightAfterGoop ? new SwoopSetupRight() : new SwoopSetupLeft());
            draygon.PutAt(draygon._pass == Facing.Right ? draygon.Values.AfterGoopRightX : draygon.Values.AfterGoopLeftX, draygon.Values.AfterGoopY);
            draygon._pass = draygon._pass.Opposite();
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>Swims one update along its goop pass, bobbing about the swim line: its height's whole pixels are set, its part of a pixel kept.</summary>
    protected virtual void SwimAlong()
    {
        Position = new PixelPosition(
            Position.X + _acrossSpeed,
            Position.Y.WithWhole(Values.SwimLineY + CartridgeAngles.CircleCosine(_goopAngle, Values.BobReach).Whole));
        _goopAngle = Turns.Wrap(_goopAngle + Values.BobTurn);
    }

    /// <summary>Stops its spitting for this pass: it swims on out of the chamber.</summary>
    protected virtual void EndGoopSpitting()
    {
        PlayPart("Arms", _pass == Facing.Right ? "arms_right" : "arms_left");
        _phase.ChangeTo(new GoopRecovery());
    }
}
