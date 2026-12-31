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
/// What damage costs her: her suit's share of it, the part of an energy ongoing damage comes off, its sound, and her reserves as her energy runs out.
/// </content>
public partial class Samus
{
    /// <summary>
    /// Her armour is her suit: a hit's damage, as the game's difficulty scales it (doubled in hard mode,
    /// <see cref="Game.Settings.HardModeRules"/>), is lessened by the Gravity suit's share when it is on, else the Varia suit's.
    /// </summary>
    public override int ArmourDivisor => SuitDivisor;

    /// <summary>A liquid adds its damage, or in hard mode what VARIA's doubling of it leaves (<see cref="Game.Settings.HardModeRules.LiquidAdds"/>).</summary>
    /// <param name="gathered">The ongoing damage gathered so far this update, in hundredths of an energy.</param>
    /// <param name="hundredths">What the liquid does an update, in the same.</param>
    /// <returns>How much is added to what was gathered.</returns>
    protected override int LiquidDamageAdded(int gathered, int hundredths) =>
        Game.Settings.HardModeRules.LiquidAdds(Room.Session, gathered, hundredths);

    /// <summary>The part of one energy she holds beyond her whole energy, which ongoing damage is taken from first.</summary>
    private readonly Compatibility.EnergyFraction _energyFraction = new();

    /// <summary>Her suit divides ongoing damage, and it comes off the part of an energy she holds, a whole energy borrowed at once.</summary>
    /// <param name="hundredths">The ongoing damage gathered on this update, in hundredths of an energy, before her suit divides it.</param>
    /// <returns>How many whole energy it takes now.</returns>
    protected override int OngoingPointsTaken(int hundredths) =>
        _energyFraction.Take(hundredths, SuitDivisor, Inventory.Amount(Inventory.Energy));

    /// <summary>
    /// Each thing of the room that burns her asks for the sound of her energy counting down, on the clock's cadence,
    /// while she has energy enough: its heat at the usual priority, and a liquid at the one that gives way sooner. In
    /// a liquid that burns in a heated room both ask, as on the cartridge.
    /// </summary>
    /// <param name="source">The name of what burns her: the room's heat, or anything else for a liquid.</param>
    protected override void OnRoomDamage(string source)
    {
        if (Values.RoomDamageSound.Length > 0 && Values.RoomDamageSoundEvery > 0 && Room.Clock.Updates % Values.RoomDamageSoundEvery == 0
            && Inventory.Amount(Inventory.Energy) >= Values.RoomDamageSoundLeastEnergy)
        {
            Room.Sounds.Request(Values.RoomDamageSound, channel: "samus", priority: source == Game.Data.RoomEffects.Heat ? SoundPriority.Normal : SoundPriority.Low);
        }
    }

    /// <summary>What her suit divides damage by: a hit's, her ongoing damage's and a Metroid's drain.</summary>
    public virtual int SuitDivisor =>
        Inventory.Can(Abilities.GravityArmour) ? Values.GravityDamageOver : Inventory.Can(Abilities.VariaArmour) ? Values.VariaDamageOver : 1;

    /// <summary>
    /// A block's hit that costs more than her whole energy takes the part of an energy she holds with it: the cartridge's spikes
    /// hurt by her ongoing damage ($94:9866), which leaves her energy below nothing and then none, part and all ($90:EA2F).
    /// An enemy's hit stops at none and leaves the part ($91:DF76).
    /// </summary>
    /// <param name="hit">The hit.</param>
    /// <param name="energy">What it costs.</param>
    protected override void LoseToHit(Hit hit, int energy)
    {
        if (hit.Carries(HitKind.Hazard) && energy > Inventory.Amount(Inventory.Energy))
            _energyFraction.Empty();
        base.LoseToHit(hit, energy);
    }

    /// <summary>With energy gone, reserve tanks that are switched on refill her before she can die.</summary>
    protected override bool SurvivesEmptyEnergy()
    {
        if (!Inventory.Can(Abilities.AutoReserves) || Inventory.Amount(Amounts.ReserveEnergy) == 0)
            return false;
        // The refill stops her as she is: what she was doing is kept beneath it, and she goes on in it afterwards.
        if (State is not RefillingFromReservesState)
            CoverWith(RefillingFromReservesState.Of(this));
        return true;
    }
}
