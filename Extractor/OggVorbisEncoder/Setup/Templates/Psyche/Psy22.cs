using System;
using System.Collections.Generic;
using System.Text;

namespace OggVorbisEncoder.Setup.Templates.Psyche;

/// <summary>
///     What the setups at 19 to 26 kilohertz have of their own, all else being that of <see cref="Psy16"/>: a value for each
///     of its four qualities, -0.1, 0.05, 0.5 and 1.
/// </summary>
internal class Psy22
{
    /// <summary>About how many bits a second each of two coupled channels takes at each quality.</summary>
    internal static readonly double[] RateMap_Coupled = { 15000.0, 20000.0, 44000.0, 86000.0 };

    /// <summary>About how many bits a second a channel by itself takes at each quality.</summary>
    internal static readonly double[] RateMap_Uncoupled = { 16000.0, 28000.0, 50000.0, 90000.0 };

    /// <summary>The frequency, in kilohertz, past which nothing is written, at each quality; from 0.5 up it is past every line there is.</summary>
    internal static readonly double[] Lowpass = { 9.5, 11.0, 30.0, 99.0 };
}
