using Engine.Content;
using Engine.Ui;
using Engine.Actors.Components;
using Godot;

namespace Game.Menus;

/// <summary>
/// The backdrop of the cartridge's menus: the planet among the stars. Space reaches on across the wide screen, the
/// stars beside the planet mirrored beyond the standard one's sides (#4435).
/// </summary>
public static class StarsBackdrop
{
    /// <summary>Makes it.</summary>
    /// <param name="content">The library its picture is read from.</param>
    /// <param name="picture">The picture's file.</param>
    /// <param name="starsWidth">How wide the stars at each side of the picture are, which are what is repeated beyond it, in pixels.</param>
    /// <returns>The backdrop, named "Background".</returns>
    public static WidePicture Of(ContentLibrary content, string picture, int starsWidth)
    {
        System.ArgumentNullException.ThrowIfNull(content);
        return new WidePicture
        {
            Name = "Background", Centered = false, Texture = content.LoadTexture(picture),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest, RepeatedBeyond = SidesBeyond.Left | SidesBeyond.Right, RepeatedWidth = starsWidth,
        };
    }
}
