using System;

namespace OggVorbisEncoder;

/// <summary>A place in some memory, kept with the memory: how the lines whose noise may be made up for are listed.</summary>
/// <typeparam name="T">What the memory holds.</typeparam>
public class OffsetMemory<T>
{
    /// <summary>The whole memory, not only what follows the place.</summary>
    private readonly Memory<T> _memory;

    /// <summary>A place in some memory.</summary>
    /// <param name="memory">The memory the place is in, which is kept and not copied.</param>
    /// <param name="offset">The place in it, from 0.</param>
    public OffsetMemory(in Memory<T> memory, int offset)
    {
        _memory = memory;
        Offset = offset;
    }

    /// <summary>The place, from 0.</summary>
    public int Offset { get; }

    /// <summary>What the memory holds at the place now.</summary>
    public T Value => _memory.Span[Offset];
}
