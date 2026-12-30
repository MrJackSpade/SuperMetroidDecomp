using Engine.Tests;
using Engine.World;
using Game.Effects;

namespace Game.Tests.Looks;

/// <summary>
/// The enemies a power bomb kills crumbling to dust (<see cref="DustCrumble"/>), a look of the game's own made through the
/// room's looks as each dies (#5311): made with no mod on, never made where a mod's look takes its place by
/// <c>load_dust_crumble</c>, and made where its function calls <c>draw_base()</c>; and the dust falling from each of its
/// pictures, made through them too: the game's own with no look, and none where a look takes its place by
/// <c>load_crumble_dust</c>, which is told the piece it falls from as the game's crumbling has it; and <see cref="ShotsInDepth"/> leaves the death of one
/// crumbling unseen.
/// </summary>
public sealed class DustCrumbleLookChecks
{
    /// <summary>A shaft of Mellas, whose blast of a power bomb laid at its door kills some.</summary>
    private const string Room = "rooms/crateria/flyway.room";

    /// <summary>The door she comes into it by, beside which the bomb is laid.</summary>
    private const string Entry = "ToParlor";

    /// <summary>The updates the bomb is waited on for its blast to kill.</summary>
    private const int Waited = 400;

    /// <summary>With no mod on, at least one crumbling to dust is made in the room by the blast's end.</summary>
    [Check]
    public void WithNoModAnEnemyThePowerBombKillsCrumbles()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Expect.True(CrumblingAfterTheBlast(play) > 0, "an enemy it kills crumbles to dust");
    }

    /// <summary>Where a mod's look gives <c>load_dust_crumble</c> and does nothing in it, none is made.</summary>
    [Check]
    public void AModsLoadDustCrumbleKeepsEveryCrumblingFromBeingMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_dust_crumble = function(self, crumble) end }"));
        Expect.Equal(0, CrumblingAfterTheBlast(play));
    }

    /// <summary>Where that function calls <c>draw_base()</c> they are made as with no mod, and it is handed the enemy, whose definition it can ask.</summary>
    [Check]
    public void AModsLoadDustCrumbleThatCallsDrawBaseHasEachMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            return { load_dust_crumble = function(self, enemy)
                if enemy:definition() == nil then error("the enemy has no definition") end
                self:draw_base()
            end }
            """));
        Expect.True(CrumblingAfterTheBlast(play) > 0, "the game's crumbling is made, the next one down");
    }

    /// <summary>
    /// What a look of the dust is told of each picture is right: the place and the width are those the game's own dust falls
    /// from in the room, to a hundredth of a pixel, and the update is the one on which its last row does come apart.
    /// </summary>
    [Check]
    public void ALookOfTheDustIsToldWhereTheGamesDustOfItsPictureFallsFromAndTheUpdateThePicturesLastRowComesApartOn()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        Game.Assists.TesterAssists.GrantEquipment(play.Session);
        play.Run(2);

        // A look above the game's own takes the place of each picture's dust, asks of it as it is loaded, and has the game's own
        // dust made.
        var told = new List<(CrumblePiece Asked, Engine.Actors.Components.ActorVisual Shown, Godot.CpuParticles2D Dust)>();
        room.JoinLook(new Giving("load_crumble_dust", (in Engine.Looks.LookCall call) =>
        {
            object seen = call.Seen!;
            var asked = (CrumblePiece)seen.GetType().GetProperty("Piece", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(seen)!;
            var shown = (Engine.Actors.Components.ActorVisual)((Engine.Looks.IViewOf)seen).Seen;
            call.Base();
            told.Add((asked, shown, shown.GetChildren().OfType<Godot.CpuParticles2D>().Single()));
        }));

        var samus = (Game.Samus)play.Session.Player;
        Game.PowerBomb bomb = Game.Tests.Glitches.Captures.LayPowerBomb(samus, samus.Position);
        var crumbles = new Dictionary<Engine.Actors.Components.ActorVisual, Engine.Actors.Components.RowCrumble>();
        var over = new Dictionary<Engine.Actors.Components.ActorVisual, long>();
        var fell = new Dictionary<Engine.Actors.Components.ActorVisual, (Godot.Vector2 From, float Wide)>();
        for (int update = 0; update < Waited; update++)
        {
            play.Session.Step(Engine.Input.GameInput.None);
            play.Session.DrawLooks();
            // Where the game's dust of each picture falls from in the room, once the crumbling it is of is in the room.
            foreach ((_, Engine.Actors.Components.ActorVisual shown, Godot.CpuParticles2D dust) in told)
            {
                if (!fell.ContainsKey(shown) && dust.IsInsideTree())
                    fell[shown] = (room.ToLocal(dust.GlobalPosition), dust.EmissionRectExtents.X);
            }

            foreach (DustCrumble made in room.GetChildren().OfType<DustCrumble>())
            {
                foreach ((Engine.Actors.Components.ActorVisual shown, Engine.Actors.Components.RowCrumble crumble, _) in PiecesOf(made))
                {
                    crumbles[shown] = crumble;
                    if (crumble.IsOver && !over.ContainsKey(shown))
                        over[shown] = play.Session.PlayedUpdates;
                }
            }
        }

        Expect.False(room.Projectiles.Contains(bomb), "the bomb's blast is over");
        Expect.True(told.Count > 0, "an enemy it kills crumbles");
        Expect.Equal(crumbles.Count, told.Count);
        foreach ((CrumblePiece asked, Engine.Actors.Components.ActorVisual shown, _) in told)
        {
            Expect.True(fell.TryGetValue(shown, out (Godot.Vector2 From, float Wide) falling), "its dust fell in the room");
            (Godot.Vector2 from, float wide) = falling;
            Expect.True(Math.Abs(from.X - asked.X) < 0.01 && Math.Abs(from.Y - asked.Y) < 0.01, $"its dust falls from {from}, told {asked.X} {asked.Y}");
            Expect.Equal((double)wide, asked.Wide);
            Expect.True(over.TryGetValue(shown, out long ended), "its last row came apart");
            Expect.Equal(ended, asked.Ends);
        }
    }

    /// <summary>With no look of the dust, each picture of a crumbling has one fall of dust, set just as the game's always was: its place at the picture's foot, its amount, speeds, colours and depth, and not yet falling as it is made.</summary>
    [Check]
    public void WithNoLookEachPictureOfACrumblingLetsTheGamesOwnDustFallFromItsFoot()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        Game.Assists.TesterAssists.GrantEquipment(play.Session);
        play.Run(2);
        var samus = (Game.Samus)play.Session.Player;
        Game.PowerBomb bomb = Game.Tests.Glitches.Captures.LayPowerBomb(samus, samus.Position);
        var seen = new HashSet<DustCrumble>();
        int pictures = 0;
        for (int update = 0; update < Waited && room.Projectiles.Contains(bomb); update++)
        {
            play.Session.Step(Engine.Input.GameInput.None);
            // Each crumbling made in the update, as it was made: nothing of it is settled until a frame is drawn.
            foreach (DustCrumble made in room.GetChildren().OfType<DustCrumble>().Where(seen.Add))
            {
                foreach ((_, _, Godot.CpuParticles2D? dust) in PiecesOf(made))
                {
                    pictures++;
                    var shown = (Engine.Actors.Components.ActorVisual)dust!.GetParent();
                    Expect.Equal(1, shown.GetChildren().OfType<Godot.CpuParticles2D>().Count());
                    Godot.Vector2 size = shown.ShownPicture!.GetSize();
                    float middle = shown.ShownOffset.X + size.X / 2;
                    Expect.Equal("Dust", dust.Name.ToString());
                    Expect.False(dust.Emitting, "it falls once the picture crumbles");
                    Expect.False(dust.OneShot, "it falls on and on");
                    Expect.Equal(24, dust.Amount);
                    Expect.Equal(0.6, dust.Lifetime);
                    Expect.Equal(0f, dust.Explosiveness);
                    Expect.Equal(Godot.CpuParticles2D.EmissionShapeEnum.Rectangle, dust.EmissionShape);
                    Expect.Equal(new Godot.Vector2(size.X * 0.35f, 1), dust.EmissionRectExtents);
                    Expect.Equal(new Godot.Vector2(shown.ShownMirrored ? -middle : middle, shown.ShownOffset.Y + size.Y * 0.8f), dust.Position);
                    Expect.Equal(new Godot.Vector2(0, -1), dust.Direction);
                    Expect.Equal(70f, dust.Spread);
                    Expect.Equal(new Godot.Vector2(0, 160), dust.Gravity);
                    Expect.Equal(8f, dust.InitialVelocityMin);
                    Expect.Equal(26f, dust.InitialVelocityMax);
                    Expect.Equal(1f, dust.ScaleAmountMin);
                    Expect.Equal(2f, dust.ScaleAmountMax);
                    Expect.Equal(new Godot.Color(0.62f, 0.55f, 0.48f), dust.Color);
                    Expect.Equal(2, dust.ColorRamp.Colors.Length);
                    Expect.Equal(new Godot.Color(0.75f, 0.68f, 0.6f, 0.9f), dust.ColorRamp.Colors[0]);
                    Expect.Equal(new Godot.Color(0.45f, 0.4f, 0.36f, 0), dust.ColorRamp.Colors[1]);
                    Expect.Equal(shown.ZIndex + 1, dust.ZIndex);
                    Expect.False(dust.ZAsRelative, "its depth is the room's");
                }
            }

            play.Session.DrawLooks();
        }

        Expect.False(room.Projectiles.Contains(bomb), "the bomb's blast is over");
        Expect.True(pictures > 0, "an enemy it kills crumbles");
    }

    /// <summary>A look that gives <c>load_crumble_dust</c> is called once for every picture that crumbles and for no other, and none of them has dust of the game's.</summary>
    [Check]
    public void ALookGivingLoadCrumbleDustIsCalledOnceForEachPictureAndNoDustOfTheGamesIsMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        Game.Assists.TesterAssists.GrantEquipment(play.Session);
        play.Run(2);

        // A look of the dust is told, as each picture of a crumbling is made, the picture it falls from.
        var told = new List<Godot.GodotObject>();
        room.JoinLook(new Giving("load_crumble_dust", (in Engine.Looks.LookCall call) => told.Add(((Engine.Looks.IViewOf)call.Seen!).Seen)));

        var samus = (Game.Samus)play.Session.Player;
        Game.PowerBomb bomb = Game.Tests.Glitches.Captures.LayPowerBomb(samus, samus.Position);
        var pictures = new HashSet<Godot.GodotObject>();
        for (int update = 0; update < Waited && room.Projectiles.Contains(bomb); update++)
        {
            play.Session.Step(Engine.Input.GameInput.None);
            play.Session.DrawLooks();
            foreach (DustCrumble made in room.GetChildren().OfType<DustCrumble>())
            {
                Expect.Equal(0, Below(made).OfType<Godot.CpuParticles2D>().Count());
                Expect.True(PiecesOf(made).All(piece => piece.Dust is null), "no piece holds dust of the game's");
                pictures.UnionWith(PiecesOf(made).Select(piece => (Godot.GodotObject)piece.Shown));
            }
        }

        Expect.False(room.Projectiles.Contains(bomb), "the bomb's blast is over");
        Expect.True(pictures.Count > 0, "an enemy it kills crumbles");
        Expect.Equal(told.Count, told.Distinct().Count());
        Expect.True(pictures.SetEquals(told), $"told of {told.Count} pictures, and the crumblings made {pictures.Count}");
    }

    /// <summary>Every node below <paramref name="node"/>, however deep.</summary>
    /// <param name="node">The node looked under, which is not itself among them.</param>
    /// <returns>Each before what is under it.</returns>
    private static IEnumerable<Godot.Node> Below(Godot.Node node) =>
        node.GetChildren().SelectMany(child => Below(child).Prepend(child));

    /// <summary>
    /// Has her lay a power bomb at the shaft's door and plays until its blast is over, drawing a frame after each update, and
    /// answers how many crumblings to dust were made in the room.
    /// </summary>
    /// <param name="play">The game, just begun, with the check's mods on.</param>
    private static int CrumblingAfterTheBlast(ModPlaying play)
    {
        Room room = play.Enter(Room, Entry);
        Game.Assists.TesterAssists.GrantEquipment(play.Session);
        play.Run(2);
        var samus = (Game.Samus)play.Session.Player;
        Game.PowerBomb bomb = Game.Tests.Glitches.Captures.LayPowerBomb(samus, samus.Position);
        var made = new HashSet<DustCrumble>();
        for (int update = 0; update < Waited && room.Projectiles.Contains(bomb); update++)
        {
            play.Session.Step(Engine.Input.GameInput.None);
            play.Session.DrawLooks();
            Expect.True(play.Session.Mode is not Game.Menus.IModFailureScreen, "play does not stop at a failure of the look");
            made.UnionWith(room.GetChildren().OfType<DustCrumble>());
        }

        Expect.False(room.Projectiles.Contains(bomb), "the bomb's blast is over");
        return made.Count;
    }

    /// <summary>The pieces of the game's crumbling <paramref name="made"/>, each with its picture, how it comes apart and its dust, none where a look took its place.</summary>
    /// <param name="made">A crumbling in the room, whose own field of them is read.</param>
    private static List<(Engine.Actors.Components.ActorVisual Shown, Engine.Actors.Components.RowCrumble Crumble, Godot.CpuParticles2D? Dust)> PiecesOf(DustCrumble made)
    {
        var pieces = (System.Collections.IEnumerable)typeof(DustCrumble).GetField("_pieces", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(made)!;
        return [.. pieces.Cast<object>().Select(piece => ((Engine.Actors.Components.ActorVisual)piece.GetType().GetProperty("Shown")!.GetValue(piece)!,
            (Engine.Actors.Components.RowCrumble)piece.GetType().GetProperty("Crumble")!.GetValue(piece)!,
            (Godot.CpuParticles2D?)piece.GetType().GetProperty("Dust")!.GetValue(piece)))];
    }

    /// <summary>A look above the game's own that gives one function, which does what it is given to.</summary>
    /// <param name="name">The function's name, as a mod's code would write it.</param>
    /// <param name="does">What is done when it is called.</param>
    private sealed class Giving(string name, Engine.Looks.LookGiving does) : Engine.Looks.ILook
    {
        /// <summary>Its place among the room's looks, above the game's own.</summary>
        public int Rank => 0;

        /// <summary>Always shown, whatever the settings are.</summary>
        public bool IsShown => true;

        /// <summary>The one function, or null for a name it does not give.</summary>
        /// <param name="function">The name asked for.</param>
        public Engine.Looks.LookFunction? Gives(string function) => function == name ? Engine.Looks.LookFunction.Of(does, static _ => true) : null;
    }
}
