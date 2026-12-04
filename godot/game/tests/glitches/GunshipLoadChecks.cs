using Engine.Shared;
using Engine.Tests;
using Game.Objects;

namespace Game.Tests.Glitches;

/// <summary>Checks of play begun again from a game saved in the gunship.</summary>
public sealed class GunshipLoadChecks
{
    /// <summary>
    /// A game saved in the gunship begins again with Samus on the ship, where the cartridge's load station for it puts
    /// her (1152,1088) and the view (1024,1024) (Classic's LoadStationPlacementDefinitions), and she stays standing there,
    /// not inside its hull (#3929). Play is entered as a load enters it: through the entry point the ship saves at, with
    /// Samus appearing there facing out (<see cref="Samus.Appear"/>, as a load's arrival has her appear).
    /// </summary>
    [Check]
    public void AGameSavedInTheGunshipBeginsAgainOnTheShip()
    {
        using var play = new GlitchPlay("res://game/rooms/crateria/landing_site.tscn", PixelPosition.FromWhole(1152, 900), Facing.Right);
        Gunship ship = play.Room.GetNode<Gunship>("Gunship");
        play.RestartThrough(ship.SavesAt, Facing.Right);
        Samus samus = play.Samus;
        samus.Appear();
        Expect.Equal("1152,1088", $"{samus.Position.X.Whole},{samus.Position.Y.Whole}", "where she begins");
        Expect.Equal("1024,1024", $"{play.Session.Camera.Left},{play.Session.Camera.Top}", "where the view begins");

        for (int update = 0; update < 30; update++)
            play.Step();
        Expect.Equal(1088, samus.Position.Y.Whole, "she stays on the ship, not falling into it");
        Expect.True(samus.IsOnGround, "she stands on the ship");
    }
}
