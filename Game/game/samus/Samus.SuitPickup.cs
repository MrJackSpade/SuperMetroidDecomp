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

/// <content>A suit collected: told from the suits she wore, put on as its message closes, and its item announced once it is on.</content>
public partial class Samus
{
    /// <summary>Whether she owned the Varia suit when that was last looked at, by which one just collected is told.</summary>
    private bool _woreVaria;

    /// <summary>Whether she owned the Gravity suit when that was last looked at, by which one just collected is told.</summary>
    private bool _woreGravity;

    /// <summary>Whether an item collected this update gave her a suit, which is put on as the item's message closes.</summary>
    private bool _suitToPutOn;

    /// <summary>
    /// The suit that is hers but is not seen on her yet: one just collected, from the item's touch until the light
    /// that puts it on shows it. Empty when every suit she wears is seen.
    /// </summary>
    private string _suitUnseen = "";

    /// <summary>The suit being put on is seen on her from now, as its light shows it.</summary>
    public virtual void ShowSuitPutOn()
    {
        if (_suitHeldBack.Length > 0)
            Inventory.Collect(_suitHeldBack);
        (_suitUnseen, _suitHeldBack) = ("", "");
    }

    /// <summary>The suit whose item she has taken that becomes hers only as its light shows it (<see cref="Decisions.SuitIsHersOnceOn"/>); empty for none.</summary>
    private string _suitHeldBack = "";

    /// <summary>A suit is held back until its light shows it on her where the game decides so (<see cref="Decisions.SuitIsHersOnceOn"/>).</summary>
    /// <param name="equipment">The equipment's name.</param>
    public override void CollectEquipment(string equipment)
    {
        if (equipment is Equipment.VariaSuit or Equipment.GravitySuit && !Inventory.Owns(equipment) && Decides(Decisions.SuitIsHersOnceOn))
        {
            _suitHeldBack = equipment;
            return;
        }

        base.CollectEquipment(equipment);
    }

    /// <summary>Whether a suit is hers, or held back until its light shows it.</summary>
    /// <param name="suit">The suit's equipment name.</param>
    /// <returns>Whether it is.</returns>
    protected virtual bool HasSuit(string suit) => Inventory.Owns(suit) || _suitHeldBack == suit;

    /// <summary>
    /// The picture the item the suit being put on came from showed as she took it; none where it came from no item in
    /// the room. Kept for the light's look, which may show it again once the item is gone.
    /// </summary>
    public virtual Godot.Texture2D? SuitItemPicture { get; private set; }

    /// <summary>The suit that is hers but not yet seen on her, by its equipment's name; empty when none is.</summary>
    public virtual string SuitBeingPutOn => _suitUnseen;

    /// <summary>
    /// The suit's item's message and announcement, held until the suit is on; none when none is held, as where play is held to
    /// the cartridge's (<see cref="Game.Settings.CartridgePlay"/>), which shows the message first and puts the suit on as it closes. Heard from no one
    /// place then, as the item is gone by the time it comes.
    /// </summary>
    private (string Message, Engine.World.Objects.ItemAnnouncement Announced)? _announceOnceOn;

    /// <inheritdoc/>
    public override bool AnnouncesItemLater(Engine.World.Objects.Item item, Engine.World.Objects.ItemAnnouncement announced)
    {
        bool newSuit = (HasSuit(Equipment.VariaSuit) && !_woreVaria) || (HasSuit(Equipment.GravitySuit) && !_woreGravity);
        if (!newSuit || Game.Settings.CartridgePlay.Holds(Room.Session))
            return false;
        _announceOnceOn = (item.Type.Message, announced);
        return true;
    }

    /// <summary>Updates left before the suit's held item is announced; below nought while no count runs.</summary>
    private int _announceIn = -1;

    /// <summary>
    /// Whether she is still held for the suit's item, held until the suit is on: asked each update from the light going
    /// out, it counts the light's wait after it (<see cref="SamusSuitLight.MessageAfter"/>) and announces the item as
    /// the wait runs out. No when no item is held.
    /// </summary>
    /// <returns>Whether she is.</returns>
    public virtual bool WaitsToAnnounceSuit()
    {
        if (_announceOnceOn is null)
            return false;
        if (_announceIn < 0)
            _announceIn = SuitLight.MessageAfter;
        if (_announceIn-- > 0)
            return true;
        AnnounceSuitNow();
        return false;
    }

    /// <summary>Announces the suit's item held until it was on, at once, if one is held.</summary>
    public virtual void AnnounceSuitNow()
    {
        if (_announceOnceOn is not var (message, announced))
            return;
        (_announceOnceOn, _announceIn) = (null, -1);
        announced.Announce(Room.Session, message);
    }

    /// <inheritdoc/>
    public override void OnItemCollected(Engine.World.Objects.Item? item = null)
    {
        // A suit clears the beam's charge as it becomes hers, before its message; a beam's colours show as its
        // message opens.
        bool varia = HasSuit(Equipment.VariaSuit), gravity = HasSuit(Equipment.GravitySuit);
        if ((varia && !_woreVaria) || (gravity && !_woreGravity))
        {
            ForgetCharge();
            _suitToPutOn = true;
            _suitUnseen = gravity && !_woreGravity ? Equipment.GravitySuit : Equipment.VariaSuit;
            SuitItemPicture = item?.GetChildren().OfType<Engine.Actors.Components.ActorVisual>().FirstOrDefault()?.ShownPicture;
        }

        (_woreVaria, _woreGravity) = (varia, gravity);
        ShowNewBeamColours();
    }

    /// <inheritdoc/>
    public override void OnItemPickupEnded()
    {
        if (!_suitToPutOn)
            return;
        _suitToPutOn = false;

        // A suit that has just become hers holds her while it is put on, from the update its message closes. Putting
        // it on ends an elevator's ride and disarms its door. A state whose movement goes on is held off beneath it, and
        // goes on as the suit is on, as the cartridge's suit leaves the movement in place.
        _journey.End();
        if (State is IGoesOnBeneathASuit { GoesOnBeneathASuit: true })
            CoverWith(CollectingSuitState.Of(this));
        else
            ChangeState(CollectingSuitState.Of(this));
    }
}
