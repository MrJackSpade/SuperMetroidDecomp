using Engine.Content;
using Engine.Shared;
using Engine.Tests;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The effects, and the gunship's hatch, whose sprites move apart are shown in those sprites, each one picture placed by every step, and draw on every
/// step what the cartridge's own picture of them all together does: as many pixels, reaching as far each way, where it had them.
/// </summary>
public sealed class ShownInSpritesChecks
{
    /// <summary>
    /// What Mother Brain's charge draws in is one spark shown three times, a sprite for each of the three colours it brightens
    /// through, both ways it is drawn in; the second ends in a burst with a picture of its own (#5531).
    /// </summary>
    [Check]
    public void MotherBrainsChargeDrawsInOneSparkThreeTimes()
    {
        const string sparks = "effects/dust_mother_brain_elbow_charge_particle/";
        Draws("effects/dust_mother_brain_elbow_charge_particle.json",
            ["-12,-17 25x33 3", "-10,-15 21x29 3", "-8,-13 17x25 3", "-6,-11 13x21 3", "-4,-9 9x17 3", "-2,-7 7x13 3"],
            [sparks + "spark_dim.png", sparks + "spark_white.png", sparks + "spark_yellow.png"]);
        Draws("effects/dust_mother_brain_elbow_charge_energy.json",
            ["-12,-16 25x33 3", "-10,-14 21x29 3", "-8,-12 17x25 3", "-6,-10 13x21 3", "-4,-8 9x17 3", "-2,-6 7x13 3", "-4,-4 8x8 44"],
            ["effects/dust_mother_brain_elbow_charge_energy/spark_burst.png", sparks + "spark_dim.png", sparks + "spark_white.png", sparks + "spark_yellow.png"]);
    }

    /// <summary>The stones a rock breaks into are one stone in the four drawings it cools through, shown four times on every step, the first among them (#5533).</summary>
    [Check]
    public void ARockBreaksIntoOneStoneFourTimes()
    {
        const string file = "effects/dust_rock_particles.json", stones = "effects/dust_rock_particles/";
        Draws(file,
            [
                "-8,-8 16x16 204", "-10,-13 20x20 204", "-13,-18 26x23 204", "-15,-20 30x23 204", "-17,-22 34x24 204", "-18,-22 36x23 204",
                "-19,-20 38x21 128", "-21,-19 42x22 128", "-22,-17 44x22 76", "-24,-16 48x23 76", "-25,-14 50x23 52", "-26,-12 52x23 52",
                "-27,-9 54x23 52", "-28,-5 56x23 52", "-29,5 58x19 52", "-30,12 60x19 52",
            ],
            [stones + "stone_ash.png", stones + "stone_cooling.png", stones + "stone_dim.png", stones + "stone_hot.png"]);
        Expect.True(FrameTimeline.Read(ContentLibrary.ForProject(), file).Steps.All(step => step.Pieces is { Count: 4 }), "every step shows four stones");
    }

    /// <summary>The droplets of the splash Samus dives in are one sprite, shown to either side of it wherever there are any, over the spouts while they last (#5536).</summary>
    [Check]
    public void ADivesDropletsAreOneSpriteTwice()
    {
        const string file = "samus/effects/diving_splash.json", folder = "samus/effects/diving_splash/", spouts = folder + "diving_splash_";
        Draws(file,
            [
                "-12,-4 24x20 131", "-8,-8 17x28 145", "-8,-13 16x33 218", "-8,-16 16x35 183", "-8,-21 16x38 183", "-8,-18 16x34 94",
                "-10,-14 20x15 48", "-8,-10 15x8 14", "-8,-6 15x10 14",
            ],
            [
                spouts + "ring.png", spouts + "splashdown.png", spouts + "spouts_high.png", spouts + "spouts_higher.png", spouts + "spouts_highest.png",
                spouts + "spouts_rising.png", spouts + "spouts_sinking.png", folder + "droplets.png",
            ]);
        Expect.Equal("0 0 0 0 2 2 2 2 2", string.Join(" ", FrameTimeline.Read(ContentLibrary.ForProject(), file).Steps
            .Select(step => PicturesOf(step).Count(picture => picture == folder + "droplets.png"))));
    }

    /// <summary>
    /// The burst of an enemy her touch kills is made of the small explosion's pictures, the smoke's, a puff's and a rock's
    /// stones, each shown where the step has it, and of one picture of its own; its sound and its drop come where they did (#5532).
    /// </summary>
    [Check]
    public void TheBurstOfAnEnemyHerTouchKillsIsMadeOfOtherEffectsPictures()
    {
        const string file = "effects/enemy_death_samus_contact.json", explosion = "effects/small_explosion/effect_actor_effect_actor_small_explosion_",
            smoke = "effects/smoke/effect_actor_effect_actor_smoke_", stones = "effects/dust_rock_particles/";
        Draws(file,
            [
                "-11,-12 22x24 452", "-21,-21 43x42 1322", "-30,-30 60x60 1496", "-36,-36 72x72 676", "-40,-40 80x80 352", "-42,-42 84x84 336",
                "-30,-24 60x25 128", "-34,-23 68x26 128", "-36,-21 72x26 76", "-38,-20 76x27 76", "-41,-18 82x27 52", "-45,-16 90x27 52",
                "-47,-13 94x27 52", "-51,-9 102x27 52", "-57,1 114x23 52", "-63,12 126x29 52", "-63,12 126x29 52",
            ],
            [
                stones + "stone_ash.png", stones + "stone_cooling.png", stones + "stone_dim.png", stones + "stone_hot.png",
                "effects/enemy_death_samus_contact/fireball_cluster.png", explosion + "flash.png", explosion + "ring.png", explosion + "scattering.png",
                smoke + "fading.png", smoke + "risen.png", smoke + "rising.png", "effects/smoke_puff/effect_actor_effect_actor_small_dud_shot_smoke_fading.png",
            ]);
        IReadOnlyList<TimelineStep> steps = FrameTimeline.Read(ContentLibrary.ForProject(), file).Steps;
        Expect.Equal("7 sound:enemy_contact_kill:when_idle, 16 drop",
            string.Join(", ", steps.Select((step, at) => (step.Cues, At: at)).Where(step => step.Cues.Count > 0).Select(step => $"{step.At} {string.Join(" ", step.Cues)}")));
        Expect.Equal(33, steps.Sum(step => step.Updates));
    }

    /// <summary>
    /// The gunship's hatch rises as one picture and parts as two halves moved out over a middle that rises between them (#5500):
    /// a half in the three ways it is drawn, the right one the left one flipped, and one middle, of which as much glows on each step
    /// as shows between the halves. Its places are from the corner of the ship's pictures.
    /// </summary>
    [Check]
    public void TheGunshipsHatchPartsAsTwoHalvesOverAMiddle()
    {
        const string opening = "objects/gunship/pad_opening.json", closing = "objects/gunship/pad_closing.json", pad = "objects/gunship/gunship_entrance_pad_";
        string[] pictures = [pad + "half_nearly_open.png", pad + "half_separating.png", pad + "half_splitting.png", pad + "middle.png", pad + "shut.png"];
        Draws(opening,
            [
                "79,18 32x8 244", "79,17 32x8 244", "79,16 32x8 244", "79,14 32x8 244", "79,12 32x9 244", "77,12 36x11 346",
                "75,12 40x10 334", "73,12 44x10 346", "71,12 48x10 374", "69,13 52x11 384", "67,13 56x11 408",
            ],
            pictures);
        Draws(closing,
            [
                "69,13 52x11 384", "71,12 48x10 374", "73,12 44x10 346", "75,12 40x10 334", "77,12 36x11 346", "79,12 32x9 244",
                "79,14 32x8 244", "79,17 32x8 244", "79,18 32x8 244",
            ],
            pictures);

        ContentLibrary content = ContentLibrary.ForProject();
        IReadOnlyList<TimelineStep> steps = FrameTimeline.Read(content, opening).Steps;
        Expect.Equal("40 8 8 8 24 8 7 6 5 4 1", string.Join(" ", steps.Select(step => step.Updates)), "how long each step of it opening lasts");
        foreach (IReadOnlyList<TimelinePiece> pieces in steps.Select(step => step.Pieces).OfType<IReadOnlyList<TimelinePiece>>())
        {
            TimelinePiece left = pieces[pieces.Count - 2], right = pieces[pieces.Count - 1];
            Expect.Equal($"{left.Picture} {PictureTurn.None} {PictureTurn.FlipX}", $"{right.Picture} {left.Turn} {right.Turn}", "its halves");
        }

        Expect.Equal("0 0 0 0 0 4 8 12 18 18 18", string.Join(" ", steps.Select(step =>
            content.MapOf(LaidFor(content, step).Name, ContentLibrary.EmissionMap) is { } map ? content.Shown(map, [], mirrored: false).Drawn.Count(drawn => drawn) : 0)),
            "how many pixels of it glow");
    }

    /// <summary>Checks what every step of a timeline draws, and the pictures all of them are made of.</summary>
    /// <param name="file">The timeline's file.</param>
    /// <param name="drawn">
    /// What each step draws: where what it draws has its left and top edges from the effect's place, how wide and high it is,
    /// and how many pixels it has.
    /// </param>
    /// <param name="pictures">Every picture its steps show, each once, in order of name.</param>
    private static void Draws(string file, string[] drawn, string[] pictures)
    {
        ContentLibrary content = ContentLibrary.ForProject();
        IReadOnlyList<TimelineStep> steps = FrameTimeline.Read(content, file).Steps;
        Expect.Equal(string.Join(", ", drawn), string.Join(", ", steps.Select(step => DrawnBy(content, step))), file);
        Expect.Equal(string.Join(" ", pictures),
            string.Join(" ", steps.SelectMany(PicturesOf).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)), file);
    }

    /// <summary>The pictures a step shows: its pieces', or its one.</summary>
    /// <param name="step">The step, which shows something.</param>
    private static IEnumerable<string> PicturesOf(TimelineStep step) => step.Pieces?.Select(piece => piece.Picture) ?? [step.Picture];

    /// <summary>The picture the game lays for a step, and where its corner lies from the step's offset.</summary>
    /// <param name="content">The library its pictures are read from.</param>
    /// <param name="step">The step, which shows something and is not turned.</param>
    private static (string Name, Vector2I At) LaidFor(ContentLibrary content, TimelineStep step) => content.Laid(step.Pieces is { } pieces
        ? [.. pieces.Select(piece => new PicturePart(piece.Picture, new Vector2I(piece.At.X, piece.At.Y), piece.Turn,
            piece.From is { } from ? new Rect2I(from.X, from.Y, from.Width, from.Height) : null))]
        : [new PicturePart(step.Picture, Vector2I.Zero, PictureTurn.None, null)], PictureTurn.None);

    /// <summary>What a step draws, as <see cref="Draws"/> is told it.</summary>
    /// <param name="content">The library its pictures are read from.</param>
    /// <param name="step">The step, which shows something and is not turned.</param>
    private static string DrawnBy(ContentLibrary content, TimelineStep step)
    {
        (string name, Vector2I at) = LaidFor(content, step);
        ContentLibrary.ShownPicture picture = content.Shown(name, [], mirrored: false);
        (int X, int Y)[] pixels = [.. Enumerable.Range(0, picture.Drawn.Count).Where(pixel => picture.Drawn[pixel])
            .Select(pixel => (step.Offset.X + at.X + pixel % picture.Width, step.Offset.Y + at.Y + pixel / picture.Width))];
        int left = pixels.Min(pixel => pixel.X), top = pixels.Min(pixel => pixel.Y);
        return $"{left},{top} {pixels.Max(pixel => pixel.X) + 1 - left}x{pixels.Max(pixel => pixel.Y) + 1 - top} {pixels.Length}";
    }
}
