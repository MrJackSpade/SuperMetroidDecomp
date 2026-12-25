// Writes the Godot build profile the Android game's engine is built with (#4818): which of Godot's classes and build
// options it leaves out. It is the Godot editor's "Detect from Project" (editor/settings/editor_build_profile.cpp,
// EditorBuildProfileManager::_detect_from_project, Godot 4.7.2), step for step, with what the editor leaves to its
// "force detect" field found too: the classes the game's compiled C# names.
//
//   dotnet run Tools/AndroidEngine/BuildProfile.cs -- <godot project> <game assembly> <GodotSharp.dll> <profile out>
//
// The game assembly is the Android build's Engine.dll (Game/.godot/mono/temp/obj/ExportRelease/linux-bionic-arm64/),
// GodotSharp.dll the bindings it is built against. Godot itself, the editor the projects are built for, gives the class tree
// (--dump-extension-api) and the project's settings the build options are decided by. The tables below are Godot
// 4.7.2's: the tool refuses another Godot. See Docs/releases.md.
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

return BuildProfile.Main(args);

/// <summary>Finds what of Godot the game uses and writes the profile that leaves the rest out.</summary>
internal static partial class BuildProfile
{
    /// <summary>The Godot whose tables these are; the tool refuses any other.</summary>
    private const string GodotVersion = "4.7.2";

    // EditorBuildProfile's tables, in its BuildOption order: the SCons option, whether it is off by default, the value
    // that turns it off, and whether only a resource that asks for it keeps it.

    /// <summary>Every build option the editor decides, in the order it decides them, as each may hang on one before it.</summary>
    private static readonly (string Id, bool OffByDefault, bool OffValue, bool ExplicitUse)[] Options =
    [
        ("disable_3d", false, true, false),
        ("disable_navigation_2d", false, true, false),
        ("disable_navigation_3d", false, true, false),
        ("accesskit", false, false, false),
        ("sdl", false, false, false),
        ("disable_xr", false, true, false),
        ("module_openxr_enabled", false, false, false),
        ("wayland", false, false, false),
        ("x11", false, false, false),
        ("pulseaudio", false, false, false),
        ("alsa", false, false, false),
        ("rendering_device", false, false, false),
        ("forward_plus_renderer", false, false, false),
        ("forward_mobile_renderer", false, false, false),
        ("vulkan", false, false, false),
        ("d3d12", false, false, false),
        ("metal", false, false, false),
        ("opengl3", false, false, false),
        ("disable_physics_2d", false, true, false),
        ("module_godot_physics_2d_enabled", false, false, false),
        ("disable_physics_3d", false, true, false),
        ("module_godot_physics_3d_enabled", false, false, false),
        ("module_jolt_physics_enabled", false, false, false),
        ("module_text_server_fb_enabled", true, false, false),
        ("module_text_server_adv_enabled", false, false, false),
        ("module_freetype_enabled", false, false, false),
        ("brotli", false, false, false),
        ("graphite", false, false, false),
        ("module_msdfgen_enabled", false, false, true),
    ];

    /// <summary>The options each option is of no use without: it goes off where all of them are off.</summary>
    private static readonly Dictionary<string, string[]> OptionDependencies = new()
    {
        ["module_openxr_enabled"] = ["disable_xr"],
        ["forward_plus_renderer"] = ["rendering_device"],
        ["forward_mobile_renderer"] = ["rendering_device"],
        ["vulkan"] = ["forward_plus_renderer", "forward_mobile_renderer"],
        ["d3d12"] = ["forward_plus_renderer", "forward_mobile_renderer"],
        ["metal"] = ["forward_plus_renderer", "forward_mobile_renderer"],
        ["module_godot_physics_2d_enabled"] = ["disable_physics_2d"],
        ["module_godot_physics_3d_enabled"] = ["disable_physics_3d"],
        ["module_jolt_physics_enabled"] = ["disable_physics_3d"],
        ["module_freetype_enabled"] = ["module_text_server_adv_enabled"],
        ["brotli"] = ["module_text_server_adv_enabled"],
        ["graphite"] = ["module_text_server_adv_enabled"],
    };

    /// <summary>The classes that keep each option, where the game uses any of them.</summary>
    private static readonly Dictionary<string, string[]> OptionClasses = new()
    {
        ["disable_3d"] = ["Node3D"],
        ["disable_navigation_2d"] = ["NavigationAgent2D", "NavigationLink2D", "NavigationMeshSourceGeometryData2D", "NavigationObstacle2D", "NavigationPolygon", "NavigationRegion2D"],
        ["disable_navigation_3d"] = ["NavigationAgent3D", "NavigationLink3D", "NavigationMeshSourceGeometryData3D", "NavigationObstacle3D", "NavigationRegion3D"],
        ["disable_xr"] = ["XRBodyModifier3D", "XRBodyTracker", "XRControllerTracker", "XRFaceModifier3D", "XRFaceTracker", "XRHandModifier3D", "XRHandTracker", "XRInterface", "XRInterfaceExtension", "XRNode3D", "XROrigin3D", "XRPose", "XRPositionalTracker", "XRServer", "XRTracker", "XRVRS"],
        ["rendering_device"] = ["RenderingDevice"],
        ["disable_physics_2d"] = ["CollisionObject2D", "CollisionPolygon2D", "CollisionShape2D", "Joint2D", "PhysicsServer2D", "PhysicsServer2DManager", "ShapeCast2D", "RayCast2D", "TouchScreenButton"],
        ["disable_physics_3d"] = ["CollisionObject3D", "CollisionPolygon3D", "CollisionShape3D", "CSGShape3D", "GPUParticlesAttractor3D", "GPUParticlesCollision3D", "Joint3D", "PhysicalBoneSimulator3D", "PhysicsServer3D", "PhysicsServer3DManager", "PhysicsServer3DRenderingServerHandler", "RayCast3D", "SoftBody3D", "SpringArm3D", "VehicleWheel3D"],
        ["module_text_server_adv_enabled"] = ["CanvasItem", "Label3D", "TextServerAdvanced"],
    };

    // The project settings that keep an option, by the values that do.
    /// <summary>The settings that keep each option, any one of them at any one of its values being enough.</summary>
    private static readonly Dictionary<string, (string Setting, object[] Values)[]> OptionSettings = new()
    {
        ["module_openxr_enabled"] = [("xr/openxr/enabled", [true])],
        ["wayland"] = [("display/display_server/driver.linuxbsd", ["default", "wayland"])],
        ["x11"] = [("display/display_server/driver.linuxbsd", ["default", "x11"])],
        ["rendering_device"] =
        [
            ("rendering/renderer/rendering_method", ["forward_plus", "mobile"]),
            ("rendering/renderer/rendering_method.mobile", ["forward_plus", "mobile"]),
            ("rendering/renderer/rendering_method.web", ["forward_plus", "mobile"]),
        ],
        ["vulkan"] = Drivers("vulkan", ["", ".windows", ".linuxbsd", ".android", ".ios", ".macos"], "fallback_to_vulkan"),
        ["d3d12"] = Drivers("d3d12", ["", ".windows", ".linuxbsd", ".android", ".ios", ".macos"], "fallback_to_d3d12"),
        ["metal"] = Drivers("metal", ["", ".ios", ".macos"], null),
        ["opengl3"] =
        [
            ("rendering/renderer/rendering_method", ["gl_compatibility"]),
            ("rendering/renderer/rendering_method.mobile", ["gl_compatibility"]),
            ("rendering/renderer/rendering_method.web", ["gl_compatibility"]),
            ("rendering/rendering_device/fallback_to_opengl3", [true]),
        ],
        ["module_godot_physics_3d_enabled"] = [("physics/3d/physics_engine", ["DEFAULT", "GodotPhysics3D"])],
        ["module_jolt_physics_enabled"] = [("physics/3d/physics_engine", ["Jolt Physics"])],
        ["module_msdfgen_enabled"] = [("gui/theme/default_font_multichannel_signed_distance_field", [true])],
    };

    // The options no setting of the project's keeps, since the player chooses in play what needs them (#4898): the
    // renderers RENDERER offers on Android besides OpenGL (Engine.Core.Renderer.Offered), Vulkan by Godot's Mobile
    // renderer and by Forward+.

    /// <summary>The options kept whatever the project's files and settings say.</summary>
    private static readonly string[] ChosenInPlay = ["rendering_device", "forward_plus_renderer", "forward_mobile_renderer", "vulkan"];

    // ADD_CLASS_DEPENDENCY in Godot's classes: a class needs these besides its parents.
    /// <summary>The classes kept with each class that is used.</summary>
    private static readonly Dictionary<string, string[]> ClassDependencies = new()
    {
        ["AcceptDialog"] = ["Button"],
        ["ColorPicker"] = ["LineEdit", "MenuButton", "PopupMenu"],
        ["ConfirmationDialog"] = ["Button"],
        ["FileDialog"] = ["Button", "ConfirmationDialog", "LineEdit", "OptionButton", "Tree"],
        ["GraphEdit"] = ["Button", "GraphFrame", "GraphNode", "HScrollBar", "SpinBox", "VScrollBar"],
        ["LineEdit"] = ["PopupMenu"],
        ["MenuBar"] = ["PopupMenu"],
        ["MenuButton"] = ["PopupMenu"],
        ["OptionButton"] = ["PopupMenu"],
        ["RichTextLabel"] = ["PopupMenu", "RegEx"],
        ["SpinBox"] = ["LineEdit"],
        ["TabContainer"] = ["Button", "TabBar"],
        ["TextEdit"] = ["HScrollBar", "PopupMenu", "Timer", "VScrollBar"],
        ["Tree"] = ["HScrollBar", "HSlider", "LineEdit", "Popup", "TextEdit", "Timer", "VScrollBar"],
    };

    // Godot's modules the game does not use (#4823), which the editor does not decide: each is left out with
    // module_<name>_enabled=false. A module goes only when nothing of it is reached. The tool refuses to write the
    // profile if the game uses one of a module's classes (every class its register_types.cpp registers that the game
    // could reach, Godot 4.7.2's), if the project holds a file of one of its formats that is not imported, or if an
    // import needs it. Kept, and why:
    // - mono: the game.
    // - mbedtls: HTTPS, through HttpClient, to GitHub.
    // - text_server_adv, freetype: fonts, and the flags' emoji, which only HarfBuzz joins.
    // - svg: Godot's default theme draws its icons from SVG.
    // - webp: imported textures are stored as WebP.
    // - jpg, bmp, tga: a RetroArch preset's pictures, which RetroArch reads as PNG, JPEG, BMP or TGA, are read with
    //   Image.LoadFromFile.
    // - ogg, vorbis: the game's sounds and music.
    // - interactive_music: a sound of layers is an AudioStreamSynchronized.
    // camera and objectdb_profiler register no class the game could reach: the platforms' camera feeds, a debugger.

    /// <summary>Each module left out: its name, the classes and the endings of files that would need it, and why the game does not.</summary>
    private static readonly (string Module, string[] Classes, string[] Extensions, string Why)[] ModulesLeftOut =
    [
        ("gdscript", ["GDScript"], [".gd"], "the game is all C#"),
        ("enet", ["ENetConnection", "ENetMultiplayerPeer", "ENetPacketPeer"], [], "no networking but HTTPS"),
        ("multiplayer", ["MultiplayerSpawner", "MultiplayerSynchronizer", "OfflineMultiplayerPeer", "SceneMultiplayer", "SceneReplicationConfig"], [], "no networking but HTTPS"),
        ("webrtc", ["WebRTCDataChannel", "WebRTCDataChannelExtension", "WebRTCMultiplayerPeer", "WebRTCPeerConnection", "WebRTCPeerConnectionExtension"], [], "no networking but HTTPS"),
        ("websocket", ["WebSocketMultiplayerPeer", "WebSocketPeer"], [], "no networking but HTTPS"),
        ("upnp", ["UPNP", "UPNPDevice"], [], "no networking but HTTPS"),
        ("jsonrpc", ["JSONRPC"], [], "no networking but HTTPS"),
        ("gltf", ["GLTFAccessor", "GLTFAnimation", "GLTFBufferView", "GLTFCamera", "GLTFDocument", "GLTFDocumentExtension", "GLTFDocumentExtensionConvertImporterMesh", "GLTFLight", "GLTFMesh", "GLTFNode", "GLTFObjectModelProperty", "GLTFPhysicsBody", "GLTFPhysicsShape", "GLTFSkeleton", "GLTFSkin", "GLTFSpecGloss", "GLTFState", "GLTFTexture", "GLTFTextureSampler"], [".gltf", ".glb"], "no 3D models are loaded"),
        ("fbx", ["FBXDocument", "FBXState"], [".fbx"], "no 3D models are loaded"),
        ("csg", ["CSGBox3D", "CSGCombiner3D", "CSGCylinder3D", "CSGMesh3D", "CSGPolygon3D", "CSGPrimitive3D", "CSGShape3D", "CSGSphere3D", "CSGTorus3D"], [], "no 3D models are loaded"),
        ("noise", ["FastNoiseLite", "Noise", "NoiseTexture2D", "NoiseTexture3D"], [], "the game's noise is its shaders' own"),
        ("regex", ["RegEx", "RegExMatch"], [], "the game's C# uses .NET's regular expressions"),
        ("zip", ["ZIPPacker", "ZIPReader"], [], "the game's C# reads zips with .NET's System.IO.Compression"),
        ("theora", ["VideoStreamTheora"], [".ogv"], "no video"),
        ("mp3", ["AudioStreamMP3"], [".mp3"], "the game's sounds are Ogg Vorbis and WAV"),
        ("camera", [], [], "no camera"),
        ("mobile_vr", ["MobileVRInterface"], [], "no XR"),
        ("visual_shader", ["VisualShader", "VisualShaderNode"], [], "the game's shaders are code"),
        ("objectdb_profiler", [], [], "a debugging tool"),
        ("basis_universal", [], [".basis"], "no texture is imported as Basis Universal"),
        ("dds", [], [".dds"], "no picture the game reads is DDS"),
        ("hdr", [], [".hdr"], "no picture the game reads is HDR"),
        ("ktx", [], [".ktx", ".ktx2"], "no picture the game reads is KTX"),
        ("tinyexr", [], [".exr"], "no picture the game reads is EXR"),
    ];

    // Classes the engine needs whatever the project uses, with every class made from them.

    /// <summary>The classes kept, with all that derive from them, whether anything names them or not.</summary>
    private static readonly string[] AlwaysUsed = ["Font", "InputEvent", "ShaderInclude", "StyleBox", "Window"];

    // The resource a file of the project is, by its extension, where it is not imported and not a scene's text.

    /// <summary>The class a file of each ending is loaded as, the ending with its dot.</summary>
    private static readonly Dictionary<string, string> ResourceOfExtension = new(StringComparer.OrdinalIgnoreCase)
    {
        [".cs"] = "CSharpScript",
        [".json"] = "JSON",
        [".gdshader"] = "Shader",
        [".gdshaderinc"] = "ShaderInclude",
    };

    /// <summary>The settings that keep a graphics driver: its being named on any of some platforms, or fallen back to.</summary>
    /// <param name="driver">The driver, as the settings name it.</param>
    /// <param name="platforms">What the setting's name ends in for each platform; empty for the one of all.</param>
    /// <param name="fallback">The setting that falls back to the driver; null where there is none.</param>
    private static (string, object[])[] Drivers(string driver, string[] platforms, string? fallback)
    {
        var settings = platforms.Select(platform => ($"rendering/rendering_device/driver{platform}", new object[] { driver })).ToList();
        if (fallback is not null)
            settings.Add(($"rendering/rendering_device/{fallback}", [true]));
        return [.. settings];
    }

    /// <summary>Windows's own: which failures of this program it shows in a dialog.</summary>
    /// <param name="mode">The failures kept from being shown, a bit each.</param>
    /// <returns>What they were before.</returns>
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    /// <summary>Writes the profile; what goes wrong is written whole to the console's error output.</summary>
    /// <param name="args">The Godot project, the game's assembly, GodotSharp.dll and the profile to write.</param>
    /// <returns>The program's exit code: 0 when it is written, 1 when something failed.</returns>
    public static int Main(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            if (args.Length != 4)
                throw new ArgumentException("Give the Godot project, the game assembly, GodotSharp.dll and the profile to write.");
            Write(args[0], args[1], args[2], args[3]);
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    /// <summary>The path of the Godot editor the projects are built for, which the engine's Tools/godot-editor.ps1 finds.</summary>
    /// <param name="file">Left out: the compiler gives this file's own path, by which the repository is found.</param>
    /// <exception cref="InvalidOperationException">It is not installed.</exception>
    private static string GodotEditor([System.Runtime.CompilerServices.CallerFilePath] string file = "")
    {
        string script = Path.Combine(Path.GetDirectoryName(file)!, "..", "..", "Engine", "Tools", "godot-editor.ps1");
        var start = new ProcessStartInfo("pwsh") { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (string argument in new[] { "-NoProfile", "-NonInteractive", "-File", script })
            start.ArgumentList.Add(argument);
        using Process run = Process.Start(start) ?? throw new InvalidOperationException("pwsh could not be started.");
        Task<string> error = run.StandardError.ReadToEndAsync();
        string output = run.StandardOutput.ReadToEnd();
        run.WaitForExit();
        return run.ExitCode == 0 ? output.Trim() : throw new InvalidOperationException($"{script} failed ({run.ExitCode}):\n{error.Result}");
    }

    /// <summary>Finds the classes used, decides the options and the modules by them, and writes the profile.</summary>
    /// <param name="project">The Godot project's folder.</param>
    /// <param name="assembly">The path of the game's compiled C#.</param>
    /// <param name="godotSharp">The path of the bindings it is built against.</param>
    /// <param name="output">The path of the profile written.</param>
    /// <exception cref="InvalidOperationException">The game uses something of a module that is to be left out, or Godot is of another version.</exception>
    private static void Write(string project, string assembly, string godotSharp, string output)
    {
        string godot = GodotEditor();
        string work = Directory.CreateTempSubdirectory("build-profile-").FullName;
        try
        {
            (Dictionary<string, string?> parents, HashSet<string> core) = ClassTree(godot, work);
            Dictionary<string, JsonElement> settings = Settings(godot, project, work);

            var used = new HashSet<string>(StringComparer.Ordinal);
            var buildDeps = new HashSet<string>(StringComparer.Ordinal);
            var rawExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            ScanProject(project, project, used, buildDeps, rawExtensions);
            int fromFiles = used.Count;
            foreach (string named in NamedByAssembly(assembly, godotSharp))
                used.Add(named);
            Console.WriteLine($"{fromFiles} classes from the project's files; {used.Count} with those the game's C# names.");

            foreach (string always in AlwaysUsed)
            {
                used.Add(always);
                foreach (string name in parents.Keys.Where(name => IsParent(parents, name, always)))
                    used.Add(name);
            }

            // Every used class, the classes it depends on, and its parents.
            var all = new HashSet<string>(StringComparer.Ordinal);
            foreach (string name in used)
            {
                if (!parents.ContainsKey(name))
                    continue;
                foreach (string dependency in ClassDependencies.GetValueOrDefault(name, []))
                    all.Add(dependency);
                for (string? c = name; c is not null; c = parents[c])
                    all.Add(c);
            }

            // A Node or Resource of Godot's own not used is left out, but for one whose parent is left out already.
            var disabled = new SortedSet<string>(StringComparer.Ordinal);
            foreach (string name in parents.Keys)
            {
                if (!core.Contains(name))
                    continue;
                if (name != "Resource" && name != "Node" && !IsParent(parents, name, "Resource") && !IsParent(parents, name, "Node"))
                    continue;
                if (all.Contains(name))
                    continue;
                string? parent = parents[name];
                if (parent is null || all.Contains(parent))
                    disabled.Add(name);
            }

            // The build options, as the editor decides them after its classes.
            var off = Options.ToDictionary(option => option.Id, option => option.OffByDefault);
            foreach ((string id, _, _, bool explicitUse) in Options)
            {
                if (ChosenInPlay.Contains(id))
                    continue;

                if (OptionDependencies.TryGetValue(id, out string[]? dependencies) && dependencies.All(dependency => off[dependency]))
                {
                    off[id] = true;
                    continue;
                }

                bool skip = false, ignore = true;
                if (OptionClasses.TryGetValue(id, out string[]? classes))
                {
                    if (classes.Any(name => all.Contains(name) && !disabled.Contains(name)))
                        continue;
                    ignore = false;
                }

                if (OptionSettings.TryGetValue(id, out var keep))
                {
                    if (keep.Any(entry => entry.Values.Any(value => Equal(settings[entry.Setting], value))))
                        continue;
                    ignore = false;
                }

                if (buildDeps.Contains(id))
                    continue;
                if (explicitUse)
                    ignore = false;
                if (!skip && !ignore)
                    off[id] = true;
            }

            foreach ((string module, string[] classes, string[] extensions, _) in ModulesLeftOut)
            {
                foreach (string name in classes)
                {
                    if (!parents.ContainsKey(name))
                        throw new InvalidDataException($"Godot has no class {name}, which the module {module} is left out by.");
                    if (all.Contains(name))
                        throw new InvalidOperationException($"The game uses {name}, of the module {module}, which the profile leaves out (#4823). Take the module out of ModulesLeftOut.");
                }

                foreach (string extension in extensions.Where(rawExtensions.Contains))
                    throw new InvalidOperationException($"The project holds a {extension} file it does not import, which the module {module} reads and the profile leaves out (#4823). Take the module out of ModulesLeftOut.");
                if (buildDeps.Contains($"module_{module}_enabled"))
                    throw new InvalidOperationException($"An import of the project needs the module {module}, which the profile leaves out (#4823). Take the module out of ModulesLeftOut.");
            }

            var profile = new StringBuilder();
            using (var writer = new Utf8JsonWriter(new StringBuilderStream(profile), new JsonWriterOptions { Indented = true, IndentCharacter = '\t', IndentSize = 1, NewLine = "\n" }))
            {
                writer.WriteStartObject();
                writer.WriteString("type", "build_profile");
                writer.WriteStartArray("disabled_classes");
                foreach (string name in disabled)
                    writer.WriteStringValue(name);
                writer.WriteEndArray();
                writer.WriteStartObject("disabled_build_options");
                foreach ((string id, bool offByDefault, bool offValue, _) in Options)
                {
                    if (off[id] != offByDefault)
                        writer.WriteBoolean(id, off[id] ? offValue : !offValue);
                }

                foreach ((string module, _, _, _) in ModulesLeftOut)
                    writer.WriteBoolean($"module_{module}_enabled", false);

                writer.WriteEndObject();
                writer.WriteEndObject();
            }

            File.WriteAllText(output, profile.ToString() + "\n", new UTF8Encoding(false));
            Console.WriteLine($"{all.Count} classes kept, {disabled.Count} left out; options off: " +
                string.Join(", ", Options.Where(o => off[o.Id] != o.OffByDefault).Select(o => o.Id)) +
                $"; modules left out: {string.Join(", ", ModulesLeftOut.Select(m => m.Module))}. Written to {output}.");
        }
        finally
        {
            Directory.Delete(work, recursive: true);
        }
    }

    /// <summary>Whether a class derives from another, however far; none derives from itself.</summary>
    /// <param name="parents">Each class's parent, null for one with none.</param>
    /// <param name="name">The class looked up from.</param>
    /// <param name="ancestor">The class looked for.</param>
    private static bool IsParent(Dictionary<string, string?> parents, string name, string ancestor)
    {
        for (string? c = parents.GetValueOrDefault(name); c is not null; c = parents.GetValueOrDefault(c))
        {
            if (c == ancestor)
                return true;
        }

        return false;
    }

    /// <summary>Whether a setting has a value; one of another kind has not.</summary>
    /// <param name="setting">The setting as Godot gave it.</param>
    /// <param name="value">True, false or text.</param>
    /// <exception cref="InvalidOperationException">The value is of some other kind.</exception>
    private static bool Equal(JsonElement setting, object value) => value switch
    {
        bool b => setting.ValueKind is JsonValueKind.True or JsonValueKind.False && setting.GetBoolean() == b,
        string s => setting.ValueKind == JsonValueKind.String && setting.GetString() == s,
        _ => throw new InvalidOperationException($"A setting's value of {value.GetType()} is not compared."),
    };

    /// <summary>Godot's classes, each with its parent, and those that are Godot's own (not the editor's).</summary>
    /// <param name="godot">Godot's own path, which is run to tell them.</param>
    /// <param name="work">A folder for what it writes, removed when the tool ends.</param>
    /// <exception cref="InvalidOperationException">It is another version than <see cref="GodotVersion"/>.</exception>
    private static (Dictionary<string, string?>, HashSet<string>) ClassTree(string godot, string work)
    {
        Run(godot, work, "--headless", "--dump-extension-api");
        using JsonDocument api = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(work, "extension_api.json")));
        JsonElement header = api.RootElement.GetProperty("header");
        string version = $"{header.GetProperty("version_major").GetInt32()}.{header.GetProperty("version_minor").GetInt32()}.{header.GetProperty("version_patch").GetInt32()}";
        if (version != GodotVersion)
            throw new InvalidOperationException($"The projects are built for Godot {version}; this tool holds the tables of Godot {GodotVersion}'s editor_build_profile.cpp.");
        var parents = new Dictionary<string, string?>(StringComparer.Ordinal);
        var core = new HashSet<string>(StringComparer.Ordinal);
        foreach (JsonElement type in api.RootElement.GetProperty("classes").EnumerateArray())
        {
            string name = type.GetProperty("name").GetString()!;
            parents[name] = type.TryGetProperty("inherits", out JsonElement inherits) ? inherits.GetString() : null;
            if (type.GetProperty("api_type").GetString() == "core")
                core.Add(name);
        }

        return (parents, core);
    }

    /// <summary>The project's settings the build options are decided by, as Godot reads them.</summary>
    /// <param name="godot">Godot's own path, which is run on the project to tell them.</param>
    /// <param name="project">The Godot project's folder.</param>
    /// <param name="work">A folder for the script it runs and what that writes.</param>
    /// <returns>Each setting by its name; null for one the project and Godot both leave unset.</returns>
    private static Dictionary<string, JsonElement> Settings(string godot, string project, string work)
    {
        string[] keys = [.. OptionSettings.Values.SelectMany(entries => entries).Select(entry => entry.Setting).Distinct()];
        string script = Path.Combine(work, "settings.gd");
        string answer = Path.Combine(work, "settings.json");
        File.WriteAllText(script,
            "extends SceneTree\n\nfunc _init():\n\tvar values = {}\n" +
            string.Concat(keys.Select(key => $"\tvalues[\"{key}\"] = ProjectSettings.get_setting(\"{key}\", null)\n")) +
            $"\tvar file = FileAccess.open(\"{answer.Replace('\\', '/')}\", FileAccess.WRITE)\n\tfile.store_string(JSON.stringify(values))\n\tfile.close()\n\tquit()\n");
        Run(godot, work, "--headless", "--path", project, "--script", script);
        using JsonDocument values = JsonDocument.Parse(File.ReadAllBytes(answer));
        return values.RootElement.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.Clone());
    }

    /// <summary>Runs a program to its end, its output kept for the error it may end in.</summary>
    /// <param name="program">The program's file, or its name alone for one the system finds.</param>
    /// <param name="folder">The folder it is run in.</param>
    /// <param name="arguments">What it is given.</param>
    /// <exception cref="InvalidOperationException">It did not start, or its exit code was not 0.</exception>
    private static void Run(string program, string folder, params string[] arguments)
    {
        var start = new ProcessStartInfo(program) { WorkingDirectory = folder, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (string argument in arguments)
            start.ArgumentList.Add(argument);
        using Process process = Process.Start(start) ?? throw new InvalidOperationException($"{program} did not start.");
        Task<string> output = process.StandardOutput.ReadToEndAsync();
        Task<string> errors = process.StandardError.ReadToEndAsync();
        process.WaitForExit();
        if (process.ExitCode != 0)
            throw new InvalidOperationException($"{program} {string.Join(' ', arguments)} ended with {process.ExitCode}:\n{output.Result}\n{errors.Result}");
    }

    /// <summary>
    /// The classes the editor finds in the project's files (ResourceLoader::get_classes_used): a scene's or resource's
    /// text gives its nodes' and resources' types, an imported file the type it is imported as, any other resource its
    /// own type. Folders whose name begins with a dot, and folders holding .gdignore, are not the project's.
    /// </summary>
    /// <param name="root">The project's folder, handed on unread.</param>
    /// <param name="folder">The folder scanned, with every folder in it.</param>
    /// <param name="used">What the classes found are added to.</param>
    /// <param name="buildDeps">What the build options an import needs are added to.</param>
    /// <param name="rawExtensions">What the endings of the files that are not imported are added to.</param>
    private static void ScanProject(string root, string folder, HashSet<string> used, HashSet<string> buildDeps, HashSet<string> rawExtensions)
    {
        if (File.Exists(Path.Combine(folder, ".gdignore")))
            return;
        foreach (string file in Directory.EnumerateFiles(folder))
        {
            string extension = Path.GetExtension(file);
            if (extension is ".import" or ".uid")
                continue;
            if (File.Exists(file + ".import"))
            {
                Imported(file + ".import", used, buildDeps);
                continue;
            }

            rawExtensions.Add(extension);
            if (extension is ".tscn" or ".tres")
                TextResource(file, used);
            else if (ResourceOfExtension.TryGetValue(extension, out string? type))
                used.Add(type);
        }

        foreach (string sub in Directory.EnumerateDirectories(folder))
        {
            if (!Path.GetFileName(sub).StartsWith('.'))
                ScanProject(root, sub, used, buildDeps, rawExtensions);
        }
    }

    /// <summary>A line of a scene's or resource's text that begins a part of it: which part, and the fields it is begun with.</summary>
    [GeneratedRegex(@"^\[(gd_resource|gd_scene|sub_resource|node|resource)\b(.*)\]\s*$")]
    private static partial Regex Tag();

    /// <summary>The field that names a class, the name its first group.</summary>
    [GeneratedRegex(@"\btype=""([^""]+)""")]
    private static partial Regex TypeField();

    /// <summary>Finds the classes a scene's or resource's text names: its nodes', its resources' and its own.</summary>
    /// <param name="file">The file's path, a <c>.tscn</c> or a <c>.tres</c>.</param>
    /// <param name="used">What the classes are added to.</param>
    /// <exception cref="InvalidDataException">A resource in it names no class.</exception>
    private static void TextResource(string file, HashSet<string> used)
    {
        string? resourceType = null;
        foreach (string line in File.ReadLines(file))
        {
            Match tag = Tag().Match(line);
            if (!tag.Success)
                continue;
            Match type = TypeField().Match(tag.Groups[2].Value);
            switch (tag.Groups[1].Value)
            {
                case "gd_resource":
                    resourceType = type.Success ? type.Groups[1].Value : throw new InvalidDataException($"{file} names no resource type.");
                    break;
                case "sub_resource":
                    used.Add(type.Success ? type.Groups[1].Value : throw new InvalidDataException($"{file} has a sub_resource with no type."));
                    break;
                case "node":
                    if (type.Success)
                        used.Add(type.Groups[1].Value);
                    break;
                case "resource":
                    used.Add(resourceType ?? throw new InvalidDataException($"{file} has [resource] with no resource type."));
                    break;
            }
        }
    }

    /// <summary>Finds the class a file is imported as, and what its import needs of the engine; nothing for a file marked to be skipped.</summary>
    /// <param name="import">The path of the file's <c>.import</c>.</param>
    /// <param name="used">What the class is added to.</param>
    /// <param name="buildDeps">What the build options needed are added to.</param>
    /// <exception cref="InvalidDataException">It names no class.</exception>
    private static void Imported(string import, HashSet<string> used, HashSet<string> buildDeps)
    {
        string text = File.ReadAllText(import);
        // A file marked to be skipped is no resource of Godot's, and needs nothing of the engine.
        if (text.Contains("importer=\"skip\"", StringComparison.Ordinal))
            return;
        Match type = TypeField().Match(text);
        if (!type.Success)
            throw new InvalidDataException($"{import} names no type it is imported as.");
        used.Add(type.Groups[1].Value);
        // ResourceImporterDynamicFont::get_build_dependencies.
        if (text.Contains("importer=\"font_data_dynamic\"", StringComparison.Ordinal) &&
            text.Contains("multichannel_signed_distance_field=true", StringComparison.Ordinal))
        {
            buildDeps.Add("module_msdfgen_enabled");
        }

        // ResourceImporterTexture's compress/mode 4 is Basis Universal, which the engine decodes with that module.
        if (text.Contains("importer=\"texture\"", StringComparison.Ordinal) && text.Contains("compress/mode=4", StringComparison.Ordinal))
            buildDeps.Add("module_basis_universal_enabled");
    }

    /// <summary>Godot's classes the game's compiled C# names, as Godot names them.</summary>
    /// <param name="assembly">The path of the game's compiled C#.</param>
    /// <param name="godotSharp">The path of the bindings, which say what Godot calls each class where C# calls it otherwise.</param>
    private static IEnumerable<string> NamedByAssembly(string assembly, string godotSharp)
    {
        var godotNames = new Dictionary<string, string>(StringComparer.Ordinal);
        using (var pe = new PEReader(File.OpenRead(godotSharp)))
        {
            MetadataReader md = pe.GetMetadataReader();
            foreach (TypeDefinitionHandle handle in md.TypeDefinitions)
            {
                TypeDefinition type = md.GetTypeDefinition(handle);
                if (md.GetString(type.Namespace) != "Godot" || type.GetDeclaringType() != default)
                    continue;
                string name = md.GetString(type.Name);
                godotNames[name] = name;
                foreach (CustomAttributeHandle attributeHandle in type.GetCustomAttributes())
                {
                    CustomAttribute attribute = md.GetCustomAttribute(attributeHandle);
                    if (attribute.Constructor.Kind != HandleKind.MethodDefinition)
                        continue;
                    TypeDefinition attributeType = md.GetTypeDefinition(md.GetMethodDefinition((MethodDefinitionHandle)attribute.Constructor).GetDeclaringType());
                    if (md.GetString(attributeType.Name) != "GodotClassNameAttribute")
                        continue;
                    BlobReader value = md.GetBlobReader(attribute.Value);
                    value.ReadUInt16();
                    godotNames[name] = value.ReadSerializedString() ?? name;
                }
            }
        }

        using var game = new PEReader(File.OpenRead(assembly));
        MetadataReader gameMd = game.GetMetadataReader();
        var named = new HashSet<string>(StringComparer.Ordinal);
        foreach (TypeReferenceHandle handle in gameMd.TypeReferences)
        {
            TypeReference reference = gameMd.GetTypeReference(handle);
            if (reference.ResolutionScope.Kind != HandleKind.AssemblyReference)
                continue;
            AssemblyReference scope = gameMd.GetAssemblyReference((AssemblyReferenceHandle)reference.ResolutionScope);
            if (gameMd.GetString(scope.Name) != "GodotSharp" || gameMd.GetString(reference.Namespace) != "Godot")
                continue;
            if (godotNames.TryGetValue(gameMd.GetString(reference.Name), out string? godotName))
                named.Add(godotName);
        }

        return named;
    }

    /// <summary>Writes UTF-8 into a string builder, for the JSON writer.</summary>
    /// <param name="text">What the text is added to.</param>
    private sealed class StringBuilderStream(StringBuilder text) : Stream
    {
        /// <summary>False: it is only written.</summary>
        public override bool CanRead => false;

        /// <summary>False: it is written from end to end.</summary>
        public override bool CanSeek => false;

        /// <summary>True, always.</summary>
        public override bool CanWrite => true;

        /// <summary>Not told: it throws.</summary>
        /// <exception cref="NotSupportedException">Always.</exception>
        public override long Length => throw new NotSupportedException();

        /// <summary>Neither told nor set: it throws.</summary>
        /// <exception cref="NotSupportedException">Always.</exception>
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

        /// <summary>Does nothing: what is written is in the text at once.</summary>
        public override void Flush() { }

        /// <summary>Not done: it throws.</summary>
        /// <param name="buffer">Left as it is, since nothing is read into it.</param>
        /// <param name="offset">Not looked at.</param>
        /// <param name="count">Not looked at: not even reading 0 bytes is allowed.</param>
        /// <exception cref="NotSupportedException">Always.</exception>
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        /// <summary>Not done: it throws.</summary>
        /// <param name="offset">Not looked at: the text is only ever added to at its end.</param>
        /// <param name="origin">Not looked at either.</param>
        /// <exception cref="NotSupportedException">Always.</exception>
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        /// <summary>Not done: it throws.</summary>
        /// <param name="value">Not looked at: the text is as long as what is written to it.</param>
        /// <exception cref="NotSupportedException">Always.</exception>
        public override void SetLength(long value) => throw new NotSupportedException();

        /// <summary>Adds some bytes of UTF-8 to the text, each write whole characters of it.</summary>
        /// <param name="buffer">The bytes they are among.</param>
        /// <param name="offset">Where in it they begin.</param>
        /// <param name="count">How many they are.</param>
        public override void Write(byte[] buffer, int offset, int count) => text.Append(Encoding.UTF8.GetString(buffer, offset, count));
    }
}
