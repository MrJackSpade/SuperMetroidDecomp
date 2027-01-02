using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// Where on the cartridge enemies read past their authored data: extraction's private knowledge, which it decodes once
/// into the enemy overread services (#1500).
/// </summary>
internal static partial class EnemyOverreadSourceDefinitions
{
    /// <summary>
    /// $A8:AF55, Magdollite's nine-word arm-height threshold table. The maximum-rise branch at $A8:B259 reads the word at
    /// this table plus the arm's slot offset.
    /// </summary>
    internal const int MagdolliteArmHeightThresholds = 0xa8af55;

    /// <summary>The bytes between consecutive enemy slots' records, which the slot offset counts in.</summary>
    internal const int EnemyRecordBytes = 0x40;

    /// <summary>
    /// $86:F3D4, the falling spark's launch table: seven four-byte records of a whole and a fractional drift word, which
    /// random bits two through four select.
    /// </summary>
    internal const int FallingSparkLaunchTable = 0x86f3d4;

    /// <summary>The bytes of one falling-spark launch record: its whole word, then its fractional word.</summary>
    internal const int FallingSparkLaunchBytes = 4;

    /// <summary>The authored records the falling spark's launch table holds, after which its code follows.</summary>
    internal const int FallingSparkAuthoredLaunches = 7;

    /// <summary>$A2:D38C, the shove of an Oum's box that only shoves, which asks $A0:ABE7 with X at the box's record.</summary>
    internal const int OumShoveTouch = 0xa2d38c;

    /// <summary>$A2:D388, the touch of an Oum's jet, which hurts through $A0:A477, leaving X at the Oum's slot, then shoves.</summary>
    internal const int OumHurtingTouch = 0xa2d388;

    /// <summary>The enemy record's words $A0:ABE7 reads, indexed by X: its place across, its radius across, its place down and its radius down.</summary>
    internal static readonly int[] StoodOnWords = [0x0f7a, 0x0f82, 0x0f7e, 0x0f84];

    /// <summary>The bytes of one part of an extended picture: its offset across and down, its sprite map, and its list of boxes.</summary>
    internal const int ExtendedPartBytes = 8;

    /// <summary>The bytes of one box of an enemy: its left, top, right and bottom, its touch and its shot.</summary>
    internal const int EnemyBoxBytes = 12;
}
