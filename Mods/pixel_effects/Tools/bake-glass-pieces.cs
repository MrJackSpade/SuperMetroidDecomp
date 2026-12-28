// Bakes how the pane of Maridia's glass tube cracks, as Pixel Effects' look of the glass draws it (looks/glass/pattern.luau):
// splinters between the cracks that run out from where it is hit, each broken across here and there. Which piece each of the
// pane's 10,350 pixels is of is too much to work out, or to hand to a picture a pixel at a time, while the room is in play. So it is
// worked out here, and written as runs of pixels of one piece, in the order they are read in; the look's pass pattern lays them
// out again. It draws from no chance but its own, so it is the same every time it is run. The game never works it out.
//
//   dotnet run Mods/pixel_effects/Tools/bake-glass-pieces.cs -- Mods/pixel_effects/Release/looks/glass/pattern.luau
using System.Globalization;
using System.Text;

// The pane's size, and where the crack begins, from its top left.
const int Width = 150, Height = 69;
const double CrackX = 75, CrackY = 37;
// How many cracks run out from it, and how far out each splinter between two of them is broken across, before chance moves it; past
// the second break each splinter is split down its length.
const int Cracks = 11;
double[] breaks = [8, 21, 37, 55, 74];
const int SplitFrom = 2;
// A crack runs straight for so many pixels, then turns, and leaves its way by so many at the most.
const double Straight = 13, Astray = 3.5;

if (args.Length != 1)
{
    Console.Error.WriteLine("Give the pattern.luau to write.");
    return 1;
}

var ids = new int[Width * Height];
var byPlace = new Dictionary<int, int>();
var pieces = new List<(int Splinter, List<(double X, double Y)> Pixels)>();
for (int at = 0; at < ids.Length; at++)
{
    double x = at % Width + 0.5, y = at / Width + 0.5;
    (int splinter, int place) = PlaceOf(x - CrackX, y - CrackY);
    if (!byPlace.TryGetValue(place, out int id))
    {
        byPlace[place] = id = pieces.Count + 1;
        pieces.Add((splinter, []));
    }

    ids[at] = id;
    pieces[id - 1].Pixels.Add((x, y));
}

var runs = new StringBuilder();
for (int from = 0, to; from < ids.Length; from = to)
{
    for (to = from + 1; to < ids.Length && to % Width != 0 && ids[to] == ids[from]; to++) { }
    runs.Append(CultureInfo.InvariantCulture, $"{ids[from]:x2}{to - from:x2}");
}

var text = new StringBuilder();
text.Append("""
--!strict
-- How the pane of Maridia's glass tube cracks: its pieces, by their numbers (x and y: the middle it turns about, from the pane's
-- top left; across and down: how far from there it reaches; of: how many pixels it is of; splinter: which of the splinters between
-- the long cracks it is of; ahead: how much further than it lies a crack has run as it reaches it; chance and other: two numbers of its own from
-- nought to one); and which piece each pixel is of, row by row, as runs of pixels of one piece, each four digits in sixteens: the
-- piece's number and how many pixels. Baked by the mod's tool (Tools/bake-glass-pieces.cs): not written by hand.
return {
	pieces = {

""");
for (int at = 0; at < pieces.Count; at++)
{
    (int splinter, List<(double X, double Y)> pixels) = pieces[at];
    double x = Math.Round(pixels.Average(pixel => pixel.X)), y = Math.Round(pixels.Average(pixel => pixel.Y));
    double across = pixels.Max(pixel => Math.Abs(pixel.X - x)) + 0.5, down = pixels.Max(pixel => Math.Abs(pixel.Y - y)) + 0.5;
    text.Append(CultureInfo.InvariantCulture, $"\t\t{{ x = {x}, y = {y}, across = {across}, down = {down}, of = {pixels.Count}, splinter = {splinter}, ahead = {0.75 + 0.6 * Chance(splinter, 60):0.###}, chance = {Chance(at + 1, 20):0.####}, other = {Chance(at + 1, 40):0.####} }},\n");
}

text.Append(CultureInfo.InvariantCulture, $"\t}},\n\truns = \"{runs}\",\n}}\n");
File.WriteAllText(args[0], text.Replace("\r\n", "\n").ToString());
Console.WriteLine($"{pieces.Count} pieces, {runs.Length / 4} runs.");
return 0;

// A number from nought to one that is always the same for the same two.
static double Chance(double a, double b)
{
    double at = Math.Sin(a * 12.9898 + b * 78.233) * 43758.5453;
    return at - Math.Floor(at);
}

static double Wrapped(double of, double by) => of - Math.Floor(of / by) * by;

// Where the crack of a number runs, as an angle: the first and the one after the last are the same crack.
static double CrackAt(int crack) => (crack + 0.75 * (Chance(Wrapped(crack, Cracks), 3) - 0.5)) / Cracks * 2 * Math.PI;

// How far, as an angle, a crack has strayed so far out from its beginning.
static double Strayed(int crack, double far)
{
    double at = far / Straight, turn = Math.Floor(at);
    double from = Chance(Wrapped(crack, Cracks), turn + 50), to = Chance(Wrapped(crack, Cracks), turn + 51);
    return (from + (to - from) * (at - turn) - 0.5) * 2 * Astray / Math.Max(far, Straight);
}

// The splinter a pixel so far from the crack's beginning is of, and the place, a number, of its piece.
(int Splinter, int Place) PlaceOf(double x, double y)
{
    double far = Math.Sqrt(x * x + y * y), turn = Wrapped(Math.Atan2(y, x), 2 * Math.PI);
    int splinter = (int)Math.Floor(turn / (2 * Math.PI) * Cracks);
    if (turn < CrackAt(splinter) + Strayed(splinter, far))
        splinter--;
    else if (turn >= CrackAt(splinter + 1) + Strayed(splinter + 1, far))
        splinter++;
    double from = CrackAt(splinter), to = CrackAt(splinter + 1);
    splinter = (int)Wrapped(splinter, Cracks);
    if (from < 0 && turn > Math.PI)
        turn -= 2 * Math.PI;
    else if (to > 2 * Math.PI && turn < Math.PI)
        turn += 2 * Math.PI;
    // Broken straight across, a little askew.
    double along = far * Math.Cos(turn - (from + to) / 2 + 0.9 * (Chance(splinter, 5) - 0.5));
    int broken = 0;
    for (int at = 1; at <= breaks.Length; at++)
    {
        if (along > breaks[at - 1] * (0.72 + 0.56 * Chance(splinter, at + 10)))
            broken = at;
    }

    bool split = broken >= SplitFrom && turn > from + (to - from) * (0.35 + 0.3 * Chance(splinter, 30)) + Strayed(splinter + 40, far);
    return (splinter, splinter * 20 + broken * 2 + (split ? 1 : 0));
}
