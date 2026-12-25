using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>What the grapple beam takes hold of, as a mod answers it for each thing the line meets (<see cref="Decisions.GrappleAttaches"/>).</summary>
public sealed class GrappleAttachesChecks
{
    /// <summary>A room with a plain ceiling five blocks over her head.</summary>
    private static GlitchRoom Ceiling() => GlitchRoom.Open("grapple_attaches", 32, 16, (_, row) => row is 4 or >= 14);

    /// <summary>Play standing under the ceiling with the grapple beam in hand, and with a mod whose code answers <paramref name="answer"/>, or none.</summary>
    /// <param name="answer">What the mod's function gives, in Luau; null for no mod.</param>
    private static GlitchPlay Play(string? answer)
    {
        var play = new GlitchPlay(Ceiling(), PixelPosition.FromWhole(256, 203), Facing.Right, projectMods: [], tasSync: false);
        if (answer is not null)
        {
            play.InstallMade(("decisions.json", """{ "grapple_attaches": { "code": "code/grapple.luau" } }"""),
                ("code/grapple.luau", $"""
                    --!strict
                    local Grapple = {"{}"}
                    function Grapple.grapple_attaches(room: Room, met: GrappleMet, beneath: boolean): boolean
                        {answer}
                    end
                    return Grapple
                    """));
        }

        play.Give(Equipment.GrappleBeam);
        play.Samus.Arm(Equipment.GrappleBeam);
        play.Steps(10);
        return play;
    }

    /// <summary>Her line, fired straight up and held until it takes hold or is gone.</summary>
    /// <param name="play">The play, in which she stands.</param>
    private static SamusGrapple FiredUp(GlitchPlay play)
    {
        SamusGrapple line = play.Samus.Grapple ?? throw new CheckFailedException("Samus has no grapple beam.");
        Held(play, 4, GameAction.Up);
        for (int update = 0; update < 60 && !line.IsLatched; update++)
            play.Step(GameAction.Up, GameAction.Attack);
        return line;
    }

    /// <summary>With no mod the line does not hold a plain ceiling; with one that says so of terrain it does, and lets go with the shot.</summary>
    [Check]
    public void AModHasTheLineHoldPlainTerrain()
    {
        using (GlitchPlay plain = Play(null))
            Expect.False(FiredUp(plain).IsLatched, "the game's line does not hold a plain ceiling");

        using GlitchPlay play = Play("return beneath or met.type == \"terrain\"");
        SamusGrapple line = FiredUp(play);
        Expect.True(line is { IsLatched: true, HoldsBlock: true }, "the line holds the ceiling");
        Held(play, 20, GameAction.Attack);
        Expect.True(line.IsLatched, "and goes on holding it");
        play.Steps(4);
        Expect.False(line.IsOut, "until the shot is let go");
    }

    /// <summary>
    /// An enemy the line cannot hold is held where a mod says so of that enemy, the line's end moving with it, until it dies; one the line
    /// holds is not where a mod says no; and another enemy is as it was either way.
    /// </summary>
    [Check]
    public void AModAnswersForEachEnemy()
    {
        const string zoomer = "enemies/zoomer.json", grappled = "enemies/grapple_ripper.json";
        Expect.False(Holds(null, zoomer, out _), "the game's line does not hold a Zoomer");
        Expect.True(Holds(null, grappled, out _), "and holds the Ripper made for it");
        Expect.True(Holds($"return beneath or met.definition == \"{zoomer}\"", zoomer, out bool followed), "a mod has it hold the Zoomer");
        Expect.True(followed, "which it moves with, and lets go of as it dies");
        Expect.False(Holds($"return beneath or met.definition == \"{zoomer}\"", "enemies/sidehopper.json", out _), "and nothing else");
        Expect.False(Holds("return beneath and met.type ~= \"enemy\"", grappled, out _), "a mod has it not hold the Ripper");
        Expect.True(Holds("return met.enemy ~= nil and met.enemy:energy() > 0", zoomer, out _), "code is given the enemy itself");
    }

    /// <summary>Whether her line, fired up at an enemy of <paramref name="definition"/> held still over her, takes hold of it.</summary>
    /// <param name="answer">The mod's answer, or null for no mod.</param>
    /// <param name="definition">The enemy's data file.</param>
    /// <param name="followed">Whether the line's end then moved with the enemy, and was let go of as the enemy died.</param>
    private static bool Holds(string? answer, string definition, out bool followed)
    {
        using GlitchPlay play = Play(answer);
        Room room = play.Room;
        Enemy enemy = room.Content.MakeEnemy(definition);
        PixelPosition over = PixelPosition.FromWhole(256, 120);
        enemy.Position = over;
        room.Spawn(enemy);
        SamusGrapple line = play.Samus.Grapple ?? throw new CheckFailedException("Samus has no grapple beam.");
        Held(play, 4, GameAction.Up);
        followed = false;
        for (int update = 0; update < 40 && !line.IsLatched; update++)
        {
            enemy.Position = over;
            play.Step(GameAction.Up, GameAction.Attack);
        }

        if (!line.IsLatched || line.HoldsBlock)
            return false;
        PixelPosition before = line.Anchor, stood = enemy.Position;
        enemy.Position += PixelOffset.FromWhole(5, 0);
        followed = line.Anchor - before == enemy.Position - stood;
        enemy.Die();
        Held(play, 3, GameAction.Attack);
        followed &= !line.IsLatched;
        return true;
    }

    /// <summary>Plays <paramref name="updates"/> updates with <paramref name="held"/> held.</summary>
    private static void Held(GlitchPlay play, int updates, GameAction held)
    {
        for (int update = 0; update < updates; update++)
            play.Step(held);
    }
}
