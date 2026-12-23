# OggVorbisEncoder

A managed port of libvorbis's encoder by Steve Lillis, under the MIT license in `LICENSE`, vendored from
https://github.com/SteveLillis/.NET-Ogg-Vorbis-Encoder at commit `9211018f92f09cff58bb0e98e3af322e83c48f3c`
(2026-02-03). The asset extractor encodes the Godot game's sounds and music with it, on the device (#4081).

It is vendored rather than taken from NuGet because the port as published differs from libvorbis in places, mended here:

- `ProcessingState`: input was written from sample 0 instead of from the middle of the first long block
  (libvorbis's `pcm_current = centerW`), so the pre-extrapolation overwrote the first half-block of every stream and
  1024 frames were lost at 44.1 and 48 kHz.
- `Setup/Templates/Residue/Shared.cs`: the high-quality coupled residue template (stereo, quality 0.6 and up) was a
  copy of the low one, with 9 partition classes instead of libvorbis's 10, so loud low-frequency partitions were
  clamped and whole blocks decoded wrong.
- `Setup/Templates`: tables of settings the extractor does not use were not libvorbis's (#5486). Each is now as libvorbis
  1.3.7 has it:
  - below 8 kHz (`StereoXX`, `UncoupledXX`): two steps of quality instead of eleven, of which the tables hold two, and the
    residues of 8 kHz instead of those of 44.1;
  - above 50 kHz (`StereoX`, `UncoupledX`): short blocks make up for lost noise 8 lines at a time instead of 32, and
    `UncoupledX` has no table of coupling;
  - uncoupled at 26 kHz and up (`Residue44_Uncoupled.cs`): the low residue template at quality 0.2 to 0.5 instead of the
    middle one, and the middle one at 0.6 to 0.8 instead of the high one;
  - uncoupled at up to 15 kHz (`Residue8.cs`) under quality 0: the low residue template instead of the middle one;
  - uncoupled at 15 to 26 kHz (`Residue16.cs`) under quality 0.5: the uncoupled residue templates instead of the coupled;
  - coupled at 15 to 26 kHz (`Residue16.cs`) from quality 0.5: residues of type two instead of type one.
- Seven places in the encoding itself (#5485). The first four change what the extractor writes, the others nothing at the
  setting it uses:
  - `PsyGlobalLookup`, `ProcessingState`: the loudest level was that of the block in hand alone, cut to a whole number. It
    is now kept from block to block, dying away by 6 decibels a second, and not cut.
  - `EnvelopeLookup`: the marks of sudden sounds already made were lost where the array of them grew, as it does at a
    stream's end.
  - `PsyLookup.SetupToneCurves`: the line a masking curve's value reaches up to (`highBin`) kept its fraction, and so took
    in one line more.
  - `EnvelopeFilterState.SpreadNearDc`: the level a band is measured against was averaged over the fifteen windows before
    this one, where libvorbis averages this one with them, and still divided by sixteen. A band falling off after a loud
    passage could so be marked as a sudden sound where libvorbis marks none, and short blocks chosen for long ones.
  - `PsyLookup.NoiseNormalize`: the lines whose noise may be made up for were not sorted from the loudest.
  - `PsyLookup.CoupleQuantizeNormalize`: coupled channels were normalised at the magnitude's channel number, not at where
    its lines begin. It is the same for the first channel, the only one coupled so here.
  - `ResidueEntry.Clone`: every stream wrote its books into the templates' own arrays, instead of into copies.

With the first two fixed, a 48 kHz stereo encode at quality 0.6 has a setup header byte-identical to libvorbis 1.3.7's,
and its audio packets match libvorbis's but for float rounding (2,672 of 2,710 identical on a 55-second song, the rest
within an RMS of 0.7 of a 16-bit step once decoded). That was measured before the rest was mended.

The extractor encodes at 48 kHz and quality 0.8, one channel or two (`Uncoupled44` and `Stereo44`), and that is the
setting to trust. The mended tables of the others have only been read against libvorbis 1.3.7's: nothing has been encoded
with them here. Not read against it, for any setting, are the codebooks' values, the floors, the masking of 44.1 kHz
(`Psy44.cs` and `Psy.cs`, but for its steps of quality, its sizes of block and which values each step goes by), and what
the setups at 11, 22 and 32 kHz and the uncoupled one at 44.1 have of their own.

The rest is as upstream wrote it, apart from the project file, which builds it for this repository's frameworks.
