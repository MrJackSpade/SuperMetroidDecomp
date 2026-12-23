using System.Runtime.InteropServices;
using Godot;

namespace Game.Tools;

/// <summary>
/// Reads a viewport's frames back from the graphics card without waiting for it (#4110), by OpenGL itself. Godot's own
/// read (<c>Texture2D.GetImage</c>, 4.7.2 <c>TextureStorage::texture_2d_get</c>) asks for the texture with no buffer to
/// read into, which waits until the card has drawn the whole frame, and has the driver change every pixel to a byte a
/// colour on the processor, 6.6 ms a frame on the RTX 3090. Here each frame is read from a framebuffer of its own, the
/// viewport's texture attached to it, into a buffer of a ring, as Godot keeps its pixels (an opaque viewport is drawn in
/// <c>GL_RGB10_A2</c>: ten bits of red, green and blue and two of alpha in each four bytes, red the lowest), which the
/// card copies as they are while the next frames are drawn (<c>glReadPixels</c>, which returns at once). The buffers lie
/// in the processor's own memory, each mapped for as long as the reader lasts; a frame is given out
/// <see cref="Lag"/> frames after it was drawn, as where it lies, for whoever takes it to read straight from there (the
/// recording's writer, on a thread of its own) and give back (<see cref="Release"/>) once done.
/// </summary>
/// <remarks>
/// Only for Godot drawing with native OpenGL (its <c>opengl3</c> driver on Windows): it calls OpenGL in the context Godot
/// draws in, which is current on the thread a frame is drawn on, and puts back every binding it changes. Frames come
/// out in the order they were drawn; <see cref="Finish"/> gives the last.
/// </remarks>
public sealed class GlFrameReader
{
    /// <summary>How many frames after it was drawn a frame is given out: by then the card has long copied it.</summary>
    public const int Lag = 3;

    /// <summary>The buffers of the ring: enough for the frames being copied and those the writer has yet to take.</summary>
    public const int Buffers = 12;

    /// <summary>OpenGL's own numbers for what the reader asks of it, each named as OpenGL's headers name it without its underscores.</summary>
    private const int GlTexture2D = 0x0DE1, GlRgba = 0x1908, GlUnsignedInt2101010Rev = 0x8368, GlPixelPackBuffer = 0x88EB,
        GlMapReadBit = 0x0001, GlMapPersistentBit = 0x0040, GlMapCoherentBit = 0x0080, GlClientStorageBit = 0x0200,
        GlPackAlignment = 0x0D05, GlTextureBinding2D = 0x8069, GlActiveTexture = 0x84E0, GlTexture0 = 0x84C0,
        GlPixelPackBufferBinding = 0x88ED, GlTextureWidth = 0x1000, GlTextureHeight = 0x1001, GlTextureInternalFormat = 0x1003,
        GlRgb10A2 = 0x8059, GlReadFramebuffer = 0x8CA8, GlReadFramebufferBinding = 0x8CAA, GlColorAttachment0 = 0x8CE0,
        GlFramebufferComplete = 0x8CD5, GlSyncGpuCommandsComplete = 0x9117, GlAlreadySignaled = 0x911A,
        GlConditionSatisfied = 0x911C;

    /// <summary>The viewport whose frames are read.</summary>
    private readonly Viewport _viewport;
    /// <summary>The width and height every frame must have, in pixels.</summary>
    private readonly Vector2I _size;
    /// <summary>The bytes of a frame, four for each pixel, which is each buffer's length.</summary>
    private readonly int _bytes;
    /// <summary>OpenGL's name for each buffer of the ring.</summary>
    private readonly uint[] _buffers = new uint[Buffers];
    /// <summary>Where each buffer lies in the program's memory.</summary>
    private readonly nint[] _mapped = new nint[Buffers];
    /// <summary>The fence that tells when the card has finished copying into each buffer; nought for one with no copy under way.</summary>
    private readonly nint[] _fences = new nint[Buffers];
    /// <summary>Whether each buffer may be copied into: taken as a copy into it is asked for, and given back by <see cref="Release"/>.</summary>
    private readonly System.Threading.SemaphoreSlim[] _free = new System.Threading.SemaphoreSlim[Buffers];
    /// <summary>The buffers whose frames have been asked for and not yet given out, the earliest first.</summary>
    private readonly Queue<int> _copying = new();
    /// <summary>OpenGL's name for the one framebuffer the viewport's texture is read through, in an array as OpenGL gives it.</summary>
    private readonly uint[] _framebuffer = new uint[1];
    /// <summary>OpenGL's name for the texture attached to that framebuffer; nought before the first frame.</summary>
    private int _attached;
    /// <summary>The buffer the next frame is copied into.</summary>
    private int _next;

    /// <summary>Makes a texture the one the texture calls after it are about.</summary>
    private readonly GlBindTexture _bindTexture;
    /// <summary>Chooses the texture unit the binding is made on, so that Godot's own unit can be put back.</summary>
    private readonly GlActiveTextureCall _activeTexture;
    /// <summary>Reads what is bound or set now (<see cref="GetInteger"/>).</summary>
    private readonly GlGetIntegerv _getIntegerv;
    /// <summary>Reads the bound texture's width, height and format, to check it against what the frames are read as.</summary>
    private readonly GlGetTexLevelParameteriv _getTexLevelParameteriv;
    /// <summary>Sets how a copy's rows are laid out in the buffer: here with no gap between them.</summary>
    private readonly GlPixelStorei _pixelStorei;
    /// <summary>Makes the reader's framebuffer.</summary>
    private readonly GlGenFramebuffers _genFramebuffers;
    /// <summary>Chooses the framebuffer that is read from.</summary>
    private readonly GlBindFramebuffer _bindFramebuffer;
    /// <summary>Attaches the viewport's texture to the reader's framebuffer.</summary>
    private readonly GlFramebufferTexture2D _framebufferTexture2D;
    /// <summary>Tells whether the framebuffer can be read once a texture is attached to it.</summary>
    private readonly GlCheckFramebufferStatus _checkFramebufferStatus;
    /// <summary>Chooses which of the framebuffer's attachments is read: its first.</summary>
    private readonly GlReadBufferCall _readBuffer;
    /// <summary>Asks for the frame to be copied into the bound buffer, and returns before it is.</summary>
    private readonly GlReadPixels _readPixels;
    /// <summary>Makes the ring's buffers.</summary>
    private readonly GlGenBuffers _genBuffers;
    /// <summary>Chooses the buffer that a copy goes into, or that is being set up.</summary>
    private readonly GlBindBuffer _bindBuffer;
    /// <summary>Gives a buffer its memory, of a length and kind that cannot be changed after.</summary>
    private readonly GlBufferStorage _bufferStorage;
    /// <summary>Maps a buffer into the program's memory.</summary>
    private readonly GlMapBufferRange _mapBufferRange;
    /// <summary>Leaves a fence after a copy, which the card passes once the copy is made.</summary>
    private readonly GlFenceSync _fenceSync;
    /// <summary>Asks whether the card has passed a fence.</summary>
    private readonly GlClientWaitSync _clientWaitSync;
    /// <summary>Lets go of a fence once its frame is given out.</summary>
    private readonly GlDeleteSync _deleteSync;
    /// <summary>Waits until the card has done everything asked of it.</summary>
    private readonly GlFinish _finish;

    /// <summary>Time spent asking for each copy, and waiting for a buffer the writer had not yet given back.</summary>
    public System.Diagnostics.Stopwatch Asking { get; } = new();

    /// <summary>Time spent waiting for the card to finish copying a frame due to be given out.</summary>
    public System.Diagnostics.Stopwatch Waiting { get; } = new();

    /// <summary>A reader of the frames <paramref name="viewport"/> draws, each <paramref name="size"/>.</summary>
    /// <exception cref="InvalidOperationException">Godot is not drawing with native OpenGL.</exception>
    /// <param name="viewport">The viewport to read, opaque, so that Godot keeps it at ten bits a colour.</param>
    /// <param name="size">Its width and height in pixels; a frame of another size stops the reading with an error.</param>
    public GlFrameReader(Viewport viewport, Vector2I size)
    {
        ArgumentNullException.ThrowIfNull(viewport);
        string driver = RenderingServer.GetCurrentRenderingDriverName();
        if (driver != "opengl3")
            throw new InvalidOperationException($"Frames are read back by OpenGL itself, and Godot is drawing with \"{driver}\": run it with --rendering-driver opengl3.");
        _viewport = viewport;
        _size = size;
        _bytes = size.X * size.Y * 4;

        nint library = NativeLibrary.Load("opengl32.dll");
        var lookUp = Marshal.GetDelegateForFunctionPointer<WglGetProcAddress>(NativeLibrary.GetExport(library, "wglGetProcAddress"));
        T Function<T>(string name) where T : Delegate
        {
            // OpenGL 1.1's own functions are the library's; the later ones are the driver's, found through it.
            nint found = NativeLibrary.TryGetExport(library, name, out nint own) ? own : lookUp(name);
            if (found is 0 or 1 or 2 or 3 or -1)
                throw new InvalidOperationException($"OpenGL has no function {name} in the context Godot draws in.");
            return Marshal.GetDelegateForFunctionPointer<T>(found);
        }

        _bindTexture = Function<GlBindTexture>("glBindTexture");
        _activeTexture = Function<GlActiveTextureCall>("glActiveTexture");
        _getIntegerv = Function<GlGetIntegerv>("glGetIntegerv");
        _getTexLevelParameteriv = Function<GlGetTexLevelParameteriv>("glGetTexLevelParameteriv");
        _pixelStorei = Function<GlPixelStorei>("glPixelStorei");
        _genFramebuffers = Function<GlGenFramebuffers>("glGenFramebuffers");
        _bindFramebuffer = Function<GlBindFramebuffer>("glBindFramebuffer");
        _framebufferTexture2D = Function<GlFramebufferTexture2D>("glFramebufferTexture2D");
        _checkFramebufferStatus = Function<GlCheckFramebufferStatus>("glCheckFramebufferStatus");
        _readBuffer = Function<GlReadBufferCall>("glReadBuffer");
        _readPixels = Function<GlReadPixels>("glReadPixels");
        _genBuffers = Function<GlGenBuffers>("glGenBuffers");
        _bindBuffer = Function<GlBindBuffer>("glBindBuffer");
        _bufferStorage = Function<GlBufferStorage>("glBufferStorage");
        _mapBufferRange = Function<GlMapBufferRange>("glMapBufferRange");
        _fenceSync = Function<GlFenceSync>("glFenceSync");
        _clientWaitSync = Function<GlClientWaitSync>("glClientWaitSync");
        _deleteSync = Function<GlDeleteSync>("glDeleteSync");
        _finish = Function<GlFinish>("glFinish");

        _genFramebuffers(1, _framebuffer);
        _genBuffers(Buffers, _buffers);
        int bound = GetInteger(GlPixelPackBufferBinding);
        const int flags = GlMapReadBit | GlMapPersistentBit | GlMapCoherentBit;
        for (int buffer = 0; buffer < Buffers; buffer++)
        {
            _bindBuffer(GlPixelPackBuffer, _buffers[buffer]);
            // In the processor's own memory, mapped for good: a frame is read from it at the memory's speed, by any thread.
            _bufferStorage(GlPixelPackBuffer, _bytes, 0, flags | GlClientStorageBit);
            _mapped[buffer] = _mapBufferRange(GlPixelPackBuffer, 0, _bytes, flags);
            if (_mapped[buffer] == 0)
                throw new InvalidOperationException("OpenGL could not map a buffer to read frames from.");
            _free[buffer] = new System.Threading.SemaphoreSlim(1, 1);
        }

        _bindBuffer(GlPixelPackBuffer, (uint)bound);
    }

    /// <summary>The bytes of a frame.</summary>
    public int FrameBytes => _bytes;

    /// <summary>
    /// Starts copying the frame just drawn into a free buffer of the ring, waiting for one while the writer holds every
    /// buffer; then gives out, as where it lies and its buffer's number, the frame drawn <see cref="Lag"/> frames before,
    /// once there is one. Called once a frame, after it is drawn, on the thread Godot draws on.
    /// </summary>
    public (nint Frame, int Buffer)? Read()
    {
        Asking.Start();
        int buffer = _next;
        _next = (_next + 1) % Buffers;
        _free[buffer].Wait();

        // The render target's own texture: the viewport's texture resource is a stand-in for it, with no handle of its own.
        int texture = (int)RenderingServer.TextureGetNativeHandle(RenderingServer.ViewportGetTexture(_viewport.GetViewportRid()));
        if (texture != _attached)
            Attach(texture);
        int boundFramebuffer = GetInteger(GlReadFramebufferBinding), boundBuffer = GetInteger(GlPixelPackBufferBinding),
            packAlignment = GetInteger(GlPackAlignment);
        _bindFramebuffer(GlReadFramebuffer, _framebuffer[0]);
        _readBuffer(GlColorAttachment0);
        _bindBuffer(GlPixelPackBuffer, _buffers[buffer]);
        _pixelStorei(GlPackAlignment, 1);
        // With a buffer bound to read into, this returns at once: the card copies the frame into it as it can, and the
        // fence after it tells when it has.
        _readPixels(0, 0, _size.X, _size.Y, GlRgba, GlUnsignedInt2101010Rev, 0);
        _fences[buffer] = _fenceSync(GlSyncGpuCommandsComplete, 0);
        _pixelStorei(GlPackAlignment, packAlignment);
        _bindBuffer(GlPixelPackBuffer, (uint)boundBuffer);
        _bindFramebuffer(GlReadFramebuffer, (uint)boundFramebuffer);
        _copying.Enqueue(buffer);
        Asking.Stop();
        return _copying.Count > Lag ? GiveOut() : null;
    }

    /// <summary>Gives out the next frame still being copied, as <see cref="Read"/> does; none once none is left.</summary>
    public (nint Frame, int Buffer)? Finish() => _copying.Count > 0 ? GiveOut() : null;

    /// <summary>Takes back a buffer whoever was given its frame is done with.</summary>
    /// <param name="buffer">The buffer's number, as it was given out with its frame; any thread may give it back.</param>
    public void Release(int buffer) => _free[buffer].Release();

    /// <summary>Gives out the oldest frame being copied, once the card has copied it.</summary>
    private (nint Frame, int Buffer) GiveOut()
    {
        int buffer = _copying.Dequeue();
        Waiting.Start();
        int status = _clientWaitSync(_fences[buffer], 0, 0);
        if (status is not (GlAlreadySignaled or GlConditionSatisfied))
        {
            // Not yet copied, though it was asked for frames ago: wait for the card to finish everything asked of it.
            _finish();
        }

        _deleteSync(_fences[buffer]);
        _fences[buffer] = 0;
        Waiting.Stop();
        return (_mapped[buffer], buffer);
    }

    /// <summary>
    /// Attaches <paramref name="texture"/> to its framebuffer, once its size and format are checked: the viewport's
    /// texture, the first time and whenever it is another.
    /// </summary>
    /// <exception cref="InvalidDataException">The texture is not the recording's size, or not kept as the frames are read.</exception>
    /// <param name="texture">OpenGL's name for the texture the viewport is drawn into.</param>
    private void Attach(int texture)
    {
        int unit = GetInteger(GlActiveTexture);
        _activeTexture(GlTexture0);
        int boundTexture = GetInteger(GlTextureBinding2D);
        _bindTexture(GlTexture2D, (uint)texture);
        var width = new int[1];
        var height = new int[1];
        var format = new int[1];
        _getTexLevelParameteriv(GlTexture2D, 0, GlTextureWidth, width);
        _getTexLevelParameteriv(GlTexture2D, 0, GlTextureHeight, height);
        _getTexLevelParameteriv(GlTexture2D, 0, GlTextureInternalFormat, format);
        _bindTexture(GlTexture2D, (uint)boundTexture);
        _activeTexture(unit);
        if (width[0] != _size.X || height[0] != _size.Y)
            throw new InvalidDataException($"The window drew a frame of {width[0]} by {height[0]}, not the recording's {_size.X} by {_size.Y}");
        if (format[0] != GlRgb10A2)
            throw new InvalidDataException($"The window's frames are kept in OpenGL's format 0x{format[0]:X}, not the ten bits a colour (GL_RGB10_A2) they are read as.");

        int boundFramebuffer = GetInteger(GlReadFramebufferBinding);
        _bindFramebuffer(GlReadFramebuffer, _framebuffer[0]);
        _framebufferTexture2D(GlReadFramebuffer, GlColorAttachment0, GlTexture2D, (uint)texture, 0);
        int status = _checkFramebufferStatus(GlReadFramebuffer);
        _bindFramebuffer(GlReadFramebuffer, (uint)boundFramebuffer);
        if (status != GlFramebufferComplete)
            throw new InvalidOperationException($"The viewport's texture cannot be read through a framebuffer (status 0x{status:X}).");
        _attached = texture;
    }

    /// <summary>One whole number of OpenGL's present state, such as what is bound, read so that it can be put back.</summary>
    /// <param name="name">OpenGL's number for what is asked, one that answers a single value.</param>
    private int GetInteger(int name)
    {
        var value = new int[1];
        _getIntegerv(name, value);
        return value[0];
    }

    /// <summary>Windows' <c>wglGetProcAddress</c>: the address of a function of the driver's, or 0, 1, 2, 3 or -1 where it has none.</summary>
    /// <param name="name">The function's name, as OpenGL's documentation gives it.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate nint WglGetProcAddress([MarshalAs(UnmanagedType.LPStr)] string name);

    /// <summary>OpenGL's <c>glBindTexture</c>: binds a texture on the active unit.</summary>
    /// <param name="target">The kind of texture, a flat one here.</param>
    /// <param name="texture">The texture's name; nought for none.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlBindTexture(int target, uint texture);

    /// <summary>OpenGL's <c>glActiveTexture</c>: chooses the texture unit that bindings are made on.</summary>
    /// <param name="unit">The unit, counted up from <see cref="GlTexture0"/>.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlActiveTextureCall(int unit);

    /// <summary>OpenGL's <c>glGetIntegerv</c>: reads a part of its present state.</summary>
    /// <param name="name">What is asked.</param>
    /// <param name="values">Room for the answer, written here; one value for all that is asked in this class.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlGetIntegerv(int name, int[] values);

    /// <summary>OpenGL's <c>glGetTexLevelParameteriv</c>: reads a property of the bound texture.</summary>
    /// <param name="target">The kind of texture, a flat one here.</param>
    /// <param name="level">Which of its sizes; nought is the full one.</param>
    /// <param name="name">What is asked: its width, height or format.</param>
    /// <param name="values">Room for the answer, written here.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlGetTexLevelParameteriv(int target, int level, int name, int[] values);

    /// <summary>OpenGL's <c>glPixelStorei</c>: sets how pixels are laid out in memory.</summary>
    /// <param name="name">What is set: here what each row's start is aligned to as pixels are read.</param>
    /// <param name="value">The alignment in bytes; 1 leaves no gap between rows.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlPixelStorei(int name, int value);

    /// <summary>OpenGL's <c>glGenFramebuffers</c>: gives names for new framebuffers.</summary>
    /// <param name="count">How many are wanted.</param>
    /// <param name="framebuffers">Room for that many names, written here.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlGenFramebuffers(int count, uint[] framebuffers);

    /// <summary>OpenGL's <c>glBindFramebuffer</c>: binds a framebuffer to be read from or drawn to.</summary>
    /// <param name="target">Which of the two; reading alone here, so that Godot's drawing is left as it is.</param>
    /// <param name="framebuffer">The framebuffer's name; nought for the window's own.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlBindFramebuffer(int target, uint framebuffer);

    /// <summary>OpenGL's <c>glFramebufferTexture2D</c>: attaches a texture to the bound framebuffer.</summary>
    /// <param name="target">Which binding the framebuffer is on, the one for reading here.</param>
    /// <param name="attachment">Where on it the texture goes: its first colour here.</param>
    /// <param name="textureTarget">The kind of texture, a flat one here.</param>
    /// <param name="texture">The texture's name.</param>
    /// <param name="level">Which of its sizes; nought is the full one.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlFramebufferTexture2D(int target, int attachment, int textureTarget, uint texture, int level);

    /// <summary>OpenGL's <c>glCheckFramebufferStatus</c>: <see cref="GlFramebufferComplete"/>, or what is wrong with the bound framebuffer.</summary>
    /// <param name="target">Which binding is asked about, the one for reading here.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate int GlCheckFramebufferStatus(int target);

    /// <summary>OpenGL's <c>glReadBuffer</c>: chooses what of the bound framebuffer is read.</summary>
    /// <param name="mode">The attachment, its first colour here.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlReadBufferCall(int mode);

    /// <summary>OpenGL's <c>glReadPixels</c>: copies pixels of the bound framebuffer into the bound buffer.</summary>
    /// <param name="x">The left edge of what is copied, in pixels.</param>
    /// <param name="y">Its first row, in pixels.</param>
    /// <param name="width">How many pixels across.</param>
    /// <param name="height">How many rows.</param>
    /// <param name="format">Which colours are copied, and in what order.</param>
    /// <param name="type">How they are packed: ten bits a colour and two of alpha here.</param>
    /// <param name="pixels">How far into the bound buffer they go, in bytes; an address in memory only where no buffer is bound.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlReadPixels(int x, int y, int width, int height, int format, int type, nint pixels);

    /// <summary>OpenGL's <c>glGenBuffers</c>: gives names for new buffers.</summary>
    /// <param name="count">How many are wanted.</param>
    /// <param name="buffers">Room for that many names, written here.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlGenBuffers(int count, uint[] buffers);

    /// <summary>OpenGL's <c>glBindBuffer</c>: binds a buffer for one use.</summary>
    /// <param name="target">The use: taking pixels read back, here.</param>
    /// <param name="buffer">The buffer's name; nought for none.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlBindBuffer(int target, uint buffer);

    /// <summary>OpenGL's <c>glBufferStorage</c>: gives the bound buffer its memory for good.</summary>
    /// <param name="target">The use the buffer is bound for.</param>
    /// <param name="size">Its length in bytes.</param>
    /// <param name="data">The address of what it begins with; nought for nothing.</param>
    /// <param name="flags">Bits for how it may be mapped, and for keeping it in the processor's memory and not the card's.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlBufferStorage(int target, nint size, nint data, int flags);

    /// <summary>OpenGL's <c>glMapBufferRange</c>: the address the bound buffer is mapped at, or nought where it could not be.</summary>
    /// <param name="target">The use the buffer is bound for.</param>
    /// <param name="offset">Where in the buffer the mapping begins, in bytes.</param>
    /// <param name="length">How much of it is mapped, in bytes.</param>
    /// <param name="access">Bits for what is done with it: read, while the card may still write to it.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate nint GlMapBufferRange(int target, nint offset, nint length, int access);

    /// <summary>OpenGL's <c>glFenceSync</c>: puts a fence after everything asked of the card so far, and answers it.</summary>
    /// <param name="condition">When it is passed: once all before it is done, the one condition there is.</param>
    /// <param name="flags">Nought, as OpenGL defines none.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate nint GlFenceSync(int condition, int flags);

    /// <summary>OpenGL's <c>glClientWaitSync</c>: whether a fence has been passed, had been already, or has not yet.</summary>
    /// <param name="sync">The fence asked about, as <c>glFenceSync</c> answered it when a frame's copy was asked for.</param>
    /// <param name="flags">Whether to send the card what is still held back first; nought here for not.</param>
    /// <param name="timeout">How long to wait for it, in nanoseconds; nought here, to ask and not wait.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate int GlClientWaitSync(nint sync, int flags, ulong timeout);

    /// <summary>OpenGL's <c>glDeleteSync</c>: lets go of a fence.</summary>
    /// <param name="sync">The fence, not to be asked about again.</param>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlDeleteSync(nint sync);

    /// <summary>OpenGL's <c>glFinish</c>: returns once the card has done everything asked of it.</summary>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlFinish();
}
