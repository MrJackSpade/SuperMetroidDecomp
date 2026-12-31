using Engine.Looks;
using Engine.Tests;
using Engine.World;
using Godot;

namespace Game.Tests;

/// <summary>A look of a mod's or the game's as it is shown, whose pens and passes a check reads (<see cref="LookReading"/>).</summary>
/// <param name="Node">What it is shown under.</param>
public sealed record ShownLook(Node Node)
{
    /// <summary>The look whose data is at <paramref name="file"/>, made for <paramref name="room"/>; the check fails where there is none.</summary>
    /// <param name="room">The room, which need not be in play still.</param>
    /// <param name="file">The look's data file, by its path among the assets, such as <c>looks/mist/look.json</c>.</param>
    public static ShownLook In(Room room, string file) =>
        FoundIn(room, file) ?? throw new CheckFailedException($"the room has no look {file}, but {string.Join(", ", AllIn(room).Select(static look => look.File))}");

    /// <summary>The look whose data is at <paramref name="file"/>, made for <paramref name="room"/>, or null where there is none.</summary>
    /// <param name="room">The room.</param>
    /// <param name="file">The look's data file, as <see cref="In"/> takes it.</param>
    public static ShownLook? FoundIn(Room room, string file) => AllIn(room).FirstOrDefault(look => look.File == file) is { } found ? new ShownLook(found) : null;

    /// <summary>Every look made for a room, a mod's or the game's.</summary>
    /// <param name="room">The room.</param>
    private static IEnumerable<LiveLook> AllIn(Room room) => room.FindChildren("*", "", recursive: true, owned: false).OfType<LiveLook>();

    /// <summary>The pen named <paramref name="name"/> in the look; the check fails where it has none.</summary>
    /// <param name="name">The pen's name in the look's data.</param>
    public LookPen Pen(string name) => Named<LookPen>(name, "pen");

    /// <summary>The pass named <paramref name="name"/> in the look; the check fails where it has none.</summary>
    /// <param name="name">The pass's name in the look's data.</param>
    public LookPass Pass(string name) => Named<LookPass>(name, "pass");

    /// <summary>The names of the look's passes, in order.</summary>
    public IReadOnlyList<string> Passes => NamesOf<LookPass>();

    /// <summary>Counts none of the pictures of any of the look's passes as drawn (<see cref="LookReading.ForgetPictures"/>).</summary>
    public void ForgetPictures()
    {
        foreach (string pass in Passes)
            Pass(pass).ForgetPictures();
    }

    /// <summary>The part of the look of one kind and name, at whatever depth it lies.</summary>
    /// <typeparam name="T">The kind of part.</typeparam>
    /// <param name="name">Its name in the look's data.</param>
    /// <param name="what">The kind in a word, which a failure says.</param>
    private T Named<T>(string name, string what)
        where T : Node =>
        Node.FindChild(name, recursive: true, owned: false) as T
            ?? throw new CheckFailedException($"the look {Node.Name} has no {what} \"{name}\", but {string.Join(", ", NamesOf<T>())}");

    /// <summary>The names of the parts of one kind.</summary>
    /// <typeparam name="T">The kind of part.</typeparam>
    private string[] NamesOf<T>()
        where T : Node =>
        [.. Node.FindChildren("*", "", recursive: true, owned: false).OfType<T>().Select(static part => part.Name.ToString()).Order(StringComparer.Ordinal)];
}

/// <summary>What a check reads of a look's pens and passes.</summary>
public static class LookReading
{
    /// <summary>The value the pen's shader was last given; nil for one never given.</summary>
    /// <param name="pen">A pen that draws with a shader.</param>
    /// <param name="name">The name the shader knows the value by.</param>
    public static Variant Given(this LookPen pen, string name) =>
        ((pen ?? throw new ArgumentNullException(nameof(pen))).Material as ShaderMaterial ?? throw new CheckFailedException($"the pen {pen.Name} draws with no shader")).GetShaderParameter(name);

    /// <summary>The value the pass's shaders were last given; nil for one never given.</summary>
    /// <param name="pass">The pass; its first picture's shader is read, as standing for them all.</param>
    /// <param name="name">The name the shader knows the value by.</param>
    public static Variant Given(this LookPass pass, string name) =>
        ((ShaderMaterial)(pass ?? throw new ArgumentNullException(nameof(pass))).GetChild<SubViewport>(0).GetNode<ColorRect>("Cells").Material).GetShaderParameter(name);

    /// <summary>Counts none of the pass's pictures as drawn, so that those the next frame draws can be counted (<see cref="PicturesDrawn"/>).</summary>
    /// <param name="pass">The pass.</param>
    public static void ForgetPictures(this LookPass pass)
    {
        foreach (SubViewport picture in PicturesOf(pass))
            picture.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
    }

    /// <summary>How many of the pass's pictures have been asked to be drawn since they were forgotten (<see cref="ForgetPictures"/>).</summary>
    /// <param name="pass">The pass.</param>
    public static int PicturesDrawn(this LookPass pass) => PicturesOf(pass).Count(static picture => picture.RenderTargetUpdateMode == SubViewport.UpdateMode.Once);

    /// <summary>The pictures a pass draws, one after another.</summary>
    /// <param name="pass">The pass.</param>
    private static IEnumerable<SubViewport> PicturesOf(LookPass pass) => pass.GetChildren().OfType<SubViewport>();
}
