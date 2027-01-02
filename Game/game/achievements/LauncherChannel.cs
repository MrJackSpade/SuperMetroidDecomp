using System.Buffers;
using System.IO.Pipes;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading;

namespace Game.Achievements;

/// <summary>
/// The line to RecompLauncher's achievements (#5971): what the game tells it is sent as one line of JSON each over the channel
/// the launcher names as it starts the game, in the form RecompAchievements' <c>docs/SPEC.md</c> gives
/// (https://github.com/elripalda/RecompAchievements). Rebirth sends only what an events list needs: <c>hello</c>, the events
/// it fires, that a save was loaded, and that the session's unlocks no longer count as Ranked. There is one computer and one
/// launcher, so one channel is held for the whole program (<see cref="Program"/>). A game the launcher did not start has no
/// channel, and what it is told goes nowhere.
/// </summary>
/// <remarks>
/// <para>
/// The channel works on threads of its own, so play never waits on the launcher. Every line waits, oldest first, until the
/// launcher has it. When the channel breaks, or is not there yet, it is looked for again every two seconds, as the SDK does,
/// and each new channel begins with <c>hello</c>, so the launcher knows the game again; a line cut off as the channel broke
/// goes again whole. The launcher keeps an unlock once, so a line that arrives twice does no harm.
/// </para>
/// <para>
/// Rebirth has no memory rules, and draws no toast of its own, so what the launcher sends (the list of rules, that it shows the
/// toasts) is read only to know the channel is open, and set aside.
/// </para>
/// <para>
/// Where the channel is: on Windows a named pipe, elsewhere a Unix socket's path, and on Android <c>tcp:PORT:KEY</c>, a port on
/// this device and a key made for this start, which is sent as the first line.
/// </para>
/// </remarks>
internal sealed class LauncherChannel
{
    /// <summary>The program's channel, the one the game's achievements are sent over.</summary>
    public static LauncherChannel Program { get; } = new();

    /// <summary>How long to wait before looking for the launcher again, as the SDK waits (its <c>RL_RETRY_MS</c>).</summary>
    private const int LookAgainMilliseconds = 2000;

    /// <summary>The version of the channel's messages this game writes, the SDK's <c>RL_ACH_SDK_VERSION</c>.</summary>
    private const int MessagesVersion = 1;

    /// <summary>Guards what the game's thread and the channel's threads share.</summary>
    private readonly object Gate = new();

    /// <summary>The lines not yet taken by the launcher, oldest first, each ending in its newline.</summary>
    private readonly LinkedList<byte[]> Waiting = [];

    /// <summary>The game's own version, told in each <c>hello</c>.</summary>
    private string _version = "";

    /// <summary>Whether <see cref="Start"/> found a channel to send to.</summary>
    private bool _started;

    /// <summary>Whether the channel now open has ended, as its reader found; its writer then looks for another.</summary>
    private bool _ended;

    /// <summary>The updates of play counted so far, which each line that says when it happened carries as its frame.</summary>
    private long _frame;

    /// <summary>What went wrong on one of the channel's threads that is no breaking of the channel, to be thrown on the game's.</summary>
    private Exception? _failure;

    /// <summary>
    /// Begins sending to the channel <paramref name="address"/> names, once for the whole program: a second call changes nothing.
    /// With no address, as when the launcher did not start the game, there is nothing to send to and nothing begins.
    /// </summary>
    /// <param name="address">Where the launcher listens (its <c>RL_SESSION</c>), or null.</param>
    /// <param name="version">The game's version, told in each <c>hello</c>.</param>
    public void Start(string? address, string version)
    {
        ArgumentNullException.ThrowIfNull(version);
        lock (Gate)
        {
            if (_started || string.IsNullOrEmpty(address))
                return;
            (_started, _version) = (true, version);
        }

        new Thread(() => Guarded(() => Keep(address))) { IsBackground = true, Name = "RecompLauncher achievements" }.Start();
    }

    /// <summary>Whether there is a launcher to send to.</summary>
    public bool IsStarted
    {
        get
        {
            lock (Gate)
                return _started;
        }
    }

    /// <summary>
    /// Counts one more update of play, for the frames lines carry; and throws here, on the game's thread, what went wrong on
    /// the channel's, so that nothing of it is lost.
    /// </summary>
    /// <exception cref="InvalidOperationException">One of the channel's threads failed.</exception>
    public void CountUpdate()
    {
        lock (Gate)
        {
            if (_failure is { } failure)
                throw new InvalidOperationException("The channel to RecompLauncher failed.", failure);
            _frame++;
        }
    }

    /// <summary>Tells the launcher the game fired <paramref name="name"/>, which its list turns into an achievement.</summary>
    /// <param name="name">The event's name on the list.</param>
    /// <param name="earlier">Whether the player already had it, as a save just loaded holds: kept, and never Ranked.</param>
    public void Event(string name, bool earlier)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        Send(writer =>
        {
            writer.WriteString("t", "event");
            writer.WriteString("name", name);
            if (earlier)
                writer.WriteBoolean("earlier", true);
            writer.WriteNumber("frame", Frame);
        });
    }

    /// <summary>Tells the launcher a save was loaded: unlocks in a burst right after it do not count as Ranked.</summary>
    public void SaveLoaded() => Send(writer =>
    {
        writer.WriteString("t", "save_loaded");
        writer.WriteNumber("frame", Frame);
    });

    /// <summary>Tells the launcher that no unlock from now on in this run of the game counts as Ranked.</summary>
    /// <param name="reason">A short word for why, as <c>cheats</c>.</param>
    public void Casual(string reason)
    {
        ArgumentException.ThrowIfNullOrEmpty(reason);
        Send(writer =>
        {
            writer.WriteString("t", "casual");
            writer.WriteString("reason", reason);
        });
    }

    /// <summary>The updates of play counted so far.</summary>
    private long Frame
    {
        get
        {
            lock (Gate)
                return _frame;
        }
    }

    /// <summary>Puts one line at the back of those waiting, when there is a launcher, and wakes the writer.</summary>
    /// <param name="write">Writes the line's fields.</param>
    private void Send(Action<Utf8JsonWriter> write)
    {
        byte[] line = LineOf(write);
        lock (Gate)
        {
            if (!_started)
                return;
            Waiting.AddLast(line);
            Monitor.PulseAll(Gate);
        }
    }

    /// <summary>One JSON object, its fields written by <paramref name="write"/>, and the newline that ends it.</summary>
    /// <param name="write">Writes the object's fields.</param>
    /// <returns>The line's bytes.</returns>
    private static byte[] LineOf(Action<Utf8JsonWriter> write)
    {
        var buffer = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();
            write(writer);
            writer.WriteEndObject();
        }

        buffer.Write("\n"u8);
        return buffer.WrittenSpan.ToArray();
    }

    /// <summary>The <c>hello</c> each channel begins with: an events list's game, with no memory to read.</summary>
    /// <returns>The line's bytes.</returns>
    private byte[] Hello()
    {
        string version;
        lock (Gate)
            version = _version;
        return LineOf(writer =>
        {
            writer.WriteString("t", "hello");
            writer.WriteNumber("sdk", MessagesVersion);
            writer.WriteString("console", "");
            writer.WriteBoolean("memory", false);
            if (version.Length > 0)
                writer.WriteString("version", version);
        });
    }

    /// <summary>
    /// Keeps a channel to the launcher for as long as the program runs: opens one, sends <c>hello</c> and then the lines waiting,
    /// each taken off only once it is all sent, and opens another when it breaks.
    /// </summary>
    /// <param name="address">Where the launcher listens.</param>
    private void Keep(string address)
    {
        while (true)
        {
            Stream channel = Open(address);
            lock (Gate)
                _ended = false;
            var reader = new Thread(() => Guarded(() => Read(channel))) { IsBackground = true, Name = "RecompLauncher achievements reader" };
            reader.Start();
            if (Sends(channel, Hello()))
                SendWaiting(channel);

            // Closing the channel ends the reader's read, if it still waits on one, before another channel is opened.
            channel.Dispose();
            reader.Join();
        }
    }

    /// <summary>Sends the lines waiting, oldest first, until the channel ends.</summary>
    /// <param name="channel">The open channel.</param>
    private void SendWaiting(Stream channel)
    {
        while (true)
        {
            byte[] line;
            lock (Gate)
            {
                while (Waiting.Count == 0 && !_ended)
                    Monitor.Wait(Gate);
                if (_ended)
                    return;
                line = Waiting.First!.Value;
            }

            if (!Sends(channel, line))
                return;
            lock (Gate)
                Waiting.RemoveFirst();
        }
    }

    /// <summary>Sends one whole line.</summary>
    /// <param name="channel">The open channel.</param>
    /// <param name="line">The line's bytes.</param>
    /// <returns>Whether it was all sent; false when the channel broke as it was written.</returns>
    private static bool Sends(Stream channel, byte[] line)
    {
        try
        {
            channel.Write(line);
            channel.Flush();
            return true;
        }
        catch (IOException)
        {
            return false;
        }
        catch (ObjectDisposedException)
        {
            return false;
        }
    }

    /// <summary>
    /// Reads what the launcher sends until the channel ends, and then says it has, so the writer opens another. What is read is
    /// set aside (see the remarks on the class).
    /// </summary>
    /// <param name="channel">The open channel.</param>
    private void Read(Stream channel)
    {
        byte[] chunk = new byte[8192];
        try
        {
            while (channel.Read(chunk) > 0)
            {
            }
        }
        catch (IOException)
        {
        }
        catch (ObjectDisposedException)
        {
        }

        lock (Gate)
        {
            _ended = true;
            Monitor.PulseAll(Gate);
        }
    }

    /// <summary>Opens the channel <paramref name="address"/> names, looking again every two seconds until the launcher is there.</summary>
    /// <param name="address">Where the launcher listens.</param>
    /// <returns>The open channel.</returns>
    private static Stream Open(string address)
    {
        while (true)
        {
            if (Opened(address) is { } channel)
                return channel;
            Thread.Sleep(LookAgainMilliseconds);
        }
    }

    /// <summary>Opens the channel once.</summary>
    /// <param name="address">Where the launcher listens.</param>
    /// <returns>The open channel, or null when the launcher is not there to open it.</returns>
    private static Stream? Opened(string address)
    {
        if (address.StartsWith("tcp:", StringComparison.Ordinal))
            return OpenedPort(address["tcp:".Length..]);
        if (OperatingSystem.IsWindows())
            return OpenedPipe(address);
        return OpenedSocket(address);
    }

    /// <summary>Opens Windows's named pipe, waiting for as long as it takes it to be there and free.</summary>
    /// <param name="address">The pipe's name, with or without <c>\\.\pipe\</c> before it.</param>
    /// <returns>The open pipe, or null when it could not be opened.</returns>
    private static Stream? OpenedPipe(string address)
    {
        const string Pipes = @"\\.\pipe\";
        string name = address.StartsWith(Pipes, StringComparison.OrdinalIgnoreCase) ? address[Pipes.Length..] : address;
        // Asynchronous underneath, so that closing the pipe ends a read another thread waits on.
        var pipe = new NamedPipeClientStream(".", name, PipeDirection.InOut, PipeOptions.Asynchronous);
        try
        {
            pipe.Connect();
            return pipe;
        }
        catch (IOException)
        {
            pipe.Dispose();
            return null;
        }
    }

    /// <summary>Opens the Unix socket at the path <paramref name="address"/> gives.</summary>
    /// <param name="address">The socket's path.</param>
    /// <returns>The open socket, or null when nothing listens there.</returns>
    private static Stream? OpenedSocket(string address)
    {
        var socket = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
        try
        {
            socket.Connect(new UnixDomainSocketEndPoint(address));
            return new NetworkStream(socket, ownsSocket: true);
        }
        catch (SocketException)
        {
            socket.Dispose();
            return null;
        }
    }

    /// <summary>Opens Android's channel, a port on this device, and sends its key as the first line.</summary>
    /// <param name="portAndKey">What follows <c>tcp:</c>: the port, a colon, and the key.</param>
    /// <returns>The open channel, or null when nothing listens on the port.</returns>
    /// <exception cref="FormatException">The launcher's address is not a port and a key.</exception>
    private static Stream? OpenedPort(string portAndKey)
    {
        int colon = portAndKey.IndexOf(':', StringComparison.Ordinal);
        if (colon <= 0 || !int.TryParse(portAndKey.AsSpan(0, colon), out int port) || port is <= 0 or > 65535
            || portAndKey.Length == colon + 1)
            throw new FormatException($"RecompLauncher's channel 'tcp:{portAndKey}' is not a port and a key.");
        var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        try
        {
            socket.Connect(new IPEndPoint(IPAddress.Loopback, port));
        }
        catch (SocketException)
        {
            socket.Dispose();
            return null;
        }

        var channel = new NetworkStream(socket, ownsSocket: true);
        if (Sends(channel, System.Text.Encoding.UTF8.GetBytes(portAndKey[(colon + 1)..] + "\n")))
            return channel;
        channel.Dispose();
        return null;
    }

    /// <summary>
    /// Runs one of the channel's threads, keeping whatever it throws, which is no breaking of the channel, to be thrown on the
    /// game's thread (<see cref="CountUpdate"/>), since nothing may leave a thread of its own unheard.
    /// </summary>
    /// <param name="work">The thread's work.</param>
    private void Guarded(Action work)
    {
        try
        {
            work();
        }
        catch (Exception exception)
        {
            lock (Gate)
                _failure ??= exception;
        }
    }
}
