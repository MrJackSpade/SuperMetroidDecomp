using System;
using System.Collections.Generic;
using System.Text;

namespace OggVorbisEncoder.Setup.Templates.Psyche;

/// <summary>
///     What the setups at 26 to 40 kilohertz have of their own, all else being <see cref="Psy44"/>'s: a value for each of its
///     twelve qualities, -0.1, 0, 0.1 and on to 1.
/// </summary>
internal static class Psy32
{
    /// <summary>About how many bits a second each of two coupled channels takes at each quality.</summary>
    internal static readonly double[] RateMap_Coupled ={
        18000.0,28000.0,35000.0,45000.0,56000.0,60000.0,
        75000.0,90000.0,100000.0,115000.0,150000.0,190000.0,
    };

    /// <summary>About how many bits a second a channel by itself takes at each quality.</summary>
    internal static readonly double[] RateMap_Uncoupled ={
        30000.0,42000.0,52000.0,64000.0,72000.0,78000.0,
        86000.0,92000.0,110000.0,120000.0,140000.0,190000.0,
    };

    /// <summary>The frequency, in kilohertz, past which nothing is written, at each quality; from 0.4 up it is past every line there is.</summary>
    internal static readonly double[] Lowpass = { 12.3, 13.0, 13.0, 14.0, 15.0, 99.0, 99.0, 99.0, 99.0, 99.0, 99.0, 99.0 };
}
