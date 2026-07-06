using System;
using System.Collections.Generic;

/// <summary>
/// Presenter окна тройного оффера: создаёт slot-presenter'ы и управляет показом окна.
/// </summary>
public sealed class TripleOfferWindowPresenter : IWindowPresenter
{
    private readonly ITripleOfferWindowView _view;
    private readonly IReadOnlyList<ITripleOfferSlotView> _slotViews;
    private readonly ITripleOfferSlotsProvider _slotsProvider;
    private readonly List<ITripleOfferSlotPresenter> _slotPresenters = new();

    public TripleOfferWindowPresenter(
        ITripleOfferWindowView view,
        IReadOnlyList<ITripleOfferSlotView> slotViews,
        ITripleOfferSlotsProvider slotsProvider)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _slotViews = slotViews ?? Array.Empty<ITripleOfferSlotView>();
        _slotsProvider = slotsProvider ?? throw new ArgumentNullException(nameof(slotsProvider));
    }

    public bool IsOpen { get; private set; }

    public void Initialize()
    {
        if (IsOpen)
            Dispose();

        IReadOnlyList<ITripleOfferSlot> slots = ResolveSlots();

        DisposeSlotPresenters();
        _view.Close += OnCloseRequested;
        CreateSlotPresenters(slots);
        _view.Show();
        IsOpen = true;
    }

    public void Dispose()
    {
        if (!IsOpen)
            return;

        IsOpen = false;
        _view.Close -= OnCloseRequested;
        DisposeSlotPresenters();
        _view.Hide();
    }

    private IReadOnlyList<ITripleOfferSlot> ResolveSlots()
    {
        IReadOnlyList<ITripleOfferSlot> slots = _slotsProvider.GetSlots();
        if (slots != null)
            return slots;

        throw new InvalidOperationException($"{nameof(TripleOfferWindowPresenter)} requires configured offer slots.");
    }

    private void CreateSlotPresenters(IReadOnlyList<ITripleOfferSlot> slots)
    {
        int viewCount = _slotViews?.Count ?? 0;
        int slotCount = slots?.Count ?? 0;

        for (int index = 0; index < viewCount; index++)
        {
            ITripleOfferSlotView slotView = _slotViews[index];
            if (slotView == null)
                continue;

            bool hasSlot = index < slotCount && slots[index] != null;
            slotView.SetActive(hasSlot);

            if (!hasSlot)
                continue;

            ITripleOfferSlotPresenter presenter = new TripleOfferSlotPresenter(slotView);
            presenter.Initialize(slots[index]);
            _slotPresenters.Add(presenter);
        }
    }

    private void DisposeSlotPresenters()
    {
        foreach (ITripleOfferSlotPresenter presenter in _slotPresenters)
            presenter.Dispose();

        _slotPresenters.Clear();
    }

    private void OnCloseRequested()
    {
        Dispose();
    }
}
