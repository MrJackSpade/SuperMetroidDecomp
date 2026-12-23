namespace OggVorbisEncoder.Setup;

/// <summary>The books the partitions of a residue are written by, at one step of quality.</summary>
public interface IStaticBookBlock
{
    /// <summary>The books of each class, by the stage they write; null for a stage a class skips, and nothing for one never written.</summary>
    IStaticCodeBook[][] Books { get; }
}
