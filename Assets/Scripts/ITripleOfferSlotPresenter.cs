using System;

/// <summary>
/// Контракт presenter'а одного слота оффера.
/// </summary>
public interface ITripleOfferSlotPresenter : IDisposable
{
    void Initialize(ITripleOfferSlot slot);
    void Refresh();
}
