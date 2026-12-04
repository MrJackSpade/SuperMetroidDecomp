using System.Globalization;
using System.Text;

namespace Game.Filters;

/// <summary>How a texture is wrapped beyond its edges, as RetroArch's presets name the ways.</summary>
public enum TextureWrap
{
    /// <summary>Beyond its edges it is transparent black: RetroArch's default.</summary>
    ClampToBorder,

    /// <summary>Beyond its edges it is its edge.</summary>
    ClampToEdge,

    Repeat,

    /// <summary>Repeated, every other copy mirrored.</summary>
    MirroredRepeat,
}

/// <summary>How a sampler of a pass reads its texture: smoothed between texels or not, its wrapping, and whether it reads a smaller copy for a lower level.</summary>
public sealed record SamplerLook(bool Linear, TextureWrap Wrap, bool Mipmap);

/// <summary>What a vertex stage's input attribute is given: RetroArch gives each of its attributes a meaning by its name or location.</summary>
public enum AttributeValue
{
    /// <summary>The vertex's position: (x, y, 0, 1) across the quad.</summary>
    Position,

    /// <summary>The vertex's texture coordinate across the quad, (0, 0) at its top left.</summary>
    TexCoord,

    /// <summary>The vertex's colour, which RetroArch draws white.</summary>
    White,

    /// <summary>An attribute RetroArch gives nothing, which GL reads as (0, 0, 0, 1).</summary>
    Unset,
}

/// <summary>A uniform of a written pass: its name in the shader as RetroArch knows it, the name Godot's shader gives it, and its type.</summary>
public sealed record PassUniform(string Name, string WrittenAs, GlslType Type);

/// <summary>A pass written as a Godot shader: its code and its uniforms.</summary>
public sealed record GodotPassShader(string Code, IReadOnlyList<PassUniform> Uniforms);

/// <summary>
/// Writes one pass of a RetroArch shader, its vertex and fragment stages checked, as one Godot canvas-item shader: the
/// vertex stage run in <c>vertex()</c> and the fragment stage in <c>fragment()</c>, each stage's names kept apart by a
/// prefix, its variables of the top level that Godot's shaders cannot hold passed to the functions that use them, and
/// what Godot has none of (texture reads at an offset, wrapping by mirror or border, swizzles of scalars, constructors
/// from mixed components) written in what it has.
/// </summary>
public sealed class GodotShaderWriter
{
    /// <summary>The uniform that holds the size in pixels of what the pass draws, which <c>gl_FragCoord</c> is made from.</summary>
    public const string OutputPixelsUniform = "ra_output_pixels";

    /// <summary>The varying that carries the coordinate across what the pass draws, (0, 0) at its top left.</summary>
    private const string PlaceVarying = "ra_place";

    private readonly StringBuilder _code = new();

    /// <summary>The functions of the stage being written, in the order they must stand.</summary>
    private StringBuilder _functions = new();

    /// <summary>Each function written, by the looks of the samplers it takes, with the name it was written by.</summary>
    private readonly Dictionary<(GlslFunctionSymbol Function, string Looks), string> _specialized = [];

    /// <summary>How each sampler parameter of the function being written is read.</summary>
    private Dictionary<GlslVariable, SamplerLook> _samplerLooks = [];
    private readonly GlslProgram _vertex;
    private readonly GlslProgram _fragment;
    private readonly Func<string, SamplerLook> _lookOf;
    private readonly Dictionary<GlslFunctionSymbol, List<GlslVariable>> _needs = [];
    private readonly Dictionary<GlslVariable, string> _varyings = [];

    /// <summary>
    /// The parts each varying is passed in, by its name: a structure's each of its fields, down to the vectors and
    /// numbers, since Godot's shaders pass no structure between stages; anything else whole, by no path.
    /// </summary>
    private readonly Dictionary<string, List<(string Path, string Key, GlslType Type)>> _varyingParts = [];
    private int _locals;
    private bool _mirrors;
    private bool _borders;
    private bool _gathers;

    /// <summary>The type of the value each switch being written chooses by, innermost last.</summary>
    private readonly List<GlslType> _switches = [];

    /// <summary>How many for loops have been written whose start declares nothing.</summary>
    private int _loops;
    private int _indent;

    private GodotShaderWriter(GlslProgram vertex, GlslProgram fragment, Func<string, SamplerLook> lookOf)
    {
        _vertex = vertex;
        _fragment = fragment;
        _lookOf = lookOf;
    }

    /// <summary>
    /// The pass whose stages are <paramref name="vertex"/> and <paramref name="fragment"/>, written as a Godot shader:
    /// its varyings linked by location (the slang format) or by name, each sampler reading as <paramref name="lookOf"/>
    /// says for its name, each attribute given what <paramref name="attributeOf"/> says.
    /// </summary>
    /// <exception cref="GlslException">The pass uses what Godot's shaders cannot hold.</exception>
    public static GodotPassShader Write(GlslProgram vertex, GlslProgram fragment, bool byLocation, Func<string, SamplerLook> lookOf, Func<GlslVariable, AttributeValue> attributeOf)
    {
        ArgumentNullException.ThrowIfNull(vertex);
        ArgumentNullException.ThrowIfNull(fragment);
        ArgumentNullException.ThrowIfNull(lookOf);
        ArgumentNullException.ThrowIfNull(attributeOf);
        var writer = new GodotShaderWriter(vertex, fragment, lookOf);
        return writer.WriteAll(byLocation, attributeOf);
    }

    private GodotPassShader WriteAll(bool byLocation, Func<GlslVariable, AttributeValue> attributeOf)
    {
        List<PassUniform> uniforms = Uniforms();
        string[] varyings = LinkVaryings(byLocation);
        Name(_vertex, "vs_");
        Name(_fragment, "fs_");

        // The stages' own parts are written first, then the two entry points; the header, the uniforms, the varyings and
        // the helpers they turned out to need are put before them.
        var body = new StringBuilder();
        foreach (GlslProgram program in new[] { _vertex, _fragment })
            body.Append(Stage(program));
        body.Append(VertexEntry(attributeOf));
        body.Append(FragmentEntry());

        var head = new StringBuilder();
        head.Append("shader_type canvas_item;\nrender_mode unshaded, blend_disabled;\n\n");
        foreach (PassUniform uniform in uniforms)
            head.Append(UniformLine(uniform));
        head.Append(CultureInfo.InvariantCulture, $"uniform vec2 {OutputPixelsUniform};\n\n");
        foreach (string varying in varyings)
            head.Append(varying);
        head.Append(CultureInfo.InvariantCulture, $"varying vec2 {PlaceVarying};\n\n");
        if (_mirrors)
            head.Append("vec2 ra_mirror(vec2 c) {\n    vec2 m = mod(c, 2.0);\n    return mix(m, 2.0 - m, step(1.0, m));\n}\n\n");
        if (_borders)
            head.Append("bool ra_outside(vec2 c) {\n    return any(lessThan(c, vec2(0.0))) || any(greaterThan(c, vec2(1.0)));\n}\n\n");
        if (_gathers)
            head.Append(GatherHelper);
        return new GodotPassShader(head.Append(body).ToString(), uniforms);
    }

    /// <summary>Both stages' uniforms, each once by its name, each named for Godot's shader.</summary>
    private List<PassUniform> Uniforms()
    {
        var byName = new Dictionary<string, PassUniform>();
        var order = new List<PassUniform>();
        HashSet<GlslVariable> vertexUses = _vertex.UniformsUsed(), fragmentUses = _fragment.UniformsUsed();
        IEnumerable<GlslVariable> read = _vertex.Globals.Where(vertexUses.Contains).Concat(_fragment.Globals.Where(fragmentUses.Contains));
        foreach (GlslVariable variable in read)
        {
            if (byName.TryGetValue(variable.Name, out PassUniform? known))
            {
                if (known.Type != variable.Type)
                    throw new GlslException($"The uniform \"{variable.Name}\" is a {known.Type} in one stage and a {variable.Type} in the other.");
                variable.WrittenAs = known.WrittenAs;
                continue;
            }

            variable.WrittenAs = $"u_{variable.Name}";
            var uniform = new PassUniform(variable.Name, variable.WrittenAs, variable.Type);
            byName[variable.Name] = uniform;
            order.Add(uniform);
        }

        return order;
    }

    private string UniformLine(PassUniform uniform)
    {
        string array = uniform.Type.ArrayLength is { } length ? $"[{length}]" : "";
        if (uniform.Type.Shape != GlslShape.Sampler)
            return $"uniform {uniform.Type.Name} {uniform.WrittenAs}{array};\n";
        SamplerLook look = _lookOf(uniform.Name);
        string filter = (look.Linear ? "filter_linear" : "filter_nearest") + (look.Mipmap ? "_mipmap" : "");
        string repeat = look.Wrap == TextureWrap.Repeat ? "repeat_enable" : "repeat_disable";
        return $"uniform sampler2D {uniform.WrittenAs}{array} : {filter}, {repeat};\n";
    }

    /// <summary>
    /// Links the vertex stage's outputs to the fragment stage's inputs, by location or by name, each pair one varying of
    /// Godot's shader; returns the varyings' declarations.
    /// </summary>
    private string[] LinkVaryings(bool byLocation)
    {
        var declared = new Dictionary<string, (GlslType Type, bool Flat)>();
        var order = new List<string>();
        foreach (GlslVariable variable in _vertex.Globals.Concat(_fragment.Globals).Where(each => each.Storage == GlslStorage.Varying))
        {
            string key = byLocation
                ? $"v_loc{variable.Location ?? throw new GlslException($"The varying \"{variable.Name}\" has no location, which the slang format links them by.")}"
                : $"v_{variable.Name}";
            List<(string Path, string Key, GlslType Type)> parts = [];
            VaryingParts(variable, variable.Type, "", key, parts);
            if (_varyingParts.TryGetValue(key, out List<(string Path, string Key, GlslType Type)>? known))
            {
                if (!known.Select(part => (part.Path, part.Type)).SequenceEqual(parts.Select(part => (part.Path, part.Type))))
                    throw new GlslException($"The varying \"{variable.Name}\" is a {variable.Type} in one stage and another type in the other.");
            }
            else
            {
                _varyingParts[key] = parts;
                order.Add(key);
            }

            foreach ((_, string partKey, GlslType partType) in parts)
                declared[partKey] = (partType, (declared.TryGetValue(partKey, out (GlslType Type, bool Flat) was) && was.Flat) || variable.Flat || partType.IsInteger);
            _varyings[variable] = key;
        }

        return
        [
            .. order.SelectMany(key => _varyingParts[key]).Select(part =>
            {
                (GlslType type, bool flat) = declared[part.Key];
                string array = type.ArrayLength is { } length ? $"[{length}]" : "";
                return $"varying {(flat ? "flat " : "")}{type.Name} {part.Key}{array};\n";
            }),
        ];
    }

    /// <summary>The parts a varying of <paramref name="type"/> is passed in: itself, or each field of a structure in turn.</summary>
    private static void VaryingParts(GlslVariable variable, GlslType type, string path, string key, List<(string Path, string Key, GlslType Type)> parts)
    {
        if (type.Scalar == GlslScalar.Bool || type.Shape == GlslShape.Sampler || (type.Shape == GlslShape.Struct && type.IsArray))
            throw new GlslException($"The varying \"{variable.Name}\" holds a {type}, which Godot's shaders cannot pass between stages.");
        if (type.Shape != GlslShape.Struct)
        {
            parts.Add((path, key, type));
            return;
        }

        foreach ((string name, GlslType field) in type.Struct!.Fields)
            VaryingParts(variable, field, $"{path}.f_{name}", $"{key}_{name}", parts);
    }

    /// <summary>Lines that set each part of the varying <paramref name="key"/> from <paramref name="value"/>, a variable of its type, or to nought.</summary>
    private IEnumerable<string> PassVarying(string key, string? value) =>
        _varyingParts[key].Select(part => $"    {part.Key} = {(value is null ? Zero(part.Type) : value + part.Path)};\n");

    /// <summary>Lines that set each part of <paramref name="local"/>, a variable of the varying <paramref name="key"/>'s type, from the varying.</summary>
    private IEnumerable<string> TakeVarying(string key, string local) =>
        _varyingParts[key].Where(part => part.Path.Length > 0).Select(part => $"    {local}{part.Path} = {part.Key};\n");

    /// <summary>Names everything of <paramref name="program"/> for Godot's shader under <paramref name="prefix"/>, and works out what each function is passed.</summary>
    private void Name(GlslProgram program, string prefix)
    {
        foreach (GlslStructType structure in program.Structs)
            structure.WrittenAs = $"{prefix}S_{structure.Name}";
        foreach (GlslVariable variable in program.Globals)
        {
            variable.WrittenAs = variable.Storage switch
            {
                GlslStorage.Uniform => variable.WrittenAs,
                GlslStorage.GlobalConstant => $"{prefix}C_{variable.Name}",
                _ => $"{prefix}G_{variable.Name}",
            };
        }

        foreach (IGrouping<string, GlslFunctionSymbol> overloads in program.Functions.GroupBy(function => function.Name))
        {
            int index = 0;
            foreach (GlslFunctionSymbol function in overloads)
                function.WrittenAs = overloads.Count() == 1 ? $"{prefix}F_{function.Name}" : $"{prefix}F_{function.Name}_{index++}";
        }

        foreach (GlslFunctionSymbol function in program.Functions)
            Needs(function, program, []);
    }

    /// <summary>The variables of the top level <paramref name="function"/> uses, itself or through what it calls, in the order they were declared.</summary>
    private List<GlslVariable> Needs(GlslFunctionSymbol function, GlslProgram program, HashSet<GlslFunctionSymbol> visiting)
    {
        if (_needs.TryGetValue(function, out List<GlslVariable>? known))
            return known;
        if (!visiting.Add(function))
            throw new GlslException($"The function \"{function.Name}\" calls itself, which a shader cannot.");
        var used = new HashSet<GlslVariable>(function.Uses);
        foreach (GlslFunctionSymbol callee in function.Calls)
        {
            if (callee.Definition is null)
                throw new GlslException($"The function \"{callee.Name}\" is declared and never defined.");
            used.UnionWith(Needs(callee, program, visiting));
        }

        List<GlslVariable> ordered = [.. program.Globals.Where(used.Contains)];
        _needs[function] = ordered;
        return ordered;
    }

    /// <summary>A stage's structures, constants and functions, each function after those it calls.</summary>
    private string Stage(GlslProgram program)
    {
        var text = new StringBuilder();
        foreach (GlslStructType structure in program.Structs)
        {
            text.Append(CultureInfo.InvariantCulture, $"struct {structure.WrittenAs} {{\n");
            foreach ((string name, GlslType type) in structure.Fields)
                text.Append(CultureInfo.InvariantCulture, $"    {TypeName(type)} f_{name}{ArraySuffix(type)};\n");
            text.Append("};\n\n");
        }

        foreach (GlslVariable constant in program.Globals.Where(each => each.Storage == GlslStorage.GlobalConstant))
            text.Append(CultureInfo.InvariantCulture, $"const {TypeName(constant.Type)} {constant.WrittenAs}{ArraySuffix(constant.Type)} = {Expr(constant.Initial!)};\n");
        text.Append('\n');

        // Only the functions the stage runs are written: one it never calls may read what the pass is not given.
        _functions = new StringBuilder();
        WriteFunction(program.Main!, []);
        foreach (GlslFunctionSymbol called in program.CalledOutside)
            WriteFunction(called, [.. called.Parameters.Where(type => type.Shape == GlslShape.Sampler).Select(_ => (SamplerLook?)null)]);
        return text.Append(_functions).ToString();
    }

    /// <summary>
    /// Writes <paramref name="function"/> for its sampler parameters read as <paramref name="looks"/> say, once for each
    /// way they are read, and gives the name it is written by: Godot's shaders let a function take samplers of one look
    /// each only, so a function given samplers read in different ways is written once for each. Whatever it calls is
    /// written before it.
    /// </summary>
    private string WriteFunction(GlslFunctionSymbol function, IReadOnlyList<SamplerLook?> looks)
    {
        string key = string.Join("|", looks.Select(look => look?.ToString() ?? "-"));
        if (_specialized.TryGetValue((function, key), out string? known))
            return known;
        int before = _specialized.Keys.Count(each => each.Function == function);
        string name = before == 0 ? function.WrittenAs! : $"{function.WrittenAs}_s{before}";
        _specialized[(function, key)] = name;

        GlslFunction definition = function.Definition!;
        if (function.Returns.IsArray)
            throw GlslException.At(definition.At, "a function returning an array cannot be drawn");
        var parameters = new List<string>();
        var samplerLooks = new Dictionary<GlslVariable, SamplerLook>();
        int sampler = 0;
        for (int index = 0; index < definition.Parameters.Count; index++)
        {
            GlslParameter parameter = definition.Parameters[index];
            GlslType type = function.Parameters[index];
            string written = parameter.Variable is { } variable ? LocalName(variable) : $"l{++_locals}_unnamed";
            parameters.Add($"{function.Directions[index]} {TypeName(type)} {written}{ArraySuffix(type)}");
            if (type.Shape == GlslShape.Sampler && looks[sampler++] is { } look && parameter.Variable is { } named)
                samplerLooks[named] = look;
        }

        foreach (GlslVariable needed in _needs[function])
            parameters.Add($"inout {TypeName(needed.Type)} {needed.WrittenAs}{ArraySuffix(needed.Type)}");

        // The body is written on its own, the functions it calls written ahead of it as they are met.
        string outerCode = _code.ToString();
        int outerIndent = _indent;
        Dictionary<GlslVariable, SamplerLook> outerLooks = _samplerLooks;
        _code.Clear();
        _indent = 0;
        _samplerLooks = samplerLooks;
        Statement(definition.Body!);
        _functions.Append(CultureInfo.InvariantCulture, $"{TypeName(function.Returns)} {name}({string.Join(", ", parameters)}) ").Append(_code).Append('\n');
        _code.Clear().Append(outerCode);
        _indent = outerIndent;
        _samplerLooks = outerLooks;
        return name;
    }

    /// <summary>How a sampler, as an expression, is read: a uniform's look, or a sampler parameter's as the function was given it.</summary>
    private SamplerLook? LookOf(GlslExpr sampler) => sampler switch
    {
        GlslName { Variable.Storage: GlslStorage.Uniform } uniform => _lookOf(uniform.Variable!.Name),
        GlslName { Variable: { } parameter } when _samplerLooks.TryGetValue(parameter, out SamplerLook? look) => look,
        _ => null,
    };

    private string LocalName(GlslVariable variable) => variable.WrittenAs ??= $"l{++_locals}_{variable.Name}";

    private string VertexEntry(Func<GlslVariable, AttributeValue> attributeOf)
    {
        var text = new StringBuilder("void vertex() {\n");
        foreach (GlslVariable variable in _vertex.Globals.Where(IsPassed))
        {
            string value = variable.Storage switch
            {
                GlslStorage.Attribute => Attribute(variable.Type, attributeOf(variable)),
                GlslStorage.Global when variable.Initial is { } initial => Expr(initial),
                _ => Zero(variable.Type),
            };
            text.Append(CultureInfo.InvariantCulture, $"    {TypeName(variable.Type)} {variable.WrittenAs}{ArraySuffix(variable.Type)} = {value};\n");
        }

        text.Append(CultureInfo.InvariantCulture, $"    {Call(_vertex.Main!.WrittenAs!, _vertex.Main, [])};\n");
        var linked = new HashSet<string>();
        foreach (GlslVariable variable in _vertex.Globals.Where(each => each.Storage == GlslStorage.Varying))
        {
            text.AppendJoin("", PassVarying(_varyings[variable], variable.WrittenAs));
            linked.Add(_varyings[variable]);
        }

        // A varying the fragment stage reads and the vertex stage never writes is zero.
        foreach (GlslVariable variable in _fragment.Globals.Where(each => each.Storage == GlslStorage.Varying && !linked.Contains(_varyings[each])))
        {
            text.AppendJoin("", PassVarying(_varyings[variable], null));
            linked.Add(_varyings[variable]);
        }

        text.Append(CultureInfo.InvariantCulture, $"    {PlaceVarying} = UV;\n}}\n\n");
        return text.ToString();
    }

    private string FragmentEntry()
    {
        var text = new StringBuilder("void fragment() {\n");
        // The colour is the output the stage writes; one declared and never written is no colour (a shader written for
        // GLSL's versions both declares FragColor and writes gl_FragColor, which it makes FragColor by a macro on one).
        GlslVariable[] declared = [.. _fragment.Globals.Where(each => each.Storage == GlslStorage.Output)];
        HashSet<GlslVariable> written = [.. _fragment.Functions.SelectMany(function => function.Uses)];
        GlslVariable[] outputs = declared.Length == 1 ? declared : [.. declared.Where(written.Contains)];
        if (outputs.Length != 1)
            throw new GlslException($"The fragment stage writes {outputs.Length} colours; a pass draws one.");
        if (outputs[0].Type != GlslType.Of(GlslScalar.Float, 4))
            throw new GlslException($"The fragment stage's colour is a {outputs[0].Type}; a pass draws a vec4.");
        foreach (GlslVariable variable in _fragment.Globals.Where(IsPassed))
        {
            string value = variable.Storage switch
            {
                GlslStorage.Varying when variable.Type.Shape != GlslShape.Struct => _varyings[variable],
                GlslStorage.Builtin when variable.Name == "gl_FragCoord" => $"vec4({PlaceVarying} * {OutputPixelsUniform}, 0.0, 1.0)",
                GlslStorage.Builtin when variable.Name == "gl_FrontFacing" => "true",
                GlslStorage.Global when variable.Initial is { } initial => Expr(initial),
                _ => Zero(variable.Type),
            };
            text.Append(CultureInfo.InvariantCulture, $"    {TypeName(variable.Type)} {variable.WrittenAs}{ArraySuffix(variable.Type)} = {value};\n");
            if (variable.Storage == GlslStorage.Varying)
                text.AppendJoin("", TakeVarying(_varyings[variable], variable.WrittenAs!));
        }

        text.Append(CultureInfo.InvariantCulture, $"    {Call(_fragment.Main!.WrittenAs!, _fragment.Main, [])};\n");
        text.Append(CultureInfo.InvariantCulture, $"    COLOR = {outputs[0].WrittenAs};\n}}\n");
        return text.ToString();
    }

    /// <summary>Whether a variable of the top level is held by the entry point and passed to the functions that use it.</summary>
    private static bool IsPassed(GlslVariable variable) =>
        variable.Storage is GlslStorage.Global or GlslStorage.Attribute or GlslStorage.Varying or GlslStorage.Output or GlslStorage.Builtin;

    /// <summary>What an attribute of <paramref name="type"/> is given, as its meaning says.</summary>
    private static string Attribute(GlslType type, AttributeValue value)
    {
        string whole = value switch
        {
            AttributeValue.Position or AttributeValue.TexCoord => "vec4(UV, 0.0, 1.0)",
            AttributeValue.White => "vec4(1.0)",
            _ => "vec4(0.0, 0.0, 0.0, 1.0)",
        };
        return type switch
        {
            { Shape: GlslShape.Vector, Scalar: GlslScalar.Float, Size: 4 } => whole,
            { Shape: GlslShape.Vector, Scalar: GlslScalar.Float, Size: 3 } => $"{whole}.xyz",
            { Shape: GlslShape.Vector, Scalar: GlslScalar.Float, Size: 2 } => $"{whole}.xy",
            { Shape: GlslShape.Scalar, Scalar: GlslScalar.Float } => $"{whole}.x",
            _ => throw new GlslException($"An attribute is a {type}; RetroArch's attributes are vectors of floats."),
        };
    }

    private static string TypeName(GlslType type) => type.Shape == GlslShape.Struct ? type.Struct!.WrittenAs! : type.Name;

    private static string ArraySuffix(GlslType type) => type.HeldLength is { } length ? $"[{length}]" : "";

    /// <summary>The zero of <paramref name="type"/>, written out.</summary>
    private static string Zero(GlslType type)
    {
        if (type.HeldLength is { } length)
            return $"{TypeName(type.Innermost)}[{length}]({string.Join(", ", Enumerable.Repeat(Zero(type.Innermost), length))})";
        return type.Shape switch
        {
            GlslShape.Struct => $"{TypeName(type)}({string.Join(", ", type.Struct!.Fields.Select(field => Zero(field.Type)))})",
            GlslShape.Matrix => $"{type.Name}(0.0)",
            GlslShape.Scalar or GlslShape.Vector => type.Shape == GlslShape.Scalar ? ScalarZero(type.Scalar) : $"{type.Name}({ScalarZero(type.Scalar)})",
            _ => throw new GlslException($"A {type} has no zero to start as."),
        };
    }

    private static string ScalarZero(GlslScalar scalar) => scalar switch
    {
        GlslScalar.Bool => "false",
        GlslScalar.Int => "0",
        GlslScalar.Uint => "0u",
        _ => "0.0",
    };

    private void Line(string text)
    {
        _code.Append(' ', _indent * 4).Append(text).Append('\n');
    }

    private void Statement(GlslStatement statement)
    {
        switch (statement)
        {
            case GlslBlockStatement block:
                // The opening brace follows what is before it on its line.
                _code.Append("{\n");
                _indent++;
                foreach (GlslStatement inner in block.Statements)
                    Statement(inner);
                _indent--;
                Line("}");
                break;
            case GlslDeclarationStatement declared:
                foreach (string line in Declarations(declared.Declaration))
                    Line(line + ";");
                break;
            case GlslStructStatement:
                // Its structure was declared at the stage's top level when it was checked.
                break;
            case GlslExpressionStatement { Expression: GlslSequence sequence }:
                foreach (GlslExpr item in sequence.Items)
                    Line(Expr(item, statement: true) + ";");
                break;
            case GlslExpressionStatement expression:
                if (expression.Expression is { } value)
                    Line(Expr(value, statement: true) + ";");
                break;
            case GlslIf branch:
                _code.Append(' ', _indent * 4).Append(CultureInfo.InvariantCulture, $"if ({Expr(branch.Condition)}) ");
                Nested(branch.Then);
                if (branch.Else is { } otherwise)
                {
                    _code.Append(' ', _indent * 4).Append("else ");
                    Nested(otherwise);
                }

                break;
            case GlslFor loop:
            {
                // Godot's shaders begin every for loop with a declaration: a loop that begins with anything else has
                // it done just before, and declares a number nothing reads.
                string initial = loop.Initial switch
                {
                    GlslDeclarationStatement declared => string.Join(", ", Declarations(declared.Declaration)),
                    null or GlslExpressionStatement => $"int ra_loop{++_loops} = 0",
                    _ => throw GlslException.At(loop.At, "a for loop starts with what cannot be drawn"),
                };
                if (loop.Initial is GlslExpressionStatement { Expression: { } first })
                {
                    foreach (GlslExpr part in first is GlslSequence parts ? parts.Items : [first])
                        Line($"{Expr(part, statement: true)};");
                }

                // Godot's shaders have no comma operator: a loop stepping by more than one expression steps by the
                // first, and does the rest at the end of its body, which must then never go on to its next turn early.
                List<GlslExpr> steps = loop.Step switch
                {
                    null => [],
                    GlslSequence sequence => sequence.Items,
                    { } single => [single],
                };
                if (steps.Count > 1 && ContinuesLoop(loop.Body))
                    throw GlslException.At(loop.At, "a for loop stepping by more than one expression, which goes on early with continue, cannot be drawn: Godot's shaders have no comma operator");
                string condition = loop.Condition is { } test ? Expr(test) : "true";
                string step = steps.Count > 0 ? Expr(steps[0], statement: true) : "";
                _code.Append(' ', _indent * 4).Append(CultureInfo.InvariantCulture, $"for ({initial}; {condition}; {step}) ");
                if (steps.Count <= 1)
                {
                    Nested(loop.Body);
                    break;
                }

                _code.Append("{\n");
                _indent++;
                foreach (GlslStatement inner in loop.Body is GlslBlockStatement block ? block.Statements : [loop.Body])
                    Statement(inner);
                foreach (GlslExpr later in steps.Skip(1))
                    Line($"{Expr(later, statement: true)};");
                _indent--;
                Line("}");
                break;
            }

            case GlslWhile loop:
                _code.Append(' ', _indent * 4).Append(CultureInfo.InvariantCulture, $"while ({Expr(loop.Condition)}) ");
                Nested(loop.Body);
                break;
            case GlslDoWhile loop:
                _code.Append(' ', _indent * 4).Append("do ");
                Nested(loop.Body);
                Line($"while ({Expr(loop.Condition)});");
                break;
            case GlslSwitch choice:
                _code.Append(' ', _indent * 4).Append(CultureInfo.InvariantCulture, $"switch ({Expr(choice.Value)}) {{\n");
                _indent++;
                _switches.Add(choice.Value.Type!);
                foreach (GlslStatement inner in choice.Body)
                    Statement(inner);
                _switches.RemoveAt(_switches.Count - 1);
                _indent--;
                Line("}");
                break;
            case GlslCase label:
                // Godot's shaders take a label of a switch by an unsigned number only as an unsigned constant.
                Line(label.Value switch
                {
                    null => "default:",
                    GlslLiteral { Kind: GlslLiteralKind.Int } whole when _switches[^1].Scalar == GlslScalar.Uint => $"case {whole.Value}u:",
                    { } labelled => $"case {Expr(labelled)}:",
                });
                break;
            case GlslReturn back:
                Line(back.Value is { } given ? $"return {Expr(given)};" : "return;");
                break;
            case GlslJump jump:
                Line(jump.Word + ";");
                break;
            default:
                throw GlslException.At(statement.At, "this statement cannot be drawn");
        }
    }

    /// <summary>A statement that is the body of a branch or loop, in braces whatever it is.</summary>
    /// <summary>Whether working out <paramref name="expression"/> changes nothing: it assigns nothing and calls none of the shader's own functions, nor a builtin that writes.</summary>
    private static bool ChangesNothing(GlslExpr expression) => expression switch
    {
        GlslLiteral or GlslName => true,
        GlslAssign => false,
        GlslUnary unary => unary.Operator is not ("++" or "--") && ChangesNothing(unary.Operand),
        GlslBinary binary => ChangesNothing(binary.Left) && ChangesNothing(binary.Right),
        GlslConditional choice => ChangesNothing(choice.Condition) && ChangesNothing(choice.Then) && ChangesNothing(choice.Else),
        GlslCall call => call.Kind != GlslCallKind.Function && !(call.Builtin?.Directions.Any(direction => direction != "in") ?? false) && call.Arguments.All(ChangesNothing),
        GlslIndex index => ChangesNothing(index.Base) && ChangesNothing(index.Index),
        GlslMember member => ChangesNothing(member.Base),
        GlslConvert convert => ChangesNothing(convert.Value),
        GlslSequence sequence => sequence.Items.All(ChangesNothing),
        _ => false,
    };

    /// <summary>Whether <paramref name="statement"/> goes on to the next turn of the loop it stands in, not of one within it.</summary>
    private static bool ContinuesLoop(GlslStatement statement) => statement switch
    {
        GlslJump jump => jump.Word == "continue",
        GlslBlockStatement block => block.Statements.Any(ContinuesLoop),
        GlslIf branch => ContinuesLoop(branch.Then) || (branch.Else is { } otherwise && ContinuesLoop(otherwise)),
        GlslSwitch choice => choice.Body.Any(ContinuesLoop),
        _ => false,
    };

    private void Nested(GlslStatement statement)
    {
        if (statement is GlslBlockStatement)
        {
            Statement(statement);
            return;
        }

        _code.Append("{\n");
        _indent++;
        Statement(statement);
        _indent--;
        Line("}");
    }

    /// <summary>Each name of a declaration written, with its type and what it starts as.</summary>
    private IEnumerable<string> Declarations(GlslDeclaration declaration)
    {
        foreach (GlslDeclarator name in declaration.Names)
        {
            GlslVariable variable = name.Variable!;
            string written = $"{TypeName(variable.Type)} {LocalName(variable)}{ArraySuffix(variable.Type)}";
            yield return name.Initial is { } initial ? $"{written} = {Expr(initial)}" : written;
        }
    }

    /// <summary>An expression written; one standing as a statement is not put in parentheses.</summary>
    private string Expr(GlslExpr expression, bool statement = false)
    {
        switch (expression)
        {
            case GlslLiteral literal:
                return literal.Kind switch
                {
                    GlslLiteralKind.Float => FloatText(literal.Value),
                    GlslLiteralKind.Uint => literal.Value + "u",
                    _ => literal.Value,
                };
            case GlslName name:
                return name.Variable!.WrittenAs ?? LocalName(name.Variable);
            case GlslConvert convert:
                return $"{convert.Type!.Name}({Expr(convert.Value, statement: true)})";
            case GlslUnary unary:
                return unary.After ? $"({Expr(unary.Operand)}{unary.Operator})" : $"({unary.Operator}{Expr(unary.Operand)})";
            case GlslBinary { Operator: "*" } product when product.Left.Type!.IsPaddedMatrix || product.Right.Type!.IsPaddedMatrix:
                return PaddedProduct(product);
            case GlslBinary binary:
                return binary.Operator == "^^"
                    ? $"({Expr(binary.Left)} != {Expr(binary.Right)})"
                    : $"({Operand(binary.Left, binary.Right, binary.Operator, left: true)} {binary.Operator} {Operand(binary.Right, binary.Left, binary.Operator, left: false)})";
            case GlslAssign assign:
            {
                string text = $"{Expr(assign.Target, statement: true)} {assign.Operator} {Expr(assign.Value, statement: true)}";
                return statement ? text : $"({text})";
            }

            case GlslConditional conditional:
                return $"({Expr(conditional.Condition)} ? {Expr(conditional.Then)} : {Expr(conditional.Else)})";
            case GlslCall call:
                return CallText(call);
            case GlslIndex index:
            {
                string at = Expr(index.Index, statement: true);
                if (index.Index.Type!.Scalar == GlslScalar.Uint)
                    at = $"int({at})";

                // An element of an array of arrays is found in the single array it is held in; one of its arrays alone
                // cannot be.
                if (Flattened(index) is { } flattened)
                    return flattened;

                // A column of a matrix held in a larger square is as many of its components as the matrix has rows.
                string column = $"{Expr(index.Base)}[{at}]";
                GlslType of = index.Base.Type!;
                return of is { IsArray: false, IsPaddedMatrix: true } && of.Rows < of.Padded ? $"{column}.{"xyzw"[..of.Rows]}" : column;
            }

            case GlslMember member:
                return MemberText(member);
            case GlslLength length:
                return length.Base.Type!.ArrayLength is { } count ? count.ToString(CultureInfo.InvariantCulture) : $"{Expr(length.Base)}.length()";
            // A comma between expressions is worth its last; those before it are dropped where they change nothing.
            case GlslSequence sequence when sequence.Items.SkipLast(1).All(ChangesNothing):
                return Expr(sequence.Items[^1]);
            case GlslSequence sequence:
                throw GlslException.At(sequence.At, "a comma after an expression that changes something cannot be drawn here: Godot's shaders have no comma operator");
            default:
                throw GlslException.At(expression.At, "this expression cannot be drawn");
        }
    }

    /// <summary>A fraction as Godot's shaders write it: always with a point.</summary>
    private static string FloatText(string value)
    {
        string text = value.Replace("E", "e", StringComparison.Ordinal);
        int exponent = text.IndexOf('e', StringComparison.Ordinal);
        string mantissa = exponent < 0 ? text : text[..exponent];
        string rest = exponent < 0 ? "" : text[exponent..];
        if (!mantissa.Contains('.', StringComparison.Ordinal))
            mantissa += ".0";
        return mantissa + rest;
    }

    private string MemberText(GlslMember member)
    {
        GlslType of = member.Base.Type!;
        string written = Expr(member.Base);
        if (of.Shape == GlslShape.Struct)
            return $"{written}.f_{member.Name}";
        string swizzle = new([.. member.Name.Select(letter => "xyzwxyzwxyzw"["xyzwrgbastpq".IndexOf(letter, StringComparison.Ordinal)])]);
        if (of.Shape == GlslShape.Vector)
            return $"{written}.{swizzle}";

        // Godot's shaders cannot swizzle a scalar; a scalar's swizzle repeats it.
        return swizzle.Length == 1 ? written : $"{member.Type!.Name}({written})";
    }

    private string CallText(GlslCall call) => call.Kind switch
    {
        GlslCallKind.Constructor => Constructor(call),
        GlslCallKind.Function => Call(
            WriteFunction(call.Function!, [.. call.Arguments.Where(argument => argument.Type!.Shape == GlslShape.Sampler).Select(LookOf)]),
            call.Function!,
            [.. call.Arguments.Select(argument => Expr(argument, statement: true))]),
        GlslCallKind.Builtin => Builtin(call),
        _ => throw GlslException.At(call.At, "the call was never checked"),
    };

    /// <summary>A call of one of the shader's own functions, given the variables of the top level it uses after its arguments.</summary>
    private string Call(string name, GlslFunctionSymbol function, IReadOnlyList<string> arguments) =>
        $"{name}({string.Join(", ", arguments.Concat(_needs[function].Select(needed => needed.WrittenAs!)))})";

    private string Builtin(GlslCall call)
    {
        string name = call.Callee;
        List<string> arguments = [.. call.Arguments.Select(argument => Expr(argument, statement: true))];
        bool sampled = call.Arguments.Count > 0 && call.Arguments[0].Type!.Shape == GlslShape.Sampler;
        SamplerLook? look = sampled ? LookOf(call.Arguments[0]) : null;
        switch (name)
        {
            // Godot's compatibility renderer, which the game draws with, has these of GLSL's builtins only in other forms.
            case "fma":
                return $"(({arguments[0]}) * ({arguments[1]}) + ({arguments[2]}))";
            case "ldexp":
                return $"(({arguments[0]}) * exp2({GlslType.Of(GlslScalar.Float, call.Arguments[1].Type!.Size).Name}({arguments[1]})))";
            case "mix" when call.Arguments[2].Type == GlslType.Bool:
                return $"(({arguments[2]}) ? ({arguments[1]}) : ({arguments[0]}))";
            case "bitfieldExtract":
            {
                // Godot's compatibility renderer has no bitfieldExtract: the bits are shifted down and masked, or for a
                // signed number shifted up to the top and back down to carry its sign.
                GlslType type = call.Type!;
                string Each(string amount) => $"{type.Name}({type.Scalar.ToString().ToLowerInvariant()}({amount}))";
                return type.Scalar == GlslScalar.Uint
                    ? $"(({arguments[0]} >> {Each(arguments[1])}) & (({Each("1")} << {Each(arguments[2])}) - {Each("1")}))"
                    : $"(({arguments[0]} << {Each($"32 - ({arguments[1]}) - ({arguments[2]})")}) >> {Each($"32 - ({arguments[2]})")})";
            }

            case "outerProduct" when call.Type!.IsPaddedMatrix:
                return $"outerProduct({Filled(arguments[0], call.Arguments[0].Type!, call.Type.Padded)}, {Filled(arguments[1], call.Arguments[1].Type!, call.Type.Padded)})";
            case "textureGather":
                _gathers = true;
                return $"ra_gather({arguments[0]}, {arguments[1]}, {(arguments.Count > 2 ? arguments[2] : "0")})";
            case "frexp":
                throw GlslException.At(call.At, $"{name} cannot be drawn: Godot's compatibility renderer, which the game draws with, has no such function");
            case "texelFetchOffset":
                return $"texelFetch({arguments[0]}, ({arguments[1]} + {arguments[3]}), {arguments[2]})";
            case "textureOffset":
                return Sample("texture", arguments[0], Offset(arguments[0], arguments[1], arguments[2]), arguments.Count > 3 ? [arguments[3]] : [], look);
            case "textureLodOffset":
                return Sample("textureLod", arguments[0], Offset(arguments[0], arguments[1], arguments[3]), [arguments[2]], look);
            case "textureGradOffset":
                return Sample("textureGrad", arguments[0], Offset(arguments[0], arguments[1], arguments[4]), [arguments[2], arguments[3]], look);
        }

        string godot = GlslBuiltins.GodotNames.TryGetValue(name, out string? renamed) ? renamed : name;
        if (godot is "texture" or "textureLod" or "textureGrad" or "textureGather")
            return Sample(godot, arguments[0], arguments[1], arguments.Skip(2).ToList(), look);
        return $"{godot}({string.Join(", ", arguments)})";
    }

    /// <summary>
    /// An element of an array of arrays, as an index into the single array it is held in: the indices from the array
    /// outward, each multiplied by the lengths within it. Null when <paramref name="index"/> indexes no array of arrays.
    /// </summary>
    private string? Flattened(GlslIndex index)
    {
        // The array of arrays is the one furthest in that the indices reach: they may index into what its elements are.
        var indices = new List<GlslExpr>();
        GlslExpr? array = null;
        for (GlslExpr reached = index; reached is GlslIndex step; reached = step.Base)
        {
            indices.Insert(0, step.Index);
            if (step.Base.Type!.IsArrayOfArrays)
                array = step.Base;
        }

        if (array is not null)
        {
            int[] lengths = [.. array.Type!.Lengths];
            if (indices.Count < lengths.Length)
                throw GlslException.At(index.At, "one array of an array of arrays, taken whole, cannot be drawn: Godot's shaders hold an array of arrays as one");
            string at = "";
            for (int dimension = 0; dimension < lengths.Length; dimension++)
            {
                string written = Expr(indices[dimension], statement: true);
                if (indices[dimension].Type!.Scalar == GlslScalar.Uint)
                    written = $"int({written})";
                at = dimension == 0 ? $"({written})" : $"({at} * {lengths[dimension]} + ({written}))";
            }

            // Indices past the array's own dimensions index what its elements are: a vector's components, say.
            string element = $"{Expr(array)}[{at}]";
            foreach (GlslExpr further in indices.Skip(lengths.Length))
                element += $"[{Expr(further, statement: true)}]";
            return element;
        }

        return null;
    }

    /// <summary>
    /// One side of a binary operation, as Godot's shaders take it: where GLSL shifts by any whole number, Godot's take
    /// the amount of the shifted's own kind and size; where GLSL takes a whole number beside a vector of them for the
    /// bitwise operators and the remainder, Godot's take a vector of it.
    /// </summary>
    private string Operand(GlslExpr side, GlslExpr other, string operation, bool left)
    {
        string written = Expr(side);
        GlslType type = side.Type!, against = other.Type!;
        if (!type.IsInteger || !against.IsInteger || type.IsArray || against.IsArray)
            return written;
        if (operation is "<<" or ">>")
        {
            if (left || (type.Scalar == against.Scalar && type.Size == against.Size))
                return written;
            return $"{GlslType.Of(against.Scalar, against.Size).Name}({written})";
        }

        if (operation is "&" or "|" or "^" or "%" && type.Shape == GlslShape.Scalar && against.Shape == GlslShape.Vector)
            return $"{GlslType.Of(against.Scalar, against.Size).Name}({written})";
        return written;
    }

    /// <summary>
    /// A product with a matrix held in a larger square: of two matrices, or a matrix and a scalar, as it is, the square's
    /// added rows and columns nought; of a matrix and a vector, the vector filled out to the square with noughts and the
    /// product cut back to its own size.
    /// </summary>
    private string PaddedProduct(GlslBinary product)
    {
        GlslType left = product.Left.Type!, right = product.Right.Type!, result = product.Type!;
        string leftText = Expr(product.Left), rightText = Expr(product.Right);
        int square = Math.Max(left.Padded, right.Padded);
        if (left.Shape == GlslShape.Vector)
            leftText = Filled(leftText, left, right.Padded);
        else if (right.Shape == GlslShape.Vector)
            rightText = Filled(rightText, right, left.Padded);

        // Two matrices are multiplied in the larger square: the smaller one taken into it as Godot's shaders take one,
        // with the identity's diagonal beyond, which meets only the other's noughts.
        if (left.Shape == GlslShape.Matrix && right.Shape == GlslShape.Matrix && left.Padded != right.Padded)
        {
            if (left.Padded < square)
                leftText = $"mat{square}({leftText})";
            else
                rightText = $"mat{square}({rightText})";
        }

        string written = $"({leftText} * {rightText})";
        if (result.Shape == GlslShape.Vector && result.Size < square)
            return $"{written}.{"xyzw"[..result.Size]}";
        return result.Shape == GlslShape.Matrix && result.Padded < square ? $"{result.Name}({written})" : written;
    }

    /// <summary>A vector of <paramref name="type"/> filled out with noughts to <paramref name="size"/> components.</summary>
    private static string Filled(string written, GlslType type, int size) =>
        type.Size >= size ? written : $"vec{size}({written}{string.Concat(Enumerable.Repeat(", 0.0", size - type.Size))})";

    /// <summary>What Godot's compatibility renderer has for GLSL's builtins it lacks: a gather of four texels read one by one.</summary>
    private const string GatherHelper = """
        vec4 ra_gather(sampler2D s, vec2 c, int part) {
            ivec2 size = textureSize(s, 0);
            ivec2 low = ivec2(floor(c * vec2(size) - 0.5));
            ivec2 high = size - 1;
            vec4 a = texelFetch(s, clamp(low + ivec2(0, 1), ivec2(0), high), 0);
            vec4 b = texelFetch(s, clamp(low + ivec2(1, 1), ivec2(0), high), 0);
            vec4 d = texelFetch(s, clamp(low + ivec2(1, 0), ivec2(0), high), 0);
            vec4 e = texelFetch(s, clamp(low, ivec2(0), high), 0);
            return vec4(a[part], b[part], d[part], e[part]);
        }


        """;

    /// <summary>A coordinate moved by a whole number of texels.</summary>
    private static string Offset(string sampler, string coordinate, string offset) =>
        $"({coordinate} + vec2({offset}) / vec2(textureSize({sampler}, 0)))";

    /// <summary>A read of a texture at a coordinate, wrapped as its sampler wraps where Godot's samplers cannot: by mirror, or to a transparent border.</summary>
    private string Sample(string function, string sampler, string coordinate, IReadOnlyList<string> rest, SamplerLook? look)
    {
        string tail = rest.Count == 0 ? "" : ", " + string.Join(", ", rest);
        switch (look?.Wrap)
        {
            case TextureWrap.MirroredRepeat:
                _mirrors = true;
                return $"{function}({sampler}, ra_mirror({coordinate}){tail})";
            case TextureWrap.ClampToBorder:
                _borders = true;
                return $"(ra_outside({coordinate}) ? vec4(0.0) : {function}({sampler}, {coordinate}{tail}))";
            default:
                return $"{function}({sampler}, {coordinate}{tail})";
        }
    }

    /// <summary>
    /// A constructor, written as Godot's shaders take it: an array's or a structure's as it is; a scalar's, vector's or
    /// matrix's from its components grouped as Godot's constructors take them, each converted to the type's kind of number.
    /// </summary>
    private string Constructor(GlslCall call)
    {
        GlslType type = call.Type!;
        if (type.IsArrayOfArrays)
        {
            // An array of arrays is made of its arrays' elements, row after row, each array made in place.
            IEnumerable<string> Elements(GlslExpr made) => made switch
            {
                GlslCall { Kind: GlslCallKind.Constructor } inner when inner.Type!.IsArray => inner.Arguments.SelectMany(Elements),
                { Type.IsArray: true } => throw GlslException.At(made.At, "an array of arrays made of arrays not made in place cannot be drawn"),
                _ => [Expr(made, statement: true)],
            };
            return $"{TypeName(type.Innermost)}[{type.HeldLength}]({string.Join(", ", call.Arguments.SelectMany(Elements))})";
        }

        List<string> written = [.. call.Arguments.Select(argument => Expr(argument, statement: true))];
        if (type.ArrayLength is { } length)
            return $"{TypeName(type.Element)}[{length}]({string.Join(", ", written)})";
        if (type.Shape == GlslShape.Struct)
            return $"{TypeName(type)}({string.Join(", ", written)})";

        List<GlslType> types = [.. call.Arguments.Select(argument => argument.Type!)];
        if (type.Shape == GlslShape.Scalar)
        {
            GlslType from = types[0];
            string first = from.Shape switch
            {
                GlslShape.Scalar => written[0],
                GlslShape.Vector => $"{written[0]}.x",
                _ => $"{written[0]}[0][0]",
            };
            return from.Scalar == type.Scalar && from.Shape == GlslShape.Scalar ? written[0] : $"{type.Name}({first})";
        }

        if (type.Shape == GlslShape.Matrix && (type.IsPaddedMatrix || types is [{ IsPaddedMatrix: true }]))
            return PaddedMatrix(type, written, types);
        if (type.Shape == GlslShape.Matrix)
        {
            if (types is [{ Shape: GlslShape.Scalar } scalar])
                return $"{type.Name}({ConvertText(written[0], scalar, GlslScalar.Float)})";
            if (types is [{ Shape: GlslShape.Matrix }])
                return types[0].Size == type.Size ? written[0] : $"{type.Name}({written[0]})";

            // A matrix of its columns, each a vector made of the components given in order.
            List<(string Text, GlslType Type)> pieces = [.. written.Zip(types)];
            var columns = new List<string>();
            int piece = 0, offset = 0;
            for (int column = 0; column < type.Size; column++)
                columns.Add(Vector(GlslType.Of(GlslScalar.Float, type.Size), pieces, ref piece, ref offset));
            return $"{type.Name}({string.Join(", ", columns)})";
        }

        if (types is [{ Shape: GlslShape.Scalar } single])
            return $"{type.Name}({ConvertText(written[0], single, type.Scalar)})";
        if (types is [{ Shape: GlslShape.Matrix }])
            throw GlslException.At(call.At, "a vector made from a matrix cannot be drawn");
        List<(string Text, GlslType Type)> all = [.. written.Zip(types)];
        int at = 0, within = 0;
        return Vector(type, all, ref at, ref within);
    }

    /// <summary>
    /// A matrix held in a larger square, or made from one, written column by column as GLSL makes it: from a scalar, that
    /// down its diagonal; from a matrix, its columns and rows where it has them and the rest as the identity's; from
    /// components, column after column. The square's added rows and columns are nought.
    /// </summary>
    private static string PaddedMatrix(GlslType type, List<string> written, List<GlslType> types)
    {
        int square = type.Padded;
        var columns = new List<string>();
        if (types is [{ Shape: GlslShape.Scalar } scalar])
        {
            string value = ConvertText(written[0], scalar, GlslScalar.Float);
            for (int column = 0; column < square; column++)
            {
                IEnumerable<string> parts = Enumerable.Range(0, square).Select(row => column == row && column < type.Size && row < type.Rows ? value : "0.0");
                columns.Add($"vec{square}({string.Join(", ", parts)})");
            }
        }
        else if (types is [{ Shape: GlslShape.Matrix } from])
        {
            for (int column = 0; column < square; column++)
            {
                IEnumerable<string> parts = Enumerable.Range(0, square).Select(row =>
                    column >= type.Size || row >= type.Rows ? "0.0"
                    : column < from.Size && row < from.Rows ? $"{written[0]}[{column}][{row}]"
                    : column == row ? "1.0" : "0.0");
                columns.Add($"vec{square}({string.Join(", ", parts)})");
            }
        }
        else
        {
            List<(string Text, GlslType Type)> pieces = [.. written.Zip(types)];
            int piece = 0, offset = 0;
            GlslType column = GlslType.Of(GlslScalar.Float, type.Rows);
            for (int index = 0; index < square; index++)
                columns.Add(index < type.Size ? Filled(Vector(column, pieces, ref piece, ref offset), column, square) : $"vec{square}(0.0)");
        }

        return $"{type.Name}({string.Join(", ", columns)})";
    }

    /// <summary>
    /// A vector of <paramref name="type"/> made of the components of <paramref name="pieces"/> from the one at
    /// <paramref name="piece"/>, <paramref name="offset"/> components into it; both moved past the components used.
    /// </summary>
    private static string Vector(GlslType type, List<(string Text, GlslType Type)> pieces, ref int piece, ref int offset)
    {
        var parts = new List<string>();
        int needed = type.Size;
        while (needed > 0)
        {
            if (piece >= pieces.Count)
                throw new GlslException($"A {type} is made from too few components.");
            (string text, GlslType of) = pieces[piece];
            if (of.Shape == GlslShape.Matrix)
                throw new GlslException("A vector or matrix made from the components of a matrix cannot be drawn.");
            int available = of.Components - offset;
            int taken = Math.Min(available, needed);
            string slice = of.Shape == GlslShape.Scalar || (offset == 0 && taken == of.Components)
                ? text
                : $"{text}.{"xyzw".Substring(offset, taken)}";
            parts.Add(ConvertText(slice, GlslType.Of(of.Scalar, taken), type.Scalar));
            needed -= taken;
            offset += taken;
            if (offset == of.Components)
            {
                piece++;
                offset = 0;
            }
        }

        return $"{type.Name}({string.Join(", ", parts)})";
    }

    /// <summary><paramref name="text"/>, a <paramref name="type"/>, as the same shape of <paramref name="scalar"/>.</summary>
    private static string ConvertText(string text, GlslType type, GlslScalar scalar) =>
        type.Scalar == scalar ? text : $"{GlslType.Of(scalar, type.Components).Name}({text})";
}
