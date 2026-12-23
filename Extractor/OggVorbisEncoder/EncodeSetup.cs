using OggVorbisEncoder.Setup;
using OggVorbisEncoder.Setup.Templates;
using System;
using System.Collections.Generic;

namespace OggVorbisEncoder;

/// <summary>The template a stream is set up from, and the place on its scale of quality, with what is read from it at once.</summary>
public class EncodeSetup
{
    /// <summary>Every template, in the order they are tried: from 44 kilohertz down to 8, then those for any other rate.</summary>
    private static IEnumerable<ISetupTemplate> CreateTemplates()
    {
        return new ISetupTemplate[]
        {
            new Stereo44SetupDataTemplate(),
            new Uncoupled44SetupDataTemplate(),
            new Stereo32SetupDataTemplate(),
            new Uncoupled32SetupDataTemplate(),
            new Stereo22SetupDataTemplate(),
            new Uncoupled22SetupDataTemplate(),
            new Stereo16SetupDataTemplate(),
            new Uncoupled16SetupDataTemplate(),
            new Stereo11SetupDataTemplate(),
            new Uncoupled11SetupDataTemplate(),
            new Stereo8SetupDataTemplate(),
            new Uncoupled8SetupDataTemplate(),
            new StereoXSetupDataTemplate(),
            new UncoupledXSetupDataTemplate(),
            new StereoXXSetupDataTemplate(),
            new UncoupledXXSetupDataTemplate()
        };
    }


    /// <summary>The templates <see cref="GetBestMatch"/> looks through, made once.</summary>
    private static readonly IEnumerable<ISetupTemplate> SetupTemplates = CreateTemplates();

    /// <summary>A setup at one place of a template's scale, its low pass and thresholds mixed from the two steps about it.</summary>
    /// <param name="template">The tables for the stream's channels and sample rate.</param>
    /// <param name="baseSetting">The step, and how far on to the next, below the number of steps.</param>
    public EncodeSetup(ISetupTemplate template, double baseSetting)
    {
        Template = template;
        BaseSetting = baseSetting;

        var iS = (int)BaseSetting;
        var ds = BaseSetting - iS;

        LowPassKilohertz = template.PsyLowPass[iS] * (1 - ds) + template.PsyLowPass[iS + 1] * ds;

        AthFloatingDecibel = template.PsyAthFloat[iS] * (1 - ds) + template.PsyAthFloat[iS + 1] * ds;

        AthAbsoluteDecibel = template.PsyAthAbs[iS] * (1 - ds) + template.PsyAthAbs[iS + 1] * ds;

        AmplitudeTrackDbPerSec = -6;

        // too low/high an ATH floater is nonsensical, but doesn't break anything 
        if (AthFloatingDecibel > -80)
            AthFloatingDecibel = -80;

        if (AthFloatingDecibel < -200)
            AthFloatingDecibel = -200;

        if (AmplitudeTrackDbPerSec > 0)
            AmplitudeTrackDbPerSec = 0;

        if (AmplitudeTrackDbPerSec < -99999)
            AmplitudeTrackDbPerSec = -99999;
    }

    /// <summary>The tables the setup is made from.</summary>
    public ISetupTemplate Template { get; }

    /// <summary>The template's step of quality in its whole part, and in its fraction how far on to the next.</summary>
    public double BaseSetting { get; }

    /// <summary>The frequency, in kilohertz, past which nothing is written.</summary>
    public double LowPassKilohertz { get; }

    /// <summary>How far under the block's loudest the threshold of hearing is put, in decibels, from -200 to -80.</summary>
    public double AthFloatingDecibel { get; }

    /// <summary>The least that threshold's place may sink to in a quiet block, in decibels.</summary>
    public double AthAbsoluteDecibel { get; }

    /// <summary>How the stream's loudest dies away, in decibels a second: always -6.</summary>
    public double AmplitudeTrackDbPerSec { get; }

    /// <summary>The setup for a stream: the first template that takes its channels, its rate and its quality.</summary>
    /// <param name="channels">How many channels it has.</param>
    /// <param name="sampleRate">Its samples a second in each channel.</param>
    /// <param name="quality">Its quality on Vorbis's scale to 1, some templates' beginning below nought.</param>
    /// <exception cref="InvalidOperationException">No template takes such a stream.</exception>
    public static EncodeSetup GetBestMatch(
        int channels,
        int sampleRate,
        float quality)
    {
        foreach (var template in SetupTemplates)
        {
            if ((template.CouplingRestriction != -1)
                && (template.CouplingRestriction != channels))
                continue;

            if ((sampleRate < template.SampleRateMinRestriction)
                || (sampleRate > template.SampleRateMaxRestriction))
                continue;

            var map = template.QualityMapping;

            // the template matches.  Does the requested quality mode fall within this template's modes? 
            if ((quality < map[0])
                || (quality > map[template.Mappings]))
                continue;

            int j;
            for (j = 0; j < template.Mappings; ++j)
                if ((quality >= map[j]) && (quality < map[j + 1]))
                    break;

            // an all-points match
            double baseSetting;
            if (j == template.Mappings)
            {
                baseSetting = j - .001;
            }
            else
            {
                var low = map[j];
                var high = map[j + 1];
                var del = (quality - low) / (high - low);
                baseSetting = j + del;
            }

            return new EncodeSetup(template, baseSetting);
        }

        throw new InvalidOperationException("No matching template found");
    }
}
