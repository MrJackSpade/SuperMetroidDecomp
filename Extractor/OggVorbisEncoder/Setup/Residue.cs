using System.Linq;

namespace OggVorbisEncoder.Setup;

/// <summary>The setup of a residue, how what is left of a block's lines over the floor is written: in partitions of so many lines, each of a class.</summary>
public class ResidueEntry
{
    /// <summary>A residue's setup, its lists made as long as the format allows; one that long already is kept, not copied.</summary>
    /// <param name="begin">The first line written.</param>
    /// <param name="end">The line past the last written.</param>
    /// <param name="grouping">How many lines a partition has.</param>
    /// <param name="partitions">How many classes there are.</param>
    /// <param name="partitionValues">Not used by the encoder.</param>
    /// <param name="groupBook">The book the classes are written by.</param>
    /// <param name="secondStages">Which stages each class has a book in.</param>
    /// <param name="bookList">Those books, class by class and stage by stage.</param>
    /// <param name="classMetric1">The first bound of each class.</param>
    /// <param name="classMetric2">The second bound of each class.</param>
    /// <param name="residueType">How the channels are taken.</param>
    public ResidueEntry(
        int begin,
        int end,
        int grouping,
        int partitions,
        int partitionValues,
        int groupBook,
        int[] secondStages,
        int[] bookList,
        int[] classMetric1,
        int[] classMetric2,
        ResidueType residueType)
    {
        Begin = begin;
        End = end;
        Grouping = grouping;
        Partitions = partitions;
        PartitionValues = partitionValues;
        GroupBook = groupBook;
        SecondStages = secondStages.ToFixedLength(64);
        BookList = bookList.ToFixedLength(512);
        ClassMetric1 = classMetric1.ToFixedLength(64);
        ClassMetric2 = classMetric2.ToFixedLength(64);
        ResidueType = residueType;
    }

    /// <summary>The first line written.</summary>
    public int Begin { get; }

    /// <summary>The line past the last written, set for a stream by its low pass; -1 in a template. For type two every channel's lines count.</summary>
    public int End { get; set; }

    /// <summary>How many classes the partitions are told apart into.</summary>
    public int Partitions { get; }

    /// <summary>Not used by the encoder, and -1 in every template.</summary>
    public int PartitionValues { get; }

    /// <summary>The book the classes are written by, by its number in the stream; -1 in a template.</summary>
    public int GroupBook { get; set; }

    /// <summary>For each class, a bit for each stage it has a book in, the first stage's the lowest.</summary>
    public int[] SecondStages { get; }

    /// <summary>The books of the classes' stages, by their numbers in the stream, class by class and stage by stage.</summary>
    public int[] BookList { get; }

    /// <summary>The greatest value a partition of each class may have, for type two in its first channel; the last class has no bound.</summary>
    public int[] ClassMetric1 { get; }

    /// <summary>
    ///     For type one, what a hundred times the mean of a partition of each class must be under, or less than nothing for no
    ///     such bound; for type two, the greatest value it may have in the channels after the first.
    /// </summary>
    public int[] ClassMetric2 { get; }

    /// <summary>How the channels are taken: each by itself, or together as one.</summary>
    public ResidueType ResidueType { get; }

    /// <summary>How many lines a partition has.</summary>
    public int Grouping { get; }

    /// <summary>A copy for a stream, with another type and size of partition, and with lists of its own for the stream to change.</summary>
    /// <param name="residueTypeOverride">The copy's type.</param>
    /// <param name="groupingOverride">How many lines a partition of the copy has.</param>
    public ResidueEntry Clone(ResidueType residueTypeOverride, int groupingOverride)
        => new ResidueEntry(
            Begin,
            End,
            groupingOverride,
            Partitions,
            PartitionValues,
            GroupBook,
            SecondStages.ToArray(),
            BookList.ToArray(),
            ClassMetric1.ToArray(),
            ClassMetric2.ToArray(),
            residueTypeOverride);
}
