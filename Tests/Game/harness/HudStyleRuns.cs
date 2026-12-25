using Engine.Actors;
using Engine.Configuration;
using Engine.Input;
using Engine.Shared;
using Game.Settings;

namespace Game.Tests;

/// <summary>Play with the HUD in one style or another, for the checks of the game's own and of a mod's.</summary>
public static class HudStyleRuns
{
    /// <summary>
    /// Plays 600 updates in Big Pink, Samus running, jumping, hit once and an escape begun, and gives how play went: the game's
    /// random number, where she is and her energy, an update a line.
    /// </summary>
    /// <param name="style">The HUD's style: one of the game's own, <see cref="MadeHud"/>'s, or that of one of <paramref name="mods"/>.</param>
    /// <param name="mods">The project's mods played with; none for the game alone.</param>
    public static string Played(string style, params ProjectMod[] mods)
    {
        using var play = new GlitchPlay("rooms/brinstar/big_pink.room", PixelPosition.FromWhole(400, 1100), Facing.Right, projectMods: mods, tasSync: false,
            configured: settings => new PlayerChoices(settings).HudStyle = style);
        if (style == MadeHud.Style)
            play.InstallMade(MadeHud.Files());
        play.Samus.Inventory.SetCapacity(Inventory.Energy, 399);
        play.Samus.Inventory.Restore(Inventory.Energy, 300);
        var told = new System.Text.StringBuilder();
        for (int update = 0; update < 600; update++)
        {
            if (update == 200)
                play.Session.Service<Escape>().Begin(18000);
            if (update == 260)
                play.Samus.TakeHit(new Hit(60, HitSide.Enemies, new HitKind("contact")), play.Samus.GetChildren().OfType<Engine.Collision.Collider>().First());
            GameAction going = update / 150 % 2 == 0 ? GameAction.Right : GameAction.Left;
            if (update % 60 is >= 20 and < 40)
                play.Step(going, GameAction.Jump);
            else
                play.Step(going);
            told.Append(play.Session.Random.Last).Append(' ').Append(play.Samus.Position).Append(' ').Append(play.Samus.Inventory.Amount(Inventory.Energy)).Append('\n');
        }

        return told.ToString();
    }
}
