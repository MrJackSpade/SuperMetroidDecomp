using System.Collections;
using System.Reflection;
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

    /// <summary>The names of the look's pens, in order.</summary>
    public IReadOnlyList<string> Pens => NamesOf<LookPen>();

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

/// <summary>One thing a look had drawn with a pen in the frame drawn last.</summary>
/// <param name="Picture">The picture drawn; null for a rectangle or a letter.</param>
/// <param name="Letter">The letter drawn; empty for a rectangle or a picture.</param>
/// <param name="To">Where it is drawn, in the room's pixels; for a letter, where its foot begins, with no size.</param>
/// <param name="From">The part of the picture drawn, in its own pixels; empty for what is none.</param>
/// <param name="Colour">The colour it is filled with or tinted in.</param>
/// <param name="Carried">The values it carries to the pen's shader, by name; empty for none.</param>
public readonly record struct DrawnByPen(Texture2D? Picture, string Letter, Rect2 To, Rect2 From, Color Colour, IReadOnlyDictionary<string, Variant> Carried)
{
    /// <summary>Whether another is the same thing drawn the same way, carrying the same values.</summary>
    /// <param name="other">The other.</param>
    public bool Equals(DrawnByPen other) =>
        (Picture, Letter, To, From, Colour) == (other.Picture, other.Letter, other.To, other.From, other.Colour) && Told(Carried).SequenceEqual(Told(other.Carried));

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Picture, Letter, To, From, Colour);

    /// <summary>The values carried as words, by name in order.</summary>
    /// <param name="carried">The values.</param>
    private static IEnumerable<string> Told(IReadOnlyDictionary<string, Variant> carried) =>
        carried.Select(static value => $"{value.Key} {value.Value}").Order(StringComparer.Ordinal);
}

/// <summary>One bit a look threw.</summary>
/// <param name="At">Where it is, in the room's pixels, its sway left out.</param>
/// <param name="Life">How many updates it lives.</param>
/// <param name="Wait">How many more updates it waits, unseen, before it is thrown.</param>
/// <param name="Colours">The colours it cools through, the first as it is thrown.</param>
public readonly record struct ThrownBit(Vector2 At, int Life, int Wait, IReadOnlyList<Color> Colours)
{
    /// <summary>The bits of one kind the looks of <paramref name="room"/> have thrown and not yet let go, each look's in the order they were thrown, those still waiting among them.</summary>
    /// <param name="room">The room.</param>
    /// <param name="kind">The bits' name in the look, such as <c>spark</c>; one never thrown gives none.</param>
    public static IReadOnlyList<ThrownBit> In(Room room, string kind) =>
    [
        .. room.FindChildren("*", "", recursive: true, owned: false).OfType<LookBits>().Where(bits => bits.Name == "Bits_" + kind).SelectMany(static bits => LookReading.ListOf(bits, "_bits")).Select(static bit =>
            new ThrownBit(LookReading.Read<Vector2>(bit, "At"), LookReading.Read<int>(bit, "Life"), LookReading.Read<int>(bit, "Wait"), LookReading.Read<Color[]>(bit, "Colours"))),
    ];
}

/// <summary>
/// What a check reads of a look's pens and passes. What the engine keeps to itself of them is read here alone, so that a change
/// to it is one change to the checks; a name that is gone fails the check by that name.
/// </summary>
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

    /// <summary>Everything drawn with the pen in the frame drawn last, in order.</summary>
    /// <param name="pen">The pen, after the frame (<see cref="PlayedGame.DrawFrame"/>).</param>
    public static IReadOnlyList<DrawnByPen> Drawn(this LookPen pen) =>
    [
        .. ListOf(pen, "_drawn").Select(static drawn =>
        {
            IReadOnlyDictionary<string, Variant> carried = (Read<IReadOnlyList<(StringName Name, Variant Value)>?>(drawn, "Carried") ?? []).ToDictionary(static value => value.Name.ToString(), static value => value.Value);
            return drawn.GetType().Name switch
            {
                "DrawnRect" => new DrawnByPen(null, "", Read<Rect2>(drawn, "Rect"), default, Read<Color>(drawn, "Colour"), carried),
                "DrawnPicture" => new DrawnByPen(Read<Texture2D>(drawn, "Picture"), "", Read<Rect2>(drawn, "To"), Read<Rect2>(drawn, "From"), Read<Color>(drawn, "Tint"), carried),
                "DrawnGlyph" => new DrawnByPen(null, Read<string>(drawn, "Character"), new Rect2(Read<Vector2>(drawn, "Baseline"), default), default, Read<Color>(drawn, "Tint"), carried),
                string kind => throw new CheckFailedException($"a pen draws a {kind}, which the checks do not read"),
            };
        }),
    ];

    /// <summary>How many lights the pen was asked for in the frame drawn last.</summary>
    /// <param name="pen">The pen; one never asked for a light counts none.</param>
    public static int LightsAsked(this LookPen pen) => Read<LookLights?>(pen, "_lights") is { } lights ? Read<int>(lights, "_asked") : 0;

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

    /// <summary>Everything in a list the engine keeps to itself.</summary>
    /// <param name="of">What keeps it.</param>
    /// <param name="name">The list's name in the code.</param>
    internal static IEnumerable<object> ListOf(object of, string name) => Read<IEnumerable>(of, name).Cast<object>();

    /// <summary>A field or property, whoever may see it.</summary>
    /// <typeparam name="T">What it holds.</typeparam>
    /// <param name="of">What has it.</param>
    /// <param name="name">Its name in the code; the check fails where there is none of it.</param>
    internal static T Read<T>(object of, string name)
    {
        const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        // What a kind it is made from keeps to itself is found on that kind alone.
        for (Type? type = of.GetType(); type is not null; type = type.BaseType)
        {
            if (type.GetField(name, Any) is { } field)
                return (T)field.GetValue(of)!;
            if (type.GetProperty(name, Any) is { } property)
                return (T)property.GetValue(of)!;
        }

        throw new CheckFailedException($"{of.GetType().Name} has no {name}, which the checks read");
    }
}
