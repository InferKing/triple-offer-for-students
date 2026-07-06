/// <summary>
/// Модель состояния одного оффера во время показа окна.
/// </summary>
public interface ITripleOfferSlotModel : ITripleOfferSlot
{
    void Initialize(ITripleOfferSlot slot);
    bool TryBuy();
    bool TryRedeem();
}
