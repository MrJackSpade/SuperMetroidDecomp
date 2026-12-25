using Engine.Actors.Components;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Looks;

/// <summary>
/// Samus's shinespark drawn by a look in the game's place (<c>draw_shinespark</c>, #5311, #5497), by looks the checks write: what the
/// game then leaves out of its own, what the look sees of it, and that nothing of play hangs on it.
/// </summary>
public sealed class ShinesparkLookChecks
{
    /// <summary>A look that draws nothing in her shinespark's place, and one that has the game's own shown.</summary>
    private const string Taking = "return { draw_shinespark = function(self, spark) end }",
        Asking = "return { draw_shinespark = function(self, spark) self:draw_base() end }";

    /// <summary>
    /// Confirms that with a look that draws her shinespark she keeps her suit's colours through its windup and flight and leaves no
    /// echoes, and that with none, or one that calls <c>draw_base()</c>, she flashes and leaves them; and that a look asking is told
    /// she is shinesparking as she flies whoever shows it, and showing the game's own only where the game does.
    /// </summary>
    [Check]
    public void AShinesparkALookDrawsLeavesHerSuitItsColoursAndNoEchoes()
    {
        foreach ((string? code, bool own) in new (string?, bool)[] { (null, true), (Taking, false), (Asking, true) })
        {
            string which = code ?? "no look";
            using GlitchPlay play = WoundUp(code);
            string suit = play.Samus.Colours.SuitOf(play.Samus.SuitWorn);
            var suits = new HashSet<string>();
            for (int update = 0; update < 6; update++)
            {
                play.Frames(1, GameAction.Jump);
                suits.Add(play.Samus.Colours.Suit);
                Expect.False(play.Samus.IsSeenDoing(PlayerDoings.Shinesparking) || play.Samus.IsSeenDoing(PlayerDoings.ShowingShinespark), $"{which}: winding up is not flying");
            }

            bool echoed = false;
            for (int update = 0; update < 14; update++)
            {
                play.Frames(1, GameAction.Jump, GameAction.Right);
                suits.Add(play.Samus.Colours.Suit);
                echoed |= play.Samus.GetNode<ActorVisual>("Visual/Echo1").Picture.Length > 0;
            }

            Expect.True(play.Samus.State is ShinesparkState { IsWindingUp: false, IsCrashing: false }, $"{which}: she flies, in {play.Samus.State.GetType().Name}");
            Expect.True(play.Samus.IsSeenDoing(PlayerDoings.Shinesparking), $"{which}: she is seen shinesparking");
            Expect.Equal(own, play.Samus.IsSeenDoing(PlayerDoings.ShowingShinespark), $"{which}: whether the game shows it");
            Expect.Equal(own, echoed, $"{which}: whether she leaves echoes");
            if (own)
                Expect.True(suits.Count > 2, $"{which}: she flashes: {string.Join(" ", suits)}");
            else
                Expect.Equal(suit, string.Join(" ", suits), $"{which}: she keeps her suit's colours");
        }
    }

    /// <summary>
    /// Confirms what a look is handed of her shinespark (<see cref="SeenShinespark"/>): how far it has got; the way it flies, or flew
    /// before it crashed, up as it winds up and none while she is in none; and her place, her body and that she shows a picture.
    /// The look's code says it by an error, which stops play as it stands.
    /// </summary>
    [Check]
    public void ALookSeesHowFarHerShinesparkHasGotAndTheWayItFlies()
    {
        foreach (var (stage, launched, across, down) in new (string Stage, (int Across, int Down)? Launched, int Across, int Down)[]
        {
            ("none", null, 0, 0), ("winding_up", null, 0, -1),
            ("flying", (1, 0), 1, 0), ("flying", (0, -1), 0, -1), ("flying", (-1, -1), -1, -1),
            ("crashing", (1, 0), 1, 0), ("crashing", (-1, -1), -1, -1),
        })
        {
            using GlitchPlay play = Playing($$"""
                return { draw_shinespark = function(self, spark)
                    local stage = "none"
                    if spark:winding_up() then stage = "winding_up" end
                    if spark:flying() then stage = "flying" end
                    if spark:crashing() then stage = "crashing" end
                    if stage == "{{stage}}" then
                        local x, y = spark:position()
                        local body = spark:body()
                        error(`seen {stage} {spark:across()} {spark:down()} {x // 1} {y // 1} {body.x} {body.y} {body.width} {body.height} {spark:picture() ~= nil}.`)
                    end
                end }
                """);
            if (stage != "none")
                play.Samus.ChangeState(launched is { } way ? ShinesparkState.Launched(way.Across, way.Down) : new ShinesparkState(lifted: false));
            string? problem = play.FailureOf(() => play.Frames(120)).Problem;
            Samus samus = play.Samus;
            PixelRect body = samus.BodyRect;
            string wanted = $"seen {stage} {across} {down} {samus.Position.X.Whole} {samus.Position.Y.Whole} {body.Left} {body.Top} {body.Width} {body.Height} true.";
            Expect.True(problem?.Contains(wanted, StringComparison.Ordinal) == true, $"wanted \"{wanted}\", told \"{problem}\"");
        }
    }

    /// <summary>Confirms that nothing of play hangs on whether a look draws her shinespark: her place, state and energy and play's chance are the same on every update, from the windup to after the crash.</summary>
    [Check]
    public void AShinesparkALookDrawsPlaysAsAny()
    {
        static string Played(string? code)
        {
            using GlitchPlay play = WoundUp(code);
            var updates = new List<string>();
            for (int update = 0; update < 200; update++)
            {
                play.Frames(1, update < 20 ? [GameAction.Jump] : [GameAction.Jump, GameAction.Right]);
                updates.Add($"{play.Samus.Position} {play.Samus.State.GetType().Name} {play.Samus.Inventory.Amount(Amounts.Energy)} {play.Session.Random.Last}");
            }

            return string.Join("\n", updates);
        }

        Expect.Equal(Played(null), Played(Taking));
    }

    /// <summary>Play with a look of the room laid, Samus wound up in it, a frame drawn since.</summary>
    /// <param name="code">The look's Luau; null for no look.</param>
    private static GlitchPlay WoundUp(string? code)
    {
        GlitchPlay play = Playing(code);
        play.DrawFrame();
        play.Samus.ChangeState(new ShinesparkState(lifted: false));
        return play;
    }

    /// <summary>Play with Samus in the middle of a wide closed hall, with energy to fly across it, the room entered with a look of it laid.</summary>
    /// <param name="code">The look's Luau, which has no pens to draw with; null for no look.</param>
    private static GlitchPlay Playing(string? code)
    {
        GlitchRoom hall = GlitchRoom.Open("shinespark_look", 64, 32, (column, row) => column is 0 or 63 || row is 0 or >= 30);
        PixelPosition at = PixelPosition.FromWhole(512, 280);
        var play = new GlitchPlay(hall, at, Facing.Right, projectMods: [], tasSync: false);
        try
        {
            if (code is not null)
            {
                play.InstallMade(("looks/probe/look.json", """{ "of": "rooms", "pens": {}, "code": "looks/probe/look.luau" }"""), ("looks/probe/look.luau", code));
                // A room's looks are made as it is entered.
                play.Restart(at, Facing.Right);
            }

            play.Fill(299, Amounts.Energy);
            return play;
        }
        catch
        {
            play.Dispose();
            throw;
        }
    }
}
