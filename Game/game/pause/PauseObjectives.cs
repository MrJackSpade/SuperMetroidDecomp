using Engine.Core;
using Godot;

namespace Game;

/// <summary>
/// The pause screen's page that lists a randomizer game's objectives (#5068): whether the game has any, and the page
/// laid out. Nothing can be done on it but turn and leave, which are the pause screen's own.
/// </summary>
/// <param name="session">The game played, whose layout has the objectives and whose progress says which are done.</param>
/// <param name="look">Where the page lays what it lists, as the pause screen's data has it.</param>
internal sealed class PauseObjectives(GameSession session, PauseObjectivesData look)
{
    /// <summary>Where the gap of the frame's name lies, which the objectives' page writes its own over the area's in, and how far apart its lines are.</summary>
    private Rect2 NameGap => new(look.NameGap.Left, look.NameGap.Top, look.NameGap.Width, look.NameGap.Height);

    /// <summary>How far across the objectives' lines begin, and how far each lies below the one before, in pixels.</summary>
    private int ObjectivesX => look.X;

    /// <inheritdoc cref="ObjectivesX"/>
    private int ObjectivesStep => look.Step;

    /// <summary>The picture beside an objective that is done.</summary>
    private const string ObjectiveDone = "pause/objective_done.png";

    /// <summary>Whether the game has objectives, and the ring the page that lists them.</summary>
    internal bool Any => session.Layout.Objectives.Count > 0;

    /// <summary>
    /// Shows the page that lists the game's objectives (#5068), each kind's beneath its name, with a check beside each that is done
    /// and a dash beside each that is not, as Map Rando's lists them (its <c>pause_menu_objectives.asm</c>).
    /// </summary>
    /// <param name="page">What the page is drawn in, emptied of the page shown before.</param>
    /// <param name="within">The opening of the frame the map shows through, which the list is laid in the middle of.</param>
    /// <param name="backdrop">The colour behind the pages, which the opening and the gap of the frame's name are cleared to.</param>
    internal void Show(Node2D page, Rect2 within, Color backdrop)
    {
        foreach (Rect2 cleared in new[] { within, NameGap })
            page.AddChild(new ColorRect { Name = "Cleared", Color = backdrop, Position = cleared.Position, Size = cleared.Size, MouseFilter = Control.MouseFilterEnum.Ignore });
        string heading = session.Text.Get("pause_objectives");
        page.AddChild(Menus.OptionsMenuLook.Words(session.Content, "Heading", heading, Menus.OptionsMenuLook.Lettering.Small,
            (Menus.OptionsMenuLook.ScreenWidth - heading.Length * Menus.OptionsMenuLook.CellWidth) / 2, (int)NameGap.Position.Y));

        var kinds = session.Layout.Objectives.GroupBy(objective => objective.Kind).ToList();
        int lines = kinds.Sum(kind => kind.Count() + 1) + kinds.Count - 1;
        int y = (int)within.Position.Y + ((int)within.Size.Y - lines * ObjectivesStep) / 2;
        foreach (var kind in kinds)
        {
            Line(session.Text.Get(kind.Key), 0);
            foreach (Engine.World.LayoutObjective objective in kind)
            {
                if (session.Progress.Has(objective.Done))
                {
                    PauseDrawing.Place(page, session.Content.LoadTexture(ObjectiveDone), new Vector2(ObjectivesX, y));
                }
                else
                {
                    page.AddChild(Menus.OptionsMenuLook.Words(session.Content, "Dash", "-", Menus.OptionsMenuLook.Lettering.Small, ObjectivesX, y));
                }

                Line(session.Text.Get(objective.Words), 2);
            }

            y += ObjectivesStep;
        }

        void Line(string words, int indent)
        {
            page.AddChild(Menus.OptionsMenuLook.Words(session.Content, "Line", words, Menus.OptionsMenuLook.Lettering.Small, ObjectivesX + indent * Menus.OptionsMenuLook.CellWidth, y));
            y += ObjectivesStep;
        }
    }
}
