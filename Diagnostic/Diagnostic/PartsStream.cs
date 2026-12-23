namespace SuperMetroid.RebirthDiagnostic;

/// <summary>
/// A stream written into files of at most <see cref="PartSize"/> bytes each, one after another, named as
/// <c>name.001</c>, <c>name.002</c> and on: the parts of the diagnostic's report, each small enough to send where a
/// file may be no larger than 10 MB. Joined end to end in order, the parts are what was written.
/// </summary>
/// <param name="folder">The folder the parts are written into, in which none of them may be yet.</param>
/// <param name="name">The parts' name, before each one's number.</param>
internal sealed class PartsStream(string folder, string name) : Stream
{
    /// <summary>The most bytes a part holds.</summary>
    public const int PartSize = 9_500_000;

    /// <summary>The part being written; null before the first byte.</summary>
    private FileStream? _part;

    /// <summary>How many bytes it holds.</summary>
    private int _inPart;

    /// <summary>The parts written, in order.</summary>
    public List<string> Parts { get; } = [];

    /// <summary>Writes some bytes after those before, going on into the next part wherever one is full.</summary>
    /// <param name="buffer">The bytes they are among.</param>
    /// <param name="offset">Where in it they begin.</param>
    /// <param name="count">How many they are.</param>
    public override void Write(byte[] buffer, int offset, int count) => Write(buffer.AsSpan(offset, count));

    /// <summary>Writes some bytes after those before, going on into the next part wherever one is full.</summary>
    /// <param name="buffer">The bytes, all of which are written.</param>
    public override void Write(ReadOnlySpan<byte> buffer)
    {
        while (buffer.Length > 0)
        {
            if (_part is null || _inPart == PartSize)
                NextPart();
            int taken = Math.Min(buffer.Length, PartSize - _inPart);
            _part!.Write(buffer[..taken]);
            _inPart += taken;
            buffer = buffer[taken..];
        }
    }

    /// <summary>Closes the part being written, if there is one, and begins the next.</summary>
    /// <exception cref="IOException">A file of its name is there already.</exception>
    private void NextPart()
    {
        _part?.Dispose();
        string path = Path.Combine(folder, $"{name}.{Parts.Count + 1:D3}");
        _part = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
        Parts.Add(path);
        _inPart = 0;
    }

    /// <summary>Has what is written of the present part put in its file; those before it are closed.</summary>
    public override void Flush() => _part?.Flush();

    /// <summary>Closes the present part.</summary>
    /// <param name="disposing">Whether this is disposed of, and not merely collected, when the file closes itself.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _part?.Dispose();
        base.Dispose(disposing);
    }

    /// <summary>False: the parts are only written.</summary>
    public override bool CanRead => false;

    /// <summary>False: they are written from end to end.</summary>
    public override bool CanSeek => false;

    /// <summary>True, always.</summary>
    public override bool CanWrite => true;

    /// <summary>Not told: it throws.</summary>
    /// <exception cref="NotSupportedException">Always.</exception>
    public override long Length => throw new NotSupportedException();

    /// <summary>Neither told nor set: it throws.</summary>
    /// <exception cref="NotSupportedException">Always.</exception>
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

    /// <summary>Not done: it throws.</summary>
    /// <param name="buffer">Left as it is, since nothing is read into it.</param>
    /// <param name="offset">Not looked at.</param>
    /// <param name="count">Not looked at: not even reading 0 bytes is allowed.</param>
    /// <exception cref="NotSupportedException">Always.</exception>
    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    /// <summary>Not done: it throws.</summary>
    /// <param name="offset">Not looked at: the stream is written straight on, and has no place to go back to.</param>
    /// <param name="origin">Not looked at either.</param>
    /// <exception cref="NotSupportedException">Always.</exception>
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    /// <summary>Not done: it throws.</summary>
    /// <param name="value">Not looked at: the stream is as long as what is written to it.</param>
    /// <exception cref="NotSupportedException">Always.</exception>
    public override void SetLength(long value) => throw new NotSupportedException();
}
