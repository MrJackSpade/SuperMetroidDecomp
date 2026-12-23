using Engine.Actors;
using Engine.Shared;
using Engine.Tests;
using Game.Compatibility;
using Game.Enemies;

namespace Game.Tests.Glitches;

/// <summary>
/// Shaktool's attack, which the cartridge cut off and a mod's room may have it make (#5472), does in a made-up room what the
/// cartridge's code for it does ($AA:DAE5 to $AA:DB0D, its lists from $AA:D9EA, its orbs $86:BD68 to $86:BE4E).
/// </summary>
public sealed class ShaktoolAttackChecks
{
    /// <summary>How many updates the chain stands stopped for its attack.</summary>
    private const int Stopped = 576;

    /// <summary>How many updates the head waits before it recoils and fires, and before it recovers.</summary>
    private const int HeadWaits = 128;

    /// <summary>The game's own Shaktool, whose setting is left as it is, never stops to attack.</summary>
    [Check]
    public void AShaktoolLeftAsItIsNeverAttacks()
    {
        using GlitchPlay play = Begin("shaktool_plain", attacks: null, out Shaktool shaktool);
        Expect.True(!shaktool.Attacks, "its setting");
        shaktool.Values.AttackChanceBits = 0;
        for (int update = 1; update <= 300; update++)
        {
            play.Step();
            Expect.True(shaktool.Playing != "head_attack" && !Orbs(play).Any(), $"update {update}");
        }
    }

    /// <summary>It attacks on the updates where the number it draws has none of five bits set, one more number each update it curls.</summary>
    [Check]
    public void AShaktoolAttacksByTheCartridgesChance()
    {
        using GlitchPlay play = Begin("shaktool_chance", attacks: true, out Shaktool shaktool);
        Expect.Equal(0x8431, shaktool.Values.AttackChanceBits, "the bits, as its data has them");
        play.Session.Random.Restart(CartridgeRandom.PowerOn);
        for (int update = 1; update <= 100; update++)
        {
            play.Step();
            // Its draw is the last of the update but for Samus's bubbles, which she lets out none of.
            Expect.True(shaktool.Playing != "head_attack", $"update {update}: not yet");
            if ((play.Session.Random.Last.Number & 0x8431) != 0)
                continue;
            play.Step();
            Expect.Equal("head_attack", shaktool.Playing, $"its number on update {update} has none of the bits");
            return;
        }

        throw new CheckFailedException("No number of a hundred began its attack.");
    }

    /// <summary>
    /// Its chain stops for 576 updates. After 128 its head, which points down, moves a pixel up and fires three orbs down, and
    /// moves back after 128 more. The first flies at once, the second 7 pixels behind it and the third 11, and only the first
    /// hurts. When the first meets the floor all three are gone.
    /// </summary>
    [Check]
    public void AShaktoolStopsAndFiresThreeOrbs()
    {
        using GlitchPlay play = Begin("shaktool_attack", attacks: true, out Shaktool shaktool);
        shaktool.Values.AttackChanceBits = 0;
        play.Step();
        shaktool.Attacks = false;
        Expect.Equal("head_down", shaktool.Playing, "its far saw has settled it, and its head's turn is past");
        PixelPosition head = shaktool.Position;

        play.Steps(HeadWaits);
        Expect.Equal("head_attack", shaktool.Playing, "its head, on its next turn");
        Expect.Equal(head, shaktool.Position, "its head has stood still");
        Expect.True(!Orbs(play).Any(), "nothing fired yet");
        play.Step();
        Expect.Equal(head + PixelOffset.FromWhole(0, -1), shaktool.Position, "it recoils");
        ShaktoolOrb[] orbs = [.. Orbs(play)];
        Expect.Equal(3, orbs.Length, "the orbs");
        ShaktoolOrb lead = orbs.Single(orb => orb.Settings.DeliversHit);
        Expect.Equal(10, lead.Hit.Damage, "what the first takes of her energy");

        play.Steps(20);
        PixelPosition before = lead.Position;
        play.Step();
        Expect.Equal(before + PixelOffset.FromWhole(0, 1), lead.Position, "it flies down a pixel an update");
        Expect.Equal("7 11", string.Join(' ', orbs.Where(orb => orb != lead).Select(orb => lead.Position.Y.Whole - orb.Position.Y.Whole).Order()), "how far the others are behind");

        int stood = HeadWaits + 1 + 21;
        for (; stood < 2 * HeadWaits; stood++)
            play.Step();
        Expect.Equal(head + PixelOffset.FromWhole(0, -1), shaktool.Position, "it holds its recoil");
        play.Step();
        Expect.Equal(head, shaktool.Position, "and recovers");
        for (stood++; stood < Stopped; stood++)
            play.Step();
        Expect.True(lead.HasEnded, "the first has met the floor");
        Expect.True(!Orbs(play).Any(), "and the others are gone with it");
        Expect.Equal("head_attack", shaktool.Playing, "its far saw has let the chain go, after its head's turn");
        play.Step();
        Expect.True(shaktool.Playing != "head_attack", $"and its head is turned again: {shaktool.Playing}");
    }

    /// <summary>The orbs in the room that have not ended.</summary>
    /// <param name="play">The play the room is of.</param>
    private static IEnumerable<ShaktoolOrb> Orbs(GlitchPlay play) =>
        play.Room.Projectiles.OfType<ShaktoolOrb>().Where(orb => !play.Room.IsLeaving(orb));

    /// <summary>
    /// Begins play in a made-up room of 32 blocks by 16 with one Shaktool in its middle, not yet at its first turn and far from
    /// every wall, and a ledge at its top left for Samus.
    /// </summary>
    /// <param name="name">The room's name.</param>
    /// <param name="attacks">Whether it attacks; its setting is left as it is with null.</param>
    /// <param name="shaktool">The Shaktool.</param>
    private static GlitchPlay Begin(string name, bool? attacks, out Shaktool shaktool)
    {
        Shaktool? made = null;
        GlitchRoom room = GlitchRoom.Open(name, 32, 16, (column, row) => row == 14 || (row == 6 && column < 5)) with
        {
            Furnishing = () =>
            {
                made = Godot.ResourceLoader.Load<Godot.PackedScene>("res://game/enemies/shaktool/shaktool.tscn").Instantiate<Shaktool>();
                made.Position = PixelPosition.FromWhole(300, 120);
                if (attacks is { } given)
                    made.Attacks = given;
                return [made];
            },
        };
        var play = new GlitchPlay(room, PixelPosition.FromWhole(40, 75), Facing.Right);
        play.Samus.Values.BreathBubbleEvery = int.MaxValue;
        shaktool = made ?? throw new CheckFailedException("The Shaktool was not made.");
        return play;
    }
}
