using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB.Events;
using Autodesk.Revit.UI;
using Revit.Context.Abstractions.Services;

namespace Revit.Context.Services;

/// <summary>
/// Default implementation of <see cref="IRevitUiContext"/> (and therefore <see cref="IRevitContext"/>) and
/// <see cref="IRevitContextInitializer"/>.
/// Subscribes to the <c>ApplicationInitialized</c> event so that <see cref="Application"/> and the properties
/// derived from it (<see cref="UIApplication"/>, <see cref="ActiveUIDocument"/>, <see cref="ActiveDocument"/>)
/// become available right after Revit finishes starting, not only after a document is opened.
/// </summary>
public sealed class RevitContext : IRevitContextInitializer, IRevitUiContext
{
    /// <inheritdoc />
    public void Initialize(UIControlledApplication uIControlledApplication)
    {
        Guard.ThrowIfNull(uIControlledApplication, nameof(uIControlledApplication));

        UIControlledApplication = uIControlledApplication;
        var controlledApplication = uIControlledApplication.ControlledApplication;
        ControlledApplication = controlledApplication;
        controlledApplication.ApplicationInitialized += OnApplicationInitialized;
    }

    /// <inheritdoc />
    public UIControlledApplication? UIControlledApplication { get; private set; }

    /// <inheritdoc />
    public ControlledApplication? ControlledApplication { get; private set; }

    /// <inheritdoc />
    public UIApplication? UIApplication { get; private set; }

    /// <inheritdoc />
    public Application? Application
    {
        get;
        private set
        {
            field = value;
            UIApplication = value is null ? null : new(value);
        }
    }

    /// <inheritdoc />
    public UIDocument? ActiveUIDocument => UIApplication?.ActiveUIDocument;

    /// <inheritdoc />
    public Document? ActiveDocument => UIApplication?.ActiveUIDocument?.Document;

    /// <summary>
    /// Handles the <c>ApplicationInitialized</c> event and captures the <see cref="Application"/> instance
    /// together with the cached <see cref="UIApplication"/> wrapper.
    /// </summary>
    private void OnApplicationInitialized(object? sender, ApplicationInitializedEventArgs args)
    {
        Application = (Application?)sender;
    }
}
