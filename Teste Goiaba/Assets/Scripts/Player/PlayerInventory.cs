using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _currentItemHolding;

    private List<ItemData> _items = new();
    private ItemData _currentSelectedItem;

    public static Action<ItemData> OnItemAdded;
    public static Action<ItemData> OnItemRemoved;

    public ItemData CurrentSelectedItem { get => _currentSelectedItem; set => _currentSelectedItem = value; }

    private void OnEnable()
    {
        SubscribeEvents();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }
    public void CollectItem(ItemData item)
    {
        _items.Add(item);
        OnItemAdded?.Invoke(item);
    }

    public void RemoveItem(ItemData item)
    {
        _items.Remove(item);
        OnItemRemoved?.Invoke(item);
    }

    private void SubscribeEvents()
    {
        PlayerInventoryUI.UpdateSelectedItem += SetSelectedItem;
    }

    private void UnsubscribeEvents()
    {
        PlayerInventoryUI.UpdateSelectedItem -= SetSelectedItem;
    }

    private void SetSelectedItem(ItemData item)
    {
        if (item == null)
        {
            _currentItemHolding.sprite = null;
            CurrentSelectedItem = null;
        }
        else
        {
            _currentItemHolding.sprite = item.icon;
            CurrentSelectedItem = item;
        }
    }
}
