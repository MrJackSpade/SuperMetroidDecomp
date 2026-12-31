// Draws Rebirth's icon and renders every picture the exports take from it (#4777).
//
// The icon is an original drawing: a bold yellow R with a blue edge and a black outline, laid over a riveted shutter disc
// of red, orange and gold slices that meet in the centre, the R's corners overhanging the disc's rim a little.
//
// Writes, into Game/game/icon/:
//   icon.svg                        the icon, the project's icon (application/config/icon)
//   icon.ico                        Windows: the executable's icon, every size rendered from the vector
//   launcher_192.png                Android: the launcher's main icon
//   adaptive_foreground_432.png     Android: the adaptive icon's layers
//   adaptive_background_432.png
//   adaptive_monochrome_432.png
//
// Every raster is rendered from the vector at its own size by Godot's SVG renderer (Tools/Icon/rasterize.gd), the one that
// draws icon.svg in the game; none is shrunk from a larger raster.
//
//   dotnet run Tools/Icon/MakeIcon.cs
//
// Godot is the editor the projects are built for (Engine/Tools/godot-editor.ps1).
using System.Buffers.Binary;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;

return MakeIcon.Start();

/// <summary>Draws the icon and writes it in every form the exports take.</summary>
internal static class MakeIcon
{
    /// <summary>How many units the icon's grid is across, and down; it is drawn a pixel a unit at this size.</summary>
    private const int Size = 512;

    /// <summary>The middle of the grid, where the disc's slices meet.</summary>
    private const double Cx = Size / 2.0, Cy = Size / 2.0;

    /// <summary>How far the disc's slices reach from the middle, in the grid's units.</summary>
    private const int Radius = 192;          // disc radius, inside the black rim; the R's corners overhang it

    /// <summary>How many slices the disc is cut into.</summary>
    private const int Slices = 8;

    /// <summary>How far round, in radians, the middle of a slice's edge is from its end.</summary>
    private static readonly double Swirl = 18 * Math.PI / 180;   // how far each slice edge bends, for a spinning shutter

    /// <summary>The slices' colours, red, orange and gold, gone through in turn.</summary>
    private static readonly string[] Colours = ["#D8261C", "#F28A1A", "#F6B41C"];

    /// <summary>How large a rivet is, from its middle to its edge.</summary>
    private const int RivetRadius = 7;

    /// <summary>How far the rivets' middles are from the disc's.</summary>
    private const int RivetDistance = 177;

    /// <summary>The colour of the R.</summary>
    private const string Yellow = "#FFE422";

    /// <summary>The colour of the R's edge.</summary>
    private const string Blue = "#2F8FE0";

    /// <summary>The colour of the rim, the rivets, the lines between the slices and the R's outline.</summary>
    private const string Black = "#111111";

    // The R, drawn on its own grid: a straight stem, a chamfered bowl with a counter, a diagonal leg.

    /// <summary>The corners of the R's outside, in order.</summary>
    private static readonly (int X, int Y)[] ROuter =
        [(150, 106), (320, 106), (370, 156), (370, 224), (336, 258), (380, 406), (302, 406), (264, 276), (222, 276), (222, 406), (150, 406)];

    /// <summary>The corners of the hole in the R's bowl.</summary>
    private static readonly (int X, int Y)[] RCounter = [(222, 156), (288, 156), (302, 170), (302, 212), (288, 226), (222, 226)];

    /// <summary>How far across the R's grid is laid on the icon's.</summary>
    private const int RShiftX = -9;

    /// <summary>How wide the R's black outline is, in and out of it together.</summary>
    private const int ROutline = 34;        // the black outline's stroke; half of it lies outside the R

    /// <summary>How wide the R's blue edge is, likewise.</summary>
    private const int REdge = 16;           // the blue edge's stroke

    // Android's adaptive icon: 108 dp drawn at 432 px. Launchers mask it to as little as the middle 66 dp (264 px), so the
    // whole badge, overhanging corners and all, is fitted inside that circle.

    /// <summary>How many pixels each of the adaptive icon's layers is across, and down.</summary>
    private const int Adaptive = 432;

    /// <summary>How far from its middle no launcher masks anything, in the same.</summary>
    private const int AdaptiveSafeRadius = 132;

    /// <summary>The colour of its background layer.</summary>
    private const string AdaptiveBackground = "#161B29";

    /// <summary>How wide a gap is left about the R in its layer of one colour, on the icon's grid.</summary>
    private const int MonochromeGap = 14;   // the clear gap between the R and the rim in the monochrome layer

    /// <summary>The sizes the Windows icon holds, in pixels.</summary>
    private static readonly int[] IcoSizes = [16, 20, 24, 32, 40, 48, 64, 96, 128, 256];

    /// <summary>The size of Android's main icon, in pixels.</summary>
    private const int LauncherSize = 192;

    /// <summary>The repository's folder.</summary>
    private static readonly string Repository = Path.GetFullPath(Path.Combine(Folder(), "..", ".."));

    /// <summary>The folder every form of the icon is written into.</summary>
    private static readonly string Out = Path.Combine(Repository, "Game", "game", "icon");

    /// <summary>The script Godot runs to draw the vectors as pictures.</summary>
    private static readonly string Rasterizer = Path.Combine(Folder(), "rasterize.gd");

    /// <summary>Windows's own: which failures of this program it shows in a dialog.</summary>
    /// <param name="mode">The failures kept from being shown, a bit each.</param>
    /// <returns>What they were before.</returns>
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    /// <summary>Makes the icon; what goes wrong is written whole to the console's error output.</summary>
    /// <returns>The program's exit code: 0 when it is made, 1 when something failed.</returns>
    public static int Start()
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            Make();
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"MakeIcon: {exception}");
            return 1;
        }
    }

    /// <summary>The folder of this tool's source.</summary>
    /// <param name="file">Left out: the compiler gives the path of the file that calls, which is this one.</param>
    private static string Folder([CallerFilePath] string file = "") =>
        Path.GetDirectoryName(file) ?? throw new InvalidOperationException("The tool's own folder is unknown.");

    /// <summary>A number as the icon's text has always written it: a whole one with ".0", any other as briefly as it is exact.</summary>
    /// <param name="value">The number, on the icon's grid.</param>
    private static string Number(double value) =>
        value == Math.Floor(value) && Math.Abs(value) < 1e16 ? value.ToString("0.0", CultureInfo.InvariantCulture) : value.ToString("R", CultureInfo.InvariantCulture);

    /// <summary>A number with so many figures after its point, whatever this machine's language.</summary>
    /// <param name="value">What is written, rounded to those figures.</param>
    /// <param name="places">How many figures.</param>
    private static string Fixed(double value, int places) => value.ToString("F" + places.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    /// <summary>The place so far from the disc's middle in a direction.</summary>
    /// <param name="angle">The direction in radians, from right round clockwise, as the grid's rows go down.</param>
    /// <param name="distance">How far, in the grid's units.</param>
    private static (double X, double Y) Point(double angle, double distance) => (Cx + distance * Math.Cos(angle), Cy + distance * Math.Sin(angle));

    /// <summary>A place as a path of an SVG writes it, to two figures.</summary>
    /// <param name="p">The place, on the grid.</param>
    private static string Format((double X, double Y) p) => $"{Fixed(p.X, 2)},{Fixed(p.Y, 2)}";

    /// <summary>The path of one slice: from the middle by a bent edge to the rim, along it, and back by another.</summary>
    /// <param name="i">Which slice, from 0, clockwise from the top.</param>
    private static string SlicePath(int i)
    {
        double a0 = 2 * Math.PI * i / Slices - Math.PI / 2;
        double a1 = 2 * Math.PI * (i + 1) / Slices - Math.PI / 2;
        (double, double) rim0 = Point(a0, Radius), rim1 = Point(a1, Radius);
        (double, double) control0 = Point(a0 - Swirl, Radius / 2.0), control1 = Point(a1 - Swirl, Radius / 2.0);
        return $"M{Number(Cx)},{Number(Cy)} Q{Format(control0)} {Format(rim0)} "
               + $"A{Radius},{Radius} 0 0,1 {Format(rim1)} "
               + $"Q{Format(control1)} {Number(Cx)},{Number(Cy)} Z";
    }

    /// <summary>Corners of the R as they lie on the icon's grid.</summary>
    /// <param name="points">The corners on the R's own.</param>
    private static (int X, int Y)[] Shifted((int X, int Y)[] points) => [.. points.Select(point => (point.X + RShiftX, point.Y))];

    /// <summary>The closed path of some corners of the R.</summary>
    /// <param name="points">The corners on the R's own grid, in order.</param>
    private static string Polygon((int X, int Y)[] points) => "M" + string.Join(" L", Shifted(points).Select(point => $"{point.X},{point.Y}")) + " Z";

    /// <summary>The path of the whole R, its outside and the hole in its bowl.</summary>
    private static string RPath() => Polygon(ROuter) + " " + Polygon(RCounter);

    /// <summary>Whether a place is inside a shape of straight edges.</summary>
    /// <param name="p">The place, on the same grid as the corners.</param>
    /// <param name="polygon">The shape's corners, in order.</param>
    private static bool Inside((double X, double Y) p, (int X, int Y)[] polygon)
    {
        bool hit = false;
        for (int at = 0; at < polygon.Length; at++)
        {
            (int x0, int y0) = polygon[at];
            (int x1, int y1) = polygon[(at + 1) % polygon.Length];
            if ((y0 > p.Y) != (y1 > p.Y) && p.X < x0 + (p.Y - y0) * (x1 - x0) / (double)(y1 - y0))
                hit = !hit;
        }
        return hit;
    }

    /// <summary>How far a place is from the nearest edge of a shape, whether in it or out.</summary>
    /// <param name="p">The place measured from, on the same grid as the corners.</param>
    /// <param name="polygon">The shape's corners, in order.</param>
    private static double DistanceToOutline((double X, double Y) p, (int X, int Y)[] polygon)
    {
        double best = double.PositiveInfinity;
        for (int at = 0; at < polygon.Length; at++)
        {
            (int x0, int y0) = polygon[at];
            (int x1, int y1) = polygon[(at + 1) % polygon.Length];
            double dx = x1 - x0, dy = y1 - y0;
            double t = Math.Max(0.0, Math.Min(1.0, ((p.X - x0) * dx + (p.Y - y0) * dy) / (dx * dx + dy * dy)));
            best = Math.Min(best, Math.Sqrt(Math.Pow(p.X - x0 - t * dx, 2) + Math.Pow(p.Y - y0 - t * dy, 2)));
        }
        return best;
    }

    /// <summary>The rivet nearest the slice's middle that sits clear of the R; none where the R covers the slice's rivet.</summary>
    /// <param name="i">Which slice, from 0, clockwise from the top.</param>
    private static (double X, double Y)? Rivet(int i)
    {
        (int X, int Y)[] polygon = Shifted(ROuter);
        double clearance = ROutline / 2.0 + RivetRadius + 4;
        double step = 2 * Math.PI / Slices;
        double middle = step * (i + 0.5) - Math.PI / 2;
        for (int k = 0; k < 9; k++)
        {
            foreach (int sign in new[] { 1, -1 })
            {
                (double X, double Y) p = Point(middle + sign * k * step * 0.04, RivetDistance);
                if (!Inside(p, polygon) && DistanceToOutline(p, polygon) >= clearance)
                    return p;
            }
        }
        return null;
    }

    /// <summary>The disc and the R, on the 512 grid.</summary>
    private static List<string> Badge()
    {
        var parts = new List<string> { $"<circle cx=\"{Number(Cx)}\" cy=\"{Number(Cy)}\" r=\"{Radius + 8}\" fill=\"{Black}\"/>" };
        for (int i = 0; i < Slices; i++)
        {
            parts.Add($"<path d=\"{SlicePath(i)}\" fill=\"{Colours[i % Colours.Length]}\" stroke=\"{Black}\" stroke-width=\"8\" stroke-linejoin=\"round\"/>");
            if (Rivet(i) is { } p)
                parts.Add($"<circle cx=\"{Fixed(p.X, 2)}\" cy=\"{Fixed(p.Y, 2)}\" r=\"{RivetRadius}\" fill=\"{Black}\"/>");
        }
        parts.Add($"<circle cx=\"{Number(Cx)}\" cy=\"{Number(Cy)}\" r=\"{Radius + 4}\" fill=\"none\" stroke=\"{Black}\" stroke-width=\"16\"/>");
        string r = RPath();
        parts.Add($"<path d=\"{r}\" fill=\"none\" stroke=\"{Black}\" stroke-width=\"{ROutline}\" stroke-linejoin=\"miter\"/>");
        parts.Add($"<path d=\"{r}\" fill=\"none\" stroke=\"{Blue}\" stroke-width=\"{REdge}\" stroke-linejoin=\"miter\"/>");
        parts.Add($"<path d=\"{r}\" fill=\"{Yellow}\" fill-rule=\"evenodd\"/>");
        return parts;
    }

    /// <summary>How far from the centre the badge reaches: the R's mitred outline at its farthest corner, or the rim.</summary>
    private static double BadgeReach()
    {
        double corners = Shifted(ROuter).Max(point => Math.Sqrt(Math.Pow(point.X - Cx, 2) + Math.Pow(point.Y - Cy, 2)));
        return Math.Max(corners + ROutline / 2.0 * Math.Sqrt(2), Radius + 8);
    }

    /// <summary>The text of an SVG, a line for each of its parts.</summary>
    /// <param name="size">How many units it is across, and down.</param>
    /// <param name="parts">What it draws, the first undermost, each an element of its own or a piece of one.</param>
    private static string Svg(int size, IEnumerable<string> parts) =>
        string.Join("\n", [$"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{size}\" height=\"{size}\" viewBox=\"0 0 {size} {size}\">", .. parts, "</svg>"]) + "\n";

    /// <summary>Parts drawn on the 512 grid, fitted into the adaptive icon's safe circle.</summary>
    /// <param name="parts">The elements drawn, which reach no farther from the middle than the badge does.</param>
    private static List<string> Fitted(IEnumerable<string> parts)
    {
        double scale = AdaptiveSafeRadius / BadgeReach();
        double offset = Adaptive / 2.0 - Cx * scale;
        return [$"<g transform=\"translate({Fixed(offset, 3)},{Fixed(offset, 3)}) scale({Fixed(scale, 5)})\">", .. parts, "</g>"];
    }

    /// <summary>The icon itself: the badge on nothing.</summary>
    private static string IconSvg() => Svg(Size, Badge());

    /// <summary>The adaptive icon's upper layer: the badge, fitted where no launcher masks it.</summary>
    private static string ForegroundSvg() => Svg(Adaptive, Fitted(Badge()));

    /// <summary>The adaptive icon's lower layer: one colour all over.</summary>
    private static string BackgroundSvg() => Svg(Adaptive, [$"<rect width=\"{Adaptive}\" height=\"{Adaptive}\" fill=\"{AdaptiveBackground}\"/>"]);

    /// <summary>The rim and the R in one colour, a clear gap cut around the R where it crosses the rim.</summary>
    private static string MonochromeSvg()
    {
        int gap = ROutline + 2 * MonochromeGap;
        string r = RPath();
        string[] mask =
        [
            "<mask id=\"clear-of-r\" maskUnits=\"userSpaceOnUse\" x=\"0\" y=\"0\" width=\"512\" height=\"512\">",
            "<rect width=\"512\" height=\"512\" fill=\"#FFFFFF\"/>",
            $"<path d=\"{Polygon(ROuter)}\" fill=\"#000000\" stroke=\"#000000\" stroke-width=\"{gap}\" stroke-linejoin=\"miter\"/>",
            "</mask>",
        ];
        string[] parts =
        [
            "<defs>", .. mask, "</defs>",
            $"<circle cx=\"{Number(Cx)}\" cy=\"{Number(Cy)}\" r=\"{Radius + 4}\" fill=\"none\" stroke=\"#FFFFFF\" stroke-width=\"16\" mask=\"url(#clear-of-r)\"/>",
            // The R as far out as its outline reaches, its counter open as narrow as the outline leaves it.
            $"<path d=\"{r}\" fill=\"#FFFFFF\" fill-rule=\"evenodd\" stroke=\"#FFFFFF\" stroke-width=\"{ROutline}\" stroke-linejoin=\"miter\"/>",
        ];
        return Svg(Adaptive, Fitted(parts));
    }

    /// <summary>An .ico of PNG images, one per size, as Windows Vista and later read them.</summary>
    /// <param name="path">The file written, over whatever is there.</param>
    /// <param name="pngs">Each picture's size in pixels, no more than 256, and its PNG.</param>
    private static void WriteIco(string path, IReadOnlyList<(int Size, byte[] Png)> pngs)
    {
        using var file = new MemoryStream();
        var header = new byte[6];
        BinaryPrimitives.WriteUInt16LittleEndian(header.AsSpan(2), 1);
        BinaryPrimitives.WriteUInt16LittleEndian(header.AsSpan(4), (ushort)pngs.Count);
        file.Write(header);
        int offset = 6 + 16 * pngs.Count;
        foreach ((int size, byte[] png) in pngs)
        {
            var entry = new byte[16];
            byte dimension = (byte)(size >= 256 ? 0 : size);
            entry[0] = dimension;
            entry[1] = dimension;
            BinaryPrimitives.WriteUInt16LittleEndian(entry.AsSpan(4), 1);
            BinaryPrimitives.WriteUInt16LittleEndian(entry.AsSpan(6), 32);
            BinaryPrimitives.WriteUInt32LittleEndian(entry.AsSpan(8), (uint)png.Length);
            BinaryPrimitives.WriteUInt32LittleEndian(entry.AsSpan(12), (uint)offset);
            file.Write(entry);
            offset += png.Length;
        }
        foreach ((_, byte[] png) in pngs)
            file.Write(png);
        File.WriteAllBytes(path, file.ToArray());
    }

    /// <summary>How many pixels a PNG is across and down, as its header says.</summary>
    /// <param name="png">The file's bytes.</param>
    /// <exception cref="InvalidDataException">They are no PNG's.</exception>
    private static (uint Width, uint Height) PngSize(byte[] png)
    {
        ReadOnlySpan<byte> signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        if (png.Length < 24 || !png.AsSpan(0, 8).SequenceEqual(signature))
            throw new InvalidDataException("not a PNG");
        return (BinaryPrimitives.ReadUInt32BigEndian(png.AsSpan(16)), BinaryPrimitives.ReadUInt32BigEndian(png.AsSpan(20)));
    }

    /// <summary>Has Godot draw vectors as pictures, and confirms that each came out the size asked for.</summary>
    /// <param name="godot">Godot's own path.</param>
    /// <param name="jobs">Each picture: its <c>svg</c>, the <c>png</c> to write, its <c>size</c> in pixels and the <c>scale</c> that makes it.</param>
    /// <exception cref="InvalidOperationException">Godot could not be started, or failed.</exception>
    /// <exception cref="InvalidDataException">A picture is of another size.</exception>
    private static void Rasterize(string godot, JsonArray jobs)
    {
        string work = Directory.CreateTempSubdirectory("rasterize-").FullName;
        try
        {
            string jobsFile = Path.Combine(work, "jobs.json");
            File.WriteAllText(jobsFile, jobs.ToJsonString(), new UTF8Encoding(false));
            var start = new ProcessStartInfo(godot) { WorkingDirectory = work, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
            foreach (string argument in new[] { "--headless", "--script", Rasterizer, "--", jobsFile })
                start.ArgumentList.Add(argument);
            using Process run = Process.Start(start) ?? throw new InvalidOperationException($"{godot} could not be started.");
            Task<string> error = run.StandardError.ReadToEndAsync();
            string output = run.StandardOutput.ReadToEnd();
            run.WaitForExit();
            if (run.ExitCode != 0)
                throw new InvalidOperationException($"Godot's rasterizer failed ({run.ExitCode}):\n{output}\n{error.Result}");
        }
        finally
        {
            Directory.Delete(work, recursive: true);
        }
        foreach (JsonNode? job in jobs)
        {
            uint size = job!["size"]!.GetValue<uint>();
            (uint width, uint height) = PngSize(File.ReadAllBytes(job["png"]!.ToString()));
            if (width != size || height != size)
                throw new InvalidDataException($"{job["png"]} is ({width}, {height}), not {size} square");
        }
    }

    /// <summary>The path of the Godot editor the projects are built for, which the engine's Tools/godot-editor.ps1 finds.</summary>
    /// <exception cref="InvalidOperationException">It is not installed.</exception>
    private static string GodotEditor()
    {
        string script = Path.Combine(Repository, "Engine", "Tools", "godot-editor.ps1");
        var start = new ProcessStartInfo("pwsh") { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (string argument in new[] { "-NoProfile", "-NonInteractive", "-File", script })
            start.ArgumentList.Add(argument);
        using Process run = Process.Start(start) ?? throw new InvalidOperationException("pwsh could not be started.");
        Task<string> error = run.StandardError.ReadToEndAsync();
        string output = run.StandardOutput.ReadToEnd();
        run.WaitForExit();
        return run.ExitCode == 0 ? output.Trim() : throw new InvalidOperationException($"{script} failed ({run.ExitCode}):\n{error.Result}");
    }

    /// <summary>Writes the vector, then every picture drawn from it, then the Windows icon of some of them.</summary>
    /// <exception cref="InvalidOperationException">Godot's editor is not installed, or failed.</exception>
    private static void Make()
    {
        string godot = GodotEditor();
        Directory.CreateDirectory(Out);
        var utf8 = new UTF8Encoding(false);
        string icon = Path.Combine(Out, "icon.svg");
        File.WriteAllText(icon, IconSvg(), utf8);
        string work = Directory.CreateTempSubdirectory("make-icon-").FullName;
        try
        {
            (string Name, string Text)[] layers = [("foreground", ForegroundSvg()), ("background", BackgroundSvg()), ("monochrome", MonochromeSvg())];
            foreach ((string name, string text) in layers)
                File.WriteAllText(Path.Combine(work, $"{name}.svg"), text, utf8);
            Dictionary<int, string> icoPngs = IcoSizes.ToDictionary(size => size, size => Path.Combine(work, $"ico_{size}.png"));
            var jobs = new JsonArray();
            foreach ((int size, string png) in icoPngs)
                jobs.Add((JsonNode)new JsonObject { ["svg"] = icon, ["png"] = png, ["size"] = size, ["scale"] = size / (double)Size });
            jobs.Add((JsonNode)new JsonObject { ["svg"] = icon, ["png"] = Path.Combine(Out, $"launcher_{LauncherSize}.png"), ["size"] = LauncherSize, ["scale"] = LauncherSize / (double)Size });
            foreach ((string name, _) in layers)
                jobs.Add((JsonNode)new JsonObject { ["svg"] = Path.Combine(work, $"{name}.svg"), ["png"] = Path.Combine(Out, $"adaptive_{name}_{Adaptive}.png"), ["size"] = Adaptive, ["scale"] = 1.0 });
            Rasterize(godot, jobs);
            WriteIco(Path.Combine(Out, "icon.ico"), [.. IcoSizes.Select(size => (size, File.ReadAllBytes(icoPngs[size])))]);
        }
        finally
        {
            Directory.Delete(work, recursive: true);
        }
    }
}
