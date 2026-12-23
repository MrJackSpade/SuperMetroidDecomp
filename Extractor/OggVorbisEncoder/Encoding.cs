using System;

namespace OggVorbisEncoder;

/// <summary>The arithmetic of Vorbis's packed numbers and codewords.</summary>
public static class Encoding
{
    /// <summary>How many bits of a packed float its mantissa has, the lowest ones, below the exponent's.</summary>
    private const int Man = 21;

    /// <summary>What is taken off a packed float's exponent.</summary>
    private const int ExpBias = 768; // bias toward values smaller than 1.

    /// <summary>How many bits a number needs: the place of its highest bit set, counted from 1, and 0 for 0.</summary>
    /// <param name="value">The number, not less than 0.</param>
    public static int Log(int value)
    {
        int ret;

        for (ret = 0; value != 0; ret++)
            value >>= 1;

        return ret;
    }

    /// <summary>The number a codebook's packed 32 bits stand for, as its least value and its step are kept.</summary>
    /// <param name="value">The bits: the sign the highest, then ten of exponent, then the mantissa.</param>
    public static float UnpackFloat(int value)
    {
        double mant = value & 0x1fffff;
        var sign = value & 0x80000000;
        var exp = (int)((value & 0x7fe00000L) >> Man);

        if (sign != 0)
            mant = -mant;

        return (float)(mant * Math.Pow(2, exp - (Man - 1) - ExpBias));
    }

    //given a list of word lengths, generate a list of codewords.  Works
    //  for length ordered or unordered, always assigns the lowest valued
    //  codewords first.  Extended to handle unused entries (length 0) 
    /// <summary>
    ///     The codeword of each entry of a codebook, by the lengths alone, its bits turned about to be written lowest first.
    /// </summary>
    /// <param name="l">The length of each entry's codeword, in bits; 0 for an entry not used.</param>
    /// <param name="sparsecount">How many entries are used, to be given the words of those alone; 0 for a word an entry, used or not.</param>
    /// <returns>The words; null where the lengths make no whole tree of codewords.</returns>
    public static uint[] MakeWords(byte[] l, int sparsecount)
    {
        var count = 0;
        var n = l.Length;
        var marker = new uint[33];

        var r = new uint[sparsecount != 0 ? sparsecount : n];

        for (var i = 0; i < n; i++)
        {
            int length = l[i];
            if (length > 0)
            {
                var entry = marker[length];

                // when we claim a node for an entry, we also claim the nodes
                // below it (pruning off the imagined tree that may have dangled
                // from it) as well as blocking the use of any nodes directly
                // above for leaves 
                if ((length < 32) && (entry >> length != 0))
                    return null;
                r[count++] = entry;

                // Look to see if the next shorter marker points to the node
                // above. if so, update it and repeat.  
                {
                    for (var j = length; j > 0; j--)
                    {
                        if ((marker[j] & 1) != 0)
                        {
                            // have to jump branches 
                            if (j == 1)
                                marker[1]++;
                            else
                                marker[j] = marker[j - 1] << 1;
                            break;
                            // invariant says next upper marker would already have been moved if it was on the same path
                        }
                        marker[j]++;
                    }
                }

                // prune the tree; the implicit invariant says all the longer
                // markers were dangling from our just-taken node.  Dangle them
                // from our *new* node. 
                for (var j = length + 1; j < 33; j++)
                    if (marker[j] >> 1 == entry)
                    {
                        entry = marker[j];
                        marker[j] = marker[j - 1] << 1;
                    }
                    else
                        break;
            }
            else if (sparsecount == 0) count++;
        }

        // any underpopulated tree must be rejected. 
        // Single-entry codebooks are a retconned extension to the spec.
        // They have a single codeword '0' of length 1 that results in an
        // underpopulated tree.  Shield that case from the underformed tree check. 
        if (!((count == 1) && (marker[2] == 2)))
            for (var i = 1; i < 33; i++)
                if ((marker[i] & (0xffffffffUL >> (32 - i))) != 0)
                    return null;

        // bitreverse the words because our bitwise packer/unpacker is LSb endian 
        count = 0;
        for (var i = 0; i < n; i++)
        {
            uint temp = 0;
            for (var j = 0; j < l[i]; j++)
            {
                temp <<= 1;
                temp |= (r[count] >> j) & 1;
            }

            if (sparsecount != 0)
            {
                if (l[i] != 0)
                    r[count++] = temp;
            }
            else
                r[count++] = temp;
        }

        return r;
    }
}
