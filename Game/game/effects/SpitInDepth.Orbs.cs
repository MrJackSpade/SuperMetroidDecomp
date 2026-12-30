using Engine.World.Effects;
using Engine.Content;
using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// The orbs: a shot of Draygon's wall cannons, the energy an enemy leaves and the eye door's spit.
/// </content>
public sealed partial class SpitInDepth
{
    /// <summary>
    /// A shot of Draygon's wall cannons: an orb as large as its picture, white at its heart in a shell of its green,
    /// pulsing; or, while it gathers, a mote of light where each of its picture's sparks lies. How bright its light is.
    /// </summary>
    /// <param name="form">The form it shows, which says whether it is still gathering its sparks.</param>
    /// <param name="shown">The picture itself.</param>
    /// <param name="colours">The colours it is shown in.</param>
    /// <param name="flicker">How strong it flickers for this frame, about 1.</param>
    private float ShowOrb(InDepthFormData form, Texture2D shown, Colours colours, float flicker)
    {
        _flame.Visible = false;
        _ring.Visible = false;
        float pulse = 1 + 0.1f * Mathf.Sin(_age * 22);
        if (form.Sparks == true)
        {
            _core.Visible = false;
            _shell.Visible = false;
            IReadOnlyList<Vector2> sparks = SparksOf(shown);
            for (int i = 0; i < _motes.Count || i < sparks.Count; i++)
            {
                if (i >= _motes.Count)
                {
                    MeshInstance3D made = Solid();
                    made.Mesh = Sphere(0.9f);
                    _root.AddChild(made);
                    _motes.Add(made);
                }

                _motes[i].Visible = i < sparks.Count;
                if (i < sparks.Count)
                {
                    _motes[i].Position = new Vector3(sparks[i].X, -sparks[i].Y, 3);
                    Paint(_motes[i], Shown(colours.Hot, CoreShows * flicker));
                }
            }

            _halo.Scale = new Vector3(8, 8, 1);
            Tint(_halo, colours.Mid with { A = HaloShows * 0.4f });
            return 0.35f;
        }

        foreach (MeshInstance3D mote in _motes)
            mote.Visible = false;
        float radius = Math.Max(1f, ExtentOf(shown).X / 2);
        _core.Visible = true;
        _core.Mesh = Sphere(radius * 0.7f);
        _core.Position = Vector3.Zero;
        _core.Scale = new Vector3(pulse, pulse, pulse);
        // A cannon's orb blazes: its heart at full, its shell and halo twice as strong as a spit's, and it lights the
        // room strongly (the owner's, 2026-12-01: far too dim, and lighting nothing).
        Paint(_core, Colors.White.Lerp(colours.Hot, 0.25f));
        _shell.Visible = true;
        _shell.Mesh = Sphere(radius * flicker);
        _shell.Position = Vector3.Zero;
        _shell.Scale = new Vector3(pulse, pulse, pulse);
        Tint(_shell, colours.Mid.Lightened(0.35f) with { A = ShellShows * 3 });
        _halo.Scale = new Vector3(radius * 6, radius * 6, 1);
        Tint(_halo, colours.Mid with { A = HaloShows * 2 });
        return 2.5f;
    }

    /// <summary>The motes of light of a cannon's gathering sparks, made as many are needed and kept.</summary>
    private readonly List<MeshInstance3D> _motes = [];

    /// <summary>
    /// Energy to be picked up: its orb white at its heart in a shell of its magenta, and the ring of light it throws off,
    /// each as its picture's stage has it, all as large as its picture. How bright its light is.
    /// </summary>
    /// <param name="form">The form it shows, which says its stage; one it is not built for throws.</param>
    /// <param name="shown">The picture itself, which its size is taken from.</param>
    /// <param name="colours">The colours it is shown in.</param>
    private float ShowEnergy(InDepthFormData form, Texture2D shown, Colours colours)
    {
        if (form.Stage is not { } at || !_told.EnergyStages.TryGetValue(at, out InDepthEnergyStageData? stage))
            throw new InvalidOperationException($"The energy shows a form of no stage it is built for: \"{form.Stage}\".");
        (float core, float shell, float ring, float strength) = ((float)stage.Core, (float)stage.Shell, (float)stage.Ring, (float)stage.Strength);
        _flame.Visible = false;
        float radius = Math.Max(2f, ExtentOf(shown).X / 2);
        float pulse = 1 + 0.06f * Mathf.Sin(_age * 9);
        _core.Visible = true;
        _core.Mesh = Sphere(radius * core * pulse);
        _core.Position = Vector3.Zero;
        Paint(_core, Shown(colours.Hot.Lerp(Colors.White, 0.5f), CoreShows * (0.6f + 0.4f * strength)));
        _shell.Visible = true;
        _shell.Mesh = Sphere(radius * shell * pulse);
        _shell.Position = Vector3.Zero;
        Tint(_shell, colours.Mid with { A = ShellShows * (0.5f + 0.5f * strength) });
        _ring.Visible = ring > 0;
        float across = radius * 2 * ring / RingAcross;
        _ring.Scale = new Vector3(across, across, across);
        _ring.Rotation = new Vector3(Mathf.Pi / 2, 0, 0);
        Tint(_ring, colours.Mid with { A = 0.5f * strength });
        _halo.Scale = new Vector3(radius * 5, radius * 5, 1);
        Tint(_halo, colours.Mid with { A = HaloShows * strength });
        return 0.6f * strength;
    }

    /// <summary>The eye door's spit: its ring tightening and filling into a ball as its picture goes; how bright its light is.</summary>
    /// <param name="form">The form it shows, which says its stage; one it is not built for throws.</param>
    /// <param name="colours">The colours it is shown in.</param>
    private float ShowEnergyBall(InDepthFormData form, Colours colours)
    {
        _flame.Visible = false;
        if (form.Stage is not { } at || !_told.EnergyBallStages.TryGetValue(at, out InDepthEnergyBallStageData? stage))
            throw new InvalidOperationException($"The eye door's spit shows a form of no stage it is built for: \"{form.Stage}\".");
        (float ring, float ringStrength, float core, float shell, float light) = ((float)stage.Ring, (float)stage.RingStrength, (float)stage.Core, (float)stage.Shell, (float)stage.Light);
        float pulse = 1 + 0.08f * Mathf.Sin(_age * 18);
        _ring.Visible = ring > 0;
        _ring.Scale = new Vector3(ring, ring, ring);
        Tint(_ring, colours.Mid with { A = ringStrength * 0.6f });
        _core.Visible = core > 0;
        if (core > 0)
        {
            _core.Mesh = Sphere(core);
            _core.Scale = new Vector3(pulse, pulse, pulse);
            _core.Position = Vector3.Zero;
            Paint(_core, Shown(colours.Hot, CoreShows));
        }

        _shell.Visible = shell > 0;
        if (shell > 0)
        {
            _shell.Mesh = Sphere(shell);
            _shell.Scale = new Vector3(pulse, pulse, pulse);
            _shell.Position = Vector3.Zero;
            Tint(_shell, colours.Mid with { A = ShellShows });
        }

        _halo.Scale = new Vector3(10 + 8 * light, 10 + 8 * light, 1);
        Tint(_halo, colours.Mid with { A = HaloShows * (0.5f + 0.5f * light) });
        return light;
    }
}
