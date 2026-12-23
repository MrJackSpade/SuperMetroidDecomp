using System;
using System.Collections.Generic;
using System.Text;

namespace OggVorbisEncoder.Setup.Templates.Psyche;

/// <summary>What the setups for the sample rates past the usual ones, over 50 kilohertz and under 8, have of their own.</summary>
internal static class PsyX
{
    /// <summary>
    ///     About how many bits a second a channel takes at each of twelve qualities: -1, not known, for all. The setups over 50
    ///     kilohertz have eleven steps of quality by it; those under 8 have two, and read its first three values alone.
    /// </summary>
    internal static readonly double[] RateMap = {
        -1.0,-1.0,-1.0,-1.0,-1.0,-1.0,
        -1.0,-1.0,-1.0,-1.0,-1.0,-1.0
    };
}
