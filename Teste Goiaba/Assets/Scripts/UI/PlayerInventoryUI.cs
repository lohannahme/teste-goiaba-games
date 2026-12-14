using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject _slotPrefab;
    [SerializeField] private Transform _inventoryContent;

    private int _slotSize = 8;
    private int _currentSelectedItemIndex = 0;

    private List<InventorySlotUI> _slots = new();

    private InventorySlotUI _currentSelectedSlot;

    public static Action<ItemData> UpdateSelectedItem;

    void Start()
    {
        InitSlots();
    }

    private void OnEnable()
    {
        SubscribeEvents();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    private void InitSlots()
    {
        for (int i = 0; i < _slotSize; i++)
        {
            GameObject slot = Instantiate(_slotPrefab, _inventoryContent);

            InventorySlotUI slotUI = slot.GetComponent<InventorySlotUI>();

            slotUI.Setup(null);

            _slots.Add(slotUI);

        }
        _slots[0].SelectInventorySlot();
        _currentSelectedSlot = _slots[0];
    }

    private void AddItemToUI(ItemData item)
    {
        for (int i = 0; i < _slots.Count; i++)
        {
            if (_slots[i].IsEmpty())
            {
                _slots[i].Setup(item);
                if(i == _currentSelectedItemIndex)
                {
                    UpdateSelectedItem?.Invoke(item);
                }
                return;
            }
        }
    }

    private void RemoveItem(ItemData item)
    {
        for (int i = 0; i < _slots.Count; i++)
        {
            if (_slots[i].CurrentItem == item)
            {
                _slots[i].Setup(null);

                UpdateSlots();
                return;
            }
        }
    }
    private void UpdateSlots()
    {
        List<ItemData> items = new();

        foreach (InventorySlotUI slot in _slots)
        {
            if (!slot.IsEmpty())
            {
                items.Add(slot.CurrentItem);
            }
        }

        for (int i = 0; i < _slots.Count; i++)
        {
            if (i < items.Count)
            {
                _slots[i].Setup(items[i]);
            }
            else
            {
                _slots[i].Setup(null);
            }
        }

        _currentSelectedItemIndex = Mathf.Clamp(
            _currentSelectedItemIndex,
            0,
            _slotSize - 1
        );

        _currentSelectedSlot = _slots[_currentSelectedItemIndex];

        _currentSelectedSlot.SelectInventorySlot();

        UpdateSelectedItem?.Invoke(_currentSelectedSlot.CurrentItem);
    }


    private void ChangeItem(float index)
    {
        _currentSelectedItemIndex += (int)index;
        if(_currentSelectedItemIndex> _slotSize - 1)
        {
            _currentSelectedItemIndex = 0;
        }
        else if(_currentSelectedItemIndex < 0)
        {
            _currentSelectedItemIndex = 7;
        }

        _currentSelectedSlot.UnselectInventorySlot();
        _currentSelectedSlot = _slots[_currentSelectedItemIndex];
        _currentSelectedSlot.SelectInventorySlot();
        UpdateSelectedItem?.Invoke(_currentSelectedSlot.CurrentItem);

    }


    private void SubscribeEvents()
    {
        PlayerInventory.OnItemAdded += AddItemToUI;
        PlayerInventory.OnItemRemoved += RemoveItem;
        PlayerInputHandling.ChangeItem += ChangeItem;
    }

    private void UnsubscribeEvents()
    {
        PlayerInventory.OnItemAdded -= AddItemToUI;
        PlayerInventory.OnItemRemoved -= RemoveItem;
        PlayerInputHandling.ChangeItem -= ChangeItem;
    }
}
