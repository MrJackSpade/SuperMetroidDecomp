using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace SuperMetroid.RebirthDiagnostic;

/// <summary>
/// Cuts a CPU recording down to the game's own thread switches (#4907): Windows' trace relogger reads the recording and
/// writes every event again but the thread switches in which no thread of the game's process goes off or on the CPU.
/// The game's threads are known from the recording's own thread events, which say each thread's process as it starts
/// (or as the recording begins) and when it ends.
/// </summary>
internal static partial class GameSwitchesFilter
{
    /// <summary>Copies <paramref name="recording"/> into <paramref name="filtered"/> but for every thread switch no thread of process <paramref name="game"/> takes part in.</summary>
    /// <exception cref="COMException">The relogger failed.</exception>
    /// <param name="recording">The path of the recording read, left as it is.</param>
    /// <param name="filtered">The path of the one written.</param>
    /// <param name="game">The game's process, by the number Windows gave it.</param>
    /// <exception cref="InvalidOperationException">An event could not be read or passed on.</exception>
    public static void Filter(string recording, string filtered, int game)
    {
        Check(CoInitializeEx(0, MultiThreaded), "CoInitializeEx", allowFalse: true);
        Guid relogger = TraceReloggerClass, reloggerInterface = TraceReloggerInterface;
        Check(CoCreateInstance(relogger, 0, InProcessServer, reloggerInterface, out nint instance), "CoCreateInstance(TraceRelogger)");
        var wrappers = new StrategyBasedComWrappers();
        var traces = (ITraceRelogger)wrappers.GetOrCreateObjectForComInstance(instance, CreateObjectFlags.None);
        Marshal.Release(instance);

        var callback = new KeepGameSwitches((uint)game);
        traces.AddLogfileTraceStream(recording, 0, out _);
        traces.SetOutputFilename(filtered);
        // Written whole: the relogger otherwise compresses its buffers itself, which left ZPAQ almost nothing to take.
        traces.SetCompressionMode(false);
        traces.RegisterCallback(callback);
        try
        {
            traces.ProcessTrace();
        }
        catch (COMException failed) when (callback.Failure is { } failure)
        {
            throw new InvalidOperationException("Cutting the recording down to the game's thread switches failed.", new AggregateException(failure, failed));
        }

        if (callback.Failure is { } unreported)
            throw new InvalidOperationException("Cutting the recording down to the game's thread switches failed.", unreported);
    }

    /// <summary>The kernel's class of thread events, and the types of them read here.</summary>
    private static readonly Guid ThreadEvents = new("3d6fa8d1-fe05-11d0-9dda-00c04fd7ba7c");

    /// <summary>
    /// The types of thread event read: a thread starting and ending, one there already as the recording begins and one there
    /// still as it ends, and the CPU going from one thread to another.
    /// </summary>
    private const byte ThreadStart = 1, ThreadEnd = 2, ThreadRundownStart = 3, ThreadRundownEnd = 4, ContextSwitch = 36;

    /// <summary>Passes every event on to the relogger's output but the thread switches the game takes no part in.</summary>
    /// <param name="game">The game's process, by the number Windows gave it.</param>
    [GeneratedComClass]
    private sealed unsafe partial class KeepGameSwitches(uint game) : ITraceEventCallback
    {
        /// <summary>The game's threads now.</summary>
        private readonly HashSet<uint> _gameThreads = [];

        /// <summary>A failure within a callback, which the relogger hears only as a failing code.</summary>
        public Exception? Failure { get; private set; }

        /// <summary>Does nothing: the relogger writes the recording's header itself.</summary>
        /// <param name="headerEvent">The recording's header, unread.</param>
        /// <param name="relogger">The relogger, unasked.</param>
        public void OnBeginProcessTrace(ITraceEvent headerEvent, ITraceRelogger relogger)
        {
        }

        /// <summary>Does nothing: every event has been passed on as it came.</summary>
        /// <param name="relogger">The relogger, unasked.</param>
        public void OnFinalizeProcessTrace(ITraceRelogger relogger)
        {
        }

        /// <summary>Passes an event on, unless it is a thread event that <see cref="Keeps"/> leaves out.</summary>
        /// <param name="traceEvent">The event, in the order of the recording.</param>
        /// <param name="relogger">The relogger, which writes the event if it is given back to it.</param>
        public void OnEvent(ITraceEvent traceEvent, ITraceRelogger relogger)
        {
            try
            {
                traceEvent.GetEventRecord(out nint pointer);
                var record = (EventRecord*)pointer;
                if (record->ProviderId != ThreadEvents || Keeps(record))
                    relogger.Inject(traceEvent);
            }
            catch (Exception exception)
            {
                // The callback's boundary: the failure is kept for the caller, and the relogger stopped by its code.
                Failure ??= exception;
                throw;
            }
        }

        /// <summary>Notes the game's threads from a thread event, and answers whether to keep it: every one but a switch the game takes no part in.</summary>
        /// <param name="record">
        /// A thread event, whose data begin with two numbers of four bytes: a thread's process and the thread, or for a switch
        /// the thread going on and the one going off.
        /// </param>
        private bool Keeps(EventRecord* record)
        {
            byte* data = (byte*)record->UserData;
            switch (record->Opcode)
            {
                case ThreadStart or ThreadRundownStart when record->UserDataLength >= 8:
                    if (*(uint*)data == game)
                        _gameThreads.Add(*(uint*)(data + 4));
                    return true;
                case ThreadEnd or ThreadRundownEnd when record->UserDataLength >= 8:
                    _gameThreads.Remove(*(uint*)(data + 4));
                    return true;
                case ContextSwitch when record->UserDataLength >= 8:
                    return _gameThreads.Contains(*(uint*)data) || _gameThreads.Contains(*(uint*)(data + 4));
                default:
                    return true;
            }
        }
    }

    /// <summary>Throws where a call of Windows' COM failed.</summary>
    /// <param name="result">What the call gave back: below 0 for a failure, 1 for what COM calls false.</param>
    /// <param name="what">The call's name, for the error.</param>
    /// <param name="allowFalse">Whether 1 is well too, as where COM was started on this thread already.</param>
    /// <exception cref="COMException">The call failed.</exception>
    private static void Check(int result, string what, bool allowFalse = false)
    {
        if (result < 0 || (result == 1 && !allowFalse))
            throw new COMException($"{what} failed.", result);
    }

    /// <summary>Windows' numbers for a thread any other may call objects of, and for an object made within this program.</summary>
    private const uint MultiThreaded = 0, InProcessServer = 1;

    /// <summary>Windows' own name of its trace relogger.</summary>
    private static readonly Guid TraceReloggerClass = new("7b40792d-05ff-44c4-9058-f440c71f17d4");

    /// <summary>The relogger's interface (<see cref="ITraceRelogger"/>), as its attribute gives it: known here, not read off the attribute, which would be reflection.</summary>
    private static readonly Guid TraceReloggerInterface = new("F754AD43-3BCC-4286-8009-9C5DA214E84E");

    /// <summary>Windows' own: starts COM on this thread.</summary>
    /// <param name="reserved">Always 0.</param>
    /// <param name="concurrency">Who may call the objects made on it (<see cref="MultiThreaded"/>).</param>
    /// <returns>0 when started, 1 when it was already, and below 0 for a failure.</returns>
    [LibraryImport("ole32.dll")]
    private static partial int CoInitializeEx(nint reserved, uint concurrency);

    /// <summary>Windows' own: makes a COM object.</summary>
    /// <param name="classId">What it is to be.</param>
    /// <param name="outer">The object it is made a part of; 0 for none.</param>
    /// <param name="context">Where it is to run (<see cref="InProcessServer"/>).</param>
    /// <param name="interfaceId">The interface it is asked for by.</param>
    /// <param name="instance">Set to the object's pointer, which whoever called must release.</param>
    /// <returns>0 when made, and below 0 for a failure.</returns>
    [LibraryImport("ole32.dll")]
    private static partial int CoCreateInstance(in Guid classId, nint outer, uint context, in Guid interfaceId, out nint instance);

    /// <summary>An event as ETW hands it over (EVENT_RECORD): its header, buffer context and data.</summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct EventRecord
    {
        /// <summary>The whole event's size in bytes, and Windows' own notes of what its header is and how it was recorded.</summary>
        public ushort Size, HeaderType, Flags, EventProperty;

        /// <summary>The thread and the process that raised the event.</summary>
        public uint ThreadId, ProcessId;

        /// <summary>When it was raised.</summary>
        public long TimeStamp;

        /// <summary>Who raised it; for the kernel's events, their class, as <see cref="ThreadEvents"/>.</summary>
        public Guid ProviderId;

        /// <summary>Which of its provider's events it is; the kernel's thread events are told apart by <see cref="Opcode"/> instead.</summary>
        public ushort Id;

        /// <summary>The version of the event's data, the channel and the level it was raised at, and its type: for a thread event, one of those read here.</summary>
        public byte Version, Channel, Level, Opcode;

        /// <summary>The part of its provider's work it was raised in.</summary>
        public ushort Task;

        /// <summary>The groups of its provider's events it is in, a bit each.</summary>
        public ulong Keyword;

        /// <summary>The CPU time its thread had taken.</summary>
        public ulong ProcessorTime;

        /// <summary>The activity it was raised as part of.</summary>
        public Guid ActivityId;

        /// <summary>The CPU core it was raised on, and how its buffer is aligned.</summary>
        public byte ProcessorNumber, Alignment;

        /// <summary>The recording session that recorded it.</summary>
        public ushort LoggerId;

        /// <summary>How many further items it carries, as a call stack, and how many bytes its own data are.</summary>
        public ushort ExtendedDataCount, UserDataLength;

        /// <summary>Pointers to those items, to its own data, and to what the reader of the recording gave to have back.</summary>
        public nint ExtendedData, UserData, UserContext;
    }
}

/// <summary>Windows' trace relogger (ITraceRelogger): reads traces and writes the events given it again.</summary>
[GeneratedComInterface]
[Guid("F754AD43-3BCC-4286-8009-9C5DA214E84E")]
internal partial interface ITraceRelogger
{
    /// <summary>Has a recording's file read.</summary>
    /// <param name="logfileName">The file's path.</param>
    /// <param name="userContext">Anything, handed back with each of its events; 0 for nothing.</param>
    /// <param name="traceHandle">Set to what the relogger knows the recording by.</param>
    void AddLogfileTraceStream([MarshalAs(UnmanagedType.BStr)] string logfileName, nint userContext, out ulong traceHandle);

    /// <summary>Has a recording read as it is made; unused here, and declared to keep the interface's order.</summary>
    /// <param name="loggerName">The name of the session that records.</param>
    /// <param name="userContext">Anything, handed back with each of its events; 0 for nothing.</param>
    /// <param name="traceHandle">Set to what the relogger knows the recording by.</param>
    void AddRealtimeTraceStream([MarshalAs(UnmanagedType.BStr)] string loggerName, nint userContext, out ulong traceHandle);

    /// <summary>Says what is called with each event read.</summary>
    /// <param name="callback">What is called, on the thread that has the recordings read.</param>
    void RegisterCallback(ITraceEventCallback callback);

    /// <summary>Writes an event to the output; one not written so is left out.</summary>
    /// <param name="traceEvent">The event, as it was read or as it was changed since.</param>
    void Inject(ITraceEvent traceEvent);

    /// <summary>Makes an event of the caller's own; unused here, and declared to keep the interface's order.</summary>
    /// <param name="traceHandle">The recording it is to be like the events of.</param>
    /// <param name="flags">What kind of header it is to have.</param>
    /// <param name="traceEvent">Set to the event, with nothing in it yet.</param>
    void CreateEventInstance(ulong traceHandle, uint flags, out ITraceEvent traceEvent);

    /// <summary>Reads the recordings to their ends, calling the callback with every event, and returns once the output is written.</summary>
    void ProcessTrace();

    /// <summary>Says which file is written.</summary>
    /// <param name="logfileName">The file's path.</param>
    void SetOutputFilename([MarshalAs(UnmanagedType.BStr)] string logfileName);

    /// <summary>Says whether the output's buffers are compressed.</summary>
    /// <param name="useCompression">False writes them whole.</param>
    void SetCompressionMode([MarshalAs(UnmanagedType.U1)] bool useCompression);

    /// <summary>Has the reading stopped before its end; unused here.</summary>
    void Cancel();
}

/// <summary>One event the relogger reads (ITraceEvent).</summary>
[GeneratedComInterface]
[Guid("8CC97F40-9028-4FF3-9B62-7D1F79CA7BCB")]
internal partial interface ITraceEvent
{
    /// <summary>Makes a copy of the event, to be changed; unused here, as are all below but the record, and declared to keep the interface's order.</summary>
    /// <param name="newEvent">Set to the copy.</param>
    void Clone(out ITraceEvent newEvent);

    /// <summary>What was given with the recording the event is of, to have back.</summary>
    /// <param name="userContext">Set to it.</param>
    void GetUserContext(out nint userContext);

    /// <summary>The event as ETW hands it over.</summary>
    /// <param name="eventRecord">Set to a pointer to its record (EVENT_RECORD), good for the length of the callback.</param>
    void GetEventRecord(out nint eventRecord);

    /// <summary>Gives the event other data.</summary>
    /// <param name="payload">A pointer to them.</param>
    /// <param name="payloadSize">How many bytes they are.</param>
    void SetPayload(nint payload, uint payloadSize);

    /// <summary>Says otherwise which event it is.</summary>
    /// <param name="eventDescriptor">A pointer to its number, version, channel, level, type, task and keyword.</param>
    void SetEventDescriptor(nint eventDescriptor);

    /// <summary>Says otherwise which process raised it.</summary>
    /// <param name="processId">The process, by Windows' number of it.</param>
    void SetProcessId(uint processId);

    /// <summary>Says otherwise which CPU core it was raised on.</summary>
    /// <param name="processorIndex">The core's number.</param>
    void SetProcessorIndex(uint processorIndex);

    /// <summary>Says otherwise which thread raised it.</summary>
    /// <param name="threadId">The thread, by Windows' number of it.</param>
    void SetThreadId(uint threadId);

    /// <summary>Says otherwise how much CPU time its thread had taken.</summary>
    /// <param name="kernelTime">The time taken in Windows' own code.</param>
    /// <param name="userTime">The time taken in the program's.</param>
    void SetThreadTimes(uint kernelTime, uint userTime);

    /// <summary>Says otherwise which activity it was raised as part of.</summary>
    /// <param name="activityId">A pointer to the activity's name, a GUID.</param>
    void SetActivityId(nint activityId);

    /// <summary>Says otherwise when it was raised.</summary>
    /// <param name="timeStamp">A pointer to the time.</param>
    void SetTimeStamp(nint timeStamp);

    /// <summary>Says otherwise who raised it.</summary>
    /// <param name="providerId">A pointer to the provider's name, a GUID.</param>
    void SetProviderId(nint providerId);
}

/// <summary>What the relogger calls as it reads (ITraceEventCallback).</summary>
[GeneratedComInterface]
[Guid("3ED25501-593F-43E9-8F38-3AB46F5A4A52")]
internal partial interface ITraceEventCallback
{
    /// <summary>The relogger begins to read.</summary>
    /// <param name="headerEvent">The recording's header.</param>
    /// <param name="relogger">The relogger that calls.</param>
    void OnBeginProcessTrace(ITraceEvent headerEvent, ITraceRelogger relogger);

    /// <summary>The relogger has read every event.</summary>
    /// <param name="relogger">The relogger that calls.</param>
    void OnFinalizeProcessTrace(ITraceRelogger relogger);

    /// <summary>The relogger has read an event, which is written only if it is given back to it (<see cref="ITraceRelogger.Inject"/>).</summary>
    /// <param name="traceEvent">The event just read from the trace, left out of the new one unless given back.</param>
    /// <param name="relogger">The relogger that calls.</param>
    void OnEvent(ITraceEvent traceEvent, ITraceRelogger relogger);
}
