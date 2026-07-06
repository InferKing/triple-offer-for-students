using System.Collections.Generic;

/// <summary>
/// Источник слотов оффера для TripleOfferWindowPresenter.
/// </summary>
public interface ITripleOfferSlotsProvider
{
    IReadOnlyList<ITripleOfferSlot> GetSlots();
}
