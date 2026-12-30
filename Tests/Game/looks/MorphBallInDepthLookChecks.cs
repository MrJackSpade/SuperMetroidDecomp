using Engine.Actors.Components;
using Engine.Tests;
using Engine.World;
using Engine.World.Objects;
using Game.Effects;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The Morph Ball lying in its room as a 3D model (<see cref="MorphBallInDepth"/>), a look of the game's own its item carries
/// (#5311): made with no mod on as the item is first known to be the Morph Ball, its picture made clear; never made where a
/// mod's look takes its place by <c>load_morph_ball_in_depth</c>, the item's own picture showing; made where its function
/// calls <c>draw_base()</c>.
/// </summary>
public sealed partial class MorphBallInDepthLookChecks
{
    /// <summary>With no mod the Morph Ball's item has its 3D model made and shown, and its picture is clear.</summary>
    [Check]
    public void WithNoModTheModelIsMadeAndThePictureMadeClear()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        (MorphBallInDepth model, ActorVisual picture) = Drawn(play);
        Expect.True(model.GetNodeOrNull<Sprite2D>("Shown") is { Visible: true }, "the model is shown");
        Expect.Equal(0f, picture.Modulate.A);
    }

    /// <summary>With a mod's empty <c>load_morph_ball_in_depth</c> the item has no model, and its picture shows whole.</summary>
    [Check]
    public void AModsLoadMorphBallInDepthKeepsTheModelFromBeingMadeAndThePictureShows()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_morph_ball_in_depth = function(self, item) end }"));
        (MorphBallInDepth model, ActorVisual picture) = Drawn(play);
        Expect.True(model.GetNodeOrNull("Shown") is null, "no model is made");
        Expect.Equal(Colors.White, picture.Modulate);
    }

    /// <summary>
    /// A mod's <c>load_morph_ball_in_depth</c> is handed an item that knows its definition, and calling <c>draw_base()</c> has the
    /// game's model made and the picture clear.
    /// </summary>
    [Check]
    public void AModsLoadMorphBallInDepthThatCallsDrawBaseHasTheModelMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            return { load_morph_ball_in_depth = function(self, item)
                if item:definition() == nil then error("the item has no definition") end
                self:draw_base()
            end }
            """));
        (MorphBallInDepth model, ActorVisual picture) = Drawn(play);
        Expect.True(model.GetNodeOrNull<Sprite2D>("Shown") is { Visible: true }, "the game's model is made, the next one down");
        Expect.Equal(0f, picture.Modulate.A);
    }

    /// <summary>
    /// A game begun straight in a room of items, so that the room is set up before it is on the stage, raises no error of
    /// Godot's as it comes on, has the room's looks begun within it, and counts each item's look among the room's own.
    /// </summary>
    [Check]
    public void ARoomOfItemsSetUpBeforeItIsShownTakesTheirLooksIntoItsOwnWithoutAnError()
    {
        // Play begun in the room, as the capture scene begins it: the room is set up before the game is put on the stage, and
        // its items come into it as it is.
        var heard = new HeardErrors();
        OS.AddLogger(heard);
        ModPlaying play;
        try
        {
            play = new ModPlaying(static () => new Engine.Core.PlayingMode("rooms/brinstar/blue_brinstar_energy_tank.room", "ToBlueBrinstarBoulders"), static _ => { });
        }
        finally
        {
            OS.RemoveLogger(heard);
        }

        using var playing = play;
        Room room = ((Engine.Core.PlayingMode)play.Session.Mode).Room;
        play.Run(2);
        play.Session.DrawLooks();
        Expect.Equal("", heard.Said, "Godot reports no error as the room comes onto the stage");
        Expect.True(room.Looks is { HasBegun: true } looks && looks.GetParent() == room, "the room's looks are in the room and have begun");
        foreach (Item item in room.Objects.OfType<Item>())
            Expect.True(room.OwnLooks.Contains(item.GetChildren().OfType<MorphBallInDepth>().Single()), $"the look {item.Name} carries is one of the room's");
    }

    /// <summary>What Godot tells its loggers is an error, while it is listened to.</summary>
    private sealed partial class HeardErrors : Logger
    {
        /// <summary>Held while <see cref="_said"/> is read or added to, as Godot may report an error from any thread.</summary>
        private readonly System.Threading.Lock _hearing = new();
        /// <summary>The errors heard so far, each with the stack it was raised on; warnings are left out.</summary>
        private readonly System.Text.StringBuilder _said = new();

        /// <summary>Every error heard, a line each, with where it was raised.</summary>
        public string Said
        {
            get
            {
                lock (_hearing)
                    return _said.ToString();
            }
        }

        /// <inheritdoc/>
        public override void _LogError(string function, string file, int line, string code, string rationale, bool editorNotify, int errorType, Godot.Collections.Array<ScriptBacktrace> scriptBacktraces)
        {
            if (errorType == (int)ErrorType.Warning)
                return;
            lock (_hearing)
                _said.AppendLine($"{function} ({file}:{line}): {code} {rationale}\n{System.Environment.StackTrace}");
        }
    }

    /// <summary>Enters the Morph Ball's room and has two frames drawn, and answers the Morph Ball's model and its item's picture.</summary>
    /// <param name="play">A game just begun, with whatever mod the check installs.</param>
    private static (MorphBallInDepth Model, ActorVisual Picture) Drawn(ModPlaying play)
    {
        Room room = play.Enter("rooms/brinstar/morph_ball.room", "ToElevatorToBlueBrinstar");
        play.Run(2);
        play.Session.DrawLooks();
        play.Session.DrawLooks();
        Expect.True(play.Session.Mode is not Game.Menus.IModFailureScreen, "play does not stop at a failure of the look");
        Item item = room.Objects.OfType<Item>().Single(item => item.Type.GrantsEquipment == Game.Data.Equipment.MorphBall);
        return (item.GetChildren().OfType<MorphBallInDepth>().Single(), item.GetChildren().OfType<ActorVisual>().First());
    }
}
