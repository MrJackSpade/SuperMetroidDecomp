using System.Runtime.InteropServices;

namespace SuperMetroid.RebirthDiagnostic;

/// <summary>
/// The C library's calls the Linux recording makes (#5893), bound into the executable as it is compiled ahead of time
/// (the project's DirectPInvoke of libc). Each that fails sets errno, which <see cref="Fail"/> turns into a failure.
/// </summary>
internal static unsafe partial class Native
{
    /// <summary>The system call <c>perf_event_open</c>, by its number on the machine.</summary>
    public static nint PerfEventOpen => RuntimeInformation.ProcessArchitecture switch
    {
        Architecture.X64 => 298,
        Architecture.Arm64 => 241,
        var other => throw new PlatformNotSupportedException($"The Linux recording knows perf_event_open's number on x86-64 and ARM64, not on {other}."),
    };

    /// <summary>Closes the file of a perf event as the helper starts another program; never needed, but asked by perf as every caller does.</summary>
    public const nuint PerfFlagCloseOnExec = 8;

    /// <summary>The perf event ioctls: start and stop counting, and the event's id.</summary>
    public const nuint PerfIocEnable = 0x2400, PerfIocDisable = 0x2401, PerfIocId = 0x80082407;

    /// <summary>mmap's protection and sharing of a perf event's ring buffer.</summary>
    public const int ProtRead = 1, ProtWrite = 2, MapShared = 1;

    /// <summary>sysconf's name for the size of a page.</summary>
    private const int PageSizeName = 30;

    /// <summary>A system call by its number, with up to five arguments.</summary>
    [LibraryImport("libc", EntryPoint = "syscall", SetLastError = true)]
    public static partial nint SystemCall(nint number, nint first, nint second, nint third, nint fourth, nint fifth);

    /// <summary>An ioctl on a file, with one argument.</summary>
    [LibraryImport("libc", EntryPoint = "ioctl", SetLastError = true)]
    public static partial int Ioctl(int file, nuint request, nint argument);

    /// <summary>Maps a file into memory.</summary>
    [LibraryImport("libc", EntryPoint = "mmap", SetLastError = true)]
    public static partial nint Map(nint address, nuint length, int protection, int flags, int file, nint offset);

    /// <summary>Unmaps what <see cref="Map"/> mapped.</summary>
    [LibraryImport("libc", EntryPoint = "munmap", SetLastError = true)]
    public static partial int Unmap(nint address, nuint length);

    /// <summary>Closes a file.</summary>
    [LibraryImport("libc", EntryPoint = "close", SetLastError = true)]
    public static partial int Close(int file);

    /// <summary>Gives a file to a user and a group.</summary>
    [LibraryImport("libc", EntryPoint = "chown", SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    public static partial int ChangeOwner(string path, uint user, uint group);

    /// <summary>A user's entry of the password database, or none.</summary>
    [LibraryImport("libc", EntryPoint = "getpwuid", SetLastError = true)]
    private static partial nint PasswordEntry(uint user);

    /// <summary>A setting of the system.</summary>
    [LibraryImport("libc", EntryPoint = "sysconf")]
    private static partial long SystemSetting(int name);

    /// <summary>The size of a page of memory.</summary>
    public static int PageSize => checked((int)SystemSetting(PageSizeName));

    /// <summary>The group of <paramref name="user"/>, from the password database.</summary>
    /// <param name="user">The user, by number.</param>
    /// <returns>Their own group's number.</returns>
    /// <exception cref="InvalidOperationException">The database has no such user.</exception>
    public static uint GroupOf(uint user)
    {
        nint entry = PasswordEntry(user);
        if (entry == 0)
            throw new InvalidOperationException($"The system knows no user {user}.");
        // struct passwd: pw_name, pw_passwd (pointers), then pw_uid and pw_gid.
        return *(uint*)(entry + (2 * sizeof(nint)) + sizeof(uint));
    }

    /// <summary>A failure of <paramref name="call"/>, with the error the C library set.</summary>
    /// <param name="call">What was called, and on what.</param>
    /// <returns>The failure, to be thrown.</returns>
    public static InvalidOperationException Fail(string call)
    {
        int error = Marshal.GetLastPInvokeError();
        return new InvalidOperationException($"{call} failed: {Marshal.GetPInvokeErrorMessage(error)} (errno {error}).");
    }
}
