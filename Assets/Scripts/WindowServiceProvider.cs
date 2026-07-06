using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// MonoBehaviour composition root для WindowService: берёт настройки окон из Inspector.
/// </summary>
public sealed class WindowServiceProvider : MonoBehaviour, IWindowServiceProvider
{
    [SerializeField] private WindowPresenterBinding[] _windows;

    private IWindowService _windowService;

    public string FirstWindowId
    {
        get
        {
            if (_windows == null || _windows.Length == 0)
                return null;

            return _windows[0].WindowId;
        }
    }

    public IWindowService GetService()
    {
        if (_windowService == null)
            _windowService = CreateService();

        return _windowService;
    }

    public void OpenFirstWindow()
    {
        WindowPresenterBinding binding = GetFirstBinding();
        GetService().Open(binding.WindowId);
    }

    private IWindowService CreateService()
    {
        Dictionary<string, IWindowPresenter> presenters = new(StringComparer.Ordinal);

        if (_windows != null)
        {
            foreach (WindowPresenterBinding binding in _windows)
            {
                if (!binding.TryCreate(out string id, out IWindowPresenter presenter))
                    continue;

                presenters.Add(id, presenter);
            }
        }

        return new WindowService(presenters);
    }

    private WindowPresenterBinding GetFirstBinding()
    {
        if (_windows == null || _windows.Length == 0 || _windows[0] == null)
            throw new InvalidOperationException("There is no first presenter configured.");

        if (string.IsNullOrWhiteSpace(_windows[0].WindowId))
            throw new InvalidOperationException("First presenter window id is not configured.");

        return _windows[0];
    }

    [Serializable]
    // Inspector binding между строковым id окна и provider'ом его presenter'а.
    private sealed class WindowPresenterBinding
    {
        [SerializeField] private string _windowId;
        [SerializeField] private MonoBehaviour _presenterSource;

        public string WindowId => _windowId;

        public bool TryCreate(out string id, out IWindowPresenter presenter)
        {
            id = null;
            presenter = ResolvePresenter();

            if (string.IsNullOrWhiteSpace(_windowId) || presenter == null)
                return false;

            id = _windowId;
            return true;
        }

        private IWindowPresenter ResolvePresenter()
        {
            if (_presenterSource is IWindowPresenterProvider provider)
                return provider.GetPresenter();

            return null;
        }
    }
}
