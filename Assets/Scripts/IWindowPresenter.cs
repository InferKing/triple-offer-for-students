using System;

/// <summary>
/// Общий контракт presenter'а окна.
/// </summary>
public interface IWindowPresenter : IDisposable
{
    bool IsOpen { get; }

    void Initialize();
}
