using System;
using UnityEngine;

/// <summary>
/// Сериализуемые данные одного оффера для настройки в Inspector.
/// </summary>
[Serializable]
public sealed class TripleOfferSlot : ITripleOfferSlot
{
    [SerializeField] private string _description;
    [SerializeField] private string _name;
    [SerializeField] private string _price;
    [SerializeField] private bool _isBought;
    [SerializeField] private bool _isRedeemed;
    [SerializeField] private string _imageID;
    [SerializeField] private string _offerID;

    public string Description => _description;
    public string Name => _name;
    public string Price => _price;
    public bool IsBought => _isBought;
    public bool IsRedeemed => _isRedeemed;
    public string ImageID => _imageID;
    public string OfferID => _offerID;
}
