using System;
using OggVorbisEncoder.Setup;

namespace OggVorbisEncoder.Lookups;

/// <summary>
///     Writes a residue, what is left of the lines over the floor: its partitions are told apart into classes by how loud
///     they are, and each is written by its class's books, in up to so many stages, each writing what the last left over.
/// </summary>
public class ResidueLookup
{
    /// <summary>The books of each class, by the stage; null for a class that is not written, or a stage it skips.</summary>
    private readonly CodeBook[][] _partitionBooks;

    /// <summary>The book the partitions' classes are written by, several partitions to a codeword.</summary>
    private readonly CodeBook _phraseBook;

    /// <summary>The residue's setup.</summary>
    private readonly ResidueEntry _residue;

    /// <summary>The most stages any class has.</summary>
    private readonly int _stages;

    /// <summary>A residue ready to be written.</summary>
    /// <param name="residue">The residue's setup.</param>
    /// <param name="fullBooks">The stream's codebooks, by the numbers the setup gives.</param>
    public ResidueLookup(ResidueEntry residue, CodeBook[] fullBooks)
    {
        _residue = residue;

        _phraseBook = fullBooks[residue.GroupBook];

        var acc = 0;
        var maxstage = 0;

        _partitionBooks = new CodeBook[residue.Partitions][];

        for (var j = 0; j < _partitionBooks.Length; j++)
        {
            var stages = Encoding.Log(residue.SecondStages[j]);
            if (stages == 0)
                continue;

            if (stages > maxstage)
                maxstage = stages;

            _partitionBooks[j] = new CodeBook[stages];

            for (var k = 0; k < stages; k++)
                if ((residue.SecondStages[j] & (1 << k)) != 0)
                    _partitionBooks[j][k] = fullBooks[residue.BookList[acc++]];
        }

        _stages = maxstage;
    }

    /// <summary>Writes the residue of a block's channels, as its type has it; only types one and two can be written.</summary>
    /// <param name="buffer">What it is written into.</param>
    /// <param name="pcmend">How many samples the block has.</param>
    /// <param name="couples">Each channel's residue, which is changed as it is written.</param>
    /// <param name="nonzero">Whether each channel has anything to write.</param>
    /// <param name="channels">How many channels there are.</param>
    /// <param name="partword">The class of each partition, by the channel, from <see cref="Class"/>; null where all are silent.</param>
    /// <returns>Always 0.</returns>
    public int Forward(
        EncodeBuffer buffer,
        int pcmend,
        int[][] couples,
        bool[] nonzero,
        int channels,
        int[][] partword)
    {
        return _residue.ResidueType switch
        {
            ResidueType.One => Res1Forward(buffer, pcmend, couples, nonzero, channels, partword),
            ResidueType.Two => Res2Forward(buffer, pcmend, couples, nonzero, channels, partword),
            _ => throw new NotImplementedException(),
        };
    }

    /// <summary>Writes a residue of type one: each channel's by itself, those with nothing in them left out.</summary>
    /// <param name="buffer">What it is written into.</param>
    /// <param name="pcmend">Not used.</param>
    /// <param name="couples">Each channel's residue; those with something in them are moved to its front.</param>
    /// <param name="nonzero">Whether each channel has anything to write.</param>
    /// <param name="channels">How many channels there are.</param>
    /// <param name="partword">The class of each partition, by the channel.</param>
    /// <returns>Always 0.</returns>
    private int Res1Forward(EncodeBuffer buffer, int pcmend, int[][] couples, bool[] nonzero, int channels,
        int[][] partword)
    {
        var used = 0;

        for (var i = 0; i < channels; i++)
        {
            if (nonzero[i])
                couples[used++] = couples[i];
        }

        return (used > 0)
            ? InnerForward(buffer, couples, used, partword)
            : 0;
    }

    /// <summary>Writes a residue of type two: the channels' lines taken in turn, as if they were one channel's.</summary>
    /// <param name="buffer">What it is written into.</param>
    /// <param name="pcmend">How many samples the block has; each channel has half as many lines.</param>
    /// <param name="couples">Each channel's residue, which is left as it is.</param>
    /// <param name="nonzero">Whether each channel has anything to write; with none that has, nothing is written.</param>
    /// <param name="channels">How many channels there are.</param>
    /// <param name="partword">The class of each partition, of the one channel they are taken as.</param>
    /// <returns>Always 0.</returns>
    private int Res2Forward(EncodeBuffer buffer, int pcmend, int[][] couples, bool[] nonzero, int channels,
        int[][] partword)
    {
        var n = pcmend / 2;

        var used = false;

        // don't duplicate the code; use a working vector hack for now and
        // reshape ourselves into a single channel res1
        var work = new int[channels * n];
        for (var i = 0; i < channels; i++)
        {
            var pcm = couples[i];
            used = used || nonzero[i];

            for (int j = 0, k = i; j < n; j++, k += channels)
                work[k] = pcm[j];
        }

        return used
            ? InnerForward(buffer, new[] { work }, 1, partword)
            : 0;
    }

    /// <summary>Writes the partitions stage by stage, their classes among the first stage's.</summary>
    /// <param name="buffer">What it is written into.</param>
    /// <param name="work">Each channel's residue, which is lessened by what each stage writes.</param>
    /// <param name="channels">How many channels are written.</param>
    /// <param name="partword">The class of each partition, by the channel.</param>
    /// <returns>Always 0.</returns>
    private int InnerForward(EncodeBuffer buffer, int[][] work, int channels, int[][] partword)
    {
        var n = _residue.End - _residue.Begin;
        var partitionValues = n / _residue.Grouping;

        // we code the partition words for each channel, then the residual
        // words for a partition per channel until we've written all the
        // residual words for that partition word.  Then write the next
        // partition channel words
        for (var s = 0; s < _stages; s++)
            for (var i = 0; i < partitionValues;)
            {
                // first we encode a partition codeword for each channel 
                if (s == 0)
                    for (var j = 0; j < channels; j++)
                    {
                        var val = partword[j][i];
                        for (var k = 1; k < _phraseBook.Dimensions; k++)
                        {
                            val *= _residue.Partitions;
                            if (i + k < partitionValues)
                                val += partword[j][i + k];
                        }

                        if (val < _phraseBook.Entries)
                            buffer.WriteBook(_phraseBook, val);
                    }

                // now we encode interleaved residual values for the partitions 
                for (var k = 0; (k < _phraseBook.Dimensions) && (i < partitionValues); k++, i++)
                {
                    var offset = i * _residue.Grouping + _residue.Begin;

                    for (var j = 0; j < channels; j++)
                        if ((_residue.SecondStages[partword[j][i]] & (1 << s)) != 0)
                        {
                            var statebook = _partitionBooks[partword[j][i]][s];
                            if (statebook != null)
                                EncodePart(buffer, work[j], offset, _residue.Grouping, statebook);
                        }
                }
            }

        return 0;
    }

    /// <summary>Writes one stage of a partition by one book, and takes what is written off the residue.</summary>
    /// <param name="buffer">What it is written into.</param>
    /// <param name="vec">The channel's residue.</param>
    /// <param name="offset">The partition's first line.</param>
    /// <param name="n">How many lines the partition has.</param>
    /// <param name="book">The book, each of whose entries stands for several lines.</param>
    private static void EncodePart(EncodeBuffer buffer, int[] vec, int offset, int n, CodeBook book)
    {
        var step = n / book.Dimensions;

        for (var i = 0; i < step; i++)
        {
            var entry = LocalBookBestError(book, vec, offset + i * book.Dimensions);
            buffer.WriteBook(book, entry);
        }
    }

    /// <summary>
    ///     The entry of a book nearest to some lines, whose values are then taken off them. The entry the lines round to is
    ///     taken where the book uses it; otherwise every entry it uses is tried.
    /// </summary>
    /// <param name="book">The book, whose entries stand for at most eight lines.</param>
    /// <param name="vec">The channel's residue.</param>
    /// <param name="offset">The first of the lines.</param>
    /// <returns>The entry, from 0.</returns>
    private static int LocalBookBestError(CodeBook book, int[] vec, int offset)
    {
        int i;
        int o;
        var ze = book.QuantValues >> 1;
        var index = 0;

        // assumes integer/centered encoder codebook maptype 1 no more than dim 8 
        Span<int> p = stackalloc int[8];
        if (book.Delta != 1)
            for (i = 0, o = book.Dimensions; i < book.Dimensions; i++)
            {
                var v = (vec[offset + --o] - book.MinVal + (book.Delta >> 1)) / book.Delta;
                var m = v < ze ? ((ze - v) << 1) - 1 : (v - ze) << 1;
                index = index * book.QuantValues + (m < 0 ? 0 : (m >= book.QuantValues ? book.QuantValues - 1 : m));
                p[o] = v * book.Delta + book.MinVal;
            }
        else
            for (i = 0, o = book.Dimensions; i < book.Dimensions; i++)
            {
                var v = vec[offset + --o] - book.MinVal;
                var m = v < ze ? ((ze - v) << 1) - 1 : (v - ze) << 1;
                index = index * book.QuantValues + (m < 0 ? 0 : (m >= book.QuantValues ? book.QuantValues - 1 : m));
                p[o] = v * book.Delta + book.MinVal;
            }

        if (book.StaticBook.LengthList[index] <= 0)
        {
            // assumes integer/centered encoder codebook maptype 1 no more than dim 8 
            var best = -1;
            var e = new int[8];
            var maxval = book.MinVal + book.Delta * (book.QuantValues - 1);
            for (i = 0; i < book.Entries; i++)
            {
                if (book.StaticBook.LengthList[i] > 0)
                {
                    var current = 0;
                    for (var j = 0; j < book.Dimensions; j++)
                    {
                        var val = e[j] - vec[offset + j];
                        current += val * val;
                    }

                    if ((best == -1) || (current < best))
                    {
                        for (var x = 0; x < e.Length; x++)
                            p[x] = e[x];

                        best = current;
                        index = i;
                    }
                }

                // assumes the value patterning created by the tools in vq
                var l = 0;
                while (e[l] >= maxval)
                    e[l++] = 0;

                if (e[l] >= 0)
                    e[l] += book.Delta;

                e[l] = -e[l];
            }
        }

        if (index > -1)
            for (i = 0; i < book.Dimensions; i++)
                vec[offset++] -= p[i];

        return index;
    }

    /// <summary>Tells the partitions of a block's channels apart into classes, by how loud each is.</summary>
    /// <param name="couples">Each channel's residue.</param>
    /// <param name="nonzero">Whether each channel has anything to write.</param>
    /// <param name="channels">How many channels there are.</param>
    /// <returns>The class of each partition, by the channel, or for type two as one channel's; null where no channel has anything.</returns>
    public int[][] Class(int[][] couples, bool[] nonzero, int channels)
    {
        for (var channel = 0; channel < channels; channel++)
        {
            if (nonzero[channel])
            {
                switch (_residue.ResidueType)
                {
                    case ResidueType.One:
                        return ResOneClass(couples, channels);
                    case ResidueType.Two:
                        return ResTwoClass(couples, channels);
                }
            }
        }
        return null;
    }

    /// <summary>
    ///     The classes of a residue of type one: the first whose metrics a partition is within, by its greatest value and by
    ///     a hundred times its mean, or the last class for one within none.
    /// </summary>
    /// <param name="couples">Each channel's residue.</param>
    /// <param name="channels">How many channels there are.</param>
    /// <returns>The class of each partition, by the channel.</returns>
    private int[][] ResOneClass(int[][] couples, int channels)
    {
        var n = _residue.End - _residue.Begin;

        var valueCount = n / _residue.Grouping;

        var partword = new int[channels][];
        for (int c = 0; c < channels; c++)
            partword[c] = new int[valueCount];

        for (int i = 0; i < valueCount; i++)
        {
            int offset = i * _residue.Grouping + _residue.Begin;
            int j;
            for (j = 0; j < channels; j++)
            {
                int max = 0;
                int ent = 0;
                int k;
                for (k = 0; k < _residue.Grouping; k++)
                {
                    if (MathExtensions.SafeAbs(couples[j][offset + k]) > max) max = MathExtensions.SafeAbs(couples[j][offset + k]);
                    ent += MathExtensions.SafeAbs(couples[j][offset + k]);
                }
                ent = (int)(ent * (100.0f / _residue.Grouping));

                for (k = 0; k < _residue.Partitions - 1; k++)
                    if (max <= _residue.ClassMetric1[k] &&
                       (_residue.ClassMetric2[k] < 0 || ent < _residue.ClassMetric2[k]))
                        break;

                partword[j][i] = k;
            }
        }

        return partword;
    }

    /// <summary>
    ///     The classes of a residue of type two: the first whose metrics a partition is within, by the greatest value of the
    ///     first channel and by the greatest of the others, or the last class for one within none.
    /// </summary>
    /// <param name="couples">Each channel's residue.</param>
    /// <param name="channels">How many channels there are.</param>
    /// <returns>The class of each partition, of the one channel they are taken as.</returns>
    private int[][] ResTwoClass(int[][] couples, int channels)
    {
        var n = _residue.End - _residue.Begin;

        var valueCount = n / _residue.Grouping;

        var partword = new int[1][];
        partword[0] = new int[valueCount];

        for (int i = 0, l = _residue.Begin / channels; i < valueCount; i++)
        {
            var magMax = 0;
            var angMax = 0;
            for (var g = 0; g < _residue.Grouping; g += channels)
            {
                var abs = MathExtensions.SafeAbs(couples[0][l]);
                if (abs > magMax)
                    magMax = abs;

                for (var k = 1; k < channels; k++)
                {
                    abs = MathExtensions.SafeAbs(couples[k][l]);
                    if (abs > angMax)
                        angMax = abs;
                }

                l++;
            }

            int j;
            for (j = 0; j < _residue.Partitions - 1; j++)
                if ((magMax <= _residue.ClassMetric1[j])
                    && (angMax <= _residue.ClassMetric2[j]))
                    break;

            partword[0][i] = j;
        }

        return partword;
    }
}
