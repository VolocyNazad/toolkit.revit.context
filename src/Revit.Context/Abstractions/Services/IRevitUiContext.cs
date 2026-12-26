using Autodesk.Revit.UI;

namespace Revit.Context.Abstractions.Services;

/// <summary>
/// Provides read access to every Revit context object, including the Revit UI application and the active UI document.
/// </summary>
/// <remarks>
/// This interface extends <see cref="IRevitContext"/> with the properties that reference the Revit UI API.
/// Consumers that must stay free of UI types depend on <see cref="IRevitContext"/> instead.
/// </remarks>
public interface IRevitUiContext : IRevitContext
{
    /// <summary>
    /// Gets the <see cref="Autodesk.Revit.UI.UIControlledApplication"/> instance provided on add-in startup.
    /// </summary>
    UIControlledApplication? UIControlledApplication { get; }

    /// <summary>
    /// Gets the <see cref="Autodesk.Revit.UI.UIApplication"/> instance, available once Revit has finished initializing.
    /// </summary>
    UIApplication? UIApplication { get; }

    /// <summary>
    /// Gets the currently active <see cref="Autodesk.Revit.UI.UIDocument"/>, if any.
    /// </summary>
    UIDocument? ActiveUIDocument { get; }
}
