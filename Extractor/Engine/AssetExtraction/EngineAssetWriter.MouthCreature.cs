using System.Globalization;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Bang;
using SuperMetroid.Core.Enemies.MouthCreature;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The mouth creature (#5472), of which the cartridge has the pictures and nothing else: they lie among the characters of
/// Mother Brain's attacks, and no sprite map, enemy or code of the cartridge's names them.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// Its pictures, each a ball of two characters across and two down, facing right: the picture's name, and the characters
    /// of its left and its right half's top, by their places on the page of Mother Brain's attacks ($B7:A000). The
    /// character below each is the page's next row's. The half after the ball with its mouth wide is that ball's right
    /// half again with its tongue down, so its left half does for both. Left out are the fourth ball, turned nearer the
    /// front with its mouth all but shut, and the small pieces after it.
    /// </summary>
    private static readonly (string Name, int Left, int Right)[] MouthPictures =
    [
        ("shut", 0, 1), ("part_open", 2, 3), ("wide_open_tongue_up", 4, 5), ("wide_open_tongue_down", 4, 6),
    ];

    /// <summary>How many characters a row of the page has, and how many bytes a character takes.</summary>
    private const int MouthPageAcross = 16, MouthCharacterBytes = 32;

    /// <summary>How many pixels a side of one of its pictures is.</summary>
    private const int MouthSide = 2 * CharacterSide;

    /// <summary>
    /// Writes the mouth creature, which no room of the cartridge places and a mod may: its pictures in the colours of Mother
    /// Brain's body, and its numbers, which are made up (<see cref="MouthCreatureDefinitions"/>).
    /// </summary>
    private void WriteMouthCreature()
    {
        const string file = "enemies/mouth_creature.json", folder = "enemies/mouth_creature";
        // The first of a row of colours is clear, and her colours are kept without it.
        RgbColor[] own =
        [
            default,
            .. CartridgeColours.RowAsShown(_cartridge.Cartridge, MotherBrainSourceDefinitions.Palettes.NormalBrainColors, MotherBrainRainbowPaletteGeometry.ColorCount),
        ];
        ReadOnlySpan<byte> page = _cartridge.EnemyArtwork.Bosses.MotherBrainSpecialSprites.Get(MotherBrainSpriteSheet.Attack).Characters.Span;
        var paths = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach ((string name, int left, int right) in MouthPictures)
        {
            var pixels = new RgbaPixel[MouthSide * MouthSide];
            foreach ((int character, int column, int row) in new[]
                     {
                         (left, 0, 0), (right, 1, 0), (left + MouthPageAcross, 0, 1), (right + MouthPageAcross, 1, 1),
                     })
            {
                RgbaPixel[] part = CharacterPixels(page.Slice(character * MouthCharacterBytes, MouthCharacterBytes), own);
                for (int y = 0; y < CharacterSide; y++)
                    part.AsSpan(y * CharacterSide, CharacterSide).CopyTo(pixels.AsSpan((row * CharacterSide + y) * MouthSide + column * CharacterSide));
            }

            paths[name] = $"{folder}/{name}.png";
            _tree.WritePicture(paths[name], MouthSide, MouthSide, pixels,
                PictureSource.Made("four characters of the page of Mother Brain's attacks, which the cartridge never shows, in the colours of her body"));
        }

        // It is drawn in front of the room's tiles, as the Bang is, for it too goes through them.
        var pictures = new EngineSheetPictures(-MouthSide / 2, -MouthSide / 2, MouthSide, MouthSide, paths) { Depth = ActorDepth.InFront };
        TimelineData Shown(params string[] names) => new()
        {
            Steps = [.. names.Select(name => new TimelineStepData { Picture = pictures.Of(name), Updates = MouthCreatureDefinitions.PictureUpdates })],
            LoopsTo = 0,
        };
        new EngineEnemy<MouthCreatureValues>(_tree, _sheets, file, EnemyDefinitionId.MouthCreature, pictures, EngineEnemy.NoPlaces)
            .BodyColliders(Ordinary)
            // The colours every enemy shows hurt, the common sprites', and frozen, the Ice Beam's, each in its own's place.
            .With(v => v.HurtColours = new(StringComparer.Ordinal) { [folder] = ShownAs(own, _cartridge.GameplayBasePalettes.CommonSprites.ToArray()) })
            .With(v => v.FrozenColours = new(StringComparer.Ordinal) { [folder] = ShownAs(own, _cartridge.Projectiles.BeamPalettes.Colours(SamusBeamCombination.Ice)) })
            .With(v => v.WaitUpdates = BangMovementDefinitions.MovementDelay)
            .With(v => v.AccelerationInterval = MouthCreatureDefinitions.AccelerationInterval)
            .With(v => v.AccelerationStep = EngineNames.Number(BangMovementDefinitions.AccelerationStep))
            .With(v => v.MaximumSpeed = EngineNames.Number(MouthCreatureDefinitions.MaximumSpeed))
            .With(v => v.OffTargetTurn = (int)BangMovementDefinitions.OffTargetTurn.RawValue)
            .With(v => v.PartOpenWithin = MouthCreatureDefinitions.PartOpenWithin)
            .With(v => v.WideOpenWithin = MouthCreatureDefinitions.WideOpenWithin)
            .With(v => v.DrawBackSpeed = EngineNames.Number(MouthCreatureDefinitions.DrawBackSpeed))
            .With(v => v.DrawBackUpdates = MouthCreatureDefinitions.DrawBackUpdates)
            .Timeline("shut", Shown("shut"))
            .Timeline("part_open", Shown("part_open"))
            .Timeline("wide_open", Shown("wide_open_tongue_up", "wide_open_tongue_down"))
            .Write();
    }

    /// <summary>The change of colours that shows a row of sixteen colours as another, each as the one in its place; one that is the same in both is left out.</summary>
    /// <param name="own">The colours the pictures are in, the first of them clear.</param>
    /// <param name="shown">The colours they are shown in, as many.</param>
    private static Dictionary<string, string> ShownAs(RgbColor[] own, RgbColor[] shown)
    {
        static string Written(RgbColor colour)
        {
            RgbaPixel pixel = colour.ToRgbaPixel();
            return ((pixel.R << 16) | (pixel.G << 8) | pixel.B).ToString("x6", CultureInfo.InvariantCulture);
        }

        var changed = new Dictionary<string, string>(StringComparer.Ordinal);
        for (int place = 1; place < own.Length; place++)
        {
            if (own[place] != shown[place])
                changed.Add(Written(own[place]), Written(shown[place]));
        }

        return changed;
    }
}
