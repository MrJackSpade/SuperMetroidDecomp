using Engine.Input;
using Engine.Tests;
using Engine.World;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The bubbles that rise where Samus steps under water, each burst a thing only looked at the game makes in play through the
/// room's looks (#5311): made as before with no mod on, never made where a mod's look takes their place by
/// <c>load_step_bubbles</c>, and made where its function calls <c>draw_base()</c>.
/// </summary>
public sealed class StepBubblesLookChecks
{
    /// <summary>A room whose floor below its door lies under water.</summary>
    private const string Room = "rooms/brinstar/skree_boost.room";

    /// <summary>The door of <see cref="Room"/> Samus comes in by, on a ledge above the water.</summary>
    private const string Entry = "ToRedTower";

    /// <summary>The updates she runs right for, off the ledge and along the floor under the water.</summary>
    private const int Running = 240;

    /// <summary>With no mod, running under water makes at least one burst of the game's bubbles in the room.</summary>
    [Check]
    public void WithNoModBubblesRiseWhereSheStepsUnderWater()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Expect.True(BurstsWhileRunning(play) > 0, "bursts of bubbles rise where she steps");
    }

    /// <summary>With a mod's empty <c>load_step_bubbles</c>, the same run makes none.</summary>
    [Check]
    public void AModsLoadStepBubblesKeepsEveryBurstFromBeingMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_step_bubbles = function(self, toe) end }"));
        Expect.Equal(0, BurstsWhileRunning(play));
    }

    /// <summary>
    /// A mod's <c>load_step_bubbles</c> is handed a toe within a few pixels of the foot of her body, and calling <c>draw_base()</c>
    /// has the game's bursts made.
    /// </summary>
    [Check]
    public void AModsLoadStepBubblesThatCallsDrawBaseHasEachBurstMadeHandedHerToe()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            return { load_step_bubbles = function(self, toe)
                -- Her toe is at the foot of her body, where she runs.
                local x, y = toe:position()
                local body = self:room():player():body()
                if x < body.x - 8 or x > body.x + body.width + 8 or y < body.y + body.height - 8 or y > body.y + body.height + 2 then
                    error("the toe " .. x .. " " .. y .. " is not at her feet")
                end
                self:draw_base()
            end }
            """));
        Expect.True(BurstsWhileRunning(play) > 0, "the game's bursts are made, the next one down");
    }

    /// <summary>How many bursts of bubbles are made in the room as she runs right from its door for <see cref="Running"/> updates.</summary>
    /// <param name="play">A game just begun; the check fails where a look stops it.</param>
    private static int BurstsWhileRunning(ModPlaying play)
    {
        Room room = play.Enter(Room, Entry);
        int before = room.GetChildren().OfType<CpuParticles2D>().Count();
        for (int update = 0; update < Running; update++)
        {
            play.Session.Step(new GameInput([GameAction.Right], update == 0 ? [GameAction.Right] : []));
            Expect.True(play.Session.Mode is not Game.Menus.IModFailureScreen, "play does not stop at a failure of the look");
        }

        return room.GetChildren().OfType<CpuParticles2D>().Count() - before;
    }
}
