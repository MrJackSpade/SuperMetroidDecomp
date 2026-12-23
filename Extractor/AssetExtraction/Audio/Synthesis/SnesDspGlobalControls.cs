namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>The S-DSP's global registers.</summary>
/// <param name="dsp">The DSP the registers belong to.</param>
internal readonly partial struct SnesDspGlobalControls(ManagedSnesDsp dsp)
{
    /// <summary>MVOLL ($0C) / MVOLR ($1C): signed master volume.</summary>
    /// <param name="side">The output channel.</param>
    /// <param name="volume">The volume, -128 through 127, below zero turning the channel's phase over.</param>
    public void WriteMasterVolume(DspStereoSide side, int volume) => Write(
        side == DspStereoSide.Left ? DspGlobalRegister.MasterVolumeLeft : DspGlobalRegister.MasterVolumeRight, SignedRegisterByte(volume));

    /// <summary>EVOLL ($2C) / EVOLR ($3C): signed echo return volume.</summary>
    /// <param name="side">The output channel.</param>
    /// <param name="volume">How much of the filtered echo is added to it, -128 through 127.</param>
    public void WriteEchoVolume(DspStereoSide side, int volume) => Write(
        side == DspStereoSide.Left ? DspGlobalRegister.EchoVolumeLeft : DspGlobalRegister.EchoVolumeRight, SignedRegisterByte(volume));

    /// <summary>KON ($4C): starts the selected voices.</summary>
    /// <param name="voices">The voices started; the others play on as they were.</param>
    public void KeyOn(DspVoiceMask voices) => Write(DspGlobalRegister.KeyOn, voices);

    /// <summary>KOFF ($5C): releases the selected voices.</summary>
    /// <param name="voices">The voices released; the others play on as they were.</param>
    public void KeyOff(DspVoiceMask voices) => Write(DspGlobalRegister.KeyOff, voices);

    /// <summary>FLG ($6C): control bits and noise rate.</summary>
    /// <param name="flags">Reset, mute and echo-write-disable, with the noise rate in the low five bits.</param>
    public void WriteFlags(DspFlags flags) => Write(DspGlobalRegister.Flags, flags.Value);

    /// <summary>EFB ($0D): signed echo feedback.</summary>
    /// <param name="feedback">How much of the filtered echo goes back into the echo buffer, -128 through 127.</param>
    public void WriteEchoFeedback(int feedback) => Write(DspGlobalRegister.EchoFeedback, SignedRegisterByte(feedback));

    /// <summary>PMON ($2D): voices whose pitch the previous voice's output modulates.</summary>
    /// <param name="voices">Every voice so modulated; the rest are not.</param>
    public void WritePitchModulation(DspVoiceMask voices) => Write(DspGlobalRegister.PitchModulation, voices);

    /// <summary>NON ($3D): voices that play noise instead of their sample.</summary>
    /// <param name="voices">Every voice that plays noise; the rest play samples.</param>
    public void WriteNoiseEnable(DspVoiceMask voices) => Write(DspGlobalRegister.NoiseEnable, voices);

    /// <summary>EON ($4D): voices fed into the echo buffer.</summary>
    /// <param name="voices">Every voice that echoes; the rest do not.</param>
    public void WriteEchoEnable(DspVoiceMask voices) => Write(DspGlobalRegister.EchoEnable, voices);

    /// <summary>DIR ($5D): the APU RAM page of the BRR sample directory.</summary>
    /// <param name="page">The high byte of the directory's address, whose low byte is zero.</param>
    public void WriteSourceDirectory(int page) => Write(DspGlobalRegister.SourceDirectory, page);

    /// <summary>ESA ($6D): the APU RAM page where the echo buffer starts.</summary>
    /// <param name="page">The high byte of the buffer's address, whose low byte is zero.</param>
    public void WriteEchoBufferPage(int page) => Write(DspGlobalRegister.EchoBufferAddress, page);

    /// <summary>EDL ($7D): the stored echo delay byte (the DSP uses its low four bits).</summary>
    /// <param name="delay">The byte; each step of its low four bits is 512 samples of delay.</param>
    public void WriteEchoDelay(int delay) => Write(DspGlobalRegister.EchoDelay, delay);

    /// <summary>FIR coefficient <paramref name="tap"/> (0-7) at $0F + 16 × tap: a signed filter coefficient.</summary>
    /// <param name="tap">The echo filter's tap: 0 weighs the oldest of the last eight echo samples, 7 the newest.</param>
    /// <param name="coefficient">The tap's weight, -128 through 127.</param>
    /// <exception cref="ArgumentOutOfRangeException">The filter has no such tap.</exception>
    public void WriteFirCoefficient(int tap, int coefficient)
    {
        if ((uint)tap > SnesDspRegisterLayout.VoiceIndexMask)
            throw new ArgumentOutOfRangeException(nameof(tap), tap, "The echo FIR has eight taps.");
        dsp.WriteRegister(unchecked((byte)(SnesDspRegisterLayout.FirstFirCoefficient + tap * SnesDspRegisterLayout.VoiceStride)),
            SignedRegisterByte(coefficient));
    }

    /// <summary>
    /// The register byte holding a signed value from -128 through 127 in two's complement; a value outside that range
    /// is a managed-driver defect, never a silent truncation.
    /// </summary>
    /// <param name="value">The signed value; one out of range throws.</param>
    private static byte SignedRegisterByte(int value) => unchecked((byte)checked((sbyte)value));

    /// <summary>Writes a typed global register at its exact DSP address; a value outside a register byte is a managed-driver defect.</summary>
    /// <param name="register">The global register.</param>
    /// <param name="value">The byte, 0 through 255; any other throws.</param>
    private void Write(DspGlobalRegister register, int value) =>
        dsp.WriteRegister(checked((byte)SnesDspRegisterLayout.AddressOf(register)), checked((byte)value));

    /// <summary>Writes a voice-set register; the mask's bits are one register byte.</summary>
    /// <param name="register">A register with a bit for each voice.</param>
    /// <param name="voices">The voices whose bits are set; the others' are cleared.</param>
    private void Write(DspGlobalRegister register, DspVoiceMask voices) => Write(register, (byte)voices.Bits);
}
