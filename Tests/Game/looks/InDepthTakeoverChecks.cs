using Engine.Actors;
using Engine.Actors.Components;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Effects;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// What Samus's shots in depth (<see cref="ShotsInDepth"/>) draw anew besides her shots and her charge's flare, each made
/// through the room's looks as it is first made for a thing (#5311): a mod's empty <c>load_blast_in_depth</c>,
/// <c>load_spit_in_depth</c>, <c>load_spark_in_depth</c> or <c>load_bolt_in_depth</c> keeps the game's from being made, the
/// thing's own picture showing, and one that calls <c>draw_base()</c> has it made, the picture made clear.
/// </summary>
public sealed class InDepthTakeoverChecks
{
    /// <summary>The updates a thing is waited for.</summary>
    private const int Waited = 600;

    /// <summary>With an empty <c>load_blast_in_depth</c>, a bomb's burst shows its own picture whole.</summary>
    [Check]
    public void AModsEmptyLoadBlastInDepthLeavesTheBurstsPictureShowing() =>
        Expect.Equal(Colors.White, BombsBlast(Taking("load_blast_in_depth", drawsBase: false)));

    /// <summary>With a <c>load_blast_in_depth</c> that calls <c>draw_base()</c>, a bomb's burst has its picture made clear.</summary>
    [Check]
    public void AModsLoadBlastInDepthThatCallsDrawBaseHasTheBurstDrawnInDepth() =>
        Expect.Equal(0f, BombsBlast(Taking("load_blast_in_depth", drawsBase: true)).A);

    /// <summary>With an empty <c>load_spit_in_depth</c>, a Fune's fireball shows its own picture whole.</summary>
    [Check]
    public void AModsEmptyLoadSpitInDepthLeavesTheFireballsPictureShowing() =>
        Expect.Equal(Colors.White, FunesFireball(Taking("load_spit_in_depth", drawsBase: false)));

    /// <summary>With a <c>load_spit_in_depth</c> that calls <c>draw_base()</c>, a Fune's fireball has its picture made clear.</summary>
    [Check]
    public void AModsLoadSpitInDepthThatCallsDrawBaseHasTheFireballDrawnInDepth() =>
        Expect.Equal(0f, FunesFireball(Taking("load_spit_in_depth", drawsBase: true)).A);

    /// <summary>With an empty <c>load_spark_in_depth</c>, a spark of the Wrecked Ship shows its own picture whole.</summary>
    [Check]
    public void AModsEmptyLoadSparkInDepthLeavesTheSparksPictureShowing() =>
        Expect.Equal(Colors.White, WreckedShipSpark(Taking("load_spark_in_depth", drawsBase: false)));

    /// <summary>With a <c>load_spark_in_depth</c> that calls <c>draw_base()</c>, a spark of the Wrecked Ship has its picture made clear.</summary>
    [Check]
    public void AModsLoadSparkInDepthThatCallsDrawBaseHasTheSparkDrawnInDepth() =>
        Expect.Equal(0f, WreckedShipSpark(Taking("load_spark_in_depth", drawsBase: true)).A);

    /// <summary>With an empty <c>load_bolt_in_depth</c>, every picture of her grapple beam is shown whole.</summary>
    [Check]
    public void AModsEmptyLoadBoltInDepthLeavesTheGrappleBeamsPicturesShowing() =>
        Expect.True(GrappleBeam(Taking("load_bolt_in_depth", drawsBase: false)).All(shown => shown == Colors.White), "the line's own pictures show");

    /// <summary>With a <c>load_bolt_in_depth</c> that calls <c>draw_base()</c>, every picture of her grapple beam is made clear.</summary>
    [Check]
    public void AModsLoadBoltInDepthThatCallsDrawBaseHasTheGrappleBeamDrawnInDepth() =>
        Expect.True(GrappleBeam(Taking("load_bolt_in_depth", drawsBase: true)).All(shown => shown.A == 0), "the line's own pictures are made clear");

    /// <summary>A mod's look giving <paramref name="function"/>, empty, or calling <c>draw_base()</c> where <paramref name="drawsBase"/>, handed a thing with a place.</summary>
    /// <param name="function">The function's name in Luau, such as <c>load_blast_in_depth</c>.</param>
    /// <param name="drawsBase">Whether the function has the game's own made as well.</param>
    private static Action<Engine.Content.InstalledMods> Taking(string function, bool drawsBase) => mods => ModPlaying.InstallLook(mods, $$"""
        return { {{function}} = function(self, seen)
            local x, y = seen:position()
            if x == nil then error("what it is handed has no place") end
            {{(drawsBase ? "self:draw_base()" : "")}}
        end }
        """);

    /// <summary>How the blast of a bomb she lays as the Morph Ball in the long hall is shown, once a frame is drawn with it.</summary>
    /// <param name="installs">Installs the mod the game is played with, one of <see cref="Taking"/>.</param>
    private static Color BombsBlast(Action<Engine.Content.InstalledMods> installs)
    {
        using var play = new ModPlaying(ModPlaying.NewGame, installs);
        Room room = play.Enter("rooms/crateria/statues_hallway.room", "ToGreenPiratesShaft");
        Game.Assists.TesterAssists.GrantEquipment(play.Session);
        play.Run(2);
        Rebirth.Values.Game.InDepthData told = room.Content.Data<Rebirth.Values.Game.InDepthData>(ShotsInDepth.DataFile);
        return Await(play, room, static update => update switch
        {
            10 or 20 => new GameInput([GameAction.Down], [GameAction.Down]),
            32 => new GameInput([GameAction.Attack], [GameAction.Attack]),
            _ => GameInput.None,
        }, (thing, visual) => thing is Effect or Projectile && told.Forms.GetValueOrDefault(visual.Form) is { Blast: not null }).Modulate;
    }

    /// <summary>How a Fune's fireball in Double Chamber is shown, once a frame is drawn with it in flight.</summary>
    /// <param name="installs">Installs the mod the game is played with, one of <see cref="Taking"/>.</param>
    private static Color FunesFireball(Action<Engine.Content.InstalledMods> installs)
    {
        using var play = new ModPlaying(ModPlaying.NewGame, installs);
        Room room = play.Enter("rooms/norfair/double_chamber.room", "ToSingleChamberUpper");
        Game.Assists.TesterAssists.GrantEquipment(play.Session);
        play.Run(2);
        Rebirth.Values.Game.InDepthData told = room.Content.Data<Rebirth.Values.Game.InDepthData>(ShotsInDepth.DataFile);
        return Await(play, room, static _ => GameInput.None, (thing, visual) => thing is Projectile && SpitInDepth.Of(told.Forms.GetValueOrDefault(visual.Form)) == SpitInDepth.Kind.Fireball).Modulate;
    }

    /// <summary>How a spark of the Wrecked Ship with its power back, in Electric Death, is shown, once a frame is drawn with it near the display.</summary>
    /// <param name="installs">Installs the mod the game is played with, one of <see cref="Taking"/>.</param>
    private static Color WreckedShipSpark(Action<Engine.Content.InstalledMods> installs)
    {
        using var play = new ModPlaying(() => Game.Loading.GameLoad.OfNewGameIn("rooms/wrecked_ship/electric_death.room", "ToEastOcean",
            [Game.Data.Bosses.Defeated(Game.Data.Bosses.Phantoon)], static _ => { }), installs);
        play.Until(static session => session.RoomInPlay is not null);
        Room room = play.Session.RoomInPlay!;
        Game.Assists.TesterAssists.GrantEquipment(play.Session);
        play.Session.Player.Position = PixelPosition.FromWhole(120, 560);
        play.Run(2);
        Rebirth.Values.Game.InDepthData told = room.Content.Data<Rebirth.Values.Game.InDepthData>(ShotsInDepth.DataFile);
        // Only a spark near enough to the display for anything of it to reach into it is drawn anew: five tiles about it.
        return Await(play, room, static _ => GameInput.None, (thing, visual) => thing is Enemy or Projectile or Effect && SparkInDepth.Of(told.Forms.GetValueOrDefault(visual.Form)) is not null
            && NearTheDisplay(room).HasPoint(room.ToLocal(thing.GlobalPosition))).Modulate;
    }

    /// <summary>How her grapple beam's pictures are shown as she fires it in the Morph Ball's room, once a frame is drawn with its line shown.</summary>
    /// <param name="installs">Installs the mod the game is played with, one of <see cref="Taking"/>.</param>
    private static IReadOnlyList<Color> GrappleBeam(Action<Engine.Content.InstalledMods> installs)
    {
        using var play = new ModPlaying(ModPlaying.NewGame, installs);
        play.Enter("rooms/brinstar/morph_ball.room", "ToElevatorToBlueBrinstar");
        var samus = (Game.Samus)play.Session.Player;
        samus.Position = PixelPosition.FromWhole(1186, 700);
        samus.Inventory.Grant(Game.Data.Equipment.GrappleBeam);
        samus.Inventory.Switch(Game.Data.Equipment.GrappleBeam, true);
        samus.Arm(Game.Data.Equipment.GrappleBeam);
        play.Run(2);
        SamusGrapple grapple = samus.Grapple ?? throw new InvalidOperationException("She has no grapple beam.");
        grapple.Fire(samus);
        for (int update = 0; update < Waited && grapple.ShownLine is null; update++)
        {
            play.Session.Step(new GameInput([Game.Data.Actions.UseGrapple], []));
            play.Session.DrawLooks();
            Expect.True(play.Session.Mode is not Game.Menus.IModFailureScreen, "play does not stop at a failure of the look");
        }

        Expect.True(grapple.ShownLine is not null, "her grapple beam's line is shown");
        play.Session.DrawLooks();
        Expect.True(play.Session.Mode is not Game.Menus.IModFailureScreen, "play does not stop at a failure of the look");
        return [.. grapple.GetChildren().OfType<ActorVisual>().Select(part => part.Modulate)];
    }

    /// <summary>The part of <paramref name="room"/> the display shows, and five tiles about it.</summary>
    /// <param name="room">The room in play, whose session's camera is asked; the answer is in this room's pixels.</param>
    private static Rect2 NearTheDisplay(Room room)
    {
        PixelRect view = room.Session.Shown.RectOf(room.Session.Camera);
        return new Rect2(view.Left, view.Top, view.Width, view.Height).Grow(80);
    }

    /// <summary>
    /// Plays the room an update at a time by <paramref name="input"/>, drawing a frame after each, until a thing of the room
    /// shows a picture <paramref name="sought"/> takes, and answers that picture.
    /// </summary>
    /// <param name="play">The game being played.</param>
    /// <param name="room">The room whose own things are looked through, the first picture of each.</param>
    /// <param name="input">What is pressed on each update, counted from nought.</param>
    /// <param name="sought">Whether a thing of the room and the picture it shows are what is waited for.</param>
    private static ActorVisual Await(ModPlaying play, Room room, Func<int, GameInput> input, Func<Node2D, ActorVisual, bool> sought)
    {
        for (int update = 0; update < Waited; update++)
        {
            play.Session.Step(input(update));
            play.Session.DrawLooks();
            Expect.True(play.Session.Mode is not Game.Menus.IModFailureScreen, "play does not stop at a failure of the look");
            foreach (Node2D thing in room.GetChildren().OfType<Node2D>())
            {
                if (thing.GetChildren().OfType<ActorVisual>().FirstOrDefault() is { ShownPicture: not null } visual && sought(thing, visual))
                    return visual;
            }
        }

        throw new CheckFailedException($"Nothing sought was shown within {Waited} updates.");
    }
}
