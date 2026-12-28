// Bakes what Maridia's glass tube starts its burst with, as Pixel Effects' look of the liquids draws it (tube_start.luau):
// benwolfram's pull request #5266 draws the burst from a chance of its own seeded at 4417 (its GlassBurstExplore), which the
// burst draws from first as the tube bursts, before anything of the burst has moved: how the water starts down into the
// tube unevenly and where its ends and floor are left part water (its TubeFlow.Break), then the sixty chips of glass and
// the twenty-six puffs of its powder. The look works the burst out as passes on the graphics card, which cannot draw from
// that chance, so this draws from it here, number for number and in the pull request's order, and writes what was drawn for
// the look's code to hand its passes. Nothing else of the burst draws from that chance before it, so it is the same every
// time it is run. The game never works it out.
//
//   dotnet run Mods/pixel_effects/Tools/bake-glass-tube.cs -- Mods/pixel_effects/Release/looks/liquids/tube_start.luau
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

return BakeGlassTube.Start(args);

/// <summary>Draws what the glass tube's burst starts with from the pull request's own chance, and writes it.</summary>
internal static class BakeGlassTube
{
    /// <summary>Windows's own: which failures of this program it shows in a dialog.</summary>
    /// <param name="mode">The failures kept from being shown, a bit each.</param>
    /// <returns>What they were before.</returns>
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    /// <summary>The tube's inside, in the room's pixels, and how far over it the water and air are worked out, as the pull request has them but for its height, sixteen rows more, to the bottom of the tube's floor.</summary>
    private const int Left = 52, Top = 345, Width = 148, Height = 79, Above = 52, Rows = Height + Above;

    /// <summary>Bakes it; what goes wrong is written whole to the console's error output.</summary>
    /// <param name="args">The <c>tube_start.luau</c> to write, alone.</param>
    /// <returns>The program's exit code: 0 when it is written, 1 when something failed.</returns>
    public static int Start(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            if (args.Length != 1)
                throw new ArgumentException("Give the tube_start.luau to write.");
            var random = new Random(4417);
            float Between(float from, float to) => from + (float)random.NextDouble() * (to - from);

            // TubeFlow.Break: the water over the tube pushed down unevenly, column by column.
            float phase1 = (float)random.NextDouble() * 6.3f, phase2 = (float)random.NextDouble() * 6.3f;
            var push = new float[Width];
            for (int i = 0; i < Width; i++)
                push[i] = MathF.Sin(i * 0.41f + phase1) * 0.5f + MathF.Sin(i * 0.17f + phase2) * 0.4f + ((float)random.NextDouble() - 0.5f) * 0.6f;

            // Its ends and floor left part water, unevenly: each cell the pull request sets, with what it is left holding.
            var air = new SortedDictionary<(int Row, int Column), float>();
            for (int j = Above; j < Rows; j++)
            {
                for (int i = 0; i < Width; i++)
                {
                    int fromEnd = Math.Min(i, Width - 1 - i), fromFloor = Rows - 1 - j;
                    if (fromEnd < 4 && random.NextDouble() < 0.7 - fromEnd * 0.15)
                        air[(j, i)] = (float)random.NextDouble() * 0.4f;
                    if (fromFloor < 3 && random.NextDouble() < 0.6 - fromFloor * 0.18)
                        air[(j, i)] = (float)random.NextDouble() * 0.4f;
                }
            }

            // GlassBurstExplore.Burst: the chips, each where it starts, how hard it is thrown from the crack and what is added to
            // that, which of the glass's colours it is (as a share of them), how fast its faces turn and from where, how long it
            // lasts and how big it is.
            var chips = new List<string>();
            for (int n = 0; n < 60; n++)
            {
                float x = Between(Left, Left + Width), y = Between(Top, Top + Height);
                float speed = Between(0.4f, 1.8f), addX = Between(-0.3f, 0.3f), addY = Between(-0.5f, 0.2f);
                double colour = random.NextDouble();
                float spin = Between(0.08f, 0.3f), phase = Between(0, 6.3f);
                int lasts = 160 + random.Next(200), size = random.NextDouble() < 0.2 ? 2 : 1;
                chips.Add(Invariant($"{{ x = {x:R}, y = {y:R}, speed = {speed:R}, add_x = {addX:R}, add_y = {addY:R}, colour = {colour:R}, spin = {spin:R}, phase = {phase:R}, lasts = {lasts}, size = {size} }}"));
            }

            // The powder: each puff from the crack, how big it starts and how strong, and how long it lasts.
            var haze = new List<string>();
            for (int n = 0; n < 26; n++)
            {
                float x = Between(-34, 34), y = Between(-14, 14), radius = Between(2.5f, 5), strength = Between(0.08f, 0.14f);
                int lasts = 90 + random.Next(80);
                haze.Add(Invariant($"{{ x = {x:R}, y = {y:R}, radius = {radius:R}, strength = {strength:R}, lasts = {lasts} }}"));
            }

            var lua = new StringBuilder();
            lua.Append("""
                --!strict
                -- What Maridia's glass tube starts its burst with, as benwolfram's pull request #5266 draws it from its chance seeded at
                -- 4417 as the tube bursts: how hard the water over the tube is pushed down at each column of it (push); each cell of its
                -- ends and floor left part water, by its row and column of the water worked out over the tube and the air it is left
                -- holding (air); the chips of its glass (chips: where each starts in the room, how hard it is thrown from the crack and
                -- what is added to that, which of the glass's colours it is as a share of them, how fast its faces turn and from where,
                -- how many updates it lasts and how many pixels across its face shows); and the puffs of its powder (haze: where each
                -- starts from the crack, how big and strong it is, and how many updates it lasts). Baked by the mod's tool
                -- (Tools/bake-glass-tube.cs) from the pull request's own draws, in its order: not written by hand.
                return {
                	push = {

                """);
            foreach (float each in push)
                lua.Append(Invariant($"\t\t{each:R},\n"));
            lua.Append("\t},\n\tair = {\n");
            foreach (((int row, int column), float left) in air)
                lua.Append(Invariant($"\t\t{{ row = {row}, column = {column}, air = {left:R} }},\n"));
            lua.Append("\t},\n\tchips = {\n");
            foreach (string chip in chips)
                lua.Append("\t\t").Append(chip).Append(",\n");
            lua.Append("\t},\n\thaze = {\n");
            foreach (string puff in haze)
                lua.Append("\t\t").Append(puff).Append(",\n");
            lua.Append("\t},\n}\n");
            File.WriteAllText(args[0], lua.ToString().Replace("\r\n", "\n", StringComparison.Ordinal), new UTF8Encoding(false));
            Console.WriteLine($"{args[0]}: {push.Length} columns, {air.Count} cells left part water, {chips.Count} chips, {haze.Count} puffs");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    /// <summary>Text with its numbers written as Luau reads them, whatever this machine's language.</summary>
    /// <param name="text">The text, its numbers not yet written into it.</param>
    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
