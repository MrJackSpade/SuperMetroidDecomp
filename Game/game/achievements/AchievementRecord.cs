using System.Text.Json;
using System.Text.Json.Nodes;
using Engine.Core;

namespace Game.Achievements;

/// <summary>
/// What the achievements keep of the game in one save slot beyond what its save holds (#5971): the order Ridley, Draygon,
/// Phantoon and Kraid were seen defeated in, which a save does not keep, and the species of enemy seen killed. Kept in the
/// device's folder of the player's files (<see cref="File"/>), each slot's under its number, and forgotten as a new game begins
/// in the slot: the achievements count only in a game RecompLauncher started, which keeps all the player's files, the saves
/// among them, in the one folder it names.
/// </summary>
internal sealed class AchievementRecord
{
    /// <summary>The file the records are kept in.</summary>
    public const string File = "achievements.json";

    /// <summary>The field a slot's defeats in order are kept under.</summary>
    private const string DefeatsField = "defeated_in_order";

    /// <summary>The field a slot's species killed are kept under.</summary>
    private const string SpeciesField = "species_killed";

    /// <summary>The slot's number.</summary>
    private readonly int _slot;

    /// <summary>The bosses seen defeated, in the order they were.</summary>
    private readonly List<string> _defeatedInOrder;

    /// <summary>The species of enemy seen killed, by their data files.</summary>
    private readonly HashSet<string> _speciesKilled;

    /// <summary>A slot's record.</summary>
    private AchievementRecord(int slot, List<string> defeatedInOrder, HashSet<string> speciesKilled) =>
        (_slot, _defeatedInOrder, _speciesKilled) = (slot, defeatedInOrder, speciesKilled);

    /// <summary>The bosses seen defeated, in the order they were.</summary>
    public IReadOnlyList<string> DefeatedInOrder => _defeatedInOrder;

    /// <summary>The species of enemy seen killed.</summary>
    public IReadOnlySet<string> SpeciesKilled => _speciesKilled;

    /// <summary>The record of <paramref name="slot"/>'s game, as kept; an empty one where none is.</summary>
    /// <param name="slot">The slot's number.</param>
    /// <exception cref="InvalidDataException">The file is not the records this writes.</exception>
    public static AchievementRecord Of(int slot)
    {
        JsonObject? kept = Read()[Key(slot)] as JsonObject;
        return new AchievementRecord(
            slot,
            [.. Texts(kept?[DefeatsField])],
            new HashSet<string>(Texts(kept?[SpeciesField]), StringComparer.Ordinal));
    }

    /// <summary>Keeps that <paramref name="boss"/> was seen defeated, after those before it.</summary>
    /// <param name="boss">The boss's name.</param>
    public void Defeated(string boss)
    {
        if (_defeatedInOrder.Contains(boss))
            return;
        _defeatedInOrder.Add(boss);
        Write();
    }

    /// <summary>Keeps that an enemy of <paramref name="species"/> was seen killed.</summary>
    /// <param name="species">Its data file.</param>
    public void Killed(string species)
    {
        if (_speciesKilled.Add(species))
            Write();
    }

    /// <summary>Forgets all of it, as a new game begins in the slot.</summary>
    public void Forget()
    {
        if (_defeatedInOrder.Count == 0 && _speciesKilled.Count == 0)
            return;
        _defeatedInOrder.Clear();
        _speciesKilled.Clear();
        Write();
    }

    /// <summary>Writes this slot's record into the file, keeping the other slots'.</summary>
    private void Write()
    {
        JsonObject all = Read();
        all[Key(_slot)] = new JsonObject
        {
            [DefeatsField] = new JsonArray([.. _defeatedInOrder.Select(boss => (JsonNode)boss)]),
            [SpeciesField] = new JsonArray([.. _speciesKilled.Order(StringComparer.Ordinal).Select(species => (JsonNode)species)]),
        };
        string path = PlayerFiles.PathOf(File);
        Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");
        System.IO.File.WriteAllText(path, all.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
    }

    /// <summary>Every slot's record, as kept; none where there is no file.</summary>
    /// <exception cref="InvalidDataException">The file is not a JSON object.</exception>
    private static JsonObject Read()
    {
        string path = PlayerFiles.PathOf(File);
        if (!System.IO.File.Exists(path))
            return [];
        return JsonNode.Parse(System.IO.File.ReadAllText(path)) as JsonObject
            ?? throw new InvalidDataException($"The achievements' records in \"{path}\" are not a JSON object.");
    }

    /// <summary>The texts of a list of them; none for none.</summary>
    /// <param name="node">The list.</param>
    /// <exception cref="InvalidDataException">It is not a list of texts.</exception>
    private static IEnumerable<string> Texts(JsonNode? node) => node switch
    {
        null => [],
        JsonArray list => list.Select(each => each?.GetValue<string>()
            ?? throw new InvalidDataException("An achievements' record holds an empty entry.")),
        _ => throw new InvalidDataException("An achievements' record holds something that is not a list."),
    };

    /// <summary>The name a slot's record is kept under.</summary>
    /// <param name="slot">The slot's number.</param>
    private static string Key(int slot) => $"slot_{slot.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
}
