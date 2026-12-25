using Engine.Mods;
using Engine.Tests;
using Engine.Scripting;

namespace Game.Tests.Mods.Visor;

/// <summary>The rain on the glass of the project's mod Visor HUD, by the code that moves it alone (<c>Mods/visor</c>, <c>drops.luau</c>), as pull request #5398 has it.</summary>
public sealed class VisorDropsChecks
{
    /// <summary>A glass wet from a long spell of rain that has stopped falling, chance from a seed, and what she does to it, nothing until a check says so.</summary>
    private const string Glass = """
        local Drops = require("looks/visor/drops.luau")
        local function push(changes)
            local made = { air = 0, jolted = false, spinning = false, blowing = false }
            for name, value in changes do
                made[name] = value
            end
            return made
        end
        local function chance_from(seed)
            return function()
                seed = seed * 16807 % 2147483647
                return seed / 2147483647
            end
        end
        local function wet(chance)
            local drops = Drops.new()
            for _ = 1, 2400 do
                Drops.step(drops, true, false, push({}), chance)
            end
            while drops.rain > 0 do
                Drops.step(drops, false, false, push({}), chance)
            end
            return drops
        end

        """;

    /// <summary>What <paramref name="code"/> gives, with the glass (<see cref="Glass"/>) before it.</summary>
    private static double Of(string code)
    {
        string mod = RepositoryFolder.Of("Mods/visor/Release");
        // It is what finds Luau's library, before any code is run.
        System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(ModThings).TypeHandle);
        using var luau = new LuauMod("visor", static (_, _) => { }, file => File.ReadAllText(Path.Combine(mod, file)));
        int module = luau.Load("check.luau", $"{Glass}return {{ run = function()\n{code}\nend }}");
        Span<ModValue> given = new ModValue[1];
        Expect.Equal(1, luau.Call(luau.Find(module, "run")!.Value, [], given));
        return given[0].Number;
    }

    /// <summary>A spin flings the beads heavy enough to be moved outward, from the middle of the glass.</summary>
    [Check]
    public void ASpinFlingsTheBeadsOutward()
    {
        double Outward(bool spinning) => Of($$"""
            local chance = chance_from(11)
            local drops = wet(chance)
            for _ = 1, 120 do
                Drops.step(drops, false, false, push({ spinning = {{(spinning ? "true" : "false")}} }), chance)
            end
            local sum, count = 0, 0
            for _, bead in drops.beads do
                if bead.radius > 3 then
                    sum += math.sqrt((bead.x - drops.width / 2) ^ 2 + (bead.y - 360) ^ 2)
                    count += 1
                end
            end
            return sum / count
            """);
        (double spun, double still) = (Outward(true), Outward(false));
        Expect.True(spun > still + 20, $"spun, the beads lie {spun} out, and else {still}");
    }

    /// <summary>Flung up off the glass by a spin, a bead is gone: it does not lie on above it, in the place of one that would show.</summary>
    [Check]
    public void ABeadFlungOffTheTopIsGone()
    {
        double highest = Of("""
            local chance, highest = chance_from(13), 0
            local drops = Drops.new()
            for _ = 1, 6000 do
                Drops.step(drops, true, false, push({ spinning = true }), chance)
                for _, bead in drops.beads do
                    highest = math.min(highest, bead.y)
                end
            end
            return highest
            """);
        Expect.True(highest > -30, $"the highest bead lay at {highest}");
    }

    /// <summary>A bead that runs on past the time its trail stays wet leaves a fresh one.</summary>
    [Check]
    public void ABeadRunningOnAlwaysLeavesAFreshTrail()
    {
        double stalest = Of("""
            local chance, stalest = chance_from(14), 0
            local drops = Drops.new()
            for _ = 1, 6000 do
                Drops.step(drops, true, false, push({}), chance)
                for _, bead in drops.beads do
                    if bead.speed > 0 then
                        stalest = math.max(stalest, bead.trail.age - bead.trail.holds)
                    end
                end
            end
            return stalest
            """);
        // One that caught on the glass for a moment slips on along the trail it had.
        Expect.True(stalest <= 30, $"a running bead's trail was {stalest} updates past its wet");
    }
}
