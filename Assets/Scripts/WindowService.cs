using System;
using System.Collections.Generic;

/// <summary>
/// Чистый C#-сервис окон: хранит зарегистрированные presenter'ы и управляет их жизненным циклом.
/// </summary>
public sealed class WindowService : IWindowService
{
    private readonly Dictionary<string, IWindowPresenter> _presenters;

    public WindowService(IReadOnlyDictionary<string, IWindowPresenter> presenters)
    {
        if (presenters == null)
            throw new ArgumentNullException(nameof(presenters));

        _presenters = new Dictionary<string, IWindowPresenter>(presenters, StringComparer.Ordinal);
    }

    public void Open(string windowId)
    {
        ValidateWindowId(windowId);

        if (!_presenters.TryGetValue(windowId, out IWindowPresenter presenter))
            throw new InvalidOperationException($"Window '{windowId}' is not registered.");

        if (presenter.IsOpen)
            return;

        presenter.Initialize();
    }

    public void Close(string windowId)
    {
        ValidateWindowId(windowId);

        if (!_presenters.TryGetValue(windowId, out IWindowPresenter presenter))
            return;

        if (!presenter.IsOpen)
            return;

        presenter.Dispose();
    }

    public bool IsOpen(string windowId)
    {
        ValidateWindowId(windowId);
        return _presenters.TryGetValue(windowId, out IWindowPresenter presenter) && presenter.IsOpen;
    }

    private static void ValidateWindowId(string windowId)
    {
        if (string.IsNullOrWhiteSpace(windowId))
            throw new ArgumentException("Window id cannot be empty.", nameof(windowId));
    }
}
