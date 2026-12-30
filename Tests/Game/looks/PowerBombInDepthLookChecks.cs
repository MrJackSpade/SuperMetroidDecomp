using Engine.Tests;
using Game.Effects;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// A power bomb's explosion drawn anew (<see cref="PowerBombInDepth"/>), a look of the game's own made through the room's looks
/// as its bomb is launched (#5311): made with no mod on, drawing the picture in toward the bomb over its fuse's last updates;
/// never made where a mod's look takes its place by <c>load_power_bomb_in_depth</c>; made where its function calls
/// <c>draw_base()</c>.
/// </summary>
public sealed class PowerBombInDepthLookChecks
{
    /// <summary>The updates a bomb is waited on for its picture to be drawn in.</summary>
    private const int Waited = 300;

    /// <summary>With no mod a power bomb has its explosion in depth, bending the picture in toward it by its fuse's last twelve updates.</summary>
    [Check]
    public void WithNoModTheBombsExplosionIsMadeAndDrawsThePictureIn()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        PowerBombInDepth? made = Lay(play);
        Expect.True(made is not null, "the game's explosion drawn anew is made for the bomb");
        Expect.True(made!.GetNode<Node2D>("Bend").Visible, "it draws the picture in toward the bomb");
    }

    /// <summary>With a mod's empty <c>load_power_bomb_in_depth</c> the bomb has no explosion in depth.</summary>
    [Check]
    public void AModsLoadPowerBombInDepthKeepsTheGamesFromBeingMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_power_bomb_in_depth = function(self, bomb) end }"));
        Expect.True(Lay(play) is null, "no explosion drawn anew is made for the bomb");
    }

    /// <summary>A mod's <c>load_power_bomb_in_depth</c> is handed a bomb with a place, and calling <c>draw_base()</c> has the game's made.</summary>
    [Check]
    public void AModsLoadPowerBombInDepthThatCallsDrawBaseHasTheGamesMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            return { load_power_bomb_in_depth = function(self, bomb)
                local x, y = bomb:position()
                if x == nil then error("the bomb has no place") end
                self:draw_base()
            end }
            """));
        Expect.True(Lay(play) is not null, "the game's is made, the next one down");
    }

    /// <summary>
    /// Has her lay a power bomb where she stands in the long hall, waits for its fuse's last updates and has a frame drawn,
    /// and answers the bomb's explosion drawn anew; none where none was made for it.
    /// </summary>
    /// <param name="play">A game just begun, with whatever mod the check installs.</param>
    private static PowerBombInDepth? Lay(ModPlaying play)
    {
        play.Enter("rooms/crateria/statues_hallway.room", "ToGreenPiratesShaft");
        Game.Assists.TesterAssists.GrantEquipment(play.Session);
        play.Run(2);
        var samus = (Game.Samus)play.Session.Player;
        PowerBomb bomb = Game.Tests.Glitches.Captures.LayPowerBomb(samus, samus.Position);
        for (int update = 0; update < Waited && bomb.FuseLeft is not (> 0 and <= 12); update++)
        {
            play.Session.Step(Engine.Input.GameInput.None);
            Expect.True(play.Session.Mode is not Game.Menus.IModFailureScreen, "play does not stop at a failure of the look");
        }

        Expect.True(bomb.FuseLeft is > 0 and <= 12, "the bomb's fuse comes to its last updates");
        play.Session.DrawLooks();
        Expect.True(play.Session.Mode is not Game.Menus.IModFailureScreen, "play does not stop at a failure of the look");
        return bomb.GetChildren().OfType<PowerBombInDepth>().SingleOrDefault();
    }
}
