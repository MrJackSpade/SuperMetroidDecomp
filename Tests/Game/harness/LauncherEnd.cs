using System.IO.Pipes;
using System.Net.Sockets;

namespace Game.Tests;

/// <summary>
/// The launcher's end of the game's channel to RecompLauncher (<see cref="Game.Achievements.LauncherChannel"/>), served by a check
/// in the launcher's place as the launcher serves it on the machine: a named pipe on Windows, a Unix socket elsewhere. Each
/// channel the game opens to it is taken in turn (<see cref="Take"/>).
/// </summary>
internal sealed class LauncherEnd : IDisposable
{
    /// <summary>The pipe's name, or the socket's file name; short, as a Unix socket's path may be no longer than 108 characters and the checks' temporary folder is long.</summary>
    private readonly string _name = $"rebirth-launcher-{Guid.NewGuid().ToString("N")[..8]}";

    /// <summary>The socket listened on; null on Windows, where each channel is a pipe of its own.</summary>
    private readonly Socket? _listener;

    /// <summary>Serves the launcher's end, listening at once where the platform's launcher listens on a socket.</summary>
    public LauncherEnd()
    {
        if (OperatingSystem.IsWindows())
        {
            Address = $@"\\.\pipe\{_name}";
            return;
        }

        Address = Path.Combine(Path.GetTempPath(), _name);
        _listener = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
        try
        {
            _listener.Bind(new UnixDomainSocketEndPoint(Address));
            _listener.Listen(1);
        }
        catch
        {
            _listener.Dispose();
            throw;
        }
    }

    /// <summary>Where the game is told the launcher listens: the pipe's full name, or the socket's path.</summary>
    public string Address { get; }

    /// <summary>Waits for the game's next channel to come, and gives it.</summary>
    public Stream Take()
    {
        if (_listener is not null)
            return new NetworkStream(_listener.Accept(), ownsSocket: true);
        var pipe = new NamedPipeServerStream(_name, PipeDirection.InOut, 1, PipeTransmissionMode.Byte);
        try
        {
            pipe.WaitForConnection();
            return pipe;
        }
        catch
        {
            pipe.Dispose();
            throw;
        }
    }

    /// <summary>Stops listening, and takes the socket's file away.</summary>
    public void Dispose()
    {
        if (_listener is null)
            return;
        _listener.Dispose();
        File.Delete(Address);
    }
}
