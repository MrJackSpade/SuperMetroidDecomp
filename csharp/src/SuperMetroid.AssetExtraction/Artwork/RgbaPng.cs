using SuperMetroid.Core.Assets;
using System.Buffers.Binary;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// Reads and writes the installation's pre-coloured artwork: 8-bit RGBA PNG images, non-interlaced. A pixel with zero
/// alpha is transparent. Anything else (indexed colour, other bit depths, interlacing) is rejected, so an edited image
/// is saved in the same form as the stock one. Maps of one value a pixel (a picture's map of regions) are 8-bit
/// greyscale, read and written alike. The codec owns the file's byte-wide filter bytes, channel
/// samples and chunk checksums.
/// </summary>
public static partial class RgbaPng
{
    /// <summary>The eight-byte PNG signature.</summary>
    private static ReadOnlySpan<byte> Signature => [137, 80, 78, 71, 13, 10, 26, 10];

    /// <summary>The colour type of 8-bit-per-channel RGBA.</summary>
    private const byte RgbaColourType = 6;

    /// <summary>The colour type of greyscale, one channel.</summary>
    private const byte GreyColourType = 0;

    /// <summary>Bytes per RGBA pixel.</summary>
    private const int PixelBytes = 4;

    /// <summary>The largest dimension accepted, which bounds a malformed header's allocation; artwork is composed within it.</summary>
    internal const int MaximumDimension = 8192;


    /// <summary>
    /// Encodes an RGBA image as a PNG file's bytes: the header chunk, every row filtered by whichever of the five filters
    /// leaves the least sum of its bytes' sizes (each taken as signed: the standard choice, which leaves the most runs of
    /// small values for the compression), compressed as one zlib stream at the smallest size in one data chunk, and the
    /// end chunk. The rows and their compressed stream are laid out in <paramref name="buffers"/>, which the caller reuses
    /// from one image to the next, so encoding allocates only the finished file once the buffers have grown to the
    /// image's size. The pixels read back are exactly those given, whatever the filters.
    /// </summary>
    /// <param name="size">The image's width and height; both are positive.</param>
    /// <param name="pixels">Width times height pixels, row by row from the top.</param>
    /// <param name="buffers">The working buffers of the thread encoding the image.</param>
    /// <returns>The whole PNG file.</returns>
    /// <exception cref="ArgumentException">A dimension is zero or the pixel count does not match.</exception>
    internal static byte[] Encode(Extent16<ImagePixels> size, ReadOnlySpan<RgbaPixel> pixels, RgbaPngBuffers buffers)
    {
        Ensure.NotNull(buffers);
        if (size.X == 0 || size.Y == 0 || pixels.Length != size.X * size.Y)
            throw new ArgumentException($"A {size.X}x{size.Y} image needs {size.X * size.Y} pixels, not {pixels.Length}.", nameof(pixels));
        // A pixel's four channels are laid out in the order the file stores them.
        return EncodeRows(size, MemoryMarshal.AsBytes(pixels), PixelBytes, RgbaColourType, buffers);
    }

    /// <summary>
    /// Encodes a greyscale map as a PNG file's bytes, one byte a pixel, as <see cref="Encode"/> encodes a picture: each
    /// row by its best filter, compressed at the smallest size.
    /// </summary>
    /// <exception cref="ArgumentException">A dimension is zero or the value count does not match.</exception>
    internal static byte[] EncodeGrey(Extent16<ImagePixels> size, ReadOnlySpan<byte> greys, RgbaPngBuffers buffers)
    {
        Ensure.NotNull(buffers);
        if (size.X == 0 || size.Y == 0 || greys.Length != size.X * size.Y)
            throw new ArgumentException($"A {size.X}x{size.Y} map needs {size.X * size.Y} values, not {greys.Length}.", nameof(greys));
        return EncodeRows(size, greys, 1, GreyColourType, buffers);
    }

    /// <summary>The PNG file of an image of <paramref name="channels"/> bytes a pixel, of the colour type given.</summary>
    private static byte[] EncodeRows(Extent16<ImagePixels> size, ReadOnlySpan<byte> image, int channels, byte colourType, RgbaPngBuffers buffers)
    {
        int stride = size.X * channels;
        Span<byte> raw = buffers.Scanlines(size.Y * (stride + 1));
        Span<byte> trial = buffers.Trial(stride);
        for (int row = 0; row < size.Y; row++)
        {
            Span<byte> line = raw.Slice(row * (stride + 1), stride + 1);
            ReadOnlySpan<byte> here = image.Slice(row * stride, stride);
            ReadOnlySpan<byte> above = row > 0 ? image.Slice((row - 1) * stride, stride) : ReadOnlySpan<byte>.Empty;
            long least = long.MaxValue;
            foreach (PngRowFilter filter in Filters)
            {
                long sum = Filter(filter, here, above, trial, channels);
                if (sum >= least)
                    continue;
                least = sum;
                // The reused buffer still holds the previous image's rows, so each row's filter byte is written too.
                line[0] = (byte)filter;
                trial.CopyTo(line[1..]);
            }
        }
        MemoryStream compressed = buffers.EmptyCompressed();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.SmallestSize, leaveOpen: true))
            zlib.Write(raw);
        ReadOnlySpan<byte> data = compressed.GetBuffer().AsSpan(0, checked((int)compressed.Length));
        var file = new byte[Signature.Length + ChunkBytes(HeaderLength) + ChunkBytes(data.Length) + ChunkBytes(0)];
        Signature.CopyTo(file);
        Span<byte> header = stackalloc byte[HeaderLength];
        BinaryPrimitives.WriteUInt32BigEndian(header, size.X);
        BinaryPrimitives.WriteUInt32BigEndian(header[4..], size.Y);
        header[8] = 8;
        header[9] = colourType;
        Span<byte> rest = WriteChunk(file.AsSpan(Signature.Length), "IHDR"u8, header);
        rest = WriteChunk(rest, "IDAT"u8, data);
        WriteChunk(rest, "IEND"u8, []);
        return file;
    }

    /// <summary>The five filters a row may be stored by, in the order they are tried: the first of equals is kept.</summary>
    private static readonly PngRowFilter[] Filters = [PngRowFilter.None, PngRowFilter.Sub, PngRowFilter.Up, PngRowFilter.Average, PngRowFilter.Paeth];

    /// <summary>
    /// Filters the row <paramref name="here"/> by <paramref name="filter"/> against the row <paramref name="above"/> (empty
    /// for the first row, which is taken as zeros) into <paramref name="filtered"/>, and returns the sum of the filtered
    /// bytes' sizes, each taken as signed. A byte's neighbour to the left is the byte a pixel (<paramref name="channels"/>
    /// bytes) before it.
    /// </summary>
    private static long Filter(PngRowFilter filter, ReadOnlySpan<byte> here, ReadOnlySpan<byte> above, Span<byte> filtered, int channels)
    {
        long sum = 0;
        for (int index = 0; index < here.Length; index++)
        {
            int left = index >= channels ? here[index - channels] : 0;
            int up = above.IsEmpty ? 0 : above[index];
            int upLeft = above.IsEmpty || index < channels ? 0 : above[index - channels];
            int prediction = filter switch
            {
                PngRowFilter.None => 0,
                PngRowFilter.Sub => left,
                PngRowFilter.Up => up,
                PngRowFilter.Average => (left + up) >> 1,
                PngRowFilter.Paeth => Paeth(left, up, upLeft),
                _ => throw new ArgumentOutOfRangeException(nameof(filter), filter, "No such PNG filter."),
            };
            byte value = unchecked((byte)(here[index] - prediction));
            filtered[index] = value;
            sum += Math.Abs((int)(sbyte)value);
        }

        return sum;
    }

    /// <summary>The bytes of a chunk's type name.</summary>
    private const int ChunkTypeLength = 4;

    /// <summary>The bytes a chunk of <paramref name="dataLength"/> data bytes takes with its length, type and CRC.</summary>
    private static int ChunkBytes(int dataLength) => sizeof(uint) + ChunkTypeLength + dataLength + sizeof(uint);

    /// <summary>
    /// Reads only an RGBA PNG's size from its header chunk, which follows the signature, checking its CRC and form as
    /// <see cref="Read"/> does.
    /// </summary>
    /// <param name="input">The stream read from its current position; the caller keeps ownership.</param>
    /// <exception cref="InvalidDataException">The data does not begin with a well-formed 8-bit RGBA, non-interlaced PNG header.</exception>
    public static Extent16<ImagePixels> ReadSize(Stream input)
    {
        Ensure.NotNull(input);
        Span<byte> signature = stackalloc byte[8];
        input.ReadExactly(signature);
        if (!signature.SequenceEqual(Signature))
            throw new InvalidDataException("Not a PNG image.");
        Span<byte> prefix = stackalloc byte[8];
        input.ReadExactly(prefix);
        if (BinaryPrimitives.ReadUInt32BigEndian(prefix) != HeaderLength || Encoding.ASCII.GetString(prefix[4..]) != "IHDR")
            throw new InvalidDataException("The PNG has no header.");
        var payload = new byte[HeaderLength];
        input.ReadExactly(payload);
        Span<byte> checksum = stackalloc byte[4];
        input.ReadExactly(checksum);
        if (Crc(prefix[4..], payload) != BinaryPrimitives.ReadUInt32BigEndian(checksum))
            throw new InvalidDataException("PNG chunk IHDR fails its CRC.");
        return Header(payload);
    }

    /// <summary>The bytes of a PNG header chunk.</summary>
    private const int HeaderLength = 13;

    /// <summary>The width and height a header chunk names, which must describe an 8-bit RGBA, non-interlaced image.</summary>
    /// <exception cref="InvalidDataException">The header names another form or a size outside the supported one.</exception>
    private static Extent16<ImagePixels> Header(byte[] payload, byte colourType = RgbaColourType)
    {
        if (payload.Length != HeaderLength || payload[8] != 8 || payload[9] != colourType || payload[10] != 0 || payload[11] != 0 || payload[12] != 0)
            throw new InvalidDataException(colourType == RgbaColourType ? "Artwork PNGs are 8-bit RGBA without interlacing." : "Maps are 8-bit greyscale PNGs without interlacing.");
        uint w = BinaryPrimitives.ReadUInt32BigEndian(payload), h = BinaryPrimitives.ReadUInt32BigEndian(payload.AsSpan(4));
        if (w is 0 or > MaximumDimension || h is 0 or > MaximumDimension)
            throw new InvalidDataException($"A {w}x{h} PNG is outside the supported size.");
        return new Extent16<ImagePixels>(checked((ushort)w), checked((ushort)h));
    }

    /// <summary>Reads an RGBA PNG, checking every chunk's CRC and the image's form.</summary>
    /// <param name="input">The stream read from its current position; the caller keeps ownership.</param>
    /// <param name="size">The image's width and height.</param>
    /// <returns>The pixels, row by row from the top.</returns>
    /// <exception cref="InvalidDataException">The data is not a well-formed 8-bit RGBA, non-interlaced PNG.</exception>
    public static RgbaPixel[] Read(Stream input, out Extent16<ImagePixels> size)
    {
        byte[] bytes = ReadRows(input, out size, PixelBytes, RgbaColourType);
        // A pixel's four channels are laid out in the order the file stores them, as Encode writes them.
        return MemoryMarshal.Cast<byte, RgbaPixel>(bytes).ToArray();
    }

    /// <summary>Reads an 8-bit greyscale PNG, a map, as <see cref="Read"/> reads a picture: one byte a pixel, row by row from the top.</summary>
    /// <exception cref="InvalidDataException">The data is not a well-formed 8-bit greyscale, non-interlaced PNG.</exception>
    public static byte[] ReadGrey(Stream input, out Extent16<ImagePixels> size) => ReadRows(input, out size, 1, GreyColourType);

    /// <summary>The bytes of a PNG of <paramref name="channels"/> bytes a pixel and the colour type given, row by row.</summary>
    private static byte[] ReadRows(Stream input, out Extent16<ImagePixels> size, int channels, byte colourType)
    {
        Ensure.NotNull(input);
        Span<byte> signature = stackalloc byte[8];
        input.ReadExactly(signature);
        if (!signature.SequenceEqual(Signature))
            throw new InvalidDataException("Not a PNG image.");
        int width = 0, height = 0;
        using var data = new MemoryStream();
        Span<byte> prefix = stackalloc byte[8];
        Span<byte> checksum = stackalloc byte[4];
        while (true)
        {
            input.ReadExactly(prefix);
            uint length = BinaryPrimitives.ReadUInt32BigEndian(prefix);
            if (length > int.MaxValue)
                throw new InvalidDataException("A PNG chunk is too long.");
            string type = Encoding.ASCII.GetString(prefix[4..]);
            var payload = new byte[length];
            input.ReadExactly(payload);
            input.ReadExactly(checksum);
            if (Crc(prefix[4..], payload) != BinaryPrimitives.ReadUInt32BigEndian(checksum))
                throw new InvalidDataException($"PNG chunk {type} fails its CRC.");
            if (type == "IHDR")
            {
                Extent16<ImagePixels> header = Header(payload, colourType);
                width = header.X;
                height = header.Y;
            }
            else if (type == "IDAT")
            {
                data.Write(payload);
            }
            else if (type == "IEND")
            {
                break;
            }
        }
        if (width == 0)
            throw new InvalidDataException("The PNG has no header.");
        size = new Extent16<ImagePixels>(checked((ushort)width), checked((ushort)height));
        int stride = width * channels;
        data.Position = 0;
        // Each row is inflated and unfiltered as it is read, so the decoded image is the only image-sized allocation.
        using var zlib = new ZLibStream(data, CompressionMode.Decompress, leaveOpen: true);
        var bytes = new byte[stride * height];
        var previous = new byte[stride];
        var current = new byte[stride];
        Span<byte> filter = stackalloc byte[1];
        for (int row = 0; row < height; row++)
        {
            zlib.ReadExactly(filter);
            zlib.ReadExactly(current);
            Unfilter(filter[0], current, previous, channels);
            current.CopyTo(bytes.AsSpan(row * stride, stride));
            byte[] filtered = previous;
            previous = current;
            current = filtered;
        }
        return bytes;
    }

    /// <summary>
    /// Reverses a row's PNG filter in place against the reconstructed row above: none, left, up, average or Paeth. A byte
    /// left of the row's first pixel, or above-left of it, is zero.
    /// </summary>
    /// <exception cref="InvalidDataException">The filter is none of the five.</exception>
    private static void Unfilter(byte filter, Span<byte> row, ReadOnlySpan<byte> above, int channels)
    {
        switch (filter)
        {
            case 0:
                return;
            case 1:
                for (int index = channels; index < row.Length; index++)
                    row[index] = unchecked((byte)(row[index] + row[index - channels]));
                return;
            case 2:
                for (int index = 0; index < row.Length; index++)
                    row[index] = unchecked((byte)(row[index] + above[index]));
                return;
            case 3:
                for (int index = 0; index < row.Length; index++)
                {
                    int left = index >= channels ? row[index - channels] : 0;
                    row[index] = unchecked((byte)(row[index] + (left + above[index]) / 2));
                }
                return;
            case 4:
                for (int index = 0; index < row.Length; index++)
                {
                    int left = index >= channels ? row[index - channels] : 0;
                    int upLeft = index >= channels ? above[index - channels] : 0;
                    row[index] = unchecked((byte)(row[index] + Paeth(left, above[index], upLeft)));
                }
                return;
            default:
                throw new InvalidDataException($"Unknown PNG filter {filter}.");
        }
    }

    /// <summary>The PNG Paeth predictor.</summary>
    private static int Paeth(int left, int up, int upLeft)
    {
        int estimate = left + up - upLeft;
        int toLeft = Math.Abs(estimate - left), toUp = Math.Abs(estimate - up), toUpLeft = Math.Abs(estimate - upLeft);
        return toLeft <= toUp && toLeft <= toUpLeft ? left : toUp <= toUpLeft ? up : upLeft;
    }

    /// <summary>Writes one chunk with its length and CRC at the start of <paramref name="destination"/>.</summary>
    /// <returns>The rest of <paramref name="destination"/>, after the chunk.</returns>
    private static Span<byte> WriteChunk(Span<byte> destination, ReadOnlySpan<byte> type, ReadOnlySpan<byte> data)
    {
        BinaryPrimitives.WriteUInt32BigEndian(destination, (uint)data.Length);
        type.CopyTo(destination[sizeof(uint)..]);
        data.CopyTo(destination[(sizeof(uint) + type.Length)..]);
        BinaryPrimitives.WriteUInt32BigEndian(destination[(sizeof(uint) + type.Length + data.Length)..], Crc(type, data));
        return destination[ChunkBytes(data.Length)..];
    }

    /// <summary>The PNG CRC-32 of a chunk's type and data.</summary>
    private static uint Crc(ReadOnlySpan<byte> type, ReadOnlySpan<byte> data)
    {
        uint crc = uint.MaxValue;
        foreach (byte value in type) crc = Step(crc, value);
        foreach (byte value in data) crc = Step(crc, value);
        return ~crc;

        static uint Step(uint crc, byte value) => CrcOfByte[unchecked((byte)(crc ^ value))] ^ (crc >> 8);
    }

    /// <summary>
    /// The CRC-32 remainder of each byte value, shifted out bit by bit through <see cref="ReflectedPolynomial"/>, so a
    /// CRC advances a whole byte at a time.
    /// </summary>
    private static readonly uint[] CrcOfByte = CrcRemainders();

    /// <summary>Computes <see cref="CrcOfByte"/>.</summary>
    private static uint[] CrcRemainders()
    {
        var remainders = new uint[byte.MaxValue + 1];
        for (int value = 0; value <= byte.MaxValue; value++)
        {
            uint crc = (uint)value;
            for (int bit = 0; bit < 8; bit++)
                crc = (crc & 1) != 0 ? (crc >> 1) ^ ReflectedPolynomial : crc >> 1;
            remainders[value] = crc;
        }
        return remainders;
    }

    /// <summary>The CRC-32 polynomial PNG uses, bit-reversed.</summary>
    private const uint ReflectedPolynomial = 0xedb88320;
}
