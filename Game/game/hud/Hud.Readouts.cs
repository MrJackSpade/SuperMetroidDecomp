using Engine.Configuration;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Engine.Values;
using Godot;

namespace Game;

/// <content>
/// The weapon readout and her energy in its figures, for the other styles than CLASSIC.
/// </content>
public partial class Hud
{
    // The weapon readout and her energy in its figures, for the other styles than CLASSIC; the style and the WEAPON they were
    // begun for; and the update they were last stepped on.
    /// <summary>What sounds a change of what is shown as selected.</summary>
    private readonly HudItemSounds _itemSounds = new();

    /// <summary>What she has selected, as the readout at the bottom right shows it and plays out its changes; made as the HUD is first shown, of the readout's data.</summary>
    private WeaponReadout _readout = null!;

    /// <summary>Her energy in the readout's figures, which flash as she is hit.</summary>
    private EnergyReadout _energyReadout = new();

    /// <summary>The style and the WEAPON the two readouts were begun for; when either changes they begin afresh.</summary>
    private (string Style, ReadoutSize Weapon) _readoutsFor;

    /// <summary>The update the readouts last stepped on, so that they step once in it, and the update of the hit they last showed.</summary>
    private long _readoutFrame = long.MinValue, _readoutHurt = long.MinValue / 2;

    /// <summary>The control over the weapon readout, which steps what she has selected; there only while the readout is shown.</summary>
    private readonly AreaControl _readoutControl = new() { Name = "ReadoutControl", Presses = new HashSet<GameAction> { Actions.ItemSelect }, Visible = false };

    /// <summary>
    /// Has the readouts read play, where it <paramref name="steps"/>, and draws them: her energy at the top left, and what
    /// she has selected at the bottom right, at the size <paramref name="weapon"/> sets, <paramref name="styleInset"/> further in as the style has it, clear of the touch controls.
    /// Gives the column's place.
    /// </summary>
    /// <param name="session">The game, whose display says where the bottom right is and whose clock when she was last hurt.</param>
    /// <param name="samus">The player, whose inventory, weapons and hurt are read.</param>
    /// <param name="drawing">What the readouts are added to.</param>
    /// <param name="look">The pictures, places and colours they are drawn with.</param>
    /// <param name="left">What her energy's places are moved by, to the display's left edge and in from it.</param>
    /// <param name="styleInset">How much further in from the edges the style keeps the column, in pixels.</param>
    /// <param name="energy">Her energy, tanks and all, and how many tanks are shown.</param>
    /// <param name="armed">What is armed, and what can be.</param>
    /// <param name="weapon">The size the player has the weapon readout at.</param>
    /// <param name="steps">Whether this is the first showing of an update, on which the readouts move on.</param>
    private Rect2I DrawReadouts(
        GameSession session, Player samus, HudDrawing drawing, ReadoutLook look, Vector2I left, int styleInset, (double Energy, int Tanks) energy, Schemes.Armament armed, ReadoutSize weapon, bool steps)
    {
        Inventory inventory = samus.Inventory;
        int scale = weapon == ReadoutSize.Large ? 2 : 1;
        Vector2I size = new Vector2I(look.Data.Column.Wide, look.Data.Column.Tall) * scale;
        int inset = look.Data.Inset + styleInset;
        Rect2I place = new(new Vector2I(session.Shown.Size.X - session.Shown.Margin.X - inset, session.Shown.Size.Y - inset) - size, size);
        place = _overlay?.Clear(place) ?? place;
        // A pause's screen is as wide as the standard screen, its buttons along its foot: where the display is too narrow for the
        // column to stand beside it, it is not shown while the room is dark for one.
        bool covers = place.Position.X < GameSession.StandardScreen.X && PauseSeen(session) is { Dimmed: >= 1 };
        // The readout is a control too: pressing it steps what she has selected, as Select does.
        (_readoutControl.Position, _readoutControl.Size, _readoutControl.Visible) = (place.Position, place.Size, !covers);
        if (steps)
        {
            // A hit flashes her figures, once; energy lost any other way does not.
            _energyReadout.Step(samus.HurtAt != _readoutHurt && session.Clock.Updates - samus.HurtAt <= 1);
            _readoutHurt = samus.HurtAt;
            _readout.Step(ReadingOf(samus, armed));
        }

        if (!covers)
            _readout.Draw(drawing, look, place.Position, scale, inventory.Can, VisorOptics.Moves(session.Configuration));
        int reserves = inventory.Capacity(Amounts.ReserveEnergy) / Tank.Energy;
        string? auto = AutoOf(session, inventory);
        int from = drawing.All.Count, figures = _energyReadout.Draw(drawing, look, left, energy.Energy, energy.Tanks, inventory.Amount(Amounts.ReserveEnergy), reserves, auto);
        if (_stage is not null)
            _energyDrawn = new EnergyDrawn(inventory.Amount(Inventory.Energy), energy.Energy, energy.Tanks, left, drawing, from, figures, reserves, reserves > 0 && auto is not null ? drawing.All.Count - 1 : null, look);
        return place;
    }

    /// <summary>What the weapon readout reads of <paramref name="samus"/>: the things Select steps through are the game's own list of them, in its order.</summary>
    /// <param name="samus">The player, whose items, ammunition, shots, charge, grapple's line and X-ray scope it reads.</param>
    /// <param name="armed">What is armed, and what can be.</param>
    private static ReadoutInput ReadingOf(Player samus, Schemes.Armament armed)
    {
        Inventory inventory = samus.Inventory;
        IReadOnlyDictionary<string, HandItemData> items = armed.Items;
        Dictionary<string, (int, int)> ammo = items.Keys.Where(item => inventory.Capacity(item) > 0)
            .ToDictionary(item => item, item => (inventory.Amount(item), inventory.Capacity(item)), StringComparer.Ordinal);
        Dictionary<string, string> fires = items.Where(item => (item.Value.FiresInBall ?? item.Value.Fires) is { Length: > 0 })
            .ToDictionary(item => item.Key, item => item.Value.FiresInBall ?? item.Value.Fires!, StringComparer.Ordinal);
        int chargeUpdates = samus.Weapons.All.FirstOrDefault(weapon => weapon.Name == Arsenal.Beam)?.ChargeUpdates ?? 0;
        float charge = chargeUpdates > 0 && samus.Weapons.ChargedFor > 0 ? Math.Min(1f, samus.Weapons.ChargedFor / (float)chargeUpdates) : -1;
        return new ReadoutInput(
            armed.Shown, ["", .. items.Keys.Where(item => ammo.ContainsKey(item) || inventory.Owns(item))], ammo, fires, samus.Weapons.Firings, charge,
            samus is IGrapples { LineIsOut: true } || samus is ILooksByXray { XrayIsOpen: true });
    }
}
