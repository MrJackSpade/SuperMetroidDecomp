using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Magdollite;
using SuperMetroid.Core.Enemies.MaridiaSnails;
using SuperMetroid.Core.Spatial;
using static SuperMetroid.AssetExtraction.Enemies.EnemyOverreadSourceDefinitions;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// Decodes what each enemy read past its authored data yields from the player's cartridge (#1500): it runs each read
/// the way the original game does, over the cartridge, for every game situation that can reach it, and keeps only the
/// result, keyed by that situation.
/// </summary>
internal static partial class EnemyOverreadDecoding
{
    /// <summary>Every enemy over-read, as the enemy over-read services.</summary>
    /// <param name="cartridge">The player's cartridge.</param>
    /// <exception cref="InvalidDataException">A read gives different answers for situations the game cannot tell apart.</exception>
    internal static EnemyOverreadServices Decode(ICartridgeSource cartridge)
    {
        Ensure.NotNull(cartridge);
        return new EnemyOverreadServices(new MagdolliteApexGrowth(MagdolliteApexGrowthByPlace(cartridge)),
            new FallingSparkUnauthoredLaunch(UnauthoredSparkLaunch(cartridge)), new OumStoodOnReads(OumStoodOnByFrame(cartridge)));
    }

    /// <summary>
    /// What each box of each Oum picture reads as the Oum's place and size when it is touched: for a box that only shoves,
    /// the words of the Oum's bank at each enemy record word's offset past the box's record; for the jet's, nothing.
    /// </summary>
    /// <param name="cartridge">The player's cartridge.</param>
    /// <exception cref="InvalidDataException">A picture's boxes on the cartridge are not the ones the definitions give, or a box's touch is neither of the Oum's.</exception>
    private static Dictionary<EnemyFrameId, OumStoodOnWords?[]> OumStoodOnByFrame(ICartridgeSource cartridge)
    {
        var byFrame = new Dictionary<EnemyFrameId, OumStoodOnWords?[]>();
        foreach ((EnemyFrameId frame, EnemyCollisionHitbox[] boxes) in OumCollisionDefinitions.Frames)
        {
            int picture = EnemyFrameCartridgeLocationDefinitions.Locations[frame].Value;
            int bank = picture & 0xff0000;
            int parts = cartridge.ReadCartridgeWord(picture) & 0xff;
            var reads = new List<OumStoodOnWords?>();
            for (int part = 0; part < parts; part++)
            {
                int record = picture + sizeof(ushort) + part * ExtendedPartBytes;
                if (cartridge.ReadCartridgeWord(record) != 0 || cartridge.ReadCartridgeWord(record + 2) != 0)
                    throw new InvalidDataException($"A part of the Oum's picture {frame} stands away from its middle, which the boxes of its definitions do not.");
                int list = bank | cartridge.ReadCartridgeWord(record + 6);
                int count = cartridge.ReadCartridgeWord(list);
                for (int index = 0; index < count; index++)
                {
                    int box = list + sizeof(ushort) + index * EnemyBoxBytes;
                    EnemyCollisionHitbox defined = reads.Count < boxes.Length ? boxes[reads.Count]
                        : throw new InvalidDataException($"The Oum's picture {frame} has more boxes on the cartridge than its definitions give.");
                    if ((CartridgeWordReads.SignedWord(cartridge.ReadCartridgeWord(box)), CartridgeWordReads.SignedWord(cartridge.ReadCartridgeWord(box + 2)),
                            CartridgeWordReads.SignedWord(cartridge.ReadCartridgeWord(box + 4)), CartridgeWordReads.SignedWord(cartridge.ReadCartridgeWord(box + 6)))
                        != (defined.Left, defined.Top, defined.Right, defined.Bottom))
                        throw new InvalidDataException($"Box {reads.Count} of the Oum's picture {frame} on the cartridge is not the one its definitions give.");
                    int touch = bank | cartridge.ReadCartridgeWord(box + 8);
                    reads.Add(touch == OumHurtingTouch ? null
                        : touch == OumShoveTouch ? StoodOnWordsAt(cartridge, bank, box & 0xffff)
                        : throw new InvalidDataException($"Box {reads.Count} of the Oum's picture {frame} is touched by ${touch:X6}, which is neither of the Oum's touches."));
                }
            }

            if (reads.Count != boxes.Length)
                throw new InvalidDataException($"The Oum's picture {frame} has {reads.Count} boxes on the cartridge, and its definitions give {boxes.Length}.");
            byFrame[frame] = [.. reads];
        }

        return byFrame;
    }

    /// <summary>The four words $A0:ABE7 reads, indexed by a box's record, in the Oum's bank.</summary>
    /// <param name="cartridge">The player's cartridge.</param>
    /// <param name="bank">The Oum's bank, in the address's bank bits.</param>
    /// <param name="box">The box's record, as the sixteen bits X holds.</param>
    /// <exception cref="InvalidDataException">A word read lies outside the cartridge's half of the bank.</exception>
    private static OumStoodOnWords StoodOnWordsAt(ICartridgeSource cartridge, int bank, int box)
    {
        int[] words = [.. StoodOnWords.Select(word => (word + box) & 0xffff).Select(offset => offset >= 0x8000
            ? cartridge.ReadCartridgeWord(bank | offset)
            : throw new InvalidDataException($"An Oum box at ${box:X4} reads ${offset:X4}, which is memory and not the cartridge."))];
        return new OumStoodOnWords(words[0], words[1], words[2], words[3]);
    }

    /// <summary>
    /// Whether a Magdollite arm in each enemy place grows its final segment at full height. The maximum-rise branch
    /// compares the rise with the threshold word the arm's place selects, taking the sign of the sixteen-bit
    /// difference. The rise that first reaches full height lies from the full height to one fastest rising step past it,
    /// a step being the fastest linear speed's whole pixels plus one carried from the fraction; every such rise must give
    /// the place's one answer.
    /// </summary>
    /// <param name="cartridge">The player's cartridge.</param>
    /// <returns>The answer for each enemy place, from 0.</returns>
    /// <exception cref="InvalidDataException">A place's word gives different answers for rises an arm can reach full height with.</exception>
    private static bool[] MagdolliteApexGrowthByPlace(ICartridgeSource cartridge)
    {
        int fastestStep = EnemyLinearSpeedTable.Speed(EnemyLinearSpeedTable.RowCount - 1).WholePixels + 1;
        var grows = new bool[EnemyPlaceOrder.Capacity];
        for (int place = 0; place < grows.Length; place++)
        {
            int threshold = cartridge.ReadCartridgeWord(MagdolliteArmHeightThresholds + place * EnemyRecordBytes);
            bool growsAtFullHeight = CartridgeWordReads.SignedWord(MagdollitePhaseDefinitions.MaximumRise - threshold) >= 0;
            for (int rise = MagdollitePhaseDefinitions.MaximumRise; rise <= MagdollitePhaseDefinitions.MaximumRise + fastestStep; rise++)
            {
                if (CartridgeWordReads.SignedWord(rise - threshold) >= 0 != growsAtFullHeight)
                {
                    throw new InvalidDataException(
                        $"Magdollite's apex growth for place {place} differs between rises it can reach full height with.");
                }
            }
            grows[place] = growsAtFullHeight;
        }
        return grows;
    }

    /// <summary>
    /// The drift of the falling spark's launch selection past its authored records: the whole and fractional words the
    /// selection's record offset reads after the last record.
    /// </summary>
    /// <param name="cartridge">The player's cartridge.</param>
    private static SignedSixteenSixteen UnauthoredSparkLaunch(ICartridgeSource cartridge)
    {
        int record = FallingSparkLaunchTable + FallingSparkAuthoredLaunches * FallingSparkLaunchBytes;
        int whole = cartridge.ReadCartridgeWord(record);
        int fraction = cartridge.ReadCartridgeWord(record + sizeof(ushort));
        return SignedSixteenSixteen.FromParts(CartridgeWordReads.SignedWord(whole), fraction);
    }
}
