using System;
using UnityEngine;

public enum UIName
{
    Inventory,
    Crafting,
    Cooking,
    FieldJournal
}

public class UIManager : MonoBehaviour
{
    public event Action<UIName> OnUIOpened;
    public event Action<UIName> OnUIClosed;
} 