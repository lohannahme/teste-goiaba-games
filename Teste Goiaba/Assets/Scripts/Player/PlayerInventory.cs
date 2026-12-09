using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _currentItemHolding;

    private List<ItemData> _items = new();

    private ItemPickUp _currentItemInRange;
    private PlayerInputHandling _playerInputHandling;

    public ItemPickUp CurrentItemInRange { get => _currentItemInRange; set => _currentItemInRange = value; }

    public static Action<ItemData> OnItemAdded;


    private void Awake()
    {
        GetComponents();
    }

    private void OnEnable()
    {
        SubscribeEvents();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }
    public void CollectItem()
    {
        if (_currentItemInRange != null)
        {
            _items.Add(_currentItemInRange.ItemData);
            _currentItemInRange.Collect();
            OnItemAdded?.Invoke(_currentItemInRange.ItemData);
            _currentItemInRange = null;
        }
        else
        {
            Debug.Log("Zero items in range");
        }
    }

    public void RemoveItem(ItemData item)
    {
        _items.Remove(item);
    }
    private void GetComponents()
    {
        _playerInputHandling = GetComponent<PlayerInputHandling>();
    }

    private void SubscribeEvents()
    {
        _playerInputHandling.PlayerInteract += CollectItem;
        PlayerInventoryUI.UpdateSelectedItem += SetSelectedItem;
    }

    private void UnsubscribeEvents()
    {
        _playerInputHandling.PlayerInteract -= CollectItem;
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
