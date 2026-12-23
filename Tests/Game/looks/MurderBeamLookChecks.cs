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
/// nothing else of a gone shot is; and Pixel Effects' look of it (<c>looks/murder_beam</c>), drawn to the game's own values while
/// its shot is there.
/// </summary>
public sealed class MurderBeamLookChecks
{
    /// <summary>The beams she has on at once for a charged shot to be the Murder Beam's.</summary>
    private static readonly string[] AllBeams = [Game.Data.Equipment.IceBeam, Game.Data.Equipment.WaveBeam, Game.Data.Equipment.Spazer, Game.Data.Equipment.PlasmaBeam];

    /// <summary>With no mod the charged shot's look is made with its two parts, the copy of the screen and the void drawn from it.</summary>
    [Check]
    public void WithNoModTheChargedShotsVoidIsMadeWithIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        (_, MurderBeamLook? look) = BeamShooting.Fire<MurderBeamLook>(play, charged: true, AllBeams);
        Expect.True(look is not null, "the Murder Beam's charged shot is fired, with its look");
        Expect.Equal("ReadScreen Void", string.Join(" ", look!.GetChildren().Select(child => child.Name.ToString())));
    }

    /// <summary>With a mod's empty <c>load_murder_beam</c> the shot is fired and its look is left with neither part.</summary>
    [Check]
    public void AModsLoadMurderBeamKeepsTheGamesVoidFromBeingMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_murder_beam = function(self, shot) end }"));
        (_, MurderBeamLook? look) = BeamShooting.Fire<MurderBeamLook>(play, charged: true, AllBeams);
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
        (_, MurderBeamLook? look) = BeamShooting.Fire<MurderBeamLook>(play, charged: true, AllBeams);
        Expect.Equal("ReadScreen Void", string.Join(" ", look!.GetChildren().Select(child => child.Name.ToString())));
    }

    /// <summary>An error raised by a mod's <c>load_murder_beam</c> stops play as the shot is fired, the failure screen showing its message.</summary>
    [Check]
    public void AFailureOfAModsLoadMurderBeamStopsPlayAtTheFailureScreen()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_murder_beam = function(self, shot) error('the look broke') end }"));
        string told = BeamShooting.FailureAsFired(play, charged: true, AllBeams);
        Expect.True(told.Contains("the look broke", StringComparison.Ordinal), $"play stops at the look's failure, and the failure screen is told \"{told}\"");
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
        (Room room, MurderBeamLook? look) = BeamShooting.Fire<MurderBeamLook>(play, charged: true, AllBeams);
        var shot = look!.GetParent<Engine.Actors.Projectile>();
        LookPen asked = (LookPen)room.FindChild("asked", recursive: true, owned: false)!;
        play.Session.DrawLooks();
        Expect.Equal(1, Drawn(asked));
        for (int frame = 0; frame < Lasting; frame++)
        {
            Step(play);
            Expect.Equal(1, Drawn(asked));
        }

        // The shot, still where it struck for as long as the room lasts, is taken out of the room, as a thing of the room leaves.
        room.Remove(shot);
        Step(play);
        Expect.False(GodotObject.IsInstanceValid(shot), "the shot is gone");
        Expect.Equal(2, Drawn(asked));
        Step(play);
        Expect.Equal(2, Drawn(asked));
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
        (Room room, MurderBeamLook? look) = BeamShooting.Fire<MurderBeamLook>(play, charged: true, AllBeams);
        var shot = look!.GetParent<Engine.Actors.Projectile>();
        Step(play);
        room.Remove(shot);
        play.Session.Step(Engine.Input.GameInput.None);
        play.Session.DrawLooks();
        var failed = play.Session.Mode as Game.Menus.ModFailureMode ?? throw new CheckFailedException($"play stops, and {play.Session.Mode.GetType().Name} is in control");
        string told = BeamShooting.Told(failed);
        Expect.True(told.Contains("The seen_shot is gone", StringComparison.Ordinal), told);
    }

    /// <summary>
    /// With Pixel Effects on, the game's void is not made and the mod's is drawn in the same places over 20 frames as the game's
    /// was with no mod, with the same reach of 22 pixels and the same seed; once the shot is gone it is drawn no more.
    /// </summary>
    [Check]
    public void PixelEffectsDrawsTheVoidInTheGamesPlaceToTheGamesOwnValuesWhileItsShotIsThere()
    {
        // The game's own, with no mod on: where its void stands as each update is drawn, and the number it starts from.
        var wanted = new List<Vector2>();
        float seed;
        using (var off = new ModPlaying(ModPlaying.NewGame, static _ => { }))
        {
            (_, MurderBeamLook? own) = BeamShooting.Fire<MurderBeamLook>(off, charged: true, AllBeams);
            var area = own!.GetNode<Node2D>("Void");
            seed = (float)((ShaderMaterial)area.Material).GetShaderParameter("seed");
            Expect.Equal(22f, (float)((ShaderMaterial)area.Material).GetShaderParameter("reach"));
            for (int frame = 0; frame < Lasting; frame++)
            {
                off.Session.DrawLooks();
                wanted.Add(own.GlobalPosition);
                Step(off);
            }
        }

        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        (Room room, MurderBeamLook? look) = BeamShooting.Fire<MurderBeamLook>(play, charged: true, AllBeams);
        Expect.Equal(0, look!.GetChildCount());
        Node2D mine = (Node2D)(room.FindChild("looks_murder_beam_look_json", recursive: true, owned: false) ?? throw new CheckFailedException("Pixel Effects' look of the beam is shown"));
        LookPen pen = mine.GetNode<LookPen>("void");
        Expect.Equal(RoomDepth.Overlay, pen.ZIndex);
        Expect.True(mine.GetNodeOrNull<BackBufferCopy>("voidBeneath") is { ZIndex: RoomDepth.Overlay }, "the picture beneath is copied for it");
        Expect.Equal(22f, (float)((ShaderMaterial)pen.Material).GetShaderParameter("reach"));
        Expect.Equal(seed, (float)((ShaderMaterial)pen.Material).GetShaderParameter("seed"));
        var fired = look.GetParent<Engine.Actors.Projectile>();
        for (int frame = 0; frame < Lasting; frame++)
        {
            play.Session.DrawLooks();
            Vector2 at = wanted[frame];
            Expect.Equal(1, Drawn(pen));
            Node2D part = pen.GetNode<Node2D>("Part0");
            Expect.Equal(at, (Vector2)part.GetInstanceShaderParameter("centre"));
            Expect.Equal(new Rect2(at - new Vector2(22, 22), new Vector2(44, 44)), Rect(pen));
            Step(play);
        }

        // Taken out of the room, the shot is gone, and its void is drawn no more.
        room.Remove(fired);
        Step(play);
        Expect.False(GodotObject.IsInstanceValid(fired), "the shot is gone");
        Expect.Equal(0, Drawn(pen));
    }

    /// <summary>Plays an update with nothing held, and draws a frame of the looks.</summary>
    /// <param name="play">The game being played; the check fails where a look stops it.</param>
    private static void Step(ModPlaying play)
    {
        play.Session.Step(Engine.Input.GameInput.None);
        play.Session.DrawLooks();
        Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
    }

    /// <summary>The pen's own private list of what has been drawn with it this frame.</summary>
    /// <param name="pen">The pen, after the frame has been drawn.</param>
    private static System.Collections.IList DrawnOf(LookPen pen) =>
        (System.Collections.IList)typeof(LookPen).GetField("_drawn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(pen)!;

    /// <summary>How many things <paramref name="pen"/> has had drawn with it this frame.</summary>
    /// <param name="pen">The pen, after the frame has been drawn.</param>
    private static int Drawn(LookPen pen) => DrawnOf(pen).Count;

    /// <summary>The rectangle the one thing drawn with <paramref name="pen"/> this frame covers.</summary>
    /// <param name="pen">A pen that has drawn at least one rectangle; the first is answered, in the room's pixels.</param>
    private static Rect2 Rect(LookPen pen)
    {
        object drawn = DrawnOf(pen)[0]!;
        return (Rect2)drawn.GetType().GetProperty("Rect")!.GetValue(drawn)!;
    }
}
