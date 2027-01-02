using Engine.Configuration;
using System.Collections.ObjectModel;
using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <content>
/// Her attack: the beam's charge and its sound, the spread of bombs, the charge carried into the morph ball, and
/// a hyper shot's count.
/// </content>
public partial class Samus
{
    /// <summary>How each bomb of a spread is thrown, left to right, across and down, in pixels an update.</summary>
    public virtual IReadOnlyList<Vector2> BombSpreadThrows { get; private set; } = [];

    /// <summary>For how many updates she has been told to wind a spread of bombs up higher (<see cref="Actions.BombSpread"/>).</summary>
    private int _spreadWound;

    /// <summary>Whether she carries a beam's charge in the morph ball, which the ball has yet to use up.</summary>
    private bool _ballCharge;

    /// <summary>Whether the sound of a charge she holds was asked for, and is hushed if the charge is let go with nothing fired.</summary>
    private bool _chargeSounds;

    /// <summary>How many updates the shot has been held toward a charged shot; 0 while she charges none.</summary>
    public virtual int ChargedFor => Weapons.ChargedFor;

    /// <summary>Whether a charge has been held long enough to make a spin an attack.</summary>
    public virtual bool ChargeReachesSpin => ChargeReaches(Values.ChargedSpinUpdates);

    /// <summary>Whether a charge has been held long enough to have begun to sound.</summary>
    public virtual bool ChargeIsSounding => ChargeReaches(Values.ChargeSoundUpdates);

    /// <summary>
    /// Whether a hyper shot's count runs: from the shot until her flare has counted its fast ring of sparks back onto
    /// its first picture (<see cref="SamusFlare"/>), the cartridge counts her as past every charge.
    /// </summary>
    private bool _hyperShotCounts;

    /// <summary>
    /// Whether her beam's charge reads as held for at least <paramref name="updates"/> updates, as every rule of hers
    /// that asks of it reads it: her weapons' charge, or past every count while a hyper shot's count runs. One update
    /// asks whether she holds a charge at all.
    /// </summary>
    /// <param name="updates">How long the attack must have been held charging.</param>
    /// <returns>Whether it does.</returns>
    public virtual bool ChargeReaches(int updates) => _hyperShotCounts || ChargedFor >= updates;

    /// <summary>
    /// Her flare has counted its fast ring of sparks back onto its first picture: a hyper shot's count is over, and a
    /// charge kept through the gift of the hyper beam is gone with it, as the cartridge clears it.
    /// </summary>
    public virtual void FlareCountedBack() => ForgetCharge();

    /// <summary>
    /// The wait between her shots counts down whatever she is doing, as the cartridge counts it before it asks what
    /// her movement lets her weapons do. It stands where the cartridge does nothing of her weapons at all: facing
    /// out of the screen, through the refill from her reserves and through her death. Under the X-ray scope it is
    /// put back to a wait of its own on every update, so the first shot after the scope waits that out.
    /// </summary>
    protected override void WaitToAttack()
    {
        WaitWithWeapons();
        KeepChargeSounding();
    }

    /// <inheritdoc/>
    protected override void Attack(GameInput input)
    {
        UseWeapons(input);
        KeepChargeSounding();
    }

    /// <summary>
    /// A charge that stands at its sound's count asks for the sound on each update it stands there, whether she attacks
    /// or not: the cartridge's charge handler runs on every frame her weapons are run and asks whenever the charge reads
    /// that count ($90:BAFC, $90:BB3B), which a spin, holding the charge where it is, has it do again and again.
    /// </summary>
    protected virtual void KeepChargeSounding()
    {
        if (State is RefillingFromReservesState or DyingState || SamusLooks.FacesOut(this) || ChargedFor != Values.ChargeSoundUpdates)
            return;
        Room.Sounds.Request(Sounds.Charging, channel: "weapons", priority: SoundPriority.High);
        _chargeSounds = true;
    }

    /// <summary>What <see cref="WaitToAttack"/> does of her weapons, before the charge's sound is asked for.</summary>
    protected virtual void WaitWithWeapons()
    {
        // Her grapple's line is played first, before anything of her weapons and before the enemies act.
        Grapple?.StepBeforeEnemies(this);
        if (State is RefillingFromReservesState or DyingState)
            return;
        if (State is XrayState)
        {
            Weapons.SetWait(Values.ScopeShotWait);
            return;
        }

        if (!SamusLooks.FacesOut(this))
            base.WaitToAttack();
    }

    /// <summary>What <see cref="Attack"/> does of her weapons, before the charge's sound is asked for.</summary>
    /// <param name="input">What the player wants on this update.</param>
    protected virtual void UseWeapons(GameInput input)
    {
        // Her grapple's line is played first, before her weapons fire and before the enemies act. A line that takes
        // hold there puts her in her swing at once, and she fires nothing on that update: her weapons only wait.
        PlayerState before = State;
        Grapple?.StepBeforeEnemies(this);
        if (!ReferenceEquals(State, before))
        {
            WaitWithWeapons();
            return;
        }

        string weapon = WeaponAsked(input);

        // A turn out of a moonwalk fires only the beam handed to it: the cartridge's turning pose has no aim of its own
        // for a missile or for the hyper beam, which take no handed shot, so it launches neither and waits as a turn
        // does otherwise.
        if (HandedWay is not null && (weapon != Arsenal.Beam || Inventory.Can(Abilities.HyperShots)))
        {
            WaitWithWeapons();
            return;
        }

        bool held = IsShotHeld(input);
        _tookShot = true;
        if (!held)
            _spreadWound = 0;

        // A beam charge carried into the morph ball stays there until the ball uses it up.
        _ballCharge = Form == Crawling && (_ballCharge || (Weapons.Selected?.Name == Arsenal.Beam && ChargeReaches(1)));

        // A handed shot lets the charge go before a special attack is tried, as the cartridge's beam input has it.
        if (!_shotHandedNow && weapon == Arsenal.Beam && input.IsHeld(Actions.SpecialAttack) && IsChargedForSpecialAttack)
        {
            if (SpecialAttackBeam() is { } special)
            {
                LetLooseSpecialAttack(special);
                return;
            }

            // With no attack for her beams nothing is spent, but a try with none left counts as having used the last, as in
            // the cartridge's dispatch whatever her beams.
            if (Inventory.Amount(Amounts.PowerBombs) == 0)
                foreach (ISamusFollower follower in Followers)
                    follower.RanOut(Amounts.PowerBombs);
        }

        // A spread is thrown only with no bomb of hers out, a Power Bomb as much as a bomb, as the cartridge's one count
        // of her bombs holds both. A charge forgotten on this update leaves none to throw it by.
        if (weapon == Arsenal.Bomb && !_chargeForgotten && CanThrowSpread && (input.IsHeld(Actions.BombSpread) || input.WasPressed(Actions.BombSpread)))
        {
            // Told to wind the throw up it goes higher, for a while; told to throw it, or wound full, the five bombs go.
            Weapons.StepCooldown();
            if (!input.WasPressed(Actions.BombSpread) && _spreadWound < Values.BombSpreadWindUpUpdates)
            {
                _spreadWound++;
                return;
            }

            ThrowBombSpread();
            return;
        }

        if (BallUsesUpCharge(held, laysPowerBomb: weapon == Arsenal.PowerBomb))
        {
            // The cartridge loads her suit's colours as the ball drops the charge ($90:C0E7): what quicksand left on her goes.
            ForgetCharge();
            _boostColoursLeft = false;
            Room.Sounds.Request(Sounds.SamusStop, channel: "weapons", priority: SoundPriority.High);
        }

        // With the grapple's line asked for, the X-ray scope looked through, or in a spin or a wall jump, the beam's own
        // input does not run, so its charge stands as it is, as the cartridge has it.
        if (weapon.Length == 0)
        {
            Weapons.StepCooldown();
            return;
        }

        if (Weapons.All.All(owned => owned.Name != weapon))
        {
            // With no such weapon nothing fires. A charge carried into the ball stands, as the ball's own rules left it.
            Weapons.StepCooldown();
            if (!_ballCharge)
                Weapons.DropCharge();
            return;
        }

        Weapons.Select(weapon);
        Engine.Actors.Projectile[] liveBefore = [.. Weapons.LiveOf(weapon)];
        string spends = Weapons.Named(weapon).Costs;
        bool hadSome = spends.Length > 0 && Inventory.Amount(spends) > 0;
        bool fullyCharged = Weapons.IsCharged;
        if (_shotHandedNow && weapon == Arsenal.Beam && Weapons.Selected is { } beam && beam.Charges(Inventory))
        {
            // A handed shot makes a beam that charges let its charge go at once, before the hold is asked about: a
            // full charge as a charged shot, anything less as a plain one, if the wait and the places allow one at
            // all. The charge starts over either way.
            // The attack still held remembers no full charge after it, for the ball's spread of bombs: the controls are told.
            bool full = Weapons.IsCharged;
            Weapons.StepCooldown();
            Weapons.DropCharge();
            (_chargeForgotten, _spreadWound) = (true, 0);
            Weapons.Fire(this, beam, full);
        }
        else
        {
            base.Attack(input);
        }

        bool fired = Weapons.LiveOf(weapon).Count > liveBefore.Length;

        // A shot is shown in her colours where they change its pictures, and so is what it leaves as it ends, its
        // effect and its burst: the opening's flashbacks show her missiles and their blasts in the opening's colours.
        if (fired)
        {
            foreach (Engine.Actors.Projectile shot in Weapons.LiveOf(weapon).Except(liveBefore))
            {
                Colours.ShowOnNew(shot);
                if (weapon == Arsenal.Beam && Inventory.IsOn(Equipment.HyperBeam) && Escape.LaidUnderWay(Room.Session) is { } escape)
                {
                    foreach (string kind in escape.BeamAlsoCarries)
                        shot.AlsoCarry(new HitKind(kind));
                }
                shot.LeftOnEnding += left =>
                {
                    if (left is Engine.Ui.IRecoloured hers)
                        Colours.ShowOnNew(hers);
                };
            }
        }

        if (fired && weapon == Arsenal.Beam)
        {
            // A beam fired takes back the asking again of a charge's sound.
            _chargingSoundArmed = false;

            // A hyper shot starts the hyper beam's glow of her suit, and a charged shot its flash. A hyper shot also
            // takes the place of whatever charge she held with its own count, which reads as past every charge until
            // her flare has counted back.
            if (Inventory.Can(Abilities.HyperShots))
            {
                BeginShotGlow("hyper_shot_glow", rainbow: true);
                ForgetCharge();
                _hyperShotCounts = true;
                (Flare ?? throw new InvalidOperationException("A hyper shot's count is kept by her flare, and she has none.")).CountBackFromLast();
            }
            else if (fullyCharged)
                BeginShotGlow("charged_shot_flash", rainbow: false);
        }

        // The charge begins to sound a little way into it, on the weapons' channel, so that the shot's own sound
        // takes its place (KeepChargeSounding). A charge let go that fires nothing is hushed, as the cartridge hushes a
        // release that makes no shot; a charge that ends any other way, another weapon chosen or Samus caught, is not,
        // and whatever her sounds then play sounds on (the scream of Mother Brain drained by the Metroid among them).
        if (_chargeSounds && ChargedFor < Values.ChargeSoundUpdates)
        {
            if (!fired && weapon == Arsenal.Beam && (!held || _shotHandedNow))
                Room.Sounds.Request(Sounds.SamusStop, channel: "weapons", priority: SoundPriority.Essential);
            _chargeSounds = false;
        }
        // The controls are told of a shot, and of the last of what it took, as the cartridge's missile and Power Bomb routines
        // put an item away as they fire, a shot that ends at once as much as one that flies.
        if (fired)
            foreach (ISamusFollower follower in Followers)
                follower.Fired(weapon);
        if (hadSome && Inventory.Amount(spends) == 0)
            foreach (ISamusFollower follower in Followers)
                follower.RanOut(spends);
    }

    /// <summary>
    /// Throws the five bombs of a spread from where she is, in whole pixels as the cartridge starts them, higher the
    /// longer the throw was wound up.
    /// </summary>
    protected virtual void ThrowBombSpread()
    {
        WeaponStats bomb = Weapons.Named(Arsenal.Bomb);
        ProjectileSettings settings = bomb.ShotsFor(Inventory, charged: false)[0].Projectile;
        if (Values.BombSpreadFuses.Length != BombSpreadThrows.Count)
            throw new InvalidOperationException($"A bomb spread has {Values.BombSpreadFuses.Length} fuses and {BombSpreadThrows.Count} throws.");
        int higher = _spreadWound / Values.BombSpreadUpdatesPerPixel;
        var from = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
        for (int each = 0; each < Values.BombSpreadFuses.Length; each++)
        {
            var thrown = Weapons.Launch(this, bomb, from, PixelVelocity.Zero, settings with { LastsUpdates = Values.BombSpreadFuses[each] }) as Bomb
                ?? throw new InvalidOperationException("Samus's bomb is not a bomb.");
            Vector2 throws = BombSpreadThrows[each];
            thrown.Throw(new PixelVelocity(Pixels.FromNumber(throws.X), Pixels.FromNumber(throws.Y - higher)));
        }

        Weapons.WaitAtLeast(bomb.CooldownFor(Inventory, charged: false));
        ForgetCharge();
        Room.Sounds.Request(Sounds.SamusStop, channel: "weapons", priority: SoundPriority.High);
    }

    /// <summary>
    /// Whether the morph ball uses up the beam charge carried into it this update, as the cartridge has it: letting the
    /// attack go does; with it held, a bomb refused for want of a fresh press does, unless she has no bombs to lay or a
    /// power bomb of hers is still out.
    /// </summary>
    /// <param name="held">Whether a shot is held on this update.</param>
    /// <param name="laysPowerBomb">Whether the shot is a power bomb's.</param>
    /// <returns>Whether it does.</returns>
    protected virtual bool BallUsesUpCharge(bool held, bool laysPowerBomb)
    {
        if (!_ballCharge)
            return false;
        if (!held)
            return true;
        if (laysPowerBomb)
            return !Weapons.LiveOf(Arsenal.PowerBomb).Any(bomb => !bomb.HasEnded);
        return Inventory.Can(Abilities.LayBombs);
    }

    /// <summary>
    /// A shinespark's windup uses up her charge; one that had begun to sound stops her sounds, at a priority that
    /// gives way late, as the cartridge does.
    /// </summary>
    public virtual void SpendChargeOnShinespark()
    {
        if (ChargeIsSounding)
            Room.Sounds.Request(Sounds.SamusStop, channel: "weapons", priority: SoundPriority.High);
        ForgetCharge();
    }

    /// <summary>
    /// Throws the beam's charge away, and everything that remembers it: a charge dropped so is never hushed later, as
    /// the cartridge hushes only a charge let go that fires nothing.
    /// </summary>
    public virtual void ForgetCharge()
    {
        Weapons.DropCharge();
        (_chargeForgotten, _spreadWound, _ballCharge, _chargeSounds, _hyperShotCounts) = (true, 0, false, false, false);
    }

    /// <summary>
    /// The weapon she is told to fire: that of the item whose intent she is told, as she now is, and otherwise bombs in the morph
    /// ball and the beam anywhere else. The grapple beam is none; nor does anything fire while she is told to look through her
    /// scope. A spin jump and a wall jump fire none and leave the charge as it is, as the cartridge's do: the shot straightens a
    /// spin out instead, and the jump it becomes fires.
    /// </summary>
    /// <param name="input">What she is told on this update.</param>
    /// <returns>The weapon's name; empty for none.</returns>
    protected virtual string WeaponAsked(GameInput input)
    {
        if (State is SpinJumpingState or WallJumpingState || input.IsHeld(Actions.UseXray))
            return "";
        HandItemData? used = HandItems.Values.FirstOrDefault(item => item.UsedBy is { } name && new GameAction(name) is var use && (input.IsHeld(use) || input.WasPressed(use)));
        return Form == Crawling ? used?.FiresInBall ?? Arsenal.Bomb : used?.Fires ?? Arsenal.Beam;
    }

    /// <summary>What she can be armed with, in the order the choice goes round it, with the intent that uses each and what it fires.</summary>
    /// <remarks>The scanner and the X-ray scope share one place: the scanner has it while she has that alone, and otherwise the scope.</remarks>
    public virtual IReadOnlyDictionary<string, HandItemData> HandItems
    {
        get
        {
            Dictionary<string, HandItemData> all = Values.HandItems ?? [];
            string absent = LooksThroughScanner ? Equipment.XrayScope : Equipment.Scanner;
            return all.ContainsKey(absent) ? all.Where(item => item.Key != absent).ToDictionary(StringComparer.Ordinal) : all;
        }
    }

    /// <summary>Whether what she looks through is the scanner: she has it, and not the X-ray scope that takes its place.</summary>
    public virtual bool LooksThroughScanner => Inventory.Owns(Equipment.Scanner) && !Inventory.Owns(Equipment.XrayScope);
}
