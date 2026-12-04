using Engine.Core;
using Engine.Tests;
using Game.Filters;
using Game.Settings;

namespace Game.Tests;

/// <summary>
/// Checks of RetroArch filters (#4288): the preprocessor and the reading of GLSL, the shaders written for Godot from
/// RetroArch's two formats, the presets, the folder they are listed from, and the setting that chooses one.
/// </summary>
public sealed class FilterChecks
{
    /// <summary>RetroArch's stock GLSL shader, which draws its source as it is.</summary>
    private const string StockGlsl = """
        #if defined(VERTEX)
        #if __VERSION__ >= 130
        #define COMPAT_VARYING out
        #define COMPAT_ATTRIBUTE in
        #else
        #define COMPAT_VARYING varying
        #define COMPAT_ATTRIBUTE attribute
        #endif
        COMPAT_ATTRIBUTE vec4 VertexCoord;
        COMPAT_ATTRIBUTE vec4 TexCoord;
        COMPAT_VARYING vec4 TEX0;
        uniform mat4 MVPMatrix;
        void main()
        {
            gl_Position = VertexCoord.x * MVPMatrix[0] + VertexCoord.y * MVPMatrix[1] + VertexCoord.z * MVPMatrix[2] + VertexCoord.w * MVPMatrix[3];
            TEX0.xy = TexCoord.xy;
        }
        #elif defined(FRAGMENT)
        #if __VERSION__ >= 130
        #define COMPAT_VARYING in
        #define COMPAT_TEXTURE texture
        out vec4 FragColor;
        #else
        #define COMPAT_VARYING varying
        #define FragColor gl_FragColor
        #define COMPAT_TEXTURE texture2D
        #endif
        uniform vec2 TextureSize;
        uniform sampler2D Texture;
        COMPAT_VARYING vec4 TEX0;
        void main()
        {
            FragColor = COMPAT_TEXTURE(Texture, TEX0.xy);
        }
        #endif
        """;

    /// <summary>RetroArch's stock slang shader, with a parameter of its own.</summary>
    private const string StockSlang = """
        #version 450
        #pragma parameter BRIGHT "Brightness" 1.0 0.0 2.0 0.05
        layout(push_constant) uniform Push
        {
            vec4 SourceSize;
            uint FrameCount;
            float BRIGHT;
        } params;
        layout(std140, set = 0, binding = 0) uniform UBO
        {
            mat4 MVP;
        } global;
        #pragma stage vertex
        layout(location = 0) in vec4 Position;
        layout(location = 1) in vec2 TexCoord;
        layout(location = 0) out vec2 vTexCoord;
        void main()
        {
            gl_Position = global.MVP * Position;
            vTexCoord = TexCoord;
        }
        #pragma stage fragment
        layout(location = 0) in vec2 vTexCoord;
        layout(location = 0) out vec4 FragColor;
        layout(set = 0, binding = 2) uniform sampler2D Source;
        void main()
        {
            FragColor = vec4(texture(Source, vTexCoord).rgb * params.BRIGHT, 1.0);
        }
        """;

    private static readonly SamplerLook Plain = new(false, TextureWrap.ClampToEdge, false);

    private static RetroArchShader ReadShader(string path, string text) =>
        RetroArchShader.Read(path, file => file == Path.GetFullPath(path) || file == path ? text : throw new FileNotFoundException(file));

    private static string Words(string text, IReadOnlyDictionary<string, string>? defined = null) =>
        string.Join(" ", new GlslPreprocessor(defined ?? new Dictionary<string, string>(), (from, _) => throw new FileNotFoundException(from))
            .Run(text, "test.glsl").Select(word => word.Text));

    [Check]
    public void AMacroThatNamesAFunctionLikeMacroIsExpandedWithTheArgumentsAfterIt()
    {
        Expect.Equal("float x = ( ( 2 ) * 2 ) ;", Words("#define TWICE(a) ((a) * 2)\n#define DOUBLE TWICE\nfloat x = DOUBLE(2);\n"));
    }

    [Check]
    public void AMacroIsNotExpandedWithinItself()
    {
        Expect.Equal("y = x + 1 ;", Words("#define x x + 1\ny = x;\n"));
    }

    [Check]
    public void ConditionalsKeepOnlyTheBranchTakenAndUndefinedNamesAreNought()
    {
        string text = "#if defined(A) && B > 1\nkept\n#elif UNDEFINED\nnever\n#else\nother\n#endif\n";
        Expect.Equal("kept", Words(text, new Dictionary<string, string> { ["A"] = "1", ["B"] = "2" }));
        Expect.Equal("other", Words(text, new Dictionary<string, string> { ["A"] = "1", ["B"] = "1" }));
    }

    [Check]
    public void TheStockGlslShaderIsWrittenWithItsSamplerAndMatrixAsUniforms()
    {
        RetroArchShader shader = ReadShader("stock.glsl", StockGlsl);
        GodotPassShader written = shader.Write(_ => Plain);
        Expect.True(written.Code.StartsWith("shader_type canvas_item;", StringComparison.Ordinal));
        Expect.Equal(GlslShape.Sampler, written.Uniforms.Single(uniform => uniform.Name == "Texture").Type.Shape);
        Expect.Equal("mat4", written.Uniforms.Single(uniform => uniform.Name == "MVPMatrix").Type.Name);
        Expect.True(written.Code.Contains("COLOR = ", StringComparison.Ordinal));
    }

    [Check]
    public void TheStockSlangShadersBlocksAreReadAsUniformsOfWhatItReadsAndItsParameterIsKnown()
    {
        RetroArchShader shader = ReadShader("stock.slang", StockSlang);
        GodotPassShader written = shader.Write(_ => Plain);
        Expect.True(shader.Slang);
        Expect.Equal("BRIGHT", shader.Parameters.Single().Name);
        Expect.Equal(1f, shader.Parameters.Single().Initial);
        string[] names = [.. written.Uniforms.Select(uniform => uniform.Name).Order(StringComparer.Ordinal)];
        Expect.Equal("BRIGHT MVP Source", string.Join(" ", names));
    }

    [Check]
    public void AWholeNumberGivenWhereAFractionIsTakenIsWrittenAsAFraction()
    {
        // Godot's shaders turn no whole number into a fraction by themselves, as GLSL does.
        const string text = "#if defined(FRAGMENT)\nuniform sampler2D Texture;\nvoid main() { float share = 1 / 2.0; gl_FragColor = vec4(share, 1, 0, 1); }\n#else\nattribute vec4 VertexCoord;\nvoid main() { gl_Position = VertexCoord; }\n#endif\n";
        string code = ReadShader("whole.glsl", text).Write(_ => Plain).Code;
        Expect.True(code.Contains("1.0 / 2.0", StringComparison.Ordinal), code);
        Expect.True(code.Contains("float(1), float(0), float(1))", StringComparison.Ordinal), code);
    }

    [Check]
    public void AFunctionUnknownToGodotsShadersIsRefused()
    {
        const string text = "#if defined(FRAGMENT)\nuniform sampler2D Texture;\nvoid main() { gl_FragColor = noSuchFunction(Texture); }\n#else\nattribute vec4 VertexCoord;\nvoid main() { gl_Position = VertexCoord; }\n#endif\n";
        Expect.Throws<GlslException>(() => ReadShader("unknown.glsl", text));
    }

    [Check]
    public void APresetReadsItsReferencedPresetAndOverridesIt()
    {
        string folder = Path.GetFullPath(Path.Combine("filters", "crt"));
        var files = new Dictionary<string, string>
        {
            [Path.Combine(folder, "mine.slangp")] = "#reference \"base/base.slangp\"\nfilter_linear0 = true\nBRIGHT = 1.5\n",
            [Path.Combine(folder, "base", "base.slangp")] = """
                shaders = 2
                shader0 = "shaders/first.slang"
                shader1 = shaders/second.slang # the last
                scale_type0 = source
                scale0 = 2.0
                wrap_mode1 = repeat
                alias0 = First
                textures = "Mask"
                Mask = mask.png
                Mask_linear = true
                BRIGHT = 0.5
                """,
        };
        RetroArchPreset preset = RetroArchPreset.Read(Path.Combine(folder, "mine.slangp"), file => files[file]);
        Expect.Equal(2, preset.Passes.Count);
        Expect.Equal(Path.Combine(folder, "base", "shaders", "first.slang"), preset.Passes[0].Shader);
        Expect.Equal(Path.Combine(folder, "base", "shaders", "second.slang"), preset.Passes[1].Shader);
        Expect.Equal(true, preset.Passes[0].Linear);
        Expect.Equal(null, preset.Passes[1].Linear);
        Expect.Equal(TextureWrap.ClampToBorder, preset.Passes[0].Wrap);
        Expect.Equal(TextureWrap.Repeat, preset.Passes[1].Wrap);
        Expect.Equal("First", preset.Passes[0].Alias);
        Expect.Equal(new PassScale(ScaleKind.Source, 2, 0), preset.Passes[0].ScaleX);
        Expect.Equal(null, preset.Passes[1].ScaleX);
        Expect.Equal(Path.Combine(folder, "base", "mask.png"), preset.Textures.Single().Path);
        Expect.True(preset.Textures.Single().Linear);
        Expect.Equal(1.5f, preset.Parameter("BRIGHT"));
    }

    [Check]
    public void APassSizeIsRoundedToTheNearestPixelAndNeverNone()
    {
        Expect.Equal(3, new PassScale(ScaleKind.Source, 1.5f, 0).Of(source: 2, viewport: 100, original: 50));
        Expect.Equal(150, new PassScale(ScaleKind.Viewport, 1.5f, 0).Of(source: 2, viewport: 100, original: 50));
        Expect.Equal(25, new PassScale(ScaleKind.Original, 0.5f, 0).Of(source: 2, viewport: 100, original: 50));
        Expect.Equal(64, new PassScale(ScaleKind.Absolute, 1, 64).Of(source: 2, viewport: 100, original: 50));
        Expect.Equal(1, new PassScale(ScaleKind.Source, 0.1f, 0).Of(source: 2, viewport: 100, original: 50));
    }

    [Check]
    public void PresetsAreListedFromEveryFolderByTheirPlaceInIt()
    {
        string folder = Path.Combine(Path.GetTempPath(), $"filter-checks-{Guid.NewGuid():N}");
        try
        {
            Directory.CreateDirectory(Path.Combine(folder, "crt", "shaders"));
            File.WriteAllText(Path.Combine(folder, "zfast.glslp"), "");
            File.WriteAllText(Path.Combine(folder, "crt", "royale.slangp"), "");
            File.WriteAllText(Path.Combine(folder, "crt", "shaders", "royale.slang"), "");
            File.WriteAllText(Path.Combine(folder, "notes.txt"), "");
            IReadOnlyList<string> presets = FilterPresets.Within(folder);
            Expect.Equal("zfast.glslp crt/royale.slangp", string.Join(" ", presets));
            Expect.Equal("crt", FilterPresets.FolderOf("crt/royale.slangp"));
            Expect.Equal("", FilterPresets.FolderOf("zfast.glslp"));
            Expect.Equal("royale", FilterPresets.NameOf("crt/royale.slangp"));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>A shader whose fragment stage is <paramref name="fragment"/>, its vertex stage drawing the source as it is.</summary>
    private static GodotPassShader WrittenFragment(string fragment) =>
        ReadShader("pass.glsl", $"#if defined(FRAGMENT)\nuniform sampler2D Texture;\n{fragment}\n#else\nattribute vec4 VertexCoord;\nvoid main() {{ gl_Position = VertexCoord; }}\n#endif\n").Write(_ => Plain);

    [Check]
    public void AFunctionLikeMacroNamedAfterWhatAnotherMacroGivesIsExpandedOnce()
    {
        // zfast_crt's way: texture(c, d) is made COMPAT_TEXTURE(c, d), which is texture again, left as it is.
        Expect.Equal("x = texture ( a , b ) ;", Words("#define COMPAT_TEXTURE texture\n#define texture(c, d) COMPAT_TEXTURE(c, d)\nx = texture(a, b);\n"));
    }

    [Check]
    public void AnArrayOfArraysOfArraysIsHeldAsOneArrayRowAfterRow()
    {
        string code = WrittenFragment("""
            const float k[2][2][2] = float[2][2][2](float[2][2](float[2](1.0, 2.0), float[2](3.0, 4.0)), float[2][2](float[2](5.0, 6.0), float[2](7.0, 8.0)));
            void main() { gl_FragColor = vec4(k[1][0][1]); }
            """).Code;
        Expect.True(code.Contains("float[8](1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0)", StringComparison.Ordinal), code);
        Expect.True(code.Contains("[(((1) * 2 + (0)) * 2 + (1))]", StringComparison.Ordinal), code);
    }

    [Check]
    public void AMatrixOfFewerRowsThanColumnsIsHeldInASquareAndItsProductCutBack()
    {
        string code = WrittenFragment("void main() { mat3x2 m = mat3x2(1.0); vec2 r = m * vec3(1.0); gl_FragColor = vec4(r, 0.0, 1.0); }").Code;
        Expect.True(code.Contains("mat3 ", StringComparison.Ordinal), code);
        Expect.True(code.Contains(").xy", StringComparison.Ordinal), code);
    }

    [Check]
    public void ALoopSteppingByTwoExpressionsDoesTheSecondAtTheEndOfItsBody()
    {
        string code = WrittenFragment("void main() { float s = 0.0; int j = 0; for (int i = 0; i < 2; i++, j++) { s += float(j); } gl_FragColor = vec4(s); }").Code;
        int loop = code.IndexOf("for (", StringComparison.Ordinal);
        Expect.True(loop >= 0, code);
        Expect.True(code.IndexOf("j++);", loop, StringComparison.Ordinal) > code.IndexOf("s += ", loop, StringComparison.Ordinal), code);
    }

    [Check]
    public void ACommaAfterAnExpressionThatChangesNothingIsWorthItsLast()
    {
        string code = WrittenFragment("void main() { float a = (1.0, 2.0); gl_FragColor = vec4(a); }").Code;
        Expect.True(code.Contains("= 2.0;", StringComparison.Ordinal), code);
        Expect.Throws<GlslException>(() => WrittenFragment("void main() { float b = 0.0; float a = (b = 1.0, 2.0); gl_FragColor = vec4(a + b); }"));
    }

    [Check]
    public void AUniformTheShaderNeverReadsIsNotGiven()
    {
        GodotPassShader written = WrittenFragment("uniform vec2 Unused;\nuniform vec2 TextureSize;\nvoid main() { gl_FragColor = vec4(TextureSize, 0.0, 1.0); }");
        Expect.True(written.Uniforms.Any(uniform => uniform.Name == "TextureSize"));
        Expect.False(written.Uniforms.Any(uniform => uniform.Name == "Unused"));
    }

    [Check]
    public void APresetsCommentsAreSkippedAndItsNumbersReadAsFarAsTheyGo()
    {
        string path = Path.GetFullPath("commented.slangp");
        const string text = """
            /* A comment
               over lines */
            shaders = 1 /* one pass */
            shader0 = first.slang // the only one
            scale_type0 = source
            scale0 = 2.0.5
            BRIGHT = 0.75f
            """;
        RetroArchPreset preset = RetroArchPreset.Read(path, _ => text);
        Expect.Equal(Path.Combine(Path.GetDirectoryName(path)!, "first.slang"), preset.Passes.Single().Shader);
        Expect.Equal(new PassScale(ScaleKind.Source, 2, 0), preset.Passes.Single().ScaleX);
        Expect.Equal(0.75f, preset.Parameter("BRIGHT"));
    }

    [Check]
    public void TheFilterIsOffByDefaultAndTheGameLayerOverridesTheHomeLayer()
    {
        var home = new Dictionary<string, string>();
        var game = new Dictionary<string, string>();
        var settings = new LayeredSettings(home, game);
        Expect.Equal(null, PlayerSettings.Filter.In(settings));
        PlayerSettings.Filter.Set(home, "crt/royale.slangp");
        Expect.Equal("crt/royale.slangp", PlayerSettings.Filter.In(settings));
        PlayerSettings.Filter.Set(game, null);
        Expect.Equal(null, PlayerSettings.Filter.In(settings));
    }
}
