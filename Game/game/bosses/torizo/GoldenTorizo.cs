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

    /// <summary>Enters one of the stages that are its alone, of waiting above and of its fight, or one any Torizo has.</summary>
    /// <param name="stage">The stage's name, as the timeline's cue has it.</param>
    protected override void EnterStage(string stage)
    {
        switch (stage)
        {
            case "golden_wait":
                _stage.ChangeTo(new GoldenWait());
                break;

            case "golden_active":
                _stage.ChangeTo(new GoldenActive());
                break;

            default:
                base.EnterStage(stage);
                break;
        }
    }

    /// <summary>It waits above for Samus to walk under it.</summary>
    private sealed class GoldenWait : State<Torizo>
    {
        /// <inheritdoc/>
        public override State<Torizo> Step(Torizo torizo)
        {
            var golden = (GoldenTorizo)torizo;
            Player samus = golden.Room.Player;
            if (samus.Position.Y.Whole > golden.WakeCorner.Y && samus.Position.X.Whole > golden.WakeCorner.X)
                golden.Play(golden.Values.AwakeningTimeline, restart: true);
            return golden._stage.Current;
        }
    }

    /// <summary>It fights.</summary>
    private sealed class GoldenActive : State<Torizo>
    {
        /// <inheritdoc/>
        public override State<Torizo> Step(Torizo torizo)
        {
            var golden = (GoldenTorizo)torizo;
            golden.MaybeDrool();
            golden.MoveBody();
            return golden._stage.Current;
        }
    }

    /// <summary>Acts on the cues that are its alone: its dropping, its eggs, the super missile it catches and its eye beams.</summary>
    /// <param name="cue">The cue, its name and what follows it.</param>
    protected override void OnOwnCue(Cue cue)
    {
        switch (cue[0])
        {
            case "dropping":
                if (Position.Y.Whole == FloorY)
                    Play("golden_torizo_settling", restart: true);
                break;

            case "egg":
                // An egg with no place free in the room is not laid, and is not waited for.
                if (SpewOrb("egg", PixelOffset.FromWhole(Values.EggFrom.X, Values.EggFrom.Y), Pixels.FromNumber(Values.EggSpeedAcross), Pixels.FromNumber(Values.EggSpeedUp)) is not { } spewed)
                    break;
                var egg = (TorizoEgg)spewed;
                egg.Laid(Facing);
                _eggs.Add(egg);
                break;

            case "chest_held_open":
                _eggs.RemoveAll(laid => !IsInstanceValid(laid) || laid.HasEnded);
                if (_eggs.Count == 0)
                    Play("golden_chest_closing", restart: true);
                break;

            case "super_missile":
                // A missile with no place free in the room is not made, and is not held.
                var missile = (TorizoSuperMissile)Fire("super_missile", Position + Ahead(PixelOffset.FromWhole(Values.SuperMissileFrom.X, Values.SuperMissileFrom.Y)), PixelVelocity.Zero);
                if (missile.GetParent() == Room)
                    missile.HeldBy(this);
                break;

            case "clear_caught":
                HasCaught = false;
                break;

            case "eye_beam":
                // Two draws go by unused before the one that spreads the beam. With no place free in the room there is
                // no beam, and none of the three is drawn.
                if (!Room.HasFreePlace)
                    break;
                Random.Draw();
                Random.Draw();
                int heading = (FacesRight ? Values.EyeBeamHeading : Turns.PerTurn - Values.EyeBeamHeading) + Random.Draw().Part(1, 4) - 8;
                var beam = (TorizoEyeBeam)Fire("eye_beam", Position + Ahead(PixelOffset.FromWhole(Values.EyeBeamFrom.X, Values.EyeBeamFrom.Y)), CartridgeAngles.AlongHeadingFromUp(CartridgeAngles.In256ths(Shot("eye_beam").Speed), heading));
                beam.FiredBy(this);
                break;

            case "eye_beam_flames":
                EyeBeamFlames = cue[1] == "on";
                break;

            case "unstun":
                IsStunned = false;
                break;

            default:
                base.OnOwnCue(cue);
                break;
        }
    }

    /// <summary>
    /// Whether what its walk would break off for is called for now: to stagger, to fire its eye beam or to let its eggs
    /// out, which are its alone, or what any Torizo breaks off for.
    /// </summary>
    protected override bool ConditionHolds(string condition)
    {
        int distance = Math.Abs(Room.Player.Position.X.Whole - Position.X.Whole);
        switch (condition)
        {
            case "stagger":
                return Health.Current > Values.StaggerHealth && IsStunned;

            case "eye_beam":
                if (!FacesSamus() || distance < Values.EyeBeamNearest || distance >= Values.EyeBeamFarthest)
                    return false;
                RandomDraw chance = Random.Draw();
                return chance.Part(4, 1) == 0 && chance.Part(8, 1) == 0;

            case "eggs":
                if (Health.Current > Values.EggsHealth)
                    return false;
                RandomDraw luck = Random.Draw();
                if (luck.Part(1, 1) != 0 || luck.Part(8, 1) != 0)
                    return false;
                Decisions = 0;
                return true;

            default:
                return base.ConditionHolds(condition);
        }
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
                if (FacesSamus() || distance < Values.SitNearest || distance >= Values.SitFarthest || !rolledOnGround)
                    return;
                Decisions = 0;
                Play($"golden_facing_{Side}_sitting_down_attack", restart: true);
                return;

            case "leap":
                if (distance < Values.LeapNearest || !FacesSamus())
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
                Leap(Facing.Toward(Pixels.FromWhole(Values.LeapSpeedAcross)), Pixels.FromNumber(Values.LeapFall), $"facing_{Side}_jumping_forward");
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
        foreach ((string amount, int quantity) in new[] { (Amounts.Energy, Values.CodeEnergy), (Amounts.ReserveEnergy, Values.CodeReserveEnergy), (Amounts.Missiles, Values.CodeMissiles), (Amounts.SuperMissiles, Values.CodeSuperMissiles), (Amounts.PowerBombs, Values.CodePowerBombs) })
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
