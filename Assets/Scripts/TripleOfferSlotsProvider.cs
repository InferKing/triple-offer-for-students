using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Inspector-based источник трёх офферов.
/// </summary>
public sealed class TripleOfferSlotsProvider : MonoBehaviour, ITripleOfferSlotsProvider
{
    [SerializeField] private TripleOfferSlot[] _slots;

    public IReadOnlyList<ITripleOfferSlot> GetSlots()
    {
        return _slots;
    }
}
