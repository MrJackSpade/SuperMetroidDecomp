using System.IO.Compression;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// Classic's native captures of the original CPU, kept beside the glitch checks: where they are, how their lines are
/// read, and how they write a word.
/// </summary>
internal static class Captures
{
    /// <summary>The path of the capture archive named <paramref name="name"/>.</summary>
    public static string Fixture(string name) => ProjectSettings.GlobalizePath($"res://game/tests/glitches/fixtures/{name}");

    /// <summary>The lines of <paramref name="entry"/> in the archive <paramref name="zip"/>, its header first, empty lines left out.</summary>
    public static string[] Lines(string zip, string entry)
    {
        using ZipArchive archive = ZipFile.OpenRead(Fixture(zip));
        ZipArchiveEntry found = archive.GetEntry(entry) ?? throw new InvalidOperationException($"The capture {zip} holds no {entry}.");
        using var reader = new StreamReader(found.Open());
        return reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    /// <summary>A word as the captures write it.</summary>
    public static string Hex(int word) => (word & 0xFFFF).ToString("X4", System.Globalization.CultureInfo.InvariantCulture);
}
