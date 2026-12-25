using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// What a mod's code may ask and order of Samus's shinespark, her stored shine and her speed (#5497), each asked by code
/// the check writes: how far a shinespark has got, launching one, how long a stored shine lasts yet, the time a spark's glow has
/// left, whether a stored shine's glow shows, and the player's speed.
/// </summary>
public sealed class ModShinesparkChecks
{
    /// <summary>The updates any one wait of a check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    /// <summary>
    /// Confirms that <c>shinespark()</c> tells a mod's <c>step</c>, on the very update each begins, that she is in none, winds
    /// up, flies, crashes, and is in none again, through one spark spent from a stored shine.
    /// </summary>
    [Check]
    public void AModsCodeIsToldHowFarAShinesparkHasGot()
    {
        using GlitchPlay play = Playing("mod_spark_stage", """
            local Events = {}
            local last, changes = "", 0
            function Events.step(room)
                local now = room:player():shinespark() or "none"
                if now ~= last then
                    last, changes = now, changes + 1
                    room:record_fact(`{changes}_{now}`)
                end
            end
            return Events
            """);
        var stages = new List<string>();
        play.Step();
        See();
        play.Samus.StoreShine();
        for (int update = 0; update < Most && stages.Count < 5; update++)
        {
            play.Step(GameAction.Jump);
            See();
        }

        Expect.Equal("none winding_up flying crashing none", string.Join(" ", stages), "how far the spark gets");

        // What she is in now, which the code has been told by the end of the update it began on.
        void See()
        {
            string now = play.Samus.State switch
            {
                ShinesparkState { IsWindingUp: true } => "winding_up",
                ShinesparkState { IsCrashing: true } => "crashing",
                ShinesparkState => "flying",
                _ => "none",
            };
            if (stages.Count == 0 || stages[^1] != now)
                stages.Add(now);
            Expect.True(play.Session.Progress.Has($"{stages.Count}_{now}"), $"the code is told \"{now}\" as it begins, after {string.Join(" ", stages)}");
        }
    }

    /// <summary>
    /// Confirms that <c>launch_shinespark</c> puts her in flight on the update it is called, with no shine stored and no windup, and
    /// that she flies the way it was given, for each of the five ways there are.
    /// </summary>
    [Check]
    public void AModsCodeLaunchesAShinesparkEachWayThereIs()
    {
        foreach ((int across, int down) in new[] { (1, 0), (-1, 0), (0, -1), (1, -1), (-1, -1) })
        {
            using GlitchPlay play = Playing("mod_spark_launch", Launching(across, down));
            play.Step();
            Expect.True(play.Samus.State is ShinesparkState { IsWindingUp: false, IsCrashing: false }, $"{across}, {down}: she flies at once, in {play.Samus.State.GetType().Name}");
            PixelPosition from = play.Samus.Position;
            play.Run(4);
            PixelPosition to = play.Samus.Position;
            Expect.Equal((across, down), (Math.Sign(to.X.Whole - from.X.Whole), Math.Sign(to.Y.Whole - from.Y.Whole)), $"{across}, {down}: the way she flies");
        }
    }

    /// <summary>Confirms that <c>launch_shinespark</c> given what is no way a shinespark flies stops play at the mod's failure, saying which ways there are.</summary>
    [Check]
    public void AModsCodeLaunchesAShinesparkNoOtherWay()
    {
        foreach ((int across, int down) in new[] { (2, 0), (0, 1), (0, 0) })
        {
            using GlitchPlay play = Playing("mod_spark_wrong_way", Launching(across, down));
            string? problem = play.FailureOf(() => play.Step()).Problem;
            Expect.True(problem?.Contains($"{across} and {down} were given", StringComparison.Ordinal) == true, $"{across}, {down}: told {problem}");
        }
    }

    /// <summary>
    /// Confirms that a mod's <c>step</c> that sees "winding_up" can put her in a state of its own before the windup launches her,
    /// though the jump and a direction are held from the start, which with no mod launch her on the windup's first update; and
    /// that this state can then launch her, another way than the one held.
    /// </summary>
    [Check]
    public void AModsStateTakesTheWindupsPlaceBeforeItLaunchesAndLaunchesHerItself()
    {
        GameAction[] held = [GameAction.Jump, GameAction.Up];
        using (GlitchPlay plain = Playing("mod_spark_plain", events: null))
        {
            plain.Samus.StoreShine();
            plain.Until(_ => plain.Samus.State is ShinesparkState, held);
            Expect.True(plain.Samus.State is ShinesparkState { IsWindingUp: true }, "with no mod she winds up");
            plain.Step(held);
            Expect.True(plain.Samus.State is ShinesparkState { IsWindingUp: false, IsCrashing: false, Look: "shinespark_vertical" }, "and is launched up on the windup's first update");
        }

        using GlitchPlay play = Playing("mod_spark_state", """
            local Events = {}
            function Events.step(room)
                local player = room:player()
                if player:shinespark() == "winding_up" then
                    player:enter_state("code/waiting.luau")
                end
            end
            return Events
            """, ("code/waiting.luau", """
            local Waiting = {}
            function Waiting.enter(self)
                self.left = 5
            end
            function Waiting.move(self)
                self.left -= 1
                if self.left == 0 then
                    self:player():launch_shinespark(1, 0)
                end
            end
            return Waiting
            """));
        play.Samus.StoreShine();
        play.Until(_ => play.Samus.State is ShinesparkState or ScriptedState, held);
        int waited = 0;
        for (; waited < Most && play.Samus.State is ScriptedState; waited++)
            play.Step(held);
        Expect.Equal(5, waited, "the mod's state has her from the update the windup began, for as long as its code says");
        Expect.True(play.Samus.State is ShinesparkState { IsWindingUp: false, IsCrashing: false, Look: "shinespark_horizontal" }, $"and launches her across, in {play.Samus.State.GetType().Name}");
        int from = play.Samus.Position.X.Whole;
        play.Step(held);
        Expect.True(play.Samus.Position.X.Whole > from, "she flies to the right");
    }

    /// <summary>Confirms that <c>shine_left()</c> is nought with no shine stored, and then the updates left of the stored one, one fewer each update until it is lost.</summary>
    [Check]
    public void AModsCodeIsToldHowLongAStoredShineLasts()
    {
        using GlitchPlay play = Playing("mod_shine_left", """
            local Events = {}
            local before = 0
            function Events.step(room)
                local left = room:player():shine_left()
                room:record_fact(`left_{before}_{left}`)
                before = left
            end
            return Events
            """);
        play.Step();
        Expect.True(play.Session.Progress.Has("left_0_0"), "none is stored");
        play.Samus.StoreShine();
        int before = 0;
        for (int left = play.Samus.Values.StoredShineUpdates - 1; left >= 0; left--)
        {
            play.Step();
            Expect.True(play.Session.Progress.Has($"left_{before}_{left}"), $"{left} are left, after {before}");
            Expect.Equal(left > 0, play.Samus.HasStoredShine, $"whether the shine is stored with {left} left");
            before = left;
        }
    }

    /// <summary>
    /// Confirms that <c>set_spark_glow</c> begins the spark's glow where none was going and has it go on for the updates given, her
    /// suit back in its own colours on the last of them; and that with 0 it ends a glow going, her suit's own colours back on
    /// the next update and no shine left to read as held.
    /// </summary>
    [Check]
    public void AModsCodeSetsHowLongTheSparksGlowGoesOn()
    {
        using GlitchPlay play = Playing("mod_spark_glow", """
            local Events = {}
            local done = {}
            function Events.step(room)
                for _, updates in { 6, 0 } do
                    if room:has_fact(`glow_{updates}`) and not done[updates] then
                        done[updates] = true
                        room:player():set_spark_glow(updates)
                    end
                end
            end
            return Events
            """);
        Samus samus = play.Samus;
        string suit = samus.Colours.SuitOf(samus.SuitWorn);
        string[] glow = [.. samus.Colours.Glow($"active_shinespark_{samus.SuitWorn}").Steps.Select(step => step.Colouring)];
        play.Run(2);
        play.Session.Progress.Record("glow_6");
        play.Step();
        Expect.Equal(suit, samus.Colours.Suit, "her colours are chosen before the code is called");
        for (int update = 1; update < 6; update++)
        {
            play.Step();
            Expect.True(glow.Contains(samus.Colours.Suit), $"update {update} of the 6 she glows: {samus.Colours.Suit}");
        }

        play.Step();
        Expect.Equal(suit, samus.Colours.Suit, "on the last her suit's own colours are back");

        samus.BeginSparkColouring();
        play.Step();
        Expect.True(glow.Contains(samus.Colours.Suit), $"a glow the game began shows: {samus.Colours.Suit}");
        play.Session.Progress.Record("glow_0");
        play.Step();
        for (int update = 0; update < 4; update++)
        {
            play.Step();
            Expect.Equal(suit, samus.Colours.Suit, $"ended with 0, it is gone, {update} updates on");
        }

        Expect.False(samus.ReadsAsHoldingShine, "and nothing of it reads as a shine held");
    }

    /// <summary>Confirms that <c>set_spark_glow</c> given a negative number stops play at the mod's failure.</summary>
    [Check]
    public void AModsCodeSetsNoNegativeTimeOfTheSparksGlow()
    {
        using GlitchPlay play = Playing("mod_spark_glow_wrong", """
            local Events = {}
            function Events.step(room)
                room:player():set_spark_glow(-1)
            end
            return Events
            """);
        string? problem = play.FailureOf(() => play.Step()).Problem;
        Expect.True(problem?.Contains("non-negative", StringComparison.Ordinal) == true, $"told {problem}");
    }

    /// <summary>
    /// Confirms that a mod's answer to <c>stored_shine_glows</c> says on each update whether the stored shine's glow shows: her suit's
    /// own colours where it answers no, and where it answers yes the very colouring she shows with no mod on that update, the
    /// glow having gone on beneath; that it is not asked in a shinespark, whose glow is as with no mod; and that nothing of
    /// where she is or what she does is changed.
    /// </summary>
    [Check]
    public void AModAnswersWhetherAStoredShinesGlowShows()
    {
        List<(string Suit, string Doing, bool Sparks)> plain = Shown(null), answered = Shown("""
            local Answers = {}
            function Answers.stored_shine_glows(room, answer)
                local player = room:player()
                room:record_fact(`asked_{player:shinespark() or "none"}`)
                return answer and player:shine_left() % 4 >= 2
            end
            return Answers
            """);
        Expect.Equal(string.Join("\n", plain.Select(each => each.Doing)), string.Join("\n", answered.Select(each => each.Doing)), "what she does");
        Expect.Equal(string.Join(" ", plain.Where(each => each.Sparks).Select(each => each.Suit)), string.Join(" ", answered.Where(each => each.Sparks).Select(each => each.Suit)), "the shinespark's glow");
        Expect.True(plain.Exists(each => each.Sparks), "she is in a shinespark");

        // Stands with a shine stored for some updates, spends it in a shinespark, and gives what she shows and does on each.
        static List<(string Suit, string Doing, bool Sparks)> Shown(string? answers)
        {
            using GlitchPlay play = answers is null ? Playing("mod_shine_glows", events: null)
                : Playing("mod_shine_glows", events: null, ("decisions.json", """{ "stored_shine_glows": { "code": "code/answers.luau" } }"""), ("code/answers.luau", answers));
            Samus samus = play.Samus;
            var shown = new List<(string, string, bool)>();
            string suit = samus.Colours.SuitOf(samus.SuitWorn);
            string[] glow = [.. samus.Colours.Glow($"stored_shine_{samus.SuitWorn}").Steps.Select(step => step.Colouring)];
            play.Run(2);
            samus.StoreShine();
            for (int update = 0; update < 24; update++)
            {
                play.Step();
                int left = samus.Values.StoredShineUpdates - 1 - update;
                bool shows = answers is null || left % 4 >= 2;
                Expect.Equal(shows ? glow[update % glow.Length] : suit, samus.Colours.Suit, $"{(answers is null ? "no mod" : "the mod")}, {left} left");
                Expect.True(samus.HasStoredShine, "the shine is stored whether or not it glows");
                Note();
            }

            for (int update = 0; update < 60; update++)
            {
                play.Step(GameAction.Jump);
                Note();
            }

            if (answers is not null)
            {
                Expect.True(play.Session.Progress.Has("asked_none"), "the mod is asked while the shine is stored");
                Expect.False(play.Session.Progress.Has("asked_winding_up") || play.Session.Progress.Has("asked_flying") || play.Session.Progress.Has("asked_crashing"), "and not in a shinespark");
            }

            return shown;

            void Note() => shown.Add((samus.Colours.Suit, $"{samus.Position} {samus.Velocity} {samus.State.GetType().Name} {samus.HasStoredShine} {samus.Inventory.Amount(Amounts.Energy)}", samus.State is ShinesparkState));
        }
    }

    /// <summary>Confirms that <c>set_speed</c> sets the player's speed across and down, which <c>speed()</c> then gives.</summary>
    [Check]
    public void AModsCodeSetsThePlayersSpeed()
    {
        using GlitchPlay play = Playing("mod_set_speed", """
            local Events = {}
            function Events.step(room)
                local player = room:player()
                player:set_speed(1.5, -2)
                local across, down = player:speed()
                room:record_fact(`speed_{across}_{down}`)
            end
            return Events
            """);
        play.Step();
        Expect.Equal(new PixelVelocity(Pixels.FromNumber(1.5), Pixels.FromNumber(-2)), play.Samus.Velocity, "her speed");
        Expect.True(play.Session.Progress.Has("speed_1.5_-2"), "the code reads back what it set");
    }

    /// <summary>Code that launches her once, on the first update it is stepped on.</summary>
    /// <param name="across">The way across it gives.</param>
    /// <param name="down">The way down it gives.</param>
    private static string Launching(int across, int down) => $$"""
        local Events = {}
        local launched = false
        function Events.step(room)
            if not launched then
                launched = true
                room:player():launch_shinespark({{across}}, {{down}})
            end
        end
        return Events
        """;

    /// <summary>Play with Samus standing facing right in a closed room, in the middle of its floor, with energy to fly on, and a made-up mod laid.</summary>
    /// <param name="name">The room's name, which its layout's file has.</param>
    /// <param name="events">The mod's <c>code/events.luau</c>; null for none.</param>
    /// <param name="files">The mod's other files, each by its path in the mod; with none, and no events, no mod is laid.</param>
    private static GlitchPlay Playing(string name, string? events, params (string Path, string Text)[] files)
    {
        GlitchRoom room = GlitchRoom.Open(name, 32, 32, (column, row) => column is 0 or 31 || row is 0 or >= 28);
        var play = new GlitchPlay(room, PixelPosition.FromWhole(256, 427), Facing.Right, projectMods: [], tasSync: false);
        try
        {
            if (events is not null)
                files = [("code/events.luau", events), .. files];
            if (files.Length > 0)
                play.InstallMade(files);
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
