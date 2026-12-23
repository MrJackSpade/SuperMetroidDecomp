using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Enemies;

namespace Game.Tests.Glitches;

/// <summary>An Sbug is harmless: every one the cartridge places ignores Samus, and passes through her and her shots. It points the way it runs.</summary>
public sealed class SbugChecks
{
    /// <summary>An Sbug lying on Samus takes none of her energy and leaves her where she stands, and no shot of hers can hit it.</summary>
    [Check]
    public void AnSbugNeitherHurtsSamusNorMeetsHerShots()
    {
        Sbug? made = null;
        GlitchRoom room = GlitchRoom.Open("sbug", 32, 16, (_, row) => row == 14) with
        {
            Furnishing = () =>
            {
                made = Godot.ResourceLoader.Load<Godot.PackedScene>("res://game/enemies/sbug/sbug.tscn").Instantiate<Sbug>();
                made.Look = "climb_default";
                // It is never set off, so that it stays on her.
                made.ActivationDistance = 0;
                made.Position = PixelPosition.FromWhole(256, 203);
                return [made];
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(256, 203), Facing.Right);
        Sbug sbug = made ?? throw new CheckFailedException("The Sbug was not made.");
        int energy = play.Samus.Inventory.Amount(Amounts.Energy);
        for (int update = 0; update < 30; update++)
        {
            play.Step();
            Expect.True(sbug.BodyHalfWidth > 0 && play.Samus.BodyRect.Overlaps(sbug.OwnRect!.Value), $"update {update}: the Sbug lies on her");
            Expect.Equal(energy, play.Samus.Inventory.Amount(Amounts.Energy), $"update {update}: her energy");
            Expect.False(play.Samus.IsInvincible, $"update {update}: she was not hurt");
        }

        Expect.Equal(256, play.Samus.Position.X.Whole, "she was not knocked back");
        Expect.False(sbug.IsHitBy(HitSide.Player), "her shots pass it by");
    }

    /// <summary>Along each of the eight headings an Sbug shows the timeline named for the way it runs (#5483).</summary>
    [Check]
    public void AnSbugShowsTheTimelineNamedForTheWayItRuns()
    {
        var start = PixelPosition.FromWhole(256, 120);
        var made = new List<Sbug>();
        GlitchRoom room = GlitchRoom.Open("sbug_headings", 32, 16, (_, row) => row == 14) with
        {
            Furnishing = () =>
            {
                made.Clear();
                Godot.PackedScene scene = Godot.ResourceLoader.Load<Godot.PackedScene>("res://game/enemies/sbug/sbug.tscn");
                for (int eighth = 0; eighth < 8; eighth++)
                {
                    Sbug sbug = scene.Instantiate<Sbug>();
                    (sbug.Look, sbug.Position, sbug.Heading, sbug.Speed, sbug.ActivationDistance) = ("climb_default", start, eighth * 32, 2, 200);
                    made.Add(sbug);
                }

                return made;
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(256, 203), Facing.Right);
        for (int update = 0; update < 20; update++)
            play.Step();
        Expect.Equal(8, made.Count);
        foreach (Sbug sbug in made)
        {
            int across = sbug.Position.X.Whole.CompareTo(start.X.Whole), down = sbug.Position.Y.Whole.CompareTo(start.Y.Whole);
            Expect.True(across != 0 || down != 0, $"heading {sbug.Heading}: it has run");
            string way = (down < 0 ? "_up" : down > 0 ? "_down" : "") + (across < 0 ? "_left" : across > 0 ? "_right" : "");
            Expect.Equal("facing" + way, sbug.Playing, $"heading {sbug.Heading}");
        }
    }
}
