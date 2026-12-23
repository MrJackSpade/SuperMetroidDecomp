using SuperMetroid.Core.Frontend.Intro.Artwork;

namespace SuperMetroid.Core.Frontend.Intro;

/// <summary>
/// One cinematic-actor definition together with the fixed position and
/// colouring its initialization draws it in (#1512).
/// </summary>
/// <param name="Animation">What the egg or the Baby plays from its spawn.</param>
/// <param name="Position">Where it stands, in pixels from the screen's top-left.</param>
/// <param name="Colouring">Which of the cinematic's colourings its pictures are drawn in.</param>
internal readonly partial record struct IntroBabyActorDefinition(
    IntroBabyAnimation Animation,
    Offset16<ScreenPixels> Position,
    IntroSpriteColouring Colouring);
