using Engine.Core;
using Engine.World;

namespace Game.Compatibility;

/// <summary>
/// Draws a random number as every update of play opens and uses none of them, as the cartridge did every frame
/// before Samus, the enemies and the room acted. Much of this game reads the number last drawn without drawing one
/// itself, and so sees a fresh number each update only because of this. Lava and acid also stir the number each time
/// they move, in view or out of it, before the update's number is drawn: the two halves of the number change places.
/// The first move of a room's liquid after the room is set up only begins its motion and is told to no one, so it
/// stirs nothing, as the cartridge's first pass does not.
/// </summary>
public sealed class FrameRandom : IUpdateOpener, ILiquidWatcher
{
    /// <summary>The liquids whose move stirs the number, by their types' names.</summary>
    private static readonly string[] Stirring = [Game.Data.Liquids.Lava, Game.Data.Liquids.Acid];

    /// <summary>The sequence of random numbers <paramref name="session"/> draws from, whose number the liquids stir.</summary>
    /// <param name="session">The session being played.</param>
    /// <exception cref="InvalidOperationException">The session draws from a sequence that is not the cartridge's.</exception>
    private static CartridgeRandom SequenceOf(GameSession session) => session.Random.Sequence as CartridgeRandom
        ?? throw new InvalidOperationException("The session's random numbers are not the cartridge's sequence, which is the one lava and acid stir.");

    /// <inheritdoc/>
    public void LiquidMoved(GameSession session, Liquid liquid)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(liquid);
        if (Array.IndexOf(Stirring, liquid.Type.Name) >= 0)
            SequenceOf(session).SwapHalves();
    }

    /// <inheritdoc/>
    public void OpenUpdate(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        session.Random.Next();
    }

    /// <summary>The update's number is drawn as it opens; nothing is left for after the room.</summary>
    /// <param name="session">The session being played, not used.</param>
    public void Step(GameSession session)
    {
    }
}
