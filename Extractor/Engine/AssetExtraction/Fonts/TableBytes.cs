using System.Buffers.Binary;

namespace SuperMetroid.AssetExtraction.Engine.Fonts;

/// <summary>The bytes of a font file, or of one of its tables, as they are written: every number with its highest byte first, as the format has them.</summary>
internal sealed class TableBytes
{
    /// <summary>What has been written.</summary>
    private readonly MemoryStream _bytes = new();

    /// <summary>How many bytes have been written.</summary>
    public int Length => checked((int)_bytes.Length);

    /// <summary>Writes one byte.</summary>
    /// <param name="value">The byte.</param>
    public void Byte(byte value) => _bytes.WriteByte(value);

    /// <summary>Writes a number of two bytes that is never less than nothing.</summary>
    /// <param name="value">The number; one that two bytes cannot hold throws.</param>
    public void Unsigned16(int value)
    {
        Span<byte> two = stackalloc byte[2];
        BinaryPrimitives.WriteUInt16BigEndian(two, checked((ushort)value));
        _bytes.Write(two);
    }

    /// <summary>Writes a number of two bytes.</summary>
    /// <param name="value">The number; one that two bytes cannot hold throws.</param>
    public void Signed16(int value)
    {
        Span<byte> two = stackalloc byte[2];
        BinaryPrimitives.WriteInt16BigEndian(two, checked((short)value));
        _bytes.Write(two);
    }

    /// <summary>Writes a number of four bytes.</summary>
    /// <param name="value">The number.</param>
    public void Unsigned32(uint value)
    {
        Span<byte> four = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(four, value);
        _bytes.Write(four);
    }

    /// <summary>Writes a number of eight bytes.</summary>
    /// <param name="value">The number.</param>
    public void Signed64(long value)
    {
        Span<byte> eight = stackalloc byte[8];
        BinaryPrimitives.WriteInt64BigEndian(eight, value);
        _bytes.Write(eight);
    }

    /// <summary>Writes a name of four letters, as tables, scripts and features are named.</summary>
    /// <param name="tag">The name, four plain letters.</param>
    public void Tag(string tag)
    {
        if (tag.Length != 4)
            throw new ArgumentException($"A tag is of four letters, which {tag} is not.", nameof(tag));
        Bytes(System.Text.Encoding.ASCII.GetBytes(tag));
    }

    /// <summary>Writes bytes as they are.</summary>
    /// <param name="bytes">The bytes.</param>
    public void Bytes(ReadOnlySpan<byte> bytes) => _bytes.Write(bytes);

    /// <summary>Writes noughts until what has been written is a whole number of four bytes, where each table and each glyph begins.</summary>
    public void Align()
    {
        while (_bytes.Length % 4 != 0)
            _bytes.WriteByte(0);
    }

    /// <summary>Everything written, as a new array.</summary>
    public byte[] ToArray() => _bytes.ToArray();
}
