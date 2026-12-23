namespace OggVorbisEncoder.Setup;

/// <summary>What a stream's residue is made from, with the books for a stream whose bit rate is managed beside those used.</summary>
public class ResidueTemplate : IResidueTemplate
{
    /// <summary>What a residue is made from.</summary>
    /// <param name="residueType">How the channels are taken.</param>
    /// <param name="limitType">What frequency it is written up to.</param>
    /// <param name="grouping">How many lines a partition has.</param>
    /// <param name="residue">The shared setup its classes are of.</param>
    /// <param name="bookAux">The book the partitions' classes are written by.</param>
    /// <param name="booxAuxManaged">The same for a managed bit rate.</param>
    /// <param name="booksBase">The books the partitions are written by.</param>
    /// <param name="booksBaseManaged">The same for a managed bit rate.</param>
    public ResidueTemplate(
        ResidueType residueType,
        ResidueLimitType limitType,
        int grouping,
        ResidueEntry residue,
        IStaticCodeBook bookAux,
        IStaticCodeBook booxAuxManaged,
        IStaticBookBlock booksBase,
        IStaticBookBlock booksBaseManaged)
    {
        ResidueType = residueType;
        LimitType = limitType;
        Residue = residue;
        BookAux = bookAux;
        BookAuxManaged = booxAuxManaged;
        BooksBase = booksBase;
        BooksBaseManaged = booksBaseManaged;
        Grouping = grouping;
    }

    /// <inheritdoc/>
    public ResidueType ResidueType { get; }
    /// <inheritdoc/>
    public ResidueLimitType LimitType { get; }
    /// <inheritdoc/>
    public int Grouping { get; }
    /// <inheritdoc/>
    public ResidueEntry Residue { get; }
    /// <inheritdoc/>
    public IStaticCodeBook BookAux { get; }
    /// <summary>The book the classes are written by where the bit rate is managed, which this encoder does not do.</summary>
    public IStaticCodeBook BookAuxManaged { get; }
    /// <inheritdoc/>
    public IStaticBookBlock BooksBase { get; }
    /// <summary>The books the partitions are written by where the bit rate is managed, which this encoder does not do.</summary>
    public IStaticBookBlock BooksBaseManaged { get; }
}
