/// <summary>
/// Контракт данных одного оффера.
/// </summary>
public interface ITripleOfferSlot
{
    string Description { get; }
    string Name { get; }
    string Price { get; }
    bool IsBought { get; }
    bool IsRedeemed { get; }
    string ImageID { get; }
    string OfferID { get; }
}
