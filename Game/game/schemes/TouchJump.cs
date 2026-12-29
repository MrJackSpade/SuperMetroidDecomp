using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Game.Data;
using Game.Settings;
using Godot;
using Engine.Shared;

namespace Game.Schemes;

/// <summary>
/// The jump of a touch screen: a jump, and toward a wall within reach that she spins at, a jump off it, turned from it, with no
/// press of the way away first (#4853), which is too hard on a touch screen. Not while play is held to the cartridge's.
/// </summary>
internal static class TouchJump
{
    /// <summary>Answers what a touch scheme's jump asks for.</summary>
    /// <param name="jump">What the jump's control is doing.</param>
    /// <param name="situation">Samus as she stands.</param>
    /// <param name="intents">What the player wants, which it is written into.</param>
    public static void Give(InputState jump, SchemeSituation situation, SchemeIntents intents)
    {
        intents.Give(GameAction.Jump, jump);
        if (SamusSituation.Of(situation) is { SpinsTowardWall: true, HeldToCartridge: false })
            intents.Give(Actions.WallJump, jump);
    }
}
