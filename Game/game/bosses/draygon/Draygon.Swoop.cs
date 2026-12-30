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
/// Its swoops across the chamber.
/// </content>
public partial class Draygon
{
    /// <summary>The heights in the room its swoops go through, in pixels, from the swim line up: worked out anew before each swoop to the right.</summary>
    private readonly List<int> _swoopHeights = [];

    /// <summary>The place in <see cref="_swoopHeights"/> its swoop is at, counted down on its way down and up again on its way up.</summary>
    private int _swoopLeft;

    /// <summary>The height it was at as its swoop to the right was worked out, in pixels, which both ways' swoops begin at.</summary>
    private int _swoopStartY;

    /// <summary>How much speed down a swoop gains each update: more for each hit to its eye, and back to its least as its tail lands.</summary>
    private Pixels _quickening;

    /// <summary>It works out a swoop from the left to the right.</summary>
    private sealed class SwoopSetupRight : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            draygon.BuildSwoop();
            draygon.SetSwoopSpeed(Math.Abs(samus.Position.X.Whole - draygon._leftStart.X.Whole), Facing.Right);
            draygon._swoopLeft = draygon._swoopHeights.Count;
            draygon._phase.ChangeTo(new SwoopDown());
            draygon.Face(Facing.Right);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It works out a swoop from the right back to the left.</summary>
    private sealed class SwoopSetupLeft : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            draygon.SetSwoopSpeed(Math.Abs(draygon._leftStart.X.Whole + draygon.Values.RightSideDistance - samus.Position.X.Whole), Facing.Left);
            draygon._swoopLeft = draygon._swoopHeights.Count;
            draygon._phase.ChangeTo(new SwoopDown());
            draygon.Face(Facing.Left);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It swoops down to the swim line, across toward where Samus was as the swoop began.</summary>
    private sealed class SwoopDown : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            if (draygon._swoopLeft == draygon.Values.ArmsReachAt)
                draygon.PlayPart("Arms", draygon._pass == Facing.Right ? "arms_reach_right" : "arms_reach_left");
            draygon.Position = new PixelPosition(draygon.Position.X, draygon.Position.Y.WithWhole(draygon.HeightAt(draygon._swoopLeft)));
            if (--draygon._swoopLeft == 0)
                draygon._phase.ChangeTo(new SwoopApex());
            else
                draygon.Position += new PixelOffset(draygon._acrossSpeed, Pixels.Zero);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It is at the bottom of its swoop, where its speed across is set anew for the way up.</summary>
    private sealed class SwoopApex : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            draygon.SetSwoopSpeed(draygon._pass == Facing.Right ? draygon.Values.RightSideDistance - draygon.Position.X.Whole : Math.Abs(draygon.Position.X.Whole - draygon._leftStart.X.Whole), draygon._pass);
            draygon._swoopLeft = 0;
            draygon._phase.ChangeTo(new SwoopUp());
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It swoops up to the far side, at the end of which it swoops back or swims through spitting.</summary>
    private sealed class SwoopUp : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            if (draygon._swoopLeft == draygon.Values.ArmsReachAt)
                draygon.PlayPart("Arms", draygon._pass == Facing.Right ? "arms_right" : "arms_left");
            draygon.Position = new PixelPosition(draygon.Position.X, draygon.Position.Y.WithWhole(draygon.HeightAt(draygon._swoopLeft)));
            if (++draygon._swoopLeft < draygon._swoopHeights.Count)
            {
                draygon.Position += new PixelOffset(draygon._acrossSpeed, Pixels.Zero);
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            // At the end of a pass it swoops back, or as likely swims through spitting goop.
            bool swoops = draygon.Random.Last.Part(0, 1) == 1;
            if (draygon._pass == Facing.Right)
            {
                draygon._pass = Facing.Left;
                draygon._phase.ChangeTo(swoops ? new SwoopSetupLeft() : new GoopSetup());
                draygon._swoopsRightAfterGoop = true;
            }
            else
            {
                draygon.PutAt(draygon._leftStart.X.Whole, swoops ? draygon._leftStart.Y.Whole : draygon.Position.Y.Whole);
                draygon._pass = Facing.Right;
                draygon._phase.ChangeTo(swoops ? new SwoopSetupRight() : new GoopSetup());
                draygon._swoopsRightAfterGoop = false;
            }

            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>
    /// Works out the heights of a swoop: up from the swim line faster and faster, as far as the height it started the
    /// fight at. A swoop goes down through them and then back up.
    /// </summary>
    protected virtual void BuildSwoop()
    {
        _swoopHeights.Clear();
        _swoopStartY = Position.Y.Whole;
        int y = Values.SwimLineY;
        Pixels speed = Pixels.Zero;
        while (true)
        {
            speed += _quickening;
            int next = y - speed.Whole;
            if (next < _leftStart.Y.Whole)
                break;
            y = next;
            _swoopHeights.Add(next);
        }

        if (_swoopHeights.Count == 0)
            throw new InvalidOperationException("Draygon starts below its swim line and has no swoop to make.");
    }

    /// <summary>The height of a swoop at one of its places; the place past the last is the height the swoop began at.</summary>
    /// <param name="place">The place among <see cref="_swoopHeights"/>, counted from the swim line, or their number for the one past the last.</param>
    /// <returns>How far down the room it is, in pixels.</returns>
    protected virtual int HeightAt(int place) => place == _swoopHeights.Count ? _swoopStartY : _swoopHeights[place];

    /// <summary>Sets its speed across to cover a distance in the time half a swoop takes.</summary>
    /// <param name="distance">How far across it is to get in that time, in pixels, whichever way.</param>
    /// <param name="way">The way it goes, which its pass is then said to go.</param>
    protected virtual void SetSwoopSpeed(int distance, Facing way)
    {
        _acrossSpeed = way.Toward(Pixels.FromWhole(distance).Share(1, _swoopHeights.Count));
        _pass = way;
    }
}
