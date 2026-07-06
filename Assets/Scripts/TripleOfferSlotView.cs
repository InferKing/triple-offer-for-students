using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Unity view одного слота оффера: отображает данные и пробрасывает клик кнопки.
/// </summary>
public sealed class TripleOfferSlotView : MonoBehaviour, ITripleOfferSlotView
{
    private const string BuyLabel = "Buy";
    private const string RedeemLabel = "Redeem";
    private const string RedeemedLabel = "Redeemed";

    [SerializeField] private TMP_Text _nameLabel;
    [SerializeField] private TMP_Text _descriptionLabel;
    [SerializeField] private TMP_Text _priceLabel;
    [SerializeField] private TMP_Text _buttonLabel;
    [SerializeField] private Image _offerImage;
    [SerializeField] private Button _buyButton;

    private ITripleOfferSlotModel _model;

    public event Action Buy;

    private void OnEnable()
    {
        if (_buyButton != null)
            _buyButton.onClick.AddListener(OnBuyClicked);
    }

    private void OnDisable()
    {
        if (_buyButton != null)
            _buyButton.onClick.RemoveListener(OnBuyClicked);
    }

    public void Initialize(ITripleOfferSlotModel model)
    {
        _model = model;
        Refresh();
    }

    public void Refresh()
    {
        if (_model == null)
        {
            SetTexts(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
            SetButtonInteractable(false);
            return;
        }

        string actionLabel = GetActionLabel();
        SetTexts(_model.Name, _model.Description, _model.Price, _model.ImageID, actionLabel);
        SetButtonInteractable(!_model.IsRedeemed);
    }

    public void SetActive(bool value)
    {
        gameObject.SetActive(value);
    }

    private string GetActionLabel()
    {
        if (_model.IsRedeemed)
            return RedeemedLabel;

        return _model.IsBought ? RedeemLabel : $"{BuyLabel} {_model.Price}";
    }

    private void SetTexts(string name, string description, string price, string imageId, string button)
    {
        if (_nameLabel != null)
            _nameLabel.text = name;

        if (_descriptionLabel != null)
            _descriptionLabel.text = description;

        if (_priceLabel != null)
            _priceLabel.text = price;

        if (_buttonLabel != null)
            _buttonLabel.text = button;
    }

    private void SetButtonInteractable(bool value)
    {
        if (_buyButton != null)
            _buyButton.interactable = value;
    }

    private void OnBuyClicked()
    {
        Buy?.Invoke();
    }
}
