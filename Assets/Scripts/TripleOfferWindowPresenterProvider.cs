using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// MonoBehaviour composition root для окна тройного оффера.
/// </summary>
public sealed class TripleOfferWindowPresenterProvider : MonoBehaviour, IWindowPresenterProvider
{
    [SerializeField] private TripleOfferWindowView _view;
    [SerializeField] private TripleOfferSlotView[] _slotViews;
    [SerializeField] private MonoBehaviour _slotsSource;

    private IWindowPresenter _presenter;

    public IWindowPresenter GetPresenter()
    {
        if (_presenter == null)
            _presenter = CreatePresenter();

        return _presenter;
    }

    private IWindowPresenter CreatePresenter()
    {
        IReadOnlyList<ITripleOfferSlotView> slotViews = _slotViews;
        return new TripleOfferWindowPresenter(_view, slotViews, ResolveSlotsProvider());
    }

    private ITripleOfferSlotsProvider ResolveSlotsProvider()
    {
        if (_slotsSource is ITripleOfferSlotsProvider provider)
            return provider;

        throw new InvalidOperationException($"{nameof(ITripleOfferSlotsProvider)} is not assigned.");
    }
}
