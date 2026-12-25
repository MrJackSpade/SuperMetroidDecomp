using Engine.Input;
using Game.Data;

namespace Game.Schemes;

/// <summary>
/// What the player asks for all at once, by which the scheme settles what a code of things held together comes to (#5683): the
/// crystal flash's four, the golden Torizo's, and shaking free. It is what is asked and not what Samus is told, so a command
/// more, or one shot in place of another, breaks no code. It is the control schemes', as the update last settled had it.
/// </summary>
public sealed class HeldTogether
{
    /// <summary>The four a crystal flash is asked with: both diagonals, down and the shot.</summary>
    private static readonly HashSet<GameAction> CrystalFlash = [Actions.AngleUp, Actions.AngleDown, GameAction.Down, GameAction.Attack];

    /// <summary>The four that ask the golden Torizo for its gifts: the jump, the run, the shot and the item cancel.</summary>
    private static readonly HashSet<GameAction> GoldenTorizo = [GameAction.Jump, Actions.Run, GameAction.Attack, Actions.ItemCancel];

    /// <summary>What was held in the update last settled.</summary>
    private HashSet<GameAction> _held = [];

    /// <summary>Whether exactly a crystal flash's four are held.</summary>
    public bool AsksCrystalFlash => _held.SetEquals(CrystalFlash);

    /// <summary>Whether exactly the golden Torizo's four are held.</summary>
    public bool AsksGoldenTorizo => _held.SetEquals(GoldenTorizo);

    /// <summary>Nothing is held, as with a Samus who has not been played yet.</summary>
    public void LetGo() => _held = [];

    /// <summary>
    /// Takes what <paramref name="asked"/> holds as what is held together. Any shot counts as the shot, whatever it would fire, and
    /// the ammunition had out for one is part of asking for it; aiming up counts as the two diagonals. Looking through the scope is in
    /// no code, and CLASSIC's dash gives the run beside it; nor is the jump off a wall, which a touch screen's jump gives beside the jump. The menus' own are left out: a button that gives one gives play's beside it.
    /// </summary>
    /// <param name="asked">What the player asks for in the update being settled.</param>
    /// <param name="shots">Which intents are a shot.</param>
    /// <param name="usesScope">Whether what is armed is the X-ray scope, which using what is armed then looks through.</param>
    public void Take(GameInput asked, Shots shots, bool usesScope)
    {
        ArgumentNullException.ThrowIfNull(asked);
        _held = [];
        foreach (GameAction action in asked.Held.Where(action => !action.IsOfMenus && action != Actions.ReadyAmmunition))
        {
            if (action == Actions.UseXray || action == Actions.WallJump || (action == Actions.UseInHand && usesScope))
                continue;
            if (action == Actions.UseInHand || shots.Has(action))
                _held.Add(GameAction.Attack);
            else if (action == Actions.AimUp)
                _held.UnionWith([Actions.AngleUp, Actions.AngleDown]);
            else
                _held.Add(action);
        }
    }

    /// <summary>A struggle against something that holds on to Samus, begun by what is held now.</summary>
    public Struggle Begin() => new(this);

    /// <summary>
    /// A struggle against something that has hold of Samus, or may come to have: a shake is each change of what is held together
    /// from what it was when the last was counted. Each thing that clings keeps one of its own.
    /// </summary>
    /// <remarks>
    /// It is no command to shake off, given on each update what is held changes: the original compares with what was held as the
    /// thing came into the room, or as the last shake was counted, and so what was changed long before it took hold counts as its
    /// first shake. Only what clings knows when that was.
    /// </remarks>
    /// <param name="together">What is held together, which it watches.</param>
    public sealed class Struggle(HeldTogether together)
    {
        /// <summary>What was held when the last shake was counted, or as the struggle was begun.</summary>
        private HashSet<GameAction> _seen = together._held;

        /// <summary>Whether what is held has changed since the last shake was counted; one that has is counted.</summary>
        public bool Shakes()
        {
            if (together._held.SetEquals(_seen))
                return false;
            _seen = together._held;
            return true;
        }
    }
}
