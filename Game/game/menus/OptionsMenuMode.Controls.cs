using System.Diagnostics.CodeAnalysis;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Assists;
using Game.Data;
using Engine.Filters;
using Game.Schemes;
using Game.Settings;

namespace Game.Menus;

/// <content>
/// Making a layout for a controller, from the Advanced page.
/// </content>
public partial class OptionsMenuMode
{
    /// <summary>Begins making a layout for a controller, the Advanced page saying what it asks for.</summary>
    private void BeginSetup()
    {
        // With no controller to ask there is nothing to lay out, and the page stays as it is.
        var setup = new ControllerSetup(Session.Options);
        _setup = setup.IsDone ? null : setup;
        Book.Show(Book.Page, Book.Row);
    }

    /// <summary>
    /// Forgets the layout made for the kind of controller held, so that it is read as Godot gives it again (#5974): for a
    /// layout made wrongly. With no controller held nothing is done.
    /// </summary>
    private void ForgetLayout()
    {
        if (Controllers.Held is not { } controller)
            return;
        if (Session.Options.Layouts.Remove(ControllerInput.IdOf(controller)))
            Session.Options.Save();
    }
}
