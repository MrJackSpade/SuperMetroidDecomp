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
/// Its death: drifting to where it lies, its brood gathering, and sinking away.
/// </content>
public partial class Draygon
{
    /// <summary>What it scatters once it has sunk away.</summary>
    private DropTable _scatteredDrops = DropTable.Nothing;
    /// <summary>Where about it its drops are scattered, and where about it the blasts of its death are.</summary>
    private Scatter _dropScatter, _dyingScatter;

    /// <summary>Whether its dying cry has put it out of reach of every hit and touch.</summary>
    private bool _intangible;

    /// <summary>Dead, it drifts to where it will lie.</summary>
    private sealed class Dying : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            if (draygon.Updates % draygon.Values.DyingFoamEvery == 0 && draygon.Values.FoamEffect.Length > 0)
                draygon.LeaveEffect(draygon.Values.FoamEffect, draygon.Mouth);
            // It drifts toward where it will lie, aiming by quarters of a block.
            draygon.Drift(
                CartridgeAngles.AimAngle(draygon.Values.RestingPlace.X / 4 - draygon.Position.X.Whole / 4, draygon.Values.RestingPlace.Y / 4 - draygon.Position.Y.Whole / 4),
                draygon.Values.DyingDriftSpeed);
            if (Math.Abs(draygon.Position.X.Whole - draygon.Values.RestingPlace.X) >= draygon.Values.RestingNearness
                || Math.Abs(draygon.Position.Y.Whole - draygon.Values.RestingPlace.Y) >= draygon.Values.RestingNearness)
            {
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }
            foreach (Burier one in draygon._buriers)
            {
                // Its heading is the way it drifts, from the right through down; the cartridge drifts it back along
                // the opposite heading, counted from the right through up.
                PixelOffset drift = -CartridgeAngles.VelocityAlong(Turns.PerTurn / 2 - one.Heading, draygon.Values.BurialBroodSpeed).OverOneUpdate;
                // Each drifts at that speed for as long as it is there, moved on its own turn (MoveBurialBrood).
                Effect brood = Effect.Carried(FrameTimeline.Read(draygon.Room.Content, one.Effect), PixelPosition.FromWhole(one.X, one.Y),
                    new PixelVelocity(drift.X, drift.Y), new Flight(Pixels.Zero));
                draygon.Room.Spawn(brood, from: draygon);
                draygon._burying.Add((brood, drift));
            }

            draygon._phase.ChangeTo(new DyingWait());
            draygon.AskVictoryMusic();
            draygon._wait = draygon.Values.BurialUpdates;
            draygon.Play("rest", restart: true);
            foreach (string part in new[] { "Tail", "Arms" })
            {
                draygon.StopPart(part);
                draygon.GetNodeOrNull<ActorVisual>(part)?.SetShown(false);
            }

            draygon.PlayPart("Eye", draygon.Facing == Facing.Right ? "eye_dead_right" : "eye_dead_left");
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It lies on the floor while its brood gathers over it.</summary>
    private sealed class DyingWait : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            long clock = draygon.Room.Clock.Updates;
            draygon.Smoke(clock);
            if (--draygon._wait <= 0)
                draygon._phase.ChangeTo(new DyingSink());
            else
                draygon.MoveBurialBrood();
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It sinks away into the floor, and is gone once it has.</summary>
    private sealed class DyingSink : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            long clock = draygon.Room.Clock.Updates;
            draygon.Smoke(clock);
            draygon.MoveBurialBrood();
            draygon.Position += PixelOffset.FromWhole(0, draygon.Values.SinkSpeed);
            if (draygon.Position.Y.Whole < draygon.Values.SunkY)
            {
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }
            for (int drop = 0; drop < draygon.Values.DeathDrops; drop++)
                draygon.Drop(draygon._scatteredDrops, PixelPosition.Origin + draygon.Scattered(draygon._dropScatter));

            foreach ((Effect sprite, _) in draygon._burying)
                draygon.Room.Remove(sprite);
            draygon._burying.Clear();
            draygon.Die();
            return draygon._phase.Current;
        }
    }

    /// <summary>
    /// Lets Samus go as its death does, whether it holds her or not: the cartridge's release stands her up wherever
    /// she is and whatever she was doing, a shinespark among it, with no speed left but her dash's.
    /// </summary>
    protected virtual void StandSamusUp()
    {
        // The grip lets her go with it: what she does then is the release's to say, not a grip's letting go.
        Player samus = Room.Player;
        if (_grip is { } grip)
            samus.EndGrip(grip);
        _grip = null;
        samus.ComeToRest();
        samus.BeStopped();

        // The cartridge's release only sets her standing pose and its size, with no room felt for and no move: balled
        // under a low ceiling, she stands into it.
        samus.TakeFormOutright(Player.Standing, atOnce: true);

        ((ICanBeSeized)samus).BeReleased();

        // It stands her in the plain standing pose: whatever she aimed at is let go.
        samus.LetAimGo();
    }

    /// <summary>
    /// Starts its death: it lets Samus go and drifts down to where it will lie. A touch or hit on it with its health
    /// gone starts it over, however long it has been dying, until its cry makes it intangible. It has her grapple
    /// line drop her too, whether a line is out or none, as the cartridge's does: on her next update she is stood
    /// where she then is, so one its letting go left falling stands in the air once more and falls again from rest.
    /// </summary>
    protected virtual void BeginDeath()
    {
        StandSamusUp();
        ((IGrapples)Room.Player).DropFromLine();
        Play(Facing == Facing.Right ? "dying_right" : "dying_left", restart: true);
        PlayPart("Eye", Facing == Facing.Right ? "eye_dying_right" : "eye_dying_left", restart: true);
        _eyeFollows = null;
        _phase.ChangeTo(new Dying());
    }

    /// <summary>Leaves smoke over where it lies, at random places, every eighth update.</summary>
    /// <param name="clock">The session's count of updates, by which every eighth is told.</param>
    protected virtual void Smoke(long clock)
    {
        if (clock % Values.SmokeEvery != 0 || Values.SmokeEffect.Length == 0)
            return;
        RandomDraw draw = Random.Draw();
        LeaveEffect(Values.SmokeEffect, PixelPosition.FromWhole(Values.SmokeCorner.X + draw.Part(0, 7), Values.SmokeCorner.Y + draw.Part(8, 6)));
    }
}
