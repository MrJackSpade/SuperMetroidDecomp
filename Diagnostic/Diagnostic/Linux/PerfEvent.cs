using System.Runtime.InteropServices;

namespace SuperMetroid.RebirthDiagnostic;

/// <summary>
/// The kernel's description of a perf event, <c>struct perf_event_attr</c> as of its seventh size (128 bytes), which
/// <c>perf_event_open</c> is given and <c>perf.data</c> keeps. Fields past the ones set here are left as nothing.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal struct PerfEventAttr
{
    /// <summary>The size this struct has, which the kernel and perf read its fields by.</summary>
    public const int Size = 128;

    public uint Type;
    public uint AttrSize;
    public ulong Config;
    public ulong SamplePeriod;
    public ulong SampleType;
    public ulong ReadFormat;
    public ulong Flags;
    public uint WakeupEvents;
    public uint BreakpointType;
    public ulong Config1;
    public ulong Config2;
    public ulong BranchSampleType;
    public ulong SampleRegistersUser;
    public uint SampleStackUser;
    public int ClockId;
    public ulong SampleRegistersInterrupt;
    public uint AuxWatermark;
    public ushort SampleMaxStack;
    public ushort Reserved2;
    public uint AuxSampleSize;
    public uint Reserved3;
    public ulong SigData;
}

/// <summary>
/// The event the Linux recording opens on every CPU (#5893), the counterpart of Windows' profile (CpuRecording): the CPU
/// clock sampled every 10 ms with each sample's call stack, kernel and user, and with it every thread switch and the
/// records of processes, threads and modules that name the code sampled. Its times are the system's monotonic clock, the
/// one the game times its frames by. The records it gives, and the parts of them the recording reads, are named here too.
/// </summary>
internal static class PerfEvent
{
    /// <summary>How often the CPU is sampled: every 10 ms of the CPU clock, in nanoseconds, as Windows' recorder samples.</summary>
    public const ulong SamplePeriod = 10_000_000;

    /// <summary>The software event type and its CPU clock.</summary>
    private const uint SoftwareType = 1, CpuClock = 0;

    /// <summary>What each sample holds, a bit each: its id first, then the address, thread, time, CPU, period and call stack.</summary>
    private const ulong SampleIp = 1UL << 0, SampleTid = 1UL << 1, SampleTime = 1UL << 2, SampleCallchain = 1UL << 5,
        SampleCpu = 1UL << 7, SamplePeriodBit = 1UL << 8, SampleIdentifier = 1UL << 16;

    /// <summary>What reading the event gives: its id, which the ioctl gives too.</summary>
    private const ulong ReadId = 1UL << 2;

    /// <summary>The event's flags, a bit each.</summary>
    private const ulong Disabled = 1UL << 0, Mmap = 1UL << 8, Comm = 1UL << 9, Task = 1UL << 13, SampleIdAll = 1UL << 18,
        Mmap2 = 1UL << 23, CommExec = 1UL << 24, UseClockId = 1UL << 25, ContextSwitch = 1UL << 26, BuildId = 1UL << 34;

    /// <summary>The system's monotonic clock.</summary>
    private const int MonotonicClock = 1;

    /// <summary>The event's name in perf's words, which perf.data's description of it gives.</summary>
    public const string Name = "cpu-clock";

    /// <summary>The event: disabled until the recording begins, then enabled on every CPU at once.</summary>
    public static PerfEventAttr Attr => new()
    {
        Type = SoftwareType,
        AttrSize = PerfEventAttr.Size,
        Config = CpuClock,
        SamplePeriod = SamplePeriod,
        SampleType = SampleIdentifier | SampleIp | SampleTid | SampleTime | SampleCpu | SamplePeriodBit | SampleCallchain,
        ReadFormat = ReadId,
        Flags = Disabled | Mmap | Comm | Task | SampleIdAll | Mmap2 | CommExec | UseClockId | ContextSwitch | BuildId,
        ClockId = MonotonicClock,
    };

    /// <summary>
    /// The size of the fields every record but a sample ends with (sample_id_all), by the sample's own fields among them:
    /// the process and thread, the time, the CPU, and the id.
    /// </summary>
    public const int SampleIdSize = 32;

    /// <summary>The kinds of record the recording reads or writes itself.</summary>
    public const uint RecordMmap = 1, RecordComm = 3, RecordMmap2 = 10, RecordSwitchCpuWide = 15, RecordFinishedRound = 68;

    /// <summary>A record's header: its kind, its <c>misc</c> bits and its whole size, in eight bytes.</summary>
    public const int HeaderSize = 8;

    /// <summary>The misc bits that say a record is the kernel's, and that an MMAP2 record holds a build id.</summary>
    public const ushort MiscKernel = 1, MiscMmapBuildId = 1 << 14;

    /// <summary>
    /// Where a CPU-wide thread switch record holds the process switched to or from, and where its trailing sample fields
    /// hold the process on the CPU: the two processes it is between.
    /// </summary>
    public const int SwitchOtherProcess = 8, SwitchOwnProcess = 16;
}
