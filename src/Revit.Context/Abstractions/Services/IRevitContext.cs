using Autodesk.Revit.ApplicationServices;

namespace Revit.Context.Abstractions.Services;

/// <summary>
/// Provides read access to the non-UI Revit API context objects (application and active document).
/// </summary>
/// <remarks>
/// The contract exposes no Revit UI API types. Consumers that need the UI application or the active
/// UI document use <see cref="IRevitUiContext"/>, which inherits this interface.
/// </remarks>
public interface IRevitContext
{
    /// <summary>
    /// Gets the <see cref="Autodesk.Revit.ApplicationServices.ControlledApplication"/> associated with the current session.
    /// </summary>
    ControlledApplication? ControlledApplication { get; }

    /// <summary>
    /// Gets the Revit <see cref="Autodesk.Revit.ApplicationServices.Application"/> instance, available once Revit has finished initializing.
    /// </summary>
    Application? Application { get; }

    /// <summary>
    /// Gets the currently active <see cref="Autodesk.Revit.DB.Document"/>, if any.
    /// </summary>
    Document? ActiveDocument { get; }
}
