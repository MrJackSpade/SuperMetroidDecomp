namespace OggVorbisEncoder.Setup;

/// <summary>What a stream's residue is made from: a shared setup, with what one step of quality has of its own.</summary>
public interface IResidueTemplate
{
    /// <summary>How the channels are taken, in place of the shared setup's own type.</summary>
    ResidueType ResidueType { get; }
    /// <summary>What frequency the residue is written up to.</summary>
    ResidueLimitType LimitType { get; }
    /// <summary>How many lines a partition has, in place of the shared setup's own number.</summary>
    int Grouping { get; }
    /// <summary>The shared setup, whose classes and their bounds are used.</summary>
    ResidueEntry Residue { get; }
    /// <summary>The book the partitions' classes are written by.</summary>
    IStaticCodeBook BookAux { get; }
    /// <summary>The books the partitions are written by.</summary>
    IStaticBookBlock BooksBase { get; }
}
