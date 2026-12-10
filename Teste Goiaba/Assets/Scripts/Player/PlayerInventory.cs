using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _currentItemHolding;

    private List<ItemData> _items = new();
    //private ItemPickUp _currentItemInRange;

    //public ItemPickUp CurrentItemInRange { get => _currentItemInRange; set => _currentItemInRange = value; }

    public static Action<ItemData> OnItemAdded;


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
        }
        else
        {
            _currentItemHolding.sprite = item.icon;
        }
    }
}
