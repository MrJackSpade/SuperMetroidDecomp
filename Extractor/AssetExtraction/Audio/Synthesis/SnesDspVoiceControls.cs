using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>One S-DSP voice's registers, in its sixteen-byte block at $00 + 16 × voice.</summary>
internal readonly partial struct SnesDspVoiceControls
{
    /// <summary>DSP register file receiving writes for the selected voice.</summary>
    private readonly ManagedSnesDsp dsp;
    /// <summary>Sixteen-byte base address of this voice's register block.</summary>
    private readonly int block;

    /// <summary>Binds voice <paramref name="index"/> (0-7).</summary>
    /// <param name="dsp">The DSP the voice belongs to.</param>
    /// <param name="index">The voice's number, 0 through 7, sixteen times which is where its registers start.</param>
    /// <exception cref="ArgumentOutOfRangeException">The DSP has no such voice.</exception>
    public SnesDspVoiceControls(ManagedSnesDsp dsp, int index)
    {
        this.dsp = Ensure.NotNull(dsp);
        if ((uint)index > SnesDspRegisterLayout.VoiceIndexMask)
            throw new ArgumentOutOfRangeException(nameof(index), index, "The S-DSP has eight voices.");
        block = index * SnesDspRegisterLayout.VoiceStride;
    }

    /// <summary>VxVOLL ($x0) / VxVOLR ($x1): signed voice volume.</summary>
    /// <param name="side">The output channel.</param>
    /// <param name="volume">The volume, -128 through 127, below zero turning the voice's phase over on that side.</param>
    public void WriteVolume(DspStereoSide side, int volume) =>
        Write(side == DspStereoSide.Left ? DspVoiceRegister.VolumeLeft : DspVoiceRegister.VolumeRight, unchecked((byte)checked((sbyte)volume)));

    /// <summary>VxPITCHL ($x2) then VxPITCHH ($x3): the pitch word, low byte first as the driver writes it.</summary>
    /// <param name="pitch">The step through the sample each cycle, $1000 being its own pitch; the DSP keeps fourteen bits.</param>
    public void WritePitch(int pitch)
    {
        Write(DspVoiceRegister.PitchLow, unchecked((byte)pitch));
        Write(DspVoiceRegister.PitchHigh, LittleEndianBytes.HighByte(pitch));
    }

    /// <summary>VxSRCN ($x4): the sample directory entry the voice plays.</summary>
    /// <param name="source">The entry's number, 0 through 255, read at the next key-on or loop.</param>
    public void WriteSource(int source) => Write(DspVoiceRegister.SourceNumber, source);

    /// <summary>VxADSR1 ($x5) then VxADSR2 ($x6): the envelope configuration, first byte first.</summary>
    /// <param name="adsr1">The attack rate in bits 0-3, the decay rate in 4-6, and in 7 whether the envelope is used.</param>
    /// <param name="adsr2">The sustain rate in bits 0-4 and the sustain level in 5-7.</param>
    public void WriteAdsr(int adsr1, int adsr2)
    {
        Write(DspVoiceRegister.Adsr1, adsr1);
        Write(DspVoiceRegister.Adsr2, adsr2);
    }

    /// <summary>VxGAIN ($x7): the gain mode and value used when ADSR is disabled.</summary>
    /// <param name="gain">With bit 7 clear, a constant level in bits 0-6; with it set, a mode in 5-6 and its rate in 0-4.</param>
    public void WriteGain(int gain) => Write(DspVoiceRegister.Gain, gain);

    /// <summary>
    /// Offsets a typed voice register from this voice's sixteen-byte block; a value outside a register byte is a
    /// managed-driver defect, never a silent truncation.
    /// </summary>
    /// <param name="register">The register, the same for each voice.</param>
    /// <param name="value">The byte, 0 through 255; any other throws.</param>
    private void Write(DspVoiceRegister register, int value) =>
        dsp.WriteRegister((byte)(block + SnesDspRegisterLayout.OffsetOf(register)), checked((byte)value));
}
