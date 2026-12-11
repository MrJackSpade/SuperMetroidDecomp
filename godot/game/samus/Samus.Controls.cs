using Engine.Input;
using Game.Data;
using Game.Settings;

namespace Game;

/// <summary>
/// Samus's part of the player's control options: AUTO RUN (#4290), and the item buttons of the control style (#4295).
/// Where play is held to the cartridge's (<see cref="CartridgePlay.Holds"/>) none of it does anything.
/// </summary>
public partial class Samus
{
    /// <summary>The control style in force as she last chose what is in her hand.</summary>
    private ControlStyle.Kind _style;

    /// <summary>The item chosen in the GBA style, which ARM held puts in her hand; the HUD shows it.</summary>
    private string _chosen = "";

    /// <summary>What was in her hand before a Modern item button put its item there, given back as the button is let go.</summary>
    private string? _beforeItemButton;

    /// <summary>
    /// Whether the run action is held: as the player holds it, or always with AUTO RUN, which is a Game Boy Advance
    /// game's run. The X-ray scope still goes by the run button itself.
    /// </summary>
    public override bool DashIsHeld => base.DashIsHeld || CartridgePlay.Allows(Room.Session, PlayerSettings.AutoRun);

    /// <summary>What the HUD shows as selected: in the GBA style the item chosen, otherwise the one in her hand.</summary>
    public string ShownSelected => _style == ControlStyle.Kind.Gba ? _chosen : Selected;

    /// <summary>The next thing she can select after <paramref name="from"/>, round the cartridge's ring of them.</summary>
    private string NextOnRing(string from)
    {
        string[] ring = ["", Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs, Equipment.GrappleBeam, Equipment.XrayScope];
        int at = Array.IndexOf(ring, from);
        do
        {
            at = (at + 1) % ring.Length;
        }
        while (!CanSelect(ring[at]));
        return ring[at];
    }

    /// <summary>
    /// The GBA style's choice: cancel, select and the SELECT buttons choose the item, which is in her hand only while ARM
    /// is held; letting go of ARM puts it away. A change of what is in her hand forgets the charge, as the cartridge's
    /// choice does, unless the grapple beam stays in hand with its line out.
    /// </summary>
    private void ChooseArmed()
    {
        string before = Selected;
        if (Input.WasPressed(Actions.ItemCancel))
            _chosen = "";
        else if (Input.WasPressed(Actions.ItemSelect))
            _chosen = NextOnRing(_chosen);
        else if ((PressedItemButton() ?? ChosenOnHud()) is { } item)
            _chosen = _chosen == item ? "" : CanSelect(item) ? item : _chosen;
        Selected = Input.IsHeld(Actions.Arm) && CanSelect(_chosen) ? _chosen : "";
        _autoCancel = false;
        if (Selected != before && (Selected != Equipment.GrappleBeam || Grapple is not { IsOut: true }))
            ForgetCharge();
    }

    /// <summary>
    /// The item buttons of the Classic and Modern styles, when neither the cartridge's cancel nor its select was pressed.
    /// In the Classic a press is a quick toggle: its item into her hand, or, in her hand already, the beam. In the Modern
    /// an item's button held puts its item in her hand, and as it is let go what was there before comes back. Returns
    /// whether what is in her hand changed.
    /// </summary>
    private bool UseItemButtons()
    {
        if (!ControlStyle.ItemButtonsWork(Room.Session))
            return false;
        string before = Selected;
        if (_style == ControlStyle.Kind.Modern)
        {
            string? held = Actions.ItemButtons.Where(button => Input.IsHeld(button.Action) && CanSelect(button.Item)).Select(button => button.Item).FirstOrDefault();
            if (held is not null)
            {
                _beforeItemButton ??= Selected;
                Selected = held;
            }
            else if (_beforeItemButton is { } back)
            {
                Selected = CanSelect(back) ? back : "";
                _beforeItemButton = null;
            }
        }
        else if (PressedItemButton() is { } item)
        {
            Selected = Selected == item ? "" : CanSelect(item) ? item : Selected;
        }

        if (Selected == before)
            return false;
        _autoCancel = false;
        return true;
    }

    /// <summary>The item whose button was pressed this update, the first of them; none when none was, or they do nothing now.</summary>
    private string? PressedItemButton() => ControlStyle.ItemButtonsWork(Room.Session)
        ? Actions.ItemButtons.Where(button => Input.WasPressed(button.Action)).Select(button => button.Item).FirstOrDefault()
        : null;
}
