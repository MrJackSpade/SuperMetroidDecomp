using Engine.Ui;
using Godot;

namespace Game;

/// <summary>A band on the glass at one moment (<see cref="VisorBandGlass.At"/>).</summary>
/// <param name="Open">How far open the band is about its middle line, from almost nought (a line) to one.</param>
/// <param name="Across">How far across the screen the band reaches from its middle, from nought to one.</param>
/// <param name="Gain">How bright the words are against their own light: over one as the projector overshoots.</param>
/// <param name="Blur">How far out of focus the words are, as a fraction of the screen.</param>
/// <param name="Scale">How much larger than at rest the band stands, out of focus.</param>
/// <param name="Picture">How far the item's picture has come in, from nought to one.</param>
/// <param name="Ghost">How bright the afterglow of the words is.</param>
/// <param name="Dot">How bright the dot the band closes to is.</param>
/// <param name="Presence">How much the glass's edges darken, from nought to one, as the band comes and goes.</param>
/// <param name="Shown">Whether the band shows at all.</param>
/// <param name="Typed">How much of each line of words is typed, from nought to one.</param>
/// <param name="Jolt">How far the band is knocked from its place as the item is picked up, as a fraction of the screen.</param>
/// <param name="Breath">How far into its breath the light about the words and the band's edges is, from nought to one.</param>
/// <param name="Rim">Where along the band's edges a running light stands, as a fraction of the screen's width; under nought for none.</param>
/// <param name="Roll">Where the faint bar rolling down behind the words stands, from nought (the band's top) to one.</param>
/// <param name="Letters">How the letters spark.</param>
/// <param name="There">How much of the whole band is there, for one that comes in and goes out as a whole.</param>
public readonly record struct GlassState(
    float Open, float Across, float Gain, float Blur, float Scale, float Picture, float Ghost, float Dot, float Presence, bool Shown,
    float[] Typed, Vector2 Jolt, float Breath, float Rim, float Roll, Sparks Letters, float There = 1);
