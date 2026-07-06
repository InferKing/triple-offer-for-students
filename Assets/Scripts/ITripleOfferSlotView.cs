using System;

/// <summary>
/// Контракт view одного слота оффера.
/// </summary>
public interface ITripleOfferSlotView
{
    event Action Buy;

    void Initialize(ITripleOfferSlotModel model);
    void Refresh();
    void SetActive(bool value);
}
