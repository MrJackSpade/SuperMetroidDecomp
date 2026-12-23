using System;
using System.Linq;

namespace OggVorbisEncoder.Setup;

/// <summary>Which floor and residue each channel of a block is written by, and which channels are coupled.</summary>
public class Mapping
{
    /// <summary>A mapping, its lists kept and not copied.</summary>
    /// <param name="submaps">How many submaps the channels are told apart into.</param>
    /// <param name="channelMuxList">The submap each channel is in.</param>
    /// <param name="floorSubMap">The floor each submap has.</param>
    /// <param name="residueSubMap">The residue each submap has.</param>
    /// <param name="couplingSteps">How many pairs of channels are coupled.</param>
    /// <param name="couplingMag">The channel of each pair that is left with how loud the two are.</param>
    /// <param name="couplingAng">The channel of each pair that is left with how they differ.</param>
    /// <exception cref="ArgumentException">The floors and the residues, or the two lists of coupled channels, are not as many.</exception>
    public Mapping(
        int submaps,
        int[] channelMuxList,
        int[] floorSubMap,
        int[] residueSubMap,
        int couplingSteps,
        int[] couplingMag,
        int[] couplingAng)
    {
        if (floorSubMap?.Length != residueSubMap?.Length)
            throw new ArgumentException($"{nameof(floorSubMap)} and {nameof(residueSubMap)} must be the same size");

        if (couplingMag?.Length != couplingAng?.Length)
            throw new ArgumentException($"{nameof(couplingMag)} and {nameof(couplingAng)} must be the same size");

        SubMaps = submaps;
        ChannelMuxList = channelMuxList;
        FloorSubMap = floorSubMap;
        ResidueSubMap = residueSubMap;
        CouplingSteps = couplingSteps;
        CouplingMag = couplingMag;
        CouplingAng = couplingAng;
    }

    /// <summary>How many submaps, each with a floor and a residue of its own, the channels are told apart into.</summary>
    public int SubMaps { get; }

    /// <summary>The submap each channel is in, from 0.</summary>
    public int[] ChannelMuxList { get; } // up to 256 channels in a Vorbis stream

    /// <summary>The floor each submap has, by its place in the stream's list.</summary>
    public int[] FloorSubMap { get; } // [mux] submap to floors
    /// <summary>The residue each submap has, by its place in the stream's list.</summary>
    public int[] ResidueSubMap { get; } // [mux] submap to residue

    /// <summary>How many pairs of channels are coupled, one pair after another.</summary>
    public int CouplingSteps { get; }

    /// <summary>The channel of each pair that is left with how loud the two are.</summary>
    public int[] CouplingMag { get; }
    /// <summary>The channel of each pair that is left with how they differ, or with nothing where that is lost.</summary>
    public int[] CouplingAng { get; }

    /// <summary>A copy with lists of its own, for a stream.</summary>
    public Mapping Clone() => new Mapping(
        SubMaps,
        ChannelMuxList.ToArray(),
        FloorSubMap.ToArray(),
        ResidueSubMap.ToArray(),
        CouplingSteps,
        CouplingMag.ToArray(),
        CouplingAng.ToArray());
}
