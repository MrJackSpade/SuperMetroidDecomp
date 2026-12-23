using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.Crocomire;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Bosses.Kraid;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>
/// Decodes what Kraid's fingernails, Crocomire's volley and the opening cinematic's egg shell read past their data from
/// the player's cartridge (#1500): it runs each read the way the original game does, over the cartridge, for every game
/// situation that reaches it, and keeps only the result.
/// </summary>
internal static partial class BossAndIntroOverreadDecoding
{
    /// <summary>Every read, as the boss and intro over-read services.</summary>
    /// <param name="cartridge">The cartridge, read past the ends of three of its tables.</param>
    /// <exception cref="InvalidDataException">No shell fragment reads past its curve.</exception>
    internal static BossAndIntroOverreadServices Decode(ICartridgeSource cartridge)
    {
        Ensure.NotNull(cartridge);
        List<SignedSixteenSixteen> fall = ShellFragmentFallPastCurve(cartridge);
        if (fall.Count == 0)
            throw new InvalidDataException("No shell fragment reads a step past its curve.");
        return new BossAndIntroOverreadServices(
            KraidNailPastLedges(cartridge),
            new CrocomireLastShotGradient(CartridgeWordReads.SignedWord(cartridge.ReadCartridgeWord(
                BossAndIntroOverreadSourceDefinitions.CrocomireVolleyGradients + CrocomireProjectileDefinitions.VolleyShotCount * sizeof(ushort)))),
            new ShellFragmentFallPastCurve(fall));
    }

    /// <summary>The nail contour record the walk reads once a nail lies above all four ledges: the one that follows them.</summary>
    /// <param name="cartridge">The cartridge, read just past the ledges' contour records.</param>
    private static KraidNailPastLedges KraidNailPastLedges(ICartridgeSource cartridge)
    {
        int record = BossAndIntroOverreadSourceDefinitions.KraidNailContour +
            KraidNailContourDefinitions.Ledges.Count * BossAndIntroOverreadSourceDefinitions.KraidNailContourRecordBytes;
        return new KraidNailPastLedges(
            CartridgeWordReads.SignedWord(cartridge.ReadCartridgeWord(record)),
            CartridgeWordReads.SignedWord(cartridge.ReadCartridgeWord(record + BossAndIntroOverreadSourceDefinitions.KraidNailContourBoundOffset)));
    }

    /// <summary>
    /// The gravity steps the shell fragments read past their curve: each fragment falls from its spawn by the cartridge's
    /// steps, a step per frame fallen, until the floor test deletes it, and the steps past the curve that any fragment
    /// reads are kept.
    /// </summary>
    /// <param name="cartridge">The cartridge the gravity steps are read from.</param>
    /// <returns>The steps in frame order, the first the one just past the curve's end; empty where none is read.</returns>
    /// <exception cref="InvalidDataException">A fragment would still be airborne when its fall count wraps.</exception>
    private static List<SignedSixteenSixteen> ShellFragmentFallPastCurve(ICartridgeSource cartridge)
    {
        int framesRead = 0;
        foreach (IntroEggShellFragment fragment in IntroEggEffectDefinitions.ShellFragments)
        {
            var y = new FixedCoordinate(IntroEggMotion.FragmentInitialPosition(fragment).Y, 0);
            int frame = 0;
            bool landed = false;
            while (!landed)
            {
                if (frame == BossAndIntroOverreadSourceDefinitions.ShellFragmentFrameLimit)
                    throw new InvalidDataException($"Egg-shell fragment {fragment} is still airborne when its fall count wraps.");
                y = y.MovedBy(GravityStep(cartridge, frame));
                frame++;
                landed = CoordinateAxis.Difference(y.Whole, IntroEggMotionDefinitions.FragmentFloorY) >= 0;
            }
            framesRead = Math.Max(framesRead, frame);
        }
        return [.. Enumerable.Range(IntroEggMotionDefinitions.FragmentCurveFrames, Math.Max(0, framesRead - IntroEggMotionDefinitions.FragmentCurveFrames))
            .Select(frame => GravityStep(cartridge, frame))];
    }

    /// <summary>The gravity step a fragment falls by on <paramref name="frame"/>, read from the cartridge.</summary>
    /// <param name="cartridge">The cartridge, whose table holds each step as a word of whole pixels and a word of their fraction.</param>
    /// <param name="frame">The frames the fragment has already fallen; one past the curve reads what the cartridge holds after it.</param>
    /// <returns>The step in pixels, down where above zero.</returns>
    private static SignedSixteenSixteen GravityStep(ICartridgeSource cartridge, int frame)
    {
        int step = BossAndIntroOverreadSourceDefinitions.ShellFragmentGravity + frame * BossAndIntroOverreadSourceDefinitions.ShellFragmentGravityStepBytes;
        return SignedSixteenSixteen.FromParts(
            CartridgeWordReads.SignedWord(cartridge.ReadCartridgeWord(step)),
            cartridge.ReadCartridgeWord(step + BossAndIntroOverreadSourceDefinitions.ShellFragmentGravityFractionOffset));
    }
}
