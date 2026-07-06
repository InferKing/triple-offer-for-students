using System;

/// <summary>
/// Runtime-модель одного оффера: покупка, погашение и данные для view.
/// </summary>
public sealed class TripleOfferSlotModel : ITripleOfferSlotModel
{
    public string Description { get; private set; }
    public string Name { get; private set; }
    public string Price { get; private set; }
    public bool IsBought { get; private set; }
    public bool IsRedeemed { get; private set; }
    public string ImageID { get; private set; }
    public string OfferID { get; private set; }

    public void Initialize(ITripleOfferSlot slot)
    {
        Description = slot.Description;
        Name = slot.Name;
        Price = slot.Price;
        IsBought = slot.IsBought;
        IsRedeemed = slot.IsRedeemed;
        ImageID = slot.ImageID;
        OfferID = slot.OfferID;
    }

    public bool TryBuy()
    {
        if (IsBought || IsRedeemed)
            return false;

        IsBought = true;
        return true;
    }

    public bool TryRedeem()
    {
        if (!IsBought || IsRedeemed)
            return false;

        IsRedeemed = true;
        return true;
    }
}
