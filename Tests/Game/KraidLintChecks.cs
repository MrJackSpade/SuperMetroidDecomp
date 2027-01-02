using Engine.Collision;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Enemies;

namespace Game.Tests;

/// <summary>Checks of the spikes of Kraid's belly.</summary>
public sealed class KraidLintChecks
{
    /// <summary>
    /// The point of a spike shoves Samus further than one move of hers may go: as she jumps at the wall above the door,
    /// the shove part of her own move across, she is left against the wall's face and not inside it.
    /// </summary>
    [Check]
    public void ASpikesPointLeavesSamusJumpingAtAWallOutOfIt() =>
        StruckAtTheLeftWall(335, GameAction.Jump, GameAction.Left);

    /// <summary>Has a spike's point meet Samus against the left wall of Kraid's room, and looks where that leaves her.</summary>
    /// <param name="top">How high the top of her body comes before she is struck, in the room's pixels; 374 as she stands.</param>
    /// <param name="held">What she holds from the ledge by the door on, and as she is struck.</param>
    private static void StruckAtTheLeftWall(int top, params GameAction[] held)
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/brinstar/kraid.room", "ToKraidEyeDoor");

        // A spike finds its Kraid, and takes its height from him, on its first turn; it is put beside her after that.
        var spike = (KraidLint)play.PlaceEnemy("bosses/kraid_lint.json", new PixelPosition(Pixels.FromWhole(400), Pixels.FromWhole(200)));
        play.Samus.Position = new PixelPosition(Pixels.FromWhole(37), Pixels.FromWhole(395));
        play.Run(4);
        play.Until(_ => play.Samus.BodyRect.Top <= top, held);
        int wall = play.Samus.BodyRect.Left, energy = play.Samus.Inventory.Amount(Amounts.Energy);
        spike.Position = new PixelPosition(Pixels.FromWhole(play.Samus.BodyRect.Right - 2 - spike.Values.PointX), Pixels.FromWhole(play.Samus.BodyRect.Top + 8));
        play.Step(held);

        Expect.True(play.Samus.Inventory.Amount(Amounts.Energy) < energy, "she is struck");
        Expect.False(room.Terrain.IsSolidIn(play.Samus.BodyRect, SlopeTreatment.Ignore), $"she is left in the wall, at {play.Samus.BodyRect}");
        Expect.Equal(wall, play.Samus.BodyRect.Left, "her left side");
    }
}
