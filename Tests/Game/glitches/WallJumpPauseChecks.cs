using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Enemies;

namespace Game.Tests.Glitches;

/// <summary>Play resuming after a pause in a wall jump, which the cartridge turns into its spin ($91:E894).</summary>
public sealed class WallJumpPauseChecks
{
    /// <summary>The most updates any one step of a check may take before it is taken to have failed.</summary>
    private const int Most = 200;

    /// <summary>
    /// Play resuming in a wall jump's launch with the screw attack on skips it into the screw attack's spin ($91:E894):
    /// on her first update after the pause she glows, and her spin strikes an enemy she meets ($90:A734). Its first
    /// picture is held for what the launch's picture had left, as the cartridge sets only her picture.
    /// </summary>
    [Check]
    public void UnpausingInAWallJumpsLaunchSpinsHerAtOnce()
    {
        (string look, List<string> shown, bool struck, int held, int left) = UnpauseInAWallJump("unpause_wall_jump", Equipment.ScrewAttack);
        Expect.Equal("wall_jump_screw", look, "her look after the pause");
        Expect.True(shown[0].StartsWith("screw_attack_", StringComparison.Ordinal), $"she glows on her first update after the pause: {string.Join(" ", shown)}");
        Expect.True(struck, "her spin strikes the enemy");
        Expect.Equal(left, held, "updates her spin's first picture is held: the launch picture's left");
    }

    /// <summary>
    /// Play resuming in a wall jump's launch without the screw attack skips it into the plain spin, even with the space
    /// jump on ($91:E894, picture 3).
    /// </summary>
    [Check]
    public void UnpausingInAWallJumpsLaunchWithoutTheScrewAttackSpinsHerPlainly()
    {
        (string look, _, _, _, _) = UnpauseInAWallJump("unpause_wall_jump_plain", Equipment.SpaceJump, enemy: false);
        Expect.Equal("wall_jump_spinning", look, "her look after the pause");
    }

    /// <summary>
    /// Play resuming in a space jump's spin out of a wall jump turns it plain, as the cartridge sets the plain spin's
    /// picture on every resume in a wall jump without the screw attack ($91:E894).
    /// </summary>
    [Check]
    public void UnpausingInAWallJumpsSpaceJumpSpinTurnsItPlain()
    {
        (string look, _, _, _, _) = UnpauseInAWallJump("unpause_wall_jump_space", Equipment.SpaceJump, launchOver: true, enemy: false);
        Expect.Equal("wall_jump_spinning", look, "her look after the pause");
    }

    /// <summary>
    /// Has her wall jump from a spin at full boost with <paramref name="equipment"/> and <paramref name="more"/>,
    /// holding <paramref name="held"/>, an enemy on her unless not <paramref name="enemy"/>, then pause in its launch, or once its spin shows with
    /// <paramref name="launchOver"/>, and play on two updates: her wall jump's look and her colourings after the
    /// pause, whether she struck the enemy, the updates her first picture after the pause was held and those the one
    /// before it had left.
    /// </summary>
    /// <param name="name">The room's name, which its layout's file has.</param>
    /// <param name="equipment">What she has beside the speed booster.</param>
    /// <param name="more">A second such piece of equipment; null for none.</param>
    /// <param name="held">An action held all the while, beside the way and the jump; null for none.</param>
    /// <param name="launchOver">Whether she pauses only once the wall jump's launch is over.</param>
    /// <param name="enemy">Whether an enemy is put on her, to be struck by her body.</param>
    private static (string Look, List<string> Shown, bool Struck, int Held, int Left) UnpauseInAWallJump(string name, string equipment, string? more = null, GameAction? held = null, bool launchOver = false, bool enemy = true)
    {
        (GlitchPlay play, _) = BoostRuns.SpinToAWall(mod: null, name, 48, equipment, more, held);
        using (play)
        {
            Samus samus = play.Samus;
            SamusVisual visual = samus.GetNode<SamusVisual>("Visual");
            GameAction[] actions = held is { } action ? [GameAction.Left, GameAction.Jump, action] : [GameAction.Left, GameAction.Jump];
            play.Step(actions);
            Expect.True(samus.State is WallJumpingState && samus.WallJumpLook == "wall_jumping", $"she wall jumps, still launching: {samus.State.GetType().Name}");
            for (int update = 0; launchOver && samus.WallJumpLook == "wall_jumping"; update++)
            {
                Expect.True(update < Most && samus.State is WallJumpingState, $"her launch ends in the wall jump: {samus.State.GetType().Name}");
                play.Step(actions);
            }

            TimelineStep before = visual.Shown!;
            int shownFor = 1;
            Enemy? target = null;
            int health = 0;
            if (enemy)
            {
                target = Godot.ResourceLoader.Load<Godot.PackedScene>("res://game/enemies/crawler/crawler.tscn").Instantiate<Enemy>();
                target.Set("DataFile", "enemies/zoomer.json");
                target.Position = samus.Position;
                Expect.True(play.Room.Spawn(target), "the enemy placed");
                target.HoldOff(100_000);
                health = target.Health.Current;
            }

            samus.ReconcileAfterPause();
            var shown = new List<string>();
            string look = "";
            int firstHeld = 0;
            TimelineStep? first = null;
            for (int update = 0; update < 2 || (first is not null && ReferenceEquals(visual.Shown, first) && update < Most); update++)
            {
                if (update < 2 && target is not null)
                    target.Position = samus.Position;
                play.Step(actions);
                Expect.True(samus.State is WallJumpingState, $"she is still wall jumping {update + 1} updates after the pause, in {samus.State.GetType().Name}");
                if (update == 0)
                    (look, first) = (samus.WallJumpLook ?? "", visual.Shown);
                if (ReferenceEquals(visual.Shown, first))
                    firstHeld++;
                if (update < 2)
                    shown.Add(samus.Colours.Suit);
            }

            bool struck = target is not null && (play.Room.IsLeaving(target) || !play.Room.Enemies.Contains(target) || target.Health.Current < health);
            return (look, shown, struck, firstHeld, before.Updates - shownFor);
        }
    }
}
