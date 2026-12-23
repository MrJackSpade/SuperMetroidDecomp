using System;

namespace OggVorbisEncoder.Setup;

/// <summary>A codebook made ready to encode with. What only a decoder needs of it is not worked out.</summary>
public class CodeBook
{
    /// <summary>A codebook of values already worked out.</summary>
    /// <param name="dimensions">How many values each entry stands for.</param>
    /// <param name="entries">How many entries it has.</param>
    /// <param name="usedEntries">How many of them have a codeword; <see cref="InitEncode"/> gives the number of all.</param>
    /// <param name="staticBook">The book as the setup gives it.</param>
    /// <param name="valueList">Every entry's values; null in encoding.</param>
    /// <param name="codeList">Every entry's codeword.</param>
    /// <param name="decIndex">For decoding; null in encoding.</param>
    /// <param name="decCodeLengths">For decoding; null in encoding.</param>
    /// <param name="decFirstTable">For decoding; null in encoding.</param>
    /// <param name="decFirstTableN">For decoding; 0 in encoding.</param>
    /// <param name="decMaxLength">For decoding; 0 in encoding.</param>
    /// <param name="quantValues">How many values each element of an entry may have.</param>
    /// <param name="minVal">The least of them.</param>
    /// <param name="delta">How far they are apart.</param>
    public CodeBook(
        int dimensions,
        int entries,
        int usedEntries,
        IStaticCodeBook staticBook,
        float[] valueList,
        uint[] codeList,
        int[] decIndex,
        byte[] decCodeLengths,
        uint[] decFirstTable,
        int decFirstTableN,
        int decMaxLength,
        int quantValues,
        int minVal,
        int delta)
    {
        Dimensions = dimensions;
        Entries = entries;
        UsedEntries = usedEntries;
        StaticBook = staticBook;
        ValueList = valueList;
        CodeList = codeList;
        DecIndex = decIndex;
        DecCodeLengths = decCodeLengths;
        DecFirstTable = decFirstTable;
        DecFirstTableN = decFirstTableN;
        DecMaxLength = decMaxLength;
        QuantValues = quantValues;
        MinVal = minVal;
        Delta = delta;
    }

    /// <summary>
    ///     codebook dimensions (elements per vector)
    /// </summary>
    public int Dimensions { get; }

    /// <summary>
    ///     codebook entries
    /// </summary>
    public int Entries { get; }

    /// <summary>
    ///     populated codebook entries
    /// </summary>
    public int UsedEntries { get; }

    /// <summary>The book as the setup gives it, with the lengths of its codewords.</summary>
    public IStaticCodeBook StaticBook { get; }

    /* for encode, the below are entry-ordered, fully populated */
    /* for decode, the below are ordered by bitreversed codeword and only
       used entries are populated */

    /// <summary>
    ///     list of dim*entries actual entry values
    /// </summary>
    public float[] ValueList { get; }

    /// <summary>
    ///     list of bitstream codewords for each entry
    /// </summary>
    public uint[] CodeList { get; }

    /// <summary>
    ///     only used if sparseness collapsed
    /// </summary>
    public int[] DecIndex { get; }

    /// <summary>The codewords' lengths in a decoder's order; null, as the encoder does not decode.</summary>
    public byte[] DecCodeLengths { get; }


    /// <summary>A decoder's table of the entries by a codeword's first bits; null, as the encoder does not decode.</summary>
    public uint[] DecFirstTable { get; }

    /// <summary>How many first bits that table goes by; 0, as the encoder does not decode.</summary>
    public int DecFirstTableN { get; }

    /// <summary>The length of a decoder's longest codeword; 0, as the encoder does not decode.</summary>
    public int DecMaxLength { get; }

    /* The current encoder uses only centered, integer-only lattice books. */
    /// <summary>How many values each element of an entry may have, one evenly after another.</summary>
    public int QuantValues { get; }

    /// <summary>The least value an element may have.</summary>
    public int MinVal { get; }

    /// <summary>How far one value an element may have is from the next.</summary>
    public int Delta { get; }

    /// <summary>Makes a book ready to encode with: works out its codewords, and the values its elements may have.</summary>
    /// <param name="source">The book as the setup gives it.</param>
    public static CodeBook InitEncode(IStaticCodeBook source)
    {
        return new CodeBook(
            source.Dimensions,
            source.LengthList.Length,
            source.LengthList.Length,
            source,
            null,
            Encoding.MakeWords(source.LengthList, 0),
            null,
            null,
            null,
            0,
            0,
            source.GetQuantVals(),
            (int)Math.Round(Encoding.UnpackFloat(source.QuantMin)),
            (int)Math.Round(Encoding.UnpackFloat(source.QuantDelta))
        );
    }
}
