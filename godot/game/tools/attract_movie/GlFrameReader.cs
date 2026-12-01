using System.Runtime.InteropServices;
using Godot;

namespace Game.Tools;

/// <summary>
/// Reads a viewport's frames back from the graphics card without waiting for it (#4110), by OpenGL itself: Godot's own
/// read (<c>Texture2D.GetImage</c>, 4.7.2 <c>TextureStorage::texture_2d_get</c>) asks for the texture with no buffer to
/// read into, which waits until the card has drawn the whole frame and then copies it twice more on the way out. Here
/// each frame is read from a framebuffer of its own, the viewport's texture attached to it, into a buffer on the card's
/// side as soon as it is drawn (<c>glReadPixels</c>, which returns at once; asking for the texture itself into a buffer,
/// <c>glGetTexImage</c>, still waited, measured on the RTX 3090's driver); the card fills it while the next frames are
/// drawn, and it is read out <see cref="Ring"/> frames later, when it is long done.
/// </summary>
/// <remarks>
/// Only for Godot drawing with native OpenGL (its <c>opengl3</c> driver on Windows): it calls OpenGL in the context Godot
/// draws in, which is current on the thread a frame is drawn on, and puts back every binding it changes. Frames come
/// out in the order they were drawn, <see cref="Ring"/> behind; <see cref="Finish"/> gives the rest.
/// </remarks>
public sealed class GlFrameReader
{
    /// <summary>How many frames are being copied at once: each read out that many frames after it was drawn.</summary>
    public const int Ring = 3;

    private const int GlTexture2D = 0x0DE1, GlRgba = 0x1908, GlUnsignedInt2101010Rev = 0x8368, GlPixelPackBuffer = 0x88EB,
        GlStreamRead = 0x88E1, GlMapReadBit = 0x0001, GlPackAlignment = 0x0D05, GlTextureBinding2D = 0x8069,
        GlActiveTexture = 0x84E0, GlTexture0 = 0x84C0, GlPixelPackBufferBinding = 0x88ED, GlTextureWidth = 0x1000, GlTextureHeight = 0x1001, GlTextureInternalFormat = 0x1003, GlRgb10A2 = 0x8059,
        GlReadFramebuffer = 0x8CA8, GlReadFramebufferBinding = 0x8CAA, GlColorAttachment0 = 0x8CE0, GlFramebufferComplete = 0x8CD5,
        GlReadBuffer = 0x0C02;

    private readonly Viewport _viewport;
    private readonly Vector2I _size;
    private readonly int _bytes;
    private readonly uint[] _buffers = new uint[Ring];
    private readonly Queue<int> _pending = new();

    /// <summary>The framebuffer it reads from, and the texture attached to it now (none yet).</summary>
    private readonly uint[] _framebuffer = new uint[1];
    private int _attached;
    private int _next;

    /// <summary>Where its time went: asking for each copy, waiting for a buffer to be mapped, and copying frames out of it.</summary>
    public System.Diagnostics.Stopwatch Asking { get; } = new();

    /// <summary>Time spent waiting for a buffer to be mapped.</summary>
    public System.Diagnostics.Stopwatch Mapping { get; } = new();

    /// <summary>Time spent copying frames out of mapped buffers.</summary>
    public System.Diagnostics.Stopwatch CopyingOut { get; } = new();

    private readonly GlBindTexture _bindTexture;
    private readonly GlActiveTextureCall _activeTexture;
    private readonly GlGetIntegerv _getIntegerv;
    private readonly GlGetTexLevelParameteriv _getTexLevelParameteriv;
    private readonly GlPixelStorei _pixelStorei;
    private readonly GlGenFramebuffers _genFramebuffers;
    private readonly GlBindFramebuffer _bindFramebuffer;
    private readonly GlFramebufferTexture2D _framebufferTexture2D;
    private readonly GlCheckFramebufferStatus _checkFramebufferStatus;
    private readonly GlReadBufferCall _readBuffer;
    private readonly GlReadPixels _readPixels;
    private readonly GlGenBuffers _genBuffers;
    private readonly GlBindBuffer _bindBuffer;
    private readonly GlBufferData _bufferData;
    private readonly GlMapBufferRange _mapBufferRange;
    private readonly GlUnmapBuffer _unmapBuffer;

    /// <summary>
    /// A reader of the frames <paramref name="viewport"/> draws, each <paramref name="size"/>, a frame's pixels as Godot
    /// keeps them, ten bits of red, green and blue and two of alpha in each four bytes, red the lowest (Godot's OpenGL
    /// renderer draws an opaque viewport in <c>GL_RGB10_A2</c>): read so, the card copies them as they are, where asking
    /// for bytes had the driver change every pixel itself, and wait to, 3 ms a frame on the RTX 3090.
    /// </summary>
    /// <exception cref="InvalidOperationException">Godot is not drawing with native OpenGL.</exception>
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
        nint wglGetProcAddress = NativeLibrary.GetExport(library, "wglGetProcAddress");
        var lookUp = Marshal.GetDelegateForFunctionPointer<WglGetProcAddress>(wglGetProcAddress);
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
        _bufferData = Function<GlBufferData>("glBufferData");
        _mapBufferRange = Function<GlMapBufferRange>("glMapBufferRange");
        _unmapBuffer = Function<GlUnmapBuffer>("glUnmapBuffer");

        _genFramebuffers(1, _framebuffer);
        _genBuffers(Ring, _buffers);
        int bound = GetInteger(GlPixelPackBufferBinding);
        foreach (uint buffer in _buffers)
        {
            _bindBuffer(GlPixelPackBuffer, buffer);
            _bufferData(GlPixelPackBuffer, _bytes, 0, GlStreamRead);
        }

        _bindBuffer(GlPixelPackBuffer, (uint)bound);
    }

    /// <summary>
    /// Starts copying the frame just drawn into a buffer of its own; once <see cref="Ring"/> are being copied, first reads
    /// out the oldest into <paramref name="into"/> and returns true. Called once a frame, after it is drawn.
    /// </summary>
    public bool Read(byte[] into)
    {
        bool gave = false;
        if (_pending.Count == Ring)
        {
            ReadOut(_pending.Dequeue(), into);
            gave = true;
        }

        Asking.Start();
        // The render target's own texture: the viewport's texture resource is a stand-in for it, with no handle of its own.
        int texture = (int)RenderingServer.TextureGetNativeHandle(RenderingServer.ViewportGetTexture(_viewport.GetViewportRid()));
        if (texture != _attached)
            Attach(texture);
        int boundFramebuffer = GetInteger(GlReadFramebufferBinding), boundBuffer = GetInteger(GlPixelPackBufferBinding);
        int buffer = _next;
        _next = (_next + 1) % Ring;
        _bindFramebuffer(GlReadFramebuffer, _framebuffer[0]);
        _readBuffer(GlColorAttachment0);
        _bindBuffer(GlPixelPackBuffer, _buffers[buffer]);
        _pixelStorei(GlPackAlignment, 1);
        // With a buffer bound to read into, this returns at once: the card copies the frame into it as it can.
        _readPixels(0, 0, _size.X, _size.Y, GlRgba, GlUnsignedInt2101010Rev, 0);
        _bindBuffer(GlPixelPackBuffer, (uint)boundBuffer);
        _bindFramebuffer(GlReadFramebuffer, (uint)boundFramebuffer);
        _pending.Enqueue(buffer);
        Asking.Stop();
        return gave;
    }

    /// <summary>
    /// Attaches <paramref name="texture"/> to its framebuffer, once its size is checked: the viewport's texture, the
    /// first time and whenever it is another.
    /// </summary>
    /// <exception cref="InvalidDataException">The texture is not the recording's size.</exception>
    private void Attach(int texture)
    {
        int unit = GetInteger(GlActiveTexture);
        _activeTexture(GlTexture0);
        int boundTexture = GetInteger(GlTextureBinding2D);
        _bindTexture(GlTexture2D, (uint)texture);
        var width = new int[1];
        var height = new int[1];
        _getTexLevelParameteriv(GlTexture2D, 0, GlTextureWidth, width);
        _getTexLevelParameteriv(GlTexture2D, 0, GlTextureHeight, height);
        var format = new int[1];
        _getTexLevelParameteriv(GlTexture2D, 0, GlTextureInternalFormat, format);
        _bindTexture(GlTexture2D, (uint)boundTexture);
        _activeTexture(unit);
        if (width[0] != _size.X || height[0] != _size.Y)
            throw new InvalidDataException($"The window drew a frame of {width[0]} by {height[0]}, not the recording's {_size.X} by {_size.Y}; is the screen too small for it?");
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

    /// <summary>Reads out the next frame still being copied into <paramref name="into"/>; false once none is left.</summary>
    public bool Finish(byte[] into)
    {
        if (_pending.Count == 0)
            return false;
        ReadOut(_pending.Dequeue(), into);
        return true;
    }

    /// <summary>Reads one buffer's frame out into <paramref name="into"/>, waiting for the card only if it has not finished copying it.</summary>
    private void ReadOut(int buffer, byte[] into)
    {
        if (into.Length != _bytes)
            throw new ArgumentException($"A frame is {_bytes} bytes, not {into.Length}.", nameof(into));
        int bound = GetInteger(GlPixelPackBufferBinding);
        _bindBuffer(GlPixelPackBuffer, _buffers[buffer]);
        Mapping.Start();
        nint mapped = _mapBufferRange(GlPixelPackBuffer, 0, _bytes, GlMapReadBit);
        Mapping.Stop();
        if (mapped == 0)
            throw new InvalidOperationException("OpenGL could not map a frame's buffer to read it.");
        CopyingOut.Start();
        Marshal.Copy(mapped, into, 0, _bytes);
        CopyingOut.Stop();
        if (_unmapBuffer(GlPixelPackBuffer) == 0)
            throw new InvalidOperationException("A frame's buffer was lost while it was read; the frame cannot be trusted.");
        _bindBuffer(GlPixelPackBuffer, (uint)bound);
    }

    private int GetInteger(int name)
    {
        var value = new int[1];
        _getIntegerv(name, value);
        return value[0];
    }

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate nint WglGetProcAddress([MarshalAs(UnmanagedType.LPStr)] string name);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlBindTexture(int target, uint texture);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlActiveTextureCall(int unit);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlGetIntegerv(int name, int[] values);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlPixelStorei(int name, int value);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlGetTexLevelParameteriv(int target, int level, int name, int[] values);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlGenFramebuffers(int count, uint[] framebuffers);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlBindFramebuffer(int target, uint framebuffer);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlFramebufferTexture2D(int target, int attachment, int textureTarget, uint texture, int level);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate int GlCheckFramebufferStatus(int target);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlReadBufferCall(int mode);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlReadPixels(int x, int y, int width, int height, int format, int type, nint pixels);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlGenBuffers(int count, uint[] buffers);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlBindBuffer(int target, uint buffer);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlBufferData(int target, nint size, nint data, int usage);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate nint GlMapBufferRange(int target, nint offset, nint length, int access);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate byte GlUnmapBuffer(int target);
}
