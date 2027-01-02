using Engine.Actors;
using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Game.Data;
using Game.Settings;

namespace Game.Schemes;

/// <summary>
/// What Samus is armed with (#5684): the item that is selected, whether it is put away once used, what a use held set aside, and
/// which missiles a scheme that readies ammunition has out. It is the control schemes', one for every scheme in use, so that what
/// a tap on the HUD selects is what the controller's shot fires, and it stays as the player changes STYLE. Samus neither holds it
/// nor reads it: she is told what to fire. The HUD shows it.
/// </summary>
/// <remarks>
/// It is changed by the item intents of a played update, applied as the update is settled (<see cref="Choose"/>), and by what
/// happens to her (<see cref="ISamusFollower"/>), on the update it happens. What she carries is her inventory's, which says what
/// can be taken. With no Samus followed, before play, nothing is selected.
/// </remarks>
/// <param name="configuration">The player's configuration, for ICON CANCEL.</param>
public sealed partial class Armament(IConfiguration configuration) : ISamusFollower
{
    /// <summary>What its settings are read from.</summary>
    private IConfiguration Configuration { get; } = configuration;

    /// <summary>ICON CANCEL (#4460): on, a new room finds Samus with the beam alone selected; off, an item chosen stays chosen through a door.</summary>
    [Configuration("Gameplay:IconCancel")]
    private partial bool IconCancel { get; }

    /// <summary>The Samus followed; null before one is in a room.</summary>
    private Samus? _samus;

    /// <summary>The room she was last found in; null before one.</summary>
    private Engine.World.Room? _room;

    /// <summary>The item selected, and how it is chosen; null with no Samus followed.</summary>
    private ItemInHand? _hand;

    /// <summary>Which of the Missiles and the Super Missiles a scheme that readies ammunition has out when she is not in the ball.</summary>
    private string _missiles = Amounts.Missiles;

    /// <summary>What was selected, and which missiles were ready, before the item intents of the update last settled, for as long as she may refuse them; none before the first, and once she has.</summary>
    private (ItemInHand Hand, string Missiles)? _before;

    /// <summary>Whether the scheme that last settled an update readies ammunition (<see cref="SchemeRule.ReadiesAmmunition"/>).</summary>
    public bool Readies { get; private set; }

    /// <summary>What the scheme that last settled an update says is chosen, where it shows its choice (<see cref="SchemeRule.ShowsItsChoice"/>); null for one that does not.</summary>
    private string? _choice;

    /// <summary>Whether the scheme that last settled an update shows its own choice (<see cref="SchemeRule.ShowsItsChoice"/>).</summary>
    public bool ShowsChoice => _choice is not null;

    /// <summary>Takes what the scheme settling this update says is chosen, which is shown; null for a scheme that shows what is armed.</summary>
    /// <param name="choice">The item, by name; empty for none; null for a scheme that does not show a choice of its own.</param>
    public void ShowChoice(string? choice) => _choice = choice;

    /// <summary>What is selected, by name: ammunition, the grapple beam or the X-ray scope; empty for the beam alone.</summary>
    public string Selected => _hand?.Selected ?? "";

    /// <summary>
    /// What is shown as selected: what the scheme says is chosen where it shows its choice, whatever she has left of it; otherwise what is,
    /// or with nothing selected, the missiles a scheme that readies ammunition would have out.
    /// </summary>
    public string Shown => _choice ?? (Selected.Length == 0 && Readies && CanTake(_missiles) ? _missiles : Selected);

    /// <summary>What can be selected, in the order the choice goes round it, with what each fires and the intent that uses it.</summary>
    public IReadOnlyDictionary<string, HandItemData> Items => _samus?.HandItems ?? new Dictionary<string, HandItemData>();

    /// <summary>Which intents are a shot, by what can be selected.</summary>
    public Shots Shots => new(Items);

    /// <summary>
    /// Whether a shot is held in what the player asks for, before or after it is settled: the use of what is armed is one, but with
    /// the X-ray scope armed, which is looked through. Whatever reads what is asked while Samus is not played asks here.
    /// </summary>
    /// <param name="asked">What the player asks for, or what Samus was told of it.</param>
    public bool HoldsShot(GameInput asked)
    {
        ArgumentNullException.ThrowIfNull(asked);
        return Shots.AreHeld(asked) || (asked.IsHeld(Actions.UseInHand) && !Equipment.IsLookedThrough(Selected));
    }

    /// <summary>Whether a shot is pressed afresh in what the player asks for, before or after it is settled (<see cref="HoldsShot"/>).</summary>
    /// <param name="asked">What the player asks for, or what Samus was told of it.</param>
    public bool PressesShot(GameInput asked)
    {
        ArgumentNullException.ThrowIfNull(asked);
        return Shots.ArePressedAfresh(asked) || (asked.WasPressed(Actions.UseInHand) && !Equipment.IsLookedThrough(Selected));
    }

    /// <summary>
    /// Goes by <paramref name="samus"/> from now on: a new one, as in a game begun or loaded, is armed with nothing. A room she has
    /// come into finds her with the beam alone selected while the player has ICON CANCEL on, whose one effect this is.
    /// </summary>
    /// <param name="samus">The Samus in play.</param>
    /// <returns>Whether she is another than the one followed before.</returns>
    public bool Follow(Samus samus)
    {
        ArgumentNullException.ThrowIfNull(samus);
        bool another = !ReferenceEquals(samus, _samus);
        if (another)
        {
            (_samus, _hand, _before, _missiles) = (samus, new ItemInHand(samus.Inventory), null, Amounts.Missiles);
            samus.Followers.Add(this);
        }

        if (!ReferenceEquals(samus.Room, _room))
        {
            _room = samus.Room;
            if (IconCancel)
                _hand?.PutAway();
        }

        return another;
    }

    /// <summary>Selects <paramref name="item"/> outright, as a scene, a demo or a recorded movie begins with it.</summary>
    /// <param name="item">Its name; empty for the beam alone.</param>
    /// <exception cref="ArgumentException">It cannot be selected now.</exception>
    /// <exception cref="InvalidOperationException">No Samus is in play.</exception>
    public void Select(string item) => (_hand ?? throw new InvalidOperationException("Nothing can be selected with no Samus in play.")).Select(item);

    /// <summary>Whether <paramref name="item"/> can be selected: ammunition she has some of, or equipment that is switched on.</summary>
    /// <param name="item">Its name; empty, for the beam alone, always can.</param>
    public bool CanTake(string item) => _hand?.CanSelect(item) ?? item.Length == 0;

    /// <summary>What will be selected once the item intents <paramref name="asked"/> are applied: a question, which changes nothing.</summary>
    /// <param name="asked">The item intents a scheme answers on this update.</param>
    /// <param name="situation">Samus as she stands.</param>
    /// <param name="readies">Whether the scheme readies ammunition.</param>
    public string SelectedAfter(GameInput asked, SamusSituation situation, bool readies)
    {
        if (_hand is null)
            return "";
        ItemInHand hand = _hand.Copy();
        string missiles = _missiles;
        Choose(hand, ref missiles, asked, situation, readies);
        return hand.Selected;
    }

    /// <summary>Applies the item intents of a played update, and says whether they have her forget her charge.</summary>
    /// <param name="asked">What the player asks on the update, the item intents among it.</param>
    /// <param name="situation">Samus as the update begins.</param>
    /// <param name="readies">Whether the scheme that settles the update readies ammunition.</param>
    public bool Choose(GameInput asked, SamusSituation situation, bool readies)
    {
        ArgumentNullException.ThrowIfNull(asked);
        ArgumentNullException.ThrowIfNull(situation);
        Readies = readies;
        if (_hand is null)
            return false;
        // The scanner selected as the X-ray scope takes its place is the scope from now on.
        if (_hand.Selected == Equipment.Scanner && !Items.ContainsKey(Equipment.Scanner))
            _hand.Select(Equipment.XrayScope);
        _before = (_hand.Copy(), _missiles);
        return Choose(_hand, ref _missiles, asked, situation, readies);
    }

    /// <summary>
    /// Applies item intents to <paramref name="hand"/>, in this order: put away; the next item, put away again once used where the
    /// two are held together; an item chosen by its own intent, or put away, chosen already; and an item used at once, or
    /// ammunition readied, which is selected for as long as it is held. None is taken while she is in another's hands, or
    /// while the X-ray scope is out unless play is held to the cartridge's, where the scope does not hold the choice (#4538).
    /// While play is held to it nothing chosen or used by a button of its own is, which it has not. Either press of the
    /// first two forgets the charge, even one that leaves the selection as it was, unless the grapple is selected with its line out.
    /// </summary>
    /// <param name="hand">What is selected, changed here.</param>
    /// <param name="missiles">Which missiles are readied, changed here.</param>
    /// <param name="asked">What is asked on the update.</param>
    /// <param name="situation">Samus as she stands.</param>
    /// <param name="readies">Whether the scheme readies ammunition: the next item is then the other missiles, and asked with a full charge the special attack.</param>
    private bool Choose(ItemInHand hand, ref string missiles, GameInput asked, SamusSituation situation, bool readies)
    {
        if (situation.InAnothersHands || (situation.State is XrayState && !situation.HeldToCartridge))
            return false;
        if (readies)
        {
            if (AsksSpecialAttack(hand, asked, situation))
            {
                hand.TakeForNow(Amounts.PowerBombs);
                return false;
            }

            missiles = ReadiedAfter(hand, missiles, asked, situation);
        }

        if (asked.WasPressed(Actions.ItemCancel))
        {
            hand.PutAway();
        }
        else if (asked.WasPressed(Actions.ItemSelect) && !readies)
        {
            hand.SelectNext(Items.Keys, putAwayOnceUsed: asked.IsHeld(Actions.ItemCancel));
        }
        else if (!(ChosenItem(asked, situation) is { } item && hand.Toggle(item)) && (situation.HeldToCartridge || !hand.HoldToUse(UsedAtOnce(hand, missiles, asked, situation))))
        {
            return false;
        }

        return !(hand.Holds(Abilities.Grapple) && situation.LineIsOut);
    }

    /// <summary>The item chosen by its own intent, the first of them; null where none is.</summary>
    /// <param name="asked">What is asked on the update.</param>
    /// <param name="situation">Samus as she stands, by whether play is held to the cartridge's, which has no such choice.</param>
    private string? ChosenItem(GameInput asked, SamusSituation situation) => situation.HeldToCartridge ? null
        : Actions.ItemChoices.Where(choice => Items.ContainsKey(choice.Item) && asked.WasPressed(choice.Action)).Select(choice => choice.Item).FirstOrDefault();

    /// <summary>The item selected for as long as its use is held: one used at once, or ammunition readied; null where none is.</summary>
    /// <param name="hand">What is selected, by which an item can be taken or not.</param>
    /// <param name="missiles">Which missiles are readied.</param>
    /// <param name="asked">What is asked on the update.</param>
    /// <param name="situation">Samus as she stands: in the ball the Power Bombs are what is readied.</param>
    private string? UsedAtOnce(ItemInHand hand, string missiles, GameInput asked, SamusSituation situation)
    {
        foreach ((string item, HandItemData data) in Items)
        {
            if (data.UsedBy is { } intent && asked.IsHeld(new GameAction(intent)) && hand.CanSelect(item))
                return item;
        }

        string ammunition = situation.Form == Player.Crawling ? Amounts.PowerBombs : missiles;
        return asked.IsHeld(Actions.ReadyAmmunition) && hand.CanSelect(ammunition) ? ammunition : null;
    }

    /// <summary>
    /// Which missiles are readied: the next item is the other kind, one chosen by its own intent is that one, and a kind she has
    /// none of gives way to the other for good, as in Zero Mission.
    /// </summary>
    /// <param name="hand">What is selected, by which an item can be taken or not.</param>
    /// <param name="missiles">Which were.</param>
    /// <param name="asked">What is asked on the update.</param>
    /// <param name="situation">Samus as she stands.</param>
    private string ReadiedAfter(ItemInHand hand, string missiles, GameInput asked, SamusSituation situation)
    {
        if (ChosenItem(asked, situation) is Amounts.Missiles or Amounts.SuperMissiles)
            missiles = ChosenItem(asked, situation)!;
        string other = missiles == Amounts.Missiles ? Amounts.SuperMissiles : Amounts.Missiles;
        return (asked.WasPressed(Actions.ItemSelect) || !hand.CanSelect(missiles)) && hand.CanSelect(other) ? other : missiles;
    }

    /// <summary>
    /// Whether the next item, pressed with the beam held fully charged under a scheme that readies ammunition, asks for the
    /// special attack of the one beam she carries: no choice of such a scheme's selects the Power Bombs as she stands. Not
    /// where she has no such attack, or no Power Bomb.
    /// </summary>
    /// <param name="hand">What is selected: with an item that has a shot of its own the beam is not what is held.</param>
    /// <param name="asked">What is asked on the update.</param>
    /// <param name="situation">Samus as she stands, by her charge and her beams.</param>
    private bool AsksSpecialAttack(ItemInHand hand, GameInput asked, SamusSituation situation) =>
        asked.WasPressed(Actions.ItemSelect) && (asked.IsHeld(GameAction.Attack) || asked.IsHeld(Actions.UseInHand)) && situation.Form != Player.Crawling && ShotOf(hand.Selected, situation.Form) == GameAction.Attack
        && situation.State is not (SpinJumpingState or WallJumpingState) && situation is { ChargedForSpecialAttack: true, HasSpecialAttack: true } && hand.CanSelect(Amounts.PowerBombs);

    /// <summary>
    /// The intent the shot is with <paramref name="item"/> selected: the one that uses it, where it has a shot of its own in
    /// <paramref name="form"/>, and otherwise the plain shot. The X-ray scope is looked through and not fired: with it the
    /// shot is the beam's.
    /// </summary>
    /// <param name="item">The item, by name; empty for the beam alone.</param>
    /// <param name="form">Her form: in the ball, bombs are laid.</param>
    public GameAction ShotOf(string item, string form)
    {
        if (!Items.TryGetValue(item, out HandItemData? data) || data.UsedBy is not { } intent)
            return GameAction.Attack;
        return (form == Player.Crawling ? data.FiresInBall : data.Fires) is null ? GameAction.Attack : new GameAction(intent);
    }

    /// <inheritdoc/>
    public void RefusedItems()
    {
        if (_before is not { } before)
            return;
        (_hand, _missiles, _before) = (before.Hand, before.Missiles, null);
    }

    /// <inheritdoc/>
    public void Fired(string weapon)
    {
        if (_hand is { PutAwayOnceUsed: true } && weapon != Arsenal.Beam)
            _hand.PutAway();
    }

    /// <inheritdoc/>
    public void RanOut(string amount)
    {
        if (_hand?.Selected == amount)
            _hand.PutAway();
    }

    /// <inheritdoc/>
    public void DrainedOfLast(string amount)
    {
        RanOut(amount);
        if (_hand is not null)
            _hand.PutAwayOnceUsed = false;
    }

    /// <inheritdoc/>
    public void SettledForDeath() => _hand?.PutAway();
}
