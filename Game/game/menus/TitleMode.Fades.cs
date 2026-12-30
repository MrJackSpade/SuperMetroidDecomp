using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;
using Game.Demos;

namespace Game.Menus;

/// <content>
/// The logo, the copyright and REBIRTH as they fade in, and the colours they rest in.
/// </content>
public partial class TitleMode
{
    /// <summary>
    /// Shows one of the two in the colours its fade ends on, at once: the fade is stopped and its last step's colours
    /// are shown under the fade's own name, so that they stand in its place.
    /// </summary>
    /// <typeparam name="T">A node whose colours can be changed: the logo's sprite, the copyright and REBIRTH.</typeparam>
    /// <param name="sprite">What is shown so.</param>
    /// <param name="fade">Its steps of colours; null before the title is shown, which is an error.</param>
    /// <param name="named">What the data says of it, whose fade's last step gives the colours.</param>
    private static void ShowFaded<T>(T sprite, ColourSteps? fade, TitleFadingData named)
        where T : Node, IRecoloured
    {
        (fade ?? throw NotShown()).Stop();
        ColourChange.From(named.Fade.Steps[^1].Colours).ShowOn(sprite, FadeName(sprite));
    }

    /// <summary>The name a sprite's colours are changed under, by its fade and by the rest.</summary>
    /// <param name="sprite">The logo, the copyright or REBIRTH, whose node's own name it is made of.</param>
    private static string FadeName(Node sprite) => sprite.Name + "Fade";

    /// <summary>
    /// Plays an update of REBIRTH's fade, while the logo fades and holds: it shows its first look on the update the
    /// logo's fade reaches its last, and comes up by the same steps after it.
    /// </summary>
    private void StepRebirth()
    {
        if (_rebirth is not { } rebirth || _rebirthFade is not { } fade)
            return;
        if (!rebirth.Visible)
        {
            if (!(_logoFade ?? throw NotShown()).IsOnLastStep)
                return;
            rebirth.Visible = true;
        }

        fade.Step();
    }

    /// <summary>
    /// A picture that fades in where the data puts it, unseen until its turn, with the steps of colours it comes up
    /// by: one picture, whose colours the steps change.
    /// </summary>
    /// <param name="name">What its node is called, and its fade after it.</param>
    /// <param name="placed">Its picture, the place of its corner and its steps of colours.</param>
    private (CinematicSprite Sprite, ColourSteps Fade) Fading(string name, TitleFadingData placed)
    {
        var shown = new FrameTimeline([new TimelineStep(placed.Picture, 1, [])], 0);
        CinematicSprite sprite = CinematicSprite.Of(Session.Content, shown, PixelPosition.FromWhole(placed.X, placed.Y));
        sprite.Name = name;
        sprite.Visible = false;
        sprite.Step();
        var fade = ContentLibrary.Made(DataFile, () => new ColourSteps(placed.Fade, FadeName(sprite)));
        fade.ShowOn(sprite);
        return (sprite, fade);
    }
}
