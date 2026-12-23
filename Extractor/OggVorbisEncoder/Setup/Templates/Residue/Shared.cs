using System;
using System.Collections.Generic;
using System.Text;

namespace OggVorbisEncoder.Setup.Templates.Residue;

/// <summary>
///     The mappings and the residues' classes that setups of several sample rates share. The residues are templates: their
///     books, type and size of partition are given when a stream is set up.
/// </summary>
internal class Shared
{
    /// <summary>
    ///     How two coupled channels are written, in a short block and in a long one: both by the block's floor and residue, the
    ///     first holding the magnitudes and the second the angles.
    /// </summary>
    internal static readonly Mapping[] MapNominal_Coupled =
    {
        new Mapping(1, new[] {0, 0}, new[] {0}, new[] {0}, 1, new[] {0}, new[] {1}),
        new Mapping(1, new[] {0, 0}, new[] {1}, new[] {1}, 1, new[] {0}, new[] {1})
    };

    /// <summary>
    ///     How channels each by itself are written, in a short block and in a long one: all by the block's one floor and one
    ///     residue, for up to six channels, and with none coupled.
    /// </summary>
    internal static readonly Mapping[] MapNominal_Uncoupled =
    {
        new Mapping(1, new[] {0, 0, 0, 0, 0, 0}, new[] {0}, new[] {0}, 0, new[] {0}, new[] {0}),
        new Mapping(1, new[] {0, 0, 0, 0, 0, 0}, new[] {1}, new[] {1}, 0, new[] {0}, new[] {0})
    };

    /// <summary>
    ///     Nine classes of partition for coupled channels at low quality, told by the greatest magnitude and the greatest angle.
    ///     The first three allow no angle at all.
    /// </summary>
    internal static readonly ResidueEntry Residue44Low_Coupled = new ResidueEntry(
        0, -1, -1, 9, -1, -1,
        new[] { 0 }, new[] { -1 },
        new[] { 0, 1, 2, 2, 4, 8, 16, 32 },
        new[] { 0, 0, 0, 999, 4, 8, 16, 32 },
        ResidueType.Zero);

    /// <summary>
    ///     Ten classes of partition for coupled channels at middle quality, told by the greatest magnitude and the greatest
    ///     angle. For magnitudes of 1 and of 2 there are two classes each, one without an angle and one with any up to 999.
    /// </summary>
    internal static readonly ResidueEntry Residue44Medium_Coupled = new ResidueEntry(
        0, -1, -1, 10, -1, -1,
        new[] { 0 }, new[] { -1 },
        new[] { 0, 1, 1, 2, 2, 4, 8, 16, 32 },
        new[] { 0, 0, 999, 0, 999, 4, 8, 16, 32 },
        ResidueType.Zero);

    /// <summary>
    ///     Ten classes of partition for coupled channels at high quality, told by the greatest magnitude and the greatest angle,
    ///     which in no class may be greater than the magnitude may. The last class is for anything past 157.
    /// </summary>
    // libvorbis's _residue_44_high (modes/residue_44.h). The port had a copy of the low template here, with 9 classes
    // instead of 10, so a partition louder than class 8 holds was clamped and its block came out wrong (#4081).
    internal static readonly ResidueEntry Residue44High_Coupled = new ResidueEntry(
        0, -1, -1, 10, -1, -1,
        new[] { 0 }, new[] { -1 },
        new[] { 0, 1, 2, 4, 8, 16, 32, 71, 157 },
        new[] { 0, 1, 2, 3, 4, 8, 16, 71, 157 },
        ResidueType.Zero);


    /// <summary>
    ///     Eight classes of partition for channels each by itself at low quality, told by the greatest value, and for values of
    ///     1 and of 2 by a hundred times the mean too, which splits each in a sparse class and a full one.
    /// </summary>
    internal static readonly ResidueEntry Residue44Low_Uncoupled = new ResidueEntry(
        0, -1, -1, 8, -1, -1,
        new[] { 0 }, new[] { -1 },
        new[] { 0, 1, 1, 2, 2, 4, 28 },
        new[] { -1, 25, -1, 45, -1, -1, -1 },
        ResidueType.Zero);

    /// <summary>
    ///     Ten classes of partition for channels each by itself at middle quality, told by the greatest value, and for values
    ///     up to 1, 2 and 4 by a hundred times the mean too, which splits each in a sparse class and a full one.
    /// </summary>
    internal static readonly ResidueEntry Residue44Medium_Uncoupled = new ResidueEntry(
        0, -1, -1, 10, -1, -1,
        new[] { 0 }, new[] { -1 },
        new[] { 0, 1, 1, 2, 2, 4, 4, 16, 60 },
        new[] { -1, 30, -1, 50, -1, 80, -1, -1, -1 },
        ResidueType.Zero);

    /// <summary>
    ///     Ten classes of partition for channels each by itself at high quality, told by the greatest value alone: 0, 1, 2, 4,
    ///     8, 16, 32, 71 and 157, and the last for anything greater.
    /// </summary>
    internal static readonly ResidueEntry Residue44High_Uncoupled = new ResidueEntry(
        0, -1, -1, 10, -1, -1,
        new[] { 0 }, new[] { -1 },
        new[] { 0, 1, 2, 4, 8, 16, 32, 71, 157 },
        new[] { -1, -1, -1, -1, -1, -1, -1, -1, -1 },
        ResidueType.Zero);
}
