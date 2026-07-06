/// <summary>
/// Presenter одного слота: связывает модель и view, обрабатывает покупку/погашение.
/// </summary>
public sealed class TripleOfferSlotPresenter : ITripleOfferSlotPresenter
{
    private readonly ITripleOfferSlotModel _model;
    private readonly ITripleOfferSlotView _view;

    public TripleOfferSlotPresenter(ITripleOfferSlotView view)
        : this(view, new TripleOfferSlotModel())
    {
    }

    public TripleOfferSlotPresenter(ITripleOfferSlotView view, ITripleOfferSlotModel model)
    {
        _view = view;
        _model = model;
    }

    public void Initialize(ITripleOfferSlot slot)
    {
        _model.Initialize(slot);
        _view.Initialize(_model);
        _view.Buy += OnBuyRequested;
        Refresh();
    }

    public void Refresh()
    {
        _view.Refresh();
    }

    public void Dispose()
    {
        _view.Buy -= OnBuyRequested;
    }

    private void OnBuyRequested()
    {
        if (_model.IsBought)
            _model.TryRedeem();
        else
            _model.TryBuy();

        Refresh();
    }
}
