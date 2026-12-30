using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Her great beam: its gathering and firing, what it does to Samus, its blasts, its sound and how it is shown.
/// </content>
public partial class MotherBrain
{
    /// <summary>Where the blasts of her great beam go off, from Samus, taken in turn over and over.</summary>
    private readonly List<PixelOffset> _rainbowExplosions = [];

    /// <summary>The beam's blasts still playing, each with where it stays from Samus.</summary>
    private readonly List<(Effect Blast, PixelOffset From)> _followingBlasts = [];

    /// <summary>How wide the beam is, in halves of a step of angle.</summary>
    private int _beamWidth;

    /// <summary>The way the beam points, in 256ths of a turn from straight down toward the right.</summary>
    private int _beamAngle;

    /// <summary>What sets off the blasts along her rainbow beam, one every few updates at each of its places in turn.</summary>
    /// <remarks>Until her values are read it is one with no places, which sets nothing off; the one her values give takes its place.</remarks>
    private Emitter<PixelOffset> _beamBlasts = new(1, []);

    /// <summary>Whether the beam's sound has been asked for and not stopped.</summary>
    private bool _beamSounding;

    /// <summary>How fast Samus drops from the wall once the beam lets her go: down faster and faster, and left ever more slowly.</summary>
    private PixelVelocity _samusFall;

    // ---- The great beam ----

    /// <summary>Has her head bob slowly for a while, after which she gathers the beam.</summary>
    protected virtual void BeginExtendingNeck()
    {
        PlayHead("neutral_phase2");
        (NeckTurn, NeckMoves, LowerNeckMove, UpperNeckMove) = (Values.NeckSlow, true, NeckMove.BobDown, NeckMove.BobUp);
        (RainbowStage, PhaseTimer) = (Rainbow.StartCharging, Values.BeamBobUpdates);
    }

    /// <summary>Draws her head back.</summary>
    protected virtual void RetractHead() =>
        (NeckTurn, NeckMoves, LowerNeckMove, UpperNeckMove) = (Values.NeckRising, true, NeckMove.Raise, NeckMove.Lower);

    /// <summary>Plays one step of her great beam.</summary>
    /// <param name="samus">The player it is fired at.</param>
    /// <returns>Whether the next step is played within this update too.</returns>
    protected virtual bool StepRainbow(Player samus)
    {
        switch (RainbowStage)
        {
            case Rainbow.ExtendNeck:
                BeginExtendingNeck();
                return false;

            case Rainbow.StartCharging:
                if (--PhaseTimer > 0)
                    return false;
                PlayHead("charging_rainbow_beam");
                RainbowStage = Rainbow.RetractNeck;
                return true;

            case Rainbow.RetractNeck:
                if (!WalkBackward(Values.BackOfRoomX, "really_slow"))
                    return false;
                RetractHead();
                (RainbowStage, PhaseTimer) = (Rainbow.WaitForCharge, Values.BeamChargeUpdates);
                return true;

            case Rainbow.WaitForCharge:
                if (--PhaseTimer > 0)
                    return false;
                Sound(Values.ChargeStopSound);
                RainbowStage = Rainbow.ExtendNeckDown;
                return true;

            case Rainbow.ExtendNeckDown:
                samus.Weapons.WaitAtLeast(Values.BeamWeaponsWait);
                (LowerNeckMove, UpperNeckMove, NeckTurn) = (NeckMove.Lower, NeckMove.Lower, Values.NeckFast);
                (RainbowStage, PhaseTimer) = (Rainbow.StartFiring, Values.BeamAimUpdates);
                return true;

            case Rainbow.StartFiring:
                WidenBeam();
                AimBeam(samus);
                // She holds her fire while one of Samus's power bombs is going off.
                if (!PowerBombBlasts.AnyBombIn(Room) && --PhaseTimer <= 0)
                    StartActiveBeam(samus);
                return false;

            case Rainbow.MoveSamusTowardWall:
                ContinueBeam(samus, widening: true);
                if (ThrowSamusTowardWall(samus))
                    (RainbowStage, PhaseTimer) = (Rainbow.PinSamusToWall, 1);
                return false;

            case Rainbow.PinSamusToWall:
                ContinueBeam(samus, widening: true);
                ThrowSamusTowardWall(samus);
                if (--PhaseTimer > 0)
                    return false;
                Room.Shake(Values.PinnedShakeStrength, Values.PinnedShakeUpdates, ShakeWay.Both, ShakeReach.Tiles);
                RainbowStage = Rainbow.StartDrainingSamus;
                return false;

            case Rainbow.StartDrainingSamus:
                (RainbowStage, PhaseTimer) = (Rainbow.DrainingSamus, Values.BeamDrainUpdates);
                Room.Shake(Values.BeamDrainShakeStrength, Values.BeamDrainShakeUpdates, ShakeWay.Both, ShakeReach.Tiles);
                return true;

            case Rainbow.DrainingSamus:
                ContinueBeam(samus, widening: true);
                DrainSamus(samus);
                if (!((IDrained)samus).IsDrained)
                    return false;
                MoveSamusDown(samus, samus.Position.Y.Whole <= Values.BeamMiddleY ? Values.BeamDrift : -Values.BeamDrift);
                if (--PhaseTimer <= 0)
                    RainbowStage = Rainbow.FinishFiring;
                return false;

            case Rainbow.FinishFiring:
                ContinueBeam(samus, widening: false);
                _beamWidth -= Values.BeamWidening;
                if (_beamWidth >= Values.BeamNarrowest)
                    return false;
                _beamWidth = Values.BeamNarrowest;
                _samusFall = new PixelVelocity(Values.BeamLetGoAcross, Pixels.Zero);
                // The beam lets her go: her own move on this update is hers, as the cartridge gives her back her
                // control, and she is put back on her knees on the next.
                var pinned = (IDrained)samus;
                if (pinned.IsDrained)
                {
                    _samusCanStand = pinned.CanStandDrained;
                    pinned.LetGoFromBeam();
                }

                StopBeamSound();
                // Her colours are restored last, after this update's step of the rainbow, as the cartridge writes
                // them after its own ($A9:BA9F), so no step of the rainbow is left over them (#5891).
                _rainbowColours = false;
                Colours.ShowRestored();
                Room.RunShake(0);
                samus.Weapons.WaitAtLeast(Values.BeamWeaponsWait);
                RainbowStage = Rainbow.LetSamusFall;
                return false;

            case Rainbow.LetSamusFall:
                // She is let fall on her knees from whatever her own move made of her (Samus.LetFallDrained). She is
                // carried down meanwhile, and once her collapse is over she falls by herself as well.
                ((IDrained)samus).LetFallDrained(_samusCanStand);
                RainbowStage = Rainbow.WaitForSamusToLand;
                return true;

            case Rainbow.WaitForSamusToLand:
                if (DropSamus(samus))
                    RainbowStage = Rainbow.LowerHead;

                return false;

            case Rainbow.LowerHead:
                (RainbowStage, PhaseTimer) = (Rainbow.DecideNextAction, Values.AfterBeamUpdates);
                return false;

            case Rainbow.DecideNextAction:
                if (--PhaseTimer > 0)
                    return false;
                if (samus.Inventory.Amount(Inventory.Energy) >= Values.FinishOffEnergy)
                {
                    RainbowStage = Rainbow.ExtendNeck;
                    return false;
                }

                WalkForward(Position.X.Whole + Values.FinishOffStep, "really_slow");
                _babyCalled = false;
                LateStage = Late.FinishingOff;
                _finishOff.ChangeTo(new AttackUntilSamusIsLow());
                return false;

            default:
                throw new InvalidOperationException($"Mother Brain's great beam has no step {RainbowStage}.");
        }
    }

    /// <summary>Whether the great beam is firing.</summary>
    protected virtual bool BeamIsFiring => LateStage == Late.RainbowBeam && RainbowStage is >= Rainbow.MoveSamusTowardWall and <= Rainbow.FinishFiring;

    /// <summary>The beam takes hold of Samus.</summary>
    /// <param name="samus">The player, pinned in the beam from now, and able to stand after it with energy enough.</param>
    protected virtual void StartActiveBeam(Player samus)
    {
        PlayHead("firing_rainbow_beam");
        // Every beam starts her colours from the rainbow's first, as the cartridge's does ($A9:B98B, #5892).
        _rainbowColour = 0;
        _beamWidth = Values.BeamNarrowest;
        _beamBlasts.Begin();
        _beamSounding = false;
        (NeckTurn, NeckMoves, LowerNeckMove, UpperNeckMove) = (Values.NeckSlow, true, NeckMove.BobDown, NeckMove.BobUp);
        ((IDrained)samus).PinInBeam(samus.Inventory.Amount(Inventory.Energy) >= Values.SamusStandsEnergy);
        RainbowStage = Rainbow.MoveSamusTowardWall;
    }

    /// <summary>Widens the beam by one update's worth, up to its widest.</summary>
    protected virtual void WidenBeam() => _beamWidth = Math.Min(Values.BeamWidest, _beamWidth + Values.BeamWidening);

    /// <summary>Whether Samus, as the beam let her go, had the strength to get to her feet once she is on her knees.</summary>
    private bool _samusCanStand;

    /// <summary>Turns the beam toward Samus.</summary>
    /// <param name="samus">The player it is aimed at.</param>
    protected virtual void AimBeam(Player samus)
    {
        // The cartridge reads the way to Samus from whole pixels, clockwise from straight up as its grapple beam does,
        // and counts the beam's angle back from a half turn.
        PixelPosition from = HeadPosition + PixelOffset.FromWhole(Values.EyeFromHead.X, Values.EyeFromHead.Y);
        int bearing = CartridgeAngles.AngleClockwiseFromUp(samus.Position.X.Whole - from.X.Whole, samus.Position.Y.Whole - from.Y.Whole);
        _beamAngle = Turns.Wrap(Turns.PerTurn / 2 - bearing);
    }

    /// <summary>What the beam does every update it fires: its sound, her colours, its aim, and a blast on Samus every few updates.</summary>
    /// <param name="samus">The player it holds, about whom its blasts go off.</param>
    /// <param name="widening">Whether it widens as well, as it does until it is let run out.</param>
    protected virtual void ContinueBeam(Player samus, bool widening)
    {
        if (!_beamSounding)
        {
            _beamSounding = true;
            if (Values.RainbowBeamSound.Length > 0)
                Room.Sounds.Request(Values.RainbowBeamSound, channel: "beam", from: this);
        }

        _rainbowColours = true;
        if (widening)
            WidenBeam();
        AimBeam(samus);
        if (_beamBlasts.Step() is not { } from)
            return;
        if (Values.ExplosionEffect.Length > 0 && LeaveHoldingPlace(Values.ExplosionEffect, samus.Position + from) is { } blast)
        {
            Compatibility.CartridgeEnemySlots.Of(Room).LeaveSpeed(blast, SpeedLeftByFollowing(from));
            _followingBlasts.Add((blast, from));
        }
        Sound(Values.ExplosionSound);
    }

    /// <summary>
    /// The pause hushed her great beam's sound, which sounds on while the beam holds Samus and while the Metroid drains
    /// her: it is asked for again, as her unpause hook asks for it ($A9:8763, #5642).
    /// </summary>
    public virtual void GoOnAfterPause()
    {
        if (_beamSounding && Values.RainbowBeamSound.Length > 0)
            Room.Sounds.Request(Values.RainbowBeamSound, channel: "beam", from: this);
    }

    /// <summary>Ends the beam's sound, with the sound her data names for that.</summary>
    protected virtual void StopBeamSound()
    {
        _beamSounding = false;
        if (Values.RainbowBeamStopSound.Length > 0)
            Room.Sounds.Request(Values.RainbowBeamStopSound, channel: "beam", from: this);
    }

    /// <summary>The blasts of the beam stay on Samus as she is thrown about.</summary>
    /// <param name="samus">The player they stay on.</param>
    protected virtual void StepFollowingBlasts(Player samus)
    {
        _followingBlasts.RemoveAll(blast => !IsInstanceValid(blast.Blast) || Room.IsLeaving(blast.Blast));
        foreach ((Effect blast, PixelOffset from) in _followingBlasts)
            blast.Position = samus.Position + from;
    }

    /// <summary>Throws Samus along the beam toward the far wall. Returns whether she is against it.</summary>
    /// <param name="samus">The player; one the beam no longer holds counts as being there.</param>
    /// <returns>True once she is against the wall.</returns>
    protected virtual bool ThrowSamusTowardWall(Player samus)
    {
        if (!((IDrained)samus).IsDrained)
            return true;
        Pixels speed = Values.BeamPush;
        if (MoveSamusAcross(samus, speed))
            return true;
        // Down by the push's speed along the beam's sine a quarter turn on, in 256ths of a pixel.
        MoveSamusDown(samus, CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(CartridgeAngles.In256ths(speed), _beamAngle + Turns.PerTurn / 4)));
        return false;
    }

    /// <summary>Moves Samus across by the beam's push. Returns whether she has reached the wall.</summary>
    /// <param name="samus">The player, moved with no terrain asked.</param>
    /// <param name="by">How far right; left, where less than nothing.</param>
    /// <returns>True once she has reached the wall.</returns>
    protected virtual bool MoveSamusAcross(Player samus, Pixels by)
    {
        PixelPosition moved = samus.Position + new PixelOffset(by, Pixels.Zero);
        // Every way out of the push tells the view she stood where it leaves her: the view sees no whole pixel of it.
        if (moved.X.Whole >= Values.BeamWallX)
        {
            samus.BeMovedAcrossUnfollowed(new PixelPosition(Pixels.FromWhole(Values.BeamWallX), samus.Position.Y));
            return true;
        }

        samus.BeMovedAcrossUnfollowed(moved);
        return false;
    }

    /// <summary>Moves Samus up or down by the beam's push. Returns whether she has reached the ceiling or the floor.</summary>
    /// <param name="samus">The player, moved with no terrain asked.</param>
    /// <param name="by">How far down; up, where less than nothing.</param>
    /// <returns>True once she has reached the ceiling or the floor.</returns>
    protected virtual bool MoveSamusDown(Player samus, Pixels by)
    {
        PixelPosition moved = samus.Position + new PixelOffset(Pixels.Zero, by);
        bool high = moved.Y.Whole < Values.BeamCeiling;
        if (high || moved.Y.Whole >= Values.BeamFloor)
        {
            samus.BeMovedDownUnfollowed(new PixelPosition(samus.Position.X, Pixels.FromWhole(high ? Values.BeamCeiling : Values.BeamFloor)));
            return true;
        }

        samus.BeMovedDownUnfollowed(moved);
        return false;
    }

    /// <summary>The beam takes Samus's energy every update, and her missiles and bombs as it goes.</summary>
    /// <param name="samus">The player, who loses half as much energy with equipment that protects her from it.</param>
    protected virtual void DrainSamus(Player samus)
    {
        Inventory inventory = samus.Inventory;
        int energy = inventory.Amount(Inventory.Energy);
        int taken = inventory.Can(Abilities.DrainProtection) ? Values.BeamDrainProtected : Values.BeamDrain;
        samus.Drain(Math.Min(energy, taken));
        var her = (IDrained)samus;
        if (Room.EnemyPasses % Values.BeamMissilesEvery == 0)
        {
            her.LoseOneToDrain(Amounts.Missiles);
            her.LoseOneToDrain(Amounts.SuperMissiles);
        }

        her.LoseOneToDrain(Amounts.PowerBombs);
        if (inventory.Amount(Inventory.Energy) == 0)
            samus.Sap(new Hit(0, HitSide.Enemies, HitKind.Contact) { Source = this });
    }

    /// <summary>Lets Samus drop from the wall, drifting back from it. Returns whether she has landed.</summary>
    /// <param name="samus">The player; one no longer on her knees counts as having landed.</param>
    /// <returns>True once she has landed.</returns>
    protected virtual bool DropSamus(Player samus)
    {
        if (!((IDrained)samus).IsDrained)
            return true;
        Pixels across = _samusFall.X + Values.BeamFallDrag;
        _samusFall = _samusFall.WithX(across.IsNegative ? across : Pixels.Zero);
        MoveSamusAcross(samus, _samusFall.X);
        _samusFall = _samusFall.WithY(_samusFall.Y + Values.BeamFallGravity);
        return MoveSamusDown(samus, _samusFall.Y);
    }

    /// <summary>Shows the beam as a wedge from her mouth, as wide as it has grown.</summary>
    protected virtual void ShowBeam()
    {
        if (GetNodeOrNull<MotherBrainBeam>("Beam") is not { } beam)
            return;
        if (!BeamIsFiring)
        {
            beam.Stop();
            return;
        }

        PixelOffset mouth = HeadPosition + PixelOffset.FromWhole(Values.BeamMouthFromHead.X, Values.BeamMouthFromHead.Y) - Position;
        int half = _beamWidth / 2 / 2;
        // Each edge leaves the mouth the way the cartridge's fine sine points it, the beam's length out.
        float reach = Values.BeamLength / 32767f;
        Vector2 Edge(int angle) => new Vector2(mouth.X.Whole, mouth.Y.Whole)
            + new Vector2(CartridgeAngles.FineSignedSine(angle), CartridgeAngles.FineSignedSine(angle + Turns.PerTurn / 4)) * reach;
        // Every colour of the rainbow in turn, each pure: paler, the owner found them "too flat" (2026-12-07, #4711).
        beam.Show(new Vector2(mouth.X.Whole, mouth.Y.Whole), Edge(_beamAngle - half), Edge(_beamAngle + half),
            Color.FromHsv(_rainbowColour % Values.BeamColours / (float)Values.BeamColours, 1f, 1f), Room.Light);
    }
}
