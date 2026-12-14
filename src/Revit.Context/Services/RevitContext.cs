using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB.Events;
using Autodesk.Revit.UI;
using Revit.Context.Abstractions.Services;

namespace Revit.Context.Services;

/// <summary>
/// Default implementation of <see cref="IRevitContext"/> and <see cref="IRevitContextInitializer"/>.
/// Subscribes to the <c>ApplicationInitialized</c> event so that <see cref="Application"/> and the properties
/// derived from it (<see cref="UIApplication"/>, <see cref="ActiveUIDocument"/>, <see cref="ActiveDocument"/>)
/// become available right after Revit finishes starting, not only after a document is opened.
/// </summary>
public sealed class RevitContext : IRevitContextInitializer, IRevitContext
{
    private Application? _application;
    private UIApplication? _uiApplication;
    private ControlledApplication? _controlledApplication;

    /// <inheritdoc />
    public void Initialize(UIControlledApplication uIControlledApplication)
    {
        Guard.ThrowIfNull(uIControlledApplication, nameof(uIControlledApplication));

        UIControlledApplication = uIControlledApplication;
        var controlledApplication = uIControlledApplication.ControlledApplication;
        _controlledApplication = controlledApplication;
        controlledApplication.ApplicationInitialized += ControlledApplication_ApplicationInitialized;
    }

    /// <inheritdoc />
    public UIControlledApplication? UIControlledApplication { get; private set; }

    /// <inheritdoc />
    public ControlledApplication? ControlledApplication => _controlledApplication;

    /// <inheritdoc />
    public UIApplication? UIApplication => _uiApplication;

    /// <inheritdoc />
    public Application? Application => _application;

    /// <inheritdoc />
    public UIDocument? ActiveUIDocument => UIApplication?.ActiveUIDocument;

    /// <inheritdoc />
    public Document? ActiveDocument => UIApplication?.ActiveUIDocument?.Document;

    /// <summary>
    /// Handles the <c>ApplicationInitialized</c> event and captures the <see cref="Application"/> instance
    /// together with the cached <see cref="UIApplication"/> wrapper.
    /// </summary>
    private void ControlledApplication_ApplicationInitialized(object? sender, ApplicationInitializedEventArgs args)
    {
        var application = (Application?)sender;
        _application = application;
        _uiApplication = application is null ? null : new UIApplication(application);
    }
}
