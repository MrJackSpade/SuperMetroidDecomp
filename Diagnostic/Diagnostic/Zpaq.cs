using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SuperMetroid.RebirthDiagnostic;

/// <summary>
/// ZPAQ compression through libzpaq, linked into the program (<c>Diagnostic/Zpaq</c>, #4907): method 5, the strongest of
/// ZPAQ's own methods, which compressed the diagnostic's CPU recordings about a fifth smaller than LZMA at its most. A
/// block compressed alone is a ZPAQ stream block: blocks written one after another are one ZPAQ stream, which
/// <c>zpaq x</c> extracts, the file named in the first going on through the blocks after it that name none.
/// </summary>
internal static unsafe partial class Zpaq
{
    /// <summary>The method, as libzpaq names it: method 5 in blocks of up to 64 MiB.</summary>
    private const string Method = "56";

    /// <summary>The most bytes a block of <see cref="Method"/> holds.</summary>
    public const int BlockSize = (64 << 20) - 4096;

    /// <summary>
    /// Compresses <paramref name="block"/>, of at most <see cref="BlockSize"/> bytes, into one ZPAQ block naming the file
    /// <paramref name="file"/>, or none for a block that goes on with the file of the block before it; tells
    /// <paramref name="taken"/> how many of its bytes the compressor has taken, as it goes.
    /// </summary>
    /// <exception cref="InvalidOperationException">libzpaq failed.</exception>
    /// <param name="block">The bytes compressed.</param>
    /// <param name="file">The name the bytes are extracted under; null to go on with the block before's.</param>
    /// <param name="taken">Told how many bytes have been taken, all of them counted each time, on this thread.</param>
    /// <exception cref="ArgumentOutOfRangeException">The block is larger than one may be.</exception>
    public static byte[] CompressBlock(ReadOnlySpan<byte> block, string? file, Action<long> taken)
    {
        if (block.Length > BlockSize)
            throw new ArgumentOutOfRangeException(nameof(block), $"A block holds at most {BlockSize} bytes, not {block.Length}.");
        var state = new Block(taken);
        GCHandle handle = GCHandle.Alloc(state);
        try
        {
            byte* error = stackalloc byte[1024];
            int failed;
            fixed (byte* input = block)
                failed = ZpaqCompressBlock(input, block.Length, Method, file, &Written, &Taken, GCHandle.ToIntPtr(handle), error, 1024);
            if (state.Failure is { } failure)
                throw new InvalidOperationException("Handing on what ZPAQ compressed failed.", failure);
            if (failed != 0)
                throw new InvalidOperationException($"ZPAQ failed: {Marshal.PtrToStringUTF8((nint)error)}");
            return state.Output.ToArray();
        }
        finally
        {
            handle.Free();
        }
    }

    /// <summary>What a block's compression has written, and a failure in a callback, which may not throw into libzpaq.</summary>
    /// <param name="taken">Told how many of the block's bytes have been taken.</param>
    private sealed class Block(Action<long> taken)
    {
        /// <summary>The compressed block so far.</summary>
        public MemoryStream Output { get; } = new();

        /// <summary>Told how many of the block's bytes the compressor has taken.</summary>
        public Action<long> Taken { get; } = taken;

        /// <summary>The first failure in a callback, thrown once libzpaq has returned; null for none.</summary>
        public Exception? Failure { get; set; }
    }

    /// <summary>Called by libzpaq with what it has compressed.</summary>
    /// <param name="data">The compressed bytes, libzpaq's own, good for the length of the call.</param>
    /// <param name="length">How many they are.</param>
    /// <param name="context">The handle of the <see cref="Block"/> being compressed.</param>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void Written(byte* data, int length, nint context)
    {
        var block = (Block)GCHandle.FromIntPtr(context).Target!;
        try
        {
            block.Output.Write(new ReadOnlySpan<byte>(data, length));
        }
        catch (Exception exception)
        {
            // The callback's boundary: kept, and thrown once libzpaq has returned.
            block.Failure ??= exception;
        }
    }

    /// <summary>Called by libzpaq as it reads what it is to compress.</summary>
    /// <param name="taken">How many of the block's bytes it has taken so far.</param>
    /// <param name="context">The handle of the <see cref="Block"/> being compressed.</param>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void Taken(long taken, nint context)
    {
        var block = (Block)GCHandle.FromIntPtr(context).Target!;
        try
        {
            block.Taken(taken);
        }
        catch (Exception exception)
        {
            // The callback's boundary: kept, and thrown once libzpaq has returned.
            block.Failure ??= exception;
        }
    }

    /// <summary>The program's own C++ beside libzpaq, which compresses one block with it.</summary>
    /// <param name="input">The bytes compressed.</param>
    /// <param name="length">How many they are.</param>
    /// <param name="method">How, as libzpaq names it (<see cref="Method"/>).</param>
    /// <param name="file">The name the bytes are extracted under; null for none.</param>
    /// <param name="write">Called with what is compressed (<see cref="Written"/>).</param>
    /// <param name="taken">Called as the bytes are taken (<see cref="Taken"/>).</param>
    /// <param name="context">What both are handed last.</param>
    /// <param name="error">Where what went wrong is written, in UTF-8, ended by a zero.</param>
    /// <param name="errorSize">How many bytes there is room for there.</param>
    /// <returns>0 when compressed, and any other number for a failure.</returns>
    [LibraryImport("zpaq", StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial int ZpaqCompressBlock(
        byte* input, int length, string method, string? file,
        delegate* unmanaged[Cdecl]<byte*, int, nint, void> write,
        delegate* unmanaged[Cdecl]<long, nint, void> taken,
        nint context, byte* error, int errorSize);
}
