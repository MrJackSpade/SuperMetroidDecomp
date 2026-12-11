using Engine.Content;
using Engine.Core;
using Engine.Shared;

namespace Engine.Tests.Core;

/// <summary>
/// Checks of RecompLauncher's setup step (#4672): what it makes, keeps and prints for the launcher, from a stand-in
/// maker that writes one file.
/// </summary>
public sealed class AssetsPreparationChecks
{
    [Check]
    public void AFileGivenIsKeptAndMadeFromWithTheLaunchersProgressLines()
    {
        using var place = new Place();
        string rom = place.File("rom.bin", [1, 2, 3]);

        (int code, string[] lines) = place.Run("--prepare", $"--source={rom}");

        Expect.Equal(0, code);
        Expect.True(File.Exists(Path.Combine(place.Assets.Folder, "made.txt")));
        Expect.Equal("v1", File.ReadAllText(place.Assets.MadeFile));
        Expect.True(place.Assets.Keeps([1, 2, 3]));
        Expect.Equal("progress 0.000 Reading: 0 of 2", lines[0]);
        Expect.Equal("progress 0.500 Reading: 1 of 2", lines[1]);
        Expect.Equal("progress 1 The game's assets are made.", lines[^1]);
    }

    [Check]
    public void AssetsOfThisVersionMadeFromTheSameFileAreAlreadyBuilt()
    {
        using var place = new Place();
        string rom = place.File("rom.bin", [1, 2, 3]);
        place.Run("--prepare", $"--source={rom}");

        (int code, string[] lines) = place.Run("--prepare", $"--source={rom}");

        Expect.Equal(0, code);
        Expect.Equal(1, place.Maker.Makings);
        Expect.Equal("progress 1 Already built", lines.Single());
    }

    [Check]
    public void AnotherFileIsMadeFromAgain()
    {
        using var place = new Place();
        place.Run("--prepare", $"--source={place.File("rom.bin", [1, 2, 3])}");

        (int code, _) = place.Run("--prepare", $"--source={place.File("other.bin", [4, 5])}");

        Expect.Equal(0, code);
        Expect.Equal(2, place.Maker.Makings);
        Expect.True(place.Assets.Keeps([4, 5]));
    }

    [Check]
    public void WithNoFileGivenTheKeptOneIsMadeFromWhenTheAssetsAreAnotherVersions()
    {
        using var place = new Place();
        place.Run("--prepare", $"--source={place.File("rom.bin", [1, 2, 3])}");
        File.WriteAllText(place.Assets.MadeFile, "v0");

        (int code, string[] lines) = place.Run("--prepare");

        Expect.Equal(0, code);
        Expect.Equal(2, place.Maker.Makings);
        Expect.Equal("v1", File.ReadAllText(place.Assets.MadeFile));
        Expect.Equal("progress 1 The game's assets are made.", lines[^1]);
    }

    [Check]
    public void WithNoFileGivenAndNoneKeptTheLauncherIsAskedForOne()
    {
        using var place = new Place();

        (int code, string[] lines) = place.Run("--prepare");

        Expect.Equal(1, code);
        Expect.Equal("wrong-input game No file was given to make the game's assets from, and none is kept.", lines.Single());
    }

    [Check]
    public void AFileTheMakerCannotMakeFromIsTheLaunchersWrongInputAndIsNotKept()
    {
        using var place = new Place();
        place.Maker.Wrong = "This file is not the supported ROM.";

        (int code, string[] lines) = place.Run("--prepare", $"--source={place.File("rom.bin", [1, 2, 3])}");

        Expect.Equal(1, code);
        Expect.Equal("wrong-input game This file is not the supported ROM.", lines[^1]);
        Expect.False(place.Assets.HasSource);
        Expect.False(File.Exists(place.Assets.MadeFile));
    }

    [Check]
    public void AnyOtherFailureIsWrittenInFullAndItsReasonPrintedLast()
    {
        using var place = new Place();
        place.Maker.Failure = "The disk is full.";

        (int code, string[] lines) = place.Run("--prepare", $"--source={place.File("rom.bin", [1, 2, 3])}");

        Expect.Equal(1, code);
        Expect.Equal("The game's assets could not be made: The disk is full.", lines[^1]);
        Expect.True(place.Errors.Contains("System.IO.IOException: The disk is full.", StringComparison.Ordinal));
        Expect.True(place.Assets.HasSource);
        Expect.False(File.Exists(place.Assets.MadeFile));
    }

    /// <summary>
    /// Before the assets are made again, the player's tracks put in them by the old guide are moved to the same places in
    /// the player's folder, which the making does not touch (#4861); the assets' own files are left to the making.
    /// </summary>
    [Check]
    public void ThePlayersTracksAreMovedOutOfTheAssetsBeforeTheyAreMadeAgain()
    {
        using var place = new Place();
        place.Run("--prepare", $"--source={place.File("rom.bin", [1, 2, 3])}");
        place.InAssets("music/hum.pcm", [7, 7]);
        place.InAssets("music/samus_theme_upper_crateria/samus_theme.wav", [8]);
        place.InAssets("music/hum.ogg", [9]);

        (int code, _) = place.Run("--prepare", $"--source={place.File("other.bin", [4, 5])}");

        Expect.Equal(0, code);
        Expect.True(File.ReadAllBytes(Path.Combine(place.Assets.PlayersFolder, "music/hum.pcm")).SequenceEqual(new byte[] { 7, 7 }), "the track was moved to the player's folder");
        Expect.True(File.ReadAllBytes(Path.Combine(place.Assets.PlayersFolder, "music/samus_theme_upper_crateria/samus_theme.wav")).SequenceEqual(new byte[] { 8 }), "a track in a folder was moved to the same folder");
        Expect.False(File.Exists(Path.Combine(place.Assets.Folder, "music/hum.pcm")), "the track left the assets");
        Expect.True(File.Exists(Path.Combine(place.Assets.Folder, "music/hum.ogg")), "the assets' own music is the making's");
        Expect.False(File.Exists(Path.Combine(place.Assets.PlayersFolder, "music/hum.ogg")), "nothing but the player's tracks moved");
    }

    /// <summary>A track whose place in the player's folder holds another file stops the making, which would delete it (#4861).</summary>
    [Check]
    public void ATrackWhosePlaceHoldsAnotherFileStopsTheMaking()
    {
        using var place = new Place();
        place.Run("--prepare", $"--source={place.File("rom.bin", [1, 2, 3])}");
        place.InAssets("music/hum.pcm", [7, 7]);
        Directory.CreateDirectory(Path.Combine(place.Assets.PlayersFolder, "music"));
        File.WriteAllBytes(Path.Combine(place.Assets.PlayersFolder, "music/hum.pcm"), [6]);

        (int code, _) = place.Run("--prepare", $"--source={place.File("other.bin", [4, 5])}");

        Expect.Equal(1, code);
        Expect.True(File.Exists(Path.Combine(place.Assets.Folder, "music/hum.pcm")), "the track was left where it was");
        Expect.Equal(1, place.Maker.Makings);
    }

    [Check]
    public void OnlyTheGamesOwnFlagAsksForTheStep()
    {
        Expect.True(AssetsPreparation.IsAsked(["--prepare", "--source=x"]));
        Expect.False(AssetsPreparation.IsAsked(["--source=x"]));
        Expect.False(AssetsPreparation.IsAsked([]));
    }

    /// <summary>A folder of assets made by a <see cref="StandInMaker"/>, and the step run on it.</summary>
    private sealed class Place : IDisposable
    {
        private readonly string _root = Path.Combine(Path.GetTempPath(), "engine-checks", Guid.NewGuid().ToString("N"));

        public Place()
        {
            Directory.CreateDirectory(_root);
            Assets = new InstalledAssets(Maker, Path.Combine(_root, "assets"), Path.Combine(_root, "player"));
        }

        public StandInMaker Maker { get; } = new();

        public InstalledAssets Assets { get; }

        /// <summary>What the last run wrote to the error stream.</summary>
        public string Errors { get; private set; } = "";

        /// <summary>Writes a file at <paramref name="path"/> within the assets, as a player put their track there by the old guide.</summary>
        public void InAssets(string path, byte[] bytes)
        {
            string file = Path.Combine(Assets.Folder, path);
            Directory.CreateDirectory(Path.GetDirectoryName(file) ?? Assets.Folder);
            System.IO.File.WriteAllBytes(file, bytes);
        }

        public string File(string name, byte[] bytes)
        {
            string path = Path.Combine(_root, name);
            System.IO.File.WriteAllBytes(path, bytes);
            return path;
        }

        public (int Code, string[] Lines) Run(params string[] arguments)
        {
            using var output = new StringWriter();
            using var errors = new StringWriter();
            int code = AssetsPreparation.Run(Assets, Maker.Words(new LayeredSettings(new Dictionary<string, string>())), arguments, output, errors);
            Errors = errors.ToString();
            return (code, output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
        }

        public void Dispose() => Directory.Delete(_root, recursive: true);
    }

    /// <summary>Makes one file, reporting two steps of reading, or fails as it is told to.</summary>
    private sealed class StandInMaker : AssetsMaker
    {
        public override IReadOnlyList<string> Filters => ["*.bin"];

        public override string Version => "v1";

        /// <summary>How many times it has made the assets.</summary>
        public int Makings { get; private set; }

        /// <summary>When set, the file it is given is not one it makes from, for this reason.</summary>
        public string? Wrong { get; set; }

        /// <summary>When set, the making fails for this reason.</summary>
        public string? Failure { get; set; }

        /// <summary>The setup's words in English, whatever the settings.</summary>
        public override GameText Words(LayeredSettings settings) => GameText.Read("the stand-in maker's words", new Rebirth.Json.JsonReader(
            """
            {
              "assets_no_file_at": "There is no file at {path}.",
              "assets_empty_file": "The file at {path} is empty.",
              "assets_nothing_kept": "No file was given to make the game's assets from, and none is kept.",
              "assets_made": "The game's assets are made.",
              "assets_failed_because": "The game's assets could not be made: {reason}"
            }
            """));

        public override void Make(string source, string folder, GameText words, IProgress<MakingProgress> steps)
        {
            if (Wrong is not null)
                throw new WrongSourceException(Wrong);
            if (Failure is not null)
                throw new IOException(Failure);
            steps.Report(new MakingProgress("Reading", 0, "0 of 2"));
            steps.Report(new MakingProgress("Reading", 0.001f, "0 of 2"));
            steps.Report(new MakingProgress("Reading", 0.5f, "1 of 2"));
            Directory.CreateDirectory(folder);
            File.WriteAllBytes(Path.Combine(folder, "made.txt"), File.ReadAllBytes(source));
            Makings++;
        }
    }
}
