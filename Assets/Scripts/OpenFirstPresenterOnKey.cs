using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Debug-компонент: по нажатию E открывает первый presenter из WindowServiceProvider.
/// </summary>
public sealed class OpenFirstPresenterOnKey : MonoBehaviour
{
    [SerializeField] private WindowServiceProvider _windowServiceProvider;

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        OpenFirstPresenter();
    }

    private void OpenFirstPresenter()
    {
        if (_windowServiceProvider == null)
            throw new InvalidOperationException($"{nameof(WindowServiceProvider)} is not assigned.");

        _windowServiceProvider.OpenFirstWindow();
    }
}
