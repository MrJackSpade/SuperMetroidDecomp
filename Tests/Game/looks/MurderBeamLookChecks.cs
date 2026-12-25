using Engine.Content;
using Engine.Looks;
using Engine.Tests;
using Engine.World;
using Game.Effects;
using Game.Tests.Glitches;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The look of the Murder Beam's charged shot, a thing only looked at the game makes in play through the room's looks (#5311):
/// made with its shot with no mod on, never made where a mod's look takes its place by <c>load_murder_beam</c>, and made
/// where its function calls <c>draw_base()</c>; a look that keeps its shot asking whether it is gone, which is answered when
/// nothing else of a gone shot is.
/// </summary>
public sealed class MurderBeamLookChecks
{
    /// <summary>With no mod the charged shot's look is made with its two parts, the copy of the screen and the void drawn from it.</summary>
    [Check]
    public void WithNoModTheChargedShotsVoidIsMadeWithIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        (_, MurderBeamLook? look) = BeamShooting.Fire<MurderBeamLook>(play, charged: true, BeamShooting.MurderBeam);
        Expect.True(look is not null, "the Murder Beam's charged shot is fired, with its look");
        Expect.Equal("ReadScreen Void", string.Join(" ", look!.GetChildren().Select(child => child.Name.ToString())));
    }

    /// <summary>With a mod's empty <c>load_murder_beam</c> the shot is fired and its look is left with neither part.</summary>
    [Check]
    public void AModsLoadMurderBeamKeepsTheGamesVoidFromBeingMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_murder_beam = function(self, shot) end }"));
        (_, MurderBeamLook? look) = BeamShooting.Fire<MurderBeamLook>(play, charged: true, BeamShooting.MurderBeam);
        Expect.True(look is not null, "the shot is fired as ever");
        Expect.Equal(0, look!.GetChildCount());
    }

    /// <summary>A mod's <c>load_murder_beam</c> is handed a shot with a place, and calling <c>draw_base()</c> has both parts made.</summary>
    [Check]
    public void AModsLoadMurderBeamThatCallsDrawBaseHasTheGamesVoidMadeHandedTheShot()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            return { load_murder_beam = function(self, shot)
                if shot:position() == nil then error("the shot has no place") end
                self:draw_base()
            end }
            """));
        (_, MurderBeamLook? look) = BeamShooting.Fire<MurderBeamLook>(play, charged: true, BeamShooting.MurderBeam);
        Expect.Equal("ReadScreen Void", string.Join(" ", look!.GetChildren().Select(child => child.Name.ToString())));
    }

    /// <summary>An error raised by a mod's <c>load_murder_beam</c> stops play as the shot is fired, the failure screen showing its message.</summary>
    [Check]
    public void AFailureOfAModsLoadMurderBeamStopsPlayAtTheFailureScreen()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_murder_beam = function(self, shot) error('the look broke') end }"));
        ModFailure failure = BeamShooting.FailureAsFired(play, charged: true, BeamShooting.MurderBeam);
        Expect.True(failure.Problem?.Contains("the look broke", StringComparison.Ordinal) == true, $"the failure screen is told {failure}");
    }

    /// <summary>A look that keeps its shot and draws a rectangle with its pen each frame while the shot is there, and two once it is gone.</summary>
    private const string Asking = """
        return {
            load_murder_beam = function(self, shot) self.shot = shot end,
            draw = function(self)
                if self.shot == nil then return end
                local pen = self:pen("asked")
                pen:rect(0, 0, 1, 1)
                if self.shot:gone() then pen:rect(0, 0, 1, 1) end
            end,
        }
        """;

    /// <summary>
    /// How many updates a check watches the shot for: it is still where it struck, met by no terrain and gone by no view, for as
    /// long as the room lasts, so a check takes it out of the room to see it go.
    /// </summary>
    private const int Lasting = 20;

    /// <summary>The data file of the looks that keep their shot: a look of rooms with one pen, <c>asked</c>, drawn over everything in the room.</summary>
    private const string AskingData = """{ "of": "rooms", "pens": { "asked": { "depth": "overlay" } }, "code": "looks/probe/look.luau" }""";

    /// <summary>
    /// A look that asks the shot it kept whether it is gone is told no on every frame while the shot is in the room, and yes
    /// from the frame after it is taken out.
    /// </summary>
    [Check]
    public void ALookThatKeepsItsShotIsAnsweredThatItIsNotGoneWhileItIsThereAndThatItIsOnceItIsGone()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, Asking, AskingData));
        (Room room, MurderBeamLook? look) = BeamShooting.Fire<MurderBeamLook>(play, charged: true, BeamShooting.MurderBeam);
        var shot = look!.GetParent<Engine.Actors.Projectile>();
        LookPen asked = (LookPen)room.FindChild("asked", recursive: true, owned: false)!;
        play.Session.DrawLooks();
        Expect.Equal(1, asked.Drawn().Count);
        for (int frame = 0; frame < Lasting; frame++)
        {
            play.Frames(1);
            Expect.Equal(1, asked.Drawn().Count);
        }

        // The shot, still where it struck for as long as the room lasts, is taken out of the room, as a thing of the room leaves.
        room.Remove(shot);
        play.Frames(1);
        Expect.False(GodotObject.IsInstanceValid(shot), "the shot is gone");
        Expect.Equal(2, asked.Drawn().Count);
        play.Frames(1);
        Expect.Equal(2, asked.Drawn().Count);
    }

    /// <summary>A look that asks a gone shot for its place stops play at the failure screen, which says the shot is gone.</summary>
    [Check]
    public void AskedAnythingElseOfAShotThatIsGonePlayStopsSayingSo()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            return {
                load_murder_beam = function(self, shot) self.shot = shot end,
                draw = function(self)
                    if self.shot ~= nil and self.shot:gone() then self.shot:position() end
                end,
            }
            """, AskingData));
        (Room room, MurderBeamLook? look) = BeamShooting.Fire<MurderBeamLook>(play, charged: true, BeamShooting.MurderBeam);
        var shot = look!.GetParent<Engine.Actors.Projectile>();
        play.Frames(1);
        room.Remove(shot);
        ModFailure failure = play.FailureOf(() => play.Frames(1));
        Expect.True(failure.Problem?.Contains("The seen_shot is gone", StringComparison.Ordinal) == true, $"the failure screen is told {failure}");
    }
}
