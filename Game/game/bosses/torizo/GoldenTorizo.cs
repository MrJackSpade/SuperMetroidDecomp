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
/// The Golden Torizo, which drops from above when Samus walks under it. Beyond what any Torizo does, it dodges missiles,
/// catches super missiles and throws them back, sits on her when she rolls behind it, leaps at her when she keeps
/// jumping, and shows its health in its colours.
/// </summary>
[ModOverridable]
public partial class GoldenTorizo : Torizo
{
    /// <summary>The colouring it has from each least health, the highest first.</summary>
    private readonly List<(int Health, ColourChange Colours)> _healthColourings = [];

    /// <summary>How many updates on end Samus has been space jumping.</summary>
    private int _spaceJumping;

    /// <inheritdoc/>
    protected override string TurningKind => "golden_";

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _healthColourings.Clear();
        _healthColourings.AddRange((Values.HealthColourings ?? []).Select(band => (band.Health, ColourChange.From(band.Colours))));
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        base.OnEnterRoom();
        GrantSecretCode();
    }

    /// <summary>
    /// A shot only strikes it while it flashes, or sits in a part of its timeline shots do not break into. Up and
    /// free, it sidesteps a missile, catches a super missile from in front, and is stunned by any other shot, or by
    /// any at all while it holds one caught. A bomb is nothing to it where a shot would only strike, and stuns it up and free.
    /// </summary>
    /// <param name="hit">The hit.</param>
    /// <param name="bomb">Whether it is a bomb's.</param>
    /// <param name="shot">Whether it is a shot's.</param>
    /// <returns>What the hit comes to; null for one it takes as any enemy does.</returns>
    protected override HitResult? TakesAnotherWay(Hit hit, bool bomb, bool shot)
    {
        // A shot it does not take only strikes it, as the cartridge marks it without an impact: a plasma beam flies on.
        if (shot)
        {
            if (IsFlashing || (IsSitting && IsLocked))
                return HitResult.Touched;
            if (!IsSitting && !IsLocked)
            {
                if (HasCaught)
                {
                    IsStunned = true;
                }
                else if (hit.Carries(new HitKind(HitKinds.Missile)))
                {
                    // A missile it sidesteps: the missile flies on.
                    StandIdle();
                    Play(FacesRight ? "golden_dodge_turning_right" : "golden_dodge_turning_left", restart: true);
                    return HitResult.Ignored;
                }
                else if (hit.Carries(new HitKind(HitKinds.SuperMissile)))
                {
                    if (FacesSamus())
                    {
                        // A super missile from in front it catches, to throw back.
                        HasCaught = true;
                        StandIdle();
                        string leg = (LeadingFoot != Facing) == FacesRight ? "left" : "right";
                        Play($"golden_facing_{Side}_catching_super_missile_{leg}_leg_forward", restart: true);
                        return HitResult.Absorbed;
                    }
                }
                else
                {
                    IsStunned = true;
                }
            }
        }

        if (bomb)
        {
            if (IsFlashing || (IsSitting && IsLocked))
                return HitResult.Ignored;
            if (!IsSitting && !IsLocked)
                IsStunned = true;
        }

        return null;
    }

    /// <summary>Counts how long Samus has been space jumping.</summary>
    /// <param name="samus">Samus.</param>
    protected override void WatchSamus(Player samus)
    {
        // Only a spin that shows itself the space jump's counts: the screw attack's, with the space jump on too, does not.
        // The count rolls over from 65,535 to nothing, as the cartridge's does.
        _spaceJumping = ((ISpinJumps)samus).IsSpaceJumping ? (_spaceJumping + 1) & 0xFFFF : 0;
    }

    /// <summary>It walks on from a landing by a timeline of its own.</summary>
    /// <param name="golden">The timeline.</param>
    protected override void WalkOnFromLanding(string golden) => Play(golden, restart: true);

    /// <summary>It jumps back from a Samus close in front, and wherever she is once it has taken enough steps.</summary>
    /// <param name="distance">How far across she is from it, in pixels.</param>
    /// <returns>True where it does.</returns>
    protected override bool JumpsBack(int distance)
    {
        if (Decisions < Values.RepeatedJumpSteps && (distance >= Values.CloseInFront || !FacesSamus()))
            return false;
        Decisions = 0;
        return true;
    }

    /// <summary>Takes one of the ways out of its walk that are its alone, to sit on her or leap at her, or one any Torizo has.</summary>
    /// <param name="which">The way out: "jump_back", "sit" or "leap".</param>
    /// <param name="samus">The player, asked where they are and what they are doing.</param>
    protected override void Branch(string which, Player samus)
    {
        int distance = Math.Abs(samus.Position.X.Whole - Position.X.Whole);
        switch (which)
        {
            case "sit":
                // It sits on a Samus rolled up on the ground close behind it.
                bool rolledOnGround = samus.State is CrawlingState && samus.IsOnGround;
                if (FacesSamus() || distance < 4 || distance >= 40 || !rolledOnGround)
                    return;
                Decisions = 0;
                Play($"golden_facing_{Side}_sitting_down_attack", restart: true);
                return;

            case "leap":
                if (distance < 112 || !FacesSamus())
                    return;
                // It leaps at a Samus who has been space jumping a long while; otherwise only, as often as not, at one
                // who is steering.
                if (_spaceJumping <= Values.SpaceJumpUpdates)
                {
                    if (!samus.Input.IsHeld(GameAction.Left) && !samus.Input.IsHeld(GameAction.Right))
                        return;
                    RandomDraw chance = Random.Draw();
                    if (chance.Part(0, 1) == 0 && chance.Part(8, 1) == 0)
                        return;
                }

                Decisions = 0;
                Leap(Facing.Toward(Pixels.FromWhole(2)), Pixels.FromNumber(-5.75), $"facing_{Side}_jumping_forward");
                return;

            default:
                base.Branch(which, samus);
                return;
        }
    }

    /// <summary>Between the white of its hurt flash it shows the colouring of its health.</summary>
    /// <returns>The change of colours.</returns>
    protected override ColourChange ColouringBetweenFlashes() => HealthColouring();

    /// <summary>The colouring of its health: the first, highest first, whose least health it has.</summary>
    /// <returns>The change of colours.</returns>
    protected virtual ColourChange HealthColouring()
    {
        foreach ((int health, ColourChange colours) in _healthColourings)
        {
            if (Health.Current >= health)
                return colours;
        }

        throw new InvalidOperationException($"The Torizo \"{Name}\" has no colouring for its health of {Health.Current}.");
    }

    /// <summary>
    /// Its code held as its room begins (<see cref="Commands.GoldenTorizoCode"/>), jump, run, fire and item cancel and nothing else, fills Samus's energy and
    /// ammunition to set amounts and gives her most of her equipment, as the cartridge does.
    /// </summary>
    protected virtual void GrantSecretCode()
    {
        Player samus = Room.Player;
        if (!samus.Input.IsHeld(Commands.GoldenTorizoCode))
            return;
        Inventory inventory = samus.Inventory;
        foreach ((string amount, int quantity) in new[] { (Amounts.Energy, 700), (Amounts.ReserveEnergy, 300), (Amounts.Missiles, 100), (Amounts.SuperMissiles, 20), (Amounts.PowerBombs, 20) })
        {
            inventory.SetCapacity(amount, quantity);
            inventory.Fill(amount);
        }

        foreach (string equipment in new[]
                 {
                     Equipment.VariaSuit, Equipment.SpringBall, Equipment.MorphBall, Equipment.GravitySuit, Equipment.HiJumpBoots, Equipment.SpaceJump,
                     Equipment.Bombs, Equipment.SpeedBooster, Equipment.GrappleBeam, Equipment.XrayScope, Equipment.WaveBeam, Equipment.IceBeam,
                     Equipment.Spazer, Equipment.PlasmaBeam, Equipment.ChargeBeam,
                 })
        {
            inventory.Grant(equipment);
            inventory.Switch(equipment, true);
        }
    }
}
