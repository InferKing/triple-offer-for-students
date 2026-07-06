using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Unity view окна тройного оффера: показывает, скрывает и сообщает о закрытии.
/// </summary>
public sealed class TripleOfferWindowView : MonoBehaviour, ITripleOfferWindowView
{
    [SerializeField] private Button _closeButton;

    public event Action Close;

    private void OnEnable()
    {
        if (_closeButton != null)
            _closeButton.onClick.AddListener(OnCloseClicked);
    }

    private void OnDisable()
    {
        if (_closeButton != null)
            _closeButton.onClick.RemoveListener(OnCloseClicked);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void OnCloseClicked()
    {
        Close?.Invoke();
    }
}
