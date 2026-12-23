using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Projectiles;
using Segment = SuperMetroid.Core.Samus.Projectiles.SamusProjectileSegment;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The sprites her shots are drawn from. The cartridge has a picture for every way a shot flies; each is written here as what
/// it is: one drawing, shown turned to the way it flies, and parts that move apart are each a sprite that is moved. What each of the cartridge's pictures is drawn from is said by
/// <see cref="LookOf"/>, and held to the cartridge's picture, pixel for pixel, as it is written (<see cref="ShotLookOf"/>).
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>One sprite, or a piece of one, of what a step of a shot's timeline shows.</summary>
    /// <param name="Sprite">The composition whose picture it is, drawn about the shot's place.</param>
    /// <param name="X">How far right of where its picture has it the sprite is shown, before the step is turned.</param>
    /// <param name="Y">How far below.</param>
    /// <param name="From">The piece of the picture that is shown, its corner measured from the shot's place in the picture; null for all of it.</param>
    private sealed partial record ShotPiece(ProjectileSpriteId Sprite, int X = 0, int Y = 0, (int Left, int Top, int Width, int Height)? From = null);

    /// <summary>What one of the cartridge's pictures of a shot is drawn from.</summary>
    /// <param name="Turn">How all of it is turned about the shot's place, last.</param>
    /// <param name="Pieces">Its sprites, the first the furthest beneath.</param>
    private sealed partial record ShotLook(PictureTurn Turn, IReadOnlyList<ShotPiece> Pieces);

    /// <summary>The turns that make a drawing of a shot flying right into one flying each of the other ways.</summary>
    private const PictureTurn TurnedLeft = PictureTurn.FlipX, TurnedDown = PictureTurn.SwapAxes | PictureTurn.FlipX,
        TurnedUp = PictureTurn.SwapAxes | PictureTurn.FlipY | PictureTurn.FlipX, TurnedRound = PictureTurn.FlipY | PictureTurn.FlipX;

    /// <summary>What each frame of a sheet of her shots draws (<see cref="FrameDots"/>), by the sheet and the frame's name.</summary>
    private readonly Dictionary<(string Sheet, string Frame), IReadOnlyDictionary<(int X, int Y), (RgbaPixel Colour, int Region)>> _shotDots = [];

    /// <summary>What a picture of a shot is drawn from.</summary>
    /// <param name="pictured">The beams in whose colours it is drawn; null for the pictures every beam shares.</param>
    /// <param name="shown">The cartridge's picture. One that is a drawing of its own is drawn from itself.</param>
    private static ShotLook LookOf(SamusBeamCombination? pictured, ProjectileSpriteId shown) => shown.Group switch
    {
        ProjectileSpriteGroup.Missile or ProjectileSpriteGroup.SuperMissile => OneDrawingTurned(shown),
        // In other beams' colours the Power Beam's pictures are other things: the frames the Ice Beam's shot spins through.
        ProjectileSpriteGroup.Power when pictured == SamusBeamCombination.Power => OneDrawingTurned(shown),
        ProjectileSpriteGroup.Wave => WaveOrb(shown),
        ProjectileSpriteGroup.ChargedWave when shown.Pose.Contains('.', StringComparison.Ordinal) => ChargedWavePair(shown),
        // What both start as is the Power Beam's strip, and charged the Spazer's.
        ProjectileSpriteGroup.Plasma or ProjectileSpriteGroup.PlasmaStartup or ProjectileSpriteGroup.PlasmaWave => PlasmaBars(shown),
        ProjectileSpriteGroup.Power or ProjectileSpriteGroup.SpazerStartup when pictured is { } beams && beams.HasPlasma => PlasmaBars(shown),
        ProjectileSpriteGroup.Spazer or ProjectileSpriteGroup.ChargedSpazer => SpazerBars(shown),
        ProjectileSpriteGroup.Power or ProjectileSpriteGroup.SpazerStartup when pictured is { } beams && beams.HasSpazer => SpazerBars(shown),
        _ => new ShotLook(PictureTurn.None, [new ShotPiece(shown)]),
    };

    /// <summary>One of the bars the Spazer's and the Plasma Beam's shots are made of, at its full length.</summary>
    /// <param name="Sprite">The composition that shows it, its middle at the shot's place.</param>
    /// <param name="Length">How many pixels long it is, across, or down for a slanted one.</param>
    /// <param name="Slanted">Whether it flies down and right rather than straight across.</param>
    private sealed partial record ShotBar(ProjectileSpriteId Sprite, int Length, bool Slanted);

    /// <summary>The turn that stands a bar lying across upright, a quarter clockwise: one flying up as one flying down.</summary>
    private const PictureTurn Upright = TurnedDown;

    /// <summary>
    /// A bar as far as it has grown (#5520): so much of it from the end it begins at, with its middle at the shot's place.
    /// Every shorter bar the cartridge draws is that much of the full one, but for the slanted thick ones, whose cut end is
    /// drawn otherwise.
    /// </summary>
    /// <param name="bar">The bar.</param>
    /// <param name="length">How many pixels of it show; all of them for its own length.</param>
    private static ShotPiece Grown(ShotBar bar, int length)
    {
        if (length == bar.Length)
            return new ShotPiece(bar.Sprite);
        int back = (bar.Length - length) / 2;
        if (!bar.Slanted)
            return new ShotPiece(bar.Sprite, back, 0, (-bar.Length / 2, -4, length, 8));

        // As wide as it is tall, and the little a slanted bar reaches past that on either side.
        int across = length / 2 + 2;
        return new ShotPiece(bar.Sprite, back, back, (-back - across, -bar.Length / 2, 2 * across, length));
    }

    /// <summary>The way a pose says a bar flies, and which of the bars flying so it says it is: "Short", "Long", "Thick", or nothing.</summary>
    /// <param name="named">The first of the pose's words, as "DownRightThick".</param>
    private static (string Way, string Bar) BarNamed(string named)
    {
        string bar = new[] { "Short", "Long", "Thick" }.SingleOrDefault(ending => named.EndsWith(ending, StringComparison.Ordinal)) ?? "";
        return (named[..^bar.Length], bar);
    }

    /// <summary>One sprite shown at each of several places, turned together.</summary>
    /// <param name="turn">The turn, done last.</param>
    /// <param name="sprite">The sprite.</param>
    /// <param name="above">How far below the places it is shown, before the turn; above them where it is below nought.</param>
    /// <param name="places">The places, from the shot's own, before the turn; the first the furthest beneath.</param>
    private static ShotLook ShownAt(PictureTurn turn, ShotPiece sprite, int above, params (int X, int Y)[] places) =>
        new(turn, [.. places.Select(place => sprite with { X = sprite.X + place.X, Y = sprite.Y + place.Y + above })]);

    /// <summary>
    /// The Plasma Beam's shots: one bar, straight or slanted, thin or thick, as far as it has grown (#5520), and with the Wave Beam
    /// that bar twice, moved apart (#5521). A bar flying up is the one flying right turned, and one flying up and right the one
    /// flying down and right mirrored. The slanted thick bars are each a drawing of their own; and two slanted long or thick bars
    /// furthest apart but one are not drawn as the bar is at their outer ends, and are one picture.
    /// </summary>
    /// <param name="shown">The picture, whose pose is the way the shot flies, which bar it is, and how long or how far apart.</param>
    private static ShotLook PlasmaBars(ProjectileSpriteId shown)
    {
        string[] pose = shown.Pose.Split('.');
        (string way, string bar) = BarNamed(pose[0]);
        string stage = pose.Length > 1 ? pose[1] : "";
        bool slanted = IsSlanted(way), thick = bar == "Thick", upright = way is "Up" or "Vertical", lobes = stage.StartsWith("Lobes", StringComparison.Ordinal);
        PictureTurn turn = way switch
        {
            "Right" or "Left" or "Horizontal" or "DownRight" => PictureTurn.None,
            "Up" or "Vertical" => Upright,
            "UpRight" => PictureTurn.FlipX,
            _ => throw new InvalidDataException($"The shot {shown.Name} flies no way this knows."),
        };
        if (slanted && bar != "Short" && stage == "LobesFar")
            return ShownAt(turn, new ShotPiece(new ProjectileSpriteId(shown.Group, $"DownRight{bar}.{stage}")), 0, (0, 0));

        // The full bars, which with the Wave Beam are also the middle of its swing.
        ShotBar Full(string named, int length) => new(new ProjectileSpriteId(ProjectileSpriteGroup.PlasmaStartup, $"{named}.Full"), length, slanted);
        ShotBar full = slanted ? Full("DownRight", 40) : Full(thick ? "RightThick" : "Right", 56);
        ShotPiece sprite = slanted && thick
            ? new ShotPiece(new ProjectileSpriteId(shown.Group, $"DownRightThick.{(lobes ? "Core" : stage)}"))
            : Grown(full, shown.Group switch
            {
                // What it starts as, which the Spazer's shots start as too, is the Power Beam's strip where it is thin and flies across.
                ProjectileSpriteGroup.Power or ProjectileSpriteGroup.SpazerStartup => 8,
                ProjectileSpriteGroup.Plasma => slanted ? 24 : 32,
                ProjectileSpriteGroup.PlasmaWave => bar != "Short" ? full.Length : slanted ? 24 : 32,
                _ => stage switch
                {
                    "Core" => 8,
                    "Short" => slanted ? 16 : 24,
                    "Long" => slanted ? 32 : 48,
                    "Full" => full.Length,
                    _ => throw new InvalidDataException($"The shot {shown.Name} is of no length this knows."),
                },
            });

        // The thick bar flying up is drawn a pixel further right than the one flying right turned: above it, before it is turned.
        int above = upright && thick ? -1 : 0;
        if (!lobes)
            return ShownAt(turn, sprite, above, (0, 0));
        int swing = SwingStage(stage), far = (slanted ? SwingsSlanted : SwingsStraight)[swing];
        if (slanted)
            return ShownAt(turn, sprite, above, (far + 1, -far), (-far, far));

        // Flying up, the two lie a pixel closer than flying right, but for the second place.
        return ShownAt(turn, sprite, above, (0, -far), (0, upright && stage != "LobesMidway" ? far - 1 : far));
    }

    /// <summary>The stages of the Spazer's three bars moving apart, as the poses name them, from the first.</summary>
    private static readonly string[] SpreadStages = ["Splitting", "Parting", "Spreading", "NearlySpread", "Spread"];

    /// <summary>
    /// How far the Spazer's outer bars lie from the middle one at each of <see cref="SpreadStages"/>: flying straight; thick,
    /// flying up or down.
    /// </summary>
    private static readonly int[] SpreadsStraight = [4, 8, 13, 15, 16], SpreadsUprightThick = [4, 12, 17, 19, 20];

    /// <summary>
    /// The Spazer's shots (#5503): one bar, straight or slanted, thin or thick, as far as it has grown (#5520), and then that
    /// bar three times, the outer two moved from the middle one, which lies over them. The straight bar is drawn flying left
    /// and the slanted one flying down and right; each is turned to the other ways. The slanted thick bars are each a drawing of their own.
    /// </summary>
    /// <param name="shown">The picture, whose pose is the way the shot flies, whether it is thick, and how long or how far apart.</param>
    private static ShotLook SpazerBars(ProjectileSpriteId shown)
    {
        string[] pose = shown.Pose.Split('.');
        (string way, string bar) = BarNamed(pose[0]);
        string stage = pose.Length > 1 ? pose[1] : "";
        bool slanted = IsSlanted(way), thick = bar == "Thick", upright = way == "Vertical", startingUp = shown.Group == ProjectileSpriteGroup.SpazerStartup;
        PictureTurn turn = way switch
        {
            "Left" or "Horizontal" or "DownRight" => PictureTurn.None,
            "Right" or "DownLeft" => PictureTurn.FlipX,
            "Up" or "Vertical" => Upright,
            "Down" => TurnedUp,
            "UpRight" => PictureTurn.FlipY,
            "UpLeft" => TurnedRound,
            _ => throw new InvalidDataException($"The shot {shown.Name} flies no way this knows."),
        };
        var full = new ShotBar(new ProjectileSpriteId(ProjectileSpriteGroup.ChargedSpazer, $"{(slanted ? "DownRight" : thick ? "HorizontalThick" : "Left")}.Seed"), slanted ? 24 : 32, slanted);
        ShotPiece sprite = slanted && thick
            ? new ShotPiece(new ProjectileSpriteId(shown.Group, $"DownRightThick.{(startingUp ? stage : "Seed")}"))
            : Grown(full, shown.Group switch
            {
                ProjectileSpriteGroup.Power => 8,
                ProjectileSpriteGroup.SpazerStartup => stage == "Short" ? 8 : 16,
                ProjectileSpriteGroup.Spazer => 16,
                _ => full.Length,
            });

        // The thick bar flying up or down is drawn a pixel further right than the one flying across turned.
        int above = upright ? -1 : 0, apart = Array.IndexOf(SpreadStages, stage);
        if (apart < 0)
            return ShownAt(turn, sprite, above, (0, 0));
        if (!slanted)
        {
            int far = (upright ? SpreadsUprightThick : SpreadsStraight)[apart];
            return ShownAt(turn, sprite, above, (0, -far), (0, far), (0, 0));
        }

        ((int X, int Y) one, (int X, int Y) other) = thick ? SlantedThickSpread(apart, goingUp: way == "UpRight") : SlantedSpread(apart);
        return ShownAt(turn, sprite, above, one, other, (0, 0));
    }

    /// <summary>Where the outer two of the Spazer's slanted thin bars lie from the middle one, before they are turned.</summary>
    /// <param name="apart">Which of <see cref="SpreadStages"/> they are at.</param>
    private static ((int X, int Y) One, (int X, int Y) Other) SlantedSpread(int apart)
    {
        // As far across as down, but for the first, which is not the same on either side.
        int far = SpreadStages[apart] switch { "Parting" => 6, "Spreading" => 9, "NearlySpread" => 11, _ => 12 };
        return SpreadStages[apart] == "Splitting" ? ((2, -3), (-3, 2)) : ((far, -far), (-far, far));
    }

    /// <summary>Where the outer two of the Spazer's slanted thick bars lie from the middle one, before they are turned.</summary>
    /// <param name="apart">Which of <see cref="SpreadStages"/> they are at.</param>
    /// <param name="goingUp">Whether they fly up and right, which the cartridge spaces a pixel closer in places.</param>
    private static ((int X, int Y) One, (int X, int Y) Other) SlantedThickSpread(int apart, bool goingUp)
    {
        return (SpreadStages[apart], goingUp) switch
        {
            ("Splitting", false) => ((2, -3), (-2, 3)),
            ("Splitting", true) => ((2, -3), (-2, 2)),
            ("Parting", _) => ((6, -7), (-6, 7)),
            ("Spreading", _) => ((9, -10), (-9, 10)),
            ("NearlySpread", false) => ((13, -15), (-13, 15)),
            ("NearlySpread", true) => ((13, -14), (-13, 14)),
            _ => ((14, -15), (-14, 15)),
        };
    }

    /// <summary>The Power Beam's shot fired left, which is also the Wave Beam's orb in the middle of its swing and near it.</summary>
    private static readonly ProjectileSpriteId PowerFiredLeft = new(ProjectileSpriteGroup.Power, "Left");

    /// <summary>The frames the Wave Beam's other two orbs are cut from, each as it swings furthest up beside a shot flying right.</summary>
    private static readonly ProjectileSpriteId OrbMidway = new(ProjectileSpriteGroup.Wave, "Right.UpMidway"), OrbAtPeak = new(ProjectileSpriteGroup.Wave, "Right.UpPeak");

    /// <summary>Charged Wave's orb and its starburst, each as its core shows it at the shot's place.</summary>
    private static readonly ProjectileSpriteId ChargedWaveOrb = new(ProjectileSpriteGroup.ChargedWave, "Core"), ChargedWaveStarburst = new(ProjectileSpriteGroup.ChargedWave, "CoreStarburst");

    /// <summary>
    /// The sprites no frame of the cartridge's shows at the shot's place, by the name of the frame each is cut from: the
    /// Wave Beam's orbs further out in their swing. Each has a name of its own, and where its middle lies in the frame, from
    /// which it is moved to the shot's place as it is written (#5502).
    /// </summary>
    private static readonly Dictionary<string, (string File, int X, int Y)> WaveOrbs = new(StringComparer.Ordinal)
    {
        [ProjectileSheetFrames.ProjectileFrame(OrbMidway)] = ("wave_orb_midway", 0, -13),
        [ProjectileSheetFrames.ProjectileFrame(OrbAtPeak)] = ("wave_orb_peak", 0, -16),
    };

    /// <summary>The stages of the swing of a shot with the Wave Beam, from its middle outward, as the poses name them.</summary>
    private static readonly string[] SwingStages = ["Near", "Midway", "Far", "Peak"];

    /// <summary>
    /// How far from the shot's place its orbs swing at each of <see cref="SwingStages"/>, beside one flying straight; and, along
    /// each axis, beside one flying slanted, uncharged and charged.
    /// </summary>
    private static readonly int[] SwingsStraight = [8, 13, 15, 16], SwingsSlanted = [6, 9, 11, 12], ChargedSwingsSlanted = [5, 7, 9, 10];

    /// <summary>Whether a way a shot flies, by its name in a pose, is slanted: "UpRight", not "Up".</summary>
    /// <param name="way">The way.</param>
    private static bool IsSlanted(string way) => way is "UpRight" or "UpLeft" or "DownRight" or "DownLeft";

    /// <summary>Which stage of a swing a pose shows, as its place in <see cref="SwingStages"/>.</summary>
    /// <param name="swing">What the pose says of the swing: a side and then the stage, or the stage first.</param>
    private static int SwingStage(string swing) => Array.FindIndex(SwingStages, stage => swing.Contains(stage, StringComparison.Ordinal)) is >= 0 and int found
        ? found
        : throw new InvalidDataException($"The pose \"{swing}\" of a shot of the Wave Beam names no stage of its swing.");

    /// <summary>How far right and below a place so far to a side lies, along each axis the side is on.</summary>
    /// <param name="side">The side, by its name in a pose.</param>
    /// <param name="far">How far, along each axis.</param>
    private static (int X, int Y) To(string side, int far) => (
        side.EndsWith("Right", StringComparison.Ordinal) ? far : side.EndsWith("Left", StringComparison.Ordinal) ? -far : 0,
        side.StartsWith("Down", StringComparison.Ordinal) ? far : side.StartsWith("Up", StringComparison.Ordinal) ? -far : 0);

    /// <summary>The Wave Beam's shot, one orb that swings from side to side: which of its three orbs it is there, moved out.</summary>
    /// <param name="shown">The picture, whose pose is the way the shot flies, the side the orb is to and how far out.</param>
    private static ShotLook WaveOrb(ProjectileSpriteId shown)
    {
        string[] pose = shown.Pose.Split('.');
        int stage = SwingStage(pose[1]);
        (int x, int y) = To(pose[1][..^SwingStages[stage].Length], (IsSlanted(pose[0]) ? SwingsSlanted : SwingsStraight)[stage]);
        return new ShotLook(PictureTurn.None, [new ShotPiece(SwingStages[stage] switch { "Near" => PowerFiredLeft, "Peak" => OrbAtPeak, _ => OrbMidway }, x, y)]);
    }

    /// <summary>The charged Wave Beam's shot away from its middle: the orb to one side and the starburst, over it, as far to the other.</summary>
    /// <param name="shown">The picture, whose pose is the way the shot flies, how far out the two are and whether they have changed sides.</param>
    private static ShotLook ChargedWavePair(ProjectileSpriteId shown)
    {
        string[] pose = shown.Pose.Split('.');
        bool changedSides = pose[1].Contains("Orb", StringComparison.Ordinal);
        int stage = SwingStage(pose[1]), far = (IsSlanted(pose[0]) ? ChargedSwingsSlanted : SwingsStraight)[stage];
        // Slanted and nearest, the two lie a pixel closer once they have changed sides.
        if (changedSides && IsSlanted(pose[0]) && stage == 0)
            far--;
        (int x, int y) = To(pose[0] switch
        {
            "Right" => "Up", "Down" => "Left", "DownRight" => "UpRight", "UpRight" => "UpLeft",
            _ => throw new InvalidDataException($"The shot {shown.Name} flies no way this knows."),
        }, changedSides ? -far : far);
        return new ShotLook(PictureTurn.None, [new ShotPiece(ChargedWaveOrb, x, y), new ShotPiece(ChargedWaveStarburst, -x, -y)]);
    }

    /// <summary>
    /// A shot that has one drawing flying straight and one flying slanted (#5505): the ones flying right, and up and right,
    /// turned to the way it flies.
    /// </summary>
    /// <param name="shown">The picture, whose pose is the way it flies.</param>
    private static ShotLook OneDrawingTurned(ProjectileSpriteId shown)
    {
        (string drawn, PictureTurn turn) = shown.Pose switch
        {
            "Right" => ("Right", PictureTurn.None),
            "Left" => ("Right", TurnedLeft),
            "Up" => ("Right", TurnedUp),
            "Down" => ("Right", TurnedDown),
            "UpRight" => ("UpRight", PictureTurn.None),
            "UpLeft" => ("UpRight", PictureTurn.FlipX),
            "DownRight" => ("UpRight", PictureTurn.FlipY),
            "DownLeft" => ("UpRight", TurnedRound),
            _ => throw new InvalidDataException($"The shot {shown.Name} flies no way this knows."),
        };
        // The missile flying down is drawn a pixel further right than the others turned: above it, before it is turned down.
        int above = shown is { Group: ProjectileSpriteGroup.Missile, Pose: "Down" } ? -1 : 0;
        return new ShotLook(turn, [new ShotPiece(new ProjectileSpriteId(shown.Group, drawn), Y: above)]);
    }

    /// <summary>
    /// What a burst is drawn from, cut so that what is shown has the middle of its own beams' pictures: a burst drawn in depth
    /// stands at the middle of its picture. The canvas of the Spazer with the Ice Beam has it half a pixel left of the burst's
    /// place, and that of the Ice Beam, whose folder keeps the burst for both, at the place: of the kept picture the largest
    /// piece with that middle is shown (#5516). Any other look, and a burst whose kept picture has its beams' middle, is left as it is.
    /// </summary>
    /// <param name="pictured">The beams in whose colours it is drawn; null for the pictures every beam shares.</param>
    /// <param name="shown">The cartridge's picture.</param>
    /// <param name="look">What it is drawn from.</param>
    private ShotLook AboutItsBeamsMiddle(SamusBeamCombination? pictured, ProjectileSpriteId shown, ShotLook look)
    {
        if (shown.Group != ProjectileSpriteGroup.BeamExplosion || pictured is not { } beams || look.Pieces is not [{ From: null } burst])
            return look;
        EngineSheetPictures kept = ShotPictures(KeeperOf(beams, ProjectileSheetFrames.ProjectileFrame(burst.Sprite)).Beams);
        (int Across, int Down) middle = MiddleOf(ShotPictures(beams));
        if (middle == MiddleOf(kept))
            return look;

        // As far to either side of the middle as the canvas reaches on both.
        static int Reach(int middle, int corner, int size) => Math.Min(middle - 2 * corner, 2 * (corner + size) - middle);
        int width = Reach(middle.Across, kept.OffsetX, kept.Width), height = Reach(middle.Down, kept.OffsetY, kept.Height);
        return look with { Pieces = [burst with { From = ((middle.Across - width) / 2, (middle.Down - height) / 2, width, height) }] };
    }

    /// <summary>What a picture of a shot is drawn from (<see cref="LookOf"/>), held to what the cartridge's picture shows.</summary>
    /// <param name="pictured">The beams in whose colours it is drawn; null for the pictures every beam shares.</param>
    /// <param name="shown">The cartridge's picture.</param>
    /// <exception cref="InvalidDataException">Its sprites, so shown, are not the picture, pixel for pixel and in every colouring of hers (<see cref="IsShownAlike"/>).</exception>
    private ShotLook ShotLookOf(SamusBeamCombination? pictured, ProjectileSpriteId shown)
    {
        ShotLook look = AboutItsBeamsMiddle(pictured, shown, LookOf(pictured, shown));
        string sheet = ShotSheetOf(pictured);
        var laid = new Dictionary<(int X, int Y), (string Sheet, (RgbaPixel Colour, int Region) Dot)>();
        foreach (ShotPiece piece in look.Pieces)
        {
            // A sprite that lies off the shot's place in its frame is moved to it as it is written.
            (int offX, int offY) = WaveOrbs.TryGetValue(ProjectileSheetFrames.ProjectileFrame(piece.Sprite), out (string File, int X, int Y) orb) ? (orb.X, orb.Y) : (0, 0);
            // A sprite another combination's folder keeps is read where it is kept: this one's sheet may not have it at all.
            string frame = ProjectileSheetFrames.ProjectileFrame(piece.Sprite);
            (string keptOn, string kept) = pictured is { } beams && KeeperOf(beams, frame) is var keeper
                ? (ShotSheetOf(keeper.Beams), keeper.Frame)
                : (sheet, frame);
            foreach (((int x, int y), (RgbaPixel Colour, int Region) dot) in FrameDots(keptOn, kept))
            {
                (int right, int below) = (x - offX, y - offY);
                if (piece.From is { } from && (right < from.Left || right >= from.Left + from.Width || below < from.Top || below >= from.Top + from.Height))
                    continue;
                laid[Turned(right + piece.X, below + piece.Y, look.Turn)] = (keptOn, dot);
            }
        }

        IReadOnlyDictionary<(int X, int Y), (RgbaPixel Colour, int Region)> cartridges = ShotDots(sheet, shown);
        if (laid.Count != cartridges.Count || cartridges.Any(dot => !laid.TryGetValue(dot.Key, out var drawn) || !IsShownAlike(sheet, dot.Value, drawn.Sheet, drawn.Dot)))
            throw new InvalidDataException($"The picture {shown.Name} of the sheet {sheet} is not its sprites ({string.Join(", ", look.Pieces.Select(piece => $"{piece.Sprite.Name} at {piece.X},{piece.Y}"))}) turned by {(int)look.Turn}.");
        return look;
    }

    /// <summary>
    /// What a picture of a shot draws: at the place of each pixel it shows, as the column right of the shot's place and the row
    /// below it, the pixel's colour and the region of the sheet it lies in.
    /// </summary>
    /// <param name="sheet">The sheet it is on.</param>
    /// <param name="sprite">The composition; one that shows nothing throws.</param>
    private IReadOnlyDictionary<(int X, int Y), (RgbaPixel Colour, int Region)> ShotDots(string sheet, ProjectileSpriteId sprite) =>
        FrameDots(sheet, ProjectileSheetFrames.ProjectileFrame(sprite));

    /// <summary>What a frame of a sheet of her shots draws, as <see cref="ShotDots"/> gives it.</summary>
    /// <param name="sheet">The sheet it is on.</param>
    /// <param name="frame">The frame's name; one that shows nothing throws.</param>
    private IReadOnlyDictionary<(int X, int Y), (RgbaPixel Colour, int Region)> FrameDots(string sheet, string frame)
    {
        if (_shotDots.TryGetValue((sheet, frame), out IReadOnlyDictionary<(int X, int Y), (RgbaPixel Colour, int Region)>? known))
            return known;
        return _shotDots[(sheet, frame)] = FrameDots(SpriteFamily, sheet, frame);
    }

    /// <summary>
    /// What a frame of a sheet draws: at the place of each pixel it shows, as the column right of the thing's place and the row
    /// below it, the pixel's colour and the region of the sheet it lies in.
    /// </summary>
    /// <param name="family">The family of sheets, by the name of its folder.</param>
    /// <param name="sheet">The sheet it is on.</param>
    /// <param name="frame">The frame's name; one that shows nothing throws.</param>
    private Dictionary<(int X, int Y), (RgbaPixel Colour, int Region)> FrameDots(string family, string sheet, string frame)
    {
        (int originX, int originY, int width, int height) = _sheets.FramePlace(family, sheet, frame);
        RgbaPixel[]? pixels = _sheets.FramePixels(family, sheet, frame, width, height);
        int[]? regions = _sheets.FrameRegions(family, sheet, frame, width, height);
        if (pixels is null || regions is null)
            throw new InvalidDataException($"The frame {frame} of the sheet {sheet} shows nothing.");
        var dots = new Dictionary<(int X, int Y), (RgbaPixel Colour, int Region)>();
        for (int pixel = 0; pixel < pixels.Length; pixel++)
        {
            if (pixels[pixel].A != 0)
                dots[(pixel % width - originX, pixel / width - originY)] = (pixels[pixel], regions[pixel]);
        }

        return dots;
    }

    /// <summary>
    /// The rings of the charge flare's sparks as they close in, as the cartridge's frames name them, each with which of the
    /// spark's three drawings it shows three times (#5519).
    /// </summary>
    private static readonly (string Ring, string Spark)[] SparkRings =
        [("Widest", "widest"), ("Wider", "wide"), ("Wide", "wide"), ("Narrow", "narrow"), ("Narrower", "narrow"), ("Narrowest", "narrow")];

    /// <summary>The name of the frame that shows a ring of the flare's sparks.</summary>
    /// <param name="speed">Which of the two rings: "Slow" or "Fast".</param>
    /// <param name="side">The way she faces: "Left" or "Right".</param>
    /// <param name="ring">How far in it has closed, one of <see cref="SparkRings"/>.</param>
    private static string SparksFrame(string speed, string side, string ring) => $"{FlareFrames}Flare{speed}Sparks{side}.Sparks{ring}";

    /// <summary>The name of the picture of one of the flare's sparks, without its folder or its ending.</summary>
    /// <param name="side">The way she faces: "Left" or "Right", whose sparks are in colours of their own.</param>
    /// <param name="spark">Which of its drawings, as <see cref="SparkRings"/> names them.</param>
    private static string SparkName(string side, string spark) => $"flare_spark_{side.ToLowerInvariant()}_{spark}";

    /// <summary>The sparks a frame of the flare shows: where each lies from the flare's place, from the top down, and what each is, a pixel.</summary>
    /// <param name="sheet">The sheet the frame is on.</param>
    /// <param name="frame">The frame's name.</param>
    /// <exception cref="InvalidDataException">It is not one spark at three places.</exception>
    private (List<(int X, int Y)> Places, (RgbaPixel Colour, int Region) Spark) SparksIn(string sheet, string frame)
    {
        IReadOnlyDictionary<(int X, int Y), (RgbaPixel Colour, int Region)> dots = FrameDots(sheet, frame);
        return dots.Count == 3 && dots.Values.Distinct().Count() == 1
            ? (dots.Keys.OrderBy(place => place.Y).ThenBy(place => place.X).ToList(), dots.Values.First())
            : throw new InvalidDataException($"The frame {frame} of the sheet {sheet} is not one spark at three places.");
    }

    /// <summary>
    /// Writes the flare's sparks as she faces one way, a picture for each of the spark's drawings: the spark at the flare's place,
    /// on the canvas of the folder's other pictures. The game shows it three times for each ring, within that canvas, so that
    /// a ring has the middle the flare's glow has (<c>SamusFlare</c>).
    /// </summary>
    /// <param name="folder">The folder they are written in.</param>
    /// <param name="sheet">The sheet they are cut from.</param>
    /// <param name="cut">The folder's other pictures.</param>
    /// <param name="side">The way she faces: "Left" or "Right".</param>
    /// <exception cref="InvalidDataException">Two rings that show one drawing do not, or a ring's sparks lie elsewhere than the Power Beam's, where the flare shows them for every beam.</exception>
    private void WriteSparks(string folder, string sheet, EngineSheetPictures cut, string side)
    {
        var written = new Dictionary<string, (RgbaPixel Colour, int Region)>(StringComparer.Ordinal);
        foreach ((string ring, string spark) in SparkRings)
        {
            foreach (string speed in new[] { "Slow", "Fast" })
            {
                string frame = SparksFrame(speed, side, ring);
                (List<(int X, int Y)> places, (RgbaPixel Colour, int Region) dot) = SparksIn(sheet, frame);
                if (!places.SequenceEqual(SparksIn(SharedShotSheet, frame).Places))
                    throw new InvalidDataException($"The sparks of the frame {frame} of the sheet {sheet} do not lie where the Power Beam's do.");
                if (written.TryGetValue(spark, out (RgbaPixel Colour, int Region) before))
                {
                    if (before != dot)
                        throw new InvalidDataException($"The sparks of the frame {frame} of the sheet {sheet} are not the {spark} spark the ring before them shows.");
                    continue;
                }

                written[spark] = dot;
                var pixels = new RgbaPixel[cut.Width * cut.Height];
                var regions = new int[pixels.Length];
                int at = -cut.OffsetY * cut.Width - cut.OffsetX;
                (pixels[at], regions[at]) = dot;
                string path = $"{folder}/{SparkName(side, spark)}.png";
                PictureSource source = PictureSource.Made($"one of the three sparks of the frame {frame} of the sheet {sheet}, moved to the flare's place");
                _tree.WritePicture(path, cut.Width, cut.Height, pixels, source);
                _tree.WriteRegionMap(path, cut.Width, cut.Height, regions, source);
            }
        }
    }

    /// <summary>The place of a pixel once all is turned about the place it is measured from, a corner between four pixels.</summary>
    /// <param name="x">Its column right of that place; the one beside it on the left is -1.</param>
    /// <param name="y">Its row below it.</param>
    /// <param name="turn">The turn.</param>
    private static (int X, int Y) Turned(int x, int y, PictureTurn turn)
    {
        if (turn.HasFlag(PictureTurn.SwapAxes))
            (x, y) = (y, x);
        return (turn.HasFlag(PictureTurn.FlipX) ? -1 - x : x, turn.HasFlag(PictureTurn.FlipY) ? -1 - y : y);
    }

    /// <summary>Has a step of a shot's timeline show what one of the cartridge's pictures is drawn from.</summary>
    /// <param name="step">The step, whose picture, place and turn are written.</param>
    /// <param name="look">What it shows.</param>
    /// <param name="pictured">The beams in whose colours it is drawn; null for the pictures every beam shares.</param>
    /// <returns>Where the corner of its first sprite's canvas lies from the shot's place, from which the step's own places are measured.</returns>
    private (int X, int Y) ShowOn(TimelineStepData step, ShotLook look, SamusBeamCombination? pictured)
    {
        (ShotPiece Piece, string Path, EngineSheetPictures Cut)[] shown = [.. look.Pieces.Select(piece =>
        {
            (string path, EngineSheetPictures cut) = ShotPictureOf(pictured, ProjectileSheetFrames.ProjectileFrame(piece.Sprite));
            return (piece, path, cut);
        })];
        (int X, int Y) corner = (shown[0].Cut.OffsetX, shown[0].Cut.OffsetY);
        step.Turn = look.Turn == PictureTurn.None ? null : (int)look.Turn;
        if (look.Pieces is [{ From: null } sprite])
        {
            step.Picture = shown[0].Path;
            step.Offset = (sprite.X, sprite.Y) == (0, 0) ? null : new() { X = sprite.X, Y = sprite.Y };
            return corner;
        }

        step.Picture = null;
        step.Pieces = [.. shown.Select(each => each.Piece.From is { } from
            ? new TimelinePieceData
            {
                Picture = each.Path,
                X = each.Piece.X + from.Left - corner.X,
                Y = each.Piece.Y + from.Top - corner.Y,
                From = [from.Left - each.Cut.OffsetX, from.Top - each.Cut.OffsetY, from.Width, from.Height],
            }
            : new TimelinePieceData { Picture = each.Path, X = each.Piece.X + each.Cut.OffsetX - corner.X, Y = each.Piece.Y + each.Cut.OffsetY - corner.Y })];
        return corner;
    }

    /// <summary>What the names of the frames of a beam's burst on a sheet of her shots begin with.</summary>
    private const string BurstFrames = $"{ShotFramesBegin}{nameof(ProjectileSpriteGroup.BeamExplosion)}.";

    /// <summary>What the names of the frames of what her shots leave behind them on a sheet of her shots begin with.</summary>
    private const string TrailFrames = "Trail.";

    /// <summary>
    /// The slanted thick bar as the Spazer and the Plasma Beam start it, and as each shows it next: the Spazer's long one is the
    /// Plasma Beam's short one.
    /// </summary>
    private static readonly string SlantedThickStart = ProjectileSheetFrames.ProjectileFrame(new(ProjectileSpriteGroup.SpazerStartup, "DownRightThick.Short")),
        SpazerSlantedThickNext = ProjectileSheetFrames.ProjectileFrame(new(ProjectileSpriteGroup.SpazerStartup, "DownRightThick.Long")),
        PlasmaSlantedThickNext = ProjectileSheetFrames.ProjectileFrame(new(ProjectileSpriteGroup.PlasmaStartup, "DownRightThick.Short"));

    /// <summary>The Plasma Beam's straight bars at their full length, thin and thick.</summary>
    private static readonly string PlasmaStraightBar = ProjectileSheetFrames.ProjectileFrame(new(ProjectileSpriteGroup.PlasmaStartup, "Right.Full")),
        PlasmaStraightThickBar = ProjectileSheetFrames.ProjectileFrame(new(ProjectileSpriteGroup.PlasmaStartup, "RightThick.Full"));

    /// <summary>Whether the Ice Beam is among <paramref name="beams"/>.</summary>
    /// <param name="beams">The beams she has on.</param>
    private static bool HasIce(SamusBeamCombination beams) => (beams.Components & SamusBeamFlags.Ice) != SamusBeamFlags.None;

    /// <summary>
    /// The combination of beams whose folder keeps a picture another combination's sheet draws too, and the frame it is cut from
    /// there (#5516): the first of those that draw it. Alike are only pictures that are the same pixel for pixel, and in every
    /// colouring of hers (<see cref="IsShownAlike"/>); one in other colours is kept by its own beams.
    /// </summary>
    /// <remarks>
    /// The slanted bars of the Plasma Beam with the Wave Beam are kept by their own beams though the Plasma Beam draws them alike:
    /// its shots show them in turn with pictures of its own, whose regions are numbered otherwise. A shot is shown her colours as it is fired
    /// and as they change, for the folder of the picture it then shows, and one whose next picture is of another folder would fly on in the wrong ones.
    /// </remarks>
    /// <param name="beams">The combination that shows it.</param>
    /// <param name="frame">The frame's name on that combination's sheet; not one of the flare's sparks facing right, which have a place of their own (<see cref="RightSparksOf"/>).</param>
    /// <returns>Where it is kept; what was asked for, for a picture the combination keeps itself.</returns>
    private static (SamusBeamCombination Beams, string Frame) KeeperOf(SamusBeamCombination beams, string frame)
    {
        // The Spacetime Beam's flare is in colours of its own.
        if (beams == SamusBeamCombination.SpazerPlasmaIce)
            return (beams, frame);
        if (frame.StartsWith(TrailFrames, StringComparison.Ordinal))
            return (HasIce(beams) ? SamusBeamCombination.Ice : beams, frame);
        if (frame.StartsWith(FlareFrames, StringComparison.Ordinal) || frame.StartsWith(BurstFrames, StringComparison.Ordinal))
        {
            return (HasIce(beams) ? SamusBeamCombination.Ice
                : beams == SamusBeamCombination.SpazerWave ? SamusBeamCombination.Wave
                : beams == SamusBeamCombination.PlasmaWave ? SamusBeamCombination.Plasma
                : beams, frame);
        }

        return beams switch
        {
            SamusBeamCombination.PlasmaWave when frame == PlasmaStraightBar || frame == PlasmaStraightThickBar => (SamusBeamCombination.Plasma, frame),
            SamusBeamCombination.SpazerIceWave => (SamusBeamCombination.SpazerIce, frame),
            SamusBeamCombination.PlasmaIce or SamusBeamCombination.PlasmaIceWave when frame == SlantedThickStart => (SamusBeamCombination.SpazerIce, frame),
            SamusBeamCombination.PlasmaIce or SamusBeamCombination.PlasmaIceWave when frame == PlasmaSlantedThickNext => (SamusBeamCombination.SpazerIce, SpazerSlantedThickNext),
            SamusBeamCombination.PlasmaIceWave when frame.StartsWith($"{ShotFramesBegin}{nameof(ProjectileSpriteGroup.PlasmaStartup)}.", StringComparison.Ordinal) =>
                (SamusBeamCombination.PlasmaIce, frame),
            _ => (beams, frame),
        };
    }

    /// <summary>Which pixels of two sheets of her shots have been found to be coloured alike or not (<see cref="IsShownAlike"/>), by the sheets, the regions and the colour.</summary>
    private readonly Dictionary<(string Sheet, int Region, string Other, int OtherRegion, int Colour), bool> _colouredAlike = [];

    /// <summary>
    /// Whether two pixels, each of a sheet of her shots, are the same to see: of one colour, and of one colour still in every
    /// colouring of hers. Each sheet numbers the regions of its colours itself, so the numbers may differ where the colours never do,
    /// as they do between the Plasma Beam's sheet and that of it with the Wave Beam.
    /// </summary>
    /// <param name="sheet">The one's sheet.</param>
    /// <param name="dot">The one's colour, and the region of its sheet it lies in.</param>
    /// <param name="other">The other's sheet.</param>
    /// <param name="its">The other's colour and region.</param>
    private bool IsShownAlike(string sheet, (RgbaPixel Colour, int Region) dot, string other, (RgbaPixel Colour, int Region) its)
    {
        if (dot == its || dot.Colour != its.Colour)
            return dot == its;
        int colour = (dot.Colour.R << 16) | (dot.Colour.G << 8) | dot.Colour.B;
        var asked = (sheet, dot.Region, other, its.Region, colour);
        if (!_colouredAlike.TryGetValue(asked, out bool alike))
            _colouredAlike[asked] = alike = _sheets.IsShadedAlike(SpriteFamily, colour, (sheet, dot.Region), (other, its.Region));
        return alike;
    }

    /// <summary>Twice how far the middle of a canvas lies from the place of what it shows: a whole number, where the middle is at half a pixel.</summary>
    /// <param name="cut">The pictures on it.</param>
    private static (int Across, int Down) MiddleOf(EngineSheetPictures cut) => (2 * cut.OffsetX + cut.Width, 2 * cut.OffsetY + cut.Height);

    /// <summary>The picture of a frame of a sheet of her shots, in whichever folder keeps it (<see cref="KeeperOf"/>), and the pictures it was cut with, which say where it lies.</summary>
    /// <param name="pictured">The beams in whose colours it is drawn; null for the pictures every beam shares.</param>
    /// <param name="frame">The frame's name on those beams' sheet.</param>
    private (string Path, EngineSheetPictures Cut) ShotPictureOf(SamusBeamCombination? pictured, string frame)
    {
        if (pictured is not { } beams)
            return (SharedShotPictures.Of(frame), SharedShotPictures);
        HoldToKept(beams, frame);
        (SamusBeamCombination keeper, string kept) = KeeperOf(beams, frame);
        EngineSheetPictures cut = ShotPictures(keeper);
        return (cut.Of(kept), cut);
    }

    /// <summary>
    /// The name a frame has on the sheet of the combination that shows it. The Plasma Beam's full bars are, with the Ice and Wave
    /// Beams both, on its sheet only as the middle of the Wave Beam's swing: the cartridge never starts that beam's bar alone.
    /// </summary>
    /// <param name="beams">The combination that shows it.</param>
    /// <param name="frame">The frame's name as the shot's look names it.</param>
    private static string OnItsOwnSheet(SamusBeamCombination beams, string frame)
    {
        string begins = $"{ShotFramesBegin}{nameof(ProjectileSpriteGroup.PlasmaStartup)}.";
        const string Full = ".Full";
        if (beams != SamusBeamCombination.PlasmaIceWave || !frame.StartsWith(begins, StringComparison.Ordinal) || !frame.EndsWith(Full, StringComparison.Ordinal))
            return frame;
        string named = frame[begins.Length..^Full.Length];
        return ProjectileSheetFrames.ProjectileFrame(new(ProjectileSpriteGroup.PlasmaWave, $"{named}{(named.EndsWith("Thick", StringComparison.Ordinal) ? "" : "Long")}.Core"));
    }

    /// <summary>Holds a frame that another combination's folder keeps the picture of (<see cref="KeeperOf"/>) to what that picture shows.</summary>
    /// <param name="beams">The combination that shows it.</param>
    /// <param name="frame">The frame's name on that combination's sheet.</param>
    /// <exception cref="InvalidDataException">The two are not the same, pixel for pixel and in every colouring of hers.</exception>
    private void HoldToKept(SamusBeamCombination beams, string frame)
    {
        (SamusBeamCombination keeper, string kept) = KeeperOf(beams, frame);
        if ((keeper, kept) == (beams, frame))
            return;
        string sheet = ShotSheetOf(beams), keptOn = ShotSheetOf(keeper);
        IReadOnlyDictionary<(int X, int Y), (RgbaPixel Colour, int Region)> own = FrameDots(sheet, OnItsOwnSheet(beams, frame)), its = FrameDots(keptOn, kept);
        if (own.Count != its.Count || own.Any(dot => !its.TryGetValue(dot.Key, out var drawn) || !IsShownAlike(sheet, dot.Value, keptOn, drawn)))
            throw new InvalidDataException($"The picture {frame} of {BeamsName(beams)} is not the {kept} of {BeamsName(keeper)}, which is kept for both.");
    }

    /// <summary>The frames of a sheet of her shots that hold the sprites animations of them are drawn from, by name.</summary>
    /// <param name="animations">The segment each animation starts with; those it runs on into are played too.</param>
    /// <param name="pictured">The beams in whose colours they are drawn; null for the pictures every beam shares.</param>
    private IEnumerable<string> SpritesShownBy(IEnumerable<Segment> animations, SamusBeamCombination? pictured) => animations
        .SelectMany(animation => NamedShotTimeline(animation).Steps)
        .Select(step => SpriteShown(ShotFrameNamed(step.Picture ?? "")))
        .OfType<ProjectileSpriteId>()
        .Distinct()
        .SelectMany(shown => LookOf(pictured, shown).Pieces)
        .Select(piece => ProjectileSheetFrames.ProjectileFrame(piece.Sprite));

    /// <summary>The sheet the pictures of the shots in some beams' colours are cut from.</summary>
    /// <param name="pictured">The beams; null for the pictures every beam shares.</param>
    private static string ShotSheetOf(SamusBeamCombination? pictured) =>
        pictured is { } beams ? SpriteSheetDefinitions.FileNames[ProjectileSheetFrames.For(beams)] : SharedShotSheet;

    /// <summary>The pictures of the shots in some beams' colours.</summary>
    /// <param name="pictured">The beams; null for the pictures every beam shares.</param>
    private EngineSheetPictures ShotPicturesOf(SamusBeamCombination? pictured) => pictured is { } beams ? ShotPictures(beams) : SharedShotPictures;
}
