using System;
using OggVorbisEncoder.Setup;

namespace OggVorbisEncoder;

/// <summary>The bits of a packet as they are written, packed from the lowest bit of each byte up, as Vorbis packs them.</summary>
public class EncodeBuffer
{
    /// <summary>How many bytes the buffer begins with where no size is asked for, and grows by.</summary>
    private const int BufferIncrement = 256;

    /// <summary>The number whose lowest bits are set and no other, by how many of them, from none to all 32.</summary>
    private static readonly uint[] Mask =
    {
        0x00000000, 0x00000001, 0x00000003, 0x00000007, 0x0000000f,
        0x0000001f, 0x0000003f, 0x0000007f, 0x000000ff, 0x000001ff,
        0x000003ff, 0x000007ff, 0x00000fff, 0x00001fff, 0x00003fff,
        0x00007fff, 0x0000ffff, 0x0001ffff, 0x0003ffff, 0x0007ffff,
        0x000fffff, 0x001fffff, 0x003fffff, 0x007fffff, 0x00ffffff,
        0x01ffffff, 0x03ffffff, 0x07ffffff, 0x0fffffff, 0x1fffffff,
        0x3fffffff, 0x7fffffff, 0xffffffff
    };

    /// <summary>The bytes, with room past those written, which is clear.</summary>
    private byte[] _buffer;

    /// <summary>How many bits of the byte being written are filled, from 0 to 7.</summary>
    private int _endBit;

    /// <summary>Which byte is being written, from 0.</summary>
    private int _endByte;

    /// <summary>An empty buffer of the usual size.</summary>
    public EncodeBuffer()
        : this(BufferIncrement)
    {
    }

    /// <summary>An empty buffer with room for some bytes, which grows as it needs more.</summary>
    /// <param name="initialBufferSize">How many bytes it has room for at first.</param>
    public EncodeBuffer(int initialBufferSize)
    {
        _buffer = new byte[initialBufferSize];
    }

    /// <summary>How many bytes are written, the one partly filled among them.</summary>
    private int Bytes => _endByte + (_endBit + 7) / 8;

    /// <summary>Writes the codeword of an entry of a codebook; an entry the book does not have writes nothing.</summary>
    /// <param name="book">The codebook, made ready for encoding.</param>
    /// <param name="a">The entry, from 0.</param>
    public void WriteBook(CodeBook book, int a)
    {
        if ((a < 0) || (a >= book.Entries))
            return;

        Write(book.CodeList[a], book.StaticBook.LengthList[a]);
    }

    /// <summary>Writes each character in eight bits, so that only the lowest byte of one is kept, with no length and no end.</summary>
    /// <param name="str">The text, written in order; an empty one writes nothing.</param>
    public void WriteString(string str)
    {
        foreach (var c in str)
            Write(c, 8);
    }

    /// <summary>Writes the lowest bits of a number, the lowest first.</summary>
    /// <param name="value">The number, whose higher bits are left out.</param>
    /// <param name="bits">How many bits are written, from 0 to 32; any other number throws.</param>
    public void Write(uint value, int bits)
    {
        if ((bits < 0) || (bits > 32))
            throw new ArgumentException($"{nameof(bits)} must be between 0 and 32");

        if (_endByte >= _buffer.Length - 4)
        {
            if (_buffer.Length > int.MaxValue - BufferIncrement)
                throw new InvalidOperationException("Maximum buffer size exceeded");

            Array.Resize(ref _buffer, _buffer.Length + BufferIncrement);
        }

        value &= Mask[bits];
        bits += _endBit;

        _buffer[_endByte] = (byte)(_buffer[_endByte] | (value << _endBit));

        if (bits >= 8)
        {
            _buffer[_endByte + 1] = (byte)(value >> (8 - _endBit));
            if (bits >= 16)
            {
                _buffer[_endByte + 2] = (byte)(value >> (16 - _endBit));
                if (bits >= 24)
                {
                    _buffer[_endByte + 3] = (byte)(value >> (24 - _endBit));
                    if (bits >= 32)
                        if (_endBit != 0)
                            _buffer[_endByte + 4] = (byte)(value >> (32 - _endBit));
                        else
                            _buffer[_endByte + 4] = 0;
                }
            }
        }

        _endByte += bits / 8;
        _endBit = bits & 7;
    }

    /// <summary>The bytes written, cut to their length: the buffer's own array, not a copy.</summary>
    public byte[] GetBytes()
    {
        Array.Resize(ref _buffer, Bytes);
        return _buffer;
    }

    /// <summary>
    ///     The bytes written, copied out, leaving the buffer empty and cleared to be written again as a new one is: one
    ///     buffer writes every packet of a stream.
    /// </summary>
    public byte[] TakeBytes()
    {
        var bytes = _buffer.AsSpan(0, Bytes).ToArray();
        Array.Clear(_buffer);
        _endByte = 0;
        _endBit = 0;
        return bytes;
    }
}
