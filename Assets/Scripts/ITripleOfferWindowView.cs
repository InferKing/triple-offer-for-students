using System;

/// <summary>
/// Контракт view окна тройного оффера.
/// </summary>
public interface ITripleOfferWindowView
{
    event Action Close;

    void Show();
    void Hide();
}
