using System.Text;
using System.Text.Json;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The forms of the timelines' steps (#5864): each step of a data file given to the tree that is to be drawn otherwise
/// than by its picture says so by its <c>form</c> (<see cref="TimelineStepData.Form"/>), which the table of forms gives
/// it (<see cref="StepForms"/>).
/// </summary>
/// <remarks>
/// A blast is known by the pictures that share its picture's stored image, which are known only once every picture has
/// been given and stored. So a data file that holds steps is made as it is given, as any is, but held from the disk, its
/// text kept (<see cref="NoteSteps"/>); and once the pictures' names are known the steps' forms are found, and each such
/// file is put on the disk once, with them (<see cref="WriteStepForms"/>). No path is written twice (#5975).
/// </remarks>
internal sealed partial class EngineAssetTree
{
    /// <summary>Taken around <see cref="_stepped"/> and <see cref="_formsWritten"/>.</summary>
    private readonly Lock _steppedGate = new();

    /// <summary>The text of each data file given that holds steps, by its path.</summary>
    private readonly Dictionary<string, string> _stepped = new(StringComparer.Ordinal);

    /// <summary>Whether the steps' forms have been written (<see cref="WriteStepForms"/>), after which no file that holds steps may be given.</summary>
    private bool _formsWritten;

    /// <summary>Whether the data file <paramref name="path"/>, <paramref name="json"/>, holds steps, whose forms are written on them before it is put on the disk.</summary>
    /// <param name="path">The file's path within the tree; one that is not a <c>.json</c> file holds none.</param>
    /// <param name="json">The file's whole text.</param>
    private static bool HoldsSteps(string path, string json) =>
        path.EndsWith(".json", StringComparison.Ordinal) && json.Contains("\"steps\"", StringComparison.Ordinal);

    /// <summary>Keeps the text of the data file <paramref name="path"/>, <paramref name="json"/>, which holds steps, for their forms to be written on them.</summary>
    /// <param name="path">The file's path within the tree, already given to be written and held from the disk.</param>
    /// <param name="json">The file's whole text.</param>
    /// <exception cref="InvalidOperationException">The steps' forms have been written already, so the file would never be put on the disk.</exception>
    private void NoteSteps(string path, string json)
    {
        lock (_steppedGate)
        {
            if (_formsWritten)
                throw new InvalidOperationException($"The data file {path}, which holds steps, was given after the steps' forms were written.");
            _stepped.TryAdd(path, json);
        }
    }

    /// <summary>
    /// Writes its form on every step that has one, once the names are known: of the steps of each data file kept, the
    /// file's own (<c>steps</c>) and those of each of its timelines (<c>timelines/*/steps</c>). A step goes by its
    /// picture, or by its first piece's where it shows pieces. A step given no form is left as it was given. Each file
    /// kept is put on the disk then, once, as it was given where none of its steps has a form.
    /// </summary>
    /// <param name="shown">Each name, the id of the file that holds what it shows, and the turn that makes it from the file.</param>
    private void WriteStepForms(IReadOnlyList<(string Name, string Id, PictureTurn FromFile, (int Width, int Height) Size)> shown)
    {
        // The names that show one stored picture the same way round, as the game finds them: in order of name.
        var twins = new Dictionary<string, string[]>(StringComparer.Ordinal);
        foreach (IGrouping<(string Id, PictureTurn FromFile), string> sharing in shown.GroupBy(each => (each.Id, each.FromFile), each => each.Name))
        {
            string[] names = [.. sharing.OrderBy(name => name, StringComparer.Ordinal)];
            foreach (string name in names)
                twins[name] = names;
        }

        KeyValuePair<string, string>[] stepped;
        lock (_steppedGate)
        {
            _formsWritten = true;
            stepped = [.. _stepped];
        }

        foreach ((string path, string json) in stepped.OrderBy(each => each.Key, StringComparer.Ordinal))
        {
            Task<string> made;
            TaskCompletionSource onDisk;
            lock (_writtenGate)
            {
                made = _written[path].Made;
                if (!_heldWrites.Remove(path, out onDisk!))
                    throw new InvalidOperationException($"The data file {path}, which holds steps, was not held from the disk for its steps' forms.");
            }

            // Its making, and that of every file given again at its path, must have agreed before it is put on the disk.
            made.GetAwaiter().GetResult();
            byte[] text = Encoding.UTF8.GetBytes(json);
            List<(int End, string Form)> forms = StepFormsOf(path, text, twins);
            Put(path, forms.Count > 0 ? WithForms(text, forms) : text, onDisk);
        }
    }

    /// <summary>
    /// The form of each step of the data file <paramref name="path"/> that has one, with where the step's object closes
    /// in <paramref name="text"/>, in the order the steps stand in the file.
    /// </summary>
    /// <param name="path">The file's path within the tree, whose name without its ending is the name of the timeline of its own steps.</param>
    /// <param name="text">The file's whole text, in UTF-8.</param>
    /// <param name="twins">Every name that shows each picture's stored image the same way round, in order of name; a name not in it shows what no other does.</param>
    private static List<(int End, string Form)> StepFormsOf(string path, byte[] text, Dictionary<string, string[]> twins)
    {
        var found = new List<(int End, string Form)>();
        var reader = new Utf8JsonReader(text);
        if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
            return found;
        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            string key = reader.GetString()!;
            reader.Read();
            if (key == "steps" && reader.TokenType == JsonTokenType.StartArray)
            {
                ReadSteps(ref reader, Path.GetFileNameWithoutExtension(path), path, twins, found);
            }
            else if (key == "timelines" && reader.TokenType == JsonTokenType.StartObject)
            {
                while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
                {
                    string timeline = reader.GetString()!;
                    reader.Read();
                    if (reader.TokenType != JsonTokenType.StartObject)
                    {
                        reader.Skip();
                        continue;
                    }

                    while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
                    {
                        bool steps = reader.ValueTextEquals("steps"u8);
                        reader.Read();
                        if (steps && reader.TokenType == JsonTokenType.StartArray)
                            ReadSteps(ref reader, timeline, path, twins, found);
                        else
                            reader.Skip();
                    }
                }
            }
            else
            {
                reader.Skip();
            }
        }

        return found;
    }

    /// <summary>Reads the steps <paramref name="reader"/> stands at the opening of, to their close, adding the form of each that has one to <paramref name="found"/>.</summary>
    /// <param name="reader">The file's reader, at the array of steps.</param>
    /// <param name="timeline">The name of the timeline the steps are of.</param>
    /// <param name="file">The path of the data file they are in.</param>
    /// <param name="twins">Every name that shows each picture's stored image the same way round.</param>
    /// <param name="found">Given each step's form and where its object closes. A step that says its form already is passed over.</param>
    private static void ReadSteps(ref Utf8JsonReader reader, string timeline, string file, Dictionary<string, string[]> twins, List<(int End, string Form)> found)
    {
        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                reader.Skip();
                continue;
            }

            string? picture = null;
            string? firstPiece = null;
            bool saysForm = false;
            while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
            {
                string key = reader.GetString()!;
                reader.Read();
                if (key == "picture" && reader.TokenType == JsonTokenType.String)
                {
                    picture = reader.GetString();
                }
                else if (key == "pieces" && reader.TokenType == JsonTokenType.StartArray)
                {
                    firstPiece = FirstPiecePicture(ref reader);
                }
                else
                {
                    saysForm |= key == "form";
                    reader.Skip();
                }
            }

            // The reader stands at the brace that closes the step.
            int end = checked((int)reader.TokenStartIndex);
            string? shown = string.IsNullOrEmpty(picture) ? firstPiece : picture;
            if (saysForm || string.IsNullOrEmpty(shown))
                continue;
            if (StepForms.Of(shown, timeline, file, twins.GetValueOrDefault(shown) ?? [shown]) is { } form)
                found.Add((end, form));
        }
    }

    /// <summary>The picture of the first of the pieces <paramref name="reader"/> stands at the opening of, read to their close; null where there is no piece or it names none.</summary>
    /// <param name="reader">The file's reader, at the array of a step's pieces.</param>
    private static string? FirstPiecePicture(ref Utf8JsonReader reader)
    {
        string? picture = null;
        bool first = true;
        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            if (first && reader.TokenType == JsonTokenType.StartObject)
            {
                while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
                {
                    bool names = reader.ValueTextEquals("picture"u8);
                    reader.Read();
                    if (names && reader.TokenType == JsonTokenType.String)
                        picture = reader.GetString();
                    else
                        reader.Skip();
                }
            }
            else
            {
                reader.Skip();
            }

            first = false;
        }

        return picture;
    }

    /// <summary>
    /// The data file <paramref name="text"/> with each of <paramref name="forms"/> written as the last value of its
    /// step, <c>form</c>, as the file's writer would have written it there (<c>Engine.Json.JsonWriter</c>):
    /// on a line of its own, indented as the step's other values are, in a file laid out in lines, and with no space in
    /// one written on one line. Nothing else of the file is changed.
    /// </summary>
    /// <param name="text">The file's whole text, in UTF-8.</param>
    /// <param name="forms">Each form and where its step's object closes, in the file's order; every step holds a value already, its picture or its pieces.</param>
    private static byte[] WithForms(byte[] text, List<(int End, string Form)> forms)
    {
        using var written = new MemoryStream(text.Length + (forms.Count * 64));
        int from = 0;
        foreach ((int end, string form) in forms)
        {
            // What stands between the step's last value and its closing brace: a new line and the brace's indent in a
            // file laid out in lines, nothing in one written on one line.
            int last = end;
            while (last > from && text[last - 1] is 0x20 or 0x0A or 0x0D or 0x09)
                last--;
            int newLine = Array.LastIndexOf(text, (byte)'\n', end - 1, end - last);
            var value = new global::Engine.Json.JsonWriter(indented: false);
            value.String(form);
            string member = newLine < 0
                ? $",\"form\":{value}"
                : $",\n{new string(' ', end - newLine + 1)}\"form\": {value}";
            written.Write(text, from, last - from);
            written.Write(Encoding.UTF8.GetBytes(member));
            from = last;
        }

        written.Write(text, from, text.Length - from);
        return written.ToArray();
    }
}
